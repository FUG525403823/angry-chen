#include "remix/run.hpp"
#include <algorithm>
#include <cmath>

namespace ac::remix {
void Run::wormStep(Sheep& s,int slot) {
  if(s.timer) --s.timer;
  if(s.cooldown) --s.cooldown;
  if(s.state==Intent::Dizzy) {
    if(!s.timer) s.state=Intent::Chase;
    return;
  }
  const auto& hero=players[slot].body;
  const Vec gap=hero.at-s.at;
  const float distance=gap.len();
  const bool clear=arena().trace(s.at,gap.unit(),distance,.74f)>=distance-.02f;
  const bool comic=s.bossId==12, drill=s.bossId==13;
  const bool fury=bossHp*2<=bossMax;
  s.focus=slot;
  auto land=[&](float radius,int damage) {
    for(int i=0;i<4;++i) {
      Vec d=players[i].body.at-s.at;
      if(d.len()<=radius && arena().trace(s.at,d.unit(),d.len(),.9f)>=d.len()-.05f)
        wound(i,damage,s.at,d.unit()*10.f);
    }
    event(Fx::Crash,slot,s.at,{},damage);
    s.state=Intent::Dizzy; s.timer=29;
  };
  if(s.state==Intent::Cast) {
    if(s.timer) return;
    if(comic && s.skill==1) {s.timer=30; s.state=Intent::Leap;}
    else s.state=Intent::Chase;
    return;
  }
  if(s.state==Intent::Leap || s.buried()) {
    s.at=arena().move(s.at,(s.landing-s.at)*(1.f/static_cast<float>(s.timer+1)),s.radius);
    if(!s.timer) land(comic?2.94f:3.32f,comic?16:21);
    return;
  }
  if(s.state==Intent::Windup) {
    if(!s.timer) {s.state=Intent::Rush;s.timer=44;}
    return;
  }
  if(s.state==Intent::Rush) {
    Vec next=s.at+s.heading*(24.f/kHz);
    if(!arena().free(next,s.radius)) {
      s.state=Intent::Dizzy;s.timer=48;event(Fx::Crash,slot,s.at);
      return;
    }
    s.at=next;
    for(int i=0;i<4;++i) {
      if(!players[i].online || players[i].body.hp<=0 || (s.contacts&(1<<i)) ||
          (players[i].body.at-s.at).len()>1.5f) continue;
      if(deflect(i,s)) return;
      s.contacts|=1<<i;
      wound(i,19,s.at,s.heading*13.f);
    }
    if(!s.timer) s.state=Intent::Chase;
    return;
  }

  if(!s.cooldown && clear && distance<(comic?12.f:20.f) && hazards.size()<20) {
    s.skill=s.skill%(drill?3:2)+1;
    s.cooldown=fury?132:166;
    s.heading=gap.unit();
    s.contacts=0;
    s.chargeTarget=slot;
    event(Fx::Snort,slot,s.at,hero.at,s.bossId);
    if(drill && s.skill==1) {
      s.state=Intent::Windup; s.timer=44;
      event(Fx::Charge,slot,s.at,hero.at);
    } else if(!drill && s.skill==1) {
      const float range=arena().trace(s.at,s.heading,distance,.4f,0,s.radius);
      s.landing=s.at+s.heading*std::max(0.f,range-.22f);
      s.state=comic?Intent::Cast:Intent::Burrow;
      s.timer=comic?29:64;
      warn({comic?9:16,s.landing,{},comic?2.94f:3.32f,1,comic?59:64,0});
    } else {
      s.state=Intent::Cast; s.timer=45;
      if(comic) {
        int n=static_cast<int>(s.links.size());
        for(int j=1;j<=std::min(n-1,5);++j)
          warn({10,s.links[n-j].at,{},2.21f,12,31+j*3,15});
        warn({17,s.at,{},2.6f,10,40,12});
      } else if(drill && s.skill==2) {
        for(int j=0;j<static_cast<int>(s.links.size());j+=3)
          warn({18,s.links[j].at,{},2.09f,17,32+j*2,16});
      } else if(drill) {
        const float limit=arena().trace(s.at,s.heading,23.f,1.05f);
        for(float at=1.1f;at<limit;at+=1.95f)
          warn({19,s.at+s.heading*at,s.heading,1.11f,16,43,17});
      } else {
        int count=fury?5:3;
        for(int j=0;j<count;j++)
          warn({15,j?hero.at+forward(90.f*j+s.heading.yaw())*3.7f:hero.at,{},2.12f,96,42+j*8,11});
      }
    }
    return;
  }
  if(clear && distance<1.48f) {
    if(s.volley<=0) {
      wound(slot,10,s.at,gap.unit()*6.f);
      s.volley=67;
    }
  }
  if(s.volley>0) --s.volley;
  if((now+s.id)%11==0 || s.target.len()<.001f || (s.at-s.target).len()<.18f)
    s.target=paths[1].next(s.at,hero.at);
  Vec direction=(s.target-s.at).unit();
  if(clear && distance>3.f) {
    const float sway=std::sin(static_cast<float>((now+s.id*17u)%200)*kRad*3.6f);
    direction=(direction+direction.right()*(sway*(comic?.59f:.24f))).unit();
  }
  for(const auto& other:herd) if(other.worm() && other.id!=s.id && other.hp>0) {
    Vec away=s.at-other.at;
    if(away.len()<2.5f) direction=(direction+away.unit()*.89f).unit();
  }
  s.heading=direction;
  std::array<Disc,8> contacts{};
  const float speed=s.speed*(s.slow?.54f:1.f)*(fury?1.17f:1.f);
  s.at=movement(-1,contacts).move(s.at,direction*(speed/kHz),s.radius);
}
}  // namespace ac::remix
