#include "tiny_test.hpp"
#include "remix/service.hpp"
#include <algorithm>
using namespace ac::remix;
namespace {
Run raid(int map) {
  Run r;
  r.local=true;r.mode=Mode::Endless; r.map=map;r.add("player");r.begin();
  r.wave=10; r.load();r.fight();r.spawned=r.quota;
  return r;
}
}

AC_TEST(remix_all_six_kings_have_distinct_hazards_half_health_and_breakable_armour) {
  constexpr int threat[]={10,11,2,3,13,4};
  for(int map=0;map<6;++map) {
    auto r=raid(map);
    AC_CHECK(r.bossId()==map+6 && r.leader()->king());
    auto& s=*r.leader();
    s.at={0,-12}; s.heading={0,-1};
    r.players[0].body.at={0,-21};
    r.kingCharge(s,0);
    AC_CHECK(std::any_of(r.hazards.begin(),r.hazards.end(),[&](auto h){return h.kind==threat[map];}));
    const auto n=r.hazards.size(); const auto first=s.volley;
    r.hazards.clear();
    r.bossHp=s.hp=s.maxHp/2;
    r.kingCharge(s,0);
    AC_CHECK(r.hazards.size()>n || s.volley>first);
    r.regroup();
    auto* b=r.leader();
    AC_CHECK(b->shielded && b->barrier.parts[0].hp>0 && b->barrier.parts[1].hp>0);
    AC_CHECK_EQ(r.escorts,(map==1||map==3)?2:0);
    AC_CHECK_EQ(r.usesCans(),map==2);
    b->barrier.hit(0,b->barrier.durability,0);
    AC_CHECK_EQ(b->barrier.hp,b->barrier.maximum/2);
    b->barrier.hit(0,b->barrier.durability,1);
    r.regroup();
    AC_CHECK(!b->shielded && b->exposed==150 && r.players[0].breaks==1);
    b->hp=0;r.enemies();r.objectiveStep();
    AC_CHECK(r.defeated[map+6]==1 && r.defeated[map]==0);
  }
}

AC_TEST(remix_silver_crash_and_gravity_well_respect_dash) {
  auto r=raid(0);
  auto& s=*r.leader();
  r.bossHp=s.hp=s.maxHp/2; r.regroup();
  AC_CHECK(r.shieldCrash(s,{0,36},0));
  AC_CHECK_EQ(s.barrier.hp,s.barrier.maximum/2);
  auto& f=r.players[0].body;
  f.at={0,-14}; f.immune=0; f.dash=4;
  r.warn({12,{0,-15},{},4.f,12,0,1});
  r.hazardsStep(); AC_CHECK(f.force.len()==0);
  f.dash=0;r.hazardsStep();AC_CHECK(f.force.z<0 && f.hp==100);
  for(int i=0;i<55;i++) r.warn({11,{0,-14},{},1.f,22,0,10});
  AC_CHECK_EQ(r.hazards.size(),28u);
}
