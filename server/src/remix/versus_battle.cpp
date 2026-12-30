#include "remix/versus.hpp"
#include <cmath>
#include <limits>

namespace ac::remix {
namespace {
float chest(History::Pose p) {return p.height+(p.crouched?.73f:1.1f);}
bool visible(const Arena& field,Vec from,float y,Vec to,float h) {
  const Vec gap=to-from; const float d=gap.len();
  if(d<.001f) return field.trace(from,{1,0},.001f,y,(h-y)*1000.f)>=.001f;
  return field.trace(from,gap*(1.f/d),d,y,(h-y)/d)>=d-.001f;
}
// Parameter t is distance on the horizontal plane, not along the 3D ray.
// Closest positive intersection with the head sphere or body cylinder.
bool intersect(const Ray& ray, Vec delta, float eye, History::Pose pose, float& best, bool& head) {
  const float along=delta.dot(ray.dir), across=delta.dot(ray.dir.right());
  const float y=eye-pose.eye();
  const float slope=ray.slope;
  const float a=1.f+slope*slope;
  const float b=along-y*slope;
  const float disc=b*b-a*(delta.dot(delta)+y*y-.235f*.235f);
  float tHead=1000, tBody=1000;
  if(disc>=0) {
    const float root=std::sqrt(disc);
    if(b+root>=0) tHead=std::max(0.f,(b-root)/a);
  }
  const float chord=.343f*.343f-across*across;
  if(chord>=0) {
    const float extent=std::sqrt(chord);
    float lo=std::max(0.f,along-extent),hi=along+extent;
    const float half=(pose.eye()-pose.height-.16f)*.5f;
    if(lo<=hi && Arena::slab(eye-pose.height-half,slope,half,lo,hi)) tBody=lo;
  }
  if(std::min(tHead,tBody)>=best) return false;
  head=tHead<tBody;
  best=std::min(tHead,tBody);
  return true;
}
int scaledDamage(int id,float distance,float power) {
  const float start=kPvFalloffStart[id];
  const float u=std::clamp((distance-start)/std::max(.1f,kWeapons[id].range-start),0.f,1.f);
  return std::max(1,static_cast<int>(std::lround(static_cast<float>(kPvDamage[id])*power*
         (1.f-u*(1.f-kPvFalloffMin[id])))));
}
}

void Versus::emit(Fx kind,int slot,Vec at,Vec dest,int amount,int flags) {
  events.push_back({++eventId,now,kind,slot,amount,flags,at,dest});
  if(events.size()>128) events.pop_front();
}
void Versus::spawn(int slot,bool initial) {
  auto& p=players[slot];
  auto& f=p.body;
  const auto& layoutRef=layout();
  const float side=p.side==0?1.f:-1.f;
  int index=0;
  if(initial) {
    for(int j=0;j<slot;++j) if(players[j].present && players[j].side==p.side) ++index;
  } else {
    float best=-std::numeric_limits<float>::max();
    for(int i=0;i<static_cast<int>(layoutRef.starts.size());++i) {
      Vec candidate=layoutRef.starts[i]*side;
      float nearest=99,penalty=0;
      for(int j=0;j<kSeats;++j) {
        const auto& q=players[j];
        if(j==slot || !q.present || !q.body.hp) continue;
        const float distance=(candidate-q.body.at).len();
        if(distance<1.5f) penalty+=1000;
        if(q.side==p.side) continue;
        nearest=std::min(nearest,distance);
        if(visible(arena(),q.body.at,q.body.eye(),candidate,kStandEye)) penalty+=120;
      }
      if(nearest-penalty>best) {best=nearest-penalty;index=i;}
    }
  }
  const int energy=initial?kEnergyStart:f.rage;
  const int kills=f.kills,total=f.damage,attempts=f.shots,hits=f.hits;
  f=Fighter{};
  f.choose(p.role);f.owner=slot;f.competitive=true;
  f.maxHp=f.hp=kPvHealth[p.role];f.meleeHeal=0;
  f.tune.rageTicks=kPvSkillDuration;
  f.at=layoutRef.starts[index]*side;
  // Prefer a clear exit on our half of the court over staring at the
  // front wall. Search in the forward hemisphere, penalising sharp turns.
  const float base=p.side==0?0.f:180.f;
  float quality=-1.f;
  for(int degrees:{0,15,-15,30,-30,45,-45,60,-60,75,-75}) {
    const float heading=base+static_cast<float>(degrees);
    const auto dir=forward(heading);
    float segment=arena().trace(f.at,dir,13.f,kStandEye,0,kPlayerRadius);
    if(dir.x!=0) segment=std::min(segment,(std::copysign(layoutRef.width,dir.x)-f.at.x)/dir.x);
    if(dir.z!=0) segment=std::min(segment,(std::copysign(layoutRef.depth,dir.z)-f.at.z)/dir.z);
    const float merit=segment-.038f*static_cast<float>(std::abs(degrees));
    if(merit>quality) {quality=merit;f.yaw=heading>180?heading-360:heading;}
  }
  f.immune=initial?0:kPvSafetySeconds*kHz;
  f.rage=energy;f.kills=kills;f.damage=total;f.shots=attempts;f.hits=hits;
  auto& c=p.input.controls;
  c.held=c.x=c.z=0;c.yaw=f.yaw;c.pitch=0;c.seen=now;
  ++p.life;p.born=now;p.respawn=p.shieldClock=p.marked=p.lastHit=0;
  p.killer=-1;p.taken=p.dealt=0;
  p.receipts.clear();
  f.history.record(now,f.at);
}

void Versus::attack(int slot,Shot& shot) {
  auto& p=players[slot];auto& f=p.body;
  const auto field=arena();
  const int id=shot.weapon;
  const Tick seen=shot.seen;
  auto eligible=[&](const Duelist& q) {
    return q.present && q.side!=p.side && q.body.hp>0 && (!seen || seen>=q.born);
  };
  const auto first=damage.size();
  const auto axis=(shot.end-shot.start).unit();
  bool style=false;
  if(f.melee()) {
    const bool blade=id==5,finisher=f.combo==3;
    const float threshold=std::cos((kWeapons[id].spread+(finisher?19.f:0.f))*kRad);
    emit(Fx::Swing,slot,shot.start,shot.end,id,f.combo);
    for(int j=0;j<kSeats;++j) {
      auto& q=players[j];auto& other=q.body;
      if(!eligible(q) || other.immune) continue;
      auto pose=other.history.past(now,seen,other.at,other.height,other.crouched);
      const auto gap=pose.at-shot.start;
      const float d=gap.len(),h=chest(pose);
      if(d>kWeapons[id].range+kPlayerRadius || std::abs(h-shot.eye)>1.43f ||
         (blade && d>.1f && gap.unit().dot(axis)<threshold) ||
         !visible(field,shot.start,shot.eye,pose.at,h)) continue;
      if(other.parry && (shot.start-pose.at).unit().dot(forward(other.yaw))>=.5f) {
        other.parry=other.cooldown=0; other.riposte=25;
        other.earnStyle(); emit(Fx::Deflect,j,other.at,shot.start);
        continue;
      }
      const float power=shot.counter?1.55f:finisher?1.4f:f.combo==2?1.14f:1.f;
      damage.push_back({slot,j,scaledDamage(id,d,power),id,false,pose.at,h});
      style|=finisher || (!blade && d<=1.6f+kPlayerRadius);
    }
    if(shot.cleave) slash(slot,shot.start,axis,false);
  } else {
    for(int n=0;n<kWeapons[id].pellets;++n) {
      const auto& ray=shot.rays[n];
      int targetSlot=-1;
      float stop=ray.stop;
      bool head=false;
      for(int j=0;j<kSeats;++j) {
        const auto& q=players[j];const auto& other=q.body;
        if(!eligible(q)) continue;
        auto pose=other.history.past(now,seen,other.at,other.height,other.crouched);
        if(intersect(ray,pose.at-shot.start,shot.eye,pose,stop,head)) targetSlot=j;
      }
      const auto at=shot.start+ray.dir*stop;
      const float height=std::max(0.f,shot.eye+ray.slope*stop);
      const bool impact=targetSlot>=0 || stop<kWeapons[id].range;
      if(!n) {
        shot.end=at;
        shot.pattern.height=height;
        shot.endHeight=impact?height:-1.f;
      } else shot.pattern.extra[shot.pattern.count++]={at,height,impact};
      if(targetSlot<0 || players[targetSlot].body.immune) continue;
      float power=head?kPvHeadshot[id]:1.f;
      if(shot.relay) power*=1.25f;
      const int amount=scaledDamage(id,stop,power);
      if(p.role==3 && f.aimed && (head || stop>=kScopeMeters)) style=true;
      auto begin=damage.begin()+static_cast<std::ptrdiff_t>(first);
      auto hit=std::find_if(begin,damage.end(),[&](const auto& h){return h.target==targetSlot;});
      if(hit==damage.end()) damage.push_back({slot,targetSlot,amount,id,head,at,height});
      else {hit->amount+=amount;hit->head|=head;}
    }
    emit(Fx::Shot,slot,shot.start,shot.end,id,shot.endHeight>=0?1:0);
    events.back().pattern=shot.pattern;
    if(shot.relay) emit(Fx::Roar,slot,shot.start,shot.end,0,1);
  }
  if(damage.size()>first) {
    ++f.hits;
    if(style || (p.role==0 && f.lastHitGun>=0 && f.lastHitGun!=f.gun)) f.earnStyle();
    f.lastHitGun=f.gun;
  }
}

void Versus::slash(int slot,Vec origin,Vec axis,bool first) {
  const auto& p=players[slot];
  const float y=p.body.torso();
  const float span=arena().trace(origin,axis,kSlashMeters,y);
  emit(Fx::Roar,slot,origin,origin+axis*span,2,first?0:1);
  for(int j=0;j<kSeats;++j) {
    const auto& q=players[j];const auto& f=q.body;
    if(!q.present || q.side==p.side || !f.hp || f.immune) continue;
    const Vec v=f.at-origin;
    const float along=axis.dot(v);
    if(along<0 || along>span || std::abs(axis.right().dot(v))>1.2f+kPlayerRadius ||
       std::abs(f.torso()-y)>1.5f || !visible(arena(),origin,y,f.at,f.torso())) continue;
    damage.push_back({slot,j,first?kPvSlash:kPvEcho,9,false,f.at,f.torso()});
  }
}
void Versus::skill(int slot,float yaw,bool first) {
  const auto& p=players[slot];const auto& f=p.body;
  const auto axis=forward(yaw);
  if(f.role==2) {slash(slot,f.at,axis,true);return;}
  for(auto& q:players) {
    if(!q.present || !q.body.hp) continue;
    const auto gap=q.body.at-f.at;
    const float d=gap.len();
    if(f.role==1 && q.side==p.side && d<=kGuardMeters &&
       visible(arena(),f.at,f.eye(),q.body.at,q.body.torso())) {
      q.body.shield=std::min(kPvGuardLimit,q.body.shield+kPvGuardAmount);
      q.shieldClock=kPvGuardSeconds*kHz;
    }
    if(f.role==3 && q.side!=p.side && d<=kScanMeters && gap.dot(axis)>=.5f*d &&
       visible(arena(),f.at,f.eye(),q.body.at,q.body.eye())) {
      q.marked=kPvMarkTicks;
      q.contact=q.body.at;q.contactY=q.body.eye();
    }
  }
  emit(Fx::Roar,slot,f.at,f.at+axis,f.role,first?0:1);
}
}  // namespace ac::remix
