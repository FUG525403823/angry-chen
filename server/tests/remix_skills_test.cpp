#include "tiny_test.hpp"
#include "remix/run.hpp"
#include <algorithm>

using namespace ac::remix;
namespace {
Run drill(int hero) {
  Run r;r.local=true;r.add("Hero");r.players[0].role=hero;
  r.mode=Mode::Cull;r.begin();r.fight();
  auto& f=r.players[0].body;
  f.at={};f.immune=0;
  return r;
}
Sheep target(int id,float x,float z) {
  Sheep s;
  s.at={x,z};s.id=id;s.hp=s.maxHp=5000;s.radius=.8f;
  return s;
}
void cast(Run& r,float yaw=0) {
  auto& f=r.players[0].body;
  f.rage=100;
  r.action(0,{1,r.now,r.epoch,Op::Rage,0,yaw});
}
void fire(Run& r, int slot=1, float pitch=-7.f) {
  auto& f=r.players[0].body;
  if(f.gun!=slot) r.action(0,{1,0,r.epoch,Op::Switch,slot});
  f.cooldown=0;f.recoil={};
  r.action(0,{2,0,r.epoch,Op::Fire,0,0,pitch});r.playerStep(0);
}
}  // namespace

AC_TEST(remix_energy_not_per_pellet_dot_damage_or_kill_and_identical_budget_over_time) {
  for(int role=0;role<4;role++) {
    auto r=drill(role);
    auto& f=r.players[0].body;
    AC_CHECK(f.rage==kEnergyStart);
    for(int i=0;i<250;i++) {
      Shot report{};
      auto s=target(i,0,1);
      f.hurt(s,42,true,report);f.hurt(s,9999,true,report);
    }
    AC_CHECK(f.rage==kEnergyStart && f.kills==250);
    // 180s of real combat, from the same starting charge for all four kits.
    for(int styled=0;styled<2;++styled) {
      Fighter hero;hero.choose(role);hero.rage=kEnergyStart;
      int casts=0,first=0;
      for(int tick=1;tick<=180*kHz;++tick) {
        hero.skillStep({});
        if(styled) for(int i=0;i<20;++i) hero.earnStyle();
        if(hero.rage==100) {
          AC_CHECK(hero.press({1,0,0,Op::Rage}));
          if(!casts) first=tick;
          ++casts;
        }
      }
      AC_CHECK(first==(styled?9:15)*kHz);
      AC_CHECK(casts==(styled?8:6));
    }
  }
}

AC_TEST(remix_energy_clock_ignores_pause_disconnect_down_and_draft_and_carries_partial_ticks) {
  auto r=drill(0);auto& p=r.players[0];auto& f=p.body;
  r.paused=true;for(int i=0;i<80;++i) r.step();r.paused=false;
  p.online=false;r.playerStep(0);p.online=true;
  f.hp=0;for(int i=0;i<80;++i) r.playerStep(0);f.hp=f.maxHp;
  AC_CHECK(f.rage==kEnergyStart && !f.energyRemainder);
  r.apply(0,5);
  for(int i=0;i<5*kHz;++i) r.playerStep(0);
  AC_CHECK(f.rage==kEnergyStart+34 && !f.energyRemainder);
  p.carrying=true;cast(r);AC_CHECK(f.rage==100 && !f.fury);
  p.carrying=false;cast(r);AC_CHECK(!f.rage && f.fury==kSkillTicks+150);
  r.apply(0,11);
  for(int i=0;i<100;++i) f.reward();
  AC_CHECK(f.fury==kSkillTicks+150+4*kHz);
  r.mode=Mode::Endless;r.complete();
  for(int i=0;i<80;++i) r.step();
  AC_CHECK(r.phase==Phase::Draft && f.fury==kSkillTicks+150+4*kHz && !f.rage);
  r.action(0,{1,0,r.epoch,Op::Pick,0});r.step();
  AC_CHECK(f.fury==kSkillTicks+150+4*kHz && !f.rage);
  r.begin();AC_CHECK(f.rage==kEnergyStart && !f.fury && !f.styleLock && !f.extension);
}

AC_TEST(remix_relay_uses_real_alternating_hits_and_free_refill_only_during_crossfire) {
  auto r=drill(0);auto& f=r.players[0].body;
  r.herd={target(1,0,5)};
  fire(r);fire(r);AC_CHECK(f.rage==kEnergyStart);
  r.action(0,{1,0,r.epoch,Op::Switch,0});
  fire(r,1);AC_CHECK(f.rage==kEnergyStart);
  fire(r,2);AC_CHECK(f.rage==kEnergyStart+kStyleBonus);
  fire(r,1);fire(r,2);AC_CHECK(f.rage==kEnergyStart+kStyleBonus);
  f.ammo={};const auto stock=f.reserve;f.reload=60;
  cast(r);
  AC_CHECK(f.ammo==f.tune.capacity && f.reserve==stock && !f.reload);
  const int hp=r.herd[0].hp;
  fire(r,1);
  const int bonus=hp-r.herd[0].hp;
  fire(r,1);
  const int normal=hp-bonus-r.herd[0].hp;
  AC_CHECK(bonus==48 && normal==30 && !f.rage);
  fire(r,0);fire(r,1);
  AC_CHECK(f.ammo[1]==f.tune.capacity[1]-1 && f.reserve==stock);
  AC_CHECK(f.cooldown==4);
}

