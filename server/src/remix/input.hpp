#pragma once
#include "remix/content.hpp"
#include "remix/geometry.hpp"
#include <array>
#include <cstdint>
#include <optional>

namespace ac::remix {

using Tick = std::uint32_t;
enum Held : int { Sprint = 1, Aim = 2, Automatic = 4, Use = 8, Crouch = 16 };
enum class Op : int {
  Fire = 1, Reload, Dash, Rage, Switch, Tool, Ping, Ready, Loaded, Pick,
  Vote, Again, Extract, Leave, Loadout, Pause, Configure, Parry, Kit, Gadget, Jump, Side, Hero, Style, PickCourt, Max
};
struct Controls {
  Tick frame = 0, seen = 0;
  float yaw = 0, pitch = 0;
  int x = 0, z = 0, held = 0;
  Vec direction() const {
    const auto f = forward(yaw);
    return (f * static_cast<float>(z) + f.right() * static_cast<float>(x)).unit();
  }
};
struct Action {
  Tick seq = 0, seen = 0, phase = 0;
  Op op = Op::Fire;
  int value = 0;
  float yaw = 0, pitch = 0;
  int x = 0, z = 0;
};

// Held state can supersede an older sample. Edges instead occupy a bounded,
// ordered resend window. A frame ACK never discards a pending click.
struct Inbox {
  Tick ack = 0, lastInput = 0;
  Controls controls{};
  std::array<std::optional<Action>, 32> pending{};
  void sample(Controls input, Tick now) {
    if (input.frame <= controls.frame) return;
    controls = input;
    lastInput = now;
  }
  void receive(Action action) {
    if (action.seq <= ack || action.seq - ack > pending.size()) return;
    auto& slot = pending[action.seq % pending.size()];
    if (!slot) slot = action;
  }
  std::optional<Action> pop() {
    auto& slot = pending[(ack + 1) % pending.size()];
    if (!slot) return {};
    ++ack;
    auto copy = slot;
    slot.reset();
    return copy;
  }
  void idle(Tick now) {
    if (now - lastInput > 15) controls.held = controls.x = controls.z = 0;
  }
};
}  // namespace ac::remix
