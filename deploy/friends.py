"""Private UDP ingress for a loopback-only Angry Chen server."""
import argparse
import base64
import hmac
import os
from pathlib import Path
import secrets
import selectors
import signal
import socket
import subprocess
import time

from cryptography.exceptions import InvalidTag
from cryptography.hazmat.primitives.ciphers.aead import AESGCM

MAX_FRAME = 1200
OVERHEAD = 40
MAX_PEERS = 64
WINDOW = 64


def mac(key, data):
    return hmac.digest(key, data, 'sha256')


class Peer:
    def __init__(self, key, client, addr, now):
        self.addr, self.client = addr, client
        self.last, self.game = now, None
        context = client + secrets.token_bytes(16)
        reply = b'ACR1' + context
        self.reply = reply + mac(key, reply)
        self.up = AESGCM(mac(key, b'ACUP' + context))
        self.down = AESGCM(mac(key, b'ACDN' + context))
        self.sent = self.high = self.mask = 0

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


class Gateway:
    def __init__(self, key, port, backend):
        self.key, self.backend = key, backend
        self.peers = {}
        self.selector = selectors.DefaultSelector()
        self.public = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
        self.public.setblocking(False)
        self.public.bind(('0.0.0.0', port))
        self.selector.register(self.public, selectors.EVENT_READ)
        self.last_sweep = 0

    def accept(self, data, src, now):
        if len(data) == 52 and data[:4] == b'ACF1':
            if not hmac.compare_digest(mac(self.key, data[:20]), data[20:]):
                return
            client = data[4:20]
            peer = self.peers.get(client)
            if peer is None:
                if len(self.peers) >= MAX_PEERS:
                    return
                peer = self.peers[client] = Peer(self.key, client, src, now)
            if peer.addr == src and peer.game is None:
                self.public.sendto(peer.reply, src)
            return
        if not 16 + OVERHEAD <= len(data) <= OVERHEAD + MAX_FRAME:
            return
        peer = self.peers.get(data[:16])
        if peer is None or peer.addr != src:
            return
        packet = peer.open(data)
        if packet is None:
            return
        if peer.game is None:
            game = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
            game.setblocking(False)
            game.connect(self.backend)
            self.selector.register(game, selectors.EVENT_READ, peer)
            peer.game = game
        peer.last = now
        peer.game.send(packet)

    def drop(self, client):
        peer = self.peers.pop(client)
        if peer.game is not None:
            self.selector.unregister(peer.game)
            peer.game.close()

    def poll(self):
        for item, _ in self.selector.select(.25):
            try:
                data, addr = item.fileobj.recvfrom(MAX_FRAME + OVERHEAD + 1)
                if item.data is None:
                    self.accept(data, addr, time.monotonic())
                elif 0 < len(data) <= MAX_FRAME:
                    self.public.sendto(item.data.seal(data), item.data.addr)
            except (BlockingIOError, ConnectionRefusedError, ConnectionResetError):
                # The game's existing retry and resume logic handles lost packets.
                continue
        now = time.monotonic()
        if now - self.last_sweep >= 1:
            self.last_sweep = now
            for client, peer in list(self.peers.items()):
                if now - peer.last > (36 if peer.game else 10):
                    self.drop(client)

    def close(self):
        for client in list(self.peers):
            self.drop(client)
        self.public.close()
        self.selector.close()


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--server', required=True)
    parser.add_argument('--port', type=int, required=True)
    parser.add_argument('--key-file', type=Path)
    args = parser.parse_args()
    source = args.key_file or Path(os.environ['CREDENTIALS_DIRECTORY']) / 'invite'
    key = base64.b64decode(source.read_bytes().strip(), validate=True)
    if len(key) != 32 or not 1 <= args.port <= 65535:
        raise SystemExit('Invalid launch settings')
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
        relay = Gateway(key, args.port, ('127.0.0.1', int(greeting[1])))
        print('Friends ready UDP', args.port, 'content', greeting[2], flush=True)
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
