// Build both protocol-4 data tables. CI checks the committed copies byte-for-byte.
import fs from 'node:fs';
import { createHash } from 'node:crypto';
import assert from 'node:assert/strict';

const d = JSON.parse(fs.readFileSync('content/remix.json', 'utf8'));
const revision = createHash('sha256').update(JSON.stringify(d)).digest('hex').slice(0, 8);
const nums = ['protocol', 'hz', 'dashTicks', 'dashCooldown', 'dashMeters', 'walk', 'sprint'];
assert.equal(d.protocol, 4);
assert.equal(d.hz, 50);
assert.equal(d.weapons.length, 3);
const fields = ['clip', 'reserve', 'interval', 'reload', 'damage', 'pellets', 'spread', 'range'];
const cap = s => s[0].toUpperCase() + s.slice(1);
const literal = v => {
  assert(Number.isFinite(v));
  return Number.isInteger(v) ? String(v) : v+'f';
};
const header = '// Generated from content/remix.json by node tools/remix-content.mjs.\n';
let cpp = header + '#pragma once\n#include <array>\n#include <cstdint>\nnamespace ac::remix {\n' +
  'inline constexpr std::uint32_t kContent = 0x'+revision+'u;\n';
let cs = header + 'namespace Ac.Remix {\ninternal static class Data {\n    public const uint Content = 0x'+revision+'u;\n';
for (const key of nums) {
  const type = ['walk','sprint'].includes(key) ? 'float' : 'int';
  const tail = cap(key)+' = '+literal(d[key])+';\n';
  cpp += 'inline constexpr '+type+' k'+tail;
  cs += '    public const '+type+' '+tail;
}
cpp += 'struct Weapon { int clip, reserve, interval, reload, damage, pellets; float spread, range; };\ninline constexpr std::array<Weapon, 3> kWeapons{{\n';
cs += '    public static readonly Gun[] Weapons = {\n';
for (const w of d.weapons) {
  assert(w.clip > 0 && w.interval > 0 && w.reload > 0 && w.pellets > 0);
  const row = fields.map(k => literal(w[k])).join(', ');
  cpp += '  {'+row+'},\n';
  cs += '        new Gun('+JSON.stringify(w.name)+', '+row+'),\n';
}
cpp += '}};\n';
cs += '    };\n';
function emit(file, body) {
  if (process.argv.includes('--check')) {
    assert.equal(fs.readFileSync(file,'utf8').replaceAll('\r\n','\n'), body, 'stale '+file);
  } else {
    fs.mkdirSync(file.slice(0,file.lastIndexOf('/')), { recursive:true });
    fs.writeFileSync(file,body);
  }
}
emit('server/src/remix/content.hpp', cpp+'}  // namespace ac::remix\n');
emit('client/Assets/Scripts/Boot/Remix/Content.g.cs', cs+'}\n}\n');
console.log('Remix protocol '+d.protocol+' content '+revision+' maps '+d.maps.length);
