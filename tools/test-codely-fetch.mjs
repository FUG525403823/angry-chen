import assert from 'node:assert/strict';
import { createHash } from 'node:crypto';
import { downloadArchive } from './codely-fetch.mjs';

const bytes = Buffer.from('download fixture');
const entry = {
  name: 'cn.tuanjie.ai.generators', version: '1.0.27',
  archive: { kind: 'zip', url: 'https://official.invalid/archive.zip', sha256: createHash('sha256').update(bytes).digest('hex') }
};
const interrupted = new TypeError('fetch failed', { cause: Object.assign(Error('connection reset'), { code: 'ECONNRESET' }) });
const ok = () => new Response(bytes);
async function check(outcomes, waits, error) {
  const delays = [], warnings = [], signals = [];
  const run = downloadArchive(entry, {
    request: async (url, { signal }) => {
      assert.equal(url, entry.archive.url);
      assert(!signals.includes(signal));
      signals.push(signal);
      const next = outcomes[signals.length - 1];
      if (next instanceof Error) throw next;
      return next;
    },
    sleep: async ms => delays.push(ms),
    warn: message => warnings.push(message)
  });
  if (error) await assert.rejects(run, error);
  else assert.deepEqual(await run, { data: bytes, digest: entry.archive.sha256 });
  assert.equal(signals.length, outcomes.length);
  assert.deepEqual(delays, waits);
  assert.equal(warnings.length, waits.length);
  for (const message of warnings) assert.match(message, /cn\.tuanjie\.ai\.generators@1\.0\.27 \(official\.invalid\) attempt [12]\/3/);
  return warnings;
}

await check([ok()], []);
const log = await check([interrupted, { ok: true, async arrayBuffer() { throw interrupted; } }, ok()], [2000, 4000]);
assert.match(log[0], /ECONNRESET connection reset/);
await check([new DOMException('timed out', 'TimeoutError'), ok()], [2000]);
await check([new Response(null, { status: 408 }), new Response(null, { status: 503 }), ok()], [2000, 4000]);
await check([new Response(null, { status: 429, headers: { 'Retry-After': '120' } }), ok()], [15000]);
await check([interrupted, interrupted, interrupted], [2000, 4000], /attempt 3\/3: fetch failed ECONNRESET/);
await check([new Response(null, { status: 404 })], [], /HTTP 404/);
await check([new TypeError('fetch failed', { cause: Object.assign(Error('TLS'), { code: 'CERT_HAS_EXPIRED' }) })], [], /CERT_HAS_EXPIRED/);
await check([new Response('different content')], [], /digest changed/);
await assert.rejects(downloadArchive({ ...entry, archive: { ...entry.archive, url: 'http://invalid' } },
  { request: () => assert.fail('invalid archive must fail before networking') }), /Invalid official/);
console.log('PASS bounded archive retries, body interruption, HTTP policy, TLS and integrity failures');
