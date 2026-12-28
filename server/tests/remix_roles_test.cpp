#include "tiny_test.hpp"
#include "remix/service.hpp"
#include <algorithm>
#include <cmath>

using namespace ac::remix;
namespace {
Run duel(int role=2) {
  Run r; r.local=true; r.add("Duel");
  r.action(0,{1,0,r.epoch,Op::Loadout,96+role});
  r.begin(); r.fight();
  auto& f=r.players[0].body;
  f.at={}; f.immune=0;
  r.spawned=4;
  return r;
}
void edge(Run& r, Op action, int value=0) {
  r.action(0,{1,r.now,r.epoch,action,value});
}
void charging(Run& r, float angle=0) {
  const auto d=forward(angle);
  r.spawn(Breed::Ram,d*1.8f);
  auto& s=r.herd.back();
  s.heading=d*-1.f;
  s.state=Intent::Rush;
  s.timer=40;
}
}  // namespace

AC_TEST(remix_four_loadouts_shared_pistol_recoil_marks_and_tactical_reload) {
  constexpr int clips[4][2]={{30,6},{75,4},{0,0},{8,40}};
  constexpr int damage[4][2]={{30,18},{32,16},{108,212},{98,18}};
  for(int role=0;role<4;++role) {
    auto r=duel(role);
    auto& f=r.players[0].body;
    AC_CHECK(f.role==role && f.gun==1 && f.ammo[0]==12 && f.reserve[0]==-1);
    AC_CHECK(f.spec(0).damage==20 && f.spec(0).clip==12);
    for(int g:{1,2}) {
      AC_CHECK(f.ammo[g]==clips[role][g-1] && f.spec(g).damage==damage[role][g-1]);
    }
    edge(r,Op::Loadout,97);
    AC_CHECK(r.players[0].role==role);
    if(role==0) {
      f.ammo[1]=2; AC_CHECK(f.startReload()); AC_CHECK(f.reload<kWeapons[1].reload);
      edge(r,Op::Switch,2); AC_CHECK_EQ(f.cooldown,3);
    }
    if(role==1) {
      AC_CHECK(f.maxHp==135 && f.tune.speed<1 && f.reserve[1]==375 && f.spec(2).pellets==8);
      Controls c; c.held=Automatic;
      for(int t=0;t<63;t++) f.step(t+1,c,{},r.herd);
      AC_CHECK_EQ(f.sustained,12);
      for(int t=0;t<15;t++) f.step(t+70,{}, {},r.herd);
      AC_CHECK_EQ(f.sustained,0);
      r.players[0].stock(30,6);
      AC_CHECK(f.reserve[1]==450 && f.reserve[2]==49);
    }
    if(role==3) {
      AC_CHECK(f.hp==80 && f.tune.critical>2 && f.partDamage>1);
      r.spawn(Breed::Tank,{0,9});
      edge(r,Op::Fire); r.players[0].input.controls.held=Aim; r.step();
      AC_CHECK(r.herd.front().mark>100);
      edge(r,Op::Switch,2); AC_CHECK(f.automatic() && !f.shellLoad());
    }
  }
}

AC_TEST(remix_parry_empty_or_early_blocks_every_action_for_20_ticks_with_exact_45_tick_cooldown) {
  static_assert(kHz==50 && kParryTicks==12 && kStaggerTicks==20 && kParryCooldown==45);
  auto r=duel();
  auto& p=r.players[0];
  auto& f=p.body;
  f.rage=100;
  edge(r,Op::Parry);
  for(int i=0;i<12;++i) {
    AC_CHECK(f.parry==12-i && !f.stagger && f.parryLock==45-i);
    edge(r,Op::Parry); edge(r,Op::Switch,0);
    r.step();
  }
  for(int j=0;j<20;++j) {
    AC_CHECK(f.stagger==20-j && !f.parry && f.parryLock==33-j);
    p.input.sample({r.now+1,r.now,35,20,1,1,Use|Sprint|Automatic},r.now);
    for(auto op:{Op::Switch,Op::Fire,Op::Reload,Op::Dash,Op::Rage,Op::Tool,Op::Parry}) edge(r,op);
    r.step();
    AC_CHECK(!f.dash && !f.fury && !f.reload && !p.toolLock && !f.shots && f.gun==1);
    AC_CHECK(f.at.len()<.0001f && f.yaw==35 && f.pitch==20 && f.rage==100);
  }
  AC_CHECK(!f.stagger && f.parryLock==13);
  for(int i=0;i<13;++i) {
    edge(r,Op::Parry); r.step(); AC_CHECK(!f.stagger && !f.parry);
  }
  AC_CHECK(f.at.len()>0);
  edge(r,Op::Parry);
  AC_CHECK_EQ(f.parry,12);
}

