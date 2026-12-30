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
int pack(int suit, int mask, int gadget, int second) {
  return (suit & 3) | (mask << 2) | ((gadget & 3) << 5) |
         ((suit & 4) << 5) | ((gadget & 4) << 6) | (second << 9);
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
  command(r,Op::Kit,131);  // missing suit 7
  command(r,Op::Kit,352);  // missing gadget 7
  command(r,Op::Kit,512);  // second series on a stock pistol
  command(r,Op::Kit,4096);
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
  AC_CHECK(!p.body.upgrades && !p.gadgetUses && p.body.rage==kEnergyStart);
}

AC_TEST(remix_shop_all_legacy_kits_and_1323_distinct_valid_encodings) {
  int count=0;
  for (int packed=0; packed<65536; ++packed) {
    if (packed<128) AC_CHECK(Member::validKit(packed));
    if (Member::validKit(packed)) ++count;
  }
  AC_CHECK_EQ(count,7*7*27);
  for (int role=0; role<4; ++role) for (int mask=0; mask<8; ++mask)
    for (int second=0; second<8; ++second) {
      if ((second & ~mask)!=0) continue;
      const int kit=pack(6,mask,6,second);
      auto r=withKit(kit,role);
      auto& p=r.players[0];
      AC_CHECK(p.kit==kit && p.gadget()==6 && p.body.secondSeries==second);
      for (int slot=0; slot<3; ++slot) {
        const int id=kLoadouts[role][slot], bit=1<<slot;
        const auto& w=p.body.spec(slot);
        AC_CHECK(&w==(!(mask&bit)?&kWeapons[id]:&kUpgrades[id+((second&bit)?9:0)]));
        AC_CHECK(p.body.ammo[slot]==w.clip && p.body.tune.capacity[slot]==w.clip);
        if (second&bit) {
          AC_CHECK(w.damage>kWeapons[id].damage && w.damage<kUpgrades[id].damage);
          AC_CHECK(w.clip>kUpgrades[id].clip || w.range>kUpgrades[id].range);
        }
      }
    }
}

AC_TEST(remix_shop_second_series_long_reach_and_extended_magazine_in_combat) {
  for (int slot : {1,2}) {
    auto r=withKit(pack(5,7,4,7),2);
    auto& f=r.players[0].body;
    f.gun=slot;
    f.at={};
    Sheep enemy;
    enemy.hp=enemy.maxHp=500;
    enemy.at={0,kUpgrades[f.weaponId(slot)].range+enemy.radius+.2f};
    r.herd={enemy};
    f.press({1,0,r.epoch,Op::Fire});
    AC_CHECK(f.step(++r.now,{},{},r.herd));
    AC_CHECK_EQ(r.herd[0].hp,500-f.spec(slot).damage);
  }
  auto r=withKit(pack(4,7,5,2),1);
  auto& p=r.players[0];
  p.mods=3<<2;
  r.begin();
  auto& f=p.body;
  AC_CHECK_EQ(f.ammo[1],kUpgrades[12].clip+20);
  AC_CHECK_EQ(f.ammo[0],kUpgrades[0].clip);
  AC_CHECK_EQ(f.ammo[2],kUpgrades[4].clip);
  f.at={};
  Sheep target;
  target.at={0,9};
  r.herd={target};
  f.press({1,0,r.epoch,Op::Fire,0,0,-5});
  auto shot=f.step(++r.now,{},{},r.herd);
  AC_CHECK(shot && !shot->hits.empty() && shot->hits[0].amount==kUpgrades[12].damage);
  AC_CHECK_EQ(f.ammo[1],kUpgrades[12].clip+19);
}

AC_TEST(remix_shop_prism_protects_temporarily_and_pump_clamps_cooldown) {
  auto r=withKit(pack(4,0,4,0));
  auto& p=r.players[0];
  auto& f=p.body;
  f.immune=3*kHz;
  command(r,Op::Gadget);
  AC_CHECK_EQ(p.gadgetUses,2);
  f.immune=0;
  command(r,Op::Gadget);
  AC_CHECK(f.immune==kGadgetAmounts[3]*kHz && p.gadgetUses==1 && r.events.back().flags==8);
  r.wound(0,90,{});
  AC_CHECK_EQ(f.hp,f.maxHp);
  for (int i=0;i<3*kHz;++i) f.step(++r.now,{},{},r.herd);
  r.wound(0,10,{});
  AC_CHECK_EQ(f.hp,f.maxHp-10);
  auto other=withKit(pack(5,0,5,0));
  auto& q=other.players[0];
  command(other,Op::Gadget);
  AC_CHECK_EQ(q.gadgetUses,2);
  command(other,Op::Tool);
  command(other,Op::Gadget);
  command(other,Op::Gadget);
  AC_CHECK(q.toolLock==(18-kGadgetAmounts[4])*kHz && q.gadgetUses==1);
  AC_CHECK(other.events.back().flags==9 && other.events.back().amount==12*kHz);
  q.gadgetLock=0;
  q.toolLock=3;
  command(other,Op::Gadget);
  AC_CHECK(!q.gadgetUses && !q.toolLock && other.events.back().amount==3);
  other.begin();
  AC_CHECK(q.gadgetUses==kGadgetUses && !q.gadgetLock);
}

AC_TEST(remix_shop_pulse_respects_distance_cover_boss_and_empty_cast) {
  auto r=withKit(pack(6,0,6,0));
  auto& p=r.players[0];
  p.body.at={-11,-12};
  Sheep covered, boss, far, dead;
  covered.at={-11,-6.5f};
  boss.at={-11,-13}; boss.breed=Breed::Boss;
  far.at={-11,-12.f-kPulseMeters-.1f};
  dead.at={-11,-12}; dead.hp=0;
  r.herd={covered,boss,far,dead};
  command(r,Op::Gadget);
  AC_CHECK(p.gadgetUses==2 && !p.gadgetLock && r.events.back().amount==0);
  Sheep near, edge;
  near.at={-11,-13};
  edge.at={-11,-12.f-kPulseMeters};
  edge.hp=edge.maxHp=200;
  r.herd.push_back(near);
  r.herd.push_back(edge);
  command(r,Op::Gadget);
  AC_CHECK(r.events.back().amount==2 && r.events.back().flags==10);
  AC_CHECK(p.gadgetUses==1 && p.gadgetLock==kGadgetCooldown);
  AC_CHECK(!r.herd[4].hp && r.herd[4].killer==0 && p.body.kills==1);
  AC_CHECK_EQ(r.herd[5].hp,200-kGadgetAmounts[5]);
  AC_CHECK(r.herd[0].hp==covered.hp && r.herd[1].hp==boss.hp && r.herd[2].hp==far.hp);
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
