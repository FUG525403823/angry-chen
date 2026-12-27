"""Run beside friends.py with python3 -B -m unittest test_friends."""
import secrets
import socket
import unittest

from friends import AESGCM, Gateway, mac


class FriendsTest(unittest.TestCase):
    def setUp(self):
        self.key = secrets.token_bytes(32)
        self.client = secrets.token_bytes(16)
        self.request = b'ACF1' + self.client
        self.request += mac(self.key, self.request)
        self.backend = self.listener()
        self.endpoint = self.listener()
        self.addr = self.endpoint.getsockname()
        self.gateway = Gateway(self.key, 0, self.backend.getsockname())
        self.addCleanup(self.gateway.close)

    def listener(self):
        sock = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
        sock.bind(('127.0.0.1', 0))
        sock.settimeout(.5)
        self.addCleanup(sock.close)
        return sock

    def connect(self):
        self.gateway.accept(self.request, self.addr, 0)
        reply = self.endpoint.recv(80)
        self.assertEqual(reply[:20], b'ACR1' + self.client)
        self.assertEqual(reply[36:], mac(self.key, reply[:36]))
        self.gateway.accept(self.request, self.addr, .4)
        self.assertEqual(self.endpoint.recv(80), reply)
        self.up = AESGCM(mac(self.key, b'ACUP' + reply[4:36]))
        self.down = AESGCM(mac(self.key, b'ACDN' + reply[4:36]))
        return reply

    def send(self, n, msg):
        seq = n.to_bytes(8, 'big')
        return self.client + seq + self.up.encrypt(bytes(4) + seq, msg, self.client)

    def test_only_admitted_peers_allocate_game_sockets(self):
        self.gateway.accept(self.request[:-1] + bytes([self.request[-1] ^ 1]), self.addr, 0)
        self.assertFalse(self.gateway.peers)
        old = self.connect()
        peer = self.gateway.peers[self.client]
        msg = self.send(1, bytes(16))
        self.gateway.accept(msg, ('127.0.0.1', 0), 1)
        self.gateway.accept(msg[:-1] + bytes([msg[-1] ^ 1]), self.addr, 1)
        self.assertIsNone(peer.game)
        self.gateway.drop(self.client)
        self.assertNotEqual(old, self.connect())
        self.gateway.accept(msg, self.addr, 1)
        self.assertIsNone(self.gateway.peers[self.client].game)

    def test_loss_ordering_and_duplicates(self):
        self.connect()
        peer = self.gateway.peers[self.client]
        data = bytes(16)
        for seq in (2, 1, 65, 3, 99):
            frame = self.send(seq, data)
            self.assertEqual(peer.open(frame), data)
            self.assertIsNone(peer.open(frame))
        self.assertIsNone(peer.open(self.send(4, data)))

    def test_two_directions_and_packet_bound(self):
        self.connect()
        data = secrets.token_bytes(1200)
        self.gateway.accept(self.send(1, data), self.addr, -60)
        body, target = self.backend.recvfrom(1300)
        self.assertEqual(body, data)
        self.backend.sendto(data, target)
        self.gateway.last_sweep = -60
        self.gateway.poll()
        frame = self.endpoint.recv(1300)
        self.assertEqual(len(frame), 1240)
        self.assertEqual(frame[:16], self.client)
        self.assertEqual(self.down.decrypt(bytes(4) + frame[16:24], frame[24:], self.client), data)
        self.assertNotIn(self.client, self.gateway.peers)  # Expired synthetic arrival time.


if __name__ == '__main__':
    unittest.main()
