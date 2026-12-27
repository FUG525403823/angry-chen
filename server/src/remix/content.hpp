// Generated from content/remix.json by node tools/remix-content.mjs.
#pragma once
#include <array>
#include <cstdint>
namespace ac::remix {
inline constexpr std::uint32_t kContent = 0x5f463facu;
inline constexpr int kProtocol = 4;
inline constexpr int kHz = 50;
inline constexpr int kDashTicks = 10;
inline constexpr int kDashCooldown = 100;
inline constexpr int kDashMeters = 4;
inline constexpr float kWalk = 6.4f;
inline constexpr float kSprint = 9.1f;
struct Weapon { int clip, reserve, interval, reload, damage, pellets; float spread, range; };
inline constexpr std::array<Weapon, 3> kWeapons{{
  {12, -1, 9, 49, 39, 1, 0, 54},
  {30, 180, 5, 72, 23, 1, 0.75f, 48},
  {6, 42, 29, 21, 18, 9, 6, 22},
}};
}  // namespace ac::remix
