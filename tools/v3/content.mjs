// Build both protocol-4 data tables. CI checks the committed copies byte-for-byte.
import fs from 'node:fs';
import { createHash } from 'node:crypto';
import assert from 'node:assert/strict';

const d = JSON.parse(fs.readFileSync('content/remix.json', 'utf8'));
const revision = createHash('sha256').update(JSON.stringify(d)).digest('hex').slice(0, 8);
const nums = ['protocol', 'hz', 'dashTicks', 'dashCooldown', 'dashMeters', 'walk', 'sprint', 'parryTicks', 'parryCooldown', 'staggerTicks'];
nums.push('gazeTicks', 'bindTicks');
assert.equal(d.protocol, 4);
assert.equal(d.gazeTicks, 3*d.hz);
assert.equal(d.bindTicks, 5*d.hz);
assert(d.bindTicks<=255);
assert.equal(d.hz, 50);
assert.equal(d.weapons.length, 9);
assert.equal(d.roles.length, 4);
const fields = ['clip', 'reserve', 'interval', 'reload', 'damage', 'pellets', 'spread', 'range', 'aimScale', 'recoil', 'drift', 'bloom', 'maxBloom'];
const cap = s => s[0].toUpperCase() + s.slice(1);
const literal = v => {
  assert(Number.isFinite(v));
  return Number.isInteger(v) ? String(v) : v+'f';
};
const header = '// Generated from content/remix.json by node tools/v3/content.mjs.\n';
let cpp = header + '#pragma once\n#include <array>\n#include <cstdint>\nnamespace ac::remix {\n' +
  'inline constexpr std::uint32_t kContent = 0x'+revision+'u;\n';
