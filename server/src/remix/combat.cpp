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

void Recoil::settle(const GunPattern& pattern, const Controls& input, bool dashing) {
  if (pattern.kicks.empty()) { *this = {}; return; }
  const bool moving = input.x != 0 || input.z != 0;
  motion = dashing ? 2.1f : !moving ? 0.f : (input.held & Aim) ? .48f :
           (input.held & Sprint) ? 1.48f : .72f;
  // Keep one impulse visible at snapshot rate. The ratio of consecutive
  // samples reaches exactly zero, without an abrupt cutoff at the last tick.
  if (quiet >= std::max(pattern.settleTicks, pattern.spreadTicks)) return;
  if (++quiet <= pattern.holdTicks) return;
  auto ratio = [this](int end) {
    const float left = static_cast<float>(std::max(0, end - quiet));
    return left / (left + 1.f);
  };
  if (pitch || yaw) {
    const float decay = std::pow(ratio(pattern.settleTicks), pattern.returnPower);
    pitch *= decay;
    yaw *= decay;
  }
  if (bloom) bloom *= std::pow(ratio(pattern.spreadTicks), .8f);
  // An ordinary burst starts over after recovery. A break-action fires
  // the other barrel even when there was a pause between its two shots.
  if (quiet >= pattern.settleTicks && !pattern.alternate) next = 0;
}

void Recoil::kick(int weaponId, bool aimed, int sustained, float stability) {
  const auto& weapon = kWeapons[weaponId];
  const auto& pattern = kPatterns[weaponId];
  const auto impulse = pattern.kicks[next];
  next = (next + 1) % static_cast<int>(pattern.kicks.size());
  const float grip = stability * (aimed ? pattern.aimKick : 1.f) * (1.f - kBraceStep * static_cast<float>(sustained));
  pitch = std::min(pattern.pitchCap, pitch + weapon.recoil * grip * impulse.rise * (1.f - kRecoilTaper * pitch));
  yaw = std::clamp(yaw + weapon.drift * grip * impulse.side, -kDriftLimit, kDriftLimit);
  bloom = std::min(weapon.maxBloom, bloom + weapon.bloom);
  quiet = 0;
}

float Fighter::cone(bool afterShot) const {
  if (melee() || hp <= 0) return 0;
  const int id = weaponId(gun);
  const auto& w = spec(gun);
  const auto& pattern = kPatterns[id];
  const float bloom = afterShot ? std::min(w.maxBloom, recoil.bloom + w.bloom) : recoil.bloom;
  if (grounded && !landing && bloom == 0 && recoil.motion == 0 &&
      (pattern.firstShot == Precision::Steady || (aimed && pattern.firstShot == Precision::Aimed))) return 0;
  const int braced = afterShot && id == 3 ? std::min(12, sustained+1) : sustained;
  const float brace = 1.f - kBraceStep * static_cast<float>(braced);
  const float aim = aimed ? w.aimScale * (tune.focus ? .5f : 1.f) : 1.f;
  const float motion = recoil.motion * pattern.motionScale;
  const float stance=grounded ? (crouched?.76f:1.f) : 1.75f;
  const float penalty=grounded ? .55f*static_cast<float>(landing)/kLandingTicks : (id==7?5.5f:1.05f);
  return (w.spread * (1.f + motion) + bloom) * brace * tune.spread * tune.dispersion[gun] * aim * (active(1) ? .5f : 1.f)*stance+penalty;
}

Fighter::Fighter() { choose(0); }

void Fighter::choose(int id) {
  recoil = {};
  role = std::clamp(id, 0, 3);
  if (role == 1) { maxHp = hp = 135; tune.speed *= .9f; }
  if (role == 3) { maxHp = hp = 80; tune.critical = 2.2f; partDamage = 1.25f; }
  for (int i = 0; i < 3; ++i) {
    ammo[i] = tune.capacity[i] = spec(i).clip;
    reserve[i] = baseReserve(i);
  }
}

bool Fighter::startReload() {
  if (stagger || parry || melee() || reload > 0 || ammo[gun] >= tune.capacity[gun] || reserve[gun] == 0) return false;
  const float tactical = role == 0 && ammo[gun] > 0 ? .76f : 1.f;
  reload = scaled(spec(gun).reload, tune.reload * tune.reloadTime[gun] * tactical);
  return true;
}

