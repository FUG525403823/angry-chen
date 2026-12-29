#include "tiny_test.hpp"
#include "remix/run.hpp"
using namespace ac::remix;
namespace {
int choice(int id,int d) { return ((id+1)<<8)|(7<<5)|(kBossHome[id]<<2)|d; }
}

AC_TEST(remix_challenge_validates_all_fifteen_homes_and_keeps_party_on_replay) {
  for(int id=0;id<kBossCount;++id) for(int d=0;d<4;++d) {
    Run r;
    int size=d+1;
    for(int i=0;i<size;i++) r.add("player");
    const int value=choice(id,d);
    if(size>1) r.action(1,{1,0,r.epoch,Op::Configure,value});
    for(int bad:{value^4,value&255,value|(16<<8),value&~224,65536,-1})
      r.action(0,{1,0,r.epoch,Op::Configure,bad});
    AC_CHECK(r.epoch==1 && r.mode==Mode::Ranch);
    r.action(0,{1,0,r.epoch,Op::Configure,value});
    AC_CHECK(r.epoch==2 && r.mode==Mode::Challenge && r.selectedBoss==id);
    for(int round=1;round<=2;round++) {
      for(auto& p:r.players) p.ready=true;
      r.step();
      AC_CHECK(r.phase==Phase::Loading && r.map==kBossHome[id] && r.goal==Goal::King);
      for(auto& p:r.players) p.loaded=true;
      r.step();
      AC_CHECK(r.phase==Phase::Opening);
      for(int i=0;i<size;i++) r.action(i,{2,0,r.epoch,Op::Pick,0});
      r.step();
      AC_CHECK(r.phase==Phase::Fight && r.difficulty==d && r.team==size);
      AC_CHECK_EQ(r.timer,150*kHz);
      AC_CHECK_EQ(r.required,r.bossMax);
      AC_CHECK_EQ(r.quota,0);
      AC_CHECK(r.herd.size()==1 && r.leader()->bossId==id);
      r.leader()->hp=r.bossMax/2;
      r.step();
      AC_CHECK(r.players[0].build.halfway);
      for(auto& s:r.herd) AC_CHECK(s.boss() || s.escort);
      r.leader()->hp=0;
      r.step();
      AC_CHECK(r.phase==Phase::Result && r.result==Result::Victory);
      AC_CHECK_EQ(r.defeated[id],1);
      AC_CHECK_EQ(static_cast<int>(r.runId),round);
    }
    r.returnToLobby();
    AC_CHECK_EQ(r.bossId(),id);
    r.configureRoom(1);
    AC_CHECK(r.mode==Mode::Ranch && r.selectedBoss==-1 && r.map==0);
  }
}

AC_TEST(remix_challenge_reselecting_same_home_sheep_pig_and_worm_resets_ready) {
  Run r;r.add("host");r.add("guest");
  for(int id:{0,6,12}) {
    r.players[1].ready=true;
    r.action(0,{1,0,r.epoch,Op::Configure,choice(id,1)});
    AC_CHECK(!r.players[1].ready && r.bossId()==id && r.map==0);
  }
  r.begin();r.fight();r.timer=1;r.step();
  AC_CHECK(r.result==Result::Time && r.defeated[12]==0);
}

AC_TEST(remix_challenge_dismisses_surviving_guards_on_direct_shield_break) {
  for(int id:{1,3,7,9}) {
    Run r;r.add("host");r.configureRoom(choice(id,1));r.begin();r.fight();
    for(int phase=3;phase>0;--phase) {
      r.leader()->exposed=0;
      r.bossHp=r.leader()->hp=r.bossMax*phase/4;
      r.regroup();
      AC_CHECK_EQ(r.herd.size(),3u);
      AC_CHECK_EQ(r.escorts,2);
      auto& barrier=r.leader()->barrier;
      barrier.half(0);barrier.half(0);
      r.regroup();
      AC_CHECK_EQ(r.herd.size(),1u);
      AC_CHECK_EQ(r.escorts,0);
      AC_CHECK(r.leader()->exposed==150 && !r.leader()->shielded);
      AC_CHECK_EQ(r.slain,0);
      AC_CHECK_EQ(r.players[0].body.kills,0);
    }
  }
}
