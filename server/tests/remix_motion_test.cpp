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