bool Fighter::press(const Action& a) {
  if (hp <= 0 || stagger || parry) return false;
  switch (a.op) {
    case Op::Parry:
      if (role != 2 || gun != 1 || parryLock || dash || reload) return false;
      clicks.clear();
      parry = kParryTicks;
      parryLock = kParryCooldown;
      riposte = 0;
      return true;
    case Op::Fire:
      if (clicks.size() >= 3) return false;
      clicks.push_back(a);
      return true;
    case Op::Switch:
      if (a.value < 0 || a.value >= 3 || gun == a.value) return false;
      gun = a.value;
      recoil = {};
      reload = 0;
      clicks.clear();
      switched = true;
      if (active(0)) ammo[gun]=tune.capacity[gun];
      combo = comboTime = sustained = streakTime = riposte = 0;
      cooldown = gun == 0 && tune.quickDraw ? 0 :
                 role == 0 ? std::clamp(cooldown, 3, 6) : std::max(6, cooldown);
      // Drawing another weapon may be quick, cycling the same barrel isn't.
      cooldown=std::max(cooldown,recovery[gun]);
      return true;
    case Op::Reload: return startReload();
    case Op::Jump:
      if (bound || !grounded || air || dash || landing>kLandingTicks/2) return false;
      vertical=kJumpSpeed;
      grounded=false;
      tucked=false;
      return true;
    case Op::Dash:
      if (dashLock > 0 || bound || !grounded || air) return false;
      dashDir = forward(a.yaw);
      if (a.x || a.z) dashDir = (dashDir * static_cast<float>(a.z) +
                                  dashDir.right() * static_cast<float>(a.x)).unit();
      dash = tune.dashTicks;
      dashLock = tune.dashCooldown;
      if(!competitive) immune = std::max(immune, dash + 2);
      shield = std::min(100, shield + tune.onDash);
      return true;
    case Op::Rage:
      if (rage < 100 || fury > 0) return false;
      fury = tune.rageTicks;
      rage = energyRemainder = skillAge = extension = steady = 0;
      if (role==0) {
        ammo=tune.capacity;
        reload=0;
        lastFired=-1;
      }
      if (role==1) recoil={};
      return true;
    default: return false;
  }
}

// Holding crouch in a jump tucks the feet only once. Crouching does
// not lower the model origin or move the camera through the floor.
void Fighter::climb(const Arena& arena, Vec delta, bool low) {
  reduce(landing);
  const float body=low?kLowHeight:kStandHeight;
  if(arena.layered()) at=arena.travel(at,delta,kPlayerRadius,body,height,grounded?kStepUp:0.f);
  else if(!bound) at=arena.move(at,delta,kPlayerRadius);
  if(air>0) {
    --air;
    grounded=air==0;
    height=1.36f*std::sin(static_cast<float>(air)*(3.14159265f/48));
    vertical=0;
    if(grounded) landing=kLandingTicks;
    return;
  }
  float floor=0,cap=100;
  if(arena.layered()) arena.support(at,kPlayerRadius,height,body,0,floor,cap);
  if(grounded && height<=floor+.001f) {height=floor;return;}
  if(grounded) { grounded=false; tucked=true; }
  if(low && !tucked && vertical>0) {
    height=std::min(height+kTuck,cap-body);
    tucked=true;
  }
  height+=(vertical-.5f*kGravity/kHz)/kHz;
  vertical-=kGravity/kHz;
  if(height+body>cap) {height=cap-body;vertical=std::min(0.f,vertical);}
  if(height<=floor) {
    height=floor;
    grounded=true;
    tucked=false;
    if(vertical < -2.f) landing=kLandingTicks;
    vertical=0;
  }
}

void Fighter::walk(const Controls& c, const Arena& arena, float speedScale) {
  aimed = !stagger && (c.held & Aim) != 0;
  yaw = c.yaw;
  pitch = c.pitch;
  bool low=(c.held&Crouch)!=0;
  if(!low && crouched && arena.layered()) {
    float floor=0,cap=0;
    low=!arena.support(at,kPlayerRadius,height,kStandHeight,0,floor,cap);
  }
  crouched=low;
  const float speed = crouched ? kWalk*kCrouchScale : (c.held & Aim) ? kWalk * (active(3) ? 1.f : .68f) : (c.held & Sprint) ? kSprint : kWalk;
  Vec delta = c.direction() * (speed * tune.speed * speedScale / kHz);
  if (bound) { dash = 0; force = {}; }
  if (stagger || bound) delta = {};
  else if (dash > 0) delta = dashDir * (static_cast<float>(kDashMeters) / kDashTicks);
  climb(arena,delta+force*(1.f/kHz),low);
  force = force * (air > 0 ? .95f : .84f);
  reduce(dash);
  reduce(dashLock);
  reduce(immune);
}

