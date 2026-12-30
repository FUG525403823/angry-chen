#include "remix/run.hpp"
#include <algorithm>

namespace ac::remix {

// Lobby commands travel in the same ordered stream as Ready. The three
// two-bit mod slots are one atomic choice. Value zero is stock on each gun.
void Member::configure(int option) {
  if (ready || option < 0) return;
  if (option < kTools) tool = option;
  if (8 <= option && option < 8 + kContracts) contract = option - 8;
  if (16 <= option && option < 80) mods = option - 16;
  if (80 <= option && option < 86) skin = option - 80;
  if (88 <= option && option < 94) title = option - 88;
  if (96 <= option && option < 100) role = option - 96;
}

void Member::equip(int slot) {
  body = Fighter{};
  cards = 0;
  build = {};
  relics = bonus = 0;
  lastRelic = -1;
  weakKills = breaks = 0;
  carrying = false;
  stationLock = {};
  body.owner = slot;
  body.upgrades = (kit >> 2) & 7;
  body.secondSeries = (kit >> 9) & 7;
  body.choose(role);
  gadgetUses = gadget() ? kGadgetUses : 0;
  gadgetLock = 0;
  auto& t = body.tune;
  switch (mod(0)) {
    case 1: t.gunDamage[0] = 1.35f; t.interval[0] = 1.33f; break;
    case 2: t.capacity[0] += 8; t.reloadTime[0] = 1.2f; break;
    case 3: t.quickDraw = true; t.capacity[0] -= 2; break;
  }
  if (role == 2) {
    switch (mod(1)) {
      case 1: t.interval[1] = .8f; t.gunDamage[1] = .9f; break;
      case 2: body.bladeReach = .8f; break;
      case 3: body.meleeHeal += 4; break;
    }
    switch (mod(2)) {
      case 1: body.hammerReach = .9f; break;
      case 2: t.gunDamage[2] = 1.35f; t.interval[2] = 1.2f; break;
      case 3: t.interval[2] = .78f; break;
    }
  } else if (role == 3) {
    switch (mod(1)) {
      case 1: t.interval[1] = .8f; t.gunDamage[1] = .88f; break;
      case 2: body.partDamage *= 1.4f; --t.capacity[1]; break;
      case 3: t.capacity[1] += 4; t.reloadTime[1] = 1.35f; break;
    }
    switch (mod(2)) {
      case 1: t.dispersion[2] = .45f; break;
      case 2: t.gunDamage[2] = 1.18f; t.dispersion[2] = 1.25f; break;
      case 3: t.capacity[2] += 12; t.reloadTime[2] = 1.15f; break;
    }
  } else {
    switch (mod(1)) {
      case 1: t.interval[1] = .8f; t.gunDamage[1] = .88f; break;
      case 2: t.dispersion[1] = .25f; t.capacity[1] -= 5; break;
      case 3: t.capacity[1] += 20; t.reloadTime[1] = 1.35f; break;
    }
    switch (mod(2)) {
      case 1: t.dispersion[2] = .6f; t.knockback = .5f; break;
      case 2: t.dispersion[2] = 1.2f; t.knockback = 2; break;
      case 3: t.reloadTime[2] = .65f; --t.capacity[2]; break;
    }
  }
  switch (contract) {
    case 1:
      body.maxHp -= 30;
      body.hp = body.maxHp;
      t.damage = 1.2f;
      break;
    case 2:
      // Ammunition contracts must still carry a cost on a pistol-free run.
      // Apply this after the blade mod, before any in-run cards or relics.
      if (role == 2) body.meleeHeal /= 2;
      break;
    case 3: t.dashCooldown += kHz; break;
    case 4: t.speed *= .85f; break;
    case 6:
      t.reload *= 1.5f;
      if (role == 2) {
        t.interval[1] *= 1.15f;
        t.interval[2] *= 1.15f;
      }
      break;
  }
}

void Member::stock(int rifle, int shell) {
  // Rewards are expressed in standard rounds and scale with the active magazines.
  for (int i : {1, 2}) {
    const int base = i == 1 ? rifle : shell;
    if (base <= 0 || body.reserve[i] < 0) continue;
    const int clip = kWeapons[i].clip;
    const int amount = (base * body.tune.capacity[i] + clip - 1) / clip;
    body.reserve[i] = std::min(body.baseReserve(i) * 4, body.reserve[i] + amount);
  }
}
void Member::discover(int id) {
  if (id < 0 || id >= kRelics || relic(id)) return;
  relics |= 1 << id;
  lastRelic = id;
  switch (id) {
    case 0: body.tune.heal += 2; break;
    case 1: body.tune.speed *= 1.12f; break;
    case 2: body.tune.critical += .5f; break;
    case 3: body.maxHp += 18; if (body.hp > 0) body.hp += 18; break;
    case 4: ++body.tune.chain; break;
    case 5: toolLock = toolLock * 3 / 4; break;
  }
}

void Run::rewardStage() {
  for (auto& p : players) {
    if (!p.present) continue;
    p.lastRelic = -1;
    if (p.contract && p.online) {
      score += 350;
      p.bonus += 350;
    }
    if (!bossRound() && !(mode == Mode::Tour && goal == Goal::Escort)) continue;
    if (p.relics == (1 << kRelics) - 1) continue;
    int id = random(kRelics);
    while (p.relic(id)) id = (id + 1) % kRelics;
    p.discover(id);
  }
}

void Run::impact(int slot, Sheep& s, int damage) {
  if (s.hp <= 0 || s.buried()) return;
  Shot report{};
  players[slot].body.hurt(s, damage, false, report);
  s.killer = slot;
  if (s.escort) if (auto* boss = leader()) boss->barrier.participants |= 1 << slot;
  if (!report.hits.empty())
    event(Fx::Hit, slot, s.at, {}, report.hits.front().amount, report.hits.front().killed ? 2 : 0);
}

void Run::useTool(int slot) {
  auto& p = players[slot];
  const auto center = p.body.at;
  p.toolLock = (p.contract == 5 ? 27 : 18) * kHz;
  if (p.relic(5)) p.toolLock = p.toolLock * 3 / 4;
  if (p.tier(Aid,0)) p.toolLock = p.toolLock*(100-kToolDiscount)/100;
  if (p.build.tactic==Tactic::Tools) p.toolLock /= 2;
  if (p.body.role==1) p.body.earnStyle();
  if (p.build.has(Aid)) shelter(slot,false);
  for (auto& other : players) {
    auto& body = other.body;
    if (!other.online || body.hp <= 0 || (body.at - center).len() > 7.f) continue;
    if (p.tool == 0) body.hp = std::min(body.maxHp, body.hp + 38);
    if (p.tool == 2) {
      body.shield = std::min(100, body.shield + 28);
      other.stock(60, 12);
    }
    if (p.card(21)) {
      if (body.role == 2) body.shield = std::min(100, body.shield + 12);
      else other.stock(30, 6);
    }
  }
  if (p.tool == 1) {
    for (auto& s : herd) {
      if (s.boss() || (s.at - center).len() > 7.f) continue;
      s.freeze = 5 * kHz;
      impact(slot, s, 45);
    }
  }
  event(Fx::Tool, slot, center, {}, p.tool);
}
void Run::useGadget(int slot) {
  auto& p = players[slot];
  const int id = p.gadget();
  if (id < 1 || id > static_cast<int>(kGadgetAmounts.size()) || p.gadgetUses <= 0 ||
      p.gadgetLock || p.carrying) return;
  auto& f = p.body;
  const int power = kGadgetAmounts[id - 1];
  int amount = 0;
  if (id <= 3) {
    if (id == 3 && f.fury) return;
    int& stat = id == 1 ? f.shield : id == 2 ? f.hp : f.rage;
    const int limit = id == 2 ? f.maxHp : 100;
    amount = std::min(limit - stat, power);
    if (amount <= 0) return;
    stat += amount;
  } else if (id == 4) {
    // Refresh to a fixed duration without stacking with a dash or revival.
    if (f.immune >= power * kHz) return;
    f.immune = power * kHz;
    amount = power;
  } else if (id == 5) {
    amount = std::min(p.toolLock, power * kHz);
    if (!amount) return;
    p.toolLock -= amount;
  } else {
    const auto scene = arena();
    for (auto& s : herd) {
      if (s.hp <= 0 || s.boss() || s.shielded) continue;
      const Vec gap = s.at - f.at;
      const float d = gap.len();
      if (d > kPulseMeters || scene.trace(f.at, gap.unit(), d, 1.f) < d - .05f) continue;
      impact(slot, s, power);
      ++amount;
    }
    if (!amount) {
      event(Fx::Pickup, slot, f.at, {}, 0, 4 + id);
      return;
    }
  }
  --p.gadgetUses;
  p.gadgetLock = p.gadgetUses ? kGadgetCooldown : 0;
  event(Fx::Pickup, slot, f.at, {}, amount, 4 + id);
}

void Run::ram(int slot) {
  auto& p = players[slot];
  if (!p.card(15)) return;
  for (auto& s : herd) {
    if (s.boss() || s.hp <= 0 || (s.rammed && now - s.rammed < kDashTicks) ||
        (s.at - p.body.at).len() > s.radius + 1.2f) continue;
    s.impulse = p.body.dashDir * 31.f;
    s.rammed = now;
    impact(slot, s, 60);
  }
}

void Run::eliteStep(Sheep& s, int target) {
  if (s.elite == 4) {
    for (auto& p : players) {
      const Vec gap = s.at - p.body.at;
      if (p.online && p.body.hp > 0 && gap.len() < 8 && !p.body.dash)
        p.body.force = p.body.force + gap.unit() * .41f;
    }
  }
  if (s.elite == 5 && (now + s.id) % (3 * kHz) == 0) {
    for (auto& other : herd) {
      if (other.hp <= 0 || other.boss() || s.id == other.id || (other.at - s.at).len() > 6.f) continue;
      other.hp = std::min(other.maxHp, other.hp + 24);
    }
    event(Fx::Pickup, target, s.at, {}, 24);
  }
  if (s.elite == 6 && (now + s.id) % (4 * kHz) == 0 && hazards.size() < 24)
    warn({6, players[target].body.at, {}, 2.3f, 12, 62, 14});
}
}  // namespace ac::remix
