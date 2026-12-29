#include "remix/run.hpp"

namespace ac::remix {
void Run::kingCharge(Sheep& s,int slot) {
  const Vec target=players[slot].body.at;
  const Vec right=s.heading.right();
  const bool rage=s.hp*2<=s.maxHp;
  event(Fx::Snort,slot,s.at,target,s.bossId);
  const auto wheel=[&](int kind,int count,float radius,float speed,int delay,float offset) {
    for(int i=0;i<count;++i) {
      const auto dir=forward(s.heading.yaw()+offset+360.f*static_cast<float>(i)/static_cast<float>(count));
      warn({kind,s.at+dir*2.f,dir*speed,radius,100,delay,14});
    }
  };
  switch(s.bossId) {
    case 6: // Two serrated crescents pass close before the first rush.
      for(int j=-2;j<=2;++j) {
        const auto dir=forward(s.heading.yaw()+static_cast<float>(j)*37.f);
        warn({10,s.at+dir*2.62f,{},1.15f,12,26+(j+2)*3,18});
      }
      s.volley=rage?2:1;
      break;
    case 7:
      warn({17,s.at,{},4.25f,14,34,18});
      wheel(11,8,.96f,10.f,42,0);
      if(rage) wheel(11,8,.96f,11.f,69,22.5f);
      break;
    case 8:
      for(int i=-2;i<=2;++i) {
        Vec dir=forward(s.heading.yaw()+static_cast<float>(i)*21.f);
        warn({2,s.at+dir*2.f,dir*8.f,1.36f,103,38,15});
      }
      if(rage) for(int i=-1;i<=1;++i)
        warn({5,target+right*(i*3.3f),{},2.f,16,72+i*9,16});
      break;
    case 9:
      warn({12,s.at,{},12.f,37,14,1});
      for(int i=-1;i<=1;++i)
        warn({3,s.at+right*(i*3.75f),s.heading*12.f,1.23f,122,49,16});
      if(rage) wheel(10,7,1.15f,9.f,69,23.f);
      break;
    case 10:
      s.volley=rage?2:1;
      for(int j:{-1,1}) {
        Vec side=s.at+right*(j*4.5f);
        if(arena().free(side,1.f))
          warn({13,side,(target-side).unit()*19.f,1.45f,65,53,16});
      }
      break;
    case 11:
      warn({12,target,{},5.4f,35,14,1});
      for(int j=-2;j<=2;++j) warn({4,target+right*(j*3.7f),{},1.85f,12,65+j*4,17});
      if(rage) for(int j=-2;j<=2;++j)
        warn({4,target+s.heading*(j*3.7f),{},1.85f,12,94+j*4,17});
      break;
    default: break;
  }
}
}  // namespace ac::remix
