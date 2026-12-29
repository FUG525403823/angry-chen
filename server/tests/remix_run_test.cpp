#include "tiny_test.hpp"
#include "remix/service.hpp"

using namespace ac::remix;
namespace {
void pickOpening(Run& r) {
  for(int slot=0;slot<4;++slot) if(r.players[slot].present)
    r.action(slot,{1,0,r.epoch,Op::Pick,slot});
  r.step();
}
Run team(int count) {
  Run r;
  for (int i = 0; i < count; ++i) {
    r.add("Chen");
    r.players[i].ready = true;
  }
  r.step();
  for (auto& p : r.players) p.loaded = true;
  r.step();
  if(r.phase==Phase::Opening) pickOpening(r);
  return r;
}
void hold(Run& r, int slot, int held, int ticks) {
  while (ticks-- > 0) {
    auto& q = r.players[slot].input;
    q.sample({r.now + 1, r.now, 0, 0, 0, 0, held}, r.now);
    for (auto& p : r.players) p.heard = r.now;
    r.step();
  }
}
}  // namespace

AC_TEST(remix_room_configuration_is_atomic_authorized_and_invalidates_old_ready) {
  Run r;
  r.add("A");
  r.add("B");
  const auto before = r.epoch;
  const int selection = (static_cast<int>(Mode::Hold) << 5) | (4 << 2) | 3;
  r.action(1,{1,0,before,Op::Ready,1});
  r.action(1,{2,0,before,Op::Configure,selection});
  for (int bad : {-1, 4, 36, 88, 223, 224, 255, 256})
    r.action(0,{3,0,before,Op::Configure,bad});
  r.action(0,{4,0,before,Op::Configure,1});
  AC_CHECK(r.mode==Mode::Ranch && r.map==0 && r.difficulty==1 && r.epoch==before && r.players[1].ready);
  r.action(0,{5,0,before,Op::Ready,1});
  r.action(0,{6,0,before,Op::Configure,selection});
  AC_CHECK_EQ(r.epoch,before);
  r.action(0,{7,0,before,Op::Ready,0});
  r.action(0,{8,0,before,Op::Configure,selection});
  AC_CHECK(r.mode==Mode::Hold && r.map==4 && r.difficulty==3 && r.epoch==before+1);
  r.action(0,{9,0,before,Op::Ready,1});
  r.action(1,{10,0,before,Op::Ready,1});
  r.step();
  AC_CHECK(r.phase==Phase::Lobby && !r.players[0].ready && !r.players[1].ready);
  r.remove(0);
  r.action(1,{11,0,r.epoch,Op::Configure,selection - 1});
  AC_CHECK_EQ(r.difficulty,2);
  AC_CHECK_EQ(r.add("C"),0);
  AC_CHECK_EQ(r.host,1);
  for(int i=0;i<2;++i) r.action(i,{12,0,r.epoch,Op::Ready,1});
  r.step();
  r.action(1,{13,0,r.epoch,Op::Configure,1});
  AC_CHECK(r.phase==Phase::Loading && r.goal==Goal::Hold && r.map==4 && r.difficulty==2);
}

AC_TEST(remix_all_room_selections_launch_the_requested_mode_map_and_difficulty) {
  int valid=0;
  for (int packed=0; packed<=255; ++packed) {
    Run r;
    r.add("A");
    r.add("B");
    const auto next=static_cast<Mode>(packed>>5);
    const int map=(packed>>2)&7;
    const int level=packed&3;
    r.action(0,{1,0,r.epoch,Op::Configure,packed});
    if (next>Mode::Endless || map>=6 || (next<=Mode::Tour && map)) {
      AC_CHECK(r.mode==Mode::Ranch && r.map==0 && r.difficulty==1 && r.epoch==1);
      continue;
    }
    ++valid;
    for(int i=0;i<2;++i) r.action(i,{2,0,r.epoch,Op::Ready,1});
    r.step();
    if (next==Mode::Tour) {
      AC_CHECK(r.phase==Phase::Vote);
      for(int i=0;i<2;++i) r.action(i,{3,0,r.epoch,Op::Vote,1});
      r.step();
    }
    AC_CHECK(r.phase==Phase::Loading && r.map==(next==Mode::Tour ? 3 : map));
    for(int i=0;i<2;++i) r.action(i,{4,0,r.epoch,Op::Loaded});
    r.step();
    if(r.phase==Phase::Opening) pickOpening(r);
    AC_CHECK(r.phase==Phase::Fight && r.team==2 && r.mode==next && r.difficulty==level);
  }
  AC_CHECK_EQ(valid,128);
}

