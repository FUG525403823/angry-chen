#include "remix/run.hpp"
#include <algorithm>
#include <cmath>

namespace ac::remix {

void Run::hold() {
  int defenders = 0, intruders = 0;
  for (const auto& p : players)
    if (p.online && p.body.hp > 0 && (p.body.at - objective).len() <= 4.8f) ++defenders;
  for (const auto& s : herd) if ((s.at - objective).len() <= 4.8f) ++intruders;
  contested = intruders > defenders;
  if (defenders > 0) ++progress;
  if (mode == Mode::Tour && sector < 2 && progress >= (sector+1)*(required/3)) {
    ++sector;
    objective=layout().nodes[sector==1?1:4];
    resupply(90,24);
    integrity=std::min(100,integrity+15);
  }
  if (elapsed % kHz == 0 && intruders > defenders)
    integrity = std::max(0, integrity - std::min(5, intruders - defenders));
  if (!integrity) { finish(Result::Lost); return; }
  if (progress >= required) complete();
}

void Run::mechanisms() {
  switch (map) {
    case 1: carnival(); break;
    case 2: volcano(); break;
    case 3: market(); break;
    case 4: pinball(); break;
    case 5: station(); break;
    default: break;
  }
}

void Run::evacuate() {
  if (transporting()) return escort();
  if (picked == 15) {
    bool occupied = false;
    contested = false;
    for (const auto& p : players) if (p.online && p.body.hp > 0) {
      if ((p.body.at - objective).len() > 4.6f) contested = true;
      else occupied = true;
    }
    if (occupied && !contested) ++progress;
    if (progress >= required) complete();
    return;
  }
  for (int i = 0; i < 4; ++i) {
    auto& p = players[i];
    int item = -1;
    if (p.online && p.body.hp > 0 && p.body.grounded && !p.body.stagger && p.revive == 0 && (p.input.controls.held & Use)) {
      for (int j = 0; j < 4; ++j)
        if (!(picked & (1 << j)) && (p.body.at - layout().nodes[1+j]).len() < 2.5f) item = j;
    }
    if (p.loot != item || item == -1) p.channel = 0;
    p.loot = item;
    if (item == -1 || ++p.channel < kHz) continue;
    picked |= 1 << item;
    ++carried;
    score += 350;
    p.channel = 0;
    p.loot = -1;
    for (auto& ally : players) if (ally.present) {
      ally.stock(20, 3);
    }
    event(Fx::Pickup,i,layout().nodes[1+item],objective,item);
    if (transporting()) {
      progress=0;
      required=56*kHz;
      resupply(72,24);
    }
    for (int j=0;j<team+1 && herd.size()<kMaxHerd;++j) {
      const auto pos = layout().nodes[1+(item+1+j)%4];
      spawn(j%2 == 0 ? Breed::Runner : Breed::Ram, pos);
    }
  }
}

void Run::escort() {
  bool near = false;
  contested = false;
  for (const auto& p : players)
    if (p.online && p.body.hp > 0 && (p.body.at - objective).len() <= 4.6f) near = true;
  for (const auto& s : herd)
    if (s.hp > 0 && (s.at - objective).len() <= 2.15f) contested = true;
  if (contested && elapsed % kHz == 0) integrity = std::max(0, integrity - 3);
  if (near && !contested) ++progress;
  if (!integrity) { finish(Result::Lost); return; }
  const bool shuttle = mode == Mode::Tour && goal == Goal::Escort;
  float phaseT = static_cast<float>(progress) * (shuttle ? 8.f:4.f) / static_cast<float>(required);
  if (shuttle && phaseT >= 4.f) {
    phaseT=8.f-phaseT;
    if (!sector) {
      sector=1;
      integrity=std::min(100,integrity+30);
      resupply(108,22);
      for(int j=0;j<team+2 && herd.size()<kMaxHerd;++j) {
        spawn(j%2==0?Breed::Runner:Breed::Ram,layout().nodes[1+j%4]);
      }
    }
  }
  const int i = std::min(3, static_cast<int>(phaseT));
  const auto& waypoints = layout().route;
  objective = waypoints[i] + (waypoints[i+1] - waypoints[i]) * (phaseT - static_cast<float>(i));
  // Resolve the new hull before publishing this tick, including turns.
  for (int slot=0;slot<4;++slot) {
    auto& p=players[slot];
    if(!p.online || p.body.hp<=0) continue;
    std::array<Disc,kMaxHerd+8> contacts{};
    p.body.at=movement(slot,contacts).move(p.body.at,{},kPlayerRadius);
  }
  if (progress >= required) {
    if (transporting()) {
      sector=1;
      progress=0;
      required=36*kHz;
      resupply(72,12);
    } else complete();
  }
}

void Run::volcano() {
  if (cooling > 0) { --cooling; return; }
  const int cycle = elapsed % 850;
  // Telegraph for three seconds. Either vent suppresses the active tide.
  if (cycle < 425) return;
  for (int i = 0; i < 4; ++i) {
    auto& p = players[i];
    if (!p.online || p.body.hp <= 0 || !p.body.grounded || p.body.stagger || !(p.input.controls.held & Use) || p.revive) continue;
    for (int index : {1,4}) {
      const auto vent = layout().nodes[index];
      if ((vent - p.body.at).len() > 2.75f) continue;
      cooling = 460;
      event(Fx::Tool,i,vent,{},1);
      for (auto& s : herd) if ((s.at - vent).len() < 7) {
        s.impulse = (s.at - vent).unit() * 21.f;
        s.slow = 88;
      }
      return;
    }
  }
  if (cycle < 575 || elapsed % 35 != 0) return;
  const auto hot = [this](Vec at) { return layout().special(at); };
  for (int i = 0; i < 4; ++i)
    if (players[i].online && hot(players[i].body.at)) wound(i,9,players[i].body.at);
  for (auto& s : herd)
    if (hot(s.at) && !s.boss() && !s.shielded) { s.hp -= 34; s.burn = 32; }
}

void Run::station() {
  const int t = elapsed % 600;
  if (t < 410) return;
  const float side = (elapsed/600)%2 ? -1.f : 1.f;
  const Vec hatch{side * layout().limit,0};
  const auto pull = [=](Vec at) {
    const Vec d = hatch - at;
    const float range = d.len();
    if (range > 15 || std::abs(at.z) > 7) return Vec{};
    return d.unit() * (1.55f - range*.075f);
  };
  for(int i=0;i<4;++i) {
    auto& p=players[i];
    if(!p.online || p.body.hp<=0) continue;
    auto& f=p.body;
    f.force=f.force+pull(f.at);
    if((f.at-hatch).len()<2.1f) {
      wound(i,14,hatch);
      f.force={-side*32,0};
    }
  }
  for(auto& s:herd) {
    if(s.boss()) continue;
    s.impulse=s.impulse+pull(s.at)*1.37f;
    if ((s.at-hatch).len()<2.75f) {
      s.hp-=125;
      s.impulse={-side*40,0};
      event(Fx::Hazard,0,s.at,{},125);
    }
  }
}

void Run::pinball() {
  if (chainClock > 0 && --chainClock==0) combo=0;
  // Arrows along opposite rails accelerate traffic in the indicated direction.
  for(auto& p:players) if(p.online && p.body.hp>0 &&
      std::abs(std::abs(p.body.at.x)-kBoostX)<kBoostWidth && std::abs(p.body.at.z)<kBoostLength)
    p.body.force.z=std::clamp(p.body.force.z+std::copysign(1.45f,p.body.at.x),-12.f,12.f);
  const auto paddles=movingBodies();
  auto contact = [&](Vec at,float radius) {
    for(const auto& b:layout().boxes) {
      if(b.material!=11) continue;
      const Vec gap=at-b.center;
      if (gap.len() < radius+kBumperRange) return gap.unit()*17.f;
    }
    for (const auto& b:paddles)
      if (b.touches(at,radius)) return Vec{-std::copysign(6.9f,b.pivot.x),18};
    return Vec{};
  };
  for(int i=0;i<4;++i) {
    auto& p=players[i];
    if(!p.present || !p.online || p.body.hp<=0) continue;
    const auto impulse=contact(p.body.at,kPlayerRadius);
    for (const auto& b:paddles)
      pushAside(p.body.at,kPlayerRadius,b.nearest(p.body.at),b.radius,i);
    if (p.bounce>0) {--p.bounce; continue;}
    if(impulse.len()<1) continue;
    p.body.force=impulse*1.55f;
    p.bounce=25;
    event(Fx::Dodge,i,p.body.at);
  }
  for(auto& s:herd) {
    if(s.buried()) continue;
    if (s.bounce>0) {--s.bounce;continue;}
    const auto impulse=contact(s.at,s.radius);
    if(impulse.len()<1) continue;
    if (s.boss() && s.shielded && s.state == Intent::Rush) {
      for (const auto& box : layout().boxes) {
        if (box.material == 11 && (box.center-s.at).len() < s.radius+kBumperRange) {
          shieldCrash(s, box.center, s.chargeTarget >= 0 ? s.chargeTarget : nearest(s.at));
          break;
        }
      }
    }
    s.impulse=impulse*1.6f;
    s.bounce=21;
    if(!s.shielded) s.hp-=48;
    combo=std::min(combo+1,15);
    chainClock=150;
    score+=combo*50;
    event(Fx::Hazard,0,s.at,{},48);
  }
}

void Run::market() {
  for (const auto& cart:movingBodies()) {
    const Vec kick=cart.axis*16;
    for (int i=0;i<4;++i) {
      auto& p=players[i];
      if (!p.online || p.body.hp<=0 || !cart.touches(p.body.at,kPlayerRadius)) continue;
      wound(i,10,cart.pivot,kick);
      pushAside(p.body.at,kPlayerRadius,cart.nearest(p.body.at),cart.radius,i);
    }
    for (auto& s:herd) {
      if (s.buried() || !cart.touches(s.at,s.radius) || s.flashes>0 || s.shielded) continue;
      s.impulse = kick;
      s.hp -= 54;
      s.flashes = 9;
      event(Fx::Hazard,0,s.at,{},54);
    }
  }
  for (auto& s : herd) if (frozen(s.at)) s.slow = 18;
}

void Run::carnival() {
  const auto [carousel,train]=movingBodies();
  const auto strike = [&](Vec at, float radius) {
    if (carousel.touches(at,radius))
      return carousel.axis.right() * ((at-carousel.pivot).dot(carousel.axis)>0 ? 12.f : -12.f);
    if (train.touches(at,radius)) return Vec{17,0};
    return Vec{};
  };
  for (int i=0; i<4; ++i) {
    auto& p=players[i];
    if (!p.online || p.body.hp<=0) continue;
    const auto kick=strike(p.body.at,kPlayerRadius);
    pushAside(p.body.at,kPlayerRadius,carousel.nearest(p.body.at),carousel.radius,i);
    pushAside(p.body.at,kPlayerRadius,train.nearest(p.body.at),train.radius,i);
    if (kick.len() > 0) wound(i,8,p.body.at - kick,kick);
  }
  for (auto& s : herd) {
    if(s.buried()) continue;
    const auto kick = strike(s.at,s.radius);
    if (kick.len() <= 0 || s.flashes > 0 || s.shielded) continue;
    s.hp -= 38; s.flashes = 9;
    s.impulse = kick;
    event(Fx::Hazard,0,s.at,{},38);
  }
}
}  // namespace ac::remix
