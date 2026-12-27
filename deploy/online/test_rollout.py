"""Exercise deployment guards on disposable files. Never call systemd."""
from pathlib import Path
import sys
import tempfile
import unittest
from unittest.mock import patch

if sys.platform != 'linux':
    raise unittest.SkipTest('Service maintenance runs on Linux')

import rollout


class RolloutTest(unittest.TestCase):
    def setUp(self):
        directory = tempfile.TemporaryDirectory()
        self.addCleanup(directory.cleanup)
        self.temp = root = Path(directory.name)
        self.live = root / 'ac_server'
        self.candidate = root / 'candidate'
        self.candidate.write_bytes(b'new')
        for name in ('ac_server', 'gateway.py', 'server.crt', 'unit'):
            (root / name).write_bytes(b'old')
        self.patches = patch.multiple(rollout, ROOT=root, LIVE=self.live, PROC=root,
                                      BACKUPS=root / 'backups', UNIT=root / 'unit')
        self.patches.start()
        self.addCleanup(self.patches.stop)
        self.pid = 1234
        proc = root / str(self.pid)
        self.fd = proc / 'fd'
        self.fd.mkdir(parents=True)
        (proc / 'net').mkdir()
        for descriptor, table, status in ((5, 'tcp', '0A'), (6, 'udp', '07')):
            (self.fd / str(descriptor)).symlink_to('socket:[' + str(descriptor) + ']')
            (proc / 'net' / table).write_text(f'head\n0: 00000000:2255 unused {status} a b c d e {descriptor}\n')
        for target, value in [('service_pid', self.pid), ('time.sleep', None), ('restart', None)]:
            handle = patch('rollout.' + target, return_value=value)
            self.addCleanup(handle.stop)
            handle.start()

    def test_busy_during_recheck(self):
        (self.fd / '9').symlink_to('socket:[79]')
        self.assertEqual(rollout.clients(self.pid), 1)
        with self.assertRaisesRegex(RuntimeError, 'Active connection'):
            rollout.switch(self.candidate, 'new', self.pid)
        (self.fd / '9').unlink()
        with patch.object(rollout, 'clients', side_effect=[0, 0, 0, 0, 1]):
            with self.assertRaisesRegex(RuntimeError, 'player arrived'):
                rollout.switch(self.candidate, 'new', self.pid)
        rollout.restart.assert_not_called()
        self.assertEqual(self.live.read_bytes(), b'old')
        self.assertFalse(list(self.temp.glob('.ac-stage-*')))

    def test_missing_listener_blocks_install(self):
        (self.fd / '5').unlink()
        with self.assertRaisesRegex(RuntimeError, 'listeners'):
            rollout.switch(self.candidate, 'new', self.pid)
        rollout.restart.assert_not_called()

    def test_failed_health_check_rolls_back(self):
        rollout.restart.side_effect = [RuntimeError('test failure'), None]
        with self.assertRaisesRegex(RuntimeError, 'test failure'):
            rollout.switch(self.candidate, 'new', self.pid)
        self.assertEqual(rollout.restart.call_count, 2)
        self.assertEqual(self.live.read_bytes(), b'old')

    def test_success_retains_backup(self):
        rollout.switch(self.candidate, 'new', self.pid)
        rollout.restart.assert_called_once_with('new')
        self.assertEqual(self.live.read_bytes(), b'new')
        backup, = rollout.BACKUPS.iterdir()
        for name in ('unit', 'server.crt', 'gateway.py', 'ac_server'):
            self.assertEqual((backup / name).read_bytes(), b'old')
        self.assertEqual((backup / 'sha256').read_text().strip(), rollout.digest(backup / 'ac_server'))