let cs = header + 'namespace Ac.Remix {\ninternal static class Data {\n    public const uint Content = 0x'+revision+'u;\n';
for (const key of nums) {
  const type = ['walk','sprint'].includes(key) ? 'float' : 'int';
  const tail = cap(key)+' = '+literal(d[key])+';\n';
  cpp += 'inline constexpr '+type+' k'+tail;
  cs += '    public const '+type+' '+tail;
}
for(const [key,value] of Object.entries(d.movement)) {
  assert(Number.isFinite(value) && value>0);
  const type = key==='landingTicks'?'int':'float';
  const definition = cap(key)+' = '+literal(value)+';\n';
  cpp += 'inline constexpr '+type+' k'+definition;
  cs += '    public const '+type+' '+definition;
}
assert(d.movement.standHeight>d.movement.standEye && d.movement.lowHeight>d.movement.lowEye);
assert(d.ballistics.braceStep * 12 < 1 && d.ballistics.recoilTaper * d.ballistics.pitchLimit < 1);
for (const [key,value] of Object.entries({...d.collision,...d.ballistics})) {
  assert(Number.isFinite(value) && value>0);
  cpp += 'inline constexpr float k'+cap(key)+' = '+literal(value)+';\n';
  cs += '    public const float '+cap(key)+' = '+literal(value)+';\n';
}
for (const [key,value] of Object.entries(d.mechanisms)) {
  const type=key.endsWith('Period') || key.endsWith('Ticks')?'int':'float';
  const definition=type+' '+cap(key)+' = '+literal(value)+';\n';
  cpp += 'inline constexpr '+type+' k'+definition.slice(type.length+1);
  cs += '    public const '+definition;
}
// Two bits in the room selection identify the difficulty. Both the labels
// and the combat multipliers participate in the client/server revision.
assert.equal(d.difficulties.length, 4);
assert.equal(new Set(d.difficulties.map(t => t.name)).size, 4);
cpp += 'struct Difficulty { float health, speed, damage; };\ninline constexpr std::array<Difficulty, 4> kDifficulties{{\n';
cs += '    public static readonly string[] Difficulties = { '+d.difficulties.map(t=>JSON.stringify(t.name)).join(', ')+' };\n';
for (const t of d.difficulties) {
  assert(t.name.trim() && t.health > 0 && t.speed > 0 && t.damage > 0);
  cpp += '  {'+[t.health,t.speed,t.damage].map(literal).join(', ')+'},\n';
}
cpp += '}};\n';
cpp += 'struct Weapon { int clip, reserve, interval, reload, damage, pellets; float spread, range, aimScale, recoil, drift, bloom, maxBloom; };\ninline constexpr std::array<Weapon, 9> kWeapons{{\n';
cs += '    public static readonly Gun[] Weapons = {\n';
for (const w of d.weapons) {
  assert(w.interval > 0 && w.pellets > 0 && (w.clip > 0 ? w.reload > 0 : w.reserve === -1 && w.reload === 0));
  assert(Number.isInteger(w.pellets) && w.pellets <= 9 && w.aimScale > 0 && w.aimScale <= 1);
  assert(w.spread > 0 && w.maxBloom >= w.bloom && w.drift >= 0);
  assert(w.clip ? w.recoil > 0 && w.bloom > 0 : w.recoil === 0 && w.bloom === 0);
  const row = fields.map(k => literal(w[k])).join(', ');
  cpp += '  {'+row+'},\n';
  cs += '        new Gun('+JSON.stringify(w.name)+', '+row+'),\n';
}
cpp += '}};\n';
cs += '    };\n';
// A variant keeps the original weapon's rig, ballistics and mod slots.
// Only these base statistics can differ. No client supplies combat values.
const { startingCoins, suits, upgrades, gadgets, gadgetUses, gadgetCooldown, pulseMeters } = d.shop;
const positive = n => Number.isSafeInteger(n) && n > 0;
assert(positive(startingCoins) && positive(gadgetUses) && gadgetUses <= 255);
assert(positive(gadgetCooldown) && gadgetCooldown <= 65535 && gadgetCooldown % d.hz === 0);
assert(suits.length === 6 && gadgets.length === 6 && upgrades.length === 2*d.weapons.length);
assert(positive(pulseMeters) && pulseMeters<=10);
assert(suits.every(s => s.detail.trim()) && gadgets.every(g => positive(g.amount) && g.amount <= 100));
const products = [...suits, ...upgrades, ...gadgets];
assert(products.every(p => p.name.trim() && positive(p.price)));
assert.equal(new Set(products.map(p => p.name)).size, products.length);
cs += '    public const int StartingCoins = '+startingCoins+';\n';
for (const [key,val] of Object.entries({gadgetUses,gadgetCooldown,pulseMeters})) {
  cpp += 'inline constexpr int k'+cap(key)+' = '+val+';\n';
  cs += '    public const int '+cap(key)+' = '+val+';\n';
}
for (const [key,list] of Object.entries({
  suitNames:suits.map(s=>s.name), suitDetails:suits.map(s=>s.detail), suitPrices:suits.map(s=>s.price),
  weaponPrices:upgrades.map(w=>w.price), gadgetNames:gadgets.map(g=>g.name),
  gadgetPrices:gadgets.map(g=>g.price), gadgetAmounts:gadgets.map(g=>g.amount)
})) {
  const row = list.map(n=>JSON.stringify(n)).join(', ');
  cs += '    public static readonly '+(typeof list[0]==='string'?'string':'int')+'[] '+cap(key)+' = { '+row+' };\n';
  if(key==='gadgetAmounts') cpp += 'inline constexpr std::array<int,'+list.length+'> kGadgetAmounts{'+row+'};\n';
}
cpp += 'inline constexpr std::array<Weapon, '+upgrades.length+'> kUpgrades{{\n';
cs += '    public static readonly Gun[] Upgrades = {\n';
for (const [id,upgrade] of upgrades.entries()) {
  const base = id % d.weapons.length;
  const w = d.weapons[base];
  assert.deepEqual(Object.keys(upgrade).sort(), [w.clip?'clip':'range','damage','name','price'].sort());
  assert(positive(upgrade.damage) && upgrade.damage>w.damage);
  if (w.clip) assert(positive(upgrade.clip) && upgrade.clip>w.clip && (upgrade.clip+20)*1.5<=255);
  else assert(upgrade.range>w.range && upgrade.range<=5);
  if (id!==base) {
    const power=upgrades[base], stat=w.clip?'clip':'range';
    assert(upgrade.damage<power.damage && upgrade[stat]>power[stat], 'variants must offer a tradeoff');
  }
  const spec = {...w,...upgrade};
  const row = fields.map(k=>literal(spec[k])).join(', ');
  cpp += '  {'+row+'},\n';
  cs += '        new Gun('+JSON.stringify(spec.name)+', '+row+'),\n';
}
cpp += '}};\n';
cs += '    };\n';
// One entry per firearm. A path describes successive trigger pulls, while
// a pellet map describes simultaneous rays on one pull. Only the authority
// samples rays. The client needs the path and the axes of the same envelope.
const shotModes=['normal','aimed','steady'];
cpp += 'enum class Precision { Normal, Aimed, Steady };\n' +
  'struct KickStep { float side, rise; };\nstruct PelletOffset { float x, y; };\n' +
  'struct GunPattern {\n  float aimKick, pitchCap, spreadX, spreadY;\n' +
  '  std::span<const KickStep> kicks;\n  int holdTicks, settleTicks, spreadTicks;\n' +
  '  float returnPower, motionScale, density;\n  Precision firstShot;\n  bool alternate;\n' +
  '  float rotation;\n  std::span<const PelletOffset> pelletMap;\n};\n';
