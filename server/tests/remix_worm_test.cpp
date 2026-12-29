#include "tiny_test.hpp"
#include "remix/service.hpp"
#include <chrono>
#include <algorithm>
#include <set>
using namespace ac::remix;
namespace {
Run worms(int id=12,int party=1,int place=-1) {
  Run r;
  r.local=true; r.mode=Mode::Cull; r.map=place<0?kBossHome[id]:place;
  for(int j=0;j<party;++j) r.add("tester");
  r.begin();r.selectedBoss=id;r.goal=Goal::King;r.fight();r.spawned=r.quota;
  return r;
}
}

AC_TEST(remix_worm_conserves_24_links_and_health_across_concurrent_cuts) {
  for(int id=12;id<15;id++) {
    auto r=worms(id,4);
    auto& s=*r.leader();
    const int cost=s.jointHealth();
    auto before=s.links;
    AC_CHECK(s.canCut(4) && s.canCut(20) && !s.canCut(3) && !s.canCut(21));
    Shot hits;
    for(int j=1;j<=3;++j) r.players[j].body.hurt(s,cost,false,hits,j*6);
    r.players[0].body.hurt(s,cost-1,false,hits,10);
    AC_CHECK_EQ(r.herd.size(),1u);
    r.splitWorms();
    AC_CHECK_EQ(r.herd.size(),4u);
    int hp=0,maxHp=0,count=0;
    std::set<int> targets;
    for(auto& part:r.herd) {
      AC_CHECK(part.worm() && part.state==Intent::Dizzy && part.timer==50);
      AC_CHECK_EQ(part.firstLink,count);
      AC_CHECK_EQ(part.links.size(),6u);
      for(auto& link:part.links) AC_CHECK((link.at-before[count++].at).len()<.001f);
      targets.insert(r.wormTarget(part));
      hp+=part.hp;maxHp+=part.maxHp;
    }
    AC_CHECK_EQ(targets.size(),4u);
    AC_CHECK_EQ(maxHp,r.bossMax);
    AC_CHECK_EQ(hp,maxHp-4*cost+1);
    AC_CHECK_EQ(count,24);
    for(int j=0;j<53;++j) { ++r.now;r.enemies();r.objectiveStep(); }
    AC_CHECK_EQ(r.bossHp,hp);
    AC_CHECK_EQ(r.formations,0);
    for(auto& head:r.herd) AC_CHECK(head.focus>=0 && !head.shielded);
    r.players[1].online=false;
    for(auto& head:r.herd) AC_CHECK(r.wormTarget(head)!=1);
  }
}

AC_TEST(remix_worm_can_be_killed_whole_or_in_sections_with_one_reward) {
  for(int sections:{1,2,4}) {
    auto r=worms(12);
    for(int j=1;j<sections;j++) r.leader()->links[j*4].wear=r.leader()->jointHealth();
    r.splitWorms();
    AC_CHECK_EQ(static_cast<int>(r.herd.size()),sections);
    auto& last=r.herd.back();
    if(sections==4) {
      last.links[4].wear=last.jointHealth();
      r.splitWorms();
      AC_CHECK_EQ(r.herd.size(),4u);
    }
    auto& hero=r.players[0].body;
    while(r.herd.size()>1) {
      r.impact(0,r.herd.back(),r.bossMax);
      r.enemies(); r.objectiveStep();
      AC_CHECK_EQ(r.slain,0);
      AC_CHECK_EQ(hero.kills,0);
      AC_CHECK(r.bossHp>0 && r.phase==Phase::Fight);
    }
    r.impact(0,r.herd[0],r.bossMax);
    r.enemies();
    AC_CHECK_EQ(hero.kills,1);
    AC_CHECK_EQ(r.slain,1);
    AC_CHECK_EQ(r.score,2500);
    r.objectiveStep();
    AC_CHECK_EQ(r.defeated[12],1);
    AC_CHECK_EQ(r.bossHp,0);
    AC_CHECK(r.phase==Phase::Result && r.result==Result::Victory);
  }
}

AC_TEST(remix_worm_rewind_picks_one_real_segment_per_ray_and_critical_head) {
  auto r=worms(13);
  auto& s=*r.leader();
  auto& f=r.players[0].body;
  f.at={}; f.tune.spread=0; f.tune.pierce=5;
  s.at={9,10};
  for(auto& link:s.links) link.at={10,8};
  for(int k=10;k<=17;k++) s.links[k].history.record(39,{0,static_cast<float>(k)},kWormRadius);
  auto shoot=[&](Tick seen,float angle) {
    f.recoil={}; f.cooldown=0;
    f.clicks.push_back({0,seen,0,Op::Fire,0,0,angle});
    return f.step(43,{},Arena{50,{}},r.herd);
  };
  auto shot=shoot(39,-4.5f);
  AC_CHECK(shot && shot->hits.size()==1 && !shot->hits.front().critical);
  const int damage=shot->hits[0].amount;
  AC_CHECK_EQ(s.links[10].wear,damage);
  AC_CHECK_EQ(s.hp,s.maxHp-damage);
  AC_CHECK(shoot(0,-4.5f)->hits.empty());
  s.at={0,10};
  auto hit=shoot(0,0);
  AC_CHECK(hit && hit->hits.size()==1 && hit->hits[0].critical && hit->hits[0].amount>damage);
  s.state=Intent::Burrow;
  AC_CHECK(shoot(0,0)->hits.empty());
}

