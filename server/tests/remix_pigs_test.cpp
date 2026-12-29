#include "tiny_test.hpp"
#include "remix/run.hpp"
using namespace ac::remix;

namespace {
Run pigRange(Breed breed) {
  Run r;
  r.local=true; r.mode=Mode::Cull; r.add("hero"); r.begin(); r.fight();
  r.spawned=r.quota;
  r.players[0].body.at={0,-15}; r.players[0].body.immune=0;
  r.spawn(breed,{0,-9});
  r.herd[0].cooldown=0;
  return r;
}
}

AC_TEST(remix_pig_roster_has_six_different_units_and_requested_density) {
  auto r=pigRange(Breed::Copper);
  int proportions[]={25,35,45,50};
  for(int level=0;level<4;++level) {
    int count=0, found=0;
    r.difficulty=level;
    for(r.spawned=0;r.spawned<100;++r.spawned) {
      const auto k=r.pickEnemy(5);
      if(k<Breed::Copper) continue;
      ++count; found|=1<<(static_cast<int>(k)-static_cast<int>(Breed::Copper));
    }
    AC_CHECK_EQ(count,proportions[level]);
    AC_CHECK_EQ(found,63);
  }
}

AC_TEST(remix_copper_parries_silver_leaps_twice_and_iridium_slam_can_be_dodged) {
  auto r=pigRange(Breed::Copper);
  auto& c=r.herd.front();
  r.attack(c,0);
  AC_CHECK(c.state==Intent::Windup);
  c.timer=1; r.attack(c,0);
  r.players[0].body.parry=6;
  AC_CHECK(r.deflect(0,c) && c.state==Intent::Dizzy);
  for(auto breed:{Breed::Silver,Breed::Iridium}) {
    auto a=pigRange(breed);
    auto& s=a.herd.front();
    a.attack(s,0);
    AC_CHECK(s.state==Intent::Cast && a.hazards.size()==1);
    a.players[0].body.at.x=4;
    const int cast=s.timer;
    for(int i=0;i<cast+15;++i) a.attack(s,0);
    AC_CHECK(s.state==Intent::Leap && s.lift()>2);
    for(int i=0;i<15;++i) a.attack(s,0);
    AC_CHECK(a.players[0].body.hp==100);
    if(breed==Breed::Iridium) AC_CHECK(s.state==Intent::Dizzy);
    else {
      for(int i=0;i<13;++i) a.attack(s,0);
      AC_CHECK(s.state==Intent::Cast && !s.volley);
    }
  }
}

AC_TEST(remix_herald_accelerates_allies_platinum_has_sides_and_palladium_telegraphs) {
  auto r=pigRange(Breed::Gold);
  r.spawn(Breed::Wool,{1,-10});
  for(int i=0;i<33;++i) r.attack(r.herd[0],0);
  AC_CHECK(r.herd[1].rally==125);
  auto a=pigRange(Breed::Platinum);
  Shot shot{};
  auto& s=a.herd[0];
  auto& f=a.players[0].body;
  f.hurt(s,40,false,shot);
  AC_CHECK_EQ(s.hp,s.maxHp-20);
  f.at={0,-6};
  f.hurt(s,40,false,shot);
  AC_CHECK_EQ(s.hp,s.maxHp-60);
  auto p=pigRange(Breed::Palladium);
  p.attack(p.herd[0],0);
  AC_CHECK(p.hazards.size()==1 && p.hazards[0].delay>30 && p.hazards[0].kind==8);
  for(int i=0;i<57;++i) p.hazardsStep();
  AC_CHECK_EQ(p.players[0].body.hp,100);
  p.hazardsStep();
  AC_CHECK_EQ(p.players[0].body.hp,91);
}

AC_TEST(remix_horde_density_uses_flights_and_preserves_casual_ammo) {
  for(int d=0;d<4;d++) {
    Run r;
    r.local=true;r.difficulty=d;r.add("hero");r.begin();r.fight();
    AC_CHECK_EQ(r.quota,d?102:72);
    AC_CHECK_EQ(r.required,r.quota);
    AC_CHECK_EQ(r.timer,165*kHz);
    for(int i=0;i<5;++i) r.dropAmmo(Sheep{});
    AC_CHECK_EQ(r.packs.size(),d?1u:0u);
    r.dropAmmo(Sheep{});
    AC_CHECK_EQ(r.packs.size(),1u);
    r.mode=Mode::Cull;r.load();r.fight();
    AC_CHECK_EQ(r.quota,d?45:32);
  }
}