AC_TEST(remix_mixed_replay_votes_keep_the_room_and_clear_only_match_state) {
  auto r=team(2);
  auto& p=r.players[1];
  p.mods=37;
  p.input.ack=45;
  p.body.shots=14;
  p.cards=123;
  p.bonus=350;
  r.score=1000;
  r.wave=10; r.incident=1; r.route=5; r.defeated[0]=4; r.stage=4; r.played=100;
  r.hazards.resize(2);
  r.spawn(Breed::Wool,{1,4});
  r.event(Fx::Shot,0,{1,2});
  r.finish(Result::Victory);
  const auto result=r.epoch;
  r.action(1,{1,0,result,Op::Again,2});
  r.step();
  AC_CHECK(p.backToLobby && p.ready && r.phase==Phase::Result && r.score==1000);
  r.action(1,{2,0,result,Op::Again,0});
  AC_CHECK(!p.backToLobby && !p.ready);
  r.action(1,{3,0,result,Op::Again,2});
  r.action(0,{4,0,result,Op::Again,1});
  r.step();
  AC_CHECK(r.phase==Phase::Lobby && r.result==Result::None && !p.ready && !p.backToLobby);
  AC_CHECK(r.runId==1 && r.instance==1 && r.people()==2 && r.host==0);
  AC_CHECK(r.score==0 && r.wave==1 && !r.incident && !r.defeated[0] && !r.played && !r.route);
  AC_CHECK(r.herd.empty() && r.events.empty() && r.hazards.empty());
  AC_CHECK(!p.body.shots && !p.cards && !p.bonus && p.mods==37 && p.input.ack==45 && p.online);
  r.action(0,{5,0,result,Op::Again,1});
  r.action(1,{6,0,result,Op::Ready,1});
  AC_CHECK(!p.ready && !r.players[0].ready);
  AC_CHECK_EQ(r.add("New"),2);
  r.action(0,{7,0,r.epoch,Op::Configure,(6<<5)|(5<<2)|2});
  for(int i=0;i<3;++i) r.action(i,{8,0,r.epoch,Op::Ready,1});
  r.step();
  AC_CHECK(r.phase==Phase::Loading && r.mode==Mode::Endless && r.team==3 && r.map==5);
  AC_CHECK(r.instance==2 && r.runId==2 && !p.ready && p.mods==37 && p.input.ack==45);
}

AC_TEST(remix_departure_and_late_ready_cannot_start_an_empty_party) {
  Run r;
  r.add("A");
  r.add("B");
  r.action(1,{1,0,r.epoch,Op::Ready,1});
  r.remove(0);
  r.action(1,{2,0,r.epoch,Op::Ready,1});
  r.step();
  AC_CHECK(r.phase==Phase::Lobby && r.host==1 && !r.players[1].ready);
  r.action(1,{3,0,r.epoch,Op::Configure,(6<<5)|1});
  AC_CHECK(r.mode==Mode::Endless && r.difficulty==1);
  r.add("C");
  r.action(0,{4,0,r.epoch,Op::Ready,1});
  r.step();
  AC_CHECK(r.phase==Phase::Lobby && !r.players[1].ready);
}

AC_TEST(remix_room_waits_for_every_load_and_ignores_old_edges) {
  Run r;
  for (int i = 0; i < 4; ++i) {
    AC_CHECK_EQ(r.add("Chen"), i);
    r.players[i].ready = true;
  }
  AC_CHECK_EQ(r.add("fifth"), -1);
  r.step();
  AC_CHECK(r.phase == Phase::Loading);
  for (int i = 0; i < 3; ++i) r.action(i, {1,0,r.epoch,Op::Loaded});
  r.step();
  AC_CHECK(r.phase == Phase::Loading);
  r.action(3, {1,0,r.epoch,Op::Loaded});
  r.step();
  if(r.phase==Phase::Opening) pickOpening(r);
  AC_CHECK(r.phase == Phase::Fight);
  r.action(2, {2,0,r.epoch - 1,Op::Fire});
  AC_CHECK(r.players[2].body.clicks.empty());
  r.remove(0);
  AC_CHECK_EQ(r.host,1);
}

