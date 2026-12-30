#include "remix/run.hpp"

namespace ac::remix {
namespace {
float segmentGap(Vec v,Vec a,Vec b) {
  const Vec line=b-a;
  return (v-a-line*std::clamp((v-a).dot(line)/line.dot(line),0.f,1.f)).len();
}
float bounce(float x) {
  // A triangular wave between the two illuminated rails, 14 m apart.
  return 7.f-std::abs(std::fmod(x+91.f,28.f)-14.f);
}
} // namespace

void Run::resolveSignature(Sheep& boss) {
  auto& a=cast;
  const int id=bossId(), beat=a.beat(id), tick=a.time(id), period=kCastTimes[id].beat;
  const float u=std::max(tick,0)/static_cast<float>(period-1);
  const bool hot=a.fierce;
  // Continuous fields replicate the authoritative moving edge or heading.
  // Clients animate between samples, never scheduling damage on their own.
  switch(id) {
    case 2: a.span=2.6f+10.8f*(beat?1.f-u:u);break;
    case 4: {
      const float t=std::max(tick,0)*(1.f/kHz);
      const Vec offsets[]={{bounce(-4.6f+t*7.25f),bounce(6.15f-t*8.9f)},
                         {bounce(4.65f-t*6.1f),bounce(6.36f-t*7.3f)},
                         {bounce(-6.f+t*7.6f),bounce(-5.f+t*6.6f)}};
      const Vec axis=forward(a.yaw);
      for(int j=0;j<3;++j) a.points[j]=a.center+axis.right()*offsets[j].x+axis*offsets[j].z;
      break;
    }
    case 5: {
      if(tick>0) a.yaw=std::remainder(a.yaw+360.f/(period-1),360.f);
      const Vec axis=forward(a.yaw);
      a.span=arena().trace(a.center,axis,27.f,1.1f);
      a.points[0].x=hot?arena().trace(a.center,axis*-1,27.f,1.1f):0;
      break;
    }
    case 6: a.span=8.5f-17.f*u;break;
    case 7: {
      a.goal=std::min(a.goal,(hot?420:330)*people(true));
      if(!a.broken && a.hits>=a.goal) {
        a.broken=true;
        boss.state=Intent::Dizzy;
        boss.timer=std::max(boss.timer,2*kHz);
        boss.cooldown=std::max(boss.cooldown,boss.timer+18);
        event(Fx::Crash,host,boss.at);
      }
      break;
    }
    case 9: a.span=hot?3.8f:3.2f;break;
    case 11: a.span=11.f*(1.f-u);break;
    case 14: a.span=(beat?5.25f:3.9f)+(hot?.65f:0);break;
    default:break;
  }
  if(id!=3) a.mask=0;
  const Vec axis=forward(a.yaw), right=axis.right();
  for(int i=0;i<4;++i) {
    auto& p=players[i];
    auto& f=p.body;
    if(!p.present || !p.online || f.hp<=0) {
      if(id==8) a.points[i]=f.at;
      continue;
    }
    const Vec gap=f.at-a.center;
    const float d=gap.len(), x=gap.dot(right), z=gap.dot(axis);
    int& meter=a.gauge[i];
    const int bit=1<<i;
    const auto mark=[&](bool danger){ if(danger) a.mask|=bit; };
    const auto strike=[&](int damage,Vec source,int wave) {
      // Crossing a moving edge is at most one hit per pass. Dash through
      // it to consume this contact, instead of taking a late hit on exit.
      if(a.struck[i]==wave || tick<0) return;
      a.struck[i]=wave;
      wound(i,damage,source,(f.at-source).unit()*6.f);
    };
    switch(id) {
      case 1: { // Alternating square dance, four drumbeats.
        const float size=hot?2.75f:3.25f;
        const int row=static_cast<int>(std::floor(gap.x/size+.5f));
        const int col=static_cast<int>(std::floor(gap.z/size+.5f));
        const bool lit=std::abs(row)<=2 && std::abs(col)<=2 && ((row+col+beat)&1)==0;
        mark(lit);
        if(lit && tick==period-9) strike(12,a.center,1+beat);
        break;
      }
      case 2: { // A safe eye inside a returning front.
        const float distance=std::abs(d-a.span);
        mark(distance<2.f);
        if(distance<=(hot?.91f:.72f)) strike(15,a.center,1+beat);
        break;
      }
      case 3: { // Tickets stay available to the rest of the squad.
        if((a.mask&bit) || tick>period-10) break;
        for(int j=0;j<4;++j) {
          if(!players[j].present || !players[j].online || (a.points[j]-f.at).len()>1.35f) continue;
          a.mask|=bit;
          f.shield=std::min(100,f.shield+12);
          event(Fx::Pickup,i,f.at,{},12,4);
          break;
        }
        if(!(a.mask&bit) && tick==period-10) strike(hot?21:16,f.at,1);
        break;
      }
      case 4: { // Each ricochet has its own contact bit.
        for(int j=0;j<(hot?3:2);++j) {
          const float dist=(f.at-a.points[j]).len();
          mark(dist<2.4f);
          if(tick>=0 && dist<1.08f && !(a.struck[i]&(1<<j))) {
            a.struck[i]|=1<<j;
            wound(i,14,a.points[j],(f.at-a.points[j]).unit()*9.f);
          }
        }
        break;
      }
      case 5: {
        const bool lit=d>1.3f && (z>=0?z<a.span:hot && -z<a.points[0].x);
        mark(lit && std::abs(x)<2);
        const int blade=z>=0?1:2;
        if(tick>=0 && lit && std::abs(x)<.72f && !(a.struck[i]&blade)) {
          a.struck[i]|=blade;
          wound(i,18,a.center,gap.unit()*6.f);
        }
        break;
      }
      case 6: {
        const float opening=beat?-2.4f:2.4f;
        const bool lane=std::abs(z)<=8.5f && std::abs(z-opening)>(hot?1.28f:1.72f);
        const float dist=std::abs(std::abs(x)-std::abs(a.span));
        mark(lane && dist<2.4f);
        if(lane && dist<=.66f) strike(16,a.center,1+beat);
        break;
      }
      case 7:
        meter=std::min(100,a.hits*100/std::max(1,a.goal));
        if(!a.broken && tick==period-1) strike(19,boss.at,1);
        break;
      case 8: { // Real travel cools the vents. Running into a wall does not.
        const bool moving=(f.at-a.points[i]).len()>.042f;
        a.points[i]=f.at;
        meter=std::clamp(meter+(moving?-3:tick>=0?1:0),0,100);
        if(meter==100) {
          wound(i,hot?16:13,f.at);
          meter=0;
          a.struck[i]=a.age+18;
        }
        mark(a.age<a.struck[i]);
        break;
      }
      case 9: {
        const Vec pole=right*(beat?4.5f:-4.5f);
        const Vec pull=pole-gap, push=gap+pole;
        if(tick>=0 && tick<period-16 && !f.immune && !f.dash && d<13.f) {
          const float force=hot?.57f:.46f;
          f.force=f.force+pull.unit()*(force*std::max(0.f,1-pull.len()/13.f))+
                          push.unit()*(force*std::max(0.f,1-push.len()/10.f));
        }
        mark(pull.len()<=a.span);
        if(tick==period-14 && pull.len()<=a.span) strike(16,a.center+pole,1+beat);
        break;
      }
      case 10: { // Pentagon, pentagram, then five spokes.
        bool touched=false;
        for(int n=0;n<5;++n) {
          const Vec start=forward(a.yaw+n*72.f)*7.6f;
          const Vec end=beat<2?forward(a.yaw+(n+1+beat)*72.f)*7.6f:Vec{};
          if(segmentGap(gap,start,end)<(hot?.96f:.74f)) touched=true;
        }
        mark(touched);
        if(touched && tick==period-11) strike(14,a.center,1+beat);
        break;
      }
      case 11: {
        if(tick<period-14) {
          const int count=hot?4:3;
          for(int j=0;j<count;++j) {
            const auto star=forward(a.yaw+u*510.f+360.f*j/count)*a.span;
            mark((gap-star).len()<2.6f);
            if((gap-star).len()<1.24f) strike(13,a.center+star,1);
          }
        } else {
          mark(d<3.35f);
          if(tick==period-10 && d<3.35f) strike(17,a.center,2);
        }
        break;
      }
      case 12: {
        // No involuntary failures from ally separation, enemy knockback
        // or the body of a worm pushing a stationary player.
        const bool moving=p.input.controls.x || p.input.controls.z || f.dash || (!f.grounded && f.vertical>0);
        if(tick>=period-38 && moving) {
          strike(hot?17:13,f.at,beat+1);
        }
        mark(a.struck[i]==beat+1);
        break;
      }
      case 13: {
        if(a.broken) break;
        const auto line=[&](float across,float along) {
          return std::abs(along)<8.6f && std::abs(across)<8.6f &&
            std::abs(std::remainder(across,4.f))<(hot?.83f:.61f);
        };
        const bool wired=(beat!=1 && line(x,z)) || (beat!=0 && line(z,x));
        mark(wired);
        if(wired && tick==period-12) strike(15,a.center,beat+1);
        break;
      }
      case 14:
        if(tick>=0 && tick<period-18 && !f.immune && !f.dash && d<12.f)
          f.force=f.force-gap.unit()*((hot?.76f:.59f)*(1-d/16.f));
        mark(d<=a.span);
        if(tick==period-14 && d<=a.span) strike(20,a.center,1+beat);
        break;
      default: break;
    }
  }
}
} // namespace ac::remix
