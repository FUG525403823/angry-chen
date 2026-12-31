#include "tiny_test.hpp"
#include "remix/versus.hpp"
#include <chrono>

using namespace ac::remix;
namespace {
void command(Versus& r,int slot,Op op,int value=0,float yaw=0,float pitch=0) {
  r.action(slot,Action{1,r.now,r.inputEpoch(slot),op,value,yaw,pitch});
}
void moveTime(Versus& game,int count=1) {
  while(count-->0) {
    for(auto& p:game.players) if(p.present && p.online) p.heard=game.now;
    game.step();
  }
}
Versus versus(int seats=2,int map=0) {
  Versus r; r.map=map;
  for(int i=0;i<seats;++i) AC_CHECK(r.add("0123456789abcdefghijklmn")==i);
  for(int i=seats-1;i>=0;--i) {
    command(r,i,Op::Hero,i/2);
    command(r,i,Op::Ready,1);
  }
  moveTime(r);
  AC_CHECK(r.phase==Phase::Loading);
  for(int i=0;i<seats;++i) command(r,i,Op::Loaded);
  moveTime(r);
  AC_CHECK(r.phase==Phase::Fight);
  return r;
}
void place(Versus& r,int slot,Vec pos,float yaw=0,int role=0) {
  auto& p=r.players[slot];
  p.role=role;
  r.spawn(slot,false);
  p.body.immune=0;
  p.body.at=pos;p.input.controls.yaw=p.body.yaw=yaw;
  p.body.history.record(r.now,pos);
}
void hit(Versus& r,int source,int victim,int damage) {
  r.damage.push_back({source,victim,damage,1,false,r.players[victim].body.at,1.f});
  r.resolve();
}
}

