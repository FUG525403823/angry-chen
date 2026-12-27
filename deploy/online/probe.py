"""Two disposable loopback clients for a staged or freshly installed gateway."""
import argparse
from contextlib import contextmanager, ExitStack
from pathlib import Path
import re
import secrets
import socket
import ssl
from struct import pack, unpack_from
import subprocess
import tempfile
import threading
import time

from gateway import AESGCM, Gateway, tls_context
from identity import issue


def content():
    path = Path(__file__).resolve().parents[2] / 'server/src/remix/content.hpp'
    return re.search(r'kContent = 0x([a-f0-9]{8})u;', path.read_text(encoding='utf-8'))[1]


@contextmanager
def staged(server, revision):
    with tempfile.TemporaryDirectory() as directory, ExitStack() as closing:
        work = Path(directory)
        issue(work)
        cert = work / 'server.crt'
        proc = closing.enter_context(subprocess.Popen(
            [str(server.resolve(strict=True)), '--v3', '--loopback', '--udp-port=0'],
            cwd=work, stdout=subprocess.PIPE, text=True))
        closing.callback(proc.terminate)
        line = proc.stdout.readline().split()
        if len(line) != 3 or line[0] != 'AC4' or line[2] != revision:
            raise ValueError('Unexpected server protocol or content')
        gateway = Gateway(tls_context(cert, work / 'server.key'), 0, ('127.0.0.1', int(line[1])), '127.0.0.1')
        closing.callback(gateway.close)
        stop = threading.Event()

        def serve():
            while not stop.is_set():
                gateway.poll(.025)

        worker = threading.Thread(target=serve, daemon=True)
        worker.start()
        closing.callback(worker.join, 2)
        closing.callback(stop.set)
        yield gateway.public.getsockname(), cert


@contextmanager
def join(endpoint, cert, revision, room, seat):
    ctx = ssl.create_default_context(cafile=str(cert))
    with socket.create_connection(endpoint, 4) as raw, ctx.wrap_socket(
            raw, server_hostname='play.angry-chen.invalid') as tls:
        with tls.makefile('rb') as stream:
            ticket = stream.read(84)
    if len(ticket) != 84 or ticket[:4] != b'ACG1':
        raise ValueError('TLS negotiation failed')
    identity = ticket[4:20]
    tx, rx = AESGCM(ticket[20:52]), AESGCM(ticket[52:])
    with socket.socket(socket.AF_INET, socket.SOCK_DGRAM) as sock:
        sock.connect(endpoint)
        sock.settimeout(3)

        def send(counter, kind, token, data=b''):
            serial = counter.to_bytes(8, 'big')
            packet = pack('<2sBBIQ', b'AC', 4, kind, int(revision, 16), token) + data
            sock.send(identity + serial + tx.encrypt(bytes(4) + serial, packet, identity))

        def receive(kind):
            until = time.monotonic() + 4
            while time.monotonic() < until:
                wire = sock.recv(2048)
                if wire[:16] != identity or len(wire) > 1240:
                    raise ValueError('Wrong session or oversized datagram')
                frame = rx.decrypt(bytes(4) + wire[16:24], wire[24:], identity)
                if frame[:3] != b'AC\x04' or unpack_from('<I', frame, 4)[0] != int(revision, 16) or frame[3] == 5:
                    raise ValueError('Wrong version or rejected connection')
                if frame[3] == kind:
                    return frame
            raise TimeoutError('Missing game packet')

        nonce = secrets.randbits(64) or 1
        send(1, 1, nonce, pack('<HBBBB', room, 6, 0, 0, 5) + b'Probe')
        echoed, key, code, index = unpack_from('<QQHB', receive(2), 8)
        try:
            if echoed != nonce or not key or not 1000 <= code <= 9999 or (room and code != room) or seat != index:
                raise ValueError('Unexpected room or seat')
            state = receive(4)
            if unpack_from('<Q', state, 8)[0] != key or state[40] != 0:
                raise ValueError('Missing lobby state')
            yield code
        finally:
            send(2, 8, key)


def check(endpoint, cert, revision):
    with join(endpoint, cert, revision, 0, 0) as room, join(endpoint, cert, revision, room, 1):
        print('PASS AC4', revision, 'TLS and UDP, two seats, lobby snapshots')


if __name__ == '__main__':
    parser = argparse.ArgumentParser()
    group = parser.add_mutually_exclusive_group(required=True)
    group.add_argument('--server', type=Path)
    group.add_argument('--live', action='store_true')
    opt = parser.parse_args()
    current = content()
    if opt.live:
        check(('127.0.0.1', 8789), Path('/opt/angry-chen-remix/server.crt'), current)
    else:
        with staged(opt.server, current) as pair:
            check(*pair, current)
