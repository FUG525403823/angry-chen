#include "tiny_test.hpp"
#include "remix/run.hpp"

using namespace ac::remix;
AC_TEST(remix_jump_crouch_and_grounded_lock) {
  Fighter f;
  Arena a{};
  Controls c{};
  Action jump{1,0,1,Op::Jump},dash{2,0,1,Op::Dash};
  AC_CHECK(f.press(jump) && !f.press(jump) && !f.press(dash));
  float peak=0;
  for(int i=0;i<33;++i) {
    f.walk(c,a);peak=std::max(peak,f.height);
    if(i==15) AC_CHECK(f.cone()>1 && f.eye()>2.56f);
  }
  AC_CHECK(peak>1.04f && peak<1.07f && f.grounded && !f.height && f.landing && !f.press(jump));
  c.held=Crouch|Sprint;c.z=1;
  for(int i=0;i<50;++i) f.walk(c,a);
  AC_CHECK(f.crouched && std::abs(f.at.z-kWalk*.5f)<.001f && f.eye()==kLowEye);
  f.bound=10;
  AC_CHECK(!f.press(jump)); f.bound=0;
  f.competitive=true;
  AC_CHECK(f.press(dash) && !f.immune && !f.press(jump));
  f.land();f.dash=0;f.air=48;
  AC_CHECK(!f.press(jump));
  for(int i=0;i<48;++i) f.walk(c,a);
  AC_CHECK(f.grounded && f.height==0);
}
AC_TEST(remix_three_dimensional_floor_stairs_and_overhang) {
  const Volume blocks[]={
    {{0,3},{2,1},0,1.3f,{},0}, {{0,6},{2,1},1.36f,1.7f,{},0},
    {{6,0},{1,4},0,1.5f,{0,.375f},0}, {{6,6},{1,2},2.6f,3,{},0}
  };
  Arena a{20, {}, {}, kTravelStep,blocks,20};
  Fighter f; Controls c{}; c.z=1;
  f.at={0,.6f};
  AC_CHECK(f.press({1,0,1,Op::Jump}));
  for(int i=0;i<40;++i) f.walk(c,a);
  AC_CHECK(f.at.z<1.63f && f.grounded);
  c.held=Crouch;
  AC_CHECK(f.press({1,0,1,Op::Jump}));
  for(int i=0;i<25;++i) f.walk(c,a);
  AC_CHECK(f.at.z>2.1f && f.grounded && std::abs(f.height-1.3f)<.001f);
  f.land();f.at={0,4.5f};
  for(int i=0;i<19;++i) f.walk(c,a);
  AC_CHECK(f.at.z>5.5f && f.crouched);
  c.held=0;f.walk(c,a);
  AC_CHECK(f.crouched);
  for(int i=0;i<37;++i) f.walk(c,a);
  AC_CHECK(!f.crouched);
  f.at={6,-5};for(int i=0;i<83;++i) f.walk(c,a);
  AC_CHECK(f.at.z>5 && f.height==3 && f.grounded);
  AC_CHECK(a.trace({6,5},{0,1},4,1.5f,1.f)<1.2f);
  AC_CHECK(a.trace({6,5},{0,1},2,1.5f)==2);
  AC_CHECK(a.trace({6,-5},{0,1},10,1.5f)==5);
}

