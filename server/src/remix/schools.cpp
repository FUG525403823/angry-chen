#include "remix/run.hpp"
#include <algorithm>

namespace ac::remix {
int Member::count(int school) const {
  int n=0;
  for(int i=0;i<kCards;i++) if(kCardSchool[i]==school && card(i)) ++n;
  return n;
}

void Run::offer(Member& p) {
  const int main=p.build.primary>=0?p.build.primary:kRecommended[p.role];
  std::array<int,3> others{};
  int n=0;
  for(int i=0;i<4;i++) if(i!=main) others[n++]=i;
  for(int i=2;i>0;i--) std::swap(others[i],others[random(i+1)]);
  auto priority=[&](int school) {
    return p.count(school)+(school==p.build.secondary?10:0);
  };
  std::stable_sort(others.begin(),others.end(),[&](int a,int b){return priority(a)>priority(b);});
  // There are at most five drafts and six unique cards per school.
  for(int j=0;j<3;++j) {
    const int school=j?others[j-1]:main;
    std::array<int,6> pool{};
    int used=0;
    for(int card=0;card<kCards;card++) if(kCardSchool[card]==school && !p.card(card))
      pool[used++]=card;
    if(used) p.offer[j]=pool[random(used)];
  }
}

void Run::advanceBuilds() {
  for(int i=0;i<4;i++) {
    auto& p=players[i];
    if(!p.present) continue;
    auto& b=p.build;
    for(int* clock:{&b.hunt,&b.surge,&b.frost,&b.emergency}) if(*clock) --*clock;
    if(b.echo && !--b.echo && p.online && p.body.hp>0) shock(i,b.origin,true);
  }
}

// Only a completed weapon attack enters here. Pellets, penetration, chain hits,
// status ticks, tools and the echo cannot re-enter the trigger path.
void Run::trigger(int slot,const Shot& shot) {
  auto& p=players[slot];
  auto& b=p.build;
  b.hunt=0; // A miss consumes the primed attack too.
  if(shot.hits.empty()) return;
  const auto at=shot.hits.front().at;
  if(b.has(Hunt)) {
    bool refund=false;
    for(const auto& h:shot.hits) {
      if(!h.critical && !h.technique) continue;
      b.hunt=kHuntTicks;
      refund|=h.weakKill || (h.technique && h.killed);
      if(p.tier(Hunt,1)) for(auto& s:herd)
        if(s.id==h.id && s.hp>0) s.mark=std::max(s.mark,kMarkTicks);
    }
    if(b.hunt) event(Fx::Ability,slot,at,{},Hunt);
    if(refund && p.tier(Hunt,0)) {
      auto& f=p.body;
      if(f.melee()) f.shield=std::min(100,f.shield+kHunterShield);
      else f.ammo[f.gun]=std::min(f.tune.capacity[f.gun],f.ammo[f.gun]+1);
    }
  }
  if(b.surge) { b.surge=0; shock(slot,at,false); }
  if(b.has(Frost) && b.frost==0) { b.frost=kFrostPeriod; frost(slot,at); }
}

void Run::shock(int slot,Vec at,bool echo) {
  auto& p=players[slot];
  const bool mastered=p.tier(Surge,2);
  const float range=static_cast<float>(mastered?kShockMasterMeters:kShockMeters);
  int hit=0;
  for(auto& s:herd) {
    if(s.hp<=0 || s.boss() || s.elite || (s.at-at).len()>range) continue;
    auto dir=s.at-at;
    if(dir.len()<.01f) dir=s.at-p.body.at;
    s.impulse=dir.unit()*20.f;
    impact(slot,s,kShockDamage);
    ++hit;
  }
  if(!echo && hit>=2 && p.tier(Surge,1)) p.body.dashLock=std::max(0,p.body.dashLock-kDashRefund);
  if(!echo && mastered) { p.build.origin=at; p.build.echo=kEchoDelay; }
  event(Fx::Ability,slot,at,{},Surge,mastered?1:0);
}

void Run::frost(int slot,Vec at) {
  const auto& p=players[slot];
  const bool fire=p.tier(Frost,0), spread=p.tier(Frost,1), burst=p.tier(Frost,2);
  std::vector<Vec> seeds,blasts;
  auto apply=[&](Sheep& s) {
    s.slow=std::max(s.slow,kChillTicks);
    if(fire) { s.burn=std::max(s.burn,kEmberTicks); s.burnOwner=slot; }
    if(burst && s.burn) blasts.push_back(s.at);
  };
  for(auto& s:herd) {
    if(s.hp<=0 || s.boss() || s.elite || (s.at-at).len()>kFrostMeters) continue;
    apply(s);
    if(spread) seeds.push_back(s.at);
  }
  // Freeze the seed set before propagation. A target takes at most one
  // explosion from the entire cast, even when several neighbours ignite.
  if(spread) for(auto& s:herd) {
    if(s.hp<=0 || s.boss() || s.elite || (s.at-at).len()<=kFrostMeters) continue;
    if(std::any_of(seeds.begin(),seeds.end(),[&](Vec v){return (v-s.at).len()<=kSpreadMeters;}))
      apply(s);
  }
  if(burst) for(auto& s:herd) {
    if(s.hp<=0 || s.shielded) continue;
    if(std::any_of(blasts.begin(),blasts.end(),[&](Vec v){return (v-s.at).len()<=kBurstMeters;}))
      impact(slot,s,kBurstDamage);
  }
  event(Fx::Ability,slot,at,{},Frost,blasts.empty()?0:1);
}

void Run::shelter(int slot,bool emergency) {
  auto& p=players[slot];
  if(emergency) p.build.emergency=kEmergencyTicks;
  for(auto& ally:players) {
    auto& f=ally.body;
    if(!ally.online || f.hp<=0 || (f.at-p.body.at).len()>kAidMeters) continue;
    f.shield=std::min(100,f.shield+kAidShield);
    if(p.tier(Aid,1)) f.hp=std::min(f.maxHp,f.hp+kAidHeal);
  }
  event(Fx::Ability,slot,p.body.at,{},Aid,emergency?1:0);
}
}  // namespace ac::remix
