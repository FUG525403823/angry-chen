// Generated from content/remix.json by node tools/v3/content.mjs.
#pragma once
#include "remix/geometry.hpp"
#include <array>
#include <cstdint>
namespace ac::remix {
inline constexpr std::uint32_t kContent = 0xeac3453bu;
inline constexpr int kProtocol = 4;
inline constexpr int kHz = 50;
inline constexpr int kDashTicks = 10;
inline constexpr int kDashCooldown = 100;
inline constexpr int kDashMeters = 4;
inline constexpr float kWalk = 6.4f;
inline constexpr float kSprint = 9.1f;
inline constexpr int kParryTicks = 12;
inline constexpr int kParryCooldown = 45;
inline constexpr int kStaggerTicks = 20;
inline constexpr float kPlayerRadius = 0.38f;
inline constexpr float kTravelStep = 0.15f;
inline constexpr float kAllyPush = 2.4f;
inline constexpr float kSupplyWidth = 0.61f;
inline constexpr float kSupplyDepth = 0.41f;
inline constexpr float kSupplyHeight = 1.55f;
inline constexpr float kCacheRadius = 0.76f;
inline constexpr float kCartRadius = 0.91f;
inline constexpr float kCartOffset = 0.41f;
struct Difficulty { float health, speed, damage; };
inline constexpr std::array<Difficulty, 4> kDifficulties{{
  {0.74f, 0.81f, 0.6f},
  {1, 1, 1},
  {1.24f, 1.12f, 1.35f},
  {1.51f, 1.26f, 1.74f},
}};
struct Weapon { int clip, reserve, interval, reload, damage, pellets; float spread, range; };
inline constexpr std::array<Weapon, 9> kWeapons{{
  {12, -1, 9, 46, 20, 1, 0, 54},
  {30, 180, 5, 65, 30, 1, 0.58f, 48},
  {6, 42, 29, 19, 18, 9, 5.7f, 22},
  {75, 300, 5, 111, 32, 1, 1.95f, 52},
  {4, 36, 21, 18, 16, 8, 8.4f, 17},
  {0, -1, 15, 0, 108, 1, 62, 2.76f},
  {0, -1, 37, 0, 212, 1, 180, 3.42f},
  {8, 64, 24, 81, 98, 1, 0, 86},
  {40, 240, 3, 56, 18, 1, 1.3f, 33},
}};
inline constexpr std::array<std::array<int,3>,4> kLoadouts{{
  {0, 1, 2},
  {0, 3, 4},
  {0, 5, 6},
  {0, 7, 8},
}};
struct MapInfo { int act; float limit; std::span<const Box> boxes, solids; std::array<Vec,5> route, nodes; std::array<Vec,2> stations; Vec start, bossStart; std::span<const Vec> zones; };
template<std::size_t N> constexpr auto withStations(const std::array<Box,N>& boxes, std::array<Vec,2> stations) {
  std::array<Box,N+2> all{};
  for (std::size_t i=0;i<N;++i) all[i]=boxes[i];
  for (std::size_t i=0;i<2;++i)
    all[N+i]={stations[i],{kSupplyWidth,kSupplyDepth},kSupplyHeight,-1};
  return all;
}
inline constexpr std::array<Box, 30> kBoxes0{{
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
  {{-6.22f, 28}, {0.28f, 4.2f}, 5.8f, 15},
  {{6.22f, 28}, {0.28f, 4.2f}, 5.8f, 15},
  {{-4.7f, 24}, {1.6f, 0.2f}, 5.8f, 15},
  {{4.7f, 24}, {1.6f, 0.2f}, 5.8f, 15},
  {{-4.7f, 32}, {1.6f, 0.2f}, 5.8f, 15},
  {{4.7f, 32}, {1.6f, 0.2f}, 5.8f, 15},
  {{-11, 28}, {1.84f, 1.84f}, 10, 16},
  {{17, 28}, {2.35f, 2.35f}, 9, 16},
  {{-27, -8}, {2.35f, 2.35f}, 9, 16},
  {{-28, -20}, {0.17f, 4}, 1.45f, 17},
  {{-24, -25}, {4.2f, 0.16f}, 1.45f, 17},
  {{-17, -23}, {0.15f, 2}, 1.45f, 17},
  {{-24, 14}, {4, 1}, 2.4f, 0},
  {{-19, 20}, {1.3f, 3}, 2, 0},
  {{-27, 24}, {3, 1}, 2.3f, 0},
  {{-24, 30}, {1, 1}, 1.6f, 0},
  {{14, -21}, {3, 1.4f}, 2.5f, 0},
  {{25, -5}, {1.8f, 3}, 3.4f, 1},
  {{24, 16}, {2.3f, 1.2f}, 2.2f, 0},
  {{26, -25}, {0.35f, 4}, 1.5f, 2},
}};
inline constexpr auto kSolid0 = withStations(kBoxes0, {{{-14, -19}, {20, 10}}});
inline constexpr std::array<Vec,8> kZones0{{{0, -25}, {-23, -20}, {23, -19}, {-23, 0}, {-24, 21}, {0, 0}, {0, 29}, {24, 21}}};
inline constexpr std::array<Box, 23> kBoxes1{{
  {{5, 0}, {1.65f, 1.65f}, 5, 3},
  {{-12, -6}, {2, 1.3f}, 2.75f, 4},
  {{12, -6}, {3, 1.35f}, 2.55f, 4},
  {{-13, 8}, {3, 1.5f}, 3, 4},
  {{12, 8}, {1.5f, 3}, 3.5f, 5},
  {{-6, 13}, {1.4f, 1.4f}, 2.25f, 5},
  {{6, -14}, {1.2f, 2}, 2.3f, 5},
  {{-17, -14}, {1.5f, 1.5f}, 2.5f, 5},
  {{-19, 0}, {1.35f, 2}, 2.5f, 5},
  {{18, 14}, {2, 1.25f}, 3, 4},
  {{-27, -23}, {2.5f, 1.8f}, 3.1f, 4},
  {{-19, -27}, {2.6f, 1.6f}, 2.9f, 4},
  {{15, -23}, {2.7f, 1.7f}, 2.9f, 4},
  {{26, -18}, {1.5f, 3}, 3, 5},
  {{26, 3}, {2, 2}, 3, 5},
  {{-26, 1}, {1.5f, 3}, 2.6f, 5},
  {{-22, 14}, {2.8f, 1.5f}, 3.1f, 4},
  {{-26, 26}, {2, 2}, 2, 5},
  {{10, 19}, {2.1f, 1.5f}, 2.8f, 4},
  {{-14, 31}, {1.1f, 1}, 3.2f, 18},
  {{-2, 31}, {1.1f, 1}, 3.2f, 18},
  {{24, 23}, {3, 2}, 3, 4},
  {{12, 30}, {2, 1}, 1.9f, 5},
}};
inline constexpr auto kSolid1 = withStations(kBoxes1, {{{-18, -22}, {20, 9}}});
inline constexpr std::array<Vec,7> kZones1{{{0, -26}, {-24, -18}, {20, -11}, {1, 1}, {-24, 6}, {-12, 21}, {15, 24}}};
inline constexpr std::array<Box, 10> kBoxes2{{
  {{-13, -14}, {2.5f, 2.5f}, 3.3f, 6},
  {{10, -14}, {2.35f, 1.7f}, 2.55f, 6},
  {{-15, 4}, {2, 3}, 3.5f, 6},
  {{-4, 1}, {1.45f, 2.6f}, 1.95f, 7},
  {{9, 1}, {2.5f, 2.45f}, 3.3f, 7},
  {{-10, 11}, {2.7f, 2}, 2.6f, 6},
  {{6, 13}, {1.75f, 2.75f}, 2.5f, 6},
  {{16, 13}, {2.5f, 1.5f}, 3, 7},
  {{-20, -7}, {1, 2}, 2, 6},
  {{17, -5}, {1, 2}, 3, 6},
}};
inline constexpr auto kSolid2 = withStations(kBoxes2, {{{-6, -13}, {12, 6}}});
inline constexpr std::array<Vec,1> kZones2{{{0, 0}}};
inline constexpr std::array<Box, 10> kBoxes3{{
  {{-10, 0}, {1.38f, 5}, 3.13f, 8},
  {{10, 0}, {1.38f, 5}, 3.13f, 8},
  {{-17, 0}, {1.37f, 5}, 3.13f, 8},
  {{17, 0}, {1.38f, 5}, 3.13f, 8},
  {{-15, -16}, {4.3f, 1.4f}, 1.55f, 9},
  {{15, 16}, {4.3f, 1.4f}, 1.55f, 9},
  {{13, -16}, {3.4f, 1.4f}, 1.55f, 9},
  {{-13, 16}, {3.4f, 1.4f}, 1.55f, 9},
  {{0, 3}, {1.28f, 1.42f}, 1.83f, 10},
  {{0, -6}, {1.25f, 1.58f}, 1.8f, 10},
}};
inline constexpr auto kSolid3 = withStations(kBoxes3, {{{-8, -12}, {7, 12}}});
inline constexpr std::array<Vec,1> kZones3{{{0, 0}}};
inline constexpr std::array<Box, 21> kBoxes4{{
  {{-10, -6}, {1.32f, 1.32f}, 1.5f, 11},
  {{10, -6}, {1.32f, 1.32f}, 1.5f, 11},
  {{-11, 7}, {1.32f, 1.32f}, 1.5f, 11},
  {{11, 7}, {1.32f, 1.32f}, 1.5f, 11},
  {{-4, 12}, {1.27f, 1.27f}, 1.5f, 11},
  {{4, 12}, {1.27f, 1.27f}, 1.5f, 11},
  {{-17, 0}, {1.52f, 3.6f}, 1.72f, 12},
  {{17, 0}, {1.52f, 3.6f}, 1.72f, 12},
  {{0, -4}, {1.37f, 1.37f}, 1.61f, 11},
  {{-23, -12}, {1.36f, 1.36f}, 1.64f, 11},
  {{23, -12}, {1.36f, 1.36f}, 1.64f, 11},
  {{-22, 11}, {1.36f, 1.36f}, 1.64f, 11},
  {{22, 11}, {1.36f, 1.36f}, 1.64f, 11},
  {{-15, 22}, {1.36f, 1.36f}, 1.64f, 11},
  {{15, 22}, {1.36f, 1.36f}, 1.64f, 11},
  {{-8, -24}, {1.36f, 1.36f}, 1.64f, 11},
  {{8, -24}, {1.36f, 1.36f}, 1.64f, 11},
  {{-7, 28}, {1.36f, 1.36f}, 1.64f, 11},
  {{7, 28}, {1.36f, 1.36f}, 1.64f, 11},
  {{-26, 0}, {1, 3.6f}, 1.72f, 12},
  {{26, 0}, {1, 3.6f}, 1.72f, 12},
}};
inline constexpr auto kSolid4 = withStations(kBoxes4, {{{-19, -15}, {20, 15}}});
inline constexpr std::array<Vec,7> kZones4{{{0, -26}, {-30, 0}, {30, 0}, {0, 2}, {-20, 23}, {20, 23}, {0, 29}}};
inline constexpr std::array<Box, 10> kBoxes5{{
  {{-10, -9}, {2.7f, 1.36f}, 2.15f, 13},
  {{10, -9}, {2.7f, 1.36f}, 2.15f, 13},
  {{-10, 9}, {2.7f, 1.36f}, 2.15f, 13},
  {{10, 9}, {2.7f, 1.36f}, 2.15f, 13},
  {{-5, 0}, {1.36f, 2.1f}, 3.16f, 14},
  {{5, 0}, {1.36f, 2.1f}, 3.16f, 14},
  {{-17, -13}, {1.22f, 2}, 2.4f, 14},
  {{17, 13}, {1.22f, 2}, 2.4f, 14},
  {{15, -14}, {1.83f, 1.55f}, 1.44f, 13},
  {{-15, 14}, {1.83f, 1.55f}, 1.44f, 13},
}};
inline constexpr auto kSolid5 = withStations(kBoxes5, {{{-5, -12}, {5, 12}}});
inline constexpr std::array<Vec,1> kZones5{{{0, 0}}};
inline constexpr std::array<MapInfo, 6> kMaps{{
  {1, 36, kBoxes0, kSolid0, {{{0, -24}, {3, -12}, {0, 0}, {-1, 14}, {0, 29}}}, {{{0, 0}, {-24, -19}, {24, -14}, {-22, 19}, {0, 29}}}, {{{-14, -19}, {20, 10}}}, {0, -24}, {0, 20}, kZones0},
  {2, 36, kBoxes1, kSolid1, {{{0, -25}, {-3, -13}, {-5, 0}, {1, 13}, {8, 27}}}, {{{-5, 0}, {-24, -15}, {22, -23}, {-22, 21}, {14, 24}}}, {{{-18, -22}, {20, 9}}}, {0, -25}, {0, 21}, kZones1},
  {3, 24, kBoxes2, kSolid2, {{{0, -16}, {-3, -8}, {1, 0}, {1, 9}, {0, 17}}}, {{{1, 0}, {-12, -6}, {12, -8}, {-15, 13}, {13, 8}}}, {{{-6, -13}, {12, 6}}}, {0, -16}, {0, 16}, kZones2},
  {1, 24, kBoxes3, kSolid3, {{{0, -16}, {-5, -8}, {-4, 0}, {-4, 8}, {0, 17}}}, {{{-4, 0}, {-14, -10}, {13, -10}, {-13, 11}, {14, 11}}}, {{{-8, -12}, {7, 12}}}, {0, -16}, {0, 16}, kZones3},
  {2, 36, kBoxes4, kSolid4, {{{0, -25}, {4, -13}, {4, 0}, {0, 11}, {0, 26}}}, {{{0, 2}, {-25, -20}, {25, -20}, {-25, 21}, {25, 21}}}, {{{-19, -15}, {20, 15}}}, {0, -25}, {0, 22}, kZones4},
  {3, 24, kBoxes5, kSolid5, {{{0, -16}, {-3, -8}, {0, 0}, {3, 8}, {0, 17}}}, {{{0, 0}, {-15, -5}, {15, -5}, {-15, 6}, {15, 6}}}, {{{-5, -12}, {5, 12}}}, {0, -16}, {0, 16}, kZones5},
}};
inline constexpr int kCards = 24;
inline constexpr int kMods = 27;
inline constexpr int kRelics = 6;
inline constexpr int kContracts = 7;
inline constexpr int kTools = 3;
inline constexpr int kElites = 6;
}  // namespace ac::remix