AC_TEST(remix_versus_expanded_courts_and_team_waypoints) {
  for(int map=0;map<2;map++) for(int seats:{2,4,6,8}) {
    auto r=versus(seats,map);
    const auto& field=r.layout();
    const bool small=seats<=4;
    AC_CHECK(field.width*2==(small?(map?66:69):(map?108:120)));
    AC_CHECK(field.depth*2==(small?72:(map?132:144)));
    // A lateral ping at the back of spawn must still reach the far exit.
    place(r,0,{-11.f*field.scale,-field.depth+1.f},90);
    command(r,0,Op::Ping,0,90);
    auto side=r.players[0].side;
    AC_CHECK(r.pings[side].life==4*kHz && !r.pings[1-side].life);
    AC_CHECK(std::abs(r.pings[side].at.x-11.f*field.scale)<.01f);
    r.players[0].pingLock=0;
    place(r,0,{0,-field.depth+1.f});
    command(r,0,Op::Ping);
    AC_CHECK(r.pings[side].at.z<-16*field.scale);
  }
}
AC_TEST(remix_versus_lobby_roles_swap_limit_and_equip) {
  Versus r;
  for(int n=0;n<7;n++) AC_CHECK(r.add("test")==n);
  for(int n=0;n<7;n++) command(r,n,Op::Ready,1);
  moveTime(r);
  AC_CHECK(r.phase==Phase::Lobby && r.people(0)==4 && r.people(1)==3);
  AC_CHECK(r.add("eight")==7 && r.add("nine")==-1 && !r.players[0].ready);
  command(r,0,Op::Side,kSeats);
  command(r,6,Op::Hero,0);
  AC_CHECK(r.players[0].side==0 && r.players[6].role!=0);
  command(r,0,Op::Side,1);
  AC_CHECK(r.players[0].swap==1 && r.players[0].side==0);
  command(r,1,Op::Side,0);
  AC_CHECK(r.players[0].side==1 && r.players[1].side==0);
  command(r,1,Op::Ready,1);command(r,1,Op::PickCourt,1);
  AC_CHECK(r.map==0);
  command(r,0,Op::PickCourt,1);
  AC_CHECK(r.map==1 && !r.players[1].ready);
  command(r,7,Op::Style,53);
  command(r,7,Op::Loadout,79);
  command(r,7,Op::Kit,2047);
  for(int n=0;n<8;n++) command(r,n,Op::Ready,1);
  moveTime(r);
  AC_CHECK(r.phase==Phase::Loading && r.add("join")==-1 && r.players[7].body.upgrades==0 &&
           r.players[7].kit==130 && !r.players[7].mods);
  r.remove(0);
  AC_CHECK(r.phase==Phase::Lobby && r.host==1 && !r.players[7].ready);
}
AC_TEST(remix_versus_both_maps_all_sizes_time_target_draw_and_replay) {
  for(int map=0;map<2;++map) for(int size=1;size<=4;++size) {
    auto r=versus(2*size,map);
    AC_CHECK(r.target()==8*size && r.timer==300*kHz);
    const auto side=r.players[0].side;
    for(int i=0;i<r.target();++i) {
      hit(r,0,1,1000);moveTime(r);
      if(i+1<r.target()) {
        moveTime(r,3*kHz-2);
        AC_CHECK(r.players[1].body.hp==0);
        moveTime(r);AC_CHECK(r.players[1].body.hp==150);
        hit(r,0,1,1000);AC_CHECK(r.players[1].body.hp==150);
        moveTime(r,2*kHz);AC_CHECK(!r.players[1].body.immune);
      }
    }
    AC_CHECK(r.winner==side && r.phase==Phase::Result && r.score[side]==r.target());
    for(int i=0;i<2*size;++i) command(r,i,Op::Again,1);
    moveTime(r);
    AC_CHECK(r.runId==2 && r.phase==Phase::Loading && r.score[0]==0 && !r.players[0].body.damage &&
             r.players[1].life==1 && !r.players[1].deaths && r.feed.empty());
    for(int i=0;i<2*size;++i) command(r,i,Op::Loaded);
    moveTime(r);r.timer=1;moveTime(r);
    AC_CHECK(r.extra && r.timer==30*kHz);
    if(size%2==0) hit(r,1,0,200);
    moveTime(r,30*kHz);
    AC_CHECK(r.phase==Phase::Result && r.winner==(size%2==0?1:2));
  }
}
AC_TEST(remix_versus_spawn_heading_survives_loading_controls) {
  for(int map:{0,1}) for(int size:{2,4,6,8}) {
    Versus r; r.map=map;
    for(int i=0;i<size;i++) AC_CHECK(r.add("spawn")==i);
    for(int i=0;i<size;i++) command(r,i,Op::Ready,1);
    moveTime(r);
    AC_CHECK(r.phase==Phase::Loading);
    std::array<float,8> headings{};
    for(int i=0;i<size;i++) {
      const auto& f=r.players[i].body;
      headings[i]=f.yaw;
      r.players[i].input.controls.yaw=0;
      command(r,i,Op::Loaded);
    }
    moveTime(r,4);
    for(int i=0;i<size;i++) {
      const auto& f=r.players[i].body;
      AC_CHECK(std::abs(f.yaw-headings[i])<.01f);
      AC_CHECK(r.arena().trace(f.at,forward(f.yaw),12.f,kStandEye,0,kPlayerRadius)>3.f);
    }
  }
}
AC_TEST(remix_versus_mutual_real_fire_and_life_epoch) {
  auto r=versus();
  place(r,0,{0,-12});place(r,1,{0,-6},180);
  auto& a=r.players[0];auto& b=r.players[1];
  a.streak=b.streak=3;
  a.body.hp=b.body.hp=10;
  auto stale=Action{1,r.now,r.inputEpoch(0),Op::Dash};
  command(r,0,Op::Fire,0,0,-5);
  command(r,1,Op::Fire,0,180,-5);
  moveTime(r);
  AC_CHECK(r.feed.size()==2 && r.score[0]==1 && r.score[1]==1 && !a.body.hp && !b.body.hp);
  AC_CHECK(a.best==4 && b.best==4 && a.streak==0 && b.streak==0);
  moveTime(r,150);
  r.action(0,stale);
  AC_CHECK(a.body.immune==100 && !a.body.dash && a.body.hp==150 && a.body.ammo[1]==30);
  command(r,0,Op::Fire);
  moveTime(r);
  AC_CHECK(!a.body.immune && b.body.immune && a.body.ammo[1]==29);
  b.body.rage=100;command(r,1,Op::Rage);
  AC_CHECK(b.body.immune==0 && b.body.fury>0);
}
AC_TEST(remix_versus_assists_offline_timeout_and_no_recovery) {
  auto r=versus(6);
  auto& target=r.players[1];
  hit(r,0,2,1000);AC_CHECK(r.players[2].body.hp>0);
  hit(r,4,1,22);moveTime(r,8*kHz+1);
  AC_CHECK(target.body.hp==128);
  hit(r,2,1,11);hit(r,2,1,9);hit(r,0,1,120);
  AC_CHECK(r.players[2].assists==1 && r.players[4].assists==0 && r.feed.back().assists==4);
  auto& p=r.players[0];
  p.heard=r.now-2*kHz;r.step();
  AC_CHECK(!p.online && p.present && r.host==1);
  hit(r,3,0,190);moveTime(r,175);
  AC_CHECK(!p.body.hp && !p.respawn && r.score[1]==1);
  p.online=true;p.heard=r.now;moveTime(r);
  AC_CHECK(p.body.hp==150 && p.body.immune>0);
  r.remove(0);r.remove(2);
  AC_CHECK(r.score[0]==1 && p.departed && r.phase==Phase::Fight);
  r.players[4].heard=0;r.now=30*kHz;
  for(int j:{1,3,5}) r.players[j].heard=r.now;
  r.step();
  AC_CHECK(r.phase==Phase::Result && r.winner==1 && r.forfeit);
}
AC_TEST(remix_versus_actual_nine_weapons_falloff_accuracy_and_aim) {
  constexpr int roles[]={0,0,0,1,1,2,2,3,3};
  for(int id=0;id<9;++id) {
    auto r=versus();place(r,0,{0,-12},0,roles[id]);place(r,1,{0,-10.25f},180);
    auto& f=r.players[0].body;
    f.gun=id==0?0:(id-1)%2+1;
    AC_CHECK(f.weaponId(f.gun)==id);
    r.players[0].input.controls.held=Aim;
    command(r,0,Op::Fire,0,0,id==5 || id==6?0.f:-13.f);
    moveTime(r);
    AC_CHECK(f.hits==1 && f.damage>0 && r.players[1].body.hp<150 && r.events.size()>=3);
    if(id==7) AC_CHECK(f.damage==65);
  }
  auto r=versus();place(r,0,{0,-12},0,3);place(r,1,{0,-6},180);
  r.players[0].input.controls.held=Aim;
  command(r,0,Op::Fire); moveTime(r);
  AC_CHECK(r.players[1].body.hp==20 && r.players[0].body.damage==130);
  auto& f=r.players[0].body; f.cooldown=0;f.recoil={};
  r.players[1].input.controls.held=Crouch;moveTime(r);
  command(r,0,Op::Fire);moveTime(r);
  AC_CHECK(r.players[1].body.hp==20);
  // A sample from before a respawn may not hit the new life.
  r.spawn(1,false);r.players[1].body.at={0,-6};r.players[1].body.immune=0;
  f.cooldown=0;f.recoil={};
  r.action(0,Action{1,r.now-1,r.inputEpoch(0),Op::Fire}); moveTime(r);
  AC_CHECK(r.players[1].body.hp==150);
}
AC_TEST(remix_versus_real_guard_scan_slash_and_parry) {
  auto r=versus(8);
  for(int i=0;i<8;++i) place(r,i,Vec{-1.6f+.66f*static_cast<float>(i),i%2==0?-12.f:-6.f},i%2==0?0.f:180.f,i<4?1:3);
  for(int i:{0,2,4,6}) {r.players[i].body.rage=100;command(r,i,Op::Rage);}
  moveTime(r);
  for(int i=0;i<8;++i) {
    const auto& p=r.players[i];
    AC_CHECK(p.body.shield==(i%2==0?30:0));
    AC_CHECK((p.marked>0)==(i%2==1));
  }
  r.players[1].body.at={0,9};
  const Vec saved=r.players[1].contact;
  moveTime(r,10);
  AC_CHECK((r.players[1].contact-saved).len()<.001f);
  moveTime(r,8*kHz);
  AC_CHECK(!r.players[1].marked && !r.players[0].body.shield);
  auto duel=versus();
  place(duel,0,{0,-12},0,2);place(duel,1,{0,-10},180,2);
  command(duel,1,Op::Parry); command(duel,0,Op::Fire);moveTime(duel);
  AC_CHECK(duel.players[1].body.hp==150 && duel.players[1].body.riposte>0);
  command(duel,1,Op::Fire,0,180);moveTime(duel);
  AC_CHECK(duel.players[0].body.hp<110);
  auto& f=duel.players[0].body;
  // Straddle the south spawn wall at melee-skill range, then face the
  // same target at the same distance on the open side of the street.
  const float wall=-17.17f*duel.layout().scale;
  f.at={0,wall+4};duel.players[1].body.at={0,wall-2};f.rage=100;
  command(duel,0,Op::Rage,0,180);moveTime(duel);
  AC_CHECK(duel.players[1].body.hp==150);
  duel.players[1].body.at={0,wall+10};
  duel.slash(0,f.at,{0,1},true);duel.resolve();
  AC_CHECK(duel.players[1].body.hp==150-kPvSlash);
}
AC_TEST(remix_versus_worst_packets_and_busy_four_v_four) {
  auto r=versus(8);
  for(int i=0;i<8;++i) {
    r.players[i].marked=kPvMarkTicks;
    for(int k=0;k<7;++k) {
      r.emit(Fx::Shot,i,{},{},2,1);
      r.events.back().pattern.count=8;
      r.emit(Fx::Hit,i);
    }
    r.feed.push_back({});
  }
  AC_CHECK(rosterPacket(r,42).bytes.size()+40<=1200);
  const auto maxEvent=eventPacket(r,42).bytes.size()+40;
  AC_CHECK(maxEvent<=1200 && maxEvent>1000);
  std::size_t maxState=0;
  for(int i=0;i<8;i++) maxState=std::max(maxState,versusPacket(r,42,i).bytes.size()+40);
  AC_CHECK(maxState<=1200);
  using namespace std::chrono;
  std::vector<long long> cost;
  for(int t=0;t<1200;++t) {
    for(int i=0;i<8;++i) {
      auto& c=r.players[i].input.controls;
      c.held=Automatic | (t%50<10?Crouch:0);c.seen=r.now;c.yaw=i%2==0?0.f:180.f;
      r.players[i].input.lastInput=r.now;
      if(t%42==0) command(r,i,Op::Jump);
      if(t%23==0) command(r,i,Op::Fire);
      if(t%250==0) command(r,i,Op::Rage);
    }
    auto start=steady_clock::now();
    moveTime(r);
    for(int i=0;i<8;i++) {
      AC_CHECK(versusPacket(r,42,i).bytes.size()+40<=1200);
      AC_CHECK(eventPacket(r,42).bytes.size()+40<=1200);
    }
    cost.push_back(duration_cast<microseconds>(steady_clock::now()-start).count());
  }
  std::sort(cost.begin(),cost.end());
  std::printf("VERSUS full packets=%zu/%zu with gateway, tick p95=%lldus p99=%lldus worst=%lldus\n",
              maxState,maxEvent,cost[1140],cost[1188],cost.back());
  AC_CHECK(cost[1188]<20000);
}

