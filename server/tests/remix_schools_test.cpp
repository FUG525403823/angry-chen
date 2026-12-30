#include "tiny_test.hpp"
#include "remix/run.hpp"

using namespace ac::remix;
namespace {
Run start(int primary,int role=0) {
  Run r; r.local=true; r.add("Solo"); r.players[0].role=role;
  r.begin(); r.players[0].loaded=true; r.step();
  r.action(0,{1,0,r.epoch,Op::Pick,primary}); r.step();
  r.players[0].body.at={};
  return r;
}
void specialize(Run& r) {
  for(int i=0;i<kCards && r.players[0].count(r.players[0].build.primary)<5;++i)
    if(kCardSchool[i]==r.players[0].build.primary) r.apply(0,i);
}
void attack(Run& r) {
  // Compare the same body hit at each tier without advancing build timers.
  r.players[0].body.cooldown=0;
  r.players[0].body.recoil={};
  r.action(0,{1,0,r.epoch,Op::Fire,0,0,-6.8f});
  r.playerStep(0);
}
} // namespace

AC_TEST(remix_opening_timing_individual_picks_route_persistence_and_restart) {
  Run r; r.local=true; r.add("Solo"); r.begin(); r.players[0].loaded=true;
  for(int i=0;i<1500;++i) r.step();
  AC_CHECK(r.phase==Phase::Opening && !r.played && !r.timer);
  r.action(0,{1,0,r.epoch,Op::Pick,4});
  r.action(0,{2,0,r.epoch,Op::Pick,3});
  r.action(0,{3,0,r.epoch,Op::Pick,1});
  r.step();
  auto& p=r.players[0];
  AC_CHECK(p.build.primary==Aid && r.phase==Phase::Fight);
  r.apply(0,2);r.apply(0,6);r.apply(0,0);r.apply(0,4);
  AC_CHECK(p.build.secondary==Frost && !p.tier(Frost,0));
  r.offer(p);
  AC_CHECK(kCardSchool[p.offer[0]]==Aid && kCardSchool[p.offer[1]]==Frost &&
           kCardSchool[p.offer[2]]==Hunt && !p.card(p.offer[1]));
  r.load();p.loaded=true;r.step();
  AC_CHECK(r.phase==Phase::Fight && p.build.secondary==Frost);
  r.begin();AC_CHECK(!p.cards && p.build.primary<0 && p.build.secondary<0);
  Run online;
  for(int i=0;i<4;i++) { online.add("P"); online.players[i].role=i; }
  online.begin();for(auto& seat:online.players) seat.loaded=true;
  online.step();
  online.action(0,{1,0,online.epoch,Op::Pick,Frost});
  for(int t=0;t<25*kHz;++t) {
    AC_CHECK(online.phase==Phase::Opening);
    for(auto& seat:online.players) seat.heard=online.now;
    online.step();
  }
  AC_CHECK(online.phase==Phase::Fight && online.players[0].build.primary==Frost);
  for(int i=1;i<4;i++) AC_CHECK(online.players[i].build.primary==kRecommended[i]);
}

AC_TEST(remix_hunter_attack_window_melee_techniques_and_all_mixed_pairs) {
  for(int main=0;main<4;main++) for(int sub=0;sub<4;sub++) if(main!=sub) {
    Run r=start(main);auto& p=r.players[0];
    for(int i=0;i<kCards && p.count(sub)<2;i++) if(kCardSchool[i]==sub) r.apply(0,i);
    AC_CHECK(p.build.secondary==sub && p.build.has(main));
  }
  auto r=start(Hunt);
  auto& p=r.players[0]; auto& f=p.body;
  r.spawn(Breed::Tank,{0,4});
  auto& s=r.herd.front(); s.hp=2000; s.mark=10;
  attack(r); AC_CHECK(p.build.hunt==150);
  s.mark=0;f.gun=0;int hp=s.hp;
  attack(r); AC_CHECK(hp-s.hp==27 && !p.build.hunt);
  specialize(r); s.mark=1; attack(r);
  AC_CHECK(s.mark>=100 && p.build.hunt==150);
  s.mark=0; hp=s.hp; attack(r); AC_CHECK(hp-s.hp==34);
  for(int kind=0;kind<3;++kind) {
    auto blade=start(Hunt,2); auto& m=blade.players[0];
    blade.apply(0,0);
    m.body.combo=kind==0?2:0; m.body.riposte=kind==1?20:0; m.body.gun=kind==2?2:1;
    blade.spawn(Breed::Wool,{0,1.6f});
    attack(blade);
    AC_CHECK(m.build.hunt==150 && m.body.shield==6);
  }
}

