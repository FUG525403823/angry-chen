"""Exercise the real encrypted online path with isolated Windows players."""
import argparse
import json
from pathlib import Path
import shutil
import subprocess
import sys
from tempfile import TemporaryDirectory

ROOT = Path(__file__).resolve().parents[3]
sys.path.insert(0, str(ROOT / 'deploy/online'))
from gateway import Gateway, tls_context
from identity import issue


def run(player, output, party_args, duel=False):
    player = player.resolve(strict=True)
    version = json.loads((player / 'version.json').read_text(encoding='utf-8-sig'))
    output = output.resolve()
    if output.exists():
        raise FileExistsError(output)
    output.parent.mkdir(exist_ok=True, parents=True)
    scratch = ROOT / 'build/scratch'
    scratch.mkdir(exist_ok=True, parents=True)
    with TemporaryDirectory(prefix='ac-party-', dir=scratch) as name:
        work = Path(name)
        # Test keys never enter the distribution tree. Keep the real endpoint
        # and the original signed player unchanged during the rehearsal.
        copy = work / 'player'
        shutil.copytree(player, copy, ignore=shutil.ignore_patterns('online.cfg'))
        fingerprint = issue(work)
        context = tls_context(work / 'server.crt', work / 'server.key')
        flags = subprocess.CREATE_NO_WINDOW
        native = subprocess.Popen([str(copy / 'ac_server.exe'), '--v3', '--loopback', '--udp-port=0'],
                                  stdout=subprocess.PIPE, text=True, cwd=work, creationflags=flags)
        relay = None
        try:
            hello = native.stdout.readline().split()
            if len(hello) != 3 or hello[0] != 'AC4' or hello[2] != version['content']:
                raise RuntimeError('Wrong test server revision')
            relay = Gateway(context, 0, ('127.0.0.1', int(hello[1])), '127.0.0.1')
            port = relay.public.getsockname()[1]
            (copy / 'online.cfg').write_text(f'127.0.0.1:{port}\n{fingerprint}\n', encoding='ascii')
            script = Path(__file__).with_name('duel-player.ps1' if duel else 'party.ps1')
            print('TLS loopback, content', hello[2], flush=True)
            with subprocess.Popen(['powershell.exe', '-NoProfile', '-ExecutionPolicy', 'Bypass', '-File',
                                   str(script), '-Player', str(copy), '-Output', str(output), '-Online',
                                   *party_args], cwd=ROOT, creationflags=flags) as party:
                while party.poll() is None:
                    if native.poll() is not None:
                        raise RuntimeError('Local service stopped')
                    relay.poll(.03)
                if party.returncode:
                    raise RuntimeError('Online party proof failed')
            (output / 'loopback.json').write_text(json.dumps(
                dict(transport='TLS/UDP loopback', commit=version['commit'], content=hello[2])), encoding='utf-8')
        finally:
            if relay:
                relay.close()
            if native.poll() is None:
                native.terminate()
                native.wait(10)
            native.stdout.close()


if __name__ == '__main__':
    parser = argparse.ArgumentParser()
    parser.add_argument('player', type=Path)
    parser.add_argument('output', type=Path)
    parser.add_argument('--players', type=int, choices=(2, 3, 4, 6, 8), default=2)
    parser.add_argument('--waves', type=int, choices=range(1, 11), default=1)
    parser.add_argument('--map', type=int, choices=range(6), default=0)
    parser.add_argument('--circuit', action='store_true')
    parser.add_argument('--shop', action='store_true')
    parser.add_argument('--duel', action='store_true')
    opt = parser.parse_args()
    if opt.duel:
        if opt.players % 2 or opt.map > 1 or opt.circuit or opt.shop or opt.waves != 1:
            parser.error('Use --players 2, 4, 6 or 8 and --map 0 or 1 for a duel')
        run(opt.player, opt.output, ['-Players', str(opt.players), '-Map', str(opt.map),
                                    '-Reconnect', '-Images'], duel=True)
    else:
        if opt.players > 4:
            parser.error('Cooperative rooms have up to four players')
        run(opt.player, opt.output, ['-MixedRoles', '-Players', str(opt.players), '-Mode', 'Endless',
                                    '-Map', str(opt.map), '-Waves', str(opt.waves)] +
            (['-Circuit'] if opt.circuit else []) + (['-Shop'] if opt.shop else []))
