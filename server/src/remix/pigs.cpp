#include "remix/run.hpp"
#include <algorithm>

namespace ac::remix {
Breed Run::pickEnemy(int roll) const {
  // A repeating formation keeps the tank and ranged unit close. Choose by
  // successful spawn ordinal, never by the number of rejected spawn points.
  constexpr int weights[]={25,35,45,50};
  const int portion=weights[difficulty];
  if(spawned && (spawned+1)*portion/100>spawned*portion/100) {
    constexpr Breed ranks[]={Breed::Copper,Breed::Silver,Breed::Platinum,Breed::Palladium,
                             Breed::Gold,Breed::Copper,Breed::Iridium,Breed::Silver};
    const int group=spawned*portion/100;
    return ranks[(group+map+wave-1+stage)%8];
  }
  return !spawned || roll<4 ? Breed::Wool : roll<6 ? Breed::Runner :
         roll<8 ? Breed::Ram : roll==8 ? Breed::Tank : Breed::Spitter;
}

bool Run::roomForAttack(bool ranged) const {
  if(ranged) return static_cast<int>(hazards.size())<3+team;
  int pressure=0;
  for(const auto& enemy:herd)
    if(enemy.hp>0 && (enemy.state==Intent::Windup || enemy.state==Intent::Rush ||
                      enemy.state==Intent::Leap || enemy.state==Intent::Cast)) ++pressure;
  return pressure<team+2;
}

bool Run::pigAttack(Sheep& s,int slot,bool clear) {
  const auto& spec=s.pigSpec();
  const auto& f=players[slot].body;
  const Vec d=f.at-s.at;
  const float dist=d.len();
  if(s.state==Intent::Leap) {
    // Position and vertical hitbox are sampled together for rewind.
    const Vec step=(s.landing-s.at)*(1.f/static_cast<float>(s.timer+1));
    s.at=arena().move(s.at,step,s.radius);
    if(s.timer) return true;
    const bool heavy=s.breed==Breed::Iridium;
    const float radius=heavy ? 2.9f : 1.48f;
    for(int i=0;i<4;++i) {
      auto gap=players[i].body.at-s.at;
      if(gap.len()>radius || arena().trace(s.at,gap.unit(),gap.len(),.8f)<gap.len()-.05f) continue;
      wound(i,spec.damage,s.at,gap.unit()*(heavy ? 12.f : 5.f));
    }
    s.state=heavy?Intent::Dizzy:Intent::Chase;
    s.timer=heavy?44:0;
    if(s.volley>0) { --s.volley; s.cooldown=13; }
    else s.cooldown=spec.recovery;
    event(Fx::Crash,slot,s.at,{},spec.damage);
    return true;
  }
  if(s.state==Intent::Cast) {
    if(s.timer) return true;
    s.state=Intent::Chase;
    if(s.breed==Breed::Gold) {
      for(auto& other:herd) if(!other.boss() && other.hp>0 && (s.at-other.at).len()<=7.f)
        other.rally=125;
      event(Fx::Snort,slot,s.at,{},2);
      return true;
    }
    s.state=Intent::Leap;
    s.timer=30;
    return true;
  }
  if(s.cooldown || !clear) return false;
  const int index=static_cast<int>(s.breed)-static_cast<int>(Breed::Copper);
  if(s.breed==Breed::Palladium && dist>3 && dist<22 && roomForAttack(true)) {
    s.heading=d.unit();
    s.cooldown=spec.recovery;
    hazards.push_back({8,f.at,{},2.1f,80,57,spec.damage});
    event(Fx::Snort,slot,s.at,f.at,index);
    return true;
  }
  if(s.breed==Breed::Gold && dist<17 && roomForAttack(false)) {
    s.state=Intent::Cast; s.timer=32; s.cooldown=spec.recovery;
    return true;
  }
  const bool heavy=s.breed==Breed::Iridium;
  if((heavy || s.breed==Breed::Silver) && dist<(heavy?10.f:7.5f) &&
      (heavy || s.volley || dist>1.5f) && roomForAttack(false) && hazards.size()<22) {
    s.heading=d.unit();
    const float range=arena().trace(s.at,s.heading,dist,.25f,0,s.radius);
    s.landing=s.at+s.heading*std::max(0.f,range-.38f);
    s.state=Intent::Cast;
    s.timer=heavy?40:15;
    if(!heavy && !s.skill) { s.volley=1; s.skill=1; }
    else s.skill=0;
    // Ground ring is a warning only. The landing resolves against live positions.
    hazards.push_back({9,s.landing,{},heavy?2.9f:1.48f,1,s.timer+30,0});
    event(Fx::Snort,slot,s.at,s.landing,index);
    return true;
  }
  return false;
}
}  // namespace ac::remix
