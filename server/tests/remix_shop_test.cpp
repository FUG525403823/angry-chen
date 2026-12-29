#include "tiny_test.hpp"
#include "remix/run.hpp"

using namespace ac::remix;
namespace {
void command(Run& r, Op op, int value = 0) {
  r.action(0, {1,0,r.epoch,op,value});
}
Run withKit(int kit, int role = 0) {
  Run r;
  r.local = true;
  r.add("Tester");
  command(r,Op::Loadout,96 + role);
  command(r,Op::Kit,kit);
  r.begin();
  r.fight();
  return r;
}
}  // namespace

AC_TEST(remix_shop_all_slots_upgrade_independently_and_survive_map_changes) {
  for (int role=0; role<4; ++role) for (int mask=0; mask<8; ++mask) {
    auto r=withKit(3 | (mask<<2),role);
    auto& p=r.players[0];
    auto& f=p.body;
    for (int slot=0; slot<3; ++slot) {
      const int id=kLoadouts[role][slot];
      const bool active=(mask & (1<<slot))!=0;
      const auto& w=f.spec(slot);
      AC_CHECK(&w == (active ? &kUpgrades[id] : &kWeapons[id]));
      AC_CHECK(f.ammo[slot]==w.clip && f.tune.capacity[slot]==w.clip);
      AC_CHECK((w.damage>kWeapons[id].damage)==active);
      AC_CHECK((w.clip>kWeapons[id].clip || w.range>kWeapons[id].range)==active);
      AC_CHECK(w.reserve==kWeapons[id].reserve && w.pellets==kWeapons[id].pellets);
    }
    r.load();
    AC_CHECK(f.upgrades==mask && f.ammo[1]==f.spec(1).clip && p.gadgetUses==0);
  }
}

AC_TEST(remix_shop_damage_reach_and_magazine_stack_with_mods) {
  auto r=withKit(4);
  auto& p=r.players[0];
  auto& f=p.body;
  f.gun=0;
  f.at={};
  Sheep target;
  target.at={0,9};
  r.herd={target};
  f.press({1,0,r.epoch,Op::Fire,0,0,-5});
  auto shot=f.step(++r.now,{}, {},r.herd);
  AC_CHECK(shot && !shot->hits.empty() && shot->hits[0].amount==kUpgrades[0].damage);
  p.mods=2 | (3<<2);
  p.kit=12;
  r.begin();
  AC_CHECK(f.ammo[0]==kUpgrades[0].clip+8 && f.ammo[1]==kUpgrades[1].clip+20);
  AC_CHECK(f.ammo[2]==kWeapons[2].clip);
  for (int slot : {1,2}) for(int upgraded : {0,1}) {
    auto duel=withKit(upgraded<<(2+slot),2);
    auto& fighter=duel.players[0].body;
    fighter.gun=slot;
    fighter.at={};
    const int id=fighter.weaponId(slot);
    target.at={0,kWeapons[id].range+target.radius+.1f};
    target.hp=target.maxHp=500;
    duel.herd={target};
    fighter.press({1,0,duel.epoch,Op::Fire});
    auto swing=fighter.step(++duel.now,{}, {},duel.herd);
    AC_CHECK(swing && duel.herd[0].hp==500-(upgraded?kUpgrades[id].damage:0));
  }
}

AC_TEST(remix_shop_rejects_invalid_late_and_ready_changes) {
  Run r;
  r.add("Tester");
  auto& p=r.players[0];
  command(r,Op::Kit,127);
  command(r,Op::Kit,-1);
  command(r,Op::Kit,128);
  command(r,Op::Kit,255);
  AC_CHECK_EQ(p.kit,127);
  command(r,Op::Ready,1);
  command(r,Op::Kit,0);
  command(r,Op::Gadget);
  AC_CHECK(p.kit==127 && p.body.rage==0);
  r.begin();
  r.fight();
  command(r,Op::Kit,0);
  AC_CHECK(p.kit==127 && p.body.upgrades==7);
  r.returnToLobby();
  command(r,Op::Kit,0);
  r.begin();
  r.fight();
  command(r,Op::Gadget);
  AC_CHECK(!p.body.upgrades && !p.gadgetUses && !p.body.rage);
}

AC_TEST(remix_shop_gadgets_spend_only_when_effective_and_refill_once_per_match) {
  for (int id=1; id<=3; ++id) {
    auto r=withKit(id<<5,3);
    auto& p=r.players[0];
    auto& f=p.body;
    int& stat=id==1 ? f.shield : id==2 ? f.hp : f.rage;
    const int limit=id==2 ? f.maxHp : 100;
    stat=limit;
    command(r,Op::Gadget);
    stat=1;
    command(r,Op::Gadget,42);
    f.parry=1; command(r,Op::Gadget); f.parry=0;
    f.stagger=1; command(r,Op::Gadget); f.stagger=0;
    r.paused=true; command(r,Op::Gadget); r.paused=false;
    p.carrying=true; command(r,Op::Gadget); p.carrying=false;
    if (id==3) { f.fury=5; command(r,Op::Gadget); f.fury=0; }
    AC_CHECK(p.gadgetUses==2 && stat==1 && !p.gadgetLock);
    command(r,Op::Gadget);
    command(r,Op::Gadget);
    AC_CHECK(stat==1+kGadgetAmounts[id-1] && p.gadgetUses==1 && !p.toolLock);
    AC_CHECK(p.gadgetLock==kGadgetCooldown && r.events.back().flags==4+id);
    r.paused=true; r.step(); r.paused=false;
    AC_CHECK_EQ(p.gadgetLock,kGadgetCooldown);
    r.load();
    AC_CHECK(p.gadgetUses==1 && p.gadgetLock==kGadgetCooldown);
    r.fight();
    p.gadgetLock=1; r.step();
    AC_CHECK_EQ(p.gadgetLock,0);
    stat=limit-3;
    command(r,Op::Gadget);
    AC_CHECK(stat==limit && !p.gadgetUses && r.events.back().amount==3);
    stat=1;
    command(r,Op::Gadget);
    AC_CHECK_EQ(stat,1);
    r.begin();
    AC_CHECK(p.gadgetUses==kGadgetUses && p.gadget()==id && !p.gadgetLock);
  }
}