AC_TEST(remix_courts_have_safe_starts_return_routes_and_open_crossings) {
  for(std::size_t court=0;court<kCourts.size();++court) {
    const auto& layout=kCourts[court];
    const auto arena=layout.arena();
    const float scale=layout.scale;
    auto world=[scale](float x,float z) {return Vec{x*scale,z*scale};};
    for(const auto& start:layout.starts) for(float side:{-1.f,1.f}) {
      float floor=0,cap=0;
      AC_CHECK(arena.support(start*side,kPlayerRadius,0,kStandHeight,0,floor,cap));
      for(int i=0;i<4;++i) {
        const Vec across=(layout.starts[i]+start)*-1;
        // Only the first four positions are used during the opening spawn.
        if(&start-layout.starts.data()<4)
          AC_CHECK(arena.trace(start*side,across.unit()*side,across.len(),kStandEye)<across.len()-.01f);
      }
    }
    // A half metre grid with separate upper and lower floors. Traverse only
    // reversible edges: a fall off a roof is not proof of an accessible exit.
    struct Node { Vec pos; float y; };
    std::vector<Node> queue;
    const int halfX=static_cast<int>(std::ceil(layout.width*2));
    const int halfZ=static_cast<int>(std::ceil(layout.depth*2));
    const int stride=2*halfX+1;
    std::vector<unsigned> visited(static_cast<std::size_t>(stride*(2*halfZ+1)));
    auto add=[&](Vec point,float y) {
      if(std::abs(point.x)>layout.width || std::abs(point.z)>layout.depth) return;
      const auto key=static_cast<std::size_t>(std::lround(point.x*2)+halfX+stride*(std::lround(point.z*2)+halfZ));
      const auto bit=1u<<std::clamp(static_cast<int>(y*2+.5f),0,31);
      if(visited[key]&bit) return;
      visited[key]|=bit;
      queue.push_back({point,y});
    };
    add({0,-layout.depth+3*scale},0);
    for(std::size_t i=0;i<queue.size();++i) {
      const auto here=queue[i];
      for(Vec delta:{Vec{.5f,0},Vec{-.5f,0},Vec{0,.5f},Vec{0,-.5f}}) {
        float y=here.y;
        auto at=arena.travel(here.pos,delta,kPlayerRadius,kStandHeight,y,kStepUp);
        if((at-here.pos-delta).len()>.001f) continue;
        at=here.pos+delta;
        float floor=0,cap=0;
        if(!arena.support(at,kPlayerRadius,y,kStandHeight,0,floor,cap) || y-floor>.01f) continue;
        float back=y;
        if((arena.travel(at,delta*-1.f,kPlayerRadius,kStandHeight,back,kStepUp)-here.pos).len()>.001f ||
           std::abs(back-here.y)>.01f) continue;
        add(at,y);
      }
    }
    auto reaches=[&](Vec at,float y) {
      return std::any_of(queue.begin(),queue.end(),[&](Node q){
        return (at-q.pos).len()<.7f && std::abs(q.y-y)<.06f;
      });
    };
    for(auto p:layout.starts) AC_CHECK(reaches(p,0) && reaches(p*-1,0));
    const bool town=court>=2;
    Vec crossing=town?world(11,1):world(5.5f,0);
    std::printf("COURT width=%.0f depth=%.0f connected=%zu under=%d upper=%d\n",layout.width,layout.depth,queue.size(),
                int(reaches(crossing,0)),int(reaches(crossing,3)));
    AC_CHECK(reaches(crossing,0) && reaches(crossing,3));
    // The outer blocks seal the perimeter. Both flanks, both landmarks
    // and the lower shortcuts must instead be connected by walkable streets.
    if(town) {
      AC_CHECK(reaches(world(-17.5f,0),0) && reaches(world(16,0),0));
      AC_CHECK(reaches(world(2.5f,1.5f),0) && reaches(world(-14,8),0));
      AC_CHECK(reaches(world(-5,4),0) && reaches(world(5,0),3));
    } else {
      AC_CHECK(reaches(world(-16,0),0) && reaches(world(19,0),0));
      AC_CHECK(reaches(world(14,12),3) && reaches(world(-15,11),0));
      AC_CHECK(reaches(world(0,3.5f),0) && reaches(world(11,6),3));
    }
    AC_CHECK(arena.trace(crossing,{1,0},.45f,1.55f,6.f)<.45f);
    // These positions have standing cover, but a crouching player can
    // move and fire beneath the lintel in both sized layouts.
    const Vec low=town?world(15.68f,2.5f):world(-11.25f,-3.72f);
    float floor=0,head=0;
    AC_CHECK(!arena.support(low,kPlayerRadius,0,kStandHeight,0,floor,head));
    AC_CHECK(arena.support(low,kPlayerRadius,0,kLowHeight,0,floor,head) && head==1.36f);
    const Vec along=town?Vec{0,1}:Vec{1,0};
    AC_CHECK(arena.trace(low-along*scale,along,2*scale,kLowEye)==2*scale);
    AC_CHECK(arena.trace(low-along*scale,along,2*scale,kStandEye)<scale);
    if(town) {
      // The crown of an arch is clear, but its haunch blocks a high shot.
      AC_CHECK(arena.trace(world(-5.5f,2.8f),{0,1},3*scale,2.95f)==3*scale);
      AC_CHECK(arena.trace(world(-3.91f,2.8f),{0,1},3*scale,2.95f)<.5f*scale);
      AC_CHECK(arena.trace(world(-2,-8.5f),{-1,0},5*scale,7)<4*scale);
      AC_CHECK(arena.trace(world(-2,-8.5f),{-1,0},5*scale,8)==5*scale);
      // The fountain retains its physical size as the courtyard expands.
      const auto south=world(-14,10.82f)-Vec{0,2.42f};
      AC_CHECK(arena.trace(south,{0,1},4.7f,kLowEye)<1);
      AC_CHECK(arena.trace(south,{0,1},4.7f,kStandEye)==4.7f);
    } else {
      AC_CHECK(arena.trace(world(0,1),{0,1},4*scale,kStandEye)==4*scale);
      AC_CHECK(arena.trace(world(1.85f,1),{0,1},4*scale,kStandEye)<3*scale);
      AC_CHECK(arena.trace(world(2,0),{1,0},14*scale,kStandEye)==14*scale);
    }
  }
}
