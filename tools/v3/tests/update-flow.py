"""Exercise the two-process update protocol in a disposable previous player.

Only generated proof copies have the lower version, UI driver, local transport
or silent restart arguments. The target is the unchanged signed installer.
"""
import argparse
import hashlib
import json
from pathlib import Path
import shutil
import subprocess
import time

ROOT = Path(__file__).resolve().parents[3]
UPDATER = ROOT / 'tools/v3/updater'
TITLE = '陈sir Vs 羊问界'


def check(value, reason):
    if not value:
        raise RuntimeError(reason)


def quoted(path):
    return '"' + str(path) + '"'


def cs_literal(path):
    return '@"' + str(path).replace('"', '""') + '"'


def sha(file):
    return hashlib.sha256(file.read_bytes()).hexdigest()


def change(source, before, after):
    check(source.count(before) == 1, 'Update fixture needs a review at ' + before)
    return source.replace(before, after)


def prepare(package, release, work, compiler, scenario):
    project = package / 'src/client'
    setup = release / 'AngryChen-Setup.exe'
    manifest = release / 'angry-chen.manifest'
    subprocess.run([str(package / 'player/ac_update.exe'), 'verify', str(manifest), str(setup)], check=True)
    record = json.loads(manifest.read_bytes().split(b'\n', 1)[1])
    meta = json.loads((package / 'player/version.json').read_text(encoding='utf-8-sig'))
    check(meta['commit'] == record['commit'] and meta['version'] == record['version'], 'Package mismatch')
    work.mkdir(parents=True, exist_ok=False)
    game = work / 'install/游戏文件'
    shutil.copytree(package / 'player', game)
    guide = work / 'install/游戏说明'
    guide.mkdir()
    (guide / '卸载游戏.lnk').write_bytes(b'unchanged')
    (game / 'private-test-setting.txt').write_bytes(b'unchanged')
    source = project / 'Assets/Scripts/Boot/Remix'
    replacements = {}
    for name, before, after in (
        ('Profile/Edition.cs', 'Version = "' + meta['version'] + '"', 'Version = "0.0.1"'),
        ('Proof/PlayerProof.cs', 'if(proof==null) return;', 'if(proof==null || DriveUpdate()) return;'),
        ('UI/Distribution.cs', 'if(!Testing && Installed && session==null', 'if(Testing && Installed && session==null'),
    ):
        original = source / name
        temp = work / original.name
        temp.write_text(change(original.read_text(encoding='utf-8-sig'), before, after), encoding='utf-8-sig')
        replacements[quoted(original.relative_to(project).as_posix())] = quoted(temp)
    # Reuse the real compiler response file including the exact player references.
    response, = (project / 'Library/Bee/artifacts').glob('*P.dag/Ac.Boot.rsp')
    opts = response.read_text(encoding='utf-8-sig').splitlines()
    check(all(key in opts for key in replacements), 'Unexpected player compilation inputs')
    opts = [replacements.get(arg, arg) for arg in opts
            if not arg.startswith(('-out:', '-refout:', '-analyzer:', '/additionalfile:'))]
    dll = game / (TITLE + '_Data/Managed/Ac.Boot.dll')
    opts.extend([quoted(Path(__file__).with_name('UpdateDriver.cs').resolve()), '-out:' + quoted(dll)])
    args = work / 'previous.rsp'
    args.write_text('\n'.join(opts), encoding='utf-8-sig')
    subprocess.run([compiler, '/noconfig', '@' + str(args)], cwd=project, check=True)

    program = (UPDATER / 'Program.cs').read_text(encoding='utf-8-sig')
    if scenario == 'offline':
        begin, end = program.index('var request=WebRequest.'), program.index('        static Release Latest()')
        program = program[:begin] + '''
            System.Threading.Thread.Sleep(1800);
            throw new WebException("simulated offline", WebExceptionStatus.ConnectFailure);
        }
''' + program[end:]
    elif scenario != 'live':
        begin, end = program.index('var request=WebRequest.'), program.index('        static Release Latest()')
        # Feed signed bytes in small chunks at a deterministic rate, so cancel
        # and partial-progress checks work on machines with very fast disks.
        program = program[:begin] + '''
            bool installer=url.EndsWith("/"+Edition.Installer);
            string source=Path.Combine(''' + cs_literal(release) + ''',installer?Edition.Installer:Edition.Manifest);
            using(var stream=File.OpenRead(source)) {
                var bytes=new byte[65536];
                int n;
                while((n=stream.Read(bytes,0,bytes.Length))>0) {
                    if(stream.Position>limit) throw new IOException("too large");
                    if(installer) System.Threading.Thread.Sleep(5);
                    ''' + ('if(installer && stream.Position==stream.Length) bytes[0]^=1;' if scenario == 'corrupt' else '') + '''
                    output.Write(bytes,0,n);
                    changed?.Invoke(stream.Position);
                }
                return stream.Position;
            }
        }
''' + program[end:]
    if scenario == 'rollback':
        program = change(program, 'var game=Path.Combine(folder,Release.Game);',
                         'if(args.StartsWith("-acUpdated ")) throw new IOException("simulated boot failure");\n'
                         '            var game=Path.Combine(folder,Release.Game);')
    replay = work / 'after'
    replay.mkdir()
    flags = ' -proofMute 1 -proofMenus 1 -screen-width 1280 -screen-height 720 -screen-fullscreen 0' + \
            ' -remixProof ' + quoted(replay) + ' -logFile ' + quoted(replay / 'player.log')
    program = change(program, 'Path.Combine(game,Release.Exe),args)',
                     'Path.Combine(game,Release.Exe),args+' + cs_literal(flags) + ')')
    program = change(program, 'WorkingDirectory=game,UseShellExecute=false',
                     'WorkingDirectory=game,WindowStyle=ProcessWindowStyle.Hidden,UseShellExecute=false')
    (work / 'Program.cs').write_text(program, encoding='utf-8-sig')
    subprocess.run([compiler, '/nologo', '/optimize+', '/target:exe', '/codepage:65001', '/platform:x64',
                    '/langversion:latest', '/r:System.Runtime.Serialization.dll', '/r:System.Windows.Forms.dll',
                    '/resource:' + str(UPDATER / 'public.xml') + ',release.pub', '/out:' + str(game / 'ac_update.exe'),
                    str(work / 'Program.cs'), str(work / 'Edition.cs'), str(UPDATER / 'Manifest.cs'),
                    str(UPDATER / 'Installer.cs')], check=True)
    return record, game, dll


