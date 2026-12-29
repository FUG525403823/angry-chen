#include "tiny_test.hpp"
#include "remix/service.hpp"

using namespace ac::remix;

namespace {
Run challenge(int id,int seats=1) {
  Run r;
  r.local=true; r.mode=Mode::Challenge; r.map=kBossHome[id]; r.selectedBoss=id;
  for(int i=0;i<seats;++i) r.add("123456789012345678901234");
  r.begin(); r.fight();
  r.leader()->at={0,18};
  r.leader()->heading={0,-1};
  r.leader()->freeze=900;
  for(int i=0;i<seats;i++) {
    auto& p=r.players[i];
    p.body.immune=0; // Field unit tests jump straight to the strike frame.
    p.body.at={static_cast<float>(i)-1.5f,9};
    p.input.controls.yaw=(r.leader()->at-p.body.at).yaw();
    p.input.controls.held=i%2?Aim:0;
  }
  r.cast.wait=1;
  return r;
}
void simulate(Run& r,int ticks) {
  while(ticks-->0) {
    for(auto& p:r.players) if(p.online) p.input.lastInput=r.now;
    r.step();
  }
}
} // namespace

AC_TEST(remix_stare_four_independent_sights_strict_threshold_pause_and_full_bind) {
  auto r=challenge(0,4);
  auto& a=r.players[0]; auto& b=r.players[1]; auto& c=r.players[2]; auto& d=r.players[3];
  auto& f=a.body;
  d.input.controls.pitch=60;
  simulate(r,149);
  AC_CHECK(r.cast.age==149 && r.cast.gauge[0]==149 && r.cast.gauge[1]==149 && r.cast.gauge[3]==0);
  c.input.controls.yaw=90;
  simulate(r,1);
  AC_CHECK(r.cast.gauge[0]==150 && f.bound==0 && r.cast.gauge[2]==0);
  r.paused=true;
  simulate(r,18);
  AC_CHECK(r.cast.gauge[0]==150 && f.bound==0 && r.cast.age==150);
  r.paused=false;
  c.input.controls.yaw=0;
  simulate(r,1);
  AC_CHECK(f.bound==250 && b.body.bound==250 && c.body.bound==0 && d.body.bound==0);
  const Vec here=f.at;
  f.force={9,17};
  a.input.controls.x=1; a.input.controls.yaw=18;
  r.action(0,{1,0,r.epoch,Op::Dash});
  r.action(0,{2,0,r.epoch,Op::Fire});
  simulate(r,1);
  AC_CHECK(!f.dash && f.shots==1 && f.yaw==18 && f.bound==249);
  simulate(r,149);
  AC_CHECK(c.body.bound==250 && !d.body.bound);
  simulate(r,99);
  AC_CHECK(r.cast.age==400 && f.bound==1 && (f.at-here).len()<.001f);
  simulate(r,1);
  AC_CHECK(!r.cast.age && !f.bound && (f.at-here).len()<.001f && c.body.bound==150);
  r.action(0,{3,0,r.epoch,Op::Dash,0,90});
  simulate(r,1);
  AC_CHECK(f.dash && (f.at-here).len()>.3f);
  r.finish(Result::Victory);
  AC_CHECK(!c.body.bound && !r.cast.age && !r.cast.gauge[2]);
}

AC_TEST(remix_stare_needs_clear_visible_target_including_horns_and_fresh_aim) {
  auto r=challenge(0,2);
  auto& b=*r.leader();
  auto& p=r.players[0];
  p.input.controls.yaw=0;
  p.body.at={-6,5}; b.at={-6,15};
  AC_CHECK(!r.watching(0,b)); // Hay bale at (-6,9).
  p.body.at={0,5}; b.at={0,15};
  AC_CHECK(r.watching(0,b));
  p.input.controls.pitch=30;
  AC_CHECK(!r.watching(0,b));
  p.input.controls.pitch=0;
  b.at={4,15}; b.shielded=true;
  b.barrier.parts[0].at={0,14};
  b.barrier.parts[0].height=1.55f; b.barrier.parts[0].hp=22;
  AC_CHECK(r.watching(0,b));
  b.barrier.parts[0].hp=0;
  AC_CHECK(!r.watching(0,b));
  b.at={0,15}; b.shielded=false;
  r.spawn(Breed::Tank,{0,11});
  AC_CHECK(!r.watching(0,*r.leader()));
  r.herd.pop_back();
  simulate(r,90);
  AC_CHECK(r.cast.gauge[0]==90);
  p.online=false;
  simulate(r,1);
  AC_CHECK(!r.cast.gauge[0]);
  p.online=true;
  simulate(r,61);
  AC_CHECK(!p.body.bound && r.cast.gauge[0]==61);
  for(int i=0;i<16;++i) r.step();
  AC_CHECK(!r.cast.gauge[0]);
  p.body.bound=100;
  r.wound(0,999,p.body.at);
  AC_CHECK(!p.body.hp && !p.body.bound);
}

