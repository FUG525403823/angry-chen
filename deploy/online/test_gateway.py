"""The public ingress is exercised on loopback. No production keys or addresses."""
import hashlib
from pathlib import Path
import secrets
import socket
import ssl
import tempfile
import threading
import time
import unittest

from identity import issue
from gateway import AESGCM, Gateway, MAX_HANDSHAKES, tls_context


class GatewayTest(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        temp = tempfile.TemporaryDirectory()
        cls.addClassCleanup(temp.cleanup)
        cert, key = (Path(temp.name) / name for name in ('server.crt', 'server.key'))
        issue(Path(temp.name))
        cls.context = tls_context(cert, key)
        cls.trust = ssl.create_default_context(cafile=str(cert))
        cls.pin = hashlib.sha256(ssl.PEM_cert_to_DER_cert(cert.read_text())).digest()

    def setUp(self):
        self.backend = self.listener()
        self.endpoint = self.listener()
        self.addr = self.endpoint.getsockname()
        self.gateway = Gateway(self.context, 0, self.backend.getsockname(), '127.0.0.1')
        self.addCleanup(self.gateway.close)
        self.remote = self.gateway.public.getsockname()

    def listener(self):
        sock = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
        sock.bind(('127.0.0.1', 0))
        sock.settimeout(.6)
        self.addCleanup(sock.close)
        return sock

    def connect(self):
        result, errors = [], []

        def request():
            try:
                with socket.create_connection(self.remote, 3) as raw:
                    with self.trust.wrap_socket(raw, server_hostname='play.angry-chen.invalid') as tls:
                        self.assertEqual(hashlib.sha256(tls.getpeercert(True)).digest(), self.pin)
                        data = bytearray()
                        while len(data) < 84:
                            block = tls.recv(84 - len(data))
                            if not block:
                                break
                            data.extend(block)
                        result.append(bytes(data))
            except Exception as exc:
                errors.append(exc)

        client = threading.Thread(target=request)
        client.start()
        end = time.monotonic() + 4
        while client.is_alive() and time.monotonic() < end:
            self.gateway.poll(.01)
        client.join(1)
        self.assertFalse(client.is_alive())
        if errors:
            raise errors[0]
        ticket, = result
        self.assertEqual(len(ticket), 84)
        self.assertEqual(ticket[:4], b'ACG1')
        self.client = ticket[4:20]
        self.up = AESGCM(ticket[20:52])
        self.down = AESGCM(ticket[52:84])
        self.assertNotEqual(ticket[20:52], ticket[52:84])
        return ticket

    def send(self, n, msg):
        seq = n.to_bytes(8, 'big')
        return self.client + seq + self.up.encrypt(bytes(4) + seq, msg, self.client)

    def test_public_tls_unique_tickets_and_expiration(self):
        first = self.connect()
        self.assertNotEqual(first, self.connect())
        self.assertEqual(len(self.gateway.peers), 2)
        self.assertFalse(self.gateway.handshakes)
        self.gateway.sweep(time.monotonic() + 11)
        self.assertFalse(self.gateway.peers)

    def test_only_authenticated_hello_allocates_game_socket(self):
        self.gateway.accept(bytes(128), self.addr, 0)
        self.assertFalse(self.gateway.peers)
        self.connect()
        peer = self.gateway.peers[self.client]
        msg = self.send(2, b'AC\x04\x01' + bytes(12))
        self.gateway.accept(msg[:-1] + bytes([msg[-1] ^ 1]), self.addr, 1)
        self.gateway.accept(self.send(1, b'AC\x04\x03' + bytes(12)), self.addr, 1)
        self.assertIsNone(peer.game)
        self.gateway.accept(msg, self.addr, 2)
        self.assertIsNotNone(peer.game)
        self.gateway.accept(self.send(3, b'AC\x04\x06' + bytes(12)), self.addr, 3)
        self.gateway.accept(self.send(4, b'AC\x04\x03' + bytes(12)), ('127.0.0.1', 0), 4)
        self.assertEqual(peer.last, 2)

    def test_loss_ordering_and_duplicates(self):
        self.connect()
        peer = self.gateway.peers[self.client]
        data = bytes(16)
        for seq in (2, 1, 65, 3, 99):
            frame = self.send(seq, data)
            self.assertEqual(peer.open(frame), data)
            self.assertIsNone(peer.open(frame))
        self.assertIsNone(peer.open(self.send(4, data)))

    def test_two_directions_packet_bound_and_leave(self):
        self.connect()
        data = b'AC\x04\x01' + secrets.token_bytes(1196)
        self.endpoint.sendto(self.send(1, data + b'!'), self.remote)
        self.gateway.poll()
        self.assertIsNone(self.gateway.peers[self.client].game)
        self.endpoint.sendto(self.send(2, data), self.remote)
        self.gateway.poll()
        body, target = self.backend.recvfrom(1300)
        self.assertEqual(body, data)
        self.backend.sendto(data, target)
        self.gateway.poll()
        frame = self.endpoint.recv(1300)
        self.assertEqual(len(frame), 1240)
        self.assertEqual(frame[:16], self.client)
        self.assertEqual(self.down.decrypt(bytes(4) + frame[16:24], frame[24:], self.client), data)
        self.gateway.accept(self.send(3, b'AC\x04\x08' + bytes(12)), self.addr, time.monotonic())
        self.gateway.sweep(time.monotonic())
        self.assertNotIn(self.client, self.gateway.peers)

    def test_slow_client_does_not_block_play(self):
        with socket.create_connection(self.remote, 1):
            self.gateway.poll()
            self.assertEqual(len(self.gateway.handshakes), 1)
            self.connect()
            self.assertEqual(len(self.gateway.peers), 1)
            self.gateway.sweep(time.monotonic() + 6)
            self.assertFalse(self.gateway.handshakes)

    def test_bounded_admission_and_recovery(self):
        for _ in range(MAX_HANDSHAKES + 1):
            conn = socket.create_connection(self.remote, 1)
            self.addCleanup(conn.close)
            self.gateway.begin(time.monotonic())
        self.assertEqual(len(self.gateway.handshakes), MAX_HANDSHAKES)
        self.gateway.sweep(time.monotonic() + 11)
        self.assertFalse(self.gateway.handshakes)
        self.assertFalse(self.gateway.admissions)
        self.connect()


if __name__ == '__main__':
    unittest.main()