AC_TEST(remix_parry_sweeps_every_degree_and_contact_tick_with_repeated_input) {
  const auto initial=duel();
  for(int contact=-1;contact<16;++contact) for(int degree=-180;degree<180;++degree) {
    auto r=initial;
    auto& f=r.players[0].body;
    f.rage=100;
    if(contact<0) {
      charging(r,static_cast<float>(degree));
      r.step();
      r.herd.clear();
    }
    const bool valid=contact>=0 && contact<12 && std::abs(degree)<=60;
    edge(r,Op::Parry);
    int locked=0;
    for(int t=0;t<45;++t) {
      if(t==contact) charging(r,static_cast<float>(degree));
      if(f.stagger) {
        AC_CHECK(f.stagger==20-locked);
        ++locked;
        for(auto op:{Op::Switch,Op::Fire,Op::Dash,Op::Tool,Op::Rage}) edge(r,op);
      }
      edge(r,Op::Parry);
      AC_CHECK_EQ(f.parryLock,45-t);
      if(valid && t==contact+1) edge(r,Op::Fire);
      r.step();
      if(t==contact) AC_CHECK((f.riposte>0)==valid);
      if(contact>=0 && t==contact+1) r.herd.clear();
    }
    AC_CHECK(locked==(valid?0:20) && !f.stagger && !f.parryLock);
    AC_CHECK(f.hp==(valid?100:85) && f.shots==(valid?1:0) && f.kills==f.shots);
    AC_CHECK(f.gun==1 && !f.dashLock && !r.players[0].toolLock && !f.fury);
  }
}

AC_TEST(remix_parry_first_and_twelfth_tick_120_degree_cone_no_damage_or_delayed_rush) {
  for(float angle:{-60.f,0.f,60.f}) for(int delay:{0,11}) {
    auto r=duel(); auto& f=r.players[0].body;
    edge(r,Op::Parry);
    for(int i=0;i<delay;i++) r.step();
    charging(r,angle);
    r.step();
    AC_CHECK(f.hp==100 && f.riposte && !f.parry && !f.stagger && !f.cooldown);
    AC_CHECK(r.herd[0].state==Intent::Dizzy && r.herd[0].impulse.len()>15);
    edge(r,Op::Fire);
    r.step();
    AC_CHECK(f.shots==1 && f.kills==1);
  }
}

AC_TEST(remix_wrong_direction_early_and_late_take_damage_and_impulse_without_cancelling_stagger) {
  for(float angle:{61.f,-61.f,90.f,180.f}) {
    auto r=duel(); auto& f=r.players[0].body;
    edge(r,Op::Parry);
    charging(r,angle); r.step();
    AC_CHECK(f.hp==85 && f.stagger==20 && f.force.len()>10 && !f.parry);
    r.step();
    AC_CHECK(f.at.len()>0 && f.stagger==19);
  }
  auto early=duel();
  edge(early,Op::Parry);
  for(int i=0;i<12;i++) early.step();
  charging(early); early.step();
  AC_CHECK(early.players[0].body.hp==85 && early.players[0].body.stagger==19);
  auto late=duel(); charging(late); late.step();
  edge(late,Op::Parry);
  for(int i=0;i<12;i++) late.step();
  AC_CHECK(late.players[0].body.hp==85 && late.players[0].body.stagger==20);
}

