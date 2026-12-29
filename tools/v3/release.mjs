// Ship the already tested Windows installer. The Linux runner never executes
// anything from the distribution ref, and never receives a signing key.
import { createHash, createPublicKey, verify } from 'node:crypto';
import { execFileSync } from 'node:child_process';
import { readFileSync, realpathSync, writeFileSync } from 'node:fs';
import { resolve, join, sep } from 'node:path';
import { fileURLToPath } from 'node:url';
import { setTimeout as delay } from 'node:timers/promises';

const repo = 'FUG525403823/angry-chen';
const root = fileURLToPath(new URL('../../', import.meta.url));
const manifest = 'angry-chen.manifest', setup = 'AngryChen-Setup.exe';
const assets = [manifest, setup];
const sha = data => createHash('sha256').update(data).digest('hex');
const check = (ok, reason) => { if (!ok) throw Error(reason); };
const git = (args, input) => execFileSync('git', args, {
  cwd: root, input, encoding: 'utf8', windowsHide: true
}).trim();
// Read version, publisher and notes from the exact Git object being tagged,
// including on Windows build hosts with uncommitted editor preferences.
const text = name => git(['show', 'HEAD:' + name]).replaceAll('\r', '');

function publisher() {
  const xml = text('tools/v3/updater/public.xml').trim();
  const parts = /^<RSAKeyValue><Modulus>([a-zA-Z0-9+/=]+)<\/Modulus><Exponent>([a-zA-Z0-9+/=]+)<\/Exponent><\/RSAKeyValue>$/.exec(xml);
  check(parts, 'Expected the public release identity');
  const key = createPublicKey({ format: 'jwk', key: {
    kty: 'RSA', n: Buffer.from(parts[1], 'base64').toString('base64url'),
    e: Buffer.from(parts[2], 'base64').toString('base64url')
  } });
  check(key.asymmetricKeyDetails.modulusLength === 3072, 'Wrong publisher key size');
  return key;
}

function signedRecord(bytes, key) {
  const envelope = bytes[manifest];
  check(envelope.length > 513 && envelope.length <= 1048576 && envelope[512] === 10, 'Invalid manifest');
  const sig = Buffer.from(envelope.subarray(0, 512).toString('ascii'), 'base64');
  const payload = envelope.subarray(513);
  check(sig.length === 384 && verify('RSA-SHA256', payload, key, sig), 'Invalid release signature');
  const record = JSON.parse(payload.toString('utf8'));
  check(record.format === 1 && /^[a-f0-9]{40}$/.test(record.commit), 'Wrong source commit');
  check(/^\d+\.\d+\.\d+$/.test(record.version), 'Wrong release version');
  check(bytes[setup].length === record.size && sha(bytes[setup]) === record.sha256, 'Installer SHA-256 mismatch');
  check(typeof record.notes === 'string' && record.notes.trim() && Array.isArray(record.files) &&
    record.files.some(item => item.path === '游戏文件/ac_update.exe'), 'Missing release metadata');
  return record;
}

export function verifyAssets(bytes, commit, tag, key = publisher()) {
  const record = signedRecord(bytes, key);
  check(record.commit === commit, 'Wrong source commit');
  check('v' + record.version === tag, 'Wrong release version');
  return record;
}

function load(dir) {
  return Object.fromEntries(assets.map(name => [name, readFileSync(join(dir, name))]));
}

function verifySource(bytes, commit, tag) {
  const record = verifyAssets(bytes, commit, tag);
  const notes = text('docs/v3/release-' + record.version + '.md');
  check(record.notes === notes, 'In-game release notes changed');
  return { bytes, record };
}

// Recheck an installed release while HEAD may already be a newer preview.
// This mode cannot stage or publish, and never writes to the installation.
export function verifyLocal(bytes, installation, key = publisher()) {
  const record = signedRecord(bytes, key);
  if (installation) {
    const base = realpathSync(installation);
    const seen = new Set();
    for (const item of record.files) {
      const path = item.path;
      check(typeof path === 'string' && /^(游戏文件|游戏说明)\//.test(path) &&
        !/[\\:]/.test(path) && path.split('/').every(p => p && p !== '.' && p !== '..') &&
        !seen.has(path.toLowerCase()), 'Unsafe or duplicate installed path');
      seen.add(path.toLowerCase());
      const absolute = realpathSync(join(base, path));
      check(absolute.startsWith(base + sep) && sha(readFileSync(absolute)) === item.sha256,
        'Installed file mismatch ' + path);
    }
  }
  return { bytes, record };
}

