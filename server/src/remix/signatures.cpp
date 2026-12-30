#include "remix/run.hpp"

namespace ac::remix {
namespace {
bool alive(const Member& p) { return p.online && p.present && p.body.hp>0; }

// Choose a reachable coupon even on the narrow aisles of the market.
Vec coupon(const Arena& field,Vec at,float yaw) {
  for(float d:{3.8f,2.6f,1.65f}) for(int i=0;i<12;++i) {
    const Vec dir=forward(yaw+static_cast<float>(i)*150.f);
    if(field.free(at+dir*d,.66f) && field.trace(at,dir,d,.5f,0,kPlayerRadius)>=d)
      return at+dir*d;
  }
  return at;
}
// Place the emitter on an open approach to the target. A remote spawn
// behind two rows of crates may not have a single visible ray.
Vec moon(const Arena& field,Vec at,float yaw) {
  for(float d:{8.5f,6.25f,4.f,2.5f}) for(float offset:{-19.f,19.f,0.f,-60.f,60.f,90.f,-90.f,180.f}) {
    const Vec dir=forward(yaw+offset);
    if(field.free(at+dir*d,1.3f) && field.trace(at,dir,d,1.1f)>=d)
      return at+dir*d;
  }
  return at;
}
// Keep a readable approach in first person. For magnets, check both
// poles as well as the midpoint before accepting an orientation.
Vec projectField(const Arena& field,Vec at,float& yaw,float distance,bool pair) {
  const auto visible=[&](Vec p) {
    const Vec line=p-at;
    return field.free(p,.87f) && field.trace(at,line.unit(),line.len(),.75f)>=line.len();
  };
  for(float scale:{1.f,.75f,.5f}) for(float angle:{0.f,20.f,-20.f,47.f,-47.f,90.f,-90.f,180.f}) {
    const Vec dir=forward(yaw+angle), p=at+dir*(distance*scale);
    if(!visible(p)) continue;
    if(pair && (!visible(p+dir.right()*4.5f) || !visible(p-dir.right()*4.5f))) continue;
    yaw=std::remainder(yaw+angle,360.f);
    return p;
  }
  return at;
}
} // namespace

// Use the centre ray of the actual sight, even for hip fire. Rewind to
// the observed tick just as shooting does. Spread never breaks a stare.
bool Run::watching(int slot,const Sheep& boss) const {
  const auto& player=players[slot];
  if(!alive(player) || now-player.input.lastInput>15 || boss.hp<=0) return false;
  const auto& c=player.input.controls;
  const auto& f=player.body;
  const auto from=f.history.past(now,c.seen,f.at,f.height,f.crouched);
  const Vec ray=forward(c.yaw+f.recoil.yaw);
  const float eye=from.eye();
  const float slope=std::tan(std::clamp(c.pitch+f.recoil.pitch,-85.f,85.f)*kRad);
  float stop=arena().trace(from.at,ray,layout().limit*3.f,eye,slope);
  const auto project=[&](Vec at,float y,float radius,float height) {
    const Vec d=at-from.at;
    const float along=d.dot(ray);
    if(along<=0 || along>=stop) return false;
    const float x=d.dot(ray.right())/radius, up=(eye+slope*along-y)/height;
    if(x*x+up*up>1.f) return false;
    stop=along;
    return true;
  };
  for(const auto& enemy:herd) {
    if(enemy.boss() || enemy.hp<=0) continue;
    const auto pose=enemy.history.past(now,c.seen,enemy.at);
    project(pose.at,enemy.centerY()+pose.height,enemy.radius+.09f,enemy.radius+.09f);
  }
  const auto& shape=kBossShapes[boss.bossId];
  const auto body=boss.history.past(now,c.seen,boss.at);
  if(project(body.at,shape.center,boss.radius+.09f,shape.halfHeight+.09f) ||
     project(body.at+boss.heading*shape.faceZ,shape.faceY,shape.headRadius,shape.headRadius)) return true;
  if(boss.shielded) for(const auto& part:boss.barrier.parts) if(part.hp>0) {
    const auto pose=part.history.past(now,c.seen,part.at,part.height);
    if(project(pose.at,pose.height,shape.partRadius,shape.partRadius)) return true;
  }
  return false;
}

void Run::contest(Sheep& boss) {
  for(int i=0;i<4;++i) {
    auto& f=players[i].body;
    auto& ticks=cast.gauge[i];
    if(f.bound || !watching(i,boss)) { ticks=0; continue; }
    if(++ticks<=kGazeTicks) continue;
    ticks=0;
    f.bound=kBindTicks;
    if(f.dash) f.immune=0;
    f.dash=0;
    f.force={};
  }
}

void Run::startSignature(Sheep& boss,int target) {
  const auto& hero=players[target].body;
  cast={};
  cast.age=1;
  cast.fierce=bossHp*2<=bossMax;
  cast.center=hero.at;
  cast.yaw=(boss.at-hero.at).yaw();
  switch(bossId()) {
    case 3:
      for(int i=0;i<4;++i)
        cast.points[i]=coupon(arena(),alive(players[i])?players[i].body.at:hero.at,cast.yaw+90.f*i);
      break;
    case 5:
      // Offset the starting ray so a stationary player sees it approach.
      cast.center=moon(arena(),hero.at,cast.yaw);
      cast.yaw=std::remainder((hero.at-cast.center).yaw()-65.f,360.f);
      break;
    case 7: cast.goal=(cast.fierce?420:330)*people(true); break;
    case 8:
      for(int i=0;i<4;++i) cast.points[i]=players[i].body.at;
      break;
    case 9: cast.center=projectField(arena(),hero.at,cast.yaw,5.8f,true); break;
    case 10: cast.center=projectField(arena(),hero.at,cast.yaw,6.15f,false); break;
    case 11: case 14: cast.center=projectField(arena(),hero.at,cast.yaw,2.65f,false); break;
    default: break;
  }
}

void Run::signatureStep() {
  auto* boss=leader();
  // A bind can outlive its cast. Count actual simulated fight ticks, not
  // transport ticks. Apply it to 250 subsequent movement and input steps.
  for(int i=0;i<4;++i) {
    auto& p=players[i];
    if(p.body.bound) --p.body.bound;
    if(!alive(p)) cast.gauge[i]=0;
    if(!boss || p.body.hp<=0) p.body.bound=0;
  }
  if(!boss || bossHp<=0) { cast={}; return; }
  const int id=bossId();
  if(!cast.age) {
    if(cast.wait>0 && --cast.wait>0) return;
    const int target=nearest(boss->at);
    if(target<0) return;
    if((id==0 || id==7) && (players[target].body.at-boss->at).len()>25.f && elapsed<6*kHz)
      return;
    startSignature(*boss,target);
  } else if(++cast.age>kCastTimes[id].length()) {
    cast={};
    cast.wait=(bossHp*2<=bossMax?5:8)*kHz;
    return;
  }
  if(id==0) contest(*boss);
  else resolveSignature(*boss);
}
} // namespace ac::remix
