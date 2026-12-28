#include "tiny_test.hpp"
#include "remix/service.hpp"
#include <cmath>

using namespace ac::remix;
namespace {
Run encounter(int map, int team=1, int difficulty=1) {
  Run r;
  r.local=true; r.mode=Mode::Endless; r.map=map; r.difficulty=difficulty;
  for(int i=0;i<team;++i) r.add("Shield");
  r.begin(); r.wave=5; r.load(); r.fight();
  r.bossHp=r.leader()->hp=r.bossMax*2/3;
  r.regroup();
  return r;
}
}  // namespace

AC_TEST(remix_all_24_map_difficulty_pairs_accept_body_fire_then_three_seconds_exposure) {
  for(int m=0;m<6;++m) for(int level=0;level<4;++level) {
    auto r=encounter(m,1,level);
    auto& b=*r.leader();
    auto& f=r.players[0].body;
    const int hp=b.hp;
    f.at={0,11};
    b.at={0,16};
    Controls held{}; held.held=Automatic; held.pitch=1;
    int ticks=0;
    while(b.shielded && ticks<600) {
      ++ticks;
      f.step(++r.now,held,{},r.herd);
      r.regroup();
    }
    AC_CHECK(!b.shielded && b.hp==hp && b.timer==150 && b.exposed==150);
    if(level==1) AC_CHECK(ticks>=150 && ticks<=400);
    AC_CHECK(r.players[0].breaks==1 && f.shield==15);
    f.cooldown=0; f.ammo[1]=20; f.reload=0;
    auto report=f.step(++r.now,held,{},r.herd);
    AC_CHECK(report && !report->hits.empty() && report->hits.front().critical);
    r.spawned=r.quota; b.hp=r.bossMax/4;
    for(int i=0;i<149;++i) { r.enemies(); r.regroup(); }
    AC_CHECK(!b.shielded && b.exposed==1);
    r.enemies(); r.regroup();
    AC_CHECK(r.leader()->shielded);
  }
}

AC_TEST(remix_rifle_hits_each_visible_horn_star_armor_or_shoulder) {
  for(int m:{0,1,2,4,5}) {
    auto r=encounter(m);
    auto& b=*r.leader();
    auto& f=r.players[0].body;
    b.at={0,0}; b.heading={0,-1};
    // Shoot from a clear angle; the orbit passes in front of a shoulder at 90 degrees.
    r.elapsed=23;
    r.weakParts(b);
    for (int i=0;i<2;++i) {
      const int id = m==5 && i==1 ? 3 : i;
      auto& node=b.barrier.parts[id];
      f.at=node.at+node.at.unit()*7.f;
      const auto diff=node.at-f.at;
      const float pitch=std::atan2(node.height-1.55f,diff.len())/kRad;
      for(int j=0;j<18;++j) {
        // Aim down sights, wait for the actual cadence, and track the
        // component under recoil throughout each burst.
        Controls input{}; input.held=Aim;
        while(f.cooldown>1) f.step(++r.now,input,{},r.herd);
        f.ammo[1]=30;
        f.press({1,0,r.epoch,Op::Fire,0,diff.yaw()-f.recoil.yaw,pitch-f.recoil.pitch});
        auto report=f.step(++r.now,input,{},r.herd);
        AC_CHECK(report && !report->hits.empty() && report->hits.front().critical);
        AC_CHECK_EQ(node.hp,540-30*(j+1));
      }
      AC_CHECK_EQ(node.hp,0);
      AC_CHECK_EQ(b.barrier.hp,b.barrier.maximum*(1-i)/2);
    }
    r.regroup();
    AC_CHECK(!b.shielded && b.exposed==150 && r.players[0].breaks==1);
  }
}

AC_TEST(remix_guards_collision_and_mixed_shield_damage_credit_contributors) {
  for(int m:{1,3}) {
    auto r=encounter(m,4);
    AC_CHECK(r.escorts==2);
    for(auto& s:r.herd) if(s.escort) { s.hp=0; s.killer=2; break; }
    r.enemies(); r.regroup();
    auto& b=*r.leader();
    AC_CHECK(b.shielded && b.barrier.hp==b.barrier.maximum/2 && r.escorts==1);
    for(int i=1;i<4;++i) r.players[i].online=false;
    r.regroup();
    AC_CHECK(b.barrier.maximum==1440 && b.barrier.hp==720);
    b.barrier.hit(0,720);
    r.regroup();
    AC_CHECK(!b.shielded && !r.escorts);
    AC_CHECK(r.players[0].breaks && r.players[2].breaks && !r.players[1].breaks);
    for(const auto& p:r.players) AC_CHECK(p.body.shield==15);
  }
  for(int m:{0,4}) {
    auto r=encounter(m);
    auto& b=*r.leader();
    b.state=Intent::Rush; b.timer=48;
    AC_CHECK(!r.shieldCrash(b,{-24,0},0));
    AC_CHECK(r.shieldCrash(b,r.layout().boxes[0].center,0));
    AC_CHECK(b.barrier.hp==b.barrier.maximum/2 && b.state==Intent::Dizzy);
    if(m==0) AC_CHECK(r.shieldCrash(b,r.layout().boxes.back().center,0));
    else b.barrier.hit(0,b.barrier.durability,0);
    r.regroup();
    AC_CHECK(!b.shielded);
  }
}

AC_TEST(remix_cans_pickup_throw_miss_respawn_and_hit_are_authoritative) {
  for(int m:{2,3}) {
    auto r=encounter(m);
    auto& p=r.players[0];
    auto& b=*r.leader();
    auto& f=p.body;
    f.at=r.layout().nodes[2]; p.input.controls.held=Use;
    r.canisters(); AC_CHECK(p.carrying && r.canLocks[0]==150);
    p.input.controls.held=0;
    r.action(0,{1,0,r.epoch,Op::Fire,0,0,-55});
    AC_CHECK(!p.carrying && r.cans[0].life==100 && !f.shots && f.clicks.empty());
    for(int j=0;j<150;++j) r.canisters();
    AC_CHECK(!r.canLocks[0] && !r.cans[0].life && b.barrier.hp==b.barrier.maximum);
    p.input.controls.held=Use; r.canisters(); p.input.controls.held=0;
    f.at={0,8}; b.at={0,16};
    r.action(0,{2,0,r.epoch,Op::Fire,0,0,0});
    for(int j=0;j<40;++j) r.canisters();
    AC_CHECK(!r.cans[0].life && b.barrier.hp==b.barrier.maximum/2);
  }
}

AC_TEST(remix_full_snapshot_fits_with_barrier_hazards_drops_and_projectiles) {
  auto r=encounter(5,4);
  for(auto& p:r.players) p.name="123456789012345678901234";
  r.hazards.resize(28); r.packs.resize(kMaxPacks);
  for(auto& can:r.cans) can.life=99;
  std::printf("FULL STATE bytes=%zu\n",statePacket(r,11,0).bytes.size());
  for(int slot=0;slot<4;++slot) AC_CHECK(statePacket(r,11,slot).bytes.size()+40<=kMaxDatagram);
}
