#include "remix/run.hpp"
#include <algorithm>
#include <cmath>

namespace ac::remix {
int Barrier::hit(int slot, int amount, int part) {
  if (hp <= 0 || amount <= 0 || part >= static_cast<int>(parts.size())) return 0;
  if (part >= 0) {
    auto& node = parts[part];
    if (node.hp <= 0) return 0;
    amount = std::min(amount, node.hp);
    node.hp -= amount;
    if (node.hp == 0) hp = std::max(0, hp - maximum / 2);
  } else {
    amount = std::min(amount, hp);
    hp -= amount;
  }
  if (slot >= 0 && slot < 4) participants |= 1 << slot;
  return amount;
}

void Barrier::scale(int online, int difficulty) {
  // Preserve progress at a disconnect. A late resume must not undo a break.
  const int team = std::clamp(online, 1, 4);
  const int factor = 2 * team * (difficulty + 9);
  const int next = 72 * factor, part = 27 * factor;
  if (next == maximum) return;
  hp = maximum ? (hp * next + maximum - 1) / maximum : next;
  if (durability) for (auto& p : parts)
    p.hp = (p.hp * part + durability - 1) / durability;
  maximum = next;
  durability = part;
}

Sheep* Run::leader() {
  for (auto& s : herd) if (s.boss()) return &s;
  return nullptr;
}
const Sheep* Run::leader() const {
  for (const auto& s : herd) if (s.boss()) return &s;
  return nullptr;
}

void Run::weakParts(Sheep& boss) {
  auto& b = boss.barrier;
  const auto& shape=kBossShapes[boss.bossId];
  const int id=boss.bossId;
  for (int i = 0; i < 4; ++i) {
    auto& node = b.parts[i];
    if (!node.hp) continue;
    const float side = i % 2 ? 1.f : -1.f;
    const float a = static_cast<float>(elapsed) * (id == 1 ? 1.12f : 1.55f);
    if (id == 1 || id == 4 || i >= 2) {
      node.at = boss.at + forward(a) * (side * shape.orbit);
      const float orbit = side * std::sin(a * kRad * 2.f);
      node.height = id == 4 ? 1.04f + 2.36f * std::abs(orbit) : 2.52f + .66f * orbit;
    } else {
      node.at=boss.at+boss.heading.right()*(side*shape.mountX)+boss.heading*shape.mountZ;
      node.height=shape.mountY;
    }
    node.history.record(now, node.at, node.height);
  }
}

void Run::guards() {
  const int id=bossId();
  if(id!=1 && id!=3 && id!=7 && id!=9) return;
  for (int i = 0; i < 2 && herd.size() < kMaxHerd; ++i) {
    const auto pos = layout().nodes[1 + (i + (formations - 1) * 2) % 4];
    spawn(id==7 ? Breed::Gold : id==9 ? Breed::Palladium : id==1 ? Breed::Ram : Breed::Tank, pos);
    auto& guard = herd.back();
    guard.escort = true;
    guard.elite = 0;
    guard.hp = guard.maxHp = 390 * people(true) * (difficulty + 9) / 10;
    ++escorts;
  }
}

void Run::regroup() {
  auto* boss = leader();
  if (!boss || boss->worm() || bossHp <= 0) return;
  auto& b = boss->barrier;
  if (boss->shielded) {
    b.scale(people(true), difficulty);
    for (auto& guard : herd) {
      if (!guard.escort || guard.hp <= 0) continue;
      const int maxHp = 390 * people(true) * (difficulty + 9) / 10;
      if (maxHp == guard.maxHp) continue;
      guard.hp = (guard.hp * maxHp + guard.maxHp-1) / guard.maxHp;
      guard.maxHp = maxHp;
    }
    weakParts(*boss);
    escorts = static_cast<int>(std::count_if(herd.begin(), herd.end(), [](const Sheep& s) { return s.escort; }));
    if (b.hp > 0) return;
    boss->shielded = false;
    boss->state = Intent::Dizzy;
    boss->timer = boss->exposed = 3 * kHz;
    boss->freeze = 0;
    boss->impulse = {};
    boss->cooldown = 3 * kHz + 25;
    score += 280;
    escorts = 0;
    if(mode!=Mode::Challenge) for (auto& s : herd) s.escort = false;
    for (int i = 0; i < 4; ++i) {
      auto& p = players[i];
      p.carrying = false;
      if (!p.present) continue;
      if (b.participants & (1 << i)) ++p.breaks;
      p.stock(60, 12);
      p.body.shield = std::min(100, p.body.shield + 15);
    }
    event(Fx::Shatter, host, boss->at);
    canLocks = {};
    cans = {};
    b = {};
    // A direct armour break also dismisses any surviving guards. They must
    // not carry into the next challenge phase or pay an unearned kill.
    if(mode==Mode::Challenge) std::erase_if(herd,[](const Sheep& s){return s.escort;});
    return;
  }
  const int rounds = goal == Goal::King ? 3 : 2;
  if (boss->exposed || formations >= rounds || bossHp * (rounds+1) > bossMax * (rounds-formations)) return;
  ++formations;
  boss->shielded = true;
  b = {};
  b.scale(people(true), difficulty);
  const int count = bossId()==5 || bossId()==11 ? 4 : bossId()==3 ? 0 : 2;
  for (int i = 0; i < count; ++i) b.parts[i].hp = b.durability;
  weakParts(*boss);
  guards();  // May reallocate herd. Do not keep a boss pointer past this line.
}

bool Run::shieldCrash(Sheep& boss, Vec edge, int slot) {
  if(!boss.shielded || (boss.bossId!=0 && boss.bossId!=4 && boss.bossId!=6 && boss.bossId!=10)) return false;
  if(boss.bossId==6 && !arena().free(edge,boss.radius)) {
    boss.barrier.half(slot);
    boss.state=Intent::Dizzy; boss.timer=35; boss.cooldown=68; boss.volley=0;
    event(Fx::Crash,std::max(0,slot),boss.at);
    return true;
  }
  for (const auto& box : layout().boxes) {
    if (map == 0 ? (box.material != 0 && box.material != 2) : box.material != 11) continue;
    if (std::abs(edge.x-box.center.x) > box.half.x+boss.radius ||
        std::abs(edge.z-box.center.z) > box.half.z+boss.radius) continue;
    boss.barrier.half(slot);
    boss.state = Intent::Dizzy;
    boss.timer = 35;
    boss.cooldown = 68;
    event(Fx::Crash, std::max(0,slot), boss.at);
    return true;
  }
  return false;
}

void Run::throwCan(int slot, const Action& action) {
  auto& p = players[slot];
  auto& can = cans[slot];
  if (can.life || !usesCans()) return;
  const float pitch = std::clamp(action.pitch, -60.f, 60.f) * kRad;
  can = {p.body.at, forward(action.yaw) * (20.f*std::cos(pitch)), p.body.eye(),
         5.f+20.f*std::sin(pitch), slot, 2*kHz};
  p.carrying = false;
  p.body.cooldown = std::max(14,p.body.cooldown);
  p.body.clicks.clear();
}

void Run::canisters() {
  auto* boss = leader();
  if (!boss || !boss->shielded) return;
  for (int& lock : canLocks) if (lock) --lock;
  for (int i = 0; i < 4; ++i) {
    auto& p = players[i];
    auto& can = cans[i];
    if (can.life) {
      can.vy -= 16.f/kHz;
      const auto step = can.velocity * (1.f/kHz);
      const float travelled = step.len();
      const float slope = can.vy / std::max(.01f,can.velocity.len());
      const float stop = arena().trace(can.at,step.unit(),travelled,can.y,slope,.12f);
      can.at = can.at + step.unit()*stop;
      can.y += stop*slope;
      const float d = (can.at-boss->at).len();
      const bool contact = d < boss->radius+.35f && can.y <= 3.7f;
      if (--can.life == 0 || contact || stop < travelled || can.y <= .12f ||
          std::max(std::abs(can.at.x),std::abs(can.at.z)) > layout().limit) {
        const bool hit = d <= 4.2f && can.y < 5.f &&
          arena().trace(can.at,(boss->at-can.at).unit(),d,std::max(.2f,can.y)) >= d-.15f;
        if (hit) boss->barrier.half(i);
        event(Fx::Canister, i, can.at, {}, hit ? 1 : 0);
        can = {};
      }
    }
    if (p.body.hp <= 0 || !p.online) { p.carrying = false; continue; }
    if (can.life || p.carrying || !p.body.grounded || p.body.stagger || p.body.parry || p.revive || !(p.input.controls.held & Use)) continue;
    for (int j = 0; j < 2; ++j) {
      const auto pos = layout().nodes[2+j];
      if (canLocks[j] || (pos-p.body.at).len() > 2.5f) continue;
      canLocks[j] = 3*kHz;
      p.carrying = true;
      p.body.clicks.clear();
      event(Fx::Pickup, i, pos);
      break;
    }
  }
}
}  // namespace ac::remix