let patterns='inline constexpr std::array<GunPattern, 9> kPatterns{{\n';
cs += '    public static readonly GunPattern[] Patterns = {\n';
const pairs=rows=>rows.map(pair=>'{'+pair.map(literal).join(', ')+'}').join(', ');
for (const [id,w] of d.weapons.entries()) {
  const h=w.handling;
  if (!w.clip) {
    assert(!h);
    patterns+='  {},\n';
    cs+='        default,\n';
    continue;
  }
  assert(h && h.aimKick>0 && h.aimKick<1 && h.pitchCap>=w.recoil && h.pitchCap<=d.ballistics.pitchLimit);
  assert([h.holdTicks,h.settleTicks,h.spreadTicks].every(Number.isInteger) && h.holdTicks>=2 &&
         Math.min(h.settleTicks,h.spreadTicks)>h.holdTicks && Math.max(h.settleTicks,h.spreadTicks)<=d.hz);
  assert(h.returnPower>=1 && h.motionScale>0 && shotModes.includes(h.firstShot));
  assert(Math.max(h.spreadX,h.spreadY)===1 && Math.min(h.spreadX,h.spreadY)>0);
  assert(h.kicks.length>0 && h.kicks.length<=32 && h.kicks.every(([x,y,...rest])=>
    !rest.length && Math.abs(x)<=1 && y>0 && y<=1.5));
  assert(h.kicks[0][1]===1 && (!h.alternate || h.kicks.length===2));
  cpp+='inline constexpr KickStep kKicks'+id+'[] = {'+pairs(h.kicks)+'};\n';
  if (w.pellets>1) {
    assert(h.firstShot==='normal' && h.pelletMap.length===w.pellets && h.rotation>=0 && h.rotation<=180);
    assert.deepEqual(h.pelletMap[0],[0,0]);
    assert(h.pelletMap.every(([x,y,...rest])=>!rest.length && x*x+y*y<=1.00001));
    assert(new Set(h.pelletMap.map(p=>p.join(','))).size===w.pellets);
    cpp+='inline constexpr PelletOffset kPellets'+id+'[] = {'+pairs(h.pelletMap)+'};\n';
  } else assert(!h.pelletMap && h.density>0);
  const common=[h.aimKick,h.pitchCap,h.spreadX,h.spreadY].map(literal).join(', ');
  const settle=[h.holdTicks,h.settleTicks,h.spreadTicks,h.returnPower,h.motionScale,h.density??0].map(literal).join(', ');
  patterns+='  {'+common+', kKicks'+id+', '+settle+', Precision::'+cap(h.firstShot)+', '+
    (h.alternate??false)+', '+literal(h.rotation??0)+', '+(w.pellets>1?'kPellets'+id:'{}')+'},\n';
  cs+='        new GunPattern('+common+', '+h.settleTicks+', '+(h.alternate??false)+', new KickStep[] { '+
    h.kicks.map(pair=>'new KickStep('+pair.map(literal).join(', ')+')').join(', ')+' }),\n';
}
cpp+=patterns+'}};\n';
cs+='    };\n';
cpp += 'inline constexpr std::array<std::array<int,3>,4> kLoadouts{{\n';
cs += '    public static readonly string[][] Roles = {\n';
for (const role of d.roles) {
  assert(role.length===9 && role[6]===0 && role.slice(6).every(n=>Number.isInteger(n) && d.weapons[n]));
  cpp += '  {'+role.slice(6).join(', ')+'},\n';
  cs += '        new[] { '+role.slice(0,6).map(t=>JSON.stringify(t)).join(', ')+' },\n';
}
cpp += '}};\n';
cs += '    };\n    public static readonly int[,] Loadouts = { '+d.roles.map(r=>'{'+r.slice(6).join(', ')+'}').join(', ')+' };\n';
cpp += '#MAP_HEADER#struct GroundArea { Vec center,half; };\nstruct MapInfo { int act; float limit; std::span<const Box> boxes, solids; std::array<Vec,5> route, nodes; std::array<Vec,2> stations; Vec start, bossStart; std::span<const Vec> zones; std::span<const GroundArea> fields; bool special(Vec p) const { for(const auto& f:fields) if(std::abs(p.x-f.center.x)<f.half.x && std::abs(p.z-f.center.z)<f.half.z) return true; return false; } };\n';
cpp += `template<std::size_t N> constexpr auto withStations(const std::array<Box,N>& boxes, std::array<Vec,2> stations) {
  std::array<Box,N+2> all{};
  for (std::size_t i=0;i<N;++i) all[i]=boxes[i];
  for (std::size_t i=0;i<2;++i)
    all[N+i]={stations[i],{kSupplyWidth,kSupplyDepth},kSupplyHeight,-1};
  return all;
}
`;
const shapeFields=['radius','center','halfHeight','faceZ','faceY','headRadius',
                   'mountX','mountY','mountZ','orbit','partRadius'];
