#include "remix/run.hpp"
#include <algorithm>
#include <cmath>

namespace ac::remix {

void Fighter::addEnergy(int points) {
  if (hp<=0 || fury || rage>=100) return;
  rage=std::min(100,rage+points);
  if (rage==100) energyRemainder=0;
}

void Fighter::earnStyle() {
  if (hp<=0 || fury || styleLock || rage>=100) return;
  addEnergy(kStyleBonus);
  styleLock=kStyleTicks;
}

// Only a live, connected fighter advances this clock, once per simulation
// step. It has no dependency on pellets, hit packets, kills or frame rate.
void Fighter::skillStep(const Controls& input) {
  if (styleLock) --styleLock;
  if (fury) {
    ++skillAge;
    --fury;
    return;
  }
  if (rage>=100) { energyRemainder=0; return; }
  constexpr int unit=100*kHz;
  energyRemainder+=kEnergyPerSecond*tune.energyRate;
  const int gained=energyRemainder/unit;
  energyRemainder%=unit;
  addEnergy(gained);
  if (role==1) {
    steady=(input.held&Aim) && !dash && !stagger ? std::min(steady+1,kBraceTicks) : 0;
    if (steady==kBraceTicks) earnStyle();
  }
}

// One pulse on activation, then every two seconds of active combat for the
// shield and scan. Roar flags distinguish the opener from the follow-ups.
void Run::pulseSkill(int slot,float yaw,bool first) {
  auto& f=players[slot].body;
  const auto axis=forward(yaw);
  if (f.role==2) { cutLine(slot,f.at,axis,first); return; }
  std::array<Disc,kMaxHerd+8> blockers{};
  const auto field=movement(slot,blockers);
  auto visible=[&](Vec delta) {
    const float d=delta.len();
    return d<.01f || field.trace(f.at,delta.unit(),d,1.2f)>=d-.01f;
  };
  Vec end=f.at+axis;
  if (f.role==1) {
    for (auto& mate:players) {
      auto& other=mate.body;
      if (!mate.online || other.hp<=0 || (other.at-f.at).len()>kGuardMeters) continue;
      other.shield=std::min(100,other.shield+kGuardShield);
    }
    for (auto& s:herd) {
      const auto delta=s.at-f.at;
      if (s.hp<=0 || s.boss() || s.elite || delta.len()>4.f || !visible(delta)) continue;
      s.impulse=delta.unit()*16.f;
    }
  } else if (f.role==3) {
    // Front 120 degrees, ordered by threat, then distance. Do not mark
    // dormant worm segments or reveal a target through a solid obstacle.
    std::array<Sheep*,3> picks{};
    std::array<float,3> rank{};
    rank.fill(1000.f);
    for (auto& s:herd) {
      if (s.hp<=0 || s.buried()) continue;
      const auto delta=s.at-f.at;
      const float d=delta.len();
      if (d>kScanMeters || delta.dot(axis)<.5f*d || !visible(delta)) continue;
      const float priority=d+(s.boss()?0.f:s.elite || s.escort?50.f:100.f);
      for (int i=0;i<3;++i) if (priority<rank[i]) {
        for (int j=2;j>i;--j) { picks[j]=picks[j-1]; rank[j]=rank[j-1]; }
        rank[i]=priority;
        picks[i]=&s;
        break;
      }
    }
    for (auto* target:picks) if (target) target->mark=std::max(target->mark,125);
    if (picks[0]) end=picks[0]->at;
  }
  event(Fx::Roar,slot,f.at,end,f.role,first?0:1);
}

void Run::cutLine(int slot,Vec origin,Vec axis,bool first) {
  auto& p=players[slot];
  auto& f=p.body;
  std::array<Disc,kMaxHerd+8> blockers{};
  const auto field=movement(slot,blockers);
  const float y=f.torso(),halfWidth=1.2f;
  const float reach=field.trace(origin,axis,kSlashMeters,y);
  const auto end=origin+axis*reach;
  event(Fx::Roar,slot,origin,end,f.role,first?0:1);
  Shot report{5,origin,end,{}};
  const int damage=first?kSlashDamage:kEchoDamage;
  for (auto& s:herd) {
    if (s.hp<=0 || s.buried()) continue;
    // Pick exactly one contact per body, including a winding worm. A wall
    // clips both the rendered centreline and every lateral hit candidate.
    int contact=-2;
    float best=reach+.01f;
    auto consider=[&](Vec point,int part,float radius) {
      const auto delta=point-origin;
      const float along=delta.dot(axis);
      if (along<0 || along>reach || along>=best || std::abs(delta.dot(axis.right()))>halfWidth+radius) return;
      const float d=delta.len();
      if (d>.01f && field.trace(origin,delta.unit(),d,y)<d-.01f) return;
      best=along;
      contact=part;
    };
    if (s.lift()<=1.65f) consider(s.at,-1,s.radius);
    for (int j=1;j<static_cast<int>(s.links.size());++j) consider(s.links[j].at,j,kWormRadius);
    if (contact==-2) continue;
    f.hurt(s,damage,false,report,contact);
  }
  reportHits(slot,report);
}

}  // namespace ac::remix
