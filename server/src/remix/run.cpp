#include "remix/run.hpp"
#include <algorithm>
#include <utility>

namespace ac::remix {

int Run::people(bool connected) const {
  int n = 0;
  for (const auto& p : players) if (p.present && (!connected || p.online)) ++n;
  return n;
}
int Run::add(std::string name) {
  if (phase != Phase::Lobby) return -1;
  for (int i = 0; i < 4; ++i) {
    auto& p = players[i];
    if (p.present) continue;
    if (!people()) host = i;
    else grouped = true;
    p = Member{};
    p.present = p.online = true;
    p.heard = now;
    p.name = std::move(name);
    return i;
  }
  return -1;
}
void Run::remove(int slot) {
  players[slot] = Member{};
  // Losing the last teammate in a new lobby must not turn a ready
  // multiplayer party into an accidental solo start.
  if (phase == Phase::Lobby && !local && people() == 1)
    for (auto& p : players) p.ready = false;
  if (host == slot) {
    for (int i = 0; i < 4; ++i)
      if (players[i].present) { host = i; if (players[i].online) break; }
  }
}
int Run::random(int bound) {
  seed ^= seed << 13;
  seed ^= seed >> 17;
  seed ^= seed << 5;
  return static_cast<int>(seed % static_cast<unsigned>(bound));
}
bool Run::allReady() const {
  for (const auto& p : players) if (p.present && (!p.ready || !p.online)) return false;
  return people() > 0;
}
void Run::event(Fx kind, int slot, Vec at, Vec dest, int amount, int flags) {
  events.push_back({++eventId, now, kind, slot, amount, flags, at, dest});
  if (events.size() > 96) events.pop_front();
}
void Run::change(Phase next, int ticks) {
  phase = next;
  cast = {};
  ++epoch;
  elapsed = 0;
  timer = ticks;
  for (auto& p : players) {
    auto& c = p.input.controls;
    c.held = c.x = c.z = 0;
    c.yaw = c.pitch = 0;
    p.body.clicks.clear();
    p.body.bound = 0;
    p.choice = p.vote = -1;
    p.ready = p.loaded = p.backToLobby = false;
    p.revive = p.channel = 0;
    p.loot = p.target = -1;
  }
}
void Run::configureRoom(int selection) {
  // A single ordered operation commits all three choices. No partial updates
  // may be observed. The next epoch invalidates in-flight Ready messages.
  if (selection < 0 || selection > 65535) return;
  const auto next = static_cast<Mode>((selection >> 5)&7);
  const int id=(selection>>8)-1;
  const int place = (selection >> 2) & 7;
  const int level = selection & 3;
  if (place >= static_cast<int>(kMaps.size()) || (next <= Mode::Tour && place != 0)) return;
  if(next==Mode::Challenge) {
    if(id<0 || id>=kBossCount || place!=kBossHome[id]) return;
  } else if(id!=-1) return;
  if (mode == next && map == place && difficulty == level && selectedBoss==id) return;
  mode = next;
  selectedBoss=id;
  map = place;
  difficulty = level;
  change(Phase::Lobby);
}
void Run::resetMatch() {
  // Keep room identity, transport sequence numbers, event/instance counters
  // and personal loadouts across both rematches and visits to the lobby.
  result = Result::None;
  paused = contested = false;
  goal = Goal::Cull;
  if(mode!=Mode::Challenge) selectedBoss=-1;
  if (story()) map = 0;
  route = stage = played = score = team = 0;
  wave = 1;
  ordinaryKills = 0;
  packs.clear();
  defeated = {};
  canLocks = {};
  cans = {};
  integrity = 100;
  quota = spawned = slain = bossHp = bossMax = 0;
  progress = required = carried = picked = formations = escorts = 0;
  incident = combo = chainClock = cooling = sector = pingTime = pingOwner = 0;
  objective = ping = {};
  herd.clear();
  hazards.clear();
  events.clear();
  for (int i = 0; i < 4; ++i) {
    auto& p = players[i];
    p.equip(i);
    p.selfSave = true;
    p.wantsOut = p.endured = false;
    p.offer = {};
    p.rescues = p.toolLock = p.pingLock = p.lastHit = p.bounce = 0;
  }
}
void Run::returnToLobby() {
  resetMatch();
  change(Phase::Lobby);
}
void Run::begin() {
  resetMatch();
  ++runId;
  rotation=static_cast<int>(((seed>>1)+runId)%24);
  team = people();
  for (auto& p:players) if (p.present) p.body.rage=kEnergyStart;
  advance();
}
void Run::advance() {
  if (mode == Mode::Tour && (stage%2)==0) change(Phase::Vote,15*kHz);
  else load();
}
int Run::lastStage() const {
  if (mode == Mode::Ranch) return 1;
  if (mode == Mode::Tour) return 5;
  return 0;
}
void Run::load() {
  constexpr Goal order[] = {Goal::Cull, Goal::Captain, Goal::Hold, Goal::Escort, Goal::Evac, Goal::King};
  if (mode == Mode::Ranch || mode == Mode::Tour) {
    goal = order[stage];
    const int side=(route>>(stage/2))&1;
    map = stage / 2 + side*3;
    selectedBoss=mode==Mode::Tour ? routeBoss(side) : -1;
  } else if(mode==Mode::Challenge) {
    goal=Goal::King;
    map=kBossHome[bossId()];
  } else if (mode == Mode::Endless) {
    goal = wave%5==0 ? Goal::Captain : Goal::Cull;
    selectedBoss=wave%15==0 ? 12+(wave/15-1)%3 : wave%15==10 ? map+6 : -1;
    incident = wave%10==0 ? (wave/10-1)%3+1 : 0;
  } else {
    constexpr Goal goals[] = {Goal::Cull, Goal::Hold, Goal::Escort, Goal::Evac};
    goal = goals[static_cast<int>(mode) - static_cast<int>(Mode::Cull)];
  }
  change(Phase::Loading, 20 * kHz);
  ++instance;
  packs.clear();
  canLocks = {};
  cans = {};
  paths[0].build(arena(), kRamRadius);
  paths[1].build(arena(), std::max(kTankRadius,kBossShapes[bossId()].radius));
  herd.clear();
  hazards.clear();
  events.clear();
  pingTime = 0;
  for (int i = 0; i < 4; ++i) {
    auto& p = players[i];
    auto& f = p.body;
    f.at = layout().start + Vec{team == 1 ? 0.f : static_cast<float>(i * 2 - 3), 0};
    if (goal==Goal::Escort) f.at.z -= 2.5f;
    p.wantsOut = p.endured = f.switched = false;
    p.lastHit = 0;
    p.stationLock = {};
    p.build.hunt = p.build.surge = p.build.frost = p.build.echo = 0;
    p.carrying = p.justFailed = false;
    f.history = History{};
    f.yaw = f.pitch = 0;
    f.hp = std::min(f.maxHp, std::max(35, f.hp + (stage > 0 ? 30 : 0)));
    f.gun = 1;
    f.parry = f.parryLock = f.stagger = f.riposte = 0;
    f.combo = f.comboTime = f.streakTime = f.sustained = 0;
    f.cooldown = f.dash = f.dashLock = f.reload = f.steady = 0;
    f.lastHitGun=f.lastFired=-1;
    f.recovery={};
    f.force = {};
    f.recoil = {};
    f.aimed = false;
    f.land();
    f.immune = 2 * kHz;
    // Bank unused energy and active skill time during a map or wave change.
    if (p.build.tactic==Tactic::Ready) { f.fury=0; f.rage=100; }
    if (p.build.tactic==Tactic::Tools) p.toolLock=0;
    if (p.build.tactic==Tactic::Regen) f.shield=std::min(100,f.shield+18);
    for (int g = 0; g < 3; ++g) {
      f.ammo[g] = f.tune.capacity[g];
      f.reserve[g] = f.baseReserve(g);
      if (p.contract == 2 && f.reserve[g] > 0) f.reserve[g] /= 2;
    }
  }
}
void Run::fight() {
  constexpr int duration[] = {75,105,100,105,125,150};
  change(Phase::Fight, duration[static_cast<int>(goal)] * kHz);
  spawned = slain = bossHp = bossMax = picked = progress = carried = 0;
  formations = escorts = cooling = combo = chainClock = sector = 0;
  for (auto& member : players) member.bounce = 0;
  contested = false;
  quota = (bossRound() ? 16 : 32) + (team - 1) * 17;
  required = quota;
  integrity = 100;
  objective = layout().nodes[0];
  if (goal == Goal::Hold) {
    required = 68 * kHz;
    quota = 54 + 19 * (team - 1);
  }
  if (goal == Goal::Escort) {
    objective = layout().route[0];
    required = 66 * kHz;
    quota = 48 + 17 * (team - 1);
  }
  if (goal == Goal::Evac) {
    objective = layout().route[0];
    quota = 65 + 21 * (team - 1);
    required = 22 * kHz;
  }
  if (story()) {
    constexpr int deadlines[] = {165,188,185,186,211,247};
    timer = deadlines[static_cast<int>(goal)] * kHz;
    if (goal == Goal::Cull) quota = required = 72 + (team - 1) * 30;
    if (goal == Goal::Captain) quota = 32 + (team - 1) * 15;
    if (goal == Goal::Hold) { required = 117 * kHz; quota = 84 + (team - 1) * 33; }
    if (goal == Goal::Escort) { required = 112 * kHz; quota = 81 + (team - 1) * 34; }
    if (goal == Goal::Evac) { required = 36 * kHz; quota = 94 + (team - 1) * 33; }
    if (goal == Goal::King) quota = 53 + (team - 1) * 19;
  }
  if (mode == Mode::Endless) {
    timer = (bossRound() ? 118 : 65)*kHz;
    quota = (bossRound() ? 10 : 14) + (team-1)*9 + std::min(wave,24);
    required = quota;
  }
  if(difficulty>0) {
    quota=(quota*7+2)/5;
    // Three complete flights, including the last elite in each.
    if(story() && goal==Goal::Cull) quota=((quota+2)/3)*3;
    if(goal==Goal::Cull) required=quota;
  }
  if(mode==Mode::Challenge) {
    timer=kChallengeSeconds*kHz;
    quota=0;
  }
  if (bossRound()) {
    spawn(Breed::Boss, layout().bossStart);
    required=bossMax;
  }
}
void Run::complete() {
  rewardStage();
  if (mode == Mode::Endless) {
    score += 500 * team;
    ++wave;
  }
  if (mode != Mode::Endless && stage == lastStage()) { finish(Result::Victory); return; }
  change(Phase::Draft, local && mode==Mode::Endless ? 0 : 18*kHz);
  for (auto& p : players) if (p.present) offer(p);
}
void Run::finish(Result why) {
  result = why;
  paused = false;
  change(Phase::Result);
}
void Run::apply(int slot, int card) {
  auto& p = players[slot];
  if (mode==Mode::Endless && card>=kCards && card<kCards+kTactics) {
    p.build.tactic=static_cast<Tactic>(card-kCards+1);
    return;
  }
  if (card < 0 || card >= kCards || p.card(card)) return;
  p.build.tactic=Tactic::None;
  p.cards |= 1u << card;
  const int school=kCardSchool[card];
  if(p.build.primary>=0 && school!=p.build.primary && p.build.secondary<0 && p.count(school)>=kMinorCards)
    p.build.secondary=school;
  auto& f = p.body;
  auto& t = f.tune;
  switch (card) {
    case 0: t.critical += .8f; break;
    case 1: t.speed += .18f; t.dashCooldown -= 25; break;
    case 2: ++t.chain; break;
    case 3: t.heal += 3; f.maxHp += 20; f.hp += 20; break;
    case 4:
      t.reload *= .65f;
      if (f.role == 2) { t.interval[1] *= .83f; t.interval[2] *= .83f; }
      for (int& n : t.capacity) n += n / 2;
      break;
    case 5: t.energyRate += 70; t.rageTicks += 150; break;
    case 6: t.burn = 100; break;
    case 7: t.onDash = 12; break;
    case 8: t.pierce = 1; break;
    case 9: t.slow = 60; break;
    case 10: t.opening = true; break;
    case 11: t.extend = true; break;
    case 12: t.kindle = true; break;
    case 14: t.focus = true; break;
    case 16: t.mark = true; break;
    case 18: t.refund = true; f.refundHits = 0; break;
    case 19: t.switchPower = true; break;
    case 20: t.exploit = true; break;
    // Rescue, dash, tool and defensive effects are read at the event site.
  }
}
void Run::action(int slot, const Action& a) {
  auto& p = players[slot];
  if (!p.online || a.phase != epoch) return;
  if (phase == Phase::Lobby && a.op == Op::Configure && slot == host && !p.ready && !local)
    configureRoom(a.value);
  if (phase == Phase::Lobby && a.op == Op::Loadout) p.configure(a.value);
  if (phase == Phase::Lobby && a.op == Op::Kit && !p.ready && Member::validKit(a.value))
    p.kit = a.value;
  if (phase == Phase::Lobby && a.op == Op::Ready)
    p.ready = a.value == 1 && (!grouped || people() >= 2);
  if (phase == Phase::Loading && a.op == Op::Loaded) p.loaded = true;
  if (phase == Phase::Opening && a.op == Op::Pick && p.choice<0 && a.value>=0 && a.value<4)
    p.choice=a.value;
  if (phase == Phase::Draft && a.op == Op::Pick && p.choice < 0 && a.value < 3 && a.value >= 0)
    p.choice = a.value;
  if (phase == Phase::Vote && a.op == Op::Vote && (a.value == 0 || a.value == 1)) p.vote = a.value;
  if (phase == Phase::Result && a.op == Op::Again && a.value >= 0 && a.value <= (local ? 1 : 2)) {
    p.ready = a.value != 0;
    p.backToLobby = a.value == 2;
  }
  if (phase != Phase::Fight) return;
  if (mode == Mode::Endless && a.op == Op::Extract) {
    p.wantsOut = a.value != 0;
    if (evacuating()) finish(Result::Evacuated);
    return;
  }
  if (local && a.op == Op::Pause) paused = a.value != 0;
  auto& f = p.body;
  if (paused || f.hp <= 0 || f.stagger || f.parry) return;
  if ((a.op == Op::Parry || a.op == Op::Rage) && p.carrying) return;
  if (a.op == Op::Fire && p.carrying) { throwCan(slot, a); return; }
  if (a.op == Op::Ping && !p.pingLock) {
    const Vec dir = forward(a.yaw);
    ping = f.at + dir * arena().trace(f.at, dir, 14);
    ping.x = std::clamp(ping.x, -layout().limit, layout().limit);
    ping.z = std::clamp(ping.z, -layout().limit, layout().limit);
    pingTime = 250;
    p.pingLock = 35;
    pingOwner = slot;
    event(Fx::Ping, slot, ping);
  } else if (a.op == Op::Tool && !p.toolLock) {
    useTool(slot);
  } else if (a.op == Op::Gadget && a.value == 0) {
    useGadget(slot);
  } else if (f.press(a)) {
    if (a.op == Op::Dash) {
      if (p.build.tactic==Tactic::Agility) {
        f.dashLock=f.dashLock*3/5;
        f.hp=std::min(f.maxHp,f.hp+6);
      }
      if (p.build.has(Surge)) p.build.surge=kSurgeTicks;
      if (p.tier(Surge,0)) f.shield=std::min(100,f.shield+kSurgeShield);
      if (p.card(22)) f.addEnergy(10);
      if (map == 5) { f.air = 48; f.force = f.force + f.dashDir * (layout().special(f.at)?8.3f:3.8f); }
      event(Fx::Dodge, slot, f.at, f.dashDir);
    }
    if (a.op == Op::Rage) {
      if (p.build.tactic==Tactic::Ready) f.fury+=2*kHz;
      pulseSkill(slot,a.yaw,true);
    }
  }
}
void Run::wound(int slot, int damage, Vec source, Vec impulse) {
  auto& p = players[slot];
  auto& f = p.body;
  if (!p.online || f.hp <= 0 || f.immune > 0) return;
  damage = static_cast<int>(std::lround(static_cast<float>(damage) * kDifficulties[difficulty].damage));
  if (p.card(23)) damage = (damage * 4 + 2) / 5;
  if (p.build.tactic==Tactic::Fortify) damage=(damage*3+2)/4;
  const int absorbed = std::min(damage, f.shield);
  f.shield -= absorbed;
  f.hp = std::max(0, f.hp - (damage - absorbed));
  if (absorbed && !f.shield && p.tier(Aid,2) && !p.build.emergency) shelter(slot,true);
  p.lastHit = 18;
  f.immune = 25;
  if (!f.hp && p.card(17) && !p.endured) { f.hp = 1; f.immune = 2 * kHz; p.endured = true; }
  if (!f.hp) { f.recoil = {}; f.bound=0; f.land(); cast.gauge[slot]=0; }
  if(!f.bound) f.force = f.force + impulse;
  event(Fx::Damage, slot, source, f.at, damage - absorbed);
}
void Run::rescue(int slot) {
  auto& p = players[slot];
  int target = -1;
  if (p.body.grounded && !p.body.stagger && (p.input.controls.held & Use)) {
    for (int j = 0; j < 4; ++j) {
      const auto& o = players[j];
      if (!o.online || o.body.hp > 0) continue;
      if (slot == j && team == 1 && p.selfSave) target = j;
      if (p.body.hp > 0 && (p.body.at - o.body.at).len() < 3.f) target = j;
    }
  }
  if (target != p.target || target == -1) p.revive = 0;
  p.target = target;
  if (target == -1 || ++p.revive < p.rescueTicks()) return;
  auto& down = players[target].body;
  down.hp = down.maxHp / 2;
  if (p.card(13)) down.shield = std::min(100, down.shield + 25);
  down.immune = 150;
  if (slot == target) p.selfSave = false;
  ++p.rescues;
  p.revive = 0;
  event(Fx::Heal, slot, down.at, {}, target);
}
void Run::playerStep(int slot) {
  auto& p = players[slot];
  if (!p.present || !p.online) return;
  rescue(slot);
  supplies(slot);
  if (p.toolLock) --p.toolLock;
  if (p.pingLock) --p.pingLock;
  if (p.lastHit) --p.lastHit;
  auto& f = p.body;
  if (p.build.tactic==Tactic::Regen && f.hp>0 && elapsed>0 && elapsed%(5*kHz)==0)
    f.shield=std::min(100,f.shield+18);
  if (!f.stagger && frozen(f.at)) {
    f.force = f.force * .98f + p.input.controls.direction() * .62f;
  }
  const bool dashing = f.dash > 0 && f.hp > 0;
  auto controls = p.input.controls;
  if (p.carrying) { controls.held &= ~Automatic; f.clicks.clear(); }
  std::array<Disc,kMaxHerd+8> blockers{};
  const Arena field=movement(slot,blockers);
  if (f.hp>0 && !f.bound) {
    Vec separation{};
    for (int i=0;i<4;++i) {
      const auto& mate=players[i];
      if (i==slot || !mate.online || mate.body.hp<=0) continue;
      const Vec gap=f.at-mate.body.at;
      const float d=gap.len(), width=2*kPlayerRadius;
      if(d>=width) continue;
      const Vec away=d<.0001f ? Vec{slot<i?-1.f:1.f,0} : gap*(1.f/d);
      separation=separation+away*((1-d/width)*kAllyPush/kHz);
    }
    if(!dashing && bossId()>=12) for(const auto& chain:herd) {
      if(!chain.worm() || chain.hp<=0 || chain.buried()) continue;
      for(std::size_t j=1;j<chain.links.size();++j) {
        const auto d=f.at-chain.links[j].at;
        const float gap=kPlayerRadius+kWormRadius-d.len();
        if(gap>0) separation=separation+d.unit()*(gap*3.f/kHz);
      }
    }
    f.at=field.move(f.at,separation,kPlayerRadius);
  }
  f.followup=p.build.hunt ? 1.f+static_cast<float>(p.tier(Hunt,2)?kHuntMasterPercent:kHuntPercent)/100.f : 1.f;
  if (p.build.tactic==Tactic::Assault) f.followup*=1.22f;
  f.armorPower=p.tier(Hunt,2) ? 1.f+static_cast<float>(kShatterPercent)/100.f : 1.f;
  if (f.hp>0 && f.fury>0 && f.skillAge>0 && f.skillAge%kSkillPeriod==0 &&
      (f.role==1 || f.role==3)) pulseSkill(slot,controls.yaw,false);
  auto shot = f.step(now, controls, field, herd, frozen(f.at) ? kIceSpeed : 1.f);
  f.followup=f.armorPower=1.f;
  if (dashing) ram(slot);
  if (!shot) return;
  if (!shot->hits.empty()) {
    if (f.role==0 && f.lastHitGun>=0 && f.lastHitGun!=f.gun) f.earnStyle();
    if (f.role==2 && std::any_of(shot->hits.begin(),shot->hits.end(),[](const Hit& h){return h.technique;}))
      f.earnStyle();
    if (f.role==3 && shot->precise) f.earnStyle();
    f.lastHitGun=f.gun;
  }
  trigger(slot,*shot);
  if (f.melee()) event(Fx::Swing, slot, shot->start, shot->end, shot->weapon, f.combo);
  else {
    event(Fx::Shot, slot, shot->start, shot->end, shot->weapon, shot->endHeight >= 0 ? 1 : 0);
    events.back().pattern = shot->pattern;
  }
  reportHits(slot,*shot);
  if (shot->cleave) cutLine(slot,shot->start,(shot->end-shot->start).unit(),false);
  if (shot->relay) event(Fx::Roar,slot,shot->start,shot->end,0,1);
}
void Run::reportHits(int slot, const Shot& report) {
  auto& p=players[slot];
  auto& f=p.body;
  for (const auto& h : report.hits) {
    if (cast.age && bossId()==7 && !cast.broken && leader() && h.id==leader()->id)
      cast.hits+=h.amount;
    if (h.weakKill && f.role != 2 && ++p.weakKills % 3 == 0) {
      p.stock(15, 0);
      event(Fx::Pickup, slot, f.at, {}, 0, 4);
    }
    event(Fx::Hit, slot, h.at, {}, h.amount, (h.critical ? 1 : 0) | (h.killed ? 2 : 0));
    for (auto& s : herd) if (s.id == h.id) {
      s.killer = slot;
      if (s.escort) if (auto* boss = leader()) boss->barrier.participants |= 1 << slot;
    }
  }
}
void Run::step() {
  ++now;
  if (!people()) return;
  for (int i = 0; i < 4; ++i) {
    auto& p = players[i];
    if (!p.present) continue;
    if (!local && now - p.heard >= 30 * kHz) { remove(i); continue; }
    if (!local && p.online && now - p.heard >= 2 * kHz) {
      p.online = false;
      p.ready = p.backToLobby = false;
      p.target = p.loot = -1;
      p.revive = p.channel = 0;
      p.wantsOut = false;
      p.body.clicks.clear();
      cast.gauge[i]=0;
    }
    p.input.idle(now);
  }
  // Tick windows from the previous simulation step before accepting a new
  // dash. A just-armed ability gets its entire server-authoritative interval.
  if (phase == Phase::Fight && !paused && people(true)) {
    advanceBuilds();
    for (auto& p : players) if (p.gadgetLock > 0) --p.gadgetLock;
  }
  for (int i = 0; i < 4; ++i) {
    auto& p = players[i];
    if (!p.present) continue;
    while (auto next = p.input.pop()) action(i, *next);
  }
  if (paused || !people(true)) return;
  ++elapsed;
  if (timer > 0) --timer;
  switch (phase) {
    case Phase::Lobby: if (allReady()) begin(); break;
    case Phase::Loading:
      for (const auto& p : players) {
        if (!p.present || !p.online || p.loaded) continue;
        if (!timer) finish(Result::Lost);
        return;
      }
      if (std::any_of(players.begin(),players.end(),[](const Member& p){return p.present && p.build.primary<0;}))
        change(Phase::Opening,local?0:kOpeningSeconds*kHz);
      else fight();
      break;
    case Phase::Opening:
      for (const auto& p:players) if (p.present && p.choice<0 && (local || timer>0)) return;
      for (auto& p:players) if (p.present && p.build.primary<0)
        p.build.primary=p.choice<0?kRecommended[p.role]:p.choice;
      fight();
      break;
    case Phase::Fight: {
      // The online electorate can change even without another input.
      if (mode == Mode::Endless && evacuating()) { finish(Result::Evacuated); break; }
      ++played;
      if (pingTime) --pingTime;
      for (auto& pack : packs) --pack.life;
      std::erase_if(packs, [](const AmmoPack& pack) { return pack.life <= 0; });
      for (int i = 0; i < 4; ++i) playerStep(i);
      if (bossRound() && usesCans()) canisters();
      enemies();
      if (mode == Mode::Endless) endless();
      mechanisms();
      for(auto& p:players) if(p.online && p.body.hp>0) p.body.history.record(now,p.body.at,p.body.height,p.body.crouched);
      hazardsStep();
      parryStep();
      if (bossRound()) signatureStep();
      bool alive = false;
      for (auto& p : players)
        if (p.online && (p.body.hp > 0 || (team == 1 && p.selfSave))) alive = true;
      if (!alive) { finish(Result::Defeat); break; }
      objectiveStep();
      if (!story() && mode!=Mode::Endless && (goal==Goal::Evac ? carried>=2 : required>0 && progress*2>=required)) {
        for(int i=0;i<4;++i) {
          auto& p=players[i];
          if(!p.present || p.build.primary<0 || p.build.halfway) continue;
          p.build.halfway=true;
          event(Fx::Ability,i,p.body.at,{},p.build.primary,3);
        }
      }
      if (phase == Phase::Fight && !timer) finish(Result::Time);
      break;
    }
    case Phase::Draft:
      for (const auto& p : players)
        if (p.present && p.choice < 0 && (timer || (local && mode==Mode::Endless))) return;
      for (int i = 0; i < 4; ++i) {
        auto& p = players[i];
        if (p.present) apply(i, p.offer[std::max(0, p.choice)]);
      }
      ++stage;
      advance();
      break;
    case Phase::Result:
      // Everyone gets to read and save the result. Only unanimous replay
      // skips the lobby. Any request to reselect keeps the same party together.
      if (allReady()) {
        if (std::any_of(players.begin(), players.end(),
                        [](const Member& p) { return p.present && p.backToLobby; })) returnToLobby();
        else begin();
      }
      break;
    case Phase::Vote: {
      int left = 0, right = 0;
      for (const auto& p : players) {
        if (!p.online) continue;
        if (p.vote < 0 && timer > 0) return;
        if (p.vote == 0) ++left;
        if (p.vote == 1) ++right;
      }
      // The first listed route always wins a tie, including an empty vote.
      if (right > left) route |= 1 << (stage/2);
      load();
      break;
    }
  }
}
bool Run::evacuating() const {
  int votes = 0;
  for (const auto& p : players) if (p.online && p.wantsOut) ++votes;
  return votes > people(true) / 2;
}
void Run::endless() {
  if (incident==1 && elapsed%(8*kHz)==1) {
    for (const auto& p:players) if(p.online && p.body.hp>0 && hazards.size()<22)
      warn({5,p.body.at,{},3.4f,15,84,16});
  }
  if (incident==2 && elapsed%(6*kHz)==1)
    for (auto& s:herd) if (!s.boss()) { s.impulse=s.heading*21.f; s.cooldown=0; }
  if (incident==3 && elapsed%(9*kHz)==1)
    for (auto& p:players) if (p.online && p.body.hp>0) {
      p.body.rage=100;
      p.stock(30,0);
      event(Fx::Pickup,host,p.body.at);
    }
}
void Run::objectiveStep() {
  if (goal == Goal::Hold) return hold();
  if (goal == Goal::Escort) return escort();
  if (goal == Goal::Evac) return evacuate();
  if (bossRound()) {
    regroup();
    progress = bossMax - bossHp;
    required = bossMax;
    if (bossHp <= 0) { ++defeated[bossId()]; complete(); }
  } else {
    progress = slain;
    if (story() && sector < 2 && slain >= (sector + 1) * (quota / 3)) {
      ++sector;
      resupply(90, 18);
    }
    if (spawned >= quota && herd.empty()) complete();
  }
}
}  // namespace ac::remix