AC_TEST(remix_worm_distinct_attacks_static_trail_and_partial_wear) {
  for(int id=12;id<=14;++id) {
    auto r=worms(id,1,0);
    auto& s=*r.leader();
    r.players[0].body.at={0,-16}; s.at={0,-10}; s.cooldown=0;
    r.wormStep(s,0);
    AC_CHECK(s.state==(id==12?Intent::Cast:id==13?Intent::Windup:Intent::Burrow));
    s.state=Intent::Chase;s.cooldown=0;r.wormStep(s,0);
    AC_CHECK(std::any_of(r.hazards.begin(),r.hazards.end(),[&](auto h){return h.kind==(id==12?10:id==13?18:15);}));
    if(id==13) {
      s.state=Intent::Chase;s.cooldown=0;r.wormStep(s,0);
      AC_CHECK(std::any_of(r.hazards.begin(),r.hazards.end(),[](auto h){return h.kind==19;}));
    }
  }
  for(int map=0;map<6;map++) {
    auto r=worms(12,1,map);
    auto& s=*r.leader();
    for(auto& link:s.links) AC_CHECK(r.arena().free(link.at,kWormRadius));
    s.links[12].wear=s.jointHealth();
    s.links[16].wear=s.jointHealth()-1;
    r.splitWorms();
    AC_CHECK_EQ(r.herd.size(),2u);
    auto tail=r.herd.back().links.back().at;
    for(int j=0;j<50;j++) {++r.now;r.enemies();}
    AC_CHECK((r.herd.back().links.back().at-tail).len()<.01f);
    ++r.herd.back().links[4].wear;
    r.splitWorms();
    AC_CHECK_EQ(r.herd.size(),3u);
  }
}

AC_TEST(remix_full_herd_with_four_chains_fits_two_datagrams_per_seat) {
  auto r=worms(13,4);
  for(int j=1;j<=3;j++) r.leader()->links[j*6].wear=r.leader()->jointHealth();
  r.splitWorms();
  for(auto& p:r.players) { p.name="123456789012345678901234"; p.body.immune=5000; }
  for(int i=0;i<kMaxHerd-kMaxChains;++i) {
    r.spawn(static_cast<Breed>(6+i%6),r.layout().zones[i%r.layout().zones.size()]);
    r.herd.back().hp=r.herd.back().maxHp=10000;
  }
  r.packs.resize(kMaxPacks);
  r.hazards.resize(28);
  for(auto& h:r.hazards) h.life=250;
  using Clock=std::chrono::steady_clock;
  int worst=0;
  std::vector<int> costs;
  std::size_t peak=0;
  for(int tick=0;tick<1200;tick++) {
    const auto start=Clock::now();
    r.step();
    AC_CHECK_EQ(r.herd.size(),static_cast<std::size_t>(kMaxHerd));
    AC_CHECK_EQ(herdPages(r),2);
    if(!(tick%2)) for(int slot=0;slot<4;++slot) {
      peak=std::max(peak,statePacket(r,42,slot).bytes.size());
      for(int page=0;page<2;++page) peak=std::max(peak,herdPacket(r,42,page).bytes.size());
      peak=std::max(peak,eventPacket(r,42).bytes.size());
    }
    const auto cost=std::chrono::duration_cast<std::chrono::microseconds>(Clock::now()-start);
    costs.push_back(static_cast<int>(cost.count()));
    worst=std::max(worst,costs.back());
  }
  AC_CHECK(peak+40<=kMaxDatagram);
  std::sort(costs.begin(),costs.end());
  std::printf("HERD LOAD 4 seats, 52 actors, 4 chains, 1200 ticks, peak+gateway=%zu p95us=%d p99us=%d worstus=%d\n",
              peak+40,costs[1140],costs[1188],worst);
}

AC_TEST(remix_early_tour_votes_preview_the_real_boss_and_endless_rotates_all_three) {
  for(int k=0;k<24;k++) for(int side=0;side<2;side++) {
    Run r;
    r.local=true;r.mode=Mode::Tour;r.add("hero");r.begin();
    r.rotation=k;
    AC_CHECK((r.routeBoss(0)>=6)!=(r.routeBoss(1)>=6));
    int early=r.routeBoss(side);
    r.route=side;r.stage=1;r.load();r.fight();
    AC_CHECK_EQ(r.leader()->bossId,early);
    r.stage=4;
    AC_CHECK((r.routeBoss(0)>=12)!=(r.routeBoss(1)>=12));
    int last=r.routeBoss(side);
    r.stage=5;r.route=side<<2;r.load();r.fight();
    AC_CHECK_EQ(r.leader()->bossId,last);
  }
  Run r;r.mode=Mode::Endless;r.add("hero");r.map=4;r.begin();
  for(int wave=5;wave<=60;wave+=5) {
    r.wave=wave;r.load();r.fight();
    AC_CHECK_EQ(r.leader()->bossId,wave%15==5?4:wave%15==10?10:12+(wave/15-1)%3);
  }
}
