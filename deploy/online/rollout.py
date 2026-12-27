"""Guarded game binary replacement. Run from the staged Linux checkout."""
import argparse
import fcntl
import hashlib
import os
from pathlib import Path
import re
import shutil
import subprocess
import tempfile
import time

from probe import check, content, staged

SERVICE = 'angry-chen-online.service'
ROOT = Path('/opt/angry-chen-remix')
UNIT = Path('/etc/systemd/system') / SERVICE
LIVE = ROOT / 'ac_server'
BACKUPS = Path('/var/backups/angry-chen-online')
SOURCE = Path(__file__).resolve().parents[2]
PORT = 8789
PROC = Path('/proc')


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def service_pid():
    pid = int(subprocess.check_output(['systemctl', 'show', '-p', 'MainPID', '--value', SERVICE]))
    if pid < 2:
        raise RuntimeError('Online service is not running')
    return pid


def clients(pid):
    # Every active seat has a connected loopback UDP socket in gateway.py,
    # retained for 36s (longer than the server's seat reservation). Count TLS
    # handshakes too. Never inspect packet contents, room IDs or player names.
    proc = PROC / str(pid)
    sockets = {os.readlink(fd) for fd in (proc / 'fd').iterdir() if int(fd.name) > 2}
    sockets = {entry for entry in sockets if entry.startswith('socket:')}
    expected = {('udp', '07'), ('tcp', '0A')}
    for table in ('udp', 'tcp'):
        for line in (proc / 'net' / table).read_text().splitlines()[1:]:
            fields = line.split()
            handle = 'socket:[' + fields[9] + ']'
            listener = (table, fields[3])
            if handle in sockets and listener in expected and int(fields[1].split(':')[-1], 16) == PORT:
                expected.remove(listener)
                sockets.remove(handle)
    if expected or service_pid() != pid:
        raise RuntimeError('Could not verify both live listeners and stable gateway PID')
    return len(sockets)


def idle(pid):
    for i in range(4):
        if i:
            time.sleep(1)
        if clients(pid):
            raise RuntimeError('Active connection or handshake. No service restart.')


def backup():
    BACKUPS.mkdir(mode=0o700, parents=True, exist_ok=True)
    directory = Path(tempfile.mkdtemp(prefix=time.strftime('%Y%m%d-%H%M%S-'), dir=BACKUPS))
    for path in (LIVE, UNIT, ROOT / 'gateway.py', ROOT / 'server.crt'):
        target = directory / path.name
        shutil.copy2(path, target)
        if digest(target) != digest(path):
            raise RuntimeError('Backup verification failed')
    (directory / 'sha256').write_text(digest(directory / 'ac_server') + '\n')
    print('Verified previous binary, unit, gateway and public certificate in', directory, flush=True)
    return directory


def replace(source, pid=None):
    stage = tempfile.NamedTemporaryFile(dir=ROOT, prefix='.ac-stage-', delete=False)
    temp = Path(stage.name)
    try:
        with stage:
            stage.write(source.read_bytes())
            stage.flush()
            os.fsync(stage.fileno())
        if digest(source) != digest(temp):
            raise RuntimeError('Staging digest differs')
        temp.chmod(0o755)
        if pid is not None and clients(pid):
            raise RuntimeError('A player arrived during staging. No service restart.')
        os.replace(temp, LIVE)
    finally:
        temp.unlink(missing_ok=True)


def restart(version=None):
    subprocess.run(['systemctl', 'restart', SERVICE], check=True, timeout=30)
    until = time.monotonic() + 15
    while time.monotonic() < until:
        time.sleep(.5)
        try:
            pid = service_pid()
            clients(pid)
        except (OSError, RuntimeError):
            continue
        if version:
            check(('127.0.0.1', PORT), ROOT / 'server.crt', version)
        subprocess.run(['systemctl', 'is-active', '--quiet', SERVICE], check=True)
        return
    raise RuntimeError('Service did not become ready')


def select_binary(opts):
    if opts.restore:
        previous = opts.restore.resolve(strict=True)
        candidate = previous / 'ac_server'
        if previous.parent != BACKUPS or digest(candidate) != (previous / 'sha256').read_text().strip():
            raise RuntimeError('Unexpected backup')
        return candidate, None
    if not re.fullmatch('[0-9a-f]{40}', opts.commit or '') or (SOURCE / 'revision').read_text().strip() != opts.commit:
        raise RuntimeError('Unexpected release commit')
    candidate = SOURCE / 'out/ac_server'
    if digest(candidate) != (SOURCE / 'candidate.sha256').read_text().split()[0]:
        raise RuntimeError('Changed candidate')
    for path in (UNIT, ROOT / 'gateway.py'):
        if path.read_text() != Path(__file__).with_name(path.name).read_text():
            raise RuntimeError('The unit or gateway needs a separate migration')
    revision = content()
    with staged(candidate, revision) as pair:
        check(*pair, revision)
    return candidate, revision


def switch(candidate, revision, pid):
    idle(pid)
    directory = backup()
    replace(candidate, pid)
    try:
        restart(revision)
        if digest(LIVE) != digest(candidate):
            raise RuntimeError('Installed binary changed')
    except BaseException:
        replace(directory / 'ac_server')
        restart()
        print('Restored previous server', flush=True)
        raise
    print('Installed', revision or 'backup', digest(LIVE), flush=True)


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--commit')
    parser.add_argument('--restore', type=Path)
    parser.add_argument('--apply', action='store_true')
    opts = parser.parse_args()
    with open('/run/lock/angry-chen-online.rollout', 'a') as lock:
        fcntl.flock(lock, fcntl.LOCK_EX | fcntl.LOCK_NB)
        candidate, revision = select_binary(opts)
        pid = service_pid()
        print('Existing sessions or handshakes:', clients(pid), flush=True)
        print('Current', digest(LIVE), 'candidate', digest(candidate), flush=True)
        if not opts.apply or digest(LIVE) == digest(candidate):
            return
        switch(candidate, revision, pid)


if __name__ == '__main__':
    main()
