#include "tiny_test.hpp"
#include "remix/run.hpp"

using namespace ac::remix;
namespace {
Run prepared(int players = 1) {
  Run r;
  r.local = true;
  for (int i = 0; i < players; ++i) r.add("Test");
  r.begin();
  r.fight();
  r.players[0].body.at = {};
  return r;
}
Sheep dummy(int id, Vec at, int hp = 400) {
  Sheep s;
  s.id = id; s.at = at; s.hp = s.maxHp = hp;
  return s;
}
int shot(Run& r, int held = 0) {
  auto& f = r.players[0].body;
  // Isolate the per-card damage at a fixed body point between taps.
  f.cooldown = 0; f.recoil = {};
  f.press({1,0,r.epoch,Op::Fire,0,0,-5});
  Controls input; input.held = held;
  auto report = f.step(++r.now, input, {}, r.herd);
  if (!report || report->hits.empty()) return -1;
  return report->hits[0].amount;
}
}  // namespace

AC_TEST(remix_all_24_cards_are_unique_and_restart_resets_the_build) {
  auto r = prepared();
  auto& p = r.players[0];
  auto& f = p.body;
  static_assert(kCards == 24 && kMods == 27 && kElites == 6 && kRelics == 6);
  for (int i = 0; i < kCards; ++i) { r.apply(0,i); r.apply(0,i); }
  r.apply(0,-1); r.apply(0,24);
  AC_CHECK_EQ(p.cards,0xffffffu);
  AC_CHECK(f.tune.critical > 2.39f && f.tune.speed > 1.17f && f.tune.dashCooldown == 75);
  AC_CHECK(f.tune.chain == 1 && f.tune.heal == 3 && f.maxHp == 120);
  AC_CHECK(f.tune.capacity[1] == 45 && f.tune.reload < .66f && f.tune.rageTicks == 550);
  AC_CHECK(f.tune.burn == 100 && f.tune.onDash == 12 && f.tune.pierce && f.tune.slow == 60);
  r.begin();
  AC_CHECK(!p.cards && !p.relics && f.maxHp == 100 && f.tune.capacity[1] == 30);
  AC_CHECK(!f.tune.opening && !f.tune.mark && !f.tune.switchPower && !f.tune.focus);
}

AC_TEST(remix_precision_marks_burn_refunds_and_piercing_change_real_shots) {
  auto r = prepared();
  auto& f = r.players[0].body;
  f.gun = 0;
  r.herd = {dummy(1,{0,9},1000), dummy(2,{0,12}), dummy(3,{3,9})};
  for(int c : {6,8,9,10,14,16,18,20}) r.apply(0,c);
  AC_CHECK_EQ(shot(r),36);
  AC_CHECK(r.herd[0].burn == 100 && r.herd[0].slow == 60 && r.herd[1].hp < 400);
  AC_CHECK_EQ(shot(r),27);
  AC_CHECK_EQ(shot(r,Aim),35);
  AC_CHECK(!r.herd[0].mark);
  shot(r);
  AC_CHECK(r.herd[0].mark == 100 && f.ammo[0] == 9 && f.hits == 4);
  AC_CHECK(shot(r) > 40);
  AC_CHECK_EQ(r.herd[2].hp,400);
}

AC_TEST(remix_switch_bonus_consumes_once_and_kills_extend_rage_ignite_neighbors) {
  auto r = prepared();
  auto& f = r.players[0].body;
  r.herd = {dummy(1,{0,9}), dummy(2,{3,9}), dummy(3,{8,9})};
  for(int c : {11,12,19}) r.apply(0,c);
  f.press({1,0,r.epoch,Op::Switch,0});
  AC_CHECK_EQ(shot(r),33);
  AC_CHECK_EQ(shot(r),20);
  r.herd[0].hp = 3; f.fury = 100;
  shot(r);
  AC_CHECK_EQ(f.fury,119);
  AC_CHECK(r.herd[1].burn == 100 && r.herd[2].burn == 0 && f.kills == 1);
  r.herd[1].burn = 1; r.herd[1].hp = 5; r.elapsed = 1;
  r.enemies();
  AC_CHECK_EQ(f.kills,2);
}