AC_TEST(remix_each_field_has_one_clock_even_when_splitting_and_fits_online_envelope) {
  for(int id=0;id<kBossCount;++id) {
    auto r=challenge(id,4);
    r.bossHp=r.bossMax/3;
    auto& b=*r.leader();
    b.shielded=true;
    b.barrier.scale(4,3);
    for(auto& part:b.barrier.parts) part.hp=b.barrier.durability;
    r.hazards.resize(28); r.packs.resize(kMaxPacks);
    for(auto& can:r.cans) can.life=99;
    r.signatureStep();
    AC_CHECK(r.cast.age==1 && r.cast.fierce);
    for(int seat=0;seat<4;++seat) {
      AC_CHECK(statePacket(r,42,seat).bytes.size()+40<=kMaxDatagram);
      r.players[seat].body.shield=100;
    }
    if(id==13) {
      b.links[8].wear=b.jointHealth();
      r.splitWorms();
      AC_CHECK(r.cast.broken && r.herd.size()==2);
    }
    for(int n=2;n<=kCastTimes[id].length();n++) {
      r.signatureStep();
      AC_CHECK(r.cast.age==n && r.hazards.size()==28);
    }
    r.signatureStep();
    AC_CHECK(!r.cast.age && r.cast.wait==5*kHz);
    for(int n=0;n<5*kHz;++n) r.signatureStep();
    AC_CHECK(r.cast.age==1);
  }
}

AC_TEST(remix_dance_magma_eclipse_scissors_and_mirrors_use_the_visible_gaps) {
  for(int id:{1,2,5,6,10,11,13,14}) {
    auto r=challenge(id,2);
    auto& b=*r.leader();
    auto& hit=r.players[0].body;
    auto& safe=r.players[1].body;
    auto& a=r.cast;
    a.age=kCastTimes[id].lead+1;
    const int beat=kCastTimes[id].beat;
    hit.at={}; safe.at={20,20};
    switch(id) {
      case 1: a.age+=beat-9;safe.at={3.25f,0};break;
      case 2: hit.at={0,2.6f};safe.at={};break;
      case 5: a.center={0,12};hit.at={0,16};safe.at={0,8};break;
      case 6: a.age+=42;safe.at={0,2.4f};break;
      case 10:a.age+=beat-11;hit.at={0,7.6f};safe.at={};break;
      case 11:hit.at={0,11};safe.at={};break;
      case 13:a.age+=beat-12;safe.at={2,2};break;
      case 14:a.age+=beat-14;safe.at={0,5};break;
    }
    const int hp=hit.hp;
    --a.age;
    r.resolveSignature(b);
    if(hit.hp!=hp || safe.hp!=hp) std::printf("early hit %d age=%d span=%.2f\n",id,a.age,a.span);
    AC_CHECK(hit.hp==hp && safe.hp==hp);
    ++a.age;
    r.resolveSignature(b);
    if(hit.hp>=hp || safe.hp!=hp) std::printf("signature %d hp=%d hit=%d safe=%d\n",id,hp,hit.hp,safe.hp);
    AC_CHECK(hit.hp<hp && safe.hp==hp);
    const int left=hit.hp;
    hit.immune=0;
    r.resolveSignature(b);
    AC_CHECK(hit.hp==left);
  }
}

AC_TEST(remix_market_pinball_crown_heat_magnets_and_stoplight_reward_their_counters) {
  for(int id:{3,4,7,8,9,12}) {
    auto r=challenge(id,2);
    auto& b=*r.leader();
    auto& p=r.players[0]; auto& f=p.body;
    auto& g=r.players[1].body;
    r.startSignature(b,0);
    auto& a=r.cast;
    const auto t=kCastTimes[id];
    const int hp=f.hp;
    if(id==3) {
      f.at=a.points[1];g.at={-9,9};
      a.age=t.length()-9;
      r.resolveSignature(b);
      AC_CHECK(f.shield==12 && a.mask==1 && g.hp<hp && f.hp==hp);
    } else if(id==4) {
      a.age=t.lead+1;
      r.resolveSignature(b);
      f.at=a.points[0];
      r.resolveSignature(b);
      AC_CHECK(f.hp<hp && g.hp==hp);
    } else if(id==7) {
      a.age=t.length();a.hits=a.goal;
      r.resolveSignature(b);
      AC_CHECK(a.broken && b.state==Intent::Dizzy && f.hp==hp && g.hp==hp);
      a.hits=0;a.broken=false;
      r.resolveSignature(b);
      AC_CHECK(f.hp<hp && g.hp<hp);
    } else if(id==8) {
      for(int tick=0;tick<100;tick++) {
        a.age=t.lead+1+tick;
        g.at.x+=.06f;
        r.resolveSignature(b);
      }
      AC_CHECK(f.hp<hp && g.hp==hp && a.gauge[1]==0);
    } else if(id==9) {
      a.yaw=0;a.age=t.lead+1;
      r.resolveSignature(b);
      AC_CHECK(f.force.x<0);
      f.force={};a.age+=t.beat;
      r.resolveSignature(b);
      AC_CHECK(f.force.x>0);
    } else {
      a.age=t.lead+t.beat;
      p.input.controls.x=1;g.force={12,12};
      r.resolveSignature(b);
      AC_CHECK(f.hp<hp && g.hp==hp && a.mask==1);
    }
  }
}