AC_TEST(remix_parry_six_boss_charges_halves_full_shield_and_allows_mixed_break) {
  for(int map=0;map<6;map++) {
    auto r=duel();
    r.map=map;r.mode=Mode::Endless;r.wave=5;r.load();r.fight();
    r.bossHp=r.leader()->hp=r.bossMax*2/3;
    r.regroup();
    auto& b=*r.leader();
    auto& f=r.players[0].body;
    b.at=f.at+Vec{0,b.radius+1.f}; b.heading={0,-1}; b.state=Intent::Rush; b.timer=25;
    f.immune=0; edge(r,Op::Parry); r.step();
    AC_CHECK(b.state==Intent::Dizzy && f.hp==100 && f.riposte && !f.stagger);
    AC_CHECK(b.barrier.hp==b.barrier.maximum/2);
    b.barrier.hit(0,10000); r.regroup();
    AC_CHECK(r.players[0].breaks==1 && b.exposed==150);
  }
}

AC_TEST(remix_three_slices_then_hammer_omnidirectional_sweep_heal_and_personal_drops) {
  auto r=duel(); auto& f=r.players[0].body;
  f.hp=50;
  for(int i=0;i<3;i++) {
    r.spawn(Breed::Wool,{0,2});
    f.cooldown=0; edge(r,Op::Fire); r.step();
    AC_CHECK(f.combo==i+1 && f.kills==i+1);
  }
  edge(r,Op::Switch,2);
  AC_CHECK(!f.startReload());
  for(int i=0;i<3;i++) r.spawn(Breed::Wool,forward(static_cast<float>(i*120))*2.f);
  f.cooldown=0; edge(r,Op::Fire); r.step();
  AC_CHECK(f.ammo[0]==12 && f.shots==4 && f.hits==4 && f.kills==6 && f.hp==80);
  AC_CHECK(r.packs.size()==1 && r.packs[0].collected==0);
  AC_CHECK(!f.press({1,0,0,Op::Parry}));
  r.apply(0,4);
  AC_CHECK(f.tune.interval[1]<1 && f.tune.interval[2]<1);
  r.apply(0,18);
  for(int i=0;i<4;++i) {
    r.spawn(Breed::Wool,{0,2}); f.cooldown=0; edge(r,Op::Fire); r.step();
  }
  AC_CHECK_EQ(f.shield,12);
}

AC_TEST(remix_delayed_retransmitted_parries_have_one_server_result_across_links) {
  // Compare the same timed contacts on each link. Transit delays receipt,
  // never the width of a window or the start of the authoritative cooldown.
  for(int ms:{0,80,100,150,200}) for(int loss:{0,3,5,10}) {
    for(int contact:{0,6,11,12}) {
      auto r=duel();
      auto& p=r.players[0]; auto& f=p.body;
      const int transit=(ms+39)/40;
      const int first=loss>0 ? 1 : 0;
      Action edge{1,r.now,r.epoch,Op::Parry};
      for(int tick=0;tick<transit+first+45;++tick) {
        // Deterministic lost first datagram, followed by the same edge
        // resent every tick. Include another lost packet on longer links.
        const int sent=tick-transit;
        if(sent>=0 && (sent*37)%100>=loss) p.input.receive(edge);
        if(tick==transit+first+contact) charging(r);
        r.step();
        int age=tick-transit-first+1;
        if(age>0 && age<=contact && age<12) AC_CHECK(f.parry==12-age);
        if(age>0) AC_CHECK_EQ(f.parryLock,45-age);
        if(contact==12 && age>=12 && age<32) AC_CHECK_EQ(f.stagger,32-age);
      }
      int deflected=0,failed=0;
      for(const auto& ev:r.events) {
        if(ev.kind==Fx::Deflect) ++deflected;
        if(ev.kind==Fx::Stagger) ++failed;
      }
      AC_CHECK(p.input.ack==1 && !f.stagger && f.parryLock==0);
      AC_CHECK(deflected==(contact<12) && failed==(contact==12));
      AC_CHECK(f.hp==(contact<12 ? 100:85));
    }
  }
}

