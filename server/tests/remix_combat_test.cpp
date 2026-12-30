#include "tiny_test.hpp"
#include "remix/combat.hpp"
#include "remix/wire.hpp"

using namespace ac::remix;
namespace {
Writer clickPacket(Tick seq, Tick sample, int x = -1) {
  Writer w(Packet::Input);
  w.token(9); w.u32(sample); w.u32(1); w.u32(12);
  w.fixed(30); w.fixed(-12.5f); w.u8(x); w.u8(1); w.u8(Sprint); w.u8(1);
  w.u32(seq); w.u32(1); w.u32(12); w.u8(1); w.u8(0);
  w.fixed(15); w.fixed(5); w.u8(0); w.u8(1);
  return w;
}
bool parse(const Writer& w, Inbox& q) {
  Reader r{w.bytes};
  Packet k{};
  return r.header(k) && k == Packet::Input && r.token() == 9 && acceptInput(r, 7, 12, q);
}
}  // namespace

AC_TEST(remix_ordered_clicks_and_independent_latest_axis) {
  Inbox q;
  AC_CHECK(parse(clickPacket(2, 2), q));
  AC_CHECK(!q.pop());
  AC_CHECK(parse(clickPacket(1, 1, 1), q));
  AC_CHECK_EQ(q.controls.x, -1);
  AC_CHECK_EQ(q.pop()->seq, 1u);
  AC_CHECK_EQ(q.pop()->seq, 2u);
  AC_CHECK(parse(clickPacket(1, 3), q));
  AC_CHECK(!q.pop());
  q.idle(23);
  AC_CHECK_EQ(q.controls.held, 0);
}

AC_TEST(remix_wire_rejects_partial_extra_wrong_version_before_mutation) {
  Inbox q;
  auto w = clickPacket(1, 1);
  w.bytes.push_back(0);
  AC_CHECK(!parse(w, q));
  w.bytes.pop_back();
  w.bytes[2] = 3;
  AC_CHECK(!parse(w, q));
  w.bytes[2] = 4;
  w.bytes[4] ^= 1;
  AC_CHECK(!parse(w, q));
  w.bytes[4] ^= 1;
  while (!w.bytes.empty()) {
    w.bytes.pop_back();
    AC_CHECK(!parse(w, q));
  }
  AC_CHECK(!parse(clickPacket(1, 1, 127), q));
  AC_CHECK(!q.pop());
  AC_CHECK_EQ(q.controls.frame, 0u);
}

AC_TEST(remix_wire_wide_kit_then_ready_is_atomic_and_preserves_next_edge) {
  Writer w(Packet::Input);
  w.token(9); w.u32(5); w.u32(1); w.u32(12);
  w.fixed(0); w.fixed(0); w.u8(1); w.u8(0); w.u8(0); w.u8(2);
  w.u32(1); w.u32(1); w.u32(12); w.u8(static_cast<int>(Op::Kit)); w.u16(0x9d1);
  w.fixed(-37); w.fixed(5); w.u8(0); w.u8(1);
  w.u32(2); w.u32(1); w.u32(12); w.u8(static_cast<int>(Op::Ready)); w.u8(1);
  w.fixed(23); w.fixed(-10); w.u8(-1); w.u8(0);
  Inbox q;
  AC_CHECK(parse(w,q) && parse(w,q));
  const auto kit = q.pop(), ready = q.pop();
  AC_CHECK(kit && kit->op==Op::Kit && kit->value==0x9d1 && kit->z==1 && kit->yaw==-37);
  AC_CHECK(ready && ready->op==Op::Ready && ready->value==1 && ready->x==-1 && ready->pitch==-10);
  AC_CHECK(!q.pop() && q.ack==2 && q.controls.frame==5);
  Inbox clean;
  w.u8(0);
  AC_CHECK(!parse(w,clean) && !clean.pop() && clean.controls.frame==0);
  w.bytes.pop_back();
  while (!w.bytes.empty()) {
    w.bytes.pop_back();
    AC_CHECK(!parse(w,clean) && !clean.pop() && clean.controls.frame==0);
  }
}

