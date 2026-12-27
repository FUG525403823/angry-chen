import assert from 'node:assert/strict';
import { spawnSync } from 'node:child_process';
import { copyFileSync, mkdirSync, mkdtempSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { treeFingerprint } from './codely-dependencies.mjs';

const root = resolve(dirname(fileURLToPath(import.meta.url)), '..');
const fixture = mkdtempSync(join(tmpdir(), 'ac-asset-summary-'));
try {
  mkdirSync(join(fixture, 'tools'));
  mkdirSync(join(fixture, 'client/Packages'), { recursive: true });
  copyFileSync(join(root, 'tools/check-assets.mjs'), join(fixture, 'tools/check-assets.mjs'));
  copyFileSync(join(root, 'tools/codely-dependencies.mjs'), join(fixture, 'tools/codely-dependencies.mjs'));
  const git = spawnSync('git', ['init', '--quiet'], { cwd: fixture, encoding: 'utf8' });
  assert.ifError(git.error);
  assert.equal(git.status, 0, git.stderr);
  for (const rejected of [0, 1, 2]) {
    const dependencies = { 'com.unity.ugui': '1.0.0' };
    for (let i = 0; i < rejected; i++) dependencies[`unapproved.fixture${i}`] = '1.0.0';
    writeFileSync(join(fixture, 'client/Packages/manifest.json'), JSON.stringify({ dependencies }));
    const result = spawnSync(process.execPath, ['tools/check-assets.mjs'], { cwd: fixture, encoding: 'utf8' });
    assert.ifError(result.error);
    assert.equal(result.status, rejected === 0 ? 0 : 1, result.stderr + result.stdout);
    assert.ok(result.stdout.includes(`Unity 依赖：${1 + rejected} 个，白名单内 1 个，白名单外 ${rejected} 个`));
    assert.equal([...result.stdout.matchAll(/含白名单外依赖：/g)].length, rejected);
    assert.ok(!result.stdout.includes('全部在官方白名单内'));
    console.log(`PASS check-assets dependency summary rejected=${rejected}`);
  }
  // Exercise a listing larger than 64 KiB and a non-ASCII name at the very end.
  mkdirSync(join(fixture, 'sources'));
  for (let i = 0; i < 720; i++) {
    writeFileSync(join(fixture, 'sources', String(i).padStart(3, '0') + '-'.repeat(82) + '.cs'), '// ok');
  }
  const last = 'sources/末尾 记录.cs';
  writeFileSync(join(fixture, last), 'invalid\0binary');
  const added = spawnSync('git', ['add', '--', 'sources'], { cwd: fixture, encoding: 'utf8' });
  assert.ifError(added.error);
  assert.equal(added.status, 0, added.stderr);
  writeFileSync(join(fixture, 'client/Packages/manifest.json'), '{"dependencies":{}}');
  for (const expected of [1, 0]) {
    if (!expected) writeFileSync(join(fixture, last), '// ok');
    const scan = spawnSync(process.execPath, ['tools/check-assets.mjs'], {
      cwd: fixture, encoding: 'utf8', timeout: 45000,
    });
    assert.ifError(scan.error);
    assert.equal(scan.status, expected, scan.stderr + scan.stdout);
    assert.ok(scan.stdout.includes('二进制嗅探 721 个'));
    assert.equal(scan.stdout.includes(last), expected === 1);
  }
  console.log('PASS check-assets reads the full tracked list and rejects a binary tail file');
  mkdirSync(join(fixture, 'vendor'));
  writeFileSync(join(fixture, 'vendor/package.json'), JSON.stringify({ name: 'cn.tuanjie.codely.bridge', version: '1.0.87' }));
  const fp = treeFingerprint(join(fixture, 'vendor'));
  const entry = { name: 'cn.tuanjie.codely.bridge', version: '1.0.87', manifestValue: '1.0.87', lockSource: 'registry', registry: 'https://packages.tuanjie.cn', path: 'vendor', files: fp.files, treeSha256: fp.sha256, dependencies: {} };
  writeFileSync(join(fixture, 'tools/codely-admission.json'), JSON.stringify({ schema: 1, scope: 'development-only-excluded-from-player', packages: [entry], additionalLock: {} }));
  writeFileSync(join(fixture, 'client/Packages/packages-lock.json'), JSON.stringify({ dependencies: { [entry.name]: { version: '1.0.87', source: 'registry', url: entry.registry } } }));
  for (const [name, version, expected] of [[entry.name, '1.0.87', 0], [entry.name, '1.0.88', 1], ['cn.unreviewed.package', '1.0.87', 1]]) {
    writeFileSync(join(fixture, 'client/Packages/manifest.json'), JSON.stringify({ dependencies: { 'com.unity.ugui': '1.0.0', [name]: version } }));
    const result = spawnSync(process.execPath, ['tools/check-assets.mjs'], { cwd: fixture, encoding: 'utf8' });
    assert.equal(result.status, expected, result.stderr + result.stdout);
    assert.equal(result.stdout.includes('开发工具精确准入：'), expected === 0);
    console.log(`PASS exact admission gate ${name}@${version} exit=${expected}`);
  }
} finally {
  rmSync(fixture, { recursive: true, force: true });
}
