"""Build a single Chinese Windows installer from a verified game directory."""
import argparse
import hashlib
import json
import os
from pathlib import Path
import re
import shutil
import subprocess

from PIL import Image, ImageDraw, ImageFont, ImageOps

NAVY = '#12172b'
YELLOW = '#ffd23e'
MINT = '#45f2db'
CREAM = '#fff9e9'
SUB = '#bfcbdf'
LANCZOS = Image.Resampling.LANCZOS
GAME = '陈sir Vs 羊问界'
GUIDE = '联机图解.png'


def require(ok, message):
    if not ok:
        raise ValueError(message)


def sha(file):
    return hashlib.sha256(file.read_bytes()).hexdigest()


def check_messages(compiler, translation):
    # Inno falls back to English for missing messages. Reject drift on upgrade.
    def read(path):
        return dict(line.split('=', 1) for line in path.read_text(encoding='utf-8-sig').splitlines()
                    if '=' in line and not line.startswith(';'))

    def tokens(message):
        return sorted(re.findall(r'%[0-9]|\[[a-z/]+\]', message))

    translated = read(translation)
    for key, message in read(compiler.with_name('Default.isl')).items():
        require(key in translated and (not message or translated[key]), 'Missing message: ' + key)
        require(tokens(translated[key]) == tokens(message), 'Placeholder mismatch: ' + key)
        require(not re.search('[a-zA-Z]{3}', message) or message != translated[key],
                'Untranslated message: ' + key)


def region(image, box):
    return image.crop(tuple(round(f * n) for f, n in zip(box, image.size * 2)))


def paint(home, out):
    # This artwork is made from the actual boot scene of this build.
    wizard = ImageOps.fit(region(home, (.43, .02, .927, 1)), (492, 942), LANCZOS,
                          centering=(.485, .48))
    wizard.save(out / 'wizard.bmp')
    face = ImageOps.fit(region(home, (.49, .204, .816, .8)), (512, 512), LANCZOS)
    icon = Image.new('RGBA', (576, 576))
    d = ImageDraw.Draw(icon)
    d.rounded_rectangle((0, 0, 575, 575), 138, fill=NAVY)
    d.rounded_rectangle((13, 13, 562, 562), 125, fill=YELLOW)
    mask = Image.new('L', (512, 512))
    ImageDraw.Draw(mask).rounded_rectangle((0, 0, 511, 511), 104, 255)
    icon.paste(face, (32, 32), mask)
    icon.save(out / '游戏文件' / 'chen.ico', sizes=[(s, s) for s in (16, 24, 32, 48, 64, 128, 256)])
    mini = Image.new('RGB', icon.size, 'white')
    mini.paste(icon, (0, 0), icon)
    mini.resize((165, 165), LANCZOS).save(out / 'small.bmp')


def guide(home, frames, duel, path):
    log = (frames / 'player.log').read_text(encoding='utf-8-sig')
    require('[proof] online server=True' in log and '[proof] party=True' in log,
            'Use a completed online party run for the public guide')
    duel_log = (duel / 'player.log').read_text(encoding='utf-8-sig')
    require('[duel] online server=True' in duel_log and '[duel] PASS played=2' in duel_log,
            'Use a completed online duel for the public guide')
    im = Image.new('RGB', (1200, 1878), NAVY)
    d = ImageDraw.Draw(im)
    fonts = Path(os.environ['WINDIR']) / 'Fonts'

    def write(x, y, txt, size, color=CREAM, bold=True):
        font = ImageFont.truetype(str(fonts / ('msyhbd.ttc' if bold else 'msyh.ttc')), size)
        d.text((x, y), txt, font=font, fill=color, anchor='lt')

    def panel(src, box, xy, size, r=18):
        image = ImageOps.fit(region(src, box), size, LANCZOS)
        mask = Image.new('L', size)
        ImageDraw.Draw(mask).rounded_rectangle((0, 0, size[0]-1, size[1]-1), r, fill=255)
        im.paste(image, xy, mask)

    panel(home, (.44, .18, .928, .85), (689, 0), (511, 308), 0)
    d.polygon([(647, 0), (750, 0), (681, 309), (646, 309)], fill=NAVY)
    d.polygon([(749, 0), (763, 0), (694, 309), (680, 309)], fill=YELLOW)
    write(54, 48, GAME, 58, YELLOW)
    write(54, 143, '2–4 人合作   /   2–8 人对战', 39)
    write(54, 226, '选择相同的模式，用四位房码加入', 29, SUB, False)
    network = Image.open(frames / 'network.png').convert('RGB')
    lobby = Image.open(frames / 'lobby.png').convert('RGB')
    cards = [
        ('01', '房主建房', '选「联机组队」或「多人对战」', '填写昵称，点「创建房间」', '复制四位房码发给好友'),
        ('02', '好友加入', '和房主选择同一入口', '填写昵称，粘贴四位房码', '点「加入房间」'),
        ('03', '联机组队', '房主点「关卡与难度」', '确认选关后，全队核对设置', '每个人点「准备出发」'),
        ('04', '多人对战', '房主选地图，成员选队和职业', '红蓝人数相等，每队同职业最多 2 人', '每个人点「准备开战」'),
    ]
    for i, (n, heading, a, b, c) in enumerate(cards):
        y = 337 + 329 * i
        color = MINT if i == 1 else YELLOW
        d.rounded_rectangle((34, y, 1166, y + 304), 22, fill='#202942')
        write(69, y + 39, n, 39, color)
        write(144, y + 39, heading, 39)
        write(71, y + 121, a, 27, SUB, False)
        write(71, y + 176, b, 27, SUB, False)
        write(71, y + 231, c, 27, color)
        if i < 2:
            panel(network, (.180, .175, .820, .688), (556, y + 20), (586, 264))
            # Highlight the button the player needs, without changing the UI.
            x = 646 if i == 0 else 851
            d.rounded_rectangle((x, y + 225, x + 201, y + 281), 10, outline=color, width=3)
            if i == 1:
                d.rounded_rectangle((749, y + 136, 1050, y + 180), 8, outline=color, width=3)
        elif i == 3:
            room = Image.open(duel / 'room.png').convert('RGB')
            panel(room, (0, 0, 1, 1), (595, y + 10), (505, 284))
        else:
            panel(lobby, (.045, .056, .395, .197), (556, y + 20), (586, 126))
            panel(lobby, (.065, .657, .380, .785), (556, y + 155), (586, 129))
    write(60, 1680, '全员选「再来一局」直接重开，想换地图就选「返回房间」。', 28, CREAM)
    write(60, 1744, '空格跳跃     左 Ctrl 下蹲     C 闪避     F 职业技能     鼠标中键标点     Tab 对战计分板', 24, MINT)
    write(60, 1804, '房主离开后还能继续    /    断线后保留席位 30 秒    /    初始音量 1%', 24, SUB, False)
    im.save(path)


