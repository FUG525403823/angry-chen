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
    default: break;
  }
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