AC_TEST(remix_100_pistol_taps_repeated_after_loss_are_100_shots) {
  Fighter p;
  p.gun = 0;
  Inbox q;
  Tick now = 1;
  for (Tick i = 1; i <= 100; ++i) {
    if (p.ammo[0] == 0) {
      AC_CHECK(p.startReload());
      while (p.reload) p.step(now++, {}, {}, {});
    }
    for (int j = 0; j < 10; ++j) {
      if (j < 3 && !(i % 5 == 0 && j == 0)) AC_CHECK(parse(clickPacket(i, now), q));
      q.sample({now + 1}, now);
      while (auto edge = q.pop()) AC_CHECK(p.press(*edge));
      p.step(now++, {}, {}, {});
    }
  }
  AC_CHECK_EQ(q.ack, 100u);
  AC_CHECK_EQ(p.shots, 100);
  AC_CHECK_EQ(p.reserve[0], -1);
}

AC_TEST(remix_dash_four_metres_cooldown_slide_and_reload_interruption) {
  Fighter p;
  Action a{1, 0, 1, Op::Dash, 0, 0, 0, 1, 0};
  AC_CHECK(p.press(a));
  for (int t = 1; t <= 10; ++t) p.step(t, {}, {}, {});
  AC_CHECK(std::abs(p.at.x - 4.f) < .001f && std::abs(p.at.z) < .001f);
  AC_CHECK(!p.press(a));
  for (int t = 11; t <= 100; ++t) p.step(t, {}, {}, {});
  AC_CHECK(p.press(a));
  const Box wall{{5, 0}, {.1f, 5}, 2, 1};
  for (int t = 101; t <= 110; ++t) p.step(t, {}, {24, {&wall, 1}}, {});
  AC_CHECK(p.at.x < 4.6f);
  p.gun = 2;
  p.ammo[2] = 0;
  AC_CHECK(p.startReload());
  for (int t = 111; t < 111 + kWeapons[2].reload; ++t) p.step(t, {}, {}, {});
  AC_CHECK(p.reload > 0 && p.ammo[2] == 1);
  AC_CHECK(p.press({1, 0, 1, Op::Fire}));
  AC_CHECK(p.step(140, {}, {}, {}));
  AC_CHECK(p.reload == 0 && p.ammo[2] == 0);
}

AC_TEST(remix_rewinds_moving_sheep_to_200ms_and_respects_solid_cover) {
  Sheep sheep;
  sheep.at = {6, 9};
  sheep.history.record(90, {0, 9});
  sheep.history.record(91, {4, 9});
  Fighter p;
  p.gun = 0;
  AC_CHECK(p.press({1, 90, 1, Op::Fire, 0, 0, -5}));
  const auto hit = p.step(100, {}, {}, {&sheep, 1});
  AC_CHECK(hit && hit->hits.size() == 1);
  const int hp = sheep.hp;
  p.cooldown = 0;
  AC_CHECK(p.press({2, 80, 1, Op::Fire, 0, 0, -5}));
  AC_CHECK(p.step(101, {}, {}, {&sheep, 1})->hits.empty());
  AC_CHECK_EQ(sheep.hp, hp);
  const Box wall{{0, 5}, {4, .5f}, 2, 1};
  sheep.at = {0, 9};
  p.cooldown = 0;
  AC_CHECK(p.press({3, 105, 1, Op::Fire, 0, 0, -5}));
  AC_CHECK(p.step(105, {}, {24, {&wall, 1}}, {&sheep, 1})->hits.empty());
  AC_CHECK_EQ(sheep.hp, hp);
}

AC_TEST(remix_first_trace_retains_ground_cover_and_empty_sky_height) {
  Fighter p;
  p.gun = 0;
  AC_CHECK(p.press({1, 0, 1, Op::Fire, 0, 0, -45}));
  const auto ground = p.step(1, {}, {}, {});
  AC_CHECK(ground && std::abs(ground->endHeight) < .01f && std::abs(ground->end.z-1.55f) < .01f);
  for (Tick t = 2; t <= 25; ++t) p.step(t, {}, {}, {});
  const Box wall{{0, 5}, {4, .5f}, 2, 1};
  AC_CHECK(p.press({2, 0, 1, Op::Fire, 0, 0, 0}));
  const auto cover = p.step(26, {}, {24, {&wall, 1}}, {});
  AC_CHECK(cover && std::abs(cover->endHeight - 1.55f) < .01f && std::abs(cover->end.z - 4.5f) < .01f);
  for (Tick t = 27; t <= 50; ++t) p.step(t, {}, {}, {});
  AC_CHECK(p.press({3, 0, 1, Op::Fire, 0, 0, 40}));
  const auto sky = p.step(51, {}, {}, {});
  AC_CHECK(sky && sky->endHeight < 0.f);
}

