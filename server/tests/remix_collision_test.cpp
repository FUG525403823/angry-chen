#include "tiny_test.hpp"
#include "remix/run.hpp"

using namespace ac::remix;

AC_TEST(remix_contact_sweep_dash_force_wall_and_tangential_escape) {
  Run r;
  r.local=true; r.add("Player"); r.begin(); r.fight();
  auto& p=r.players[0];
  for(Breed kind:{Breed::Wool,Breed::Ram,Breed::Runner,Breed::Tank,Breed::Boss}) {
    r.herd.clear();r.spawn(kind,{0,0});
    auto& enemy=r.herd.front();
    enemy.elite=1;
    const float stop=enemy.radius+kPlayerRadius;
    p.body.at={0,-stop-.2f};
    p.body.dashLock=0;
    r.action(0,{1,0,r.epoch,Op::Dash});
    for(int i=0;i<kDashTicks;++i) r.playerStep(0);
    AC_CHECK(p.body.at.z<=-stop+.001f && p.body.at.z>-stop-.02f);
    p.body.force={0,900}; r.playerStep(0); p.body.force={};
    AC_CHECK(p.body.at.z<=-stop+.001f);
    p.input.controls.x=1;
    for(int i=0;i<18;++i) r.playerStep(0);
    AC_CHECK(p.body.at.x>2);
    p.input.controls.x=0;
    enemy.hp=0; p.body.at={0,-2}; p.body.force={0,200};r.playerStep(0);
    AC_CHECK(p.body.at.z>1.9f);
    p.body.force={};
  }
  const Box rail{{0,0},{.04f,4},2,0};
  Arena a{10,{&rail,1}};
  const Vec end=a.move({-3,0},{16,3},kPlayerRadius);
  AC_CHECK(end.x<-.41f && end.z>2.98f);
}

AC_TEST(remix_ally_contact_is_soft_and_a_downed_hero_never_blocks) {
  Run r; r.local=true; r.add("A");r.add("B");r.begin();r.fight();
  auto& a=r.players[0];auto& b=r.players[1];
  a.body.at=b.body.at={0,0};
  for(int i=0;i<12;++i) {r.playerStep(0);r.playerStep(1);}
  AC_CHECK(a.body.at.x<-.2f && b.body.at.x>.2f);
  a.body.at={0,-1};b.body.at={};a.input.controls.z=1;
  for(int i=0;i<20;++i) r.playerStep(0);
  AC_CHECK(a.body.at.z>1);
  b.body.hp=0;a.body.at={};a.input.controls.z=0;
  r.playerStep(0);
  AC_CHECK(a.body.at.len()==0);
}

AC_TEST(remix_locker_cargo_vehicle_and_charge_block_the_actual_path) {
  Run r; r.local=true;r.add("Hero");r.mode=Mode::Evac;r.begin();r.fight();
  auto& f=r.players[0].body;
  for(auto locker:r.layout().stations) AC_CHECK(!r.arena().free(locker,kPlayerRadius));
  std::array<Disc,48> buffer{};
  const Vec at=r.layout().nodes[1];
  auto field=r.movement(0,buffer);
  AC_CHECK(field.move(at+Vec{0,-2},{0,4},kPlayerRadius).z < at.z-1);
  AC_CHECK(field.trace(at+Vec{0,-2},{0,1},4,.55f)<2);
  r.picked=1;
  AC_CHECK(r.movement(0,buffer).move(at+Vec{0,-2},{0,4},kPlayerRadius).z>at.z+1);
  r.mode=Mode::Escort;r.load();r.fight();
  f.at=r.objective;
  r.escort();
  AC_CHECK((f.at-r.objective).len()>1.2f);
  r.goal=Goal::Cull;f.at={};f.immune=0;
  r.spawn(Breed::Boss,{0,4});
  auto& s=r.herd[0];s.state=Intent::Rush;s.timer=45;
  for(int i=0;i<16;++i) {
    r.attack(s,0);
    AC_CHECK(s.at.z>=s.radius+kPlayerRadius-.001f);
  }
  AC_CHECK(f.hp==76 && f.force.z<0);
}