AC_TEST(remix_draft_distinct_cards_stale_choice_cannot_modify_next_fight) {
  Run r = team(2);
  r.spawned = r.quota;
  r.step();
  AC_CHECK(r.phase == Phase::Draft);
  auto old = r.epoch;
  for (int i = 0; i < 2; ++i) {
    const auto cards = r.players[i].offer;
    AC_CHECK(cards[0] != cards[1] && cards[1] != cards[2] && cards[0] != cards[2]);
    r.action(i, {1,0,r.epoch,Op::Pick,i});
    r.action(i, {2,0,r.epoch,Op::Pick,2});
    AC_CHECK_EQ(r.players[i].choice, i);
  }
  r.step();
  AC_CHECK(r.phase == Phase::Loading && r.stage == 1 && r.instance == 2);
  for (int i = 0; i < 2; ++i) {
    auto& p = r.players[i];
    AC_CHECK_EQ(p.cards,1u << p.offer[i]);
    r.action(i,{3,0,old,Op::Pick,2});
    AC_CHECK_EQ(p.choice,-1);
    p.loaded = true;
  }
  r.step();
  AC_CHECK(r.goal == Goal::Captain && r.bossHp > 0);
  r.herd[0].hp /= 2;
  r.step();
  AC_CHECK(!r.escorts && r.herd[0].shielded);
  auto& shield = r.herd[0].barrier;
  shield.half(0);
  r.step();
  AC_CHECK(shield.hp == shield.maximum / 2);
  shield.half(1);
  r.step();
  AC_CHECK(!r.herd[0].shielded && r.players[1].body.shield == 15);
  AC_CHECK(r.players[0].breaks == 1 && r.players[1].breaks == 1 && r.herd[0].exposed == 150);
}

AC_TEST(remix_revive_requires_three_seconds_solo_has_one_save) {
  auto r = team(1);
  r.players[0].body.hp = 0;
  hold(r,0,Use,149);
  AC_CHECK_EQ(r.players[0].body.hp,0);
  hold(r,0,Use,1);
  AC_CHECK_EQ(r.players[0].body.hp,50);
  AC_CHECK(!r.players[0].selfSave);
  r.players[0].body.hp = 0;
  r.step();
  AC_CHECK(r.phase == Phase::Result && r.result == Result::Defeat);
  auto pair = team(2);
  pair.players[1].body.hp = 0;
  hold(pair,0,Use,150);
  AC_CHECK(pair.players[1].body.hp > 0 && pair.players[0].rescues == 1);
}

AC_TEST(remix_defeat_waits_for_unanimous_restart_and_expiry_releases_seat) {
  auto r = team(2);
  r.players[0].body.hp = r.players[1].body.hp = 0;
  r.step();
  r.action(0,{1,0,r.epoch,Op::Again,1});
  hold(r,0,0,160);
  AC_CHECK(r.phase == Phase::Result && r.runId == 1);
  r.action(1,{1,0,r.epoch,Op::Again,1});
  r.step();
  AC_CHECK(r.phase == Phase::Loading && r.runId == 2);
  r.now = r.players[1].heard + 30*kHz - 2;
  r.players[0].heard = r.now;
  r.step();
  AC_CHECK(r.players[1].present && !r.players[1].online);
  r.step();
  AC_CHECK(!r.players[1].present);
}

AC_TEST(remix_maximum_datagrams_fit_and_charge_stuns_on_cover) {
  Run r = team(4);
  for (auto& p : r.players) p.name = "123456789012345678901234";
  for(int i=0;i<kMaxHerd;++i) r.spawn(Breed::Tank,{0,4});
  for(int i=0;i<80;++i) {
    r.event(Fx::Shot, 1, {0,5}, {0,10}, 2);
    r.events.back().pattern.count = 8;
  }
  r.hazards.resize(28);
  r.packs.resize(kMaxPacks);
  AC_CHECK(statePacket(r,5,0).bytes.size()+40 <= kMaxDatagram);
  AC_CHECK_EQ(herdPages(r),2);
  for(int page=0;page<2;++page) AC_CHECK(herdPacket(r,5,page).bytes.size()+40 <= kMaxDatagram);
  const auto effects = eventPacket(r,5);
  AC_CHECK(effects.bytes.size() + 40 <= kMaxDatagram && effects.bytes.size() > 1000);
  auto& ram = r.herd[0];
  ram.at = {-11,-11.4f}; ram.state = Intent::Rush; ram.heading = {0,1};
  r.attack(ram,0);
  AC_CHECK(ram.state == Intent::Dizzy);
}