AC_TEST(remix_crossfire_bursts_do_not_auto_chain_and_held_has_bounded_rate) {
  Fighter p;
  p.rage = 100;
  AC_CHECK(p.press({1, 0, 1, Op::Rage}));
  AC_CHECK(!p.press({2, 0, 1, Op::Rage}));
  Sheep herd[2];
  herd[0].at = {0, 9}; herd[1].at = {3, 9}; herd[1].id = 1;
  Controls s{}; s.held = Automatic; s.pitch = -5;
  const auto shot=p.step(1,s,{},herd);
  AC_CHECK(shot && shot->relay && shot->hits.size()==1);
  for (Tick i = 2; i <= 400; ++i) p.step(i, s, {}, herd);
  AC_CHECK_EQ(p.fury, 0);
  AC_CHECK(p.shots > 30 && p.shots < 100);
}

AC_TEST(remix_rifle_pattern_recoil_control_and_recovery) {
  Fighter hip, braced;
  Controls shoot{}, aim{};
  shoot.held = Automatic;
  aim.held = Automatic | Aim;
  const Box wall{{0, 12}, {10, .05f}, 10, 1};
  const Arena range{24, {&wall, 1}};
  const float resting = hip.cone();
  float left = 0, right = 0, high = 0, controlled = 0;
  for (Tick t = 1; t <= 51; ++t) {
    aim.pitch = -braced.recoil.pitch;
    aim.yaw = -braced.recoil.yaw;
    auto a = hip.step(t, shoot, range, {});
    auto b = braced.step(t, aim, range, {});
    AC_CHECK(bool(a) == bool(b));
    if (!a) continue;
    if (t == 1) {
      AC_CHECK(std::abs(b->end.x) < .001f && std::abs(b->endHeight - 1.55f) < .001f);
      AC_CHECK(hip.recoil.pitch > 1 && hip.cone() > resting);
    }
    left = std::min(left, a->end.x);
    right = std::max(right, a->end.x);
    high = std::max(high, a->endHeight);
    controlled = std::max(controlled, std::abs(b->endHeight - 1.55f));
  }
  AC_CHECK(left < -.1f && right > .1f && high > 2.3f && controlled < .35f);
  AC_CHECK(hip.recoil.pitch > 3 && braced.recoil.pitch < hip.recoil.pitch);
  AC_CHECK(hip.cone() > 3 * resting && braced.cone() < hip.cone());
  AC_CHECK(braced.press({1, 0, 1, Op::Switch, 0}));
  AC_CHECK(!braced.recoil.pitch && !braced.recoil.yaw && !braced.recoil.bloom);
  for (Tick t = 52; t <= 76; ++t) hip.step(t, {}, range, {});
  AC_CHECK(!hip.recoil.pitch && !hip.recoil.yaw && hip.cone() == resting);
  Controls moving{}; moving.x = 1;
  hip.step(77, moving, range, {});
  const float walking = hip.cone();
  moving.held = Sprint;
  hip.step(78, moving, range, {});
  AC_CHECK(hip.cone() > walking && walking > resting);
}

AC_TEST(remix_shotgun_one_impulse_and_machine_gun_bracing) {
  Fighter shotgun, heavy;
  shotgun.gun = 2;
  AC_CHECK(shotgun.press({1, 0, 1, Op::Fire}));
  auto shot = shotgun.step(1, {}, {}, {});
  AC_CHECK(shot && shot->pattern.count == 8 && shotgun.shots == 1);
  AC_CHECK(shotgun.ammo[2] == 5 && shotgun.recoil.pitch == kWeapons[2].recoil);
  float lo = 0, hi = 0;
  for (const auto& pellet : shot->pattern.extra) {
    lo = std::min(lo, pellet.at.x);
    hi = std::max(hi, pellet.at.x);
  }
  AC_CHECK(lo < -.5f && hi > .5f);
  heavy.choose(1);
  const float initial = heavy.cone();
  Controls held{}; held.held = Automatic;
  float peak = 0;
  for (Tick t = 1; t <= 106; ++t) {
    heavy.step(t, held, {}, {});
    peak = std::max(peak, heavy.recoil.pitch);
  }
  AC_CHECK(heavy.sustained == 12 && heavy.cone() < initial && heavy.recoil.pitch < peak);
}

