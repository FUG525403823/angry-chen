"""Public game service. TLS issues short-lived per-connection UDP keys."""
import argparse
import os
from pathlib import Path
import secrets
import selectors
import signal
import socket
import ssl
import subprocess
import time

from cryptography.exceptions import InvalidTag
from cryptography.hazmat.primitives.ciphers.aead import AESGCM

MAX_FRAME = 1200
OVERHEAD = 40
MAX_PEERS = 96
MAX_HANDSHAKES = 24
WINDOW = 64
READ, WRITE = selectors.EVENT_READ, selectors.EVENT_WRITE


class Peer:
    def __init__(self, ticket, now):
        self.client = ticket[4:20]
        self.addr = self.game = self.join = None
        self.last = self.interval = now
        self.up = AESGCM(ticket[20:52])
        self.down = AESGCM(ticket[52:84])
        self.sent = self.high = self.mask = self.packets = 0
        self.closed = False

    def open(self, frame):
        seq = int.from_bytes(frame[16:24], 'big')
        gap = self.high - seq
        if seq == 0 or gap >= WINDOW or (gap >= 0 and self.mask & (1 << gap)):
            return None
        try:
            data = self.up.decrypt(bytes(4) + frame[16:24], frame[24:], self.client)
        except InvalidTag:
            return None
        if gap < 0:
            self.mask = (self.mask << min(-gap, WINDOW)) & ((1 << WINDOW) - 1)
            self.high = seq
        self.mask |= 1 << max(0, gap)
        return data

    def seal(self, data):
        self.sent += 1
        count = self.sent.to_bytes(8, 'big')
        return self.client + count + self.down.encrypt(bytes(4) + count, data, self.client)


class Exchange:
    def __init__(self, now):
        self.started = now
        self.ticket = None
        self.sent = 0


class Gateway:
    def __init__(self, context, port, backend, bind='0.0.0.0'):
        self.context, self.backend = context, backend
        self.peers = {}
        self.handshakes = {}
        self.admissions = {}
        self.selector = selectors.DefaultSelector()
        self.public = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
        self.listener = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
        self.last_sweep = 0
        try:
            self.public.setblocking(False)
            self.public.bind((bind, port))
            self.selector.register(self.public, READ)
            self.listener.setsockopt(socket.SOL_SOCKET, socket.SO_REUSEADDR, 1)
            self.listener.bind(self.public.getsockname())
            self.listener.listen(MAX_HANDSHAKES)
            self.listener.setblocking(False)
            self.selector.register(self.listener, READ)
        except BaseException:
            self.close()
            raise

    def begin(self, now):
        conn, addr = self.listener.accept()
        ip = addr[0]
        start, count = self.admissions.get(ip, (now, 0))
        if now - start >= 10:
            start, count = now, 0
        if (count >= 24 or len(self.handshakes) >= MAX_HANDSHAKES or
                len(self.peers) >= MAX_PEERS or
                (ip not in self.admissions and len(self.admissions) >= 512)):
            conn.close()
            return
        self.admissions[ip] = (start, count + 1)
        try:
            conn.setblocking(False)
            tls = self.context.wrap_socket(conn, server_side=True, do_handshake_on_connect=False)
        finally:
            conn.close()
        state = self.handshakes[tls] = Exchange(now)
        self.selector.register(tls, READ, state)

    def end(self, tls):
        if self.handshakes.pop(tls, None) is not None:
            self.selector.unregister(tls)
            tls.close()

    def exchange(self, tls, state, now):
        # A slow TLS client must never block game traffic or another handshake.
        try:
            if state.ticket is None:
                tls.do_handshake()
                if len(self.peers) >= MAX_PEERS:
                    self.end(tls)
                    return
                state.ticket = b'ACG1' + secrets.token_bytes(80)
            state.sent += tls.send(state.ticket[state.sent:])
            if state.sent < len(state.ticket):
                self.selector.modify(tls, WRITE, state)
                return
            peer = Peer(state.ticket, now)
            self.peers[peer.client] = peer
            self.end(tls)
        except ssl.SSLWantReadError:
            self.selector.modify(tls, READ, state)
        except ssl.SSLWantWriteError:
            self.selector.modify(tls, WRITE, state)
        except OSError:
            self.end(tls)

    def accept(self, data, src, now):
        if not 16 + OVERHEAD <= len(data) <= OVERHEAD + MAX_FRAME:
            return
        peer = self.peers.get(data[:16])
        if peer is None or peer.closed or (peer.addr is not None and peer.addr != src):
            return
        if now - peer.interval >= 1:
            peer.interval, peer.packets = now, 0
        if peer.packets >= 180:
            return
        packet = peer.open(data)
        if packet is None or packet[:2] != b'AC':
            return
        peer.packets += 1
        if peer.game is None:
            if packet[3] not in (1, 6):  # Hello or Resume
                return
            game = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
            try:
                game.setblocking(False)
                game.connect(self.backend)
                self.selector.register(game, READ, peer)
            except BaseException:
                game.close()
                raise
            peer.addr, peer.game, peer.join = src, game, packet
        elif packet[3] in (1, 6):
            if packet != peer.join:  # One room per socket. Retries must match.
                return
        elif packet[3] not in (3, 8):
            return
        peer.last = now
        peer.game.send(packet)
        if packet[3] == 8:  # Bye
            peer.closed = True

    def drop(self, client):
        peer = self.peers.pop(client)
        if peer.game is not None:
            self.selector.unregister(peer.game)
            peer.game.close()

    def sweep(self, now):
        for tls, state in list(self.handshakes.items()):
            if now - state.started >= 5:
                self.end(tls)
        for client, peer in list(self.peers.items()):
            if peer.closed or now - peer.last > (36 if peer.game else 10):
                self.drop(client)
        self.admissions = {ip: item for ip, item in self.admissions.items() if now - item[0] < 10}

    def poll(self, timeout=.25):
        for item, _ in self.selector.select(timeout):
            sock = item.fileobj
            now = time.monotonic()
            try:
                if sock is self.listener:
                    self.begin(now)
                elif sock is self.public:
                    data, addr = sock.recvfrom(MAX_FRAME + OVERHEAD + 1)
                    self.accept(data, addr, now)
                elif isinstance(item.data, Exchange):
                    self.exchange(sock, item.data, now)
                else:
                    data = sock.recv(MAX_FRAME + 1)
                    if 0 < len(data) <= MAX_FRAME:
                        self.public.sendto(item.data.seal(data), item.data.addr)
            except OSError:
                # Drop transient socket errors. Session retries remain on the client.
                continue
        now = time.monotonic()
        if now - self.last_sweep >= 1:
            self.last_sweep = now
            self.sweep(now)

    def close(self):
        for tls in list(self.handshakes):
            self.end(tls)
        for client in list(self.peers):
            self.drop(client)
        self.listener.close()
        self.public.close()
        self.selector.close()