std::optional<Shot> Fighter::step(Tick now, const Controls& input, const Arena& arena,
                                  std::span<Sheep> herd, float speedScale) {
  if (hp <= 0) { clicks.clear(); recoil = {}; return {}; }
  recoil.settle(kPatterns[weaponId(gun)], input, dash > 0);
  walk(input, arena, speedScale);
  history.record(now, at, height,crouched);
  reduce(cooldown);
  for (int& remaining:recovery) reduce(remaining);
  skillStep(input);
  if (comboTime && --comboTime == 0) combo = 0;
  if (streakTime && --streakTime == 0) sustained = 0;
  if (stagger || parry) { clicks.clear(); return {}; }
  if (reload > 0 && --reload == 0) {
    int count = shellLoad() ? 1 : tune.capacity[gun] - ammo[gun];
    if (reserve[gun] >= 0) {
      count = std::min(count, reserve[gun]);
      reserve[gun] -= count;
    }
    ammo[gun] += count;
    if (shellLoad()) startReload();
  }
  if (cooldown > 0) return {};
  const bool autoFire = automatic() && (input.held & Automatic) != 0;
  if (clicks.empty() && !autoFire) return {};
  if (!melee() && ammo[gun] == 0) {
    startReload();
    clicks.clear();
    return {};
  }
  if (reload > 0 && !shellLoad()) { clicks.clear(); return {}; }
  reload = 0;
  Action a{0, input.seen, 0, Op::Fire, 0, input.yaw, input.pitch};
  if (!clicks.empty()) {
    a = clicks.front();
    clicks.pop_front();
  }
  ++shots;
  const float haste=active(0)?.8f:active(2) && melee()?.8f:1.f;
  cooldown = scaled(spec(gun).interval, tune.rate * tune.interval[gun] * haste);
  if (melee()) return swing(now, a, arena, herd);
  recovery[gun]=cooldown;
  --ammo[gun];
  auto shot = shoot(now, a, arena, herd);
  // Use the pre-shot aim for the entire pattern. Kick belongs to the next round.
  lastFired=gun;
  recoil.kick(weaponId(gun), aimed, sustained, (active(1)?.5f:1.f)*(grounded && crouched?.8f:1.f));
  if (weaponId(gun) == 3) { sustained = std::min(12, sustained+1); streakTime = 15; }
  return shot;
}

void Fighter::reward() {
  ++kills;
  if (hp > 0) hp = std::min(maxHp, hp + tune.heal);
  if (fury > 0 && tune.extend && extension < 4*kHz) {
    fury += 20;
    extension += 20;
  }
}

void Fighter::hurt(Sheep& s, int amount, bool critical, Shot& report, int part, bool technique) {
  if (s.hp <= 0 || amount <= 0 || s.buried()) return;
  if (s.shielded) {
    const int dealt = s.barrier.hit(owner, scaled(amount,armorPower), part);
    if (dealt <= 0) return;
    damage += dealt;
    s.flashes = 4;
    for (auto& h : report.hits) if (h.id == s.id) {
      h.amount += dealt;
      h.critical |= part >= 0;
      h.technique |= technique;
      return;
    }
    report.hits.push_back({s.id, dealt, part >= 0, false, false,
                           part >= 0 ? s.barrier.parts[part].at : s.at, technique});
    return;
  }
  // A critical hit on the belly, a flank or a stun bypasses the guard.
  if (s.breed==Breed::Platinum && !critical && s.state!=Intent::Dizzy &&
      (at-s.at).unit().dot(s.heading)>.5f) amount=(amount+1)/2;
  else if (s.elite == 3 && !critical) amount = (amount + 1) / 2;
  const int dealt = std::min(s.hp, amount);
  s.hp -= dealt;
  s.flashes = 5;
  damage += dealt;
  const bool slain=s.hp==0 && !s.worm();
  if (slain) reward();
  if(s.worm() && s.canCut(part)) s.links[part].wear+=dealt;
  const auto contact=s.worm() && part>0?s.links[part].at:s.at;
  for (auto& hit : report.hits) {
    if (hit.id == s.id) {
      hit.amount += dealt;
      hit.critical |= critical;
      hit.technique |= technique;
      hit.killed = slain; hit.at=contact;
      hit.weakKill = hit.killed && critical;
      return;
    }
  }
  report.hits.push_back({s.id, dealt, critical, slain, critical && slain, contact, technique});
}