AC_TEST(remix_versus_same_tick_goals_do_not_favour_a_seat) {
  auto r=versus();
  r.score={7,7};
  r.damage={{0,1,200,1,false,{},1.f},{1,0,200,1,false,{},1.f}};
  moveTime(r);
  AC_CHECK(r.extra && r.timer==30*kHz && r.score[0]==8 && r.score[1]==8);
  moveTime(r,250);
  hit(r,1,0,200);
  moveTime(r);
  AC_CHECK(r.phase==Phase::Result && r.winner==1 && r.score[1]==9);
}

AC_TEST(remix_versus_four_by_four_class_pairs_and_spawns) {
  for(int map=0;map<2;++map) for(int a=0;a<4;++a) for(int b=0;b<4;++b) {
    auto r=versus(2,map);
    place(r,0,{0,-12},0,a);place(r,1,{0,-10.4f},180,b);
    auto& f=r.players[0].body;auto& t=r.players[1].body;
    AC_CHECK(f.hp==kPvHealth[a] && t.hp==kPvHealth[b] && !f.upgrades && !t.upgrades);
    command(r,0,Op::Fire,0,0,-15);
    moveTime(r);
    AC_CHECK(t.hp<kPvHealth[b] && f.damage==kPvHealth[b]-t.hp && t.hp>0);
    t.hp=1; t.rage=27;
    hit(r,0,1,100);
    moveTime(r,150);
    AC_CHECK(t.hp==kPvHealth[b] && t.rage==27 && !t.fury && t.immune==100);
    command(r,1,Op::Dash);
    moveTime(r);
    AC_CHECK(t.immune==99);
    moveTime(r,100);
    t.dashLock=0;
    command(r,1,Op::Dash);moveTime(r);
    AC_CHECK(t.dash && !t.immune);
  }
}