AC_TEST(remix_shotgun_single_proc_shock_echo_frost_spread_and_no_recursive_damage) {
  auto timed=start(Surge);
  timed.players[0].input.receive({1,0,timed.epoch,Op::Dash});
  timed.step();
  AC_CHECK(timed.players[0].build.surge==2*kHz);
  auto r=start(Surge); auto& p=r.players[0];
  specialize(r); r.apply(0,9);r.apply(0,16);
  r.action(0,{1,0,r.epoch,Op::Dash});
  AC_CHECK(p.body.shield==8 && p.build.surge==100);
  p.body.dash=0;p.body.gun=2;
  for(float x:{0.f,2.f,3.6f}) r.spawn(Breed::Tank,{x,3});
  int lock=p.body.dashLock;
  attack(r);
  AC_CHECK(!p.build.surge && p.build.echo==20 && p.build.frost==150);
  AC_CHECK(p.body.dashLock==lock-41 && r.herd[1].hp==172 && r.herd[1].slow==75);
  for(int i=0;i<20;i++) r.advanceBuilds();
  AC_CHECK(r.herd[1].hp==132 && p.build.echo==0 && p.build.frost==130);
  auto ice=start(Frost);specialize(ice);
  for(float x:{0.f,2.f,4.f,6.f,8.f}) ice.spawn(Breed::Tank,{x,0});
  ice.spawn(Breed::Boss,{1,1});
  ice.frost(0,{});
  AC_CHECK(ice.herd[3].burn && ice.herd[3].slow && !ice.herd[4].burn && !ice.herd[5].slow);
  AC_CHECK(ice.herd[1].hp==212-kBurstDamage && ice.herd[3].hp==212-kBurstDamage);
}

AC_TEST(remix_support_short_run_halfway_shields_heals_and_emergency_lockout) {
  auto r=start(Aid);r.mode=Mode::Evac;r.goal=Goal::Evac;r.carried=2;r.picked=3;
  r.step();
  auto& p=r.players[0];
  AC_CHECK(p.tier(Aid,0) && !p.cards && !p.tier(Aid,1));
  specialize(r);p.tool=1;p.body.hp=70;
  for(int i=1;i<3;i++) {
    auto& q=r.players[i]; q.present=q.online=true; q.body.at={static_cast<float>(6+i),0};
  }
  r.useTool(0);
  AC_CHECK(p.toolLock==765 && p.body.hp==85 && p.body.shield==20);
  AC_CHECK(r.players[1].body.shield==20 && !r.players[2].body.shield);
  p.body.immune=0;r.wound(0,20,{});
  AC_CHECK(p.build.emergency==1500 && p.body.shield==20 && r.players[1].body.shield==40);
  p.body.immune=0;r.wound(0,20,{});
  AC_CHECK(!p.body.shield && r.players[1].body.shield==40);
}