// Numeric order is persistent. The original six records keep their career bits.
assert.equal(d.bosses.length,15);
assert.equal(new Set(d.bosses.map(b=>b.name)).size,15);
assert.equal(d.pigs.length,6);
assert.equal(d.wormSpawnAngles.length,d.maps.length);
assert.equal(d.horde.maxHerd,2*d.horde.packRows);
assert(d.horde.wormLinks >= d.horde.maxChains*d.horde.minLinks);
const strings = xs => xs.map(t=>JSON.stringify(t)).join(', ');
for (const [key,v] of Object.entries({...d.horde, bossCount:d.bosses.length, pigCount:d.pigs.length})) {
  assert(Number.isFinite(v)&&v>0);
  const type = ['wormSpacing','wormRadius'].includes(key)?'float':'int';
  cpp+='inline constexpr '+type+' k'+cap(key)+' = '+literal(v)+';\n';
  cs+='    public const '+type+' '+cap(key)+' = '+literal(v)+';\n';
}
cpp+='inline constexpr std::array<float,6> kWormSpawnAngles{'+d.wormSpawnAngles.map(literal).join(', ')+'};\n';
cpp+='struct PigSpec { int hp; float radius, speed; int damage, recovery; };\ninline constexpr std::array<PigSpec,kPigCount> kPigs{{\n';
cs+='    public static readonly string[][] Pigs = {\n';
for(const pig of d.pigs){
  assert(pig.length===8 && pig[0].startsWith('猪全') && pig.slice(3).every(x=>x>0));
  cpp+='  {'+pig.slice(3).map(literal).join(', ')+'},\n';
  cs+='        new[] { '+strings(pig.slice(0,3))+' },\n';
}
cpp+='}};\n';
cs+='    };\n    public static readonly float[] PigSizes = { '+d.pigs.map(p=>literal(p[4])).join(', ')+' };\n';
const home=d.bosses.map(b=>b.home).join(', ');
cpp+='inline constexpr std::array<int,kBossCount> kBossHome{'+home+'};\n';
cs+='    public static readonly int[] BossHome = { '+home+' };\n';
cs+='    public static readonly string[] BossNames = { '+strings(d.bosses.map(b=>b.name))+' };\n';
const skills=d.bosses.map(b=>b.signature);
assert.equal(new Set(skills.map(s=>s[0])).size,d.bosses.length);
for (const [name,cue,guide,color,lead,beat,count] of skills) {
  assert(name.length<=6 && cue.length<=6 && guide.length>10 && /^[0-9a-f]{6}$/.test(color));
  assert([lead,beat,count].every(Number.isInteger) && lead>=0 && beat>0 && count>0 && lead+beat*count<65535);
}
cpp+='struct CastTime { int lead, beat, count; constexpr int length() const { return lead+beat*count; } };\n';
cpp+='inline constexpr std::array<CastTime,kBossCount> kCastTimes{{\n';
cs+='    internal readonly struct CastTime {\n'+
    '        public readonly int Lead, Beat, Count, Tint;\n'+
    '        public readonly string Name, Cue, Guide;\n'+
    '        public int Length => Lead+Beat*Count;\n'+
    '        public CastTime(string name,string cue,string guide,int tint,int lead,int beat,int count) {\n'+
    '            Name=name; Cue=cue; Guide=guide; Tint=tint; Lead=lead; Beat=beat; Count=count;\n'+
    '        }\n    }\n    public static readonly CastTime[] Casts = {\n';
for(const s of skills) {
  cpp+='  {'+s.slice(4).join(', ')+'},\n';
  cs+='        new CastTime('+strings(s.slice(0,3))+', 0x'+s[3]+', '+s.slice(4).join(', ')+'),\n';
}
cpp+='}};\n';
cs+='    };\n';
cs+='    public static readonly string[][] BossGuides = {\n';
d.bosses.forEach((b,i)=>{
  assert(d.maps[b.home] && (i>=12 || b.home===i%6));
  assert(b.guide.length===6 && b.guide.every(t=>t.trim()));
  cs+='        new[] { '+strings(b.guide)+' },\n';
});
cs+='    };\n';
cpp+='struct BossShape { float '+shapeFields.join(', ')+'; };\ninline constexpr std::array<BossShape,kBossCount> kBossShapes{{\n';
cs+='    internal readonly struct BossShape {\n        public readonly float '+shapeFields.map(cap).join(', ')+';\n'+
    '        public BossShape('+shapeFields.map(k=>'float '+k).join(', ')+') {\n'+
    '            '+shapeFields.map(k=>cap(k)+'='+k+';').join(' ')+'\n        }\n    }\n'+
    '    public static readonly BossShape[] BossShapes = {\n';