AC_TEST(remix_dash_armor_last_stand_and_quick_revival) {
  auto r = prepared(2);
  auto& p = r.players[0];
  auto& f = p.body;
  for (int c : {7,13,15,17,22,23}) r.apply(0,c);
  r.herd = {dummy(1,{0,1.5f})};
  r.action(0,{1,0,r.epoch,Op::Dash});
  AC_CHECK(f.rage == kEnergyStart+10 && f.shield == 12);
  for (int j=0;j<10;++j) { ++r.now; r.playerStep(0); }
  AC_CHECK(r.herd[0].hp == 340 && r.herd[0].impulse.len()>0);
  f.immune = f.shield = 0;
  r.wound(0,20,{});
  AC_CHECK_EQ(f.hp,84);
  f.immune = 0; r.wound(0,150,{});
  AC_CHECK(f.hp == 1 && f.immune == 100 && p.endured);
  auto& other = r.players[1].body;
  other.at = f.at; other.hp = 0;
  p.input.controls.held = Use;
  for(int i=0;i<99;++i) r.rescue(0);
  AC_CHECK(!other.hp);
  r.rescue(0);
  AC_CHECK(other.hp == 50 && other.shield == 25);
  f.immune = 0; r.wound(0,150,{});
  AC_CHECK(!f.hp);
  r.load();
  AC_CHECK(!p.endured);
}

AC_TEST(remix_mod_slots_stack_only_on_their_gun_and_lobby_rejects_bad_changes) {
  Run r; r.add("Test");
  auto& p=r.players[0];
  r.action(0,{1,0,r.epoch,Op::Loadout,2});
  r.action(0,{2,0,r.epoch,Op::Loadout,9});
  r.action(0,{3,0,r.epoch,Op::Loadout,16+21});
  r.action(0,{4,0,r.epoch,Op::Loadout,255});
  r.action(0,{5,0,r.epoch,Op::Ready,1});
  r.action(0,{6,0,r.epoch,Op::Loadout,1});
  r.step();
  AC_CHECK(p.tool==2 && p.contract==1 && p.mods==21);
  auto& f=p.body;
  AC_CHECK(f.maxHp==70 && f.tune.damage==1.2f && f.tune.gunDamage[0]==1.35f);
  AC_CHECK(f.tune.gunDamage[1]==.88f && f.tune.gunDamage[2]==1 && f.tune.interval[1]==.8f);
  AC_CHECK(f.tune.knockback==.5f && f.tune.dispersion[2]==.6f);
  p.mods=42;r.begin();
  AC_CHECK(f.ammo[0]==20 && f.tune.reloadTime[0]>1 && f.ammo[1]==25);
  AC_CHECK(f.tune.dispersion[1]==.25f && f.tune.knockback==2);
  p.mods=63;r.begin();
  AC_CHECK(f.tune.quickDraw && f.ammo[0]==10 && f.ammo[1]==50 && f.ammo[2]==5);
  AC_CHECK(f.tune.reloadTime[1]>1 && f.tune.reloadTime[2]<.7f);
}

AC_TEST(remix_contract_risks_reward_wins_never_early_exit) {
  auto r = prepared(2);
  auto& p = r.players[0];
  auto& f=p.body;
  p.contract=2; r.begin();
  AC_CHECK(f.reserve[0]==-1 && f.reserve[1]==90 && f.reserve[2]==21);
  p.contract=3; r.begin(); AC_CHECK_EQ(f.tune.dashCooldown,150);
  p.contract=4; r.begin(); AC_CHECK(f.tune.speed==.85f);
  p.contract=5; r.begin(); r.useTool(0); AC_CHECK_EQ(p.toolLock,27*kHz);
  p.contract=6; r.begin(); AC_CHECK(f.tune.reload==1.5f);
  r.finish(Result::Defeat);
  AC_CHECK_EQ(p.bonus,0);
  r.begin(); r.fight(); r.complete();
  AC_CHECK(p.bonus==350 && r.score==350 && !r.players[1].bonus);
}