AC_TEST(remix_six_leaders_fixed_contact_on_twenty_links_and_delayed_counterattack) {
  // Keep the same distance between the collision hulls for every silhouette and link.
  // The first possible physical contact is always update ten. Neither the
  // boss nor the guard window is rescheduled to compensate for a lost edge.
  for(int map=0;map<6;++map) for(int ms:{0,80,100,150,200}) for(int loss:{0,3,5,10}) {
    auto r=duel();
    r.map=map; r.mode=Mode::Endless; r.wave=5; r.load(); r.fight();
    r.spawned=r.quota;
    r.bossHp=r.leader()->hp=r.bossMax*2/3;
    r.regroup();
    auto& boss=*r.leader();
    auto& p=r.players[0];
    auto& f=p.body;
    f.immune=0;
    boss.at=f.at+Vec{0,boss.radius+4.91f}; boss.heading={0,-1}; boss.state=Intent::Rush; boss.timer=45;
    const int transit=(ms+39)/40;
    const int half=boss.barrier.maximum/2;
    const Action guard{1,r.now,r.epoch,Op::Parry};
    int feedback=-1, successes=0;
    for(int tick=0;tick<35;++tick) {
      const int sent=tick-transit;
      if(sent>=0 && (sent*37)%100>=loss) {
        // Repeated copies, including stale presses after a successful guard.
        p.input.receive(guard);
        if(feedback>=0 && sent>=feedback) p.input.receive({2,0,r.epoch,Op::Fire});
      }
      r.step();
      if(tick<9) AC_CHECK(!f.riposte && boss.barrier.hp==half*2);
      if(tick==9) AC_CHECK(f.riposte && boss.barrier.hp==half && boss.state==Intent::Dizzy);
      if(f.riposte && feedback<0 && ((tick-9)*53)%100>=loss) feedback=tick+1+transit;
      AC_CHECK(f.hp==100 && !f.stagger && f.gun==1);
    }
    for(const auto& e:r.events) if(e.kind==Fx::Deflect) ++successes;
    AC_CHECK(successes==1 && p.input.ack==2 && f.shots==1 && f.hits==1 && !f.riposte);
    AC_CHECK(boss.barrier.hp<half || std::any_of(boss.barrier.parts.begin(),boss.barrier.parts.end(),
      [&](const auto& node){return node.hp>0 && node.hp<boss.barrier.durability;}));
  }
}

AC_TEST(remix_mixed_party_shield_participants_keep_roles_and_per_player_unlocks) {
  Run r; r.local=true; r.mode=Mode::Endless; r.difficulty=1;
  for(int i=0;i<4;++i) {
    r.add("Hero");
    r.action(i,{1,0,r.epoch,Op::Loadout,96+i});
  }
  r.begin(); r.wave=5; r.load(); r.fight();
  r.bossHp=r.leader()->hp=r.bossMax*2/3;
  r.regroup();
  auto& shield=r.leader()->barrier;
  for(int i=0;i<4;++i) {
    auto& p=r.players[i];
    AC_CHECK(p.body.role==i && p.body.gun==1 && p.body.weaponId(0)==0);
    AC_CHECK(shield.hit(i,shield.maximum/4)>0);
  }
  r.regroup();
  for(auto& p:r.players) AC_CHECK(p.breaks==1 && p.body.shield==15);
  r.returnToLobby();
  for(int i=0;i<4;++i) {
    AC_CHECK(!r.players[i].breaks && r.players[i].body.role==i);
    r.action(i,{1,0,r.epoch,Op::Loadout,98});
  }
  r.begin();
  for(auto& p:r.players) AC_CHECK(p.body.role==2 && p.body.melee());
}