for(const {shape:row} of d.bosses) {
  assert.equal(row.length,shapeFields.length);
  assert(row[0]>.6 && row[0]<2 && row[2]>0 && row[5]>0 && row[10]>0);
  cpp+='  {'+row.map(literal).join(', ')+'},\n';
  cs+='        new BossShape('+row.map(literal).join(', ')+'),\n';
}
cpp+='}};\n';
cs+='    };\n';
let maps = '';
cs += '    public static readonly MapData[] Maps = {\n';
d.maps.forEach((m, i) => {
  assert.equal(m.route.length, 5);
  assert.equal(m.nodes.length, 5);
  assert.equal(m.stations.length, 2);
  // Every arena can host a full-length worm in endless mode.
  const angle=d.wormSpawnAngles[i]*Math.PI/180;
  const {wormLinks, wormSpacing, wormRadius}=d.horde;
  for(let n=0;n<=(wormLinks-1)*wormSpacing;n+=.05){
    const x=m.bossStart[0]+n*Math.sin(angle), z=m.bossStart[1]+n*Math.cos(angle);
    assert(Math.max(Math.abs(x),Math.abs(z))+.8<m.limit);
    for(const [a,b,w,h] of [...m.boxes,...m.stations.map(([a,b])=>[a,b,d.collision.supplyWidth,d.collision.supplyDepth])])
      assert(Math.abs(a-x)>w+wormRadius+.05 || Math.abs(b-z)>h+wormRadius+.05, m.name+' blocked worm spawn');
  }
  assert(m.boxes.length && m.act >= 1 && m.act <= 3);
  const vec = p => '{'+p.map(literal).join(', ')+'}';
  const points = p => '{{'+p.map(vec).join(', ')+'}}';
  const positions = p => 'new Point[] { '+p.map(v => 'new Point('+v.map(literal).join(', ')+')').join(', ')+' }';
  cpp += 'inline constexpr std::array<Box, '+m.boxes.length+'> kBoxes'+i+'{{\n';
  cs += '        new MapData('+[m.name,d.bosses[i].name,m.tip].map(x=>JSON.stringify(x)).join(', ')+', '+m.act+', '+m.limit+', new Obstacle[] {\n';
  for (const b of m.boxes) {
    assert.equal(b.length,6);
    assert(b[2]>0 && b[3]>0 && b[4]>0);
    cpp += '  {'+vec(b.slice(0,2))+', '+vec(b.slice(2,4))+', '+b.slice(4).map(literal).join(', ')+'},\n';
    cs += '            new Obstacle('+b.map(literal).join(', ')+'),\n';
  }
  cpp += '}};\n';
  cpp += 'inline constexpr auto kSolid'+i+' = withStations(kBoxes'+i+', '+points(m.stations)+');\n';
  for (const [x,z,w,h] of m.fields)
    assert(w>0 && h>0 && Math.abs(x)+w<=m.limit && Math.abs(z)+h<=m.limit);
  cpp += 'inline constexpr std::array<GroundArea,'+m.fields.length+'> kFields'+i+'{{'+
    m.fields.map(p=>'{'+vec(p.slice(0,2))+', '+vec(p.slice(2))+'}').join(', ')+'}};\n';
  const zones=m.zones.map(row=>row.slice(1));
  assert(zones.length && m.zones.every(row=>row.length===3 && row[0].trim().length));
  cpp += 'inline constexpr std::array<Vec,'+zones.length+'> kZones'+i+points(zones)+';\n';
  maps += '  {'+m.act+', '+m.limit+', kBoxes'+i+', kSolid'+i+', '+points(m.route)+', '+points(m.nodes)+', '+points(m.stations)+', '+vec(m.start)+', '+vec(m.bossStart)+', kZones'+i+', kFields'+i+'},\n';
  cs += '        }, '+positions(m.route)+', '+positions(m.nodes)+', '+positions(m.stations)+', new string[] { '+d.bosses[i].guide.map(t=>JSON.stringify(t)).join(', ')+' }, '+
    'new Point('+m.start.join(', ')+'), new Point('+m.bossStart.join(', ')+'), '+positions(zones)+', new string[] { '+
    m.zones.map(row=>JSON.stringify(row[0])).join(', ')+' }, new GroundArea[] { '+
    m.fields.map(row=>'new GroundArea('+row.map(literal).join(', ')+')').join(', ')+' }),\n';
  for (const [x,z] of [...m.stations,...m.route,...m.nodes,...zones,m.bossStart,
     ...[-3,-1,0,1,3].map(x=>[x+m.start[0],m.start[1]])]) {
    assert(Math.max(Math.abs(x),Math.abs(z)) < m.limit);
    assert(!m.boxes.some(([a,b,w,h])=>Math.abs(x-a)<w+.9 && Math.abs(z-b)<h+.9), m.name+' spawn overlaps '+x+','+z);
  }
});
cpp = cpp.replace('#MAP_HEADER#','').replace('#include <array>', '#include "remix/geometry.hpp"\n#include <array>');
cpp += 'inline constexpr std::array<MapInfo, '+d.maps.length+'> kMaps{{\n'+maps+'}};\n';
cs += '    };\n';
const sizes = {cards:24, skills:4, tactics:6, mods:27, relics:6, contracts:7, tools:3, elites:6};
assert.equal(d.maps.length, 6);
const themes = new Map();
for (const c of d.cards) themes.set(c[2], (themes.get(c[2]) || 0) + 1);
assert.deepEqual([...themes.values()], [6,6,6,6]);
for (const [key, count] of Object.entries(sizes)) {
  const rows = d[key];
  assert.equal(rows.length, count, key);
  assert.equal(new Set(rows.map(c=>c[0])).size,count);
  for (const [index, r] of rows.entries()) {
    // The two ammunition contracts have a distinct name and cost for the blade loadout.
    const meleeAlternative = key === 'contracts' && (index === 2 || index === 6);
    assert.equal(r.length, key === 'cards' || key === 'skills' ? 3 : meleeAlternative ? 4 : 2);
    assert(r.every(x=>typeof x === 'string' && x.trim().length));
  }
  cpp += 'inline constexpr int k'+cap(key)+' = '+count+';\n';
  cs += '    public static readonly string[][] '+cap(key)+' = {\n'+rows.map(c => '        new[] { '+c.map(x=>JSON.stringify(x)).join(', ')+' },\n').join('')+'    };\n';
}
const {schools, recommended, thresholds, rules} = d.builds;
assert.deepEqual(schools.map(row=>row[0]), [...themes.keys()]);
assert(schools.every(row=>row.length===6 && row.every(text=>text.trim())));
assert(recommended.length===4 && recommended.every(n=>Number.isInteger(n) && n>=0 && n<4));
assert.deepEqual(thresholds,[1,3,5]);
assert(rules.styleTicks<=255 && rules.energyStart<100 && rules.styleBonus<100);
assert.equal(rules.skillTicks, 8*d.hz);
assert.equal(rules.skillPeriod, 2*d.hz);
for (const [key,values] of Object.entries({recommended,thresholds,
    cardSchool:d.cards.map(row=>schools.findIndex(s=>s[0]===row[2]))})) {
  cpp += 'inline constexpr std::array<int,'+values.length+'> k'+cap(key)+'{'+values.join(', ')+'};\n';
  cs += '    public static readonly int[] '+cap(key)+' = { '+values.join(', ')+' };\n';
}
for(const [key,v] of Object.entries(rules)) {
  assert(Number.isInteger(v) && v>0);
  cpp += 'inline constexpr int k'+cap(key)+' = '+v+';\n';
  cs += '    public const int '+cap(key)+' = '+v+';\n';
}
cs += '    public static readonly string[][] Schools = {\n'+schools.map(row=>
  '        new[] { '+row.map(x=>JSON.stringify(x)).join(', ')+' },\n').join('')+'    };\n';