AC_TEST(remix_routes_around_cover_without_walking_through_it) {
  auto r = team(1);
  r.players[0].body.at = {-11,-15};
  r.spawn(Breed::Wool,{-11,-3});
  auto& s = r.herd[0];
  for (int i=0; i<540; ++i) {
    ++r.now;
    r.attack(s,0);
    AC_CHECK(r.arena().free(s.at,s.radius));
  }
  AC_CHECK((r.players[0].body.at-s.at).len() < 2.f);
}

AC_TEST(remix_two_players_wait_for_the_new_map_after_captain) {
  auto r = team(2);
  r.mode = Mode::Tour;
  r.stage = 1;
  r.load();
  const auto before = r.instance;
  r.complete();
  r.players[0].choice = 0;
  r.players[1].choice = 1;
  r.step();
  AC_CHECK(r.phase == Phase::Vote);
  r.players[0].vote=0; r.players[1].vote=1;
  r.step();
  AC_CHECK(r.phase == Phase::Loading && r.goal == Goal::Hold);
  AC_CHECK_EQ(r.instance, before + 1);
  AC_CHECK_EQ(r.map, 1);
  r.action(0,{1,0,r.epoch,Op::Loaded});
  r.action(1,{1,0,r.epoch-1,Op::Loaded});
  r.step();
  AC_CHECK(r.phase == Phase::Loading);
  r.action(1,{2,0,r.epoch,Op::Loaded});
  r.step();
  if(r.phase==Phase::Opening) pickOpening(r);
  AC_CHECK(r.phase == Phase::Fight && r.timer == 185*kHz && r.required == 117*kHz);
  AC_CHECK(r.players[1].cards);
}

AC_TEST(remix_hold_requires_presence_and_intruders_break_the_post) {
  auto r = team(1);
  r.mode = Mode::Hold;
  r.map = 1;
  r.load(); r.fight();
  r.hold();
  AC_CHECK_EQ(r.progress,0);
  r.players[0].body.at = r.objective;
  r.hold();
  AC_CHECK_EQ(r.progress,1);
  for (int i=0;i<2;++i) r.spawn(Breed::Wool,r.objective);
  r.integrity = 1;
  r.hold();
  AC_CHECK(r.result == Result::Lost);
  r.begin(); r.fight();
  r.players[0].body.at = r.objective;
  r.progress = r.required - 1;
  r.hold();
  AC_CHECK(r.result == Result::Victory);
}

AC_TEST(remix_carousel_and_train_push_both_factions) {
  auto r = team(1);
  r.map = 1;
  auto& p = r.players[0].body;
  p.immune = 0; p.at = {5,4};
  r.spawn(Breed::Ram, {5,-4});
  r.elapsed = 0;
  r.carnival();
  AC_CHECK(p.hp < 100 && p.force.x > 0);
  AC_CHECK(r.herd[0].impulse.x < 0);
  p.immune = 0; p.at = {27-r.layout().limit-5,-10}; r.elapsed = 100;
  r.carnival();
  AC_CHECK(p.force.x > 15);
}

AC_TEST(remix_escort_needs_proximity_stops_for_sheep_and_reaches_route_end) {
  Run r = team(1);
  r.mode = Mode::Escort;
  r.map = 2;
  r.load(); r.fight();
  auto& p = r.players[0].body;
  p.at = {0,17};
  r.escort();
  AC_CHECK_EQ(r.progress,0);
  p.at = r.objective;
  r.spawn(Breed::Wool,r.objective);
  r.escort();
  AC_CHECK(r.contested && r.integrity == 97 && r.progress == 0);
  r.herd.clear();
  for (int tick=0;tick<r.required;++tick) { p.at = r.objective; r.escort(); }
  AC_CHECK(r.result == Result::Victory);
  AC_CHECK((r.objective-r.layout().route.back()).len() < .01f);
}

