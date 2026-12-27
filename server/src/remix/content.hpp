// Generated from content/remix.json by node tools/remix-content.mjs.
#pragma once
#include "remix/geometry.hpp"
#include <array>
#include <cstdint>
namespace ac::remix {
inline constexpr std::uint32_t kContent = 0xb5d25da8u;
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
struct MapInfo { int act; float limit; std::span<const Box> boxes; std::array<Vec,5> route, nodes; };
inline constexpr std::array<Box, 10> kBoxes0{{
  {{-11, -9}, {3, 1.3f}, 2.5f, 0},
  {{10, -8}, {1.4f, 3}, 2.15f, 0},
  {{16, 3}, {2, 2}, 3, 1},
  {{-16, 5}, {2, 3.4f}, 3.8f, 1},
  {{-6, 9}, {2.7f, 1.3f}, 2.1f, 0},
  {{8, 11}, {2.8f, 1.2f}, 2.6f, 0},
  {{-4, -3}, {1.2f, 1.2f}, 1.25f, 0},
  {{5, 2}, {1.4f, 1.4f}, 1.5f, 0},
  {{-18, -14}, {0.35f, 3}, 1.5f, 2},
  {{18, 13}, {0.35f, 3}, 1.5f, 2},
}};
inline constexpr std::array<MapInfo, 1> kMaps{{
  {1, 24, kBoxes0, {{{0, -16}, {5, -8}, {0, 0}, {-1, 8}, {0, 17}}}, {{{0, 0}, {-15, -5}, {15, -12}, {-13, 14}, {14, 13}}}},
}};
inline constexpr int kCards = 6;
}  // namespace ac::remix