// PvP solids are [centerX,centerZ,halfWidth,halfDepth,bottom,top,gradeX,gradeZ,art].
// The central streets are shared. Only the approaches and outer blocks change size.
const duel=d.versus;
assert.equal(duel.arenas.length,2);
for(const [k,v] of Object.entries(duel.settings)) {
  assert(Number.isInteger(v) && v>0);
  cpp+='inline constexpr int kPv'+cap(k)+'='+v+';\n';
  cs+='    public const int Pv'+cap(k)+'='+v+';\n';
}
for(const k of ['health','damage','falloffStart','falloffMin','headshot']) {
  const v=duel[k];
  assert.equal(v.length,k==='health'?4:9);
  const type=['health','damage'].includes(k)?'int':'float';
  cpp+='inline constexpr std::array<'+type+','+v.length+'> kPv'+cap(k)+'{'+v.map(literal).join(',')+'};\n';
  cs+='    public static readonly '+type+'[] Pv'+cap(k)+'={'+v.map(literal).join(',')+'};\n';
}
cpp+='struct Court { float width,depth,scale; std::span<const Volume> solids; std::span<const Vec> starts;\n'+
  '  Arena arena() const {return {width,{},{},kTravelStep,solids,depth};}\n};\n';
cs+='    public enum Surface { '+duel.materials.join(', ')+' }\n';
const {archSteps,archRise,springHeight,pitch:roofPitch,ridgeLimit}=duel.architecture;
assert(Number.isInteger(archSteps) && archSteps>=4 && archSteps<=16);
assert(springHeight>d.movement.standHeight && archRise>0 && roofPitch>0 && ridgeLimit>0);
cs+='    public const int ArchSteps = '+archSteps+';\n'+
    '    public const float ArchRise = '+literal(archRise)+', SpringHeight = '+literal(springHeight)+';\n';
