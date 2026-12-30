"""Build the committed server on mygo in isolation. Does not restart a service."""
import argparse
import hashlib
from pathlib import Path
import re
import subprocess
import tempfile

ROOT = Path(__file__).resolve().parents[2]
SSH = ['ssh', '-o', 'BatchMode=yes', '-o', 'ConnectTimeout=15', 'mygo']


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--tmpfs', action='store_true',
                        help='Use an executable /dev/shm for temporary build files on low-disk hosts')
    opts = parser.parse_args()
    head = subprocess.check_output(['git', 'rev-parse', '--verify', 'HEAD'], text=True, cwd=ROOT).strip()
    if not re.fullmatch('[0-9a-f]{40}', head):
        raise ValueError('Invalid source revision')
    # Do not upload local working files, credentials or production configuration.
    with tempfile.TemporaryDirectory() as tmp:
        archive = Path(tmp) / 'sources.tar.gz'
        subprocess.run(['git', 'archive', '--format=tar.gz', '-o', str(archive), head, 'server',
                        'docs/evidence/fixtures', 'deploy/online'], cwd=ROOT, check=True)
        digest = hashlib.sha256(archive.read_bytes()).hexdigest()
        prefix = ('/dev/shm/' if opts.tmpfs else '/var/tmp/') + 'angry-chen-' + head[:12] + '.'
        path = subprocess.check_output([*SSH, 'mktemp', '-d', prefix + 'XXXXXXXX'], text=True).strip()
        if not re.fullmatch(re.escape(prefix) + '[a-zA-Z0-9]{8}', path):
            raise RuntimeError('Unexpected staging directory')
        print('Isolated server build', path, flush=True)
        subprocess.run(['scp', '-q', '-o', 'BatchMode=yes', str(archive), 'mygo:' + path + '/sources.tar.gz'], check=True)
    script = f'''set -euo pipefail
cd {path}
echo "{digest}  sources.tar.gz" | sha256sum -c -
tar -xzf sources.tar.gz
printf '%s\\n' {head} > revision
export TMPDIR="$PWD/tmp"
mkdir -m 700 "$TMPDIR"
/usr/bin/python3 -B -m unittest discover -s deploy/online -p 'test_*.py'
cmake -G Ninja -S server -B out -DCMAKE_BUILD_TYPE=Release -DAC_WERROR=ON > configure.log || {{ tail -50 configure.log; exit 1; }}
nice -n 10 cmake --build out --parallel 2 --target ac_server ac_tests ac_remix_trial > build.log 2>&1 || {{ tail -50 build.log; exit 1; }}
ctest --test-dir out --output-on-failure
/usr/bin/python3 -B deploy/online/probe.py --server out/ac_server
sha256sum out/ac_server | tee candidate.sha256
du -sh .
'''
    subprocess.run([*SSH, 'bash', '-se'], input=script.encode('ascii'), check=True)
    print('Candidate ready', head, path, flush=True)


if __name__ == '__main__':
    main()
