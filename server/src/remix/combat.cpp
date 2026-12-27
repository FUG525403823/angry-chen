#include "remix/combat.hpp"
#include <algorithm>
#include <cmath>

namespace ac::remix {
namespace {
int scaled(int base, float scale) {
  return std::max(1, static_cast<int>(std::lround(static_cast<float>(base) * scale)));
}
void reduce(int& ticks) { if (ticks > 0) --ticks; }
}  // namespace

Fighter::Fighter() {
  for (std::size_t i = 0; i < kWeapons.size(); ++i) {
    ammo[i] = tune.capacity[i] = kWeapons[i].clip;
    reserve[i] = kWeapons[i].reserve;
  }
}

bool Fighter::startReload() {
  if (reload > 0 || ammo[gun] >= tune.capacity[gun] || reserve[gun] == 0) return false;
  reload = scaled(kWeapons[gun].reload, tune.reload * tune.reloadTime[gun]);
  return true;
}

bool Fighter::press(const Action& a) {
  if (hp <= 0) return false;
  switch (a.op) {
    case Op::Fire:
      if (clicks.size() >= 3) return false;
      clicks.push_back(a);
      return true;
    case Op::Switch:
      if (a.value < 0 || a.value >= 3 || gun == a.value) return false;
      gun = a.value;
      reload = 0;
      clicks.clear();
      switched = true;
      cooldown = gun == 0 && tune.quickDraw ? 0 : std::max(5, cooldown);
      return true;
    case Op::Reload: return startReload();
    case Op::Dash:
      if (dashLock > 0) return false;
      dashDir = forward(a.yaw);
      if (a.x || a.z) dashDir = (dashDir * static_cast<float>(a.z) +
                                  dashDir.right() * static_cast<float>(a.x)).unit();
      dash = tune.dashTicks;
      dashLock = tune.dashCooldown;
      immune = std::max(immune, dash + 2);
      shield = std::min(100, shield + tune.onDash);
      return true;
    case Op::Rage:
      if (rage < 100 || fury > 0) return false;
      fury = tune.rageTicks;
      rage = 0;
      return true;
    default: return false;
  }
}

void Fighter::walk(const Controls& c, const Arena& arena, float speedScale) {
  aimed = (c.held & Aim) != 0;
  yaw = c.yaw;
  pitch = c.pitch;
  const float speed = (c.held & Aim) ? kWalk * .68f : (c.held & Sprint) ? kSprint : kWalk;
  Vec delta = c.direction() * (speed * tune.speed * speedScale / kHz);
  if (dash > 0) delta = dashDir * (static_cast<float>(kDashMeters) / kDashTicks);
  at = arena.move(at, delta + force * (1.f / kHz), .38f);
  force = force * (air > 0 ? .95f : .84f);
  reduce(air);
  height = air > 0 ? 1.36f * std::sin(static_cast<float>(air) * (3.14159265f / 48)) : 0.f;
  reduce(dash);
  reduce(dashLock);
  reduce(immune);
}

std::optional<Shot> Fighter::step(Tick now, const Controls& input, const Arena& arena,
                                  std::span<Sheep> herd, float speedScale) {
  if (hp <= 0) { clicks.clear(); return {}; }
  walk(input, arena, speedScale);
  history.record(now, at, height);
  reduce(cooldown);
  reduce(fury);
  if (reload > 0 && --reload == 0) {
    int count = gun == 2 ? 1 : tune.capacity[gun] - ammo[gun];
    if (reserve[gun] >= 0) {
      count = std::min(count, reserve[gun]);
      reserve[gun] -= count;
    }
    ammo[gun] += count;
    if (gun == 2) startReload();
  }
  if (cooldown > 0) return {};
  const bool autoFire = gun == 1 && (input.held & Automatic) != 0;
  if (clicks.empty() && !autoFire) return {};
  if (ammo[gun] == 0) {
    startReload();
    clicks.clear();
    return {};
  }
  if (reload > 0 && gun != 2) { clicks.clear(); return {}; }
  reload = 0;
  Action a{0, input.seen, 0, Op::Fire, 0, input.yaw, input.pitch};
  if (!clicks.empty()) {
    a = clicks.front();
    clicks.pop_front();
  }
  --ammo[gun];
  ++shots;
  cooldown = scaled(kWeapons[gun].interval, tune.rate * tune.interval[gun] * (fury > 0 ? .69f : 1.f));
  return shoot(now, a, arena, herd);
}

void Fighter::reward() {
  ++kills;
  if (hp > 0) hp = std::min(maxHp, hp + tune.heal);
  if (fury > 0 && tune.extend) fury = std::min(15*kHz, fury + 20);
}

void Fighter::hurt(Sheep& s, int amount, bool critical, Shot& report, int part) {
  if (s.hp <= 0 || amount <= 0) return;
  if (s.shielded) {
    const int dealt = s.barrier.hit(owner, amount, part);
    if (dealt <= 0) return;
    damage += dealt;
    s.flashes = 4;
    for (auto& h : report.hits) if (h.id == s.id) {
      h.amount += dealt;
      h.critical |= part >= 0;
      return;
    }
    report.hits.push_back({s.id, dealt, part >= 0, false, false,
                           part >= 0 ? s.barrier.parts[part].at : s.at});
    return;
  }
  if (s.elite == 3 && !critical) amount = (amount + 1) / 2;
  const int dealt = std::min(s.hp, amount);
  s.hp -= dealt;
  s.flashes = 5;
  damage += dealt;
  if (s.hp == 0) reward();
  if (fury == 0) rage = std::min(100, rage + scaled((s.hp == 0 ? 8 : 0) + (critical ? 2 : 1), tune.rageGain));
  for (auto& hit : report.hits) {
    if (hit.id == s.id) {
      hit.amount += dealt;
      hit.critical |= critical;
      hit.killed = s.hp == 0;
      hit.weakKill = hit.killed && critical;
      return;
    }
  }
  report.hits.push_back({s.id, dealt, critical, s.hp == 0, critical && !s.hp, s.at});
}

Shot Fighter::shoot(Tick now, const Action& a, const Arena& arena, std::span<Sheep> herd) {
  const auto& weapon = kWeapons[gun];
  const auto pose = history.past(now, a.seen, at, height);
  const float eye = 1.55f + pose.height;
  const Vec origin = pose.at;
  const bool focus = tune.focus && aimed;
  float power = tune.damage * tune.gunDamage[gun] * (focus ? 1.3f : 1.f);
  if (tune.opening && ammo[gun] + 1 == tune.capacity[gun]) power *= 1.8f;
  if (tune.switchPower && switched) power *= 1.65f;
  switched = false;
  Shot report{gun, origin, origin + forward(a.yaw) * weapon.range, {}};
  for (int i = 0; i < weapon.pellets; ++i) {
    // One pellet through the reticle, eight around it. Repeatable for replays.
    const float arc = static_cast<float>(i) * .78539816f + static_cast<float>(shots % 7) * .16f;
    const float spread = weapon.spread * tune.spread * tune.dispersion[gun] * (focus ? .5f : 1.f) * (i == 0 ? (gun == 1 ? .43f : 0.f) : 1.f);
    const Vec dir = forward(a.yaw + std::sin(arc) * spread);
    const float slope = std::tan(std::clamp(a.pitch + std::cos(arc) * spread, -85.f, 85.f) * kRad);
    float stop = arena.trace(origin, dir, weapon.range, eye, slope);
    if (slope < 0) stop = std::min(stop, -eye / slope);
    float after = -.001f;
    for (int penetration = 0; penetration <= tune.pierce; ++penetration) {
      Sheep* victim = nullptr;
      float nearest = stop;
      bool crit = false;
      int part = -1;
      for (auto& s : herd) {
        if (s.hp <= 0) continue;
        // A plate can extend outside the body silhouette. Rewind both to the same input.
        if (s.shielded) for (int n = 0; n < 4; ++n) {
          const auto& node = s.barrier.parts[n];
          if (!node.hp) continue;
          const auto sample = node.history.past(now, a.seen, node.at, node.height);
          const Vec gap = sample.at - origin;
          const float d = gap.dot(dir), x = gap.dot(dir.right()), y = eye+slope*d-sample.height;
          if (d <= after || d >= nearest || x*x+y*y > .68f*.68f) continue;
          nearest = d; part = n; victim = &s; crit = true;
        }
        const Vec offset = s.history.rewind(now, a.seen, s.at) - origin;
        const float along = offset.dot(dir);
        const float side = offset.dot(dir.right());
        const float above = eye + slope * along - s.centerY();
        const float radius = s.radius + .09f;
        if (along <= after || along >= nearest || side * side + above * above > radius * radius) continue;
        if (victim == &s && part >= 0 && along + .35f >= nearest) continue;
        nearest = along;
        part = -1;
        victim = &s;
        crit = above > s.radius * .36f || s.state == Intent::Dizzy || s.mark > 0;
      }
      if (i == 0 && penetration == 0) {
        report.end = origin + dir * nearest;
        if (nearest < weapon.range) report.endHeight = std::max(0.f, eye + slope * nearest);
      }
      if (!victim) break;
      after = nearest;
      const float falloff = gun == 2 && nearest > 10 ? .68f : 1.f;
      const float mult = (crit ? tune.critical : 1.f) * (fury > 0 ? 1.55f : 1.f) * falloff;
      if (victim->shielded) {
        const float bonus = part >= 0 ? tune.critical / 1.6f : 1.f;
        hurt(*victim, scaled(weapon.damage, power * bonus * falloff * (fury ? 1.55f : 1.f)), false, report, part);
        break;
      }
      const bool exposed = tune.exploit && (victim->burn || victim->slow || victim->freeze);
      hurt(*victim, scaled(weapon.damage, mult * power * (exposed ? 1.35f : 1.f)), crit, report);
      if (tune.kindle && !victim->hp) {
        for (auto& other : herd) {
          if (other.hp <= 0 || other.shielded || (other.at - victim->at).len() > 4.f) continue;
          other.burn = std::max(other.burn, 100);
          other.burnOwner = owner;
        }
      }
      if (tune.mark && shots % 4 == 0) victim->mark = 100;
      if (tune.burn) victim->burnOwner = owner;
      victim->slow = std::max(victim->slow, tune.slow);
      victim->burn = std::max(victim->burn, tune.burn);
      if (gun == 2 && !victim->boss())
        victim->impulse = victim->impulse + dir * (2.f * tune.knockback);
      if (i == 0) {
        int hops = tune.chain + (fury > 0 ? 2 : 0);
        for (auto& other : herd) {
          if (hops == 0) break;
          if (other.id == victim->id || other.hp <= 0 || (other.at - victim->at).len() > 5.f) continue;
          hurt(other, scaled(weapon.damage, .6f * power), false, report);
          --hops;
        }
      }
    }
  }
  if (!report.hits.empty()) {
    ++hits;
    if (tune.refund && ++refundHits == 4) {
      ammo[gun] = std::min(tune.capacity[gun], ammo[gun] + 1);
      refundHits = 0;
    }
  }
  return report;
}
}  // namespace ac::remix