AC_TEST(remix_tide_warns_and_vents_suppress_damage_for_everyone) {
  Run r = team(2);
  r.map = 2;
  auto& p = r.players[1].body;
  p.at = {0,8}; p.immune = 0;
  r.elapsed = 525;
  r.volcano();
  AC_CHECK_EQ(p.hp,100);
  r.elapsed = 595;
  r.volcano();
  AC_CHECK_EQ(p.hp,91);
  p.immune = 0;
  r.players[0].body.at = r.layout().nodes[1];
  r.players[0].input.controls.held = Use;
  r.volcano();
  AC_CHECK(r.cooling > 0 && p.hp == 91);
  r.elapsed += 35;
  r.volcano();
  AC_CHECK_EQ(p.hp,91);
}
AC_TEST(remix_all_cart_segments_clear_static_cover) {
  for (const auto& m : kMaps) {
    Arena a{m.limit,m.solids};
    for(int dx:{-3,-1,0,1,3})
      for(float dz:{0.f,-2.5f}) AC_CHECK(a.free(m.start+Vec{static_cast<float>(dx),dz},kPlayerRadius));
    float bossRadius=kBossShapes[static_cast<std::size_t>(&m-kMaps.data())].radius;
    AC_CHECK(a.free(m.bossStart,bossRadius));
    for(auto target:m.nodes) AC_CHECK(a.free(target,.45f));
    // Verify actual graph waypoints, not only the two endpoints.
    for(float clearance:{kRamRadius,bossRadius}) {
      Paths paths; paths.build(a,clearance);
      for(auto target:m.nodes) {
        auto from=m.bossStart;
        for(int n=0;n<32 && (target-from).len()>.01f;++n) {
          const auto next=paths.next(from,target);
          const auto delta=next-from;
          AC_CHECK(a.trace(from,delta.unit(),delta.len(),.1f,0,clearance)>=delta.len()-.01f);
          from=next;
        }
        AC_CHECK((target-from).len()<.01f);
      }
    }
    for (int i=0; i<4; ++i) for(int step=0;step<=80;++step) {
      Vec pos = m.route[i]+(m.route[i+1]-m.route[i])*(static_cast<float>(step)/80.f);
      AC_CHECK(a.free(pos,kCartRadius+kCartOffset));
    }
  }
}

AC_TEST(remix_recovery_interrupted_loot_shared_once_and_waits_for_everyone) {
  Run r = team(2);
  r.mode = Mode::Evac; r.map = 2;
  r.load(); r.fight();
  for (auto& p : r.players) {
    p.body.at = r.layout().nodes[1]; p.input.controls.held = Use;
  }
  for (int i=0; i<49; ++i) r.evacuate();
  AC_CHECK_EQ(r.picked,0);
  for (auto& p : r.players) p.input.controls.held = 0;
  r.evacuate();
  for (auto& p : r.players) AC_CHECK_EQ(p.channel,0);
  for (int j=1;j<=4;++j) {
    for (auto& p : r.players) {
      p.body.at = r.layout().nodes[j]; p.input.controls.held = Use;
    }
    for (int i=0; i<50; ++i) r.evacuate();
    AC_CHECK_EQ(r.carried,j);
  }
  AC_CHECK_EQ(r.picked,15);
  r.players[0].body.at = r.objective;
  r.evacuate();
  AC_CHECK(r.contested && r.progress==0);
  r.players[1].body.at = r.objective;
  for (int i=0; i<r.required; ++i) r.evacuate();
  AC_CHECK(r.phase==Phase::Result && r.result==Result::Victory);
}

AC_TEST(remix_tour_six_objectives_five_personal_upgrades_and_only_one_final_result) {
  for (int size=1;size<=4;++size) {
    Run r;
    r.mode = Mode::Tour;
    for(int i=0;i<size;i++) r.add("Chen");
    r.begin();
    for (int stage=0;stage<6;++stage) {
      if (stage%2==0) {
        AC_CHECK(r.phase==Phase::Vote);
        for (auto& p:r.players) p.vote=0;
        r.step();
      }
      AC_CHECK(r.phase==Phase::Loading);
      for (auto& p:r.players) p.loaded=true;
      r.step();
      if(r.phase==Phase::Opening) pickOpening(r);
      AC_CHECK_EQ(static_cast<int>(r.goal),stage);
      AC_CHECK_EQ(r.map,stage/2);
      AC_CHECK_EQ(r.stage,stage);
      AC_CHECK(r.phase==Phase::Fight);
      if (stage==5) AC_CHECK(r.bossMax>=10000);
      r.complete();
      if(stage==5) break;
      AC_CHECK(r.phase==Phase::Draft);
      for (int i=0;i<size;++i) {
        auto& p=r.players[i];
        for(int card:p.offer) AC_CHECK((p.cards&(1u<<card))==0);
        r.action(i,{1,r.now,r.epoch,Op::Pick,(stage+i)%3});
      }
      r.step();
    }
    AC_CHECK(r.phase==Phase::Result && r.result==Result::Victory);
    for (int i=0;i<size;++i) {
      int n=0;
      for(int j=0;j<kCards;++j) if(r.players[i].cards&(1u<<j)) ++n;
      AC_CHECK_EQ(n,5);
    }
  }
}