AC_TEST(remix_guard_awards_steady_aim_or_tool_then_covers_living_nearby_allies_each_pulse) {
  auto r=drill(1);auto& p=r.players[0];auto& f=p.body;
  p.input.controls.held=Aim;
  for(int i=0;i<kBraceTicks-1;++i) r.playerStep(0);
  AC_CHECK(f.rage==kEnergyStart+5);
  r.playerStep(0);
  AC_CHECK(f.rage==kEnergyStart+6+kStyleBonus && !f.shots);
  r.useTool(0);AC_CHECK(f.rage==kEnergyStart+6+kStyleBonus);
  f.styleLock=0;p.toolLock=0;r.useTool(0);
  AC_CHECK(f.rage==kEnergyStart+6+2*kStyleBonus);
  for(int i=1;i<4;++i) {
    auto& m=r.players[i];m.present=m.online=true;m.body.at={float(i+5),0};
  }
  r.players[2].body.hp=0;
  r.herd={target(1,0,2),target(2,1,3)};
  r.herd[1].breed=Breed::Boss;
  const auto cone=f.cone();
  cast(r);AC_CHECK(f.shield==18 && f.cone()==cone*.5f);
  AC_CHECK(r.players[1].body.shield==18 && !r.players[2].body.shield && !r.players[3].body.shield);
  AC_CHECK(r.herd[0].impulse.len()>0 && !r.herd[1].impulse.len());
  for(int i=0;i<kSkillPeriod;++i) r.playerStep(0);
  AC_CHECK(f.shield==18);
  r.players[1].body.at={0,9};
  r.playerStep(0);
  AC_CHECK(f.shield==36 && r.players[1].body.shield==18);
  for(int i=kSkillPeriod+1;i<kSkillTicks;++i) r.playerStep(0);
  AC_CHECK(f.shield==72 && !f.fury && !f.rage);
}

AC_TEST(remix_cut_line_cannot_farm_segments_pass_cover_or_ignore_barriers) {
  auto r=drill(2);auto& f=r.players[0].body;
  r.herd={target(1,0,3),target(2,4,3),target(3,0,-2),target(4,0,7),target(5,0,6)};
  auto& worm=r.herd[3];worm.breed=Breed::Boss;worm.bossId=12;
  worm.links.resize(9);
  for(auto& link:worm.links) link.at={.1f,6.5f};
  auto& shield=r.herd[4];shield.shielded=true;shield.barrier.hp=shield.barrier.maximum=1440;
  f.bound=50;
  cast(r);
  AC_CHECK(f.at.len()==0 && f.bound==50);
  AC_CHECK(r.herd[0].hp==5000-kSlashDamage && r.herd[1].hp==5000 && r.herd[2].hp==5000);
  AC_CHECK(worm.hp==5000-kSlashDamage && shield.hp==5000 && shield.barrier.hp==1440-kSlashDamage);
  AC_CHECK(r.events.front().kind==Fx::Roar && r.events.front().dest.x==0);
  fire(r);fire(r);AC_CHECK(worm.hp==5000-kSlashDamage);
  fire(r);AC_CHECK(worm.hp==5000-kSlashDamage-kEchoDamage);
  fire(r,2);AC_CHECK(worm.hp==5000-kSlashDamage-2*kEchoDamage);
  r.herd={target(6,-11,-6.5f)};f.at={-11,-12};r.events.clear();
  r.cutLine(0,f.at,{0,1},true);
  AC_CHECK(r.herd[0].hp==5000 && r.events.front().dest.z < -6.5f);
  f.fury=0;f.rage=0;f.parry=8;
  auto& ram=r.herd[0];ram.breed=Breed::Ram;ram.state=Intent::Rush;ram.at=f.at+Vec{0,2};
  AC_CHECK(r.deflect(0,ram) && f.rage==kStyleBonus);
}

AC_TEST(remix_scan_prioritizes_visible_threats_and_aimed_pierce_does_not_reward_passive_marks) {
  auto r=drill(3);auto& p=r.players[0];auto& f=p.body;
  r.herd={target(1,0,6),target(2,0,7),target(3,0,8),target(4,0,-3),target(5,0,10)};
  r.herd[4].breed=Breed::Boss;r.herd[2].elite=1;
  p.input.controls.held=Aim;
  fire(r,1,-6);fire(r,1,-6);
  AC_CHECK(f.rage==kEnergyStart && r.herd[0].mark>0);
  cast(r);
  AC_CHECK(r.herd[0].mark && !r.herd[1].mark && r.herd[2].mark && !r.herd[3].mark && r.herd[4].mark);
  fire(r,1,-5);
  AC_CHECK(r.herd[1].hp<5000 && r.herd[2].hp<5000 && r.herd[4].hp==5000);
  f.fury=0;f.rage=0;f.at={-11,-12};r.herd={target(1,-11,-6.5f)};
  cast(r);AC_CHECK(!r.herd[0].mark);
  f.fury=0;f.rage=0;f.at={};r.herd={target(1,0,11)};
  fire(r,1,-3);AC_CHECK(f.rage==kStyleBonus);
}

AC_TEST(remix_crossfire_quick_switch_cannot_skip_per_barrel_recovery) {
  auto r=drill(0);auto& f=r.players[0].body;
  cast(r);
  fire(r,2);
  const int delay=f.cooldown;
  AC_CHECK(delay>15);
  for(int i=0;i<delay;++i) {
    r.action(0,{1,0,r.epoch,Op::Switch,1});
    r.action(0,{2,0,r.epoch,Op::Switch,2});
    AC_CHECK(f.cooldown>=delay-i);
    r.action(0,{3,0,r.epoch,Op::Fire});
    r.playerStep(0);
    AC_CHECK(f.shots==1);
  }
  AC_CHECK(!f.recovery[2]);
}