function revision() {
  const edition = text('client/Assets/Scripts/Boot/Remix/Profile/Edition.cs');
  const version = /const string Version = "(\d+\.\d+\.\d+)"/.exec(edition)?.[1];
  check(version && edition.includes('https://github.com/' + repo), 'Invalid edition');
  return { tag: 'v' + version, commit: git(['rev-parse', 'HEAD']) };
}

export function makeTree(bytes, command = git) {
  const rows = assets.map(name => {
    const oid = command(['hash-object', '-w', '--stdin'], bytes[name]);
    return '100644 blob ' + oid + '\t' + name;
  });
  return command(['mktree'], rows.join('\n') + '\n');
}

export function stage(bytes, tag, commit, command = git) {
  const tagRef = 'refs/tags/' + tag, branch = 'refs/heads/release-assets/' + tag;
  const remote = command(['remote', 'get-url', '--push', 'origin']);
  check(['git@github.com:' + repo + '.git', 'https://github.com/' + repo + '.git'].includes(remote), 'Wrong release repository');
  check(command(['ls-remote', 'origin', 'refs/heads/main', tagRef, branch]) === commit + '\trefs/heads/main',
    'Check remote main, existing tag or staging branch');
  // A short-lived parentless ref carries only the signed release assets.
  // No checkout, source index, source commit or user file is modified.
  const tree = makeTree(bytes, command);
  const payload = command(['commit-tree', tree, '-m', 'Release transport for ' + tag]);
  command(['push', '--atomic', '--force-with-lease=' + tagRef + ':', '--force-with-lease=' + branch + ':',
    'origin', commit + ':' + tagRef, payload + ':' + branch]);
  const refs = command(['ls-remote', 'origin', tagRef, branch]).split(/\r?\n/);
  check(refs.includes(commit + '\t' + tagRef) && refs.includes(payload + '\t' + branch), 'Remote release refs differ');
  return payload;
}

async function request(path, { method = 'GET', data, binary = false, raw = false } = {}) {
  const url = (binary ? 'https://uploads.github.com' : 'https://api.github.com') + '/repos/' + repo + path;
  const headers = {
    'User-Agent': 'AngryChen-Release', Authorization: 'Bearer ' + process.env.GH_TOKEN,
    Accept: raw ? 'application/octet-stream' : 'application/vnd.github+json'
  };
  if (data) headers['Content-Type'] = binary ? 'application/octet-stream' : 'application/json';
  // Retry only reads. Reconcile uncertain writes against the draft first.
  for (let attempt = 1; ; ++attempt) {
    let response;
    try {
      response = await fetch(url, { method, headers, body: data && (binary ? data : JSON.stringify(data)),
        signal: AbortSignal.timeout(90000) });
      check(response.ok, method + ' ' + path + ' HTTP ' + response.status);
      if (response.status === 204) return;
      return raw ? Buffer.from(await response.arrayBuffer()) : await response.json();
    } catch (err) {
      const code = response?.status;
      if (method !== 'GET' || attempt >= 3 ||
          (code && !response.ok && code < 500 && code !== 408 && code !== 429)) throw err;
      await delay(2000 * attempt);
    }
  }
}

