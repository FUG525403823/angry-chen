#include "remix/run.hpp"
#include <algorithm>
#include <cmath>

namespace ac::remix {

void Run::hold() {
  int defenders = 0, intruders = 0;
  for (const auto& p : players)
    if (p.online && p.body.hp > 0 && (p.body.at - objective).len() <= 4.8f) ++defenders;
  for (const auto& s : herd) if ((s.at - objective).len() <= 4.8f) ++intruders;
  if (defenders > 0) ++progress;
  if (elapsed % kHz == 0 && intruders > defenders)
    integrity = std::max(0, integrity - std::min(5, intruders - defenders));
  if (!integrity) { finish(Result::Lost); return; }
  if (progress >= required) complete();
}

void Run::mechanisms() {
  switch (map) {
    case 1: carnival(); break;
    case 2: volcano(); break;
    default: break;
  }
}

void Run::evacuate() {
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
    if (p.online && p.body.hp > 0 && p.revive == 0 && (p.input.controls.held & Use)) {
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
      ally.body.reserve[1] += 20;
      ally.body.reserve[2] += 3;
    }
    event(Fx::Pickup,i,layout().nodes[1+item],objective,item);
    for (int j=0;j<team+1 && herd.size()<36;++j) {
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
  const float phaseT = static_cast<float>(progress) * 4 / static_cast<float>(required);
  const int i = std::min(3, static_cast<int>(phaseT));
  const auto& route = layout().route;
  objective = route[i] + (route[i+1] - route[i]) * (phaseT - static_cast<float>(i));
  if (progress >= required) complete();
}

void Run::volcano() {
  if (cooling > 0) { --cooling; return; }
  const int cycle = elapsed % 850;
  // Telegraph for three seconds. Either vent suppresses the active tide.
  if (cycle < 425) return;
  for (int i = 0; i < 4; ++i) {
    auto& p = players[i];
    if (!p.online || p.body.hp <= 0 || !(p.input.controls.held & Use) || p.revive) continue;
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
  const auto hot = [](Vec at) { return std::abs(std::abs(at.z) - 8.f) < 1.6f && std::abs(at.x) < 10; };
  for (int i = 0; i < 4; ++i)
    if (players[i].present && hot(players[i].body.at)) wound(i,9,players[i].body.at);
  for (auto& s : herd)
    if (hot(s.at) && !s.boss() && !s.shielded) { s.hp -= 34; s.burn = 32; }
}

void Run::carnival() {
  // The rail and carousel positions derive from the replicated encounter clock.
  const auto axis = forward(static_cast<float>(elapsed) * .84f);
  const Vec center{5,0};
  const int trainTick = elapsed % 500;
  const Vec train{-29 + static_cast<float>(trainTick) * .27f, -10};
  const auto strike = [&](Vec at, float radius) {
    const auto offset = at - center;
    const float along = std::clamp(offset.dot(axis),-5.8f,5.8f);
    if ((offset - axis * along).len() < radius + .46f)
      return axis.right() * (along > 0 ? 12.f : -12.f);
    if (std::abs(at.z - train.z) < radius + .83f && std::abs(at.x - train.x) < radius + 2.9f)
      return Vec{17,0};
    return Vec{};
  };
  for (int i=0; i<4; ++i) {
    const auto& p = players[i];
    if (!p.present) continue;
    const auto kick = strike(p.body.at,.38f);
    if (kick.len() > 0) wound(i,8,p.body.at - kick,kick);
  }
  for (auto& s : herd) {
    const auto kick = strike(s.at,s.radius);
    if (kick.len() <= 0 || s.flashes > 0 || s.shielded) continue;
    s.hp -= 38; s.flashes = 9;
    s.impulse = kick;
    event(Fx::Hazard,0,s.at,{},38);
  }
}
}  // namespace ac::remix