AC_TEST(remix_versus_rewind_crouched_and_airborne_targets_across_cover) {
  for(int pose=0;pose<3;++pose) {
    auto r=versus();
    place(r,0,{0,-12},0,3);place(r,1,{0,-6},180);
    auto& shooter=r.players[0];auto& target=r.players[1];
    shooter.input.controls.held=Aim;shooter.input.lastInput=r.now;
    auto& t=target.body;
    // Only the historical target occupies this line. Current XZ, stance
    // and altitude are all intentionally different when the shot arrives.
    const auto seen=r.now;
    const float height=pose==2?1.f:0.f;
    t.history.record(seen,t.at,height,pose==1);
    t.at={2,-6};
    moveTime(r,9);
    const float angle=std::atan2(height+(pose==1?kLowEye:kStandEye)-kStandEye,6.f)/kRad;
    r.action(0,Action{1,seen,r.inputEpoch(0),Op::Fire,0,0,angle});
    moveTime(r);
    AC_CHECK(t.hp==20 && r.players[0].body.damage==130);
    // Once the 200 ms window has elapsed the same stale sample must miss.
    shooter.body.cooldown=0;shooter.body.recoil={};
    r.action(0,Action{2,seen,r.inputEpoch(0),Op::Fire,0,0,angle});
    moveTime(r);
    AC_CHECK(t.hp==20 && shooter.body.shots==2);
  }
  auto r=versus();
  // Aim across the low crate, keeping the shooter-to-cover distance fixed.
  const Vec crate=Vec{-2.15f,-8}*r.layout().scale;
  place(r,0,crate+Vec{.35f,-2},0,3);place(r,1,crate+Vec{.35f,2},180);
  auto& enemy=r.players[1];
  enemy.input.controls.held=Crouch;enemy.input.lastInput=r.now;
  moveTime(r);
  AC_CHECK(enemy.body.crouched);
  r.skill(0,0,true);
  AC_CHECK(!enemy.marked);
  command(r,0,Op::Fire,0,0,-8);moveTime(r);
  AC_CHECK(enemy.body.hp==150);
  enemy.input.controls.held=0;moveTime(r);
  r.skill(0,0,true);
  AC_CHECK(enemy.marked==kPvMarkTicks);
  const auto contact=enemy.contact;
  enemy.body.at={0,-17.17f*r.layout().scale-2};
  moveTime(r,3);
  r.skill(0,180,false);
  AC_CHECK(enemy.marked==kPvMarkTicks-3 && (enemy.contact-contact).len()<.001f);
}