AC_TEST(remix_endless_300_drafts_per_role_without_dead_choices_or_save_bits) {
  for(int role=0;role<4;++role) {
    auto r=start(role,role);r.mode=Mode::Endless;
    auto& p=r.players[0];
    int tactics=0;
    for(int wave=1;wave<=300;++wave) {
      AC_CHECK(r.phase==Phase::Fight && r.wave==wave);
      const auto previous=r.epoch;
      r.complete();
      AC_CHECK(r.phase==Phase::Draft && !r.timer && r.wave==wave+1);
      if(wave==7) for(int tick=0;tick<20*kHz;tick++) r.step();
      AC_CHECK(r.phase==Phase::Draft);
      const auto hand=p.offer;
      for(int j=0;j<3;++j) {
        const int id=hand[j];
        AC_CHECK(id>=0 && id<kCards+kTactics);
        AC_CHECK(id!=hand[(j+1)%3]);
        if(id<kCards) AC_CHECK(!p.card(id));
        else {
          AC_CHECK(static_cast<Tactic>(id-kCards+1)!=p.build.tactic);
          tactics|=1<<(id-kCards);
        }
      }
      if(wave<=6) AC_CHECK(kCardSchool[hand[0]]==role);
      if(wave==7) AC_CHECK(hand[0]<kCards && hand[1]<kCards && hand[2]>=kCards);
      if(wave>kCards) AC_CHECK(hand[0]>=kCards && hand[1]>=kCards && hand[2]>=kCards);
      r.action(0,{1,0,previous,Op::Pick,1});
      r.action(0,{2,0,r.epoch,Op::Pick,3});
      AC_CHECK(p.choice==-1 && p.offer==hand);
      const int pick=wave<=kCards?0:wave%3;
      r.action(0,{3,0,r.epoch,Op::Pick,pick});
      r.action(0,{4,0,r.epoch,Op::Pick,(pick+1)%3});
      const auto before=p.cards;
      r.step();
      AC_CHECK(r.phase==Phase::Loading && r.stage==wave && p.choice==-1);
      if(wave<=kCards) AC_CHECK(p.cards==(before|(1u<<hand[pick])));
      else {
        AC_CHECK(p.cards==0xffffff && p.build.tactic==static_cast<Tactic>(hand[pick]-kCards+1));
      }
      p.loaded=true;r.step();
    }
    AC_CHECK(tactics==(1<<kTactics)-1);
    r.begin();
    AC_CHECK(r.wave==1 && !p.cards && p.build.tactic==Tactic::None);
  }
}

AC_TEST(remix_endless_tactics_last_one_wave_and_online_timeout_picks_individually) {
  auto r=start(Hunt);auto& p=r.players[0];auto& f=p.body;
  r.apply(0,kCards); AC_CHECK(p.build.tactic==Tactic::None);
  r.mode=Mode::Endless;
  r.apply(0,kCards);r.load();r.fight();f.at={};
  r.spawn(Breed::Tank,{0,4});
  auto& target=r.herd.front();target.hp=2000;
  attack(r);const int boosted=2000-target.hp;
  p.build.tactic=Tactic::None;target.hp=2000;
  attack(r);AC_CHECK(boosted>2000-target.hp && target.hp<2000);
  r.apply(0,kCards+1);r.load();r.fight();
  AC_CHECK(f.shield==18);
  r.elapsed=5*kHz;r.playerStep(0);AC_CHECK(f.shield==36);
  r.apply(0,kCards+2);p.toolLock=500;r.load();r.fight();
  AC_CHECK(!p.toolLock);r.useTool(0);AC_CHECK(p.toolLock==9*kHz);
  r.apply(0,kCards+3);r.load();r.fight();
  AC_CHECK(f.rage==100);r.action(0,{1,0,r.epoch,Op::Rage});
  AC_CHECK(f.fury==f.tune.rageTicks+2*kHz);
  r.apply(0,kCards+4);r.load();r.fight();
  f.immune=f.shield=0;r.wound(0,20,{});AC_CHECK(f.hp==f.maxHp-15);
  r.apply(0,kCards+5);r.load();r.fight();
  f.hp=f.maxHp-10;r.action(0,{1,0,r.epoch,Op::Dash});
  AC_CHECK(f.hp==f.maxHp-4 && f.dashLock==kDashCooldown*3/5);
  r.apply(0,0);AC_CHECK(p.build.tactic==Tactic::None);
  r.apply(0,kCards+kTactics);AC_CHECK(p.build.tactic==Tactic::None);
  r.returnToLobby();r.local=false;
  for(int j=1;j<4;++j) r.add("other");
  r.begin();r.wave=25;
  for(auto& m:r.players) { m.cards=0xffffff;m.build.primary=Hunt; }
  r.complete();AC_CHECK(r.timer==18*kHz);
  r.action(0,{1,0,r.epoch,Op::Pick,2});
  for(int t=0;t<18*kHz;t++) {
    for(int j=0;j<3;j++) r.players[j].heard=r.now;
    r.step();
  }
  AC_CHECK(r.phase==Phase::Loading && !r.players[3].online);
  for(int j=0;j<4;++j) {
    const auto& m=r.players[j];
    AC_CHECK(m.build.tactic==static_cast<Tactic>(m.offer[j?0:2]-kCards+1));
  }
}
