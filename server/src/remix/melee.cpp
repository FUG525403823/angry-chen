#include "remix/run.hpp"
#include <algorithm>
#include <cmath>

namespace ac::remix {
void Run::failParry(int slot) {
  auto& p = players[slot];
  auto& f = p.body;
  if (!f.parry) return;
  f.parry = f.riposte = f.dash = f.combo = f.comboTime = 0;
  f.stagger = kStaggerTicks;
  f.clicks.clear();
  p.justFailed = true;
  event(Fx::Stagger, slot, f.at);
}

bool Run::deflect(int slot, Sheep& s) {
  auto& f = players[slot].body;
  if (!f.parry || !s.charger() || s.state != Intent::Rush) return false;
  const Vec toward = (s.at - f.at).unit();
  if (toward.dot(forward(f.yaw)) < .5f - .00001f) {
    failParry(slot);
    return false;
  }
  f.parry = f.cooldown = 0;
  f.earnStyle();
  f.riposte = 25;
  s.state = Intent::Dizzy;
  s.timer = s.boss() ? 65 : 95;
  s.cooldown = s.timer + 30;
  s.impulse = toward * (s.boss() ? 4.f : 22.f);
  if (s.shielded) s.barrier.half(slot);
  event(Fx::Deflect, slot, f.at, s.at, s.boss() ? 1 : 0);
  return true;
}

void Run::parryStep() {
  // Process contacts before expiring the window. The activation tick is
  // the first of twelve. A failure never consumes one of its own lock ticks.
  for (int i = 0; i < 4; ++i) {
    auto& p = players[i];
    auto& f = p.body;
    if (f.parryLock) --f.parryLock;
    if (f.riposte) --f.riposte;
    if (f.parry == 1) failParry(i);
    else if (f.parry) --f.parry;
    if (f.stagger && !p.justFailed) --f.stagger;
    p.justFailed = false;
  }
}

Shot Fighter::swing(Tick now, const Action& a, const Arena& arena, std::span<Sheep> herd) {
  const bool blade = gun == 1;
  const auto& weapon = spec(gun);
  const auto pose=history.past(now,a.seen,at,height,crouched);
  const auto origin = pose.at;
  const float chest=pose.height+(pose.crouched?.73f:1.1f);
  const auto axis = forward(a.yaw);
  const float reach = weapon.range + (blade ? bladeReach : hammerReach) + .55f * static_cast<float>(tune.pierce);
  Shot report{weaponId(gun),origin,origin+axis*reach,{}};
  combo = blade ? combo%3 + 1 : 0;
  comboTime = blade ? 40 : 0;
  const bool counter = riposte > 0;
  const bool finale = combo == 3;
  report.seen=a.seen;
  report.eye=chest;
  report.counter=counter;
  report.cleave=active(2) && (counter || finale || !blade);
  float power = followup * tune.damage * tune.gunDamage[gun] *
                (counter ? 1.6f : finale ? 1.55f : combo == 2 ? 1.2f : 1.f);
  if (tune.opening && combo == 1) power *= 1.8f;
  if (tune.switchPower && switched) power *= 1.65f;
  if (tune.focus && (counter || !blade)) power *= 1.3f;
  switched = false;
  riposte = 0;
  if (finale) cooldown += 5;
  const int before = kills;
  int arcs = tune.chain;
  const float threshold = std::cos((weapon.spread + (finale ? 19.f : 0.f)) * kRad);
  for (auto& s : herd) {
    if (s.hp <= 0 || s.buried()) continue;
    Vec gap{};
    int link=-2;
    float d=reach+s.radius+.01f;
    auto candidate=[&](Vec atHit,int index,float size) {
      const Vec offset=atHit-origin;
      float dist=offset.len();
      if(dist>=d || dist>reach+size || (blade && dist>.1f && offset.unit().dot(axis)<threshold)) return;
      if(arena.trace(origin,offset.unit(),dist,chest,(1.1f-chest)/std::max(.01f,dist))<dist-.05f) return;
      d=dist;gap=offset;link=index;
    };
    if(s.lift()<=1.65f) candidate(s.history.rewind(now,a.seen,s.at),-1,s.radius);
    for(int j=1;j<static_cast<int>(s.links.size());++j)
      candidate(s.links[j].history.rewind(now,a.seen,s.links[j].at),j,kWormRadius);
    if(link==-2) continue;
    const bool precision = counter || finale || (!blade && d <= 1.6f+s.radius);
    const bool weak = (s.worm() && link==-1) || counter || s.state == Intent::Dizzy || s.mark > 0;
    const bool exploit = tune.exploit && (s.burn || s.slow || s.freeze);
    const int amount = static_cast<int>(std::lround(static_cast<float>(weapon.damage)*power*
                           (weak ? tune.critical : 1.f)*(exploit ? 1.35f : 1.f)));
    if (s.shielded) {
      // Prefer the closest visible attachment within the actual strike arc.
      int part = -1;
      float best = reach+.55f;
      for (int j=0;j<4;++j) {
        const auto& node = s.barrier.parts[j];
        const auto delta = node.at-origin;
        const float dist = delta.len();
        if (!node.hp || dist > best || (blade && dist>.1f && delta.unit().dot(axis)<threshold) ||
            arena.trace(origin,delta.unit(),dist,1.3f)<dist-.05f) continue;
        best = dist;
        part = j;
      }
      const float shieldPower = followup*tune.damage*tune.gunDamage[gun]*
          (counter ? 1.6f : finale ? 1.4f : 1.f) * .8f;
      hurt(s,static_cast<int>(static_cast<float>(weapon.damage)*shieldPower),false,report,part,precision);
      continue;
    }
    hurt(s,amount,weak,report,link,precision);
    if (!s.boss() && (!blade || finale || counter))
      s.impulse = gap.unit() * (blade ? 11.f : 18.f);
    if (tune.mark && shots%4 == 0) s.mark = std::max(s.mark,100);
    s.slow = std::max(s.slow,tune.slow);
    if (tune.burn) { s.burn = std::max(s.burn,tune.burn); s.burnOwner = owner; }
    if (arcs || (tune.kindle && !s.hp)) {
      for (auto& other : herd) {
        if (other.id==s.id || other.worm() || other.hp<=0 || (other.at-s.at).len()>5.f) continue;
        if (tune.kindle && !s.hp) { other.burn=100; other.burnOwner=owner; }
        if (arcs>0) { hurt(other,amount/3,false,report); --arcs; }
      }
    }
  }
  if (!report.hits.empty()) {
    ++hits;
    if (tune.refund && ++refundHits == 4) {
      shield = std::min(100,shield+12);
      refundHits = 0;
    }
    hp = std::min(maxHp,hp+meleeHeal*(kills-before));
  }
  return report;
}
}  // namespace ac::remix