export async function publish({ bytes, record }, api = request, sleep = delay) {
  const { commit, version } = record;
  const tag = 'v' + version;
  async function verifyRefs() {
    for (const ref of ['heads/main', 'tags/' + tag]) {
      const { object } = await api('/git/ref/' + ref);
      check(object.type === 'commit' && object.sha === commit, 'Release ref changed: ' + ref);
    }
  }
  await verifyRefs();
  const runs = await api('/actions/workflows/ci.yml/runs?branch=main&event=push&head_sha=' + commit);
  check(runs.workflow_runs.some(r => r.head_sha === commit && r.head_branch === 'main' &&
    r.event === 'push' && r.conclusion === 'success'), 'No successful main CI for this release');
  const name = '陈sir Vs 羊问界 ' + tag;
  const body = ['## Windows 64 位', '', '下载 **AngryChen-Setup.exe** 安装游戏。3.1.0 起可在主菜单确认更新。3.0.3 或与正式版同号的预览版请选择原目录覆盖安装，原有档案和键位会保留。',
    '', ...record.notes.split('\n').map(line => line.replace(/^• /, '- ')), '',
    '[查看操作说明](https://github.com/' + repo + '/blob/' + tag + '/docs/v3/play.md) · [公开反馈](https://github.com/' + repo + '/issues)',
    '', '安装包 SHA-256', '', '    ' + record.sha256].join('\n');
  const lookup = async () => (await api('/releases?per_page=100')).find(r => r.tag_name === tag);
  function validate(draft) {
    // GitHub ignores target_commitish for existing tags. The two immutable
    // commit checks above and immediately before publishing bind the assets.
    check(draft.draft && draft.tag_name === tag && Number.isSafeInteger(draft.id) &&
      [commit, 'main'].includes(draft.target_commitish) && draft.name === name &&
      draft.body?.replaceAll('\r', '') === body, 'Refusing to change an existing published or unrelated release');
    check(draft.assets.every(a => assets.includes(a.name)) &&
      new Set(draft.assets.map(a => a.name)).size === draft.assets.length, 'Unrecognized draft asset');
    return draft;
  }
  let draft = await lookup();
  if (!draft) {
    try {
      draft = await api('/releases', { method: 'POST', data: {
        tag_name: tag, target_commitish: commit, draft: true, name, body
      } });
    } catch (err) {
      await sleep(2000);
      draft = await lookup();
      if (!draft) throw err;
    }
  }
  validate(draft);
  const base = '/releases/' + draft.id;
  const checked = new Map();
  for (const filename of assets) {
    let item = draft.assets.find(a => a.name === filename);
    for (let attempt = 1; attempt <= 3; ++attempt) {
      // A failed GitHub upload may leave an empty "starter". Never remove a
      // completed asset or anything belonging to another draft.
      if (item?.state === 'starter' && item.size === 0 && Number.isSafeInteger(item.id)) {
        await api('/releases/assets/' + item.id, { method: 'DELETE' });
        item = null;
      }
      if (item) break;
      try {
        item = await api(base + '/assets?name=' + filename,
          { method: 'POST', data: bytes[filename], binary: true });
        break;
      } catch (err) {
        await sleep(attempt * 2000);
        draft = validate(await api(base));
        check(base === '/releases/' + draft.id, 'Unexpected draft id');
        item = draft.assets.find(a => a.name === filename);
        if (attempt === 3 && !item) throw err;
      }
    }
    check(item.name === filename && Number.isSafeInteger(item.id) && item.state === 'uploaded' &&
      item.size === bytes[filename].length, 'Incomplete asset ' + filename);
    const downloaded = await api('/releases/assets/' + item.id, { raw: true });
    check(downloaded.equals(bytes[filename]), 'Draft round-trip mismatch for ' + filename);
    checked.set(filename, item.id);
  }
  await verifyRefs();
  const current = validate(await api(base));
  check(base === '/releases/' + current.id && current.assets.length === 2 &&
    current.assets.every(a => checked.get(a.name) === a.id && a.state === 'uploaded' &&
      a.size === bytes[a.name].length), 'Draft changed before publication');
  const result = await api(base, { method: 'PATCH', data: {
    name, body, draft: false, prerelease: false, make_latest: 'true'
  } });
  check(!result.draft && !result.prerelease && result.tag_name === tag && result.assets.length === 2, 'Publication failed');
  return result.html_url;
}

const options = timeout => ({ signal: AbortSignal.timeout(timeout),
  headers: { 'User-Agent': 'AngryChen-Verify', 'Cache-Control': 'no-cache' } });

async function latest(tag, read, timeout) {
  const response = await read('https://api.github.com/repos/' + repo + '/releases/latest', options(timeout));
  check(response.ok, 'Latest release HTTP ' + response.status);
  const release = await response.json();
  check(release.draft === false && release.prerelease === false && release.tag_name === tag &&
    Array.isArray(release.assets) && release.assets.length === assets.length, 'Latest published tag or asset count differs');
  return release;
}