AC_TEST(remix_contract_costs_follow_each_hero_including_melee_only_loadouts) {
  auto r=prepared();
  auto& p=r.players[0];
  auto& f=p.body;
  constexpr int health[]={100,135,100,80};
  for(int hero=0;hero<4;++hero) {
    p.role=hero;
    p.contract=1; r.begin();
    AC_CHECK(f.maxHp==health[hero]-30 && f.hp==f.maxHp && f.tune.damage==1.2f);
    r.apply(0,3); p.discover(3);
    AC_CHECK(f.maxHp==health[hero]+8 && f.hp==f.maxHp);
    p.contract=2; r.begin();
    AC_CHECK(f.reserve[0]==-1);
    if(hero==2) {
      AC_CHECK(f.meleeHeal==2 && f.reserve[1]==-1 && f.reserve[2]==-1);
      p.mods=3<<2; r.begin(); r.fight();
      f.hp=50; r.herd={dummy(1,f.at+Vec{0,2},1)};
      AC_CHECK(f.meleeHeal==4 && shot(r)==1 && f.hp==54);
      p.mods=0;
    } else {
      AC_CHECK(f.reserve[1]==f.baseReserve(1)/2 && f.reserve[2]==f.baseReserve(2)/2);
    }
    p.contract=6; r.begin();
    AC_CHECK(f.tune.reload==1.5f && f.tune.interval[0]==1);
    for(int slot:{1,2}) AC_CHECK(f.tune.interval[slot]==(hero==2?1.15f:1.f));
    if(hero==2) {
      r.apply(0,4);
      AC_CHECK(f.tune.interval[1]==1.15f*.83f && f.tune.interval[2]==1.15f*.83f);
    }
    p.contract=0; r.begin();
    AC_CHECK(f.maxHp==health[hero] && f.meleeHeal==5 && f.tune.interval[1]==1.f);
  }
}

AC_TEST(remix_supply_card_rewards_nearby_melee_and_ranged_recipients_once) {
  auto r=prepared(4);
  for(int i:{0,2,3}) r.players[i].role=2;
  r.begin(); r.fight();
  auto& caster=r.players[0].body;
  auto& rifle=r.players[1].body;
  auto& near=r.players[2].body;
  auto& far=r.players[3].body;
  caster.at={}; rifle.at={2,0}; near.at={7,0}; far.at={8,0};
  near.shield=95;
  r.apply(0,21);
  r.action(0,{1,0,r.epoch,Op::Tool});
  r.action(0,{2,0,r.epoch,Op::Tool});
  AC_CHECK(caster.shield==12 && near.shield==100 && !far.shield);
  AC_CHECK(rifle.reserve[1]==210 && rifle.reserve[2]==48 && !rifle.shield);
  AC_CHECK(caster.reserve[0]==-1 && caster.reserve[1]==-1 && caster.reserve[2]==-1);
}

AC_TEST(remix_three_tools_respect_radius_and_six_distinct_relics) {
  auto r=prepared(3);
  auto& p=r.players[0];
  auto& near=r.players[1].body;
  auto& far=r.players[2].body;
  near.hp=far.hp=31; near.at={2,1}; far.at={9,0};
  for(int i=0;i<6;++i) { r.goal=Goal::Captain; r.rewardStage(); }
  AC_CHECK(p.relics==63 && p.body.tune.chain==1 && p.body.tune.heal==2);
  AC_CHECK(p.body.tune.speed>1.1f && p.body.tune.critical>2 && p.body.maxHp==118);
  r.apply(0,21); const int ammo=near.reserve[1];const int life=near.hp;
  r.action(0,{1,0,r.epoch,Op::Tool});
  r.action(0,{2,0,r.epoch,Op::Tool});
  AC_CHECK(near.hp==life+38 && far.hp==life && near.reserve[1]==ammo+30 && p.toolLock==675);
  r.herd={dummy(1,{3,1}),dummy(2,{11,1}),dummy(3,{2,3})};
  r.herd[2].breed=Breed::Boss;
  p.tool=1; p.toolLock=0;r.action(0,{3,0,r.epoch,Op::Tool});
  AC_CHECK(r.herd[0].hp==355 && r.herd[0].freeze==250 && !r.herd[1].freeze && !r.herd[2].freeze);
  p.tool=2;p.toolLock=0;r.action(0,{4,0,r.epoch,Op::Tool});
  AC_CHECK(near.shield==28 && far.shield==0 && near.reserve[1]==ammo+150);
}