const fieldRows=[],stageRows=[];
const rounded = n => +n.toFixed(6);
// Streets expand in plan view only. Keep loose cover and landmark props at
// human scale. An upper crate moves with the crate beneath it, offset intact.
const fixedCover=new Set(['Crate','Van','Barrel','Planter','Logs','Fountain']);
function placeBlocks(rows,scale) {
  return rows.map(([x,z,w,h,b,t,gx,gz,art]) => {
    let cx=x,cz=z;
    if(art==='Crate' && b>0) {
      const under=rows.find(([u,v,a,d,,top,,,kind])=>kind==='Crate' && b===top &&
          Math.abs(x-u)+w<=a+.0001 && Math.abs(z-v)+h<=d+.0001);
      if(under) [cx,cz]=under;
    }
    const prop=fixedCover.has(art) || (art==='Wood' && b===0) || (art==='Column' && t>8);
    const size=prop?1:scale;
    return [rounded(x+cx*(scale-1)),rounded(z+cz*(scale-1)),rounded(w*size),rounded(h*size),
            b,t,rounded(gx/size),rounded(gz/size),art];
  });
}
assert(duel.scales.large>duel.scales.small && duel.scales.small>=1);
for(const [id,field] of duel.arenas.entries()) for(const size of ['large','small']) {
  const i=fieldRows.length, scale=duel.scales[size];
  const project=([x,z])=>[rounded(x*scale),rounded(z*scale)];
  const bounds=project(field[size].bounds),starts=field[size].starts.map(project);
  const zones=field.zones.map(([name,x,z])=>[name,...project([x,z])]);
  assert(bounds.every(n=>n>0 && n*100<32767),'Court exceeds signed centimetre range');
  const all=placeBlocks(Object.values(field.core).flat().concat(Object.values(field[size].blocks).flat()),scale);
  const {playerRadius}=d.collision;
  for(const [j,row] of all.entries()) {
    const [x,z,w,h,b,t,gx,gz,art]=row;
    assert(!['Gable','Voussoir'].includes(art),'Generated solids cannot be authored directly');
    const graded=art==='Step' || art==='Incline';
    assert(graded ? (gx===0)!==(gz===0) && Math.abs(t-b-Math.abs(w*gx+h*gz))<.001 : gx===0 && gz===0,
           'Invalid grade '+row);
    if(art==='Crawl') assert(d.movement.lowHeight<=b && b<d.movement.standHeight);
    for(const [px,pz] of starts) for(const side of [-1,1])
      assert(b>=d.movement.standHeight || Math.abs(px*side-x)>=w+playerRadius ||
             Math.abs(pz*side-z)>=h+playerRadius,field.name+' blocked spawn at '+row);
    for(let k=0;k<j;k++) {
      const [xx,zz,ww,hh,bb,tt,u,v]=all[k];
      const overlap=Math.min(ww+w-Math.abs(xx-x),hh+h-Math.abs(zz-z),
        Math.min(t+Math.abs(w*gx+h*gz),tt+Math.abs(ww*u+hh*v))-Math.max(b,bb));
      assert(overlap<.0001,field.name+' overlapping solids at '+row+' and '+all[k]);
    }
  }
  // Expand the walkable street primitives once. Both prediction and shots
  // use these exact volumes, including the soffit at the side of each arch.
  for(const [x,z,w,h,b,t,gx,gz,art] of all.slice()) {
    if(art==='Arch') {
      const across=w>=h, radius=across?w:h, depth=Math.min(archRise,b-springHeight);
      assert(depth>0);
      // Sample the rendered half-ellipse at equal angles. Shorter strips
      // near the pillars keep the error at the edge below 9 cm.
      for(const side of [-1,1]) for(let k=0;k<archSteps;k++) {
        const start=k*Math.PI/(archSteps*2),end=(k+1)*Math.PI/(archSteps*2);
        const offset=side*radius*(Math.sin(start)+Math.sin(end))/2;
        const half=rounded(radius*(Math.sin(end)-Math.sin(start))/2);
        const drop=depth*(1-(Math.cos(start)+Math.cos(end))/2);
        all.push([rounded(x+(across?offset:0)),rounded(z+(across?0:offset)),
          across?half:w,across?h:half,rounded(b-drop),b,0,0,'Voussoir']);
      }
    }
    if(id===1 && ((art==='Plaster' && t-b>=5 && Math.min(w,h)>=1.15*scale) || art==='Roof')) {
      const across=w<=h, span=Math.min(w,h), pitch=rounded(Math.min(roofPitch/scale,ridgeLimit/span));
      for(const side of [-1,1]) {
        all.push([x+(across?side*w/2:0),z+(across?0:side*h/2),across?w/2:w,across?h:h/2,t,
          rounded(t+span*pitch/2),across?-side*pitch:0,across?0:-side*pitch,'Gable']);
      }
    }
  }
  assert.equal(field.zones[0][0][0],'A');
  assert.equal(field.zones[1][0][0],'B');
  assert(zones.every(([,x,z])=>Math.abs(x)<bounds[0] && Math.abs(z)<bounds[1]));
  assert(starts.length>=4 && starts.every(([x,z])=>Math.abs(x)<bounds[0] && Math.abs(z)<bounds[1]));
  assert(starts.every((s,n)=>starts.every((p,j)=>n===j || Math.hypot(s[0]-p[0],s[1]-p[1])>1)));
  const volumes=[],boxes=[];
  for(const row of all) {
    const [x,z,w,h,b,t,gx,gz,art]=row;
    const tag=duel.materials.indexOf(art);
    assert(row.length===9 && row.slice(0,8).every(Number.isFinite),String(row));
    assert(tag>=0 && w>0 && h>0 && b>=0 && b<t && b<=t-Math.abs(gx*w)-Math.abs(gz*h)+.001);
    assert(Math.abs(x)+w<=bounds[0]+.001 && Math.abs(z)+h<=bounds[1]+.001,field.name+' '+size+' '+row);
    const list=(...a)=>a.map(literal).join(',');
    volumes.push('  {{'+list(x,z)+'},{'+list(w,h)+'},'+list(b,t)+',{'+list(gx,gz)+'},'+tag+'}');
    boxes.push('            new Solid('+list(x,z,w,h,b,t,gx,gz)+',Surface.'+art+')');
  }
  cpp+='inline constexpr std::array<Volume,'+all.length+'> kSolidsPv'+i+'{{\n'+volumes.join(',\n')+'\n}};\n';
  cpp+='inline constexpr std::array<Vec,'+starts.length+'> kStartsPv'+i+'{{'+starts.map(a=>'{'+a.map(literal)+'}').join(',')+'}};\n';
  const dimensions=[...bounds,scale].map(literal).join(',');
  fieldRows.push('  {'+dimensions+',kSolidsPv'+i+',kStartsPv'+i+'}');
  stageRows.push('        new Court('+id+','+JSON.stringify(field.name)+','+JSON.stringify(field.hint)+','+dimensions+','+(size==='small')+',new Solid[]{\n'+
    boxes.join(',\n')+'\n        },new Point[]{'+starts.map(a=>'new Point('+a.map(literal)+')').join(',')+'},new Zone[]{\n'+
    zones.map(([name,x,z])=>'            new Zone('+JSON.stringify(name)+','+literal(x)+','+literal(z)+')').join(',\n')+'\n        })');
}
cpp+='inline constexpr std::array<Court,4> kCourts{{\n'+fieldRows.join(',\n')+'\n}};\n';
cs+='    public static readonly Court[] Courts={\n'+stageRows.join(',\n')+'\n    };\n';
function emit(file, body) {
  if (process.argv.includes('--check')) {
    assert.equal(fs.readFileSync(file,'utf8').replaceAll('\r\n','\n'), body, 'stale '+file);
  } else {
    fs.mkdirSync(file.slice(0,file.lastIndexOf('/')), { recursive:true });
    fs.writeFileSync(file,body);
  }
}
emit('server/src/remix/content.hpp', cpp+'}  // namespace ac::remix\n');
emit('client/Assets/Scripts/Boot/Remix/Data/Content.g.cs', cs+'}\n}\n');
console.log('Remix protocol '+d.protocol+' content '+revision+' maps '+d.maps.length);