Shot Fighter::shoot(Tick now, const Action& a, const Arena& arena, std::span<Sheep> herd) {
  const auto& weapon = spec(gun);
  const auto pose = history.past(now, a.seen, at, height,crouched);
  const float eye = pose.eye();
  const Vec origin = pose.at;
  const bool focus = tune.focus && aimed;
  float power = followup * tune.damage * tune.gunDamage[gun] * (focus ? 1.3f : 1.f);
  const bool relay=active(0) && lastFired!=gun;
  if (relay) power*=1.6f;
  if (active(3) && aimed) power*=1.35f;
  if (tune.opening && ammo[gun] + 1 == tune.capacity[gun]) power *= 1.8f;
  if (tune.switchPower && switched) power *= 1.65f;
  switched = false;
  const Vec axis = forward(a.yaw + recoil.yaw);
  const float elevation = std::clamp(a.pitch + recoil.pitch, -85.f, 85.f) * kRad;
  const float up = std::sin(elevation), flat = std::cos(elevation);
  const float coneRadius = std::tan(cone() * kRad);
  Shot report{weaponId(gun), origin, origin + axis * weapon.range, {}};
  report.relay=relay;
  report.seen=a.seen;
  report.eye=eye;
  report.pattern.step = recoil.next;
  // Work in the sight plane, so a wide fan remains horizontal when looking
  // uphill. Simultaneous pellets share a roll, never a separate trigger.
  const auto& pattern = kPatterns[weaponId(gun)];
  const unsigned seed = static_cast<unsigned>(shots) + 17u * static_cast<unsigned>(owner + 1);
  const float turn = static_cast<float>((seed * 13751u) % 36000u) / 18000.f - 1.f;
  const float angle = turn * (weapon.pellets == 1 ? 180.f : pattern.rotation) * kRad;
  const float cosine = std::cos(angle), sine = std::sin(angle);
  for (int i = 0; i < weapon.pellets; ++i) {
    PelletOffset sampleOffset{};
    if (weapon.pellets == 1) {
      const float area = (static_cast<float>((seed * 37u) % 101u) + .5f) / 101.f;
      const float radial = std::pow(area, pattern.density);
      sampleOffset = {sine * radial, cosine * radial};
    } else {
      const auto p = pattern.pelletMap[i];
      sampleOffset = {p.x * cosine - p.y * sine, p.y * cosine + p.x * sine};
      if (pattern.alternate && recoil.next) sampleOffset.y = -sampleOffset.y;
    }
    const float dx = coneRadius * pattern.spreadX * sampleOffset.x;
    const float dy = coneRadius * pattern.spreadY * sampleOffset.y;
    const Vec plane = axis * (flat - up * dy) + axis.right() * dx;
    const float horizontal = plane.len();
    const Vec dir = horizontal < .0001f ? axis : plane * (1.f / horizontal);
    const float slope = std::clamp((up + flat * dy) / std::max(.0001f, horizontal), -11.43f, 11.43f);
    float stop = arena.trace(origin, dir, weapon.range, eye, slope);
    if (slope < 0) stop = std::min(stop, -eye / slope);
    if(competitive) {
      report.rays[i]={dir,slope,stop};
      continue;
    }
    float after = -.001f;
    Sheep* pierced=nullptr;
    std::array<int,kMaxChains> hitChains{};
    int visited=0;
    const int limit=tune.pierce+(active(3) && aimed ? 2 : 0);
    for (int penetration = 0; penetration <= limit; ++penetration) {
      Sheep* victim = nullptr;
      float nearest = stop;
      bool crit = false, weak = false;
      int part = -1;
      for (auto& s : herd) {
        if (s.hp <= 0 || &s==pierced || s.buried()) continue;
        if(s.worm()) {
          if(std::find(hitChains.begin(),hitChains.begin()+visited,s.id)!=hitChains.begin()+visited) continue;
          // One ray can pierce different chains but never farms overlapping
          // segments of one body. Sample each link at the shooter's seen tick.
          for(int k=1;k<static_cast<int>(s.links.size());++k) {
            const auto& link=s.links[k];
            auto sample=link.history.past(now,a.seen,link.at,kWormRadius);
            Vec delta=sample.at-origin;
            float d=delta.dot(dir),side=delta.dot(dir.right()),offsetY=eye+slope*d-sample.height;
            if(d<=after || d>=nearest || side*side+offsetY*offsetY>kWormRadius*kWormRadius) continue;
            nearest=d; part=k; victim=&s;crit=false;
          }
        }
        // A plate can extend outside the body silhouette. Rewind both to the same input.
        if (s.shielded) for (int n = 0; n < 4; ++n) {
          const auto& node = s.barrier.parts[n];
          if (!node.hp) continue;
          const auto sample = node.history.past(now, a.seen, node.at, node.height);
          const Vec gap = sample.at - origin;
          const float d = gap.dot(dir), x = gap.dot(dir.right()), y = eye+slope*d-sample.height;
          const auto radius=kBossShapes[s.bossId].partRadius;
          if (d <= after || d >= nearest || x*x+y*y > radius*radius) continue;
          nearest = d; part = n; victim = &s; crit = true;
        }
        const auto poseAtHit=s.history.past(now,a.seen,s.at,s.lift());
        const Vec offset = poseAtHit.at - origin;
        const auto& shape=kBossShapes[s.bossId];
        if(s.boss() && !s.shielded) {
          const Vec face=offset+s.heading*shape.faceZ;
          float d=face.dot(dir),x=face.dot(dir.right()),y=eye+slope*d-shape.faceY-poseAtHit.height;
          if(d>after && d<nearest && x*x+y*y<=shape.headRadius*shape.headRadius) {
            nearest=d;part=-1;victim=&s;
            crit=y>0 || s.state==Intent::Dizzy || s.mark>0;
          }
        }
        const float along = offset.dot(dir);
        const float side = offset.dot(dir.right());
        const float above = eye + slope * along - s.centerY() - poseAtHit.height;
        const float radius = s.radius + .09f;
        const float offsetY=s.boss()?above*radius/(shape.halfHeight+.09f):above;
        if (along <= after || along >= nearest || side * side + offsetY * offsetY > radius * radius) continue;
        if (victim==&s && ((part>=0 && !s.worm()) || crit)) continue;
        nearest = along;
        part = -1;
        victim = &s;
        weak = (s.breed==Breed::Platinum ? above < -s.radius*.23f : above > s.radius * .36f) || s.state == Intent::Dizzy;
        crit = weak || s.mark > 0;
      }
      if (penetration == 0) {
        const Impact impact{origin + dir * nearest, std::max(0.f, eye + slope * nearest), nearest < weapon.range};
        if (i == 0) {
          report.end = impact.at;
          report.pattern.height = impact.height;
          if (impact.solid) report.endHeight = impact.height;
        } else {
          report.pattern.extra[report.pattern.count++] = impact;
        }
      }
      if (!victim) break;
      after = nearest;
      pierced=victim;
      if(victim->worm()) {
        if(visited>=kMaxChains) break;
        hitChains[visited++]=victim->id;
        if(part<0) crit=weak=true;
      }
      const float falloff = shellLoad() && nearest > 10 ? .68f : 1.f;
      const float mult = (crit ? tune.critical : 1.f) * falloff;
      if (role==3 && aimed && (nearest>=kScopeMeters || (victim->shielded ? part>=0 :
          victim->worm()?part<0:weak))) report.precise=true;
      if (victim->shielded) {
        const float bonus = part >= 0 ? partDamage * tune.critical / 1.6f : 1.f;
        hurt(*victim, scaled(weapon.damage, power * bonus * falloff * (role == 3 && aimed && part < 0 ? 1.48f : 1.f)), false, report, part);
        break;
      }
      const bool exposed = tune.exploit && (victim->burn || victim->slow || victim->freeze);
      hurt(*victim, scaled(weapon.damage, mult * power * (exposed ? 1.35f : 1.f)), crit, report, part);
      if (tune.kindle && !victim->hp) {
        for (auto& other : herd) {
          if (other.hp <= 0 || other.shielded || (other.at - victim->at).len() > 4.f) continue;
          other.burn = std::max(other.burn, 100);
          other.burnOwner = owner;
        }
      }
      if (tune.mark && shots % 4 == 0) victim->mark = std::max(victim->mark,100);
      if (role == 3 && aimed) victim->mark = 125;
      if (tune.burn) victim->burnOwner = owner;
      victim->slow = std::max(victim->slow, tune.slow);
      victim->burn = std::max(victim->burn, tune.burn);
      if (shellLoad() && !victim->boss())
        victim->impulse = victim->impulse + dir * (2.f * tune.knockback);
      if (i == 0) {
        int hops = tune.chain;
        for (auto& other : herd) {
          if (hops == 0) break;
          if (other.id == victim->id || other.worm() || other.hp <= 0 || (other.at - victim->at).len() > 5.f) continue;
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