AC_TEST(remix_market_opposite_carts_and_frozen_tiles) {
  auto r = team(1); r.map=3;
  auto& p = r.players[0].body;
  p.immune = 0; p.at = {-5,0}; r.elapsed = static_cast<int>((r.layout().limit+5)/kCartSpeed);
  r.market();
  AC_CHECK(p.hp==90 && p.force.z<0);
  p.immune = 0; p.at = {5,0}; r.elapsed += kCartPeriod-kCartOffsetTicks;
  r.market();
  AC_CHECK(p.hp==80 && p.force.z>=0);
  p.at = {-11,-10}; p.force = {};
  r.players[0].input.controls.z = 1;
  r.playerStep(0);
  AC_CHECK(p.force.z>0 && r.frozen(p.at));
  AC_CHECK(!r.frozen({0,0}) && r.frozen({32,5}));
  r.spawn(Breed::Wool, {14,10});
  r.market();
  AC_CHECK(r.herd[0].slow>0);
}

AC_TEST(remix_pinball_chain_times_out_and_bumpers_have_a_cooldown) {
  auto r=team(1); r.map=4;
  auto& p=r.players[0].body;
  p.at={-10,-8};
  r.spawn(Breed::Wool,{10,-8});
  r.spawn(Breed::Wool,{-11,9});
  r.pinball();
  AC_CHECK(r.combo==2 && r.score==150 && p.force.z<0);
  AC_CHECK(r.herd[0].hp<86);
  r.pinball();
  AC_CHECK_EQ(r.score,150);
  r.herd.clear();
  for (int i=0;i<150;++i) r.pinball();
  AC_CHECK_EQ(r.combo,0);
  p.at={-12,-15};r.players[0].bounce=0;
  r.pinball();
  AC_CHECK(p.force.z>0);
}

AC_TEST(remix_tour_all_eight_routes_and_ties_follow_public_order) {
  for(int mask=0;mask<8;++mask) {
    Run r;
    r.mode=Mode::Tour;
    r.add("Chen");r.add("Chan");
    r.begin();
    for (int stage=0;stage<6;++stage) {
      int act=stage/2;
      int choice=(mask>>act)&1;
      if(stage%2==0) {
        AC_CHECK(r.phase==Phase::Vote && r.timer==750);
        r.action(0,{1,0,r.epoch-1,Op::Vote,choice});
        AC_CHECK_EQ(r.players[0].vote,-1);
        r.action(0,{1,0,r.epoch,Op::Vote,choice});
        r.action(1,{1,0,r.epoch,Op::Vote,1});
        r.step();
      }
      AC_CHECK(r.phase==Phase::Loading);
      AC_CHECK_EQ(r.map,act+choice*3);
      r.fight();
      r.complete();
      if(stage<5) {
        r.players[0].choice=r.players[1].choice=1;
        r.step();
      }
    }
    AC_CHECK_EQ(r.route,mask);
    AC_CHECK(r.result==Result::Victory);
    r.begin();r.timer=1;r.step();
    AC_CHECK(r.phase==Phase::Loading && r.map==0 && r.route==0);
  }
}

AC_TEST(remix_station_low_gravity_lands_and_airlock_flips_sides) {
  auto r=team(1);r.map=5;
  auto& f=r.players[0].body;
  r.action(0,{1,0,r.epoch,Op::Dash});
  for(int i=0;i<24;++i) r.playerStep(0);
  AC_CHECK(f.height>1.3f);
  for(int i=0;i<24;++i) r.playerStep(0);
  AC_CHECK_EQ(f.height,0.f);
  f.at={r.layout().limit-11,0};f.force={};
  r.elapsed=410;r.station();
  AC_CHECK(f.force.x>0);
  f.at={11-r.layout().limit,0};f.force={};
  r.elapsed=1010;r.station();
  AC_CHECK(f.force.x<0);
}

