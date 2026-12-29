#include "remix/run.hpp"

namespace ac::remix {
Vec Run::cartAxis() const {
  const bool shuttle=mode==Mode::Tour && goal==Goal::Escort;
  const float t=static_cast<float>(progress)*(shuttle?8.f:4.f)/static_cast<float>(std::max(1,required));
  const int index=std::clamp(static_cast<int>(t>=4.f?8.f-t:t),0,3);
  const auto& path=layout().route;
  return (path[index+1]-path[index]).unit();
}

std::array<Run::MovingBody,2> Run::movingBodies() const {
  std::array<MovingBody,2> bodies{};
  const float tick=static_cast<float>(elapsed);
  if (map==1) {
    bodies[0]={{kCarouselX,kCarouselZ},forward(tick*kCarouselDegrees),-kCarouselHalf,kCarouselHalf,kCarouselRadius};
    const float x=static_cast<float>(elapsed%kTrainPeriod)*kTrainSpeed-layout().limit-kOffstage;
    bodies[1]={{x,kTrainZ},{1,0},-kTrainHalf,kTrainHalf,kTrainRadius};
  } else if (map==3) {
    for (int i=0;i<2;++i) {
      const float lane=i?1.f:-1.f;
      const int time=(elapsed+(i?kCartOffsetTicks:0))%kCartPeriod;
      float z=static_cast<float>(time)*kCartSpeed-layout().limit-kOffstage;
      bodies[i]={{lane*kCartLane,lane*z},{0,lane},-kTrolleyHalf,kTrolleyHalf,kTrolleyRadius};
    }
  } else if (map==4) {
    const float angle=kPaddleAngle-kPaddleArc*std::sin(tick*kPaddleRate);
    for (int i=0;i<2;++i) {
      const float side=i?1.f:-1.f;
      bodies[i]={{side*kPaddleX,kPaddleZ},forward(-side*angle),0,kPaddleLength,kPaddleRadius};
    }
  }
  return bodies;
}

// A caller owns the short-lived buffer. Navigation uses the static arena
// while actual steps resolve the current actors, cargo and vehicle hull.
Arena Run::movement(int slot,std::span<Disc> buffer) const {
  std::size_t n=0;
  auto add=[&](Vec at,float radius,float h=0) {
    if (n<buffer.size()) buffer[n++]={at,radius,h};
  };
  if (goal==Goal::Evac && picked!=15) {
    for (int i=0;i<4;++i) if (!(picked&(1<<i))) add(layout().nodes[i+1],kCacheRadius,1.08f);
  } else if (goal==Goal::Escort || transporting()) {
    const Vec axis=cartAxis();
    for (float offset:{-kCartOffset,0.f,kCartOffset})
      add(objective+axis*offset,kCartRadius,offset>0?1.95f:1.48f);
  }
  if (slot>=0) {
    for (const auto& b:movingBodies()) if (b.radius>0) add(b.nearest(players[slot].body.at),b.radius);
    for (const auto& s:herd) if (s.hp>0 && !s.buried()) add(s.at,s.radius);
  } else {
    for (const auto& p:players) if (p.online && p.body.hp>0) add(p.body.at,kPlayerRadius);
  }
  Arena a=arena();
  a.contacts=buffer.first(n);
  return a;
}

void Run::pushAside(Vec& at,float radius,Vec center,float margin,int slot) {
  const Vec d=at-center;
  if(d.dot(d)>=(margin+radius)*(margin+radius)) return;
  const Vec axis=d.len()<.001f?Vec{1,0}:d.unit();
  std::array<Disc,kMaxHerd+8> blockers{};
  at=movement(slot,blockers).move(at,axis*(margin+radius-d.len()+.001f),radius);
}
}  // namespace ac::remix