def exercise(opt):
    work = opt.output.resolve()
    record, game, assembly = prepare(opt.package.resolve(), opt.release.resolve(), work, opt.compiler, opt.scenario)
    original = sha(assembly)
    before = work / 'before'
    before.mkdir()
    log = before / 'player.log'
    startup = subprocess.STARTUPINFO()
    startup.dwFlags |= subprocess.STARTF_USESHOWWINDOW
    startup.wShowWindow = subprocess.SW_HIDE
    with subprocess.Popen([str(game / (TITLE + '.exe')), '-screen-width', '1280', '-screen-height', '720',
                           '-screen-fullscreen', '0', '-proofMute', '1', '-proofCheck', '1',
                           '-remixProof', str(before), '-proofUpdate', opt.scenario, '-logFile', str(log)],
                          stdout=subprocess.DEVNULL, stderr=subprocess.STDOUT, cwd=game,
                          creationflags=subprocess.CREATE_NO_WINDOW, startupinfo=startup) as old:
        try:
            code = old.wait(timeout=930 if opt.scenario == 'live' else 210)
        except subprocess.TimeoutExpired:
            old.kill()
            raise
    lines = log.read_text(encoding='utf-8-sig')
    for line in lines.splitlines():
        if '[update-proof]' in line or 'Exception:' in line:
            print(line, flush=True)
    install = game.parent
    check(code == 0 and 'Exception:' not in lines, f'Game update failed {code}. See {log}')
    if opt.scenario == 'offline':
        check('[update-proof] offline fight 暂时无法连接 GitHub' in lines, 'Single player unavailable')
        check(sha(assembly) == original and not list(install.glob('.ac-update-*')), 'Unexpected update')
        print('PASS offline single player during a failed background update check')
        return
    check('[update-proof] confirmed' in lines, 'Missing player confirmation')
    success = opt.scenario in ('install', 'live')
    restart = success or opt.scenario == 'rollback'
    until = time.monotonic() + 120
    while time.monotonic() < until:
        done = list(install.glob('.ac-update-*/done'))
        after = work / 'after/player.log'
        if done and (not restart or (after.exists() and '[proof] menus complete' in after.read_text(encoding='utf-8-sig'))):
            break
        time.sleep(.5)
    else:
        raise TimeoutError('Missing updater cleanup marker or restart')
    if success:
        check((done[0].parent / 'booted').read_text() == record['version'], 'Boot version')
        check(all(sha(install / row['path']) == row['sha256'] for row in record['files']), 'Installed hashes')
    elif opt.scenario == 'rollback':
        check(sha(assembly) == original and '[update-proof] recovered 0.0.1' in after.read_text(encoding='utf-8-sig'),
              'Original version did not restart after a boot failure')
        check(not (done[0].parent / 'booted').exists(), 'Unexpected receipt for a failed launch')
    else:
        check(sha(assembly) == original and not after.exists(), 'Previous game modified')
        check('[update-proof] received' in lines, 'No partial progress')
        check(('[update-proof] cancelled' if opt.scenario == 'cancel' else '[update-proof] stopped') in lines, 'Failure mode')
    check((game / 'private-test-setting.txt').read_bytes() == b'unchanged', 'Extra configuration')
    check((install / '游戏说明/卸载游戏.lnk').read_bytes() == b'unchanged', 'Shortcut')
    check(not list(install.glob('.ac-update-*/original')), 'Unresolved backup')
    print('PASS player → updater →', opt.scenario, 'settings and shortcuts preserved')


if __name__ == '__main__':
    parser = argparse.ArgumentParser()
    for name in ('package', 'release', 'output'):
        parser.add_argument(name, type=Path)
    parser.add_argument('compiler')
    parser.add_argument('scenario', choices=['offline', 'cancel', 'corrupt', 'rollback', 'install', 'live'])
    exercise(parser.parse_args())
