import assert from 'node:assert/strict';
import { execFileSync } from 'node:child_process';
import { createHash, generateKeyPairSync, sign } from 'node:crypto';
import { mkdirSync, mkdtempSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { checkPublic, checkQuick, downloadPublic, makeTree, publish, stage, verifyAssets, verifyLocal } from './release.mjs';

const { privateKey, publicKey } = generateKeyPairSync('rsa', { modulusLength: 3072 });
const file = 'AngryChen-Setup.exe', manifest = 'angry-chen.manifest';
const installer = Buffer.from([0, 10, 13, 10, 25, 171, 255]);
const commit = 'a'.repeat(40), tag = 'v3.1.0';
const digest = data => createHash('sha256').update(data).digest('hex');
const record = {
  format: 1, version: tag.slice(1), commit, size: installer.length,
  sha256: digest(installer),
  notes: '• 离线测试', files: [{ path: '游戏文件/ac_update.exe', sha256: digest('updater') }]
};
const payload = Buffer.from(JSON.stringify(record));
const signature = sign('RSA-SHA256', payload, privateKey).toString('base64');
const envelope = Buffer.concat([Buffer.from(signature + '\n'), payload]);
const bytes = { [manifest]: envelope, [file]: installer };
assert.deepEqual(verifyAssets(bytes, commit, tag, publicKey), record);
assert.throws(() => verifyAssets(bytes, 'b'.repeat(40), tag, publicKey), /commit/);
assert.throws(() => verifyAssets(bytes, commit, 'v3.1.1', publicKey), /version/);
assert.throws(() => verifyAssets({ ...bytes, [file]: Buffer.from('changed') }, commit, tag, publicKey), /SHA-256/);
assert.throws(() => verifyAssets(bytes, commit, tag), /signature/);
const tampered = Buffer.from(envelope);
tampered[tampered.length - 1] ^= 1;
assert.throws(() => verifyAssets({ ...bytes, [manifest]: tampered }, commit, tag, publicKey), /signature/);

// The installed release can predate the local branch. Re-read every signed
// file, never a previous "pass" marker, and make just one metadata request.
const install = mkdtempSync(join(tmpdir(), 'ac-quick-'));
try {
  mkdirSync(join(install, '游戏文件'));
  const path = join(install, record.files[0].path);
  writeFileSync(path, 'updater');
  const local = verifyLocal(bytes, install, publicKey);
  assert.deepEqual(local.record, record);
  assert.throws(() => verifyLocal({ ...bytes, [manifest]: tampered }, install, publicKey), /signature/);
  assert.throws(() => verifyLocal({ ...bytes, [file]: Buffer.alloc(installer.length) }, install, publicKey), /SHA-256/);
  writeFileSync(path, 'changed');
  assert.throws(() => verifyLocal(bytes, install, publicKey), /Installed file mismatch/);
  for (const mode of ['valid', 'missing', 'changed', 'manifest', 'draft', 'old', 'preview', 'size',
                       'state', 'duplicate', 'missing-asset', 'http', 'offline']) {
    let count = 0;
    const result = checkQuick(local, async (url, options) => {
      ++count;
      assert.equal(url, 'https://api.github.com/repos/FUG525403823/angry-chen/releases/latest');
      assert(!options.headers.Authorization && options.signal instanceof AbortSignal);
      const items = Object.entries(bytes).map(([name, data]) =>
        ({ name, size: data.length, state: 'uploaded', digest: 'sha256:' + digest(data) }));
      if (mode === 'offline') throw Error('offline');
      if (mode === 'http') return new Response(null, { status: 503 });
      if (mode === 'missing') delete items[1].digest;
      if (mode === 'changed') items[1].digest = items[0].digest;
      if (mode === 'manifest') items[0].digest = items[1].digest;
      if (mode === 'size') ++items[1].size;
      if (mode === 'state') items[1].state = 'starter';
      if (mode === 'duplicate') items[1] = items[0];
      if (mode === 'missing-asset') items.pop();
      return Response.json({ html_url: 'published', draft: mode === 'draft', prerelease: mode === 'preview',
        tag_name: mode === 'old' ? 'v3.0.3' : tag, assets: items });
    });
    if (mode === 'valid') assert.equal(await result, 'published');
    else await assert.rejects(result, /Latest|offline/);
    assert.equal(count, 1);
  }
} finally { rmSync(install, { recursive: true, force: true }); }
console.log('PASS local installation, signed package and one-request Latest check without redownloading');

// Verify a detached transport tree, including binary bytes and the single LF.
const directory = mkdtempSync(join(tmpdir(), 'ac-release-git-'));
try {
  const git = (args, input) => execFileSync('git', args, { cwd: directory, input, stdio: 'pipe', windowsHide: true });
  git(['init', '--bare', '-q']);
  const tree = makeTree(bytes, (args, input) => git(args, input).toString().trim());
  assert.deepEqual(git(['ls-tree', '--name-only', tree]).toString().trim().split('\n'), [file, manifest]);
  for (const name of [file, manifest]) assert.deepEqual(git(['cat-file', 'blob', tree + ':' + name]), bytes[name]);
  // Push to a disposable, local-only remote. The production resolver is the
  // only call that is mocked. Exercise the actual Git leases and atomic push.
  const remote = join(directory, 'remote.git');
  git(['init', '--bare', '-q', remote]);
  git(['remote', 'add', 'origin', remote]);
  git(['config', 'user.name', 'Test']);
  git(['config', 'user.email', 'test@example.invalid']);
  git(['config', 'commit.gpgsign', 'false']);
  const local = (args, input) => args[0] === 'remote' ? 'git@github.com:FUG525403823/angry-chen.git' :
    git(args, input).toString().trim();
  const source = local(['commit-tree', local(['mktree'], ''), '-m', 'Synthetic source']);
  git(['push', '-q', 'origin', source + ':refs/heads/main']);
  assert.throws(() => stage(bytes, tag, commit, local), /remote main/);
  const transport = stage(bytes, tag, source, local);
  assert.throws(() => stage(bytes, tag, source, local), /existing tag/);
  const ref = 'refs/heads/release-assets/' + tag;
  assert.equal(local(['--git-dir', remote, 'rev-parse', ref]), transport);
  assert.equal(local(['--git-dir', remote, 'rev-parse', 'refs/tags/' + tag]), source);
  assert.equal(local(['--git-dir', remote, 'rev-parse', ref + '^{tree}']), tree);
  assert.equal(local(['--git-dir', remote, 'rev-list', '--count', ref]), '1');
  assert.equal(local(['--git-dir', remote, 'rev-parse', 'refs/heads/main']), source);
} finally { rmSync(directory, { recursive: true, force: true }); }

let priorDraft;
async function exercise(mode) {
  const calls = [], uploaded = new Map();
  const draft = { ...priorDraft, id: 7, tag_name: tag, target_commitish: commit, draft: true, assets: [] };
  async function api(path, { method = 'GET', data, raw } = {}) {
    calls.push(method + ' ' + path);
    if (path.startsWith('/git/ref/')) {
      const changed = mode === 'moved' && path.endsWith(tag) && calls.filter(v => v === 'GET ' + path).length === 2;
      return { object: { type: 'commit', sha: changed ? 'b'.repeat(40) : commit } };
    }
    if (path.startsWith('/actions/')) return { workflow_runs: [
      { head_sha: commit, head_branch: mode === 'wrong-branch' ? 'other' : 'main',
        event: 'push', conclusion: mode === 'failed-ci' ? 'failure' : 'success' }
    ] };
    if (path.startsWith('/releases?')) {
      if (mode === 'published') return [{ ...draft, draft: false }];
      if (mode === 'draft-disconnect' && calls.includes('POST /releases')) return [draft];
      if (mode === 'unrelated') return [{ ...draft, body: 'other release' }];
      if (mode === 'extra') return [{ ...draft, assets: [{ name: 'unknown' }] }];
      if (mode === 'starter') {
        draft.assets.push({ id: 33, name: manifest, size: 0, state: 'starter' });
        return [draft];
      }
      if (mode === 'resume') {
        draft.assets.push({ id: 20, name: manifest, size: envelope.length, state: 'uploaded' });
        uploaded.set(20, envelope);
        return [draft];
      }
      return [];
    }
    if (path === '/releases') {
      assert.equal(method, 'POST');
      assert.equal(data.draft, true);
      assert.equal(data.target_commitish, commit);
      assert(data.body.includes(record.sha256));
      Object.assign(draft, data);
      priorDraft = { ...draft, assets: [] };
      if (mode === 'draft-disconnect') throw Error('disconnected after draft creation');
      if (mode === 'branch-target') draft.target_commitish = 'main';
      return draft;
    }
    if (path === '/releases/7' && method === 'GET') {
      if (mode === 'changed') draft.assets[0].id++;
      return draft;
    }
    if (path.startsWith('/releases/7/assets?name=')) {
      const name = path.split('=')[1];
      assert.equal(method, 'POST');
      assert.deepEqual(data, bytes[name]);
      if (mode === 'retry' && calls.filter(v => v === 'POST ' + path).length === 1) throw Error('disconnected');
      const item = { name, id: uploaded.size + 20, size: data.length, state: 'uploaded' };
      uploaded.set(item.id, data);
      draft.assets.push(item);
      if (mode === 'after-upload') throw Error('disconnected after upload');
      return item;
    }
    if (path.startsWith('/releases/assets/')) {
      if (method === 'DELETE') {
        assert.equal(mode, 'starter');
        assert.equal(path, '/releases/assets/33');
        draft.assets.shift();
        return;
      }
      assert(raw);
      if (mode === 'mismatch') return Buffer.from('broken');
      return uploaded.get(Number(path.split('/').at(-1)));
    }
    assert.equal(method, 'PATCH');
    assert.equal(path, '/releases/7');
    assert.equal(data.make_latest, 'true');
    assert.equal(data.draft, false);
    assert.equal(uploaded.size, 2);
    return { ...draft, ...data, html_url: 'published' };
  }
  const job = publish({ bytes, record }, api, async () => {});
  const errors = { 'failed-ci': /successful main CI/, 'wrong-branch': /successful main CI/,
    published: /existing published/, unrelated: /unrelated/, moved: /ref changed/,
    changed: /Draft changed/, extra: /Unrecognized/, mismatch: /round-trip/ };
  if (mode in errors) {
    await assert.rejects(job, errors[mode]);
    assert(!calls.some(line => line.startsWith('PATCH')));
  } else {
    assert.equal(await job, 'published');
    assert.equal(calls.filter(line => line.startsWith('PATCH')).length, 1);
  }
}
for (const mode of ['normal', 'failed-ci', 'wrong-branch', 'published', 'unrelated', 'extra', 'mismatch',
  'changed', 'moved', 'resume', 'starter', 'retry', 'draft-disconnect', 'after-upload', 'branch-target']) await exercise(mode);
for (const mode of ['valid', 'stale', 'wrong-bytes']) {
  const read = async (url, options) => {
    assert(!options.headers.Authorization);
    if (url.endsWith('/releases/latest')) return Response.json({
      html_url: 'published', draft: false, prerelease: false, tag_name: mode === 'stale' ? 'v3.0.3' : tag,
      assets: Object.entries(bytes).map(([name, data]) => ({ name, size: data.length, state: 'uploaded' }))
    });
    if (url.endsWith('/releases/latest/download/' + manifest)) return new Response(envelope);
    assert(url.endsWith('/releases/download/' + tag + '/' + file));
    return new Response(mode === 'wrong-bytes' ? Buffer.alloc(installer.length) : installer);
  };
  const result = checkPublic({ bytes, record }, read);
  if (mode === 'valid') {
    assert.equal(await result, 'published');
    const downloaded = await downloadPublic(tag, read);
    assert.deepEqual(verifyAssets(downloaded.bytes, commit, tag, publicKey), record);
  }
  else await assert.rejects(result, /Latest published|Public download/);
}
console.log('PASS release signature, git byte preservation, CI gate, draft recovery, readback and publication');
