#include "tiny_test.hpp"
#include "remix/service.hpp"

using namespace ac::remix;
namespace {
Run team(int count) {
  Run r;
  for (int i = 0; i < count; ++i) {
    r.add("Chen");
    r.players[i].ready = true;
  }
  r.step();
  for (auto& p : r.players) p.loaded = true;
  r.step();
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
  AC_CHECK(r.escorts == 5 && r.herd[0].shielded);
  for (auto& s : r.herd) if (s.escort) s.hp = 0;
  r.step();
  AC_CHECK(r.escorts == 0 && !r.herd[0].shielded && r.players[1].body.shield == 10);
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
  for(int i=0;i<36;++i) r.spawn(Breed::Tank,{0,4});
  for(int i=0;i<80;++i) r.event(Fx::Shot, 1, {0,5});
  r.hazards.resize(28);
  AC_CHECK(statePacket(r,5,0).bytes.size() <= kMaxDatagram);
  AC_CHECK(herdPacket(r,5).bytes.size() <= kMaxDatagram);
  AC_CHECK(eventPacket(r,5).bytes.size() <= kMaxDatagram);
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