AC_TEST(remix_market_shelf_endpoints_inside_graph_clearance_still_detour) {
  auto r=team(1);
  r.mode=Mode::Cull; r.map=3; r.load(); r.fight();
  auto& p=r.players[0].body;
  p.at={8.16f,-1};
  r.spawn(Breed::Wool,{19.04f,-1});
  auto& s=r.herd[0];
  auto first=r.paths[0].next(s.at,p.at);
  AC_CHECK(std::abs(first.z)>5.f);
  for (int i=0;i<650;++i) {
    ++r.now;
    r.attack(s,0);
    AC_CHECK(r.arena().free(s.at,s.radius));
  }
  AC_CHECK((p.at-s.at).len()<2.f);
}

AC_TEST(remix_endless_three_five_ten_and_strict_majority) {
  auto r=team(4);
  r.mode=Mode::Endless;
  r.wave=3;r.load();r.fight();
  r.spawn(Breed::Wool,{0,2});
  AC_CHECK(r.herd[0].elite>0);
  r.wave=5;r.load();r.fight();
  AC_CHECK(r.bossRound() && r.herd[0].boss() && !r.incident);
  r.wave=10;r.load();r.fight();
  AC_CHECK(r.bossRound() && r.incident==1);
  r.elapsed=1;r.endless();
  AC_CHECK_EQ(r.hazards.size(),4u);
  for (int i=0;i<2;++i) r.action(i,{1,0,r.epoch,Op::Extract,1});
  AC_CHECK(r.phase==Phase::Fight);
  r.action(1,{2,0,r.epoch,Op::Extract,0});
  r.action(2,{1,0,r.epoch,Op::Extract,1});
  AC_CHECK(r.phase==Phase::Fight);
  r.action(3,{1,0,r.epoch,Op::Extract,1});
  AC_CHECK(r.result==Result::Evacuated);
  r.load();r.fight();
  AC_CHECK(!r.evacuating());
  for(const auto& p:r.players) AC_CHECK(!p.wantsOut);
}

AC_TEST(remix_difficulty_increases_pressure_without_changing_loadout) {
  int hp=0, damage=0; float speed=0;
  for(int i=0;i<4;++i) {
    Run r=team(1);
    r.difficulty=i;r.spawn(Breed::Ram,{0,7});
    auto& p=r.players[0].body;
    p.immune=0;r.wound(0,20,{});
    AC_CHECK(p.maxHp==100 && p.ammo[1]==kWeapons[1].clip);
    AC_CHECK(r.herd[0].hp>hp && r.herd[0].speed>speed && 100-p.hp>damage);
    hp=r.herd[0].hp;speed=r.herd[0].speed;damage=100-p.hp;
  }
}

AC_TEST(remix_tour_splits_defense_and_never_awards_an_empty_zone) {
  for (int map : {1,4}) {
    auto r=team(1);
    r.mode=Mode::Tour; r.stage=2; r.route=map==4?2:0;
    r.load(); r.fight();
    AC_CHECK_EQ(r.map,map);
    for(int sector=0;sector<3;sector++) {
      AC_CHECK_EQ(r.sector,sector);
      AC_CHECK(r.arena().free(r.objective,.38f));
      r.progress=(sector+1)*r.required/3-1;
      const int before=r.progress;
      r.players[0].body.at={0,-19};
      r.hold();
      AC_CHECK_EQ(r.progress,before);
      r.players[0].body.at=r.objective;
      r.hold();
    }
    AC_CHECK(r.phase==Phase::Draft);
  }
}