def tls_context(cert, key):
    context = ssl.SSLContext(ssl.PROTOCOL_TLS_SERVER)
    context.minimum_version = ssl.TLSVersion.TLSv1_2
    context.load_cert_chain(cert, key)
    return context


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--server', required=True)
    parser.add_argument('--port', type=int, required=True)
    parser.add_argument('--cert', type=Path, required=True)
    parser.add_argument('--key-file', type=Path)
    parser.add_argument('--loopback', action='store_true')
    args = parser.parse_args()
    source = args.key_file or Path(os.environ['CREDENTIALS_DIRECTORY']) / 'server.key'
    context = tls_context(args.cert, source)
    if not 1 <= args.port <= 65535:
        raise SystemExit('Invalid port')
    stopping = False

    def stop(*_):
        nonlocal stopping
        stopping = True

    signal.signal(signal.SIGTERM, stop)
    signal.signal(signal.SIGINT, stop)
    proc = subprocess.Popen([args.server, '--v3', '--loopback', '--udp-port=0'],
                            stdout=subprocess.PIPE, text=True)
    relay = None
    try:
        greeting = proc.stdout.readline().strip().split()
        if len(greeting) != 3 or greeting[0] != 'AC4' or not 1 <= int(greeting[1]) <= 65535:
            raise RuntimeError('Cannot start loopback game server')
        bind = '127.0.0.1' if args.loopback else '0.0.0.0'
        relay = Gateway(context, args.port, ('127.0.0.1', int(greeting[1])), bind)
        print('Online ready TCP+UDP', args.port, 'content', greeting[2], flush=True)
        while not stopping and proc.poll() is None:
            relay.poll()
        return 0 if stopping else 1
    finally:
        if relay:
            relay.close()
        if proc.poll() is None:
            proc.terminate()
            try:
                proc.wait(3)
            except subprocess.TimeoutExpired:
                proc.kill()
                proc.wait()


if __name__ == '__main__':
    raise SystemExit(main())