AC_TEST(remix_all_elite_effects_and_historical_eye_height) {
  auto r=prepared();
  r.mode=Mode::Endless;
  for(int id=1;id<=6;++id) {
    r.wave=id*3; r.spawn(Breed::Wool,{0,5});
    AC_CHECK(r.herd.back().elite==id);
  }
  auto& f=r.players[0].body;
  AC_CHECK(r.herd[0].speed>r.herd[1].speed);
  r.impact(0,r.herd[2],20);
  AC_CHECK_EQ(r.herd[2].hp,r.herd[2].maxHp-10);
  r.eliteStep(r.herd[3],0); AC_CHECK(f.force.z>0);
  r.now=150-r.herd[4].id; r.eliteStep(r.herd[4],0);
  AC_CHECK_EQ(r.herd[2].hp,r.herd[2].maxHp);
  r.now=200-r.herd[5].id; r.eliteStep(r.herd[5],0);
  AC_CHECK(r.hazards.size()==1 && r.hazards.back().kind==6);
  ++r.now; r.herd[1].hp=0; r.elapsed=2; r.enemies();
  AC_CHECK(r.hazards.size()==2 && r.hazards.back().kind==7);
  f.history.record(231,{0,0},1.25f);
  AC_CHECK(f.history.past(235,231,{}).height==1.25f);
}

AC_TEST(remix_ammo_team_drops_are_personal_and_each_station_counts_45_seconds) {
  auto r=prepared(2);
  for (int i=0;i<4;++i) r.dropAmmo(dummy(i,{}));
  AC_CHECK(r.packs.empty());
  auto elite=dummy(6,{}); elite.elite=2; r.dropAmmo(elite);
  r.dropAmmo(dummy(7,{}));
  AC_CHECK(r.packs.size()==2 && r.packs.front().large && !r.packs.back().large);
  auto& p=r.players[0]; auto& mate=r.players[1];
  mate.body.at={};
  r.supplies(0); r.supplies(0);
  AC_CHECK(p.body.reserve[1]==240 && p.body.reserve[2]==54 && mate.body.reserve[1]==180);
  r.supplies(1);
  AC_CHECK(mate.body.reserve[1]==240 && r.packs[0].collected==3 && r.packs[1].collected==3);
  for (const auto& m:kMaps) for(auto station:m.stations)
    AC_CHECK((Arena{m.limit,m.boxes}).free(station,.8f));
  p.body.at=mate.body.at=r.layout().stations[0];
  p.input.controls.held=mate.input.controls.held=Use;
  r.supplies(0);
  AC_CHECK(p.body.reserve[1]==330 && !p.stationLock[1] && !mate.stationLock[0]);
  r.supplies(1);
  AC_CHECK(mate.body.reserve[1]==330);
  for (int i=1;i<45*kHz;++i) r.supplies(0);
  AC_CHECK(p.body.reserve[1]==330 && p.stationLock[0]==1);
  r.supplies(0);
  AC_CHECK(p.body.reserve[1]==420 && p.stationLock[0]==45*kHz);
  r.load();
  AC_CHECK(!p.stationLock[0] && r.packs.empty());
}

AC_TEST(remix_third_weak_kill_returns_half_a_primary_magazine_without_touching_pistol) {
  auto r=prepared();
  auto& p=r.players[0]; auto& f=p.body;
  AC_CHECK(f.gun==1 && kWeapons[1].damage==30 && kWeapons[0].damage==20);
  AC_CHECK(kWeapons[2].damage==18 && kWeapons[2].pellets==9);
  f.gun=0;
  for (int i=0;i<3;++i) {
    r.herd={dummy(i+1,{0,9},17)};
    for (int tick=0; tick<kHz/2; ++tick) f.step(++r.now, {}, {}, {});
    f.press({1,0,r.epoch,Op::Fire,0,0,-2});
    r.playerStep(0);
    AC_CHECK_EQ(f.reserve[1],i==2?195:180);
  }
  AC_CHECK(f.reserve[0]==-1 && f.reserve[2]==42 && f.kills==3 && p.weakKills==3);
}