AC_TEST(remix_firearm_paths_recover_and_project_the_real_pellet_groups) {
  // The front face is eight metres from the eye. Measure actual traced
  // impacts rather than copying the spread formula into the test.
  const Box wall{{0,8.05f},{8,.05f},8,1};
  const Arena range{24,{&wall,1}};
  for (const int id : {0,1,2,3,4,7,8}) {
    Fighter f;
    f.choose(id >= 7 ? 3 : id >= 3 ? 1 : 0);
    f.gun = id == 0 ? 0 : (id % 2 ? 1 : 2);
    AC_CHECK_EQ(f.weaponId(f.gun), id);
    const auto& w = kWeapons[id];
    const float forecast = f.cone(true);
    AC_CHECK(f.press({1,0,1,Op::Fire}));
    const auto shot = f.step(1,{},range,{});
    AC_CHECK(shot && shot->pattern.step == 0 && shot->pattern.count+1 == w.pellets);
    AC_CHECK(f.ammo[f.gun] == w.clip-1 && f.shots == 1 && f.recoil.pitch == w.recoil);
    AC_CHECK(std::abs(f.cone()-forecast) < .001f);
    const float firstYaw = f.recoil.yaw;
    float width = 0, height = 0;
    if (w.pellets > 1) {
      AC_CHECK(std::abs(shot->end.z-8) < .001f && std::abs(shot->end.x) < .001f);
      float left=0, right=0, top=0, bottom=0;
      for (int i=0; i<shot->pattern.count; ++i) {
        const auto& hit=shot->pattern.extra[i];
        AC_CHECK(hit.solid && std::abs(hit.at.z-8) < .001f);
        left=std::min(left,hit.at.x); right=std::max(right,hit.at.x);
        top=std::max(top,hit.height-1.55f); bottom=std::min(bottom,hit.height-1.55f);
      }
      width=right-left; height=top-bottom;
      AC_CHECK(id==2 ? width>1 && std::abs(width-height)<.01f : width>2.4f && width>2.1f*height);
    }
    for (Tick t=2;t<=32;++t) f.step(t,{},range,{});
    AC_CHECK(f.recoil.pitch == 0 && f.recoil.yaw == 0 && f.recoil.bloom == 0);
    AC_CHECK_EQ(f.recoil.next,id==4?1:0);
    Controls aim{}; aim.held=Aim;
    f.step(33,aim,range,{});
    if (id==0 || id==1 || id==7) AC_CHECK(f.cone()==0);
    const float aimed=f.cone();
    AC_CHECK(f.press({2,0,1,Op::Fire}));
    const auto next=f.step(34,aim,range,{});
    AC_CHECK(next && f.recoil.pitch>0 && f.recoil.pitch<w.recoil);
    AC_CHECK((firstYaw*f.recoil.yaw < 0) == (id==4));
    std::printf("FIREARM %d hipYaw=%.2f hipRise=%.2f aimedRise=%.2f aimedCone=%.2f group=%.2fx%.2fm\n",
                id,firstYaw,w.recoil,f.recoil.pitch,aimed,width,height);
  }
}

AC_TEST(remix_short_burst_rifle_climbs_smg_sweeps_and_heavy_braces) {
  for (const int id : {1,3,8}) {
    Fighter f;
    f.choose(id==1?0:id==3?1:3);
    f.gun=id==8?2:1;
    Controls input{}; input.held=Automatic;
    float lo=0,hi=0,peak=0;
    int previous=0;
    for (Tick t=1;f.shots<14 && t<100;++t) {
      auto shot=f.step(t,input,{},{});
      if (!shot) continue;
      AC_CHECK_EQ(shot->pattern.step,previous);
      previous=f.recoil.next;
      if (f.shots==3 && id==1) AC_CHECK(std::abs(f.recoil.yaw)<.35f);
      if (f.shots==3 && id==8) AC_CHECK(f.recoil.yaw < -.95f);
      lo=std::min(lo,f.recoil.yaw); hi=std::max(hi,f.recoil.yaw);
      peak=std::max(peak,f.recoil.pitch);
    }
    AC_CHECK_EQ(f.shots,14);
    if (id==1) AC_CHECK(peak>3.5f && hi>.8f && lo<-.7f);
    if (id==8) AC_CHECK(peak<3.1f && hi>1 && lo<-1 && f.cone()>4);
    if (id==3) AC_CHECK(f.sustained==12 && f.recoil.pitch<peak*.6f && f.cone()<1);
    std::printf("BURST %d yaw=%.2f..%.2f peak=%.2f final=%.2f cone=%.2f\n",
                id,lo,hi,peak,f.recoil.pitch,f.cone());
    AC_CHECK(f.press({1,0,1,Op::Switch,0}));
    AC_CHECK(f.recoil.next==0 && f.recoil.pitch==0 && f.sustained==0);
  }
}
