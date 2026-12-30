#include "remix/versus.hpp"

namespace ac::remix {

// No attack mutates another player's health until all rays, melee arcs and
// skills for this simulation tick have been collected. A lethal crossfire
// therefore scores for both teams, regardless of seat order.
void Versus::resolve() {
  for(const auto& hit:damage) {
    auto& p=players[hit.target]; auto& f=p.body;
    auto& killer=players[hit.source];
    if(!p.present || !f.hp || f.immune || p.side==killer.side) continue;
    const int amount=std::min(f.shield+f.hp,hit.amount);
    if(amount<=0) continue;
    const int absorbed=std::min(f.shield,amount);
    f.shield-=absorbed;
    f.hp-=amount-absorbed;
    p.lastHit=18;p.taken+=amount;
    killer.body.damage+=amount;
    killer.dealt+=amount;
    p.receipts.push_back({now,hit.source,amount});
    emit(Fx::Hit,hit.source,hit.at,{},amount,(hit.head?1:0)|(!f.hp?2:0)|(hit.target<<2));
    events.back().pattern.height=hit.y;
    emit(Fx::Damage,hit.target,killer.body.at,f.at,amount-absorbed);
    if(f.hp>0) continue;
    // Keep the previous streak until all kills on this tick have contributed.
    ++p.deaths;
    p.killer=hit.source;p.cause=hit.weapon;
    p.respawn=kPvRespawnSeconds*kHz;
    p.marked=p.shieldClock=0;
    f.fury=f.skillAge=f.parry=f.riposte=f.stagger=f.dash=f.reload=0;
    f.vertical=0;f.grounded=true;f.crouched=false;
    f.recoil={};f.clicks.clear();
    ++score[killer.side]; ++killer.body.kills;
    killer.best=std::max(killer.best,++killer.streak);
    int assists=0;
    std::array<int,kSeats> totals{};
    for(const auto& credit:p.receipts)
      if(credit.at+kPvAssistSeconds*kHz>=now) totals[credit.attacker]+=credit.amount;
    for(int i=0;i<kSeats;++i) if(i!=hit.source && totals[i]>=kPvAssistDamage) {
      ++players[i].assists; assists|=1<<i;
    }
    feed.push_back({++serial,now,hit.source,hit.target,hit.weapon,assists,killer.streak,hit.head});
    if(feed.size()>8) feed.pop_front();
  }
  for(auto& p:players) if(!p.body.hp) p.streak=0;
  damage.clear();
}

void Versus::battle() {
  std::array<std::optional<Shot>,kSeats> shots{};
  std::array<Vec,kSeats> nudge{};
  const auto field=arena();
  for(auto& ping:pings) if(ping.life) --ping.life;
  for(int i=0;i<kSeats;++i) {
    auto& p=players[i];
    if(!p.present) continue;
    auto& f=p.body;
    if(p.lastHit) --p.lastHit;
    if(p.marked) --p.marked;
    if(p.pingLock) --p.pingLock;
    if(p.shieldClock && !--p.shieldClock) f.shield=0;
    while(!p.receipts.empty() && p.receipts.front().at+kPvAssistSeconds*kHz<now)
      p.receipts.pop_front();
    if(!f.hp) {
      if(p.respawn) --p.respawn;
      if(!p.respawn && p.online) spawn(i,false);
      continue;
    }
    for(int j=0;j<i;++j) {
      const auto& other=players[j];
      if(!other.present || !other.body.hp || std::abs(f.height-other.body.height)>1.15f) continue;
      const Vec v=f.at-other.body.at;
      const float d=v.len();
      if(d>=2*kPlayerRadius) continue;
      Vec push=(d<.0001f?Vec{1,0}:v*(1.f/d))*((2*kPlayerRadius-d)*.45f);
      nudge[i]=nudge[i]+push;nudge[j]=nudge[j]-push;
    }
  }
  for(int i=0;i<kSeats;++i) {
    auto& p=players[i];auto& f=p.body;
    if(!p.present || !f.hp || p.born==now) continue;
    if(!p.online) {
      if(f.immune) --f.immune;
      f.parry=f.fury=f.dash=0;
      if(!f.grounded) f.climb(field,{},f.crouched);
      f.history.record(now,f.at,f.height,f.crouched);
      continue;
    }
    if(nudge[i].dot(nudge[i])>0)
      f.at=field.travel(f.at,nudge[i],kPlayerRadius,f.crouched?kLowHeight:kStandHeight,f.height,f.grounded?kStepUp:0.f);
    shots[i]=f.step(now,p.input.controls,field,{});
    if(shots[i]) f.immune=0;
  }
  for(int i=0;i<kSeats;++i) {
    auto& p=players[i];auto& f=p.body;
    if(!p.present || !p.online || !f.hp || !f.fury) continue;
    if(f.skillAge==1) skill(i,p.castYaw,true);
    else if((p.role==1 || p.role==3) && (f.skillAge-1)%kSkillPeriod==0) skill(i,f.yaw,false);
  }
  for(int i=0;i<kSeats;++i) if(shots[i]) attack(i,*shots[i]);
  resolve();
  for(int i=0;i<kSeats;++i) {
    auto& f=players[i].body;
    if(f.parryLock) --f.parryLock;
    if(f.riposte) --f.riposte;
    if(f.stagger) --f.stagger;
    if(f.parry && !--f.parry) {
      f.stagger=kStaggerTicks;
      emit(Fx::Stagger,i,f.at);
    }
  }
}
}  // namespace ac::remix