// One small response. A missing digest, an old listing or a network error
// never counts as success and never triggers a hidden full download.
export async function checkQuick({ bytes, record }, read = fetch) {
  const release = await latest('v' + record.version, read, 8000);
  for (const name of assets) {
    const item = release.assets.find(a => a.name === name);
    const digest = name === setup ? record.sha256 : sha(bytes[manifest]);
    check(item?.state === 'uploaded' && item.size === bytes[name].length && item.digest === 'sha256:' + digest,
      'Latest asset size, state or digest missing or different: ' + name);
  }
  return release.html_url;
}

// Exercise the two actual public URLs once per release, on the GitHub runner.
// A separate read-only job can be retried without repeating publication.
export async function downloadPublic(tag, read = fetch) {
  const release = await latest(tag, read, 30000);
  const bytes = {};
  for (const name of assets) {
    const item = release.assets.find(a => a.name === name);
    check(item?.state === 'uploaded' && Number.isSafeInteger(item.size) && item.size > 0 &&
      item.size <= (name === manifest ? 1048576 : 2147483648), 'Public asset metadata mismatch ' + name);
    const via = name === manifest ? 'latest/download' : 'download/' + tag;
    const asset = await read('https://github.com/' + repo + '/releases/' + via + '/' + name,
      options(name === setup ? 900000 : 120000));
    check(asset.ok, 'Public download HTTP ' + asset.status);
    bytes[name] = Buffer.from(await asset.arrayBuffer());
    check(bytes[name].length === item.size, 'Public download differs ' + name);
  }
  return { bytes, url: release.html_url };
}

export async function checkPublic({ bytes, record }, read = fetch) {
  const result = await downloadPublic('v' + record.version, read);
  for (const name of assets) check(result.bytes[name].equals(bytes[name]), 'Public download differs ' + name);
  return result.url;
}

async function main() {
  const [mode, dir, ...args] = process.argv.slice(2);
  if (mode === 'quick') {
    const start = performance.now();
    const offline = args.at(-1) === '--offline';
    if (offline) args.pop();
    check(dir && !dir.startsWith('--') && args.length <= 1 && !args[0]?.startsWith('--'),
      'Usage: release.mjs quick <signed directory> [installation] [--offline]');
    const verified = verifyLocal(load(dir), args[0]);
    const { version, commit, files } = verified.record;
    console.log('Verified local signature and installer', version, commit,
      args[0] ? 'and ' + files.length + ' installed files' : '');
    if (!offline) console.log('Latest matches both asset digests', await checkQuick(verified));
    console.log(offline ? 'Offline only.' : 'One metadata request.', 'No installer downloaded.',
      Math.round(performance.now() - start) + ' ms');
    return;
  }
  const { commit, tag } = revision();
  if (mode === 'public' && !dir) {
    const result = await downloadPublic(tag);
    verifySource(result.bytes, commit, tag);
    console.log('Verified public downloads, signature, commit and notes', result.url);
    return;
  }
  check(['check', 'stage', 'publish', 'public'].includes(mode) && dir, 'Usage: release.mjs check|stage|publish|public|quick <signed directory>');
  const verified = verifySource(load(dir), commit, tag);
  console.log('Verified', tag, commit, verified.record.sha256);
  if (mode === 'stage') console.log('Staged', tag, commit, 'transport', stage(verified.bytes, tag, commit));
  if (mode === 'public') console.log('Verified both public downloads', await checkPublic(verified));
  if (mode === 'publish') {
    const env = process.env;
    check(env.GITHUB_REPOSITORY === repo && env.GITHUB_REF === 'refs/tags/' + tag &&
      env.GITHUB_SHA === commit && env.GITHUB_ACTIONS === 'true' && env.GH_TOKEN, 'Publish only from the official tag');
    const url = await publish(verified);
    console.log(url);
    if (env.GITHUB_STEP_SUMMARY) writeFileSync(env.GITHUB_STEP_SUMMARY, 'Published [' + tag + '](' + url + ')\n');
  }
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) await main();