AC_TEST(remix_convoy_turns_around_once_with_cargo_then_requires_team_extraction) {
  auto r=team(2);
  r.mode=Mode::Tour;
  r.stage=3;
  r.load(); r.fight();
  r.progress=r.required/2-1;
  r.objective=r.layout().route.back();
  r.players[0].body.at=r.objective;
  r.escort();
  AC_CHECK_EQ(r.sector,1);
  AC_CHECK_EQ(r.herd.size(),4u);
  r.escort();
  AC_CHECK_EQ(r.herd.size(),4u);
  r.progress=r.required-1;
  r.objective=r.layout().route.front();
  r.players[0].body.at=r.objective;
  r.escort();
  AC_CHECK((r.objective-r.layout().route.front()).len()<.001f);
  AC_CHECK(r.phase==Phase::Draft);
  r.stage=4;
  r.load();r.fight();
  r.picked=7; r.carried=3;
  auto& p=r.players[0];
  p.body.at=r.layout().nodes[4];
  p.input.controls.held=Use;
  for(int t=0;t<kHz;t++) r.evacuate();
  AC_CHECK(r.transporting() && r.progress==0 && r.required==56*kHz);
  r.progress=r.required-1;
  p.body.at=r.objective=r.layout().route.back();
  r.evacuate();
  AC_CHECK(!r.transporting() && r.progress==0 && r.required==36*kHz);
  r.evacuate();
  AC_CHECK(r.contested && r.progress==0);
  r.players[1].body.at=r.objective;
  r.progress=r.required-1;
  r.evacuate();
  AC_CHECK(r.phase==Phase::Draft);
}

AC_TEST(remix_infinite_waves_keep_quick_boss_break_without_relays) {
  auto r=team(1);
  r.mode=Mode::Endless; r.wave=5;
  r.load(); r.fight();
  r.bossHp=r.bossMax/2; r.regroup();
  AC_CHECK(r.herd.front().shielded && !r.escorts);
  r.herd.front().barrier.hit(0,5000);
  r.regroup();
  AC_CHECK(!r.herd.front().shielded && !r.escorts);
}

AC_TEST(remix_loading_skips_offline_seats_without_granting_a_stale_vote) {
  auto r = team(3);
  r.load();
  const auto loading = r.epoch;
  for (int i = 0; i < 2; ++i) r.action(i,{1,0,loading,Op::Loaded});
  auto& gone = r.players[2];
  gone.revive = gone.channel = 17;
  gone.target = gone.loot = 1;
  r.now = gone.heard + 2*kHz - 2;
  r.players[0].heard = r.players[1].heard = r.now;
  r.step();
  AC_CHECK(r.phase==Phase::Loading);
  r.step();
  AC_CHECK(r.phase==Phase::Fight && !gone.online && gone.present);
  AC_CHECK(gone.target==-1 && gone.loot==-1 && !gone.revive && !gone.channel);
  gone.online = true;
  gone.heard = r.now;
  r.action(2,{2,0,loading,Op::Fire});
  r.step();
  AC_CHECK(gone.body.shots==0 && gone.body.clicks.empty());
}

AC_TEST(remix_absent_players_cannot_extend_defeat_or_take_hazard_damage) {
  auto r = team(2);
  auto& absent = r.players[1];
  absent.online = false;
  absent.body.immune = 0;
  const int hp = absent.body.hp;
  r.wound(1,25,{});
  AC_CHECK_EQ(absent.body.hp,hp);
  r.players[0].body.hp = 0;
  r.step();
  AC_CHECK(r.result==Result::Defeat && absent.present);
}

AC_TEST(remix_offline_quorum_is_recalculated_without_a_new_vote) {
  auto r = team(4);
  r.mode = Mode::Endless;
  r.action(0,{1,0,r.epoch,Op::Extract,1});
  r.action(1,{1,0,r.epoch,Op::Extract,1});
  AC_CHECK(r.phase==Phase::Fight);
  r.now = r.players[3].heard + 2*kHz - 1;
  for (int i=0;i<3;++i) r.players[i].heard = r.now;
  r.step();
  AC_CHECK(r.result==Result::Evacuated && r.people(true)==3 && r.people()==4);
}

AC_TEST(remix_rejoining_keeps_position_but_clears_held_actions_and_vote) {
  auto r = team(3);
  auto& absent = r.players[2];
  absent.wantsOut = true;
  absent.body.at = {7,-5};
  absent.body.clicks.push_back({1,r.now,r.epoch,Op::Fire});
  absent.input.controls.held=Use;
  r.now = absent.heard + 2*kHz - 1;
  r.players[0].heard = r.players[1].heard = r.now;
  r.step();
  AC_CHECK(!absent.online && !absent.wantsOut && absent.input.controls.held==0);
  AC_CHECK(absent.body.clicks.empty() && absent.present);
  absent.online = true; absent.heard = r.now;
  r.step();
  AC_CHECK_EQ(absent.body.shots,0);
  AC_CHECK((absent.body.at-Vec{7,-5}).len()<.01f);
}
