#include "remix/versus.hpp"
#include <utility>

namespace ac::remix {
int Versus::people(int side,int role) const {
  int count=0;
  for(const auto& p:players)
    if(p.present && (side<0 || side==p.side) && (role<0 || role==p.role)) ++count;
  return count;
}
bool Versus::balanced() const {
  return people(0)>0 && people(0)==people(1);
}
bool Versus::allReady() const {
  return people()>0 && std::all_of(players.begin(),players.end(),[](const auto& p){
    return !p.present || (p.online && p.ready);
  });
}
void Versus::clearReady() {
  for(auto& p:players) {p.ready=false;p.swap=-1;}
}
int Versus::add(std::string name) {
  if(phase!=Phase::Lobby) return -1;
  for(int i=0;i<kSeats;++i) {
    auto& p=players[i];
    if(p.present) continue;
    if(!people()) host=i;
    const int side=people(0)<=people(1)?0:1;
    p=Duelist{};
    p.side=side;
    while(people(side,p.role)>=2) ++p.role;
    p.name=std::move(name);
    p.present=p.online=true; p.heard=now;
    clearReady();++revision;
    return i;
  }
  return -1;
}
void Versus::pickHost() {
  if(players[host].present && players[host].online) return;
  for(int i=0;i<kSeats;++i) if(players[i].present) {
    host=i;
    if(players[i].online) break;
  }
}
void Versus::remove(int slot) {
  auto& p=players[slot];
  if(!p.present) return;
  p.online=p.present=false;
  if(phase==Phase::Fight || phase==Phase::Result) {
    p.departed=true; p.body.hp=0; p.ready=false;
  } else {
    p=Duelist{};
    if(phase==Phase::Loading) reselect();
    clearReady();
  }
  ++revision;
  pickHost();
  if(phase==Phase::Fight && !people(p.side)) finish(1-p.side,true);
}
void Versus::change(Phase next,int ticks) {
  phase=next;timer=ticks;elapsed=0;++epoch;
  clearReady();events.clear();
  for(auto& p:players) {
    p.loaded=p.backToLobby=false;
    auto& c=p.input.controls;
    c.held=c.x=c.z=0;
    p.body.clicks.clear();
  }
}
void Versus::swapSide(int slot,int other) {
  auto& p=players[slot];
  const int side=1-p.side;
  if(other==slot) {p.swap=-1;return;}
  if(other==kSeats) {
    if(people(side)>=4 || people(side,p.role)>=2) return;
  } else {
    if(other<0 || other>=kSeats) return;
    auto& q=players[other];
    if(!q.present || !q.online || q.side!=side) return;
    if(p.role!=q.role && (people(side,p.role)>=2 || people(p.side,q.role)>=2)) return;
    if(q.swap!=slot) {p.swap=other;p.ready=false;return;}
    q.side=p.side;
  }
  p.side=side;
  clearReady();++epoch;++revision;
}
void Versus::action(int slot,const Action& a) {
  auto& p=players[slot];
  if(!p.present || !p.online || a.phase!=inputEpoch(slot)) return;
  if(phase==Phase::Lobby) {
    if(a.op==Op::Ready) {
      p.ready=a.value==1;
      if(p.ready) p.swap=-1;
      return;
    }
    if(p.ready) return;
    if(a.op==Op::PickCourt && slot==host && a.value>=0 && a.value<2 && a.value!=map) {
      map=a.value; clearReady(); ++epoch; ++revision;
    }
    if(a.op==Op::Side) swapSide(slot,a.value);
    if(a.op==Op::Hero && a.value>=0 && a.value<4 && p.role!=a.value && people(p.side,a.value)<2) {
      p.role=a.value; p.kit=p.skin=0; p.swap=-1; ++revision;
    }
    if(a.op==Op::Style && a.value>=0 && a.value<56 && (a.value&7)<6) {
      const int suit=a.value>>3;
      const int kit=(suit&3)|((suit&4)<<5);
      if(p.skin!=(a.value&7) || p.kit!=kit) {p.skin=a.value&7; p.kit=kit; ++revision;}
    }
    return;
  }
  if(phase==Phase::Loading && a.op==Op::Loaded) p.loaded=true;
  if(phase==Phase::Result && a.op==Op::Again && a.value>=0 && a.value<=2) {
    p.ready=a.value!=0; p.backToLobby=a.value==2;
  }
  auto& f=p.body;
  if(phase!=Phase::Fight || f.hp<=0 || f.stagger || f.parry) return;
  if(a.op==Op::Ping && p.pingLock==0) {
    const auto dir=forward(a.yaw);
    const float slope=std::tan(a.pitch*kRad);
    float d=arena().trace(f.at,dir,22.f*layout().scale,f.eye(),slope);
    if(slope<0) d=std::min(d,-f.eye()/slope);
    Vec pos=f.at+dir*d;
    pos.x=std::clamp(pos.x,-layout().width,layout().width);
    pos.z=std::clamp(pos.z,-layout().depth,layout().depth);
    pings[p.side]={4*kHz,slot,pos,std::clamp(f.eye()+d*slope,0.f,8.f)};
    p.pingLock=35;
  } else if(f.press(a)) {
    if(a.op==Op::Dash) emit(Fx::Dodge,slot,f.at,f.dashDir);
    if(a.op==Op::Rage) {
      f.immune=0;
      // Resolve after all eight inputs so a guard on this tick protects the team.
      p.castYaw=a.yaw;
    }
  }
}

void Versus::resetScore(Duelist& p) {
  p.body=Fighter{};
  p.life=p.deaths=p.assists=p.best=p.streak=p.killer=p.respawn=p.taken=p.dealt=0;
  p.killer=-1; p.marked=p.shieldClock=p.pingLock=p.lastHit=0;
  p.receipts.clear();
}
void Versus::reselect() {
  for(auto& p:players) {
    if(!p.present) p=Duelist{};
    else resetScore(p);
  }
  size=0;score={};winner=-1;forfeit=extra=false;pings={};feed.clear();
  change(Phase::Lobby);++revision;
}
void Versus::begin() {
  if(!balanced()) return;
  size=people(0);
  ++runId;++instance;++revision;
  score={};pings={};winner=-1;forfeit=extra=false;feed.clear();damage.clear();
  change(Phase::Loading,20*kHz);
  for(int i=0;i<kSeats;++i) {
    auto& p=players[i];
    if(!p.present) {p=Duelist{};continue;}
    resetScore(p);
    spawn(i,true);
  }
}
void Versus::finish(int side,bool left) {
  if(phase!=Phase::Fight) return;
  winner=side;forfeit=left;
  change(Phase::Result);
  ++revision;
}
void Versus::step() {
  ++now;
  for(int i=0;i<kSeats;++i) {
    auto& p=players[i];
    if(!p.present) continue;
    if(now-p.heard>=30*kHz) {remove(i);continue;}
    if(p.online && now-p.heard>=2*kHz) {
      p.online=p.ready=p.backToLobby=false;
      p.input.controls.held=p.input.controls.x=p.input.controls.z=0;
      p.body.clicks.clear();
      p.swap=-1;
      if(phase==Phase::Loading) reselect();
    }
    p.input.idle(now);
  }
  pickHost();
  for(int i=0;i<kSeats;++i) {
    auto& p=players[i];
    while(auto edge=p.input.pop()) action(i,*edge);
  }
  ++elapsed;
  if(timer>0) --timer;
  if(phase==Phase::Lobby && balanced() && allReady()) begin();
  else if(phase==Phase::Loading) {
    if(!balanced() || !timer) {reselect();return;}
    for(const auto& p:players) if(p.present && (!p.online || !p.loaded)) return;
    change(Phase::Fight,kHz*kPvMatchSeconds);
    for(auto& p:players) if(p.present) {
      // Loading acknowledgements carry a neutral pose. Preserve the spawn
      // heading until an input from this fight (and this life) arrives.
      p.born=now;
      auto& controls=p.input.controls;
      controls.yaw=p.body.yaw;controls.pitch=0;controls.seen=now;
    }
  } else if(phase==Phase::Fight) {
    battle();
    if(score[0]!=score[1] && (extra || !timer || std::max(score[0],score[1])>=target()))
      finish(score[0]>score[1]?0:1);
    else if(!timer || (!extra && score[0]>=target() && score[1]>=target())) {
      if(extra) finish(2);
      else {extra=true;timer=kHz*kPvExtraSeconds;}
    }
  } else if(phase==Phase::Result && allReady()) {
    if(!balanced() || std::any_of(players.begin(),players.end(),[](const auto& p){return p.present && p.backToLobby;}))
      reselect();
    else begin();
  }
}
}  // namespace ac::remix