AC_TEST(remix_versus_apartment_floor_blocks_shots_scans_melee_and_damage) {
  for(bool upstairs:{true,false}) {
    auto room=versus(2,1);
    const float x=12*room.layout().scale;
    place(room,0,{x,-3},0,3);place(room,1,{x,0},180);
    auto& f=room.players[0].body;auto& t=room.players[1].body;
    (upstairs?f:t).height=3;
    moveTime(room);
    AC_CHECK(std::abs(t.height-f.height)==3.f && f.grounded && t.grounded);
    room.skill(0,0,true);
    command(room,0,Op::Fire,0,0,upstairs?-45.f:45.f);moveTime(room);
    AC_CHECK(!room.players[1].marked && t.hp==150 && f.shots==1);
    f.at={x,-1};moveTime(room);
    f.role=2;f.gun=2;f.recoil={};f.cooldown=0;
    command(room,0,Op::Fire);room.slash(0,f.at,{0,1},true);moveTime(room);
    AC_CHECK(t.hp==150 && f.shots==2 && !f.hits);
  }
}

AC_TEST(remix_versus_respawn_avoids_camped_positions) {
  for(int map:{0,1}) for(int seats:{2,8}) {
    auto r=versus(seats,map);
    auto& p=r.players[0];
    for(const auto& spot:r.layout().starts) {
      r.players[1].body.at=spot;
      p.body.hp=0;
      r.spawn(0,false);
      AC_CHECK((p.body.at-spot).len()>1.5f);
      // In a duel there is always a covered alternative to a camped point.
      const auto gap=p.body.at-spot;
      if(seats==2) AC_CHECK(r.arena().trace(spot,gap.unit(),gap.len(),kStandEye)<gap.len());
    }
  }
}