def main():
    parser = argparse.ArgumentParser()
    for flag in ('package', 'screens', 'output', 'compiler'):
        parser.add_argument('--' + flag, type=Path, required=True)
    opt = parser.parse_args()
    script = Path(__file__).resolve().with_name('setup.iss')
    check_messages(opt.compiler, script.with_name('zh-cn.isl'))
    meta = json.loads((opt.package / 'manifest.json').read_text(encoding='utf-8-sig'))
    commit = meta['build']['commit']
    require(re.fullmatch('[0-9a-f]{40}', commit) and meta['build']['channel'] in ('preview', 'release')
            and meta['build']['game'] == GAME, 'Use a committed Windows player')
    version = meta['build']['version']
    require(re.fullmatch(r'[0-9]+\.[0-9]+\.[0-9]+', version), 'Missing version')
    source = (opt.package / 'player').resolve()
    help_file = opt.package / '操作与联机说明.txt'
    require(sha(help_file) == meta['instructions'], 'Instructions changed')
    require({'online.cfg', 'version.json', GAME + '.exe', 'ac_server.exe', 'ac_update.exe'} <= meta['files'].keys(),
            'Incomplete runtime')
    out = opt.output.resolve()
    out.mkdir(parents=True, exist_ok=False)
    player = out / '游戏文件'
    docs = out / '游戏说明'
    docs.mkdir()
    player.mkdir()
    for item, expected in meta['files'].items():
        original = (source / item).resolve()
        target = (player / item).resolve()
        require(player in target.parents and source in original.parents and not target.exists(),
                'Invalid source or destination')
        require(target.suffix.lower() not in {'.acinvite', '.key', '.pem', '.cmd', '.pdb', '.log'},
                'Unexpected deployment file')
        target.parent.mkdir(parents=True, exist_ok=True)
        shutil.copyfile(original, target)
        require(sha(target) == expected, 'File changed: ' + item)
    require(json.loads((player / 'version.json').read_text(encoding='utf-8-sig')) == meta['build'],
            'Unexpected player version')
    shutil.copyfile(help_file, docs / help_file.name)
    home = Image.open(opt.screens / 'menus' / 'home.png').convert('RGB')
    paint(home, out)
    guide(home, opt.screens / 'duo' / 'seat-0', opt.screens / 'duel' / 'seat-0', docs / GUIDE)

    index = player / 'managed-files.txt'
    managed = [p.relative_to(out).as_posix() for base in (player, docs)
               for p in sorted(base.rglob('*')) if p.is_file()]
    index.write_text('\n'.join(managed) + '\n', encoding='utf-8')
    subprocess.run([str(opt.compiler.resolve()), '/Q', '/DEdition=' + version, '/DStaging=' + str(out),
                    '/DCommit=' + commit[:8], str(script)], check=True)
    setup = out / (GAME + '-安装包.exe')
    require(setup.is_file() and setup.stat().st_size > 10000000, 'Incomplete installer')
    files = {p.relative_to(out).as_posix(): sha(p) for base in (player, docs)
             for p in sorted(base.rglob('*')) if p.is_file()}
    result = dict(commit=commit, files=files, name=setup.name, sha256=sha(setup))
    (out / 'installed.json').write_text(json.dumps(result, ensure_ascii=False, indent=2), encoding='utf-8')
    print(setup.name, len(files), 'files. SHA-256', result['sha256'])


if __name__ == '__main__':
    main()
