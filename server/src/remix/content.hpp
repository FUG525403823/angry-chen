// Generated from content/remix.json by node tools/v3/content.mjs.
#pragma once
#include "remix/geometry.hpp"
#include <array>
#include <cstdint>
namespace ac::remix {
inline constexpr std::uint32_t kContent = 0xf3c556c8u;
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
inline constexpr int kGazeTicks = 150;
inline constexpr int kBindTicks = 250;
inline constexpr float kJumpSpeed = 6.5f;
inline constexpr float kGravity = 20;
inline constexpr float kTuck = 0.31f;
inline constexpr float kStepUp = 0.26f;
inline constexpr float kStandHeight = 1.8f;
inline constexpr float kLowHeight = 1.19f;
inline constexpr float kStandEye = 1.55f;
inline constexpr float kLowEye = 0.99f;
inline constexpr float kCrouchScale = 0.5f;
inline constexpr int kLandingTicks = 8;
inline constexpr float kPlayerRadius = 0.38f;
inline constexpr float kTravelStep = 0.15f;
inline constexpr float kAllyPush = 2.4f;
inline constexpr float kSupplyWidth = 0.61f;
inline constexpr float kSupplyDepth = 0.41f;
inline constexpr float kSupplyHeight = 1.55f;
inline constexpr float kWoolRadius = 0.64f;
inline constexpr float kRamRadius = 0.77f;
inline constexpr float kRunnerRadius = 0.52f;
inline constexpr float kTankRadius = 0.93f;
inline constexpr float kTrainHalf = 2.2f;
inline constexpr float kTrainRadius = 0.83f;
inline constexpr float kCarouselHalf = 5.8f;
inline constexpr float kCarouselRadius = 0.46f;
inline constexpr float kTrolleyHalf = 0.57f;
inline constexpr float kTrolleyRadius = 0.82f;
inline constexpr float kIceSpeed = 0.46f;
inline constexpr float kPaddleLength = 7.4f;
inline constexpr float kPaddleRadius = 0.52f;
inline constexpr float kBumperRange = 2.06f;
inline constexpr float kCacheRadius = 0.76f;
inline constexpr float kCartRadius = 0.91f;
inline constexpr float kCartOffset = 0.41f;
inline constexpr float kBraceStep = 0.0625f;
inline constexpr float kRecoilTaper = 0.074f;
inline constexpr float kPitchLimit = 6.3f;
inline constexpr float kDriftLimit = 1.85f;
inline constexpr float kOffstage = 5;
inline constexpr float kCarouselX = 5;
inline constexpr float kCarouselZ = 0;
inline constexpr float kCarouselDegrees = 0.84f;
inline constexpr float kPaddleX = 12;
inline constexpr float kPaddleZ = -15;
inline constexpr float kPaddleAngle = 72;
inline constexpr float kPaddleArc = 31;
inline constexpr float kPaddleRate = 0.052f;
inline constexpr float kTrainZ = -10;
inline constexpr float kTrainSpeed = 0.27f;
inline constexpr int kTrainPeriod = 500;
inline constexpr float kCartLane = 5;
inline constexpr float kCartSpeed = 0.223f;
inline constexpr int kCartPeriod = 540;
inline constexpr int kCartOffsetTicks = 270;
inline constexpr float kBoostX = 30;
inline constexpr float kBoostLength = 22;
inline constexpr float kBoostWidth = 2;
struct Difficulty { float health, speed, damage; };
inline constexpr std::array<Difficulty, 4> kDifficulties{{
  {0.74f, 0.81f, 0.6f},
  {1, 1, 1},
  {1.24f, 1.12f, 1.35f},
  {1.51f, 1.26f, 1.74f},
}};
struct Weapon { int clip, reserve, interval, reload, damage, pellets; float spread, range, aimScale, recoil, drift, bloom, maxBloom; };
inline constexpr std::array<Weapon, 9> kWeapons{{
  {12, -1, 9, 46, 20, 1, 0.57f, 54, 0.32f, 1.82f, 0.34f, 0.74f, 1.78f},
  {30, 180, 5, 65, 30, 1, 0.7f, 48, 0.34f, 1.16f, 0.56f, 0.48f, 2.72f},
  {6, 42, 29, 19, 18, 9, 5.45f, 22, 0.76f, 3.65f, 0.16f, 0.87f, 1.1f},
  {75, 300, 5, 111, 32, 1, 2.12f, 52, 0.54f, 1.94f, 0.81f, 0.39f, 1.22f},
  {4, 36, 21, 18, 16, 8, 9.65f, 17, 0.86f, 4.84f, 1.18f, 1.1f, 1.45f},
  {0, -1, 15, 0, 108, 1, 62, 2.76f, 1, 0, 0, 0, 0},
  {0, -1, 37, 0, 212, 1, 180, 3.42f, 1, 0, 0, 0, 0},
  {8, 64, 24, 81, 98, 1, 3.6f, 86, 0.054f, 4.28f, 0.14f, 0.98f, 1.48f},
  {40, 240, 3, 56, 18, 1, 1.48f, 33, 0.56f, 0.64f, 0.68f, 0.46f, 3.32f},
}};
inline constexpr int kGadgetUses = 2;
inline constexpr int kGadgetCooldown = 600;
inline constexpr int kPulseMeters = 6;
inline constexpr std::array<int,6> kGadgetAmounts{45, 50, 60, 3, 12, 100};
inline constexpr std::array<Weapon, 18> kUpgrades{{
  {15, -1, 9, 46, 24, 1, 0.57f, 54, 0.32f, 1.82f, 0.34f, 0.74f, 1.78f},
  {36, 180, 5, 65, 36, 1, 0.7f, 48, 0.34f, 1.16f, 0.56f, 0.48f, 2.72f},
  {8, 42, 29, 19, 21, 9, 5.45f, 22, 0.76f, 3.65f, 0.16f, 0.87f, 1.1f},
  {90, 300, 5, 111, 38, 1, 2.12f, 52, 0.54f, 1.94f, 0.81f, 0.39f, 1.22f},
  {5, 36, 21, 18, 19, 8, 9.65f, 17, 0.86f, 4.84f, 1.18f, 1.1f, 1.45f},
  {0, -1, 15, 0, 130, 1, 62, 3.15f, 1, 0, 0, 0, 0},
  {0, -1, 37, 0, 254, 1, 180, 3.9f, 1, 0, 0, 0, 0},
  {10, 64, 24, 81, 118, 1, 3.6f, 86, 0.054f, 4.28f, 0.14f, 0.98f, 1.48f},
  {48, 240, 3, 56, 22, 1, 1.48f, 33, 0.56f, 0.64f, 0.68f, 0.46f, 3.32f},
  {21, -1, 9, 46, 22, 1, 0.57f, 54, 0.32f, 1.82f, 0.34f, 0.74f, 1.78f},
  {48, 180, 5, 65, 33, 1, 0.7f, 48, 0.34f, 1.16f, 0.56f, 0.48f, 2.72f},
  {11, 42, 29, 19, 20, 9, 5.45f, 22, 0.76f, 3.65f, 0.16f, 0.87f, 1.1f},
  {120, 300, 5, 111, 35, 1, 2.12f, 52, 0.54f, 1.94f, 0.81f, 0.39f, 1.22f},
  {7, 36, 21, 18, 18, 8, 9.65f, 17, 0.86f, 4.84f, 1.18f, 1.1f, 1.45f},
  {0, -1, 15, 0, 118, 1, 62, 3.65f, 1, 0, 0, 0, 0},
  {0, -1, 37, 0, 232, 1, 180, 4.5f, 1, 0, 0, 0, 0},
  {14, 64, 24, 81, 107, 1, 3.6f, 86, 0.054f, 4.28f, 0.14f, 0.98f, 1.48f},
  {64, 240, 3, 56, 20, 1, 1.48f, 33, 0.56f, 0.64f, 0.68f, 0.46f, 3.32f},
}};
enum class Precision { Normal, Aimed, Steady };
struct KickStep { float side, rise; };
struct PelletOffset { float x, y; };
struct GunPattern {
  float aimKick, pitchCap, spreadX, spreadY;
  std::span<const KickStep> kicks;
  int holdTicks, settleTicks, spreadTicks;
  float returnPower, motionScale, density;
  Precision firstShot;
  bool alternate;
  float rotation;
  std::span<const PelletOffset> pelletMap;
};
inline constexpr KickStep kKicks0[] = {{0.62f, 1}, {-0.86f, 1.08f}, {1, 1.14f}, {-0.52f, 0.96f}};
inline constexpr KickStep kKicks1[] = {{0.1f, 1}, {0.17f, 0.88f}, {0.24f, 0.97f}, {0.69f, 1.12f}, {1, 1.19f}, {0.67f, 1.11f}, {-0.31f, 1.06f}, {-0.89f, 1.15f}, {-1, 1.03f}, {-0.81f, 0.96f}, {-0.33f, 1.02f}, {0.45f, 1.14f}};
inline constexpr KickStep kKicks2[] = {{-0.8f, 1}};
inline constexpr PelletOffset kPellets2[] = {{0, 0}, {0.48f, 0}, {0, 0.48f}, {-0.48f, 0}, {0, -0.48f}, {0.7f, 0.7f}, {0.7f, -0.7f}, {-0.7f, 0.7f}, {-0.7f, -0.7f}};
inline constexpr KickStep kKicks3[] = {{-1, 1}, {0.55f, 1.14f}, {-0.92f, 1.02f}, {0.46f, 1.08f}, {0.79f, 0.94f}, {-0.37f, 0.88f}, {0.86f, 0.93f}, {-0.45f, 0.84f}};
inline constexpr KickStep kKicks4[] = {{1, 1}, {-1, 1}};
inline constexpr PelletOffset kPellets4[] = {{0, 0}, {-0.97f, 0.18f}, {0.97f, -0.18f}, {-0.66f, -0.59f}, {0.66f, -0.59f}, {-0.33f, 0.85f}, {0.33f, 0.85f}, {0, -0.52f}};
inline constexpr KickStep kKicks7[] = {{0.66f, 1}};
inline constexpr KickStep kKicks8[] = {{-0.53f, 1}, {-0.94f, 0.84f}, {-0.88f, 0.79f}, {0.46f, 1.13f}, {0.87f, 0.76f}, {1, 0.82f}, {0.88f, 0.83f}, {-0.49f, 1.04f}, {-0.92f, 0.74f}, {-0.78f, 0.95f}};
inline constexpr std::array<GunPattern, 9> kPatterns{{
  {0.61f, 3.2f, 0.84f, 1, kKicks0, 2, 12, 14, 1.75f, 0.82f, 1.32f, Precision::Steady, false, 0, {}},
  {0.69f, 5.6f, 0.71f, 1, kKicks1, 2, 18, 21, 1.08f, 1.12f, 0.85f, Precision::Aimed, false, 0, {}},
  {0.78f, 5.1f, 1, 1, kKicks2, 3, 22, 20, 1.54f, 0.25f, 0, Precision::Normal, false, 180, kPellets2},
  {0.84f, 5.8f, 1, 0.86f, kKicks3, 2, 20, 15, 1.46f, 1.32f, 0.52f, Precision::Normal, false, 0, {}},
  {0.81f, 6.3f, 1, 0.43f, kKicks4, 3, 19, 23, 1.32f, 0.16f, 0, Precision::Normal, true, 12, kPellets4},
  {},
  {},
  {0.58f, 5.5f, 1, 1, kKicks7, 4, 23, 22, 1.12f, 1.75f, 0.44f, Precision::Aimed, false, 0, {}},
  {0.74f, 3.05f, 1, 0.58f, kKicks8, 2, 11, 16, 1.96f, 0.47f, 0.6f, Precision::Normal, false, 0, {}},
}};
inline constexpr std::array<std::array<int,3>,4> kLoadouts{{
  {0, 1, 2},
  {0, 3, 4},
  {0, 5, 6},
  {0, 7, 8},
}};
struct GroundArea { Vec center,half; };
struct MapInfo { int act; float limit; std::span<const Box> boxes, solids; std::array<Vec,5> route, nodes; std::array<Vec,2> stations; Vec start, bossStart; std::span<const Vec> zones; std::span<const GroundArea> fields; bool special(Vec p) const { for(const auto& f:fields) if(std::abs(p.x-f.center.x)<f.half.x && std::abs(p.z-f.center.z)<f.half.z) return true; return false; } };
template<std::size_t N> constexpr auto withStations(const std::array<Box,N>& boxes, std::array<Vec,2> stations) {
  std::array<Box,N+2> all{};
  for (std::size_t i=0;i<N;++i) all[i]=boxes[i];
  for (std::size_t i=0;i<2;++i)
    all[N+i]={stations[i],{kSupplyWidth,kSupplyDepth},kSupplyHeight,-1};
  return all;
}
inline constexpr int kMaxHerd = 52;
inline constexpr int kPackRows = 26;
inline constexpr int kWormLinks = 24;
inline constexpr float kWormSpacing = 1.05f;
inline constexpr float kWormRadius = 0.72f;
inline constexpr int kMinLinks = 4;
inline constexpr int kMaxChains = 4;
inline constexpr int kCutPercent = 4;
inline constexpr int kSplitStun = 50;
inline constexpr int kChallengeSeconds = 150;
inline constexpr int kChallengeHealth = 9200;
inline constexpr int kBossCount = 15;
inline constexpr int kPigCount = 6;
inline constexpr std::array<float,6> kWormSpawnAngles{88, 267, 106, 167, 252, 180};
struct PigSpec { int hp; float radius, speed; int damage, recovery; };
inline constexpr std::array<PigSpec,kPigCount> kPigs{{
  {100, 0.69f, 2.7f, 12, 158},
  {64, 0.54f, 3.86f, 7, 143},
  {112, 0.71f, 2.33f, 7, 210},
  {158, 0.92f, 1.91f, 12, 93},
  {82, 0.67f, 2.36f, 9, 179},
  {143, 0.84f, 2.37f, 14, 197},
}};
inline constexpr std::array<int,kBossCount> kBossHome{0, 1, 2, 3, 4, 5, 0, 1, 2, 3, 4, 5, 0, 5, 2};
struct CastTime { int lead, beat, count; constexpr int length() const { return lead+beat*count; } };
inline constexpr std::array<CastTime,kBossCount> kCastTimes{{
  {0, 400, 1},
  {25, 54, 4},
  {54, 92, 2},
  {0, 220, 1},
  {55, 235, 1},
  {63, 215, 1},
  {33, 91, 2},
  {0, 205, 1},
  {18, 287, 1},
  {22, 100, 2},
  {20, 72, 3},
  {51, 208, 1},
  {28, 118, 2},
  {20, 77, 3},
  {26, 118, 2},
}};
struct BossShape { float radius, center, halfHeight, faceZ, faceY, headRadius, mountX, mountY, mountZ, orbit, partRadius; };
inline constexpr std::array<BossShape,kBossCount> kBossShapes{{
  {1.68f, 1.76f, 1.26f, 1.42f, 2.03f, 0.98f, 1.78f, 2.49f, 2.16f, 3.14f, 0.63f},
  {1.34f, 2.12f, 1.54f, 1.05f, 2.77f, 0.88f, 0, 0, 0, 3.08f, 0.67f},
  {1.81f, 1.96f, 1.56f, 1.39f, 2.16f, 1.02f, 1.96f, 2.19f, 1.12f, 3.25f, 0.68f},
  {1.76f, 1.83f, 1.34f, 1.46f, 2.09f, 1.03f, 0, 0, 0, 3.2f, 0.67f},
  {1.59f, 1.96f, 1.54f, 1.29f, 2.03f, 0.8f, 0, 0, 0, 3.18f, 0.68f},
  {1.62f, 2.15f, 1.21f, 1.2f, 2.31f, 0.9f, 2.08f, 2.71f, 1.73f, 3.33f, 0.66f},
  {1.58f, 1.61f, 1.36f, 1.53f, 1.85f, 0.91f, 1.52f, 1.65f, 1.67f, 3, 0.61f},
  {1.58f, 1.76f, 1.55f, 1.37f, 2.02f, 0.92f, 0.97f, 3.08f, 1.04f, 3, 0.62f},
  {1.74f, 1.89f, 1.56f, 1.42f, 2.04f, 1.02f, 1.19f, 2.55f, -0.87f, 3, 0.68f},
  {1.6f, 1.72f, 1.46f, 1.41f, 1.87f, 0.95f, 1.72f, 1.74f, 0.45f, 3, 0.62f},
  {1.53f, 1.7f, 1.39f, 1.38f, 1.85f, 0.89f, 1.41f, 2.06f, 0.74f, 3, 0.61f},
  {1.62f, 1.98f, 1.45f, 1.42f, 2.16f, 0.91f, 1.7f, 2.44f, 0.54f, 3.2f, 0.65f},
  {0.8f, 1, 0.95f, 0.44f, 1.14f, 0.67f, 0, 0, 0, 1, 0.65f},
  {0.8f, 1, 0.95f, 0.5f, 1.06f, 0.65f, 0, 0, 0, 1, 0.65f},
  {0.8f, 1, 0.96f, 0.48f, 1.08f, 0.7f, 0, 0, 0, 1, 0.65f},
}};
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
inline constexpr std::array<GroundArea,0> kFields0{{}};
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
inline constexpr std::array<GroundArea,0> kFields1{{}};
inline constexpr std::array<Vec,7> kZones1{{{0, -26}, {-24, -18}, {20, -11}, {1, 1}, {-24, 6}, {-12, 21}, {15, 24}}};
inline constexpr std::array<Box, 31> kBoxes2{{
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
  {{-29, -33}, {3.2f, 2.2f}, 4.3f, 6},
  {{-35, -21}, {2.1f, 4}, 4, 6},
  {{-18, -31}, {2.2f, 2.2f}, 6.4f, 19},
  {{-25, -20}, {2.8f, 1.6f}, 2.2f, 7},
  {{-36, -11}, {2.4f, 2.4f}, 7, 19},
  {{-26, 2}, {3, 2.1f}, 3.7f, 7},
  {{-36, 6}, {3.1f, 2.1f}, 5.6f, 6},
  {{-30, 16}, {2.5f, 3}, 4, 6},
  {{-17, 20}, {2.5f, 1.8f}, 3.2f, 7},
  {{-26, 37}, {3.6f, 1.9f}, 3, 6},
  {{-11, 29}, {2.6f, 3}, 4.2f, 6},
  {{11, 30}, {3.1f, 2.2f}, 5, 6},
  {{22, 28}, {2.3f, 2.3f}, 7.8f, 19},
  {{35, 33}, {3.4f, 2}, 3.4f, 7},
  {{37, 17}, {2, 2}, 5.9f, 19},
  {{29, 3}, {3.5f, 1.7f}, 3, 7},
  {{36, -11}, {2, 2}, 6, 6},
  {{24, -17}, {3, 1.8f}, 2.4f, 7},
  {{17, -30}, {2.1f, 3}, 4, 6},
  {{31, -31}, {2.2f, 2.2f}, 7, 19},
  {{9, -37}, {1.7f, 1.6f}, 2, 7},
}};
inline constexpr auto kSolid2 = withStations(kBoxes2, {{{-22, -24}, {26, 12}}});
inline constexpr std::array<GroundArea,10> kFields2{{{{0, -8}, {10, 1.6f}}, {{0, 8}, {10, 1.6f}}, {{-38, -22}, {6, 2.1f}}, {{-14, -22}, {9, 2.1f}}, {{14, -22}, {9, 2.1f}}, {{38, -22}, {6, 2.1f}}, {{-38, 22}, {6, 2.1f}}, {{-14, 22}, {9, 2.1f}}, {{14, 22}, {9, 2.1f}}, {{38, 22}, {6, 2.1f}}}};
inline constexpr std::array<Vec,10> kZones2{{{0, -33}, {-30, -26}, {-30, -9}, {-20, 0}, {0, 0}, {21, 0}, {29, -25}, {30, 24}, {-2, 35}, {-28, 30}}};
inline constexpr std::array<Box, 34> kBoxes3{{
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
  {{-13, -31}, {1.4f, 3.6f}, 1.7f, 20},
  {{-21, -31}, {1.4f, 3.6f}, 1.7f, 20},
  {{13, -31}, {1.4f, 3.6f}, 1.7f, 20},
  {{21, -31}, {1.4f, 3.6f}, 1.7f, 20},
  {{-31, -33}, {1.3f, 1.6f}, 1.8f, 10},
  {{-34, -24}, {1.3f, 1.6f}, 1.8f, 10},
  {{-26, -16}, {1.3f, 1.6f}, 1.8f, 10},
  {{-30, -7}, {3.8f, 1.4f}, 1.55f, 9},
  {{-35, 7}, {1.38f, 5}, 3.13f, 8},
  {{-27, 7}, {1.38f, 5}, 3.13f, 8},
  {{-31, 18}, {3, 1.6f}, 3.6f, 21},
  {{-36, 30}, {2.3f, 3.1f}, 4.1f, 21},
  {{-18, 27}, {2.6f, 2.6f}, 4, 21},
  {{-25, 37}, {3.5f, 1.7f}, 3, 21},
  {{-11, 38}, {1.9f, 2.4f}, 3.1f, 21},
  {{15, 32}, {2.2f, 2.2f}, 3.1f, 21},
  {{34, 35}, {3.4f, 1.7f}, 3.4f, 21},
  {{32, 20}, {1.38f, 5}, 3.13f, 8},
  {{27, 13}, {3.8f, 1.4f}, 1.55f, 9},
  {{34, -4}, {4.2f, 1.4f}, 1.55f, 9},
  {{25, -6}, {1.38f, 5}, 3.13f, 8},
  {{35, -21}, {1.38f, 5}, 3.13f, 8},
  {{27, -32}, {1.38f, 5}, 3.13f, 8},
  {{14, -23}, {1.3f, 1.6f}, 1.8f, 10},
}};
inline constexpr auto kSolid3 = withStations(kBoxes3, {{{-22, -14}, {23, 25}}});
inline constexpr std::array<GroundArea,5> kFields3{{{{-13, -10}, {5, 3}}, {{-13, 10}, {5, 3}}, {{13, -10}, {5, 3}}, {{13, 10}, {5, 3}}, {{32, 5}, {9, 6}}}};
inline constexpr std::array<Vec,9> kZones3{{{0, -34}, {-29, -25}, {29, -22}, {-13, 0}, {3, 0}, {31, 5}, {-28, 26}, {0, 37}, {27, 30}}};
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
inline constexpr std::array<GroundArea,0> kFields4{{}};
inline constexpr std::array<Vec,7> kZones4{{{0, -26}, {-30, 0}, {30, 0}, {0, 2}, {-20, 23}, {20, 23}, {0, 29}}};
inline constexpr std::array<Box, 31> kBoxes5{{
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
  {{-14, -29}, {3, 2.1f}, 2.7f, 13},
  {{-25, -32}, {2.7f, 2.4f}, 4.2f, 13},
  {{-37, -23}, {2.2f, 4.2f}, 3.7f, 13},
  {{-23, -14}, {2.5f, 1.6f}, 2.2f, 13},
  {{-31, -9}, {2.1f, 1.3f}, 2.7f, 13},
  {{14, -32}, {2, 2.8f}, 3.3f, 13},
  {{30, -30}, {1.1f, 2}, 3.3f, 14},
  {{39, -16}, {1.1f, 2}, 3.3f, 14},
  {{27, -10}, {1.1f, 2}, 3.3f, 14},
  {{19, 1}, {1.1f, 2}, 3.3f, 14},
  {{-19, 1}, {1.1f, 2}, 3.3f, 14},
  {{-32, 11}, {2.3f, 1.9f}, 2.9f, 13},
  {{-35, 26}, {2.3f, 3}, 3.1f, 13},
  {{-23, 31}, {2.1f, 2.2f}, 4.2f, 13},
  {{-12, 26}, {1.1f, 2}, 2.8f, 14},
  {{13, 26}, {1.1f, 2}, 2.8f, 14},
  {{32, 14}, {2.3f, 1.7f}, 3.4f, 13},
  {{38, 30}, {1.1f, 2}, 3.2f, 14},
  {{23, 36}, {1.1f, 2}, 3.2f, 14},
  {{6, 39}, {2, 1.5f}, 2.5f, 13},
  {{-8, 39}, {2, 1.5f}, 2.5f, 13},
}};
inline constexpr auto kSolid5 = withStations(kBoxes5, {{{-23, 20}, {22, -22}}});
inline constexpr std::array<GroundArea,2> kFields5{{{{0, 30}, {10, 7}}, {{31, -17}, {6, 6}}}};
inline constexpr std::array<Vec,9> kZones5{{{0, -32}, {-27, -20}, {31, -14}, {0, 0}, {-42, 0}, {42, 0}, {0, 31}, {24, 26}, {-30, 30}}};
inline constexpr std::array<MapInfo, 6> kMaps{{
  {1, 36, kBoxes0, kSolid0, {{{0, -24}, {3, -12}, {0, 0}, {-1, 14}, {0, 29}}}, {{{0, 0}, {-24, -19}, {24, -14}, {-22, 19}, {0, 29}}}, {{{-14, -19}, {20, 10}}}, {0, -24}, {0, 20}, kZones0, kFields0},
  {2, 36, kBoxes1, kSolid1, {{{0, -25}, {-3, -13}, {-5, 0}, {1, 13}, {8, 27}}}, {{{-5, 0}, {-24, -15}, {22, -23}, {-22, 21}, {14, 24}}}, {{{-18, -22}, {20, 9}}}, {0, -25}, {0, 21}, kZones1, kFields1},
  {3, 48, kBoxes2, kSolid2, {{{0, -32}, {-3, -17}, {1, 0}, {1, 16}, {-2, 35}}}, {{{1, 0}, {-29, -14}, {24, -24}, {-20, 26}, {30, 24}}}, {{{-22, -24}, {26, 12}}}, {0, -32}, {0, 25}, kZones2, kFields2},
  {1, 48, kBoxes3, kSolid3, {{{0, -34}, {-4, -17}, {-4, 0}, {-4, 18}, {0, 36}}}, {{{-4, 0}, {-26, -23}, {29, -22}, {-27, 25}, {27, 34}}}, {{{-22, -14}, {23, 25}}}, {0, -34}, {0, 27}, kZones3, kFields3},
  {2, 36, kBoxes4, kSolid4, {{{0, -25}, {4, -13}, {4, 0}, {0, 11}, {0, 26}}}, {{{0, 2}, {-25, -20}, {25, -20}, {-25, 21}, {25, 21}}}, {{{-19, -15}, {20, 15}}}, {0, -25}, {0, 22}, kZones4, kFields4},
  {3, 48, kBoxes5, kSolid5, {{{0, -33}, {-3, -17}, {0, 0}, {3, 17}, {0, 34}}}, {{{0, 0}, {-27, -20}, {31, -14}, {-30, 30}, {24, 26}}}, {{{-23, 20}, {22, -22}}}, {0, -33}, {0, 26}, kZones5, kFields5},
}};
inline constexpr int kCards = 24;
inline constexpr int kSkills = 4;
inline constexpr int kTactics = 6;
inline constexpr int kMods = 27;
inline constexpr int kRelics = 6;
inline constexpr int kContracts = 7;
inline constexpr int kTools = 3;
inline constexpr int kElites = 6;
inline constexpr std::array<int,4> kRecommended{0, 3, 1, 0};
inline constexpr std::array<int,3> kThresholds{1, 3, 5};
inline constexpr std::array<int,24> kCardSchool{0, 1, 2, 3, 0, 1, 2, 3, 0, 2, 0, 1, 2, 3, 0, 1, 2, 3, 0, 1, 2, 3, 1, 3};
inline constexpr int kOpeningSeconds = 25;
inline constexpr int kMinorCards = 2;
inline constexpr int kEnergyStart = 40;
inline constexpr int kEnergyPerSecond = 4;
inline constexpr int kStyleBonus = 8;
inline constexpr int kStyleTicks = 200;
inline constexpr int kSkillTicks = 400;
inline constexpr int kSkillPeriod = 100;
inline constexpr int kBraceTicks = 75;
inline constexpr int kGuardMeters = 7;
inline constexpr int kGuardShield = 18;
inline constexpr int kSlashMeters = 14;
inline constexpr int kSlashDamage = 420;
inline constexpr int kEchoDamage = 145;
inline constexpr int kScopeMeters = 10;
inline constexpr int kScanMeters = 38;
inline constexpr int kHuntTicks = 150;
inline constexpr int kHuntPercent = 35;
inline constexpr int kHuntMasterPercent = 70;
inline constexpr int kShatterPercent = 35;
inline constexpr int kMarkTicks = 100;
inline constexpr int kHunterShield = 6;
inline constexpr int kSurgeTicks = 100;
inline constexpr int kShockMeters = 3;
inline constexpr int kShockDamage = 40;
inline constexpr int kSurgeShield = 8;
inline constexpr int kShockMasterMeters = 5;
inline constexpr int kEchoDelay = 20;
inline constexpr int kDashRefund = 40;
inline constexpr int kFrostPeriod = 150;
inline constexpr int kFrostMeters = 4;
inline constexpr int kChillTicks = 75;
inline constexpr int kEmberTicks = 100;
inline constexpr int kSpreadMeters = 3;
inline constexpr int kBurstDamage = 45;
inline constexpr int kBurstMeters = 3;
inline constexpr int kAidMeters = 7;
inline constexpr int kAidShield = 20;
inline constexpr int kAidHeal = 15;
inline constexpr int kToolDiscount = 15;
inline constexpr int kEmergencyTicks = 1500;
inline constexpr int kPvKillsPerPlayer=8;
inline constexpr int kPvMatchSeconds=300;
inline constexpr int kPvExtraSeconds=30;
inline constexpr int kPvRespawnSeconds=3;
inline constexpr int kPvSafetySeconds=2;
inline constexpr int kPvAssistSeconds=8;
inline constexpr int kPvAssistDamage=20;
inline constexpr int kPvGuardLimit=30;
inline constexpr int kPvGuardAmount=15;
inline constexpr int kPvGuardSeconds=4;
inline constexpr int kPvSlash=57;
inline constexpr int kPvEcho=19;
inline constexpr int kPvMarkTicks=80;
inline constexpr int kPvSkillDuration=300;
inline constexpr std::array<int,4> kPvHealth{150,180,150,135};
inline constexpr std::array<int,9> kPvDamage{17,10,8,10,7,39,82,65,6};
inline constexpr std::array<float,9> kPvFalloffStart{20,32,6,28,4,2,1.8f,65,14};
inline constexpr std::array<float,9> kPvFalloffMin{0.58f,0.8f,0.24f,0.71f,0.18f,0.88f,0.68f,0.94f,0.54f};
inline constexpr std::array<float,9> kPvHeadshot{1.5f,1.5f,1.5f,1.5f,1.5f,1,1,2,1.5f};
struct Court { float width,depth,scale; std::span<const Volume> solids; std::span<const Vec> starts;
  Arena arena() const {return {width,{},{},kTravelStep,solids,depth};}
};
inline constexpr std::array<Volume,189> kSolidsPv0{{
  {{-17.05f,-18.25f},{6.75f,7.35f},0,6.7f,{0,0},22},
  {{-8.77f,-21.9f},{1.53f,3.7f},0,2.85f,{0,0},16},
  {{-4.3f,-16},{1.35f,0.84f},0,1.3f,{0,0},1},
  {{-8.64f,-16},{0.82f,0.84f},0,2.58f,{0,0},1},
  {{-15.55f,0.9f},{8.25f,5},0,6.25f,{0,0},0},
  {{-6.07f,6.7f},{1.23f,1.8f},0,5.4f,{0,0},16},
  {{6.42f,6.7f},{1.58f,1.8f},0,5.4f,{0,0},16},
  {{0,6.7f},{4.84f,1.3f},3.05f,5.4f,{0,0},17},
  {{-3.58f,6.18f},{1.26f,0.38f},0,3.05f,{0,0},2},
  {{3.58f,7.22f},{1.26f,0.38f},0,3.05f,{0,0},2},
  {{0,14.84f},{5.7f,1.04f},0,3.55f,{0,0},3},
  {{7.9f,17.8f},{0.75f,0.9f},0,1.23f,{0,0},1},
  {{-22.5f,-7.5f},{1.2f,3.4f},1.36f,3.35f,{0,0},14},
  {{-42.3f,-8.1f},{3.7f,21.1f},0,7.35f,{0,0},0},
  {{-31.2f,-3.65f},{7.4f,14.55f},3.25f,4.15f,{0,0},4},
  {{-35.05f,-20.65f},{3.55f,2.45f},0,5.8f,{0,0},16},
  {{-27.65f,-19.35f},{3.85f,1.15f},3.25f,5.8f,{0,0},17},
  {{-26.8f,8.4f},{3,2.5f},0,3.25f,{0,0},3},
  {{-34.2f,11.95f},{4.4f,1.05f},3.1f,5.15f,{0,0},17},
  {{-24.8f,11.95f},{5,1.05f},0,5.15f,{0,0},16},
  {{-37,-5.5f},{0.8f,1.05f},0,2.55f,{0,0},1},
  {{-26,-1.2f},{1.1f,0.825f},0,1.25f,{0,0},1},
  {{-18.5f,18.15f},{1.3f,5.15f},0,4.05f,{0,0},3},
  {{-13.05f,19.92f},{4.15f,1.12f},2.9f,4.15f,{0,0},17},
  {{-7.73f,21.27f},{1.17f,2.57f},0,4.15f,{0,0},16},
  {{-24,18.3f},{1.2f,0.95f},0,1.3f,{0,0},1},
  {{-24.38f,18.3f},{0.82f,0.95f},1.3f,2.55f,{0,0},1},
  {{-35.1f,25.8f},{1.8f,0.825f},0,1.24f,{0,0},1},
  {{-39.8f,19.2f},{0.875f,1.05f},0,2.42f,{0,0},6},
  {{-26.1f,32.3f},{4.9f,2.9f},0,5.55f,{0,0},22},
  {{-40.05f,31.9f},{2.35f,1.1f},0,2.6f,{0,0},3},
  {{11.4f,-16},{3.4f,7},0,1.5f,{0,0.214286f},7},
  {{11.4f,4.1f},{3.4f,13.1f},2.63f,3,{0,0},4},
  {{11.4f,-6.4f},{3.4f,2.6f},0,2.63f,{0,0},16},
  {{11.4f,6.3f},{3.4f,3.1f},0,2.63f,{0,0},3},
  {{8.29f,-3.05f},{0.29f,4.75f},3,4.02f,{0,0},8},
  {{8.29f,11.76f},{0.29f,2.36f},3,4.12f,{0,0},8},
  {{21.8f,13.3f},{7,3.9f},2.63f,3,{0,0},4},
  {{20.2f,16.91f},{2.8f,0.29f},3,4.08f,{0,0},8},
  {{22.6f,-12.05f},{7.8f,8.25f},0,7.55f,{0,0},0},
  {{22.6f,6.3f},{7.8f,3.1f},0,6.53f,{0,0},0},
  {{22.6f,-0.3f},{7.8f,3.5f},3.1f,5.9f,{0,0},4},
  {{17,12.22f},{1.1f,1.1f},0,2.63f,{0,0},11},
  {{13.08f,6.4f},{0.81f,0.9f},3,4.28f,{0,0},1},
  {{23.35f,-27.8f},{8.05f,3},0,6.33f,{0,0},22},
  {{43.35f,-27.8f},{2.65f,3},0,5.15f,{0,0},16},
  {{36.05f,-27.78f},{4.65f,1.42f},3.18f,5.15f,{0,0},17},
  {{32.63f,-28.18f},{1.23f,0.42f},0,3.18f,{0,0},2},
  {{40,-27.18f},{0.7f,0.42f},0,3.18f,{0,0},2},
  {{43.56f,-10.6f},{1.05f,2.27f},0,1.63f,{0,0},9},
  {{32.38f,-16.92f},{0.94f,1.125f},0,1.3f,{0,0},1},
  {{28.7f,24.2f},{9.5f,7},0,3,{0,0},16},
  {{35.2f,11.2f},{3,6},0,1.5f,{0,0.25f},5},
  {{13.2f,24.5f},{6,3.2f},0,1.5f,{0.25f,0},5},
  {{19.6f,19.15f},{0.4f,1.95f},3,4.1f,{0,0},8},
  {{30.67f,17.55f},{1.37f,0.35f},3,4.1f,{0,0},8},
  {{23.22f,21.02f},{0.975f,1.275f},3,4.24f,{0,0},1},
  {{34.04f,27.64f},{1.175f,0.92f},3,4.3f,{0,0},1},
  {{34.31f,27.64f},{0.865f,0.92f},4.3f,5.55f,{0,0},1},
  {{41.95f,28.25f},{3.75f,4.25f},0,7.7f,{0,0},0},
  {{40.56f,13.82f},{0.975f,1.3f},0,1.2f,{0,0},1},
  {{23.8f,37.2f},{3.6f,6},0,1.5f,{0,-0.25f},7},
  {{-33.8f,-29.6f},{1.22f,0.92f},0,1.3f,{0,0},1},
  {{-23.2f,-31.5f},{1.28f,1.12f},0,2.55f,{0,0},6},
  {{-36.8f,3.2f},{0.93f,1.65f},0,1.28f,{0,0},1},
  {{-26.34f,4.44f},{1.28f,0.87f},0,2.48f,{0,0},6},
  {{-40.1f,24.8f},{1.05f,1.04f},0,2.52f,{0,0},1},
  {{-13.52f,12.88f},{1.38f,0.94f},0,1.3f,{0,0},1},
  {{5.8f,-16.48f},{1.09f,0.87f},0,1.24f,{0,0},1},
  {{16.84f,30.36f},{1.3f,0.86f},0,2.41f,{0,0},6},
  {{32.26f,-9.56f},{0.94f,1.22f},0,2.52f,{0,0},1},
  {{42.84f,3.3f},{1.26f,0.85f},0,1.28f,{0,0},1},
  {{30.1f,29.44f},{1.32f,0.8f},3,4.25f,{0,0},1},
  {{0,-51.84f},{16.8f,2.44f},0,6.95f,{0,0},0},
  {{0,51.3f},{17.2f,2.5f},0,5.53f,{0,0},0},
  {{-0.54f,-34.35f},{9.42f,1.35f},0,3.86f,{0,0},3},
  {{0,34.32f},{10,1.42f},0,3.6f,{0,0},16},
  {{-27.2f,-45.1f},{6.5f,5.3f},0,5.74f,{0,0},0},
  {{25.9f,-45.05f},{5.5f,5.65f},0,6.41f,{0,0},0},
  {{-26.98f,44.26f},{6.02f,4.78f},0,6.38f,{0,0},0},
  {{37.5f,47},{6.5f,5.48f},0,5.71f,{0,0},0},
  {{-13.84f,-46.9f},{1.375f,1.235f},0,1.3f,{0,0},1},
  {{11.4f,45.96f},{1.775f,0.8f},0,1.27f,{0,0},1},
  {{-37.96f,-43.1f},{1.2f,1.1f},0,2.6f,{0,0},6},
  {{46.5f,35.1f},{1.2f,0.875f},0,2.6f,{0,0},1},
  {{-53,-37.82f},{7,20.18f},0,7.2f,{0,0},0},
  {{-49.25f,-5.92f},{3.25f,11.72f},0,5.61f,{0,0},0},
  {{-56.25f,-5.92f},{3.75f,11.72f},0,5.73f,{0,0},0},
  {{-53,9.4f},{7,3.6f},0,6.5f,{0,0},0},
  {{-55.45f,22.1f},{4.55f,9.1f},0,7.5f,{0,0},0},
  {{-44.55f,31.9f},{2.15f,1.1f},0,3.6f,{0,0},2},
  {{-50.72f,52.32f},{9.28f,10.32f},0,7.65f,{0,0},0},
  {{52,-50.52f},{8,11.08f},0,4.9f,{0,0},0},
  {{53,-21.25f},{7,9.55f},0,6.38f,{0,0},0},
  {{53.6f,-5.65f},{6.4f,6.05f},0,4.75f,{0,0},0},
  {{56,10.9f},{4,10.5f},0,5.9f,{0,0},0},
  {{48.85f,19.35f},{3.15f,6.55f},0,5.39f,{0,0},0},
  {{55.4f,48.74f},{4.6f,13.54f},0,7,{0,0},0},
  {{-39.9f,37.6f},{1.35f,0.9f},0,1.3f,{0,0},1},
  {{38.7f,-44.8f},{1.05f,2.27f},0,1.63f,{0,0},9},
  {{47.9f,5.5f},{0.92f,1.4f},0,2.6f,{0,0},6},
  {{-32.88f,-56.12f},{1.05f,2.27f},0,1.63f,{0,0},9},
  {{-19.92f,-53},{1.12f,1.15f},0,1.3f,{0,0},1},
  {{23.42f,-54.64f},{1.43f,0.94f},0,1.28f,{0,0},1},
  {{35.86f,-36.24f},{1.43f,0.87f},0,2.56f,{0,0},1},
  {{-37.92f,47.26f},{1.06f,1.53f},0,2.51f,{0,0},6},
  {{22.6f,53.96f},{1.05f,2.27f},0,1.63f,{0,0},9},
  {{40.48f,37.88f},{1.25f,1.15f},0,1.27f,{0,0},1},
  {{-25.4f,53.04f},{1.22f,1.04f},0,1.27f,{0,0},1},
  {{-0.472119f,6.7f},{0.472119f,1.3f},3.042891f,3.05f,{0,0},21},
  {{-1.398212f,6.7f},{0.453975f,1.3f},3.014726f,3.05f,{0,0},21},
  {{-2.270574f,6.7f},{0.418386f,1.3f},2.959479f,3.05f,{0,0},21},
  {{-3.055678f,6.7f},{0.366718f,1.3f},2.879273f,3.05f,{0,0},21},
  {{-3.723355f,6.7f},{0.300958f,1.3f},2.77719f,3.05f,{0,0},21},
  {{-4.247945f,6.7f},{0.223632f,1.3f},2.657154f,3.05f,{0,0},21},
  {{-4.609289f,6.7f},{0.137712f,1.3f},2.523776f,3.05f,{0,0},21},
  {{-4.7935f,6.7f},{0.0465f,1.3f},2.382183f,3.05f,{0,0},21},
  {{0.472119f,6.7f},{0.472119f,1.3f},3.042891f,3.05f,{0,0},21},
  {{1.398212f,6.7f},{0.453975f,1.3f},3.014726f,3.05f,{0,0},21},
  {{2.270574f,6.7f},{0.418386f,1.3f},2.959479f,3.05f,{0,0},21},
  {{3.055678f,6.7f},{0.366718f,1.3f},2.879273f,3.05f,{0,0},21},
  {{3.723355f,6.7f},{0.300958f,1.3f},2.77719f,3.05f,{0,0},21},
  {{4.247945f,6.7f},{0.223632f,1.3f},2.657154f,3.05f,{0,0},21},
  {{4.609289f,6.7f},{0.137712f,1.3f},2.523776f,3.05f,{0,0},21},
  {{4.7935f,6.7f},{0.0465f,1.3f},2.382183f,3.05f,{0,0},21},
  {{-28.025549f,-19.35f},{0.375549f,1.15f},3.24193f,3.25f,{0,0},21},
  {{-28.762214f,-19.35f},{0.361117f,1.15f},3.209959f,3.25f,{0,0},21},
  {{-29.456138f,-19.35f},{0.332807f,1.15f},3.147247f,3.25f,{0,0},21},
  {{-30.080653f,-19.35f},{0.291708f,1.15f},3.056202f,3.25f,{0,0},21},
  {{-30.61176f,-19.35f},{0.239398f,1.15f},2.940324f,3.25f,{0,0},21},
  {{-31.029047f,-19.35f},{0.177889f,1.15f},2.804067f,3.25f,{0,0},21},
  {{-31.31648f,-19.35f},{0.109544f,1.15f},2.652665f,3.25f,{0,0},21},
  {{-31.463012f,-19.35f},{0.036988f,1.15f},2.491938f,3.25f,{0,0},21},
  {{-27.274451f,-19.35f},{0.375549f,1.15f},3.24193f,3.25f,{0,0},21},
  {{-26.537786f,-19.35f},{0.361117f,1.15f},3.209959f,3.25f,{0,0},21},
  {{-25.843862f,-19.35f},{0.332807f,1.15f},3.147247f,3.25f,{0,0},21},
  {{-25.219347f,-19.35f},{0.291708f,1.15f},3.056202f,3.25f,{0,0},21},
  {{-24.68824f,-19.35f},{0.239398f,1.15f},2.940324f,3.25f,{0,0},21},
  {{-24.270953f,-19.35f},{0.177889f,1.15f},2.804067f,3.25f,{0,0},21},
  {{-23.98352f,-19.35f},{0.109544f,1.15f},2.652665f,3.25f,{0,0},21},
  {{-23.836988f,-19.35f},{0.036988f,1.15f},2.491938f,3.25f,{0,0},21},
  {{-34.629199f,11.95f},{0.429199f,1.05f},3.09241f,3.1f,{0,0},21},
  {{-35.471102f,11.95f},{0.412705f,1.05f},3.062343f,3.1f,{0,0},21},
  {{-36.264158f,11.95f},{0.380351f,1.05f},3.003363f,3.1f,{0,0},21},
  {{-36.977889f,11.95f},{0.33338f,1.05f},2.917738f,3.1f,{0,0},21},
  {{-37.584868f,11.95f},{0.273598f,1.05f},2.808757f,3.1f,{0,0},21},
  {{-38.061768f,11.95f},{0.203302f,1.05f},2.68061f,3.1f,{0,0},21},
  {{-38.390263f,11.95f},{0.125193f,1.05f},2.538221f,3.1f,{0,0},21},
  {{-38.557728f,11.95f},{0.042272f,1.05f},2.387061f,3.1f,{0,0},21},
  {{-33.770801f,11.95f},{0.429199f,1.05f},3.09241f,3.1f,{0,0},21},
  {{-32.928898f,11.95f},{0.412705f,1.05f},3.062343f,3.1f,{0,0},21},
  {{-32.135842f,11.95f},{0.380351f,1.05f},3.003363f,3.1f,{0,0},21},
  {{-31.422111f,11.95f},{0.33338f,1.05f},2.917738f,3.1f,{0,0},21},
  {{-30.815132f,11.95f},{0.273598f,1.05f},2.808757f,3.1f,{0,0},21},
  {{-30.338232f,11.95f},{0.203302f,1.05f},2.68061f,3.1f,{0,0},21},
  {{-30.009737f,11.95f},{0.125193f,1.05f},2.538221f,3.1f,{0,0},21},
  {{-29.842272f,11.95f},{0.042272f,1.05f},2.387061f,3.1f,{0,0},21},
  {{-13.454812f,19.92f},{0.404812f,1.12f},2.894332f,2.9f,{0,0},21},
  {{-14.248881f,19.92f},{0.389256f,1.12f},2.871876f,2.9f,{0,0},21},
  {{-14.996876f,19.92f},{0.35874f,1.12f},2.827828f,2.9f,{0,0},21},
  {{-15.670055f,19.92f},{0.314438f,1.12f},2.76388f,2.9f,{0,0},21},
  {{-16.242546f,19.92f},{0.258053f,1.12f},2.68249f,2.9f,{0,0},21},
  {{-16.692349f,19.92f},{0.191751f,1.12f},2.586785f,2.9f,{0,0},21},
  {{-17.002179f,19.92f},{0.118079f,1.12f},2.480443f,2.9f,{0,0},21},
  {{-17.160129f,19.92f},{0.039871f,1.12f},2.367552f,2.9f,{0,0},21},
  {{-12.645188f,19.92f},{0.404812f,1.12f},2.894332f,2.9f,{0,0},21},
  {{-11.851119f,19.92f},{0.389256f,1.12f},2.871876f,2.9f,{0,0},21},
  {{-11.103124f,19.92f},{0.35874f,1.12f},2.827828f,2.9f,{0,0},21},
  {{-10.429945f,19.92f},{0.314438f,1.12f},2.76388f,2.9f,{0,0},21},
  {{-9.857454f,19.92f},{0.258053f,1.12f},2.68249f,2.9f,{0,0},21},
  {{-9.407651f,19.92f},{0.191751f,1.12f},2.586785f,2.9f,{0,0},21},
  {{-9.097821f,19.92f},{0.118079f,1.12f},2.480443f,2.9f,{0,0},21},
  {{-8.939871f,19.92f},{0.039871f,1.12f},2.367552f,2.9f,{0,0},21},
  {{35.596415f,-27.78f},{0.453585f,1.42f},3.17193f,3.18f,{0,0},21},
  {{34.706676f,-27.78f},{0.436154f,1.42f},3.139959f,3.18f,{0,0},21},
  {{33.86856f,-27.78f},{0.401962f,1.42f},3.077247f,3.18f,{0,0},21},
  {{33.114276f,-27.78f},{0.352322f,1.42f},2.986202f,3.18f,{0,0},21},
  {{32.47281f,-27.78f},{0.289144f,1.42f},2.870324f,3.18f,{0,0},21},
  {{31.968813f,-27.78f},{0.214853f,1.42f},2.734067f,3.18f,{0,0},21},
  {{31.621654f,-27.78f},{0.132306f,1.42f},2.582665f,3.18f,{0,0},21},
  {{31.444674f,-27.78f},{0.044674f,1.42f},2.421938f,3.18f,{0,0},21},
  {{36.503585f,-27.78f},{0.453585f,1.42f},3.17193f,3.18f,{0,0},21},
  {{37.393324f,-27.78f},{0.436154f,1.42f},3.139959f,3.18f,{0,0},21},
  {{38.23144f,-27.78f},{0.401962f,1.42f},3.077247f,3.18f,{0,0},21},
  {{38.985724f,-27.78f},{0.352322f,1.42f},2.986202f,3.18f,{0,0},21},
  {{39.62719f,-27.78f},{0.289144f,1.42f},2.870324f,3.18f,{0,0},21},
  {{40.131187f,-27.78f},{0.214853f,1.42f},2.734067f,3.18f,{0,0},21},
  {{40.478346f,-27.78f},{0.132306f,1.42f},2.582665f,3.18f,{0,0},21},
  {{40.655326f,-27.78f},{0.044674f,1.42f},2.421938f,3.18f,{0,0},21}
}};
inline constexpr std::array<Vec,8> kStartsPv0{{{-7.8f,-63},{-2.6f,-63.8f},{2.6f,-63.8f},{7.8f,-63},{-24,-60},{29,-62},{-13.6f,-40},{15,-38}}};
inline constexpr std::array<Volume,161> kSolidsPv1{{
  {{-12.7875f,-13.6875f},{5.0625f,5.5125f},0,6.7f,{0,0},22},
  {{-6.5775f,-16.425f},{1.1475f,2.775f},0,2.85f,{0,0},16},
  {{-3.225f,-12},{1.35f,0.84f},0,1.3f,{0,0},1},
  {{-6.48f,-12},{0.82f,0.84f},0,2.58f,{0,0},1},
  {{-11.6625f,0.675f},{6.1875f,3.75f},0,6.25f,{0,0},0},
  {{-4.5525f,5.025f},{0.9225f,1.35f},0,5.4f,{0,0},16},
  {{4.815f,5.025f},{1.185f,1.35f},0,5.4f,{0,0},16},
  {{0,5.025f},{3.63f,0.975f},3.05f,5.4f,{0,0},17},
  {{-2.685f,4.635f},{0.945f,0.285f},0,3.05f,{0,0},2},
  {{2.685f,5.415f},{0.945f,0.285f},0,3.05f,{0,0},2},
  {{0,11.13f},{4.275f,0.78f},0,3.55f,{0,0},3},
  {{5.925f,13.35f},{0.75f,0.9f},0,1.23f,{0,0},1},
  {{-16.875f,-5.625f},{0.9f,2.55f},1.36f,3.35f,{0,0},14},
  {{-31.725f,-6.075f},{2.775f,15.825f},0,7.35f,{0,0},0},
  {{-23.4f,-2.7375f},{5.55f,10.9125f},3.25f,4.15f,{0,0},4},
  {{-26.2875f,-15.4875f},{2.6625f,1.8375f},0,5.8f,{0,0},16},
  {{-20.7375f,-14.5125f},{2.8875f,0.8625f},3.25f,5.8f,{0,0},17},
  {{-20.1f,6.3f},{2.25f,1.875f},0,3.25f,{0,0},3},
  {{-25.65f,8.9625f},{3.3f,0.7875f},3.1f,5.15f,{0,0},17},
  {{-18.6f,8.9625f},{3.75f,0.7875f},0,5.15f,{0,0},16},
  {{-27.75f,-4.125f},{0.8f,1.05f},0,2.55f,{0,0},1},
  {{-19.5f,-0.9f},{1.1f,0.825f},0,1.25f,{0,0},1},
  {{-13.875f,13.6125f},{0.975f,3.8625f},0,4.05f,{0,0},3},
  {{-9.7875f,14.94f},{3.1125f,0.84f},2.9f,4.15f,{0,0},17},
  {{-5.7975f,15.9525f},{0.8775f,1.9275f},0,4.15f,{0,0},16},
  {{-18,13.725f},{1.2f,0.95f},0,1.3f,{0,0},1},
  {{-18.38f,13.725f},{0.82f,0.95f},1.3f,2.55f,{0,0},1},
  {{-26.325f,19.35f},{1.8f,0.825f},0,1.24f,{0,0},1},
  {{-29.85f,14.4f},{0.875f,1.05f},0,2.42f,{0,0},6},
  {{-19.575f,24.225f},{3.675f,2.175f},0,5.55f,{0,0},22},
  {{-30.0375f,23.925f},{1.7625f,0.825f},0,2.6f,{0,0},3},
  {{8.55f,-12},{2.55f,5.25f},0,1.5f,{0,0.285714f},7},
  {{8.55f,3.075f},{2.55f,9.825f},2.63f,3,{0,0},4},
  {{8.55f,-4.8f},{2.55f,1.95f},0,2.63f,{0,0},16},
  {{8.55f,4.725f},{2.55f,2.325f},0,2.63f,{0,0},3},
  {{6.2175f,-2.2875f},{0.2175f,3.5625f},3,4.02f,{0,0},8},
  {{6.2175f,8.82f},{0.2175f,1.77f},3,4.12f,{0,0},8},
  {{16.35f,9.975f},{5.25f,2.925f},2.63f,3,{0,0},4},
  {{15.15f,12.6825f},{2.1f,0.2175f},3,4.08f,{0,0},8},
  {{16.95f,-9.0375f},{5.85f,6.1875f},0,7.55f,{0,0},0},
  {{16.95f,4.725f},{5.85f,2.325f},0,6.53f,{0,0},0},
  {{16.95f,-0.225f},{5.85f,2.625f},3.1f,5.9f,{0,0},4},
  {{12.75f,9.165f},{0.825f,0.825f},0,2.63f,{0,0},11},
  {{9.81f,4.8f},{0.81f,0.9f},3,4.28f,{0,0},1},
  {{17.5125f,-20.85f},{6.0375f,2.25f},0,6.33f,{0,0},22},
  {{32.5125f,-20.85f},{1.9875f,2.25f},0,5.15f,{0,0},16},
  {{27.0375f,-20.835f},{3.4875f,1.065f},3.18f,5.15f,{0,0},17},
  {{24.4725f,-21.135f},{0.9225f,0.315f},0,3.18f,{0,0},2},
  {{30,-20.385f},{0.525f,0.315f},0,3.18f,{0,0},2},
  {{32.67f,-7.95f},{1.05f,2.27f},0,1.63f,{0,0},9},
  {{24.285f,-12.69f},{0.94f,1.125f},0,1.3f,{0,0},1},
  {{21.525f,18.15f},{7.125f,5.25f},0,3,{0,0},16},
  {{26.4f,8.4f},{2.25f,4.5f},0,1.5f,{0,0.333333f},5},
  {{9.9f,18.375f},{4.5f,2.4f},0,1.5f,{0.333333f,0},5},
  {{14.7f,14.3625f},{0.3f,1.4625f},3,4.1f,{0,0},8},
  {{23.0025f,13.1625f},{1.0275f,0.2625f},3,4.1f,{0,0},8},
  {{17.415f,15.765f},{0.975f,1.275f},3,4.24f,{0,0},1},
  {{25.53f,20.73f},{1.175f,0.92f},3,4.3f,{0,0},1},
  {{25.8f,20.73f},{0.865f,0.92f},4.3f,5.55f,{0,0},1},
  {{31.4625f,21.1875f},{2.8125f,3.1875f},0,7.7f,{0,0},0},
  {{30.42f,10.365f},{0.975f,1.3f},0,1.2f,{0,0},1},
  {{17.85f,27.9f},{2.7f,4.5f},0,1.5f,{0,-0.333333f},7},
  {{-25.35f,-22.2f},{1.22f,0.92f},0,1.3f,{0,0},1},
  {{-17.4f,-23.625f},{1.28f,1.12f},0,2.55f,{0,0},6},
  {{-27.6f,2.4f},{0.93f,1.65f},0,1.28f,{0,0},1},
  {{-19.755f,3.33f},{1.28f,0.87f},0,2.48f,{0,0},6},
  {{-30.075f,18.6f},{1.05f,1.04f},0,2.52f,{0,0},1},
  {{-10.14f,9.66f},{1.38f,0.94f},0,1.3f,{0,0},1},
  {{4.35f,-12.36f},{1.09f,0.87f},0,1.24f,{0,0},1},
  {{12.63f,22.77f},{1.3f,0.86f},0,2.41f,{0,0},6},
  {{24.195f,-7.17f},{0.94f,1.22f},0,2.52f,{0,0},1},
  {{32.13f,2.475f},{1.26f,0.85f},0,1.28f,{0,0},1},
  {{22.575f,22.08f},{1.32f,0.8f},3,4.25f,{0,0},1},
  {{-0.51f,-25.755f},{6.99f,1.005f},0,3.9f,{0,0},3},
  {{0,25.74f},{7.5f,1.065f},0,3.6f,{0,0},16},
  {{18.4575f,-28.3725f},{0.8775f,2.0025f},0,3,{0,0},3},
  {{-18.4575f,28.2f},{0.8925f,1.8f},0,3.25f,{0,0},3},
  {{-30.9f,-31.0575f},{3.6f,4.9425f},0,6.12f,{0,0},0},
  {{29.325f,32.325f},{5.175f,3.675f},0,5.8f,{0,0},0},
  {{13.68f,-30.045f},{1.33f,0.92f},0,1.27f,{0,0},1},
  {{-25.65f,29.505f},{1.05f,2.27f},0,1.63f,{0,0},9},
  {{-0.354089f,5.025f},{0.354089f,0.975f},3.042891f,3.05f,{0,0},21},
  {{-1.048659f,5.025f},{0.340481f,0.975f},3.014726f,3.05f,{0,0},21},
  {{-1.70293f,5.025f},{0.31379f,0.975f},2.959479f,3.05f,{0,0},21},
  {{-2.291759f,5.025f},{0.275039f,0.975f},2.879273f,3.05f,{0,0},21},
  {{-2.792516f,5.025f},{0.225719f,0.975f},2.77719f,3.05f,{0,0},21},
  {{-3.185959f,5.025f},{0.167724f,0.975f},2.657154f,3.05f,{0,0},21},
  {{-3.456967f,5.025f},{0.103284f,0.975f},2.523776f,3.05f,{0,0},21},
  {{-3.595125f,5.025f},{0.034875f,0.975f},2.382183f,3.05f,{0,0},21},
  {{0.354089f,5.025f},{0.354089f,0.975f},3.042891f,3.05f,{0,0},21},
  {{1.048659f,5.025f},{0.340481f,0.975f},3.014726f,3.05f,{0,0},21},
  {{1.70293f,5.025f},{0.31379f,0.975f},2.959479f,3.05f,{0,0},21},
  {{2.291759f,5.025f},{0.275039f,0.975f},2.879273f,3.05f,{0,0},21},
  {{2.792516f,5.025f},{0.225719f,0.975f},2.77719f,3.05f,{0,0},21},
  {{3.185959f,5.025f},{0.167724f,0.975f},2.657154f,3.05f,{0,0},21},
  {{3.456967f,5.025f},{0.103284f,0.975f},2.523776f,3.05f,{0,0},21},
  {{3.595125f,5.025f},{0.034875f,0.975f},2.382183f,3.05f,{0,0},21},
  {{-21.019162f,-14.5125f},{0.281662f,0.8625f},3.24193f,3.25f,{0,0},21},
  {{-21.571661f,-14.5125f},{0.270838f,0.8625f},3.209959f,3.25f,{0,0},21},
  {{-22.092104f,-14.5125f},{0.249605f,0.8625f},3.147247f,3.25f,{0,0},21},
  {{-22.56049f,-14.5125f},{0.218781f,0.8625f},3.056202f,3.25f,{0,0},21},
  {{-22.95882f,-14.5125f},{0.179549f,0.8625f},2.940324f,3.25f,{0,0},21},
  {{-23.271785f,-14.5125f},{0.133417f,0.8625f},2.804067f,3.25f,{0,0},21},
  {{-23.48736f,-14.5125f},{0.082158f,0.8625f},2.652665f,3.25f,{0,0},21},
  {{-23.597259f,-14.5125f},{0.027741f,0.8625f},2.491938f,3.25f,{0,0},21},
  {{-20.455838f,-14.5125f},{0.281662f,0.8625f},3.24193f,3.25f,{0,0},21},
  {{-19.903339f,-14.5125f},{0.270838f,0.8625f},3.209959f,3.25f,{0,0},21},
  {{-19.382896f,-14.5125f},{0.249605f,0.8625f},3.147247f,3.25f,{0,0},21},
  {{-18.91451f,-14.5125f},{0.218781f,0.8625f},3.056202f,3.25f,{0,0},21},
  {{-18.51618f,-14.5125f},{0.179549f,0.8625f},2.940324f,3.25f,{0,0},21},
  {{-18.203215f,-14.5125f},{0.133417f,0.8625f},2.804067f,3.25f,{0,0},21},
  {{-17.98764f,-14.5125f},{0.082158f,0.8625f},2.652665f,3.25f,{0,0},21},
  {{-17.877741f,-14.5125f},{0.027741f,0.8625f},2.491938f,3.25f,{0,0},21},
  {{-25.971899f,8.9625f},{0.321899f,0.7875f},3.09241f,3.1f,{0,0},21},
  {{-26.603327f,8.9625f},{0.309529f,0.7875f},3.062343f,3.1f,{0,0},21},
  {{-27.198119f,8.9625f},{0.285263f,0.7875f},3.003363f,3.1f,{0,0},21},
  {{-27.733417f,8.9625f},{0.250035f,0.7875f},2.917738f,3.1f,{0,0},21},
  {{-28.188651f,8.9625f},{0.205199f,0.7875f},2.808757f,3.1f,{0,0},21},
  {{-28.546326f,8.9625f},{0.152476f,0.7875f},2.68061f,3.1f,{0,0},21},
  {{-28.792697f,8.9625f},{0.093894f,0.7875f},2.538221f,3.1f,{0,0},21},
  {{-28.918296f,8.9625f},{0.031704f,0.7875f},2.387061f,3.1f,{0,0},21},
  {{-25.328101f,8.9625f},{0.321899f,0.7875f},3.09241f,3.1f,{0,0},21},
  {{-24.696673f,8.9625f},{0.309529f,0.7875f},3.062343f,3.1f,{0,0},21},
  {{-24.101881f,8.9625f},{0.285263f,0.7875f},3.003363f,3.1f,{0,0},21},
  {{-23.566583f,8.9625f},{0.250035f,0.7875f},2.917738f,3.1f,{0,0},21},
  {{-23.111349f,8.9625f},{0.205199f,0.7875f},2.808757f,3.1f,{0,0},21},
  {{-22.753674f,8.9625f},{0.152476f,0.7875f},2.68061f,3.1f,{0,0},21},
  {{-22.507303f,8.9625f},{0.093894f,0.7875f},2.538221f,3.1f,{0,0},21},
  {{-22.381704f,8.9625f},{0.031704f,0.7875f},2.387061f,3.1f,{0,0},21},
  {{-10.091109f,14.94f},{0.303609f,0.84f},2.894332f,2.9f,{0,0},21},
  {{-10.68666f,14.94f},{0.291942f,0.84f},2.871876f,2.9f,{0,0},21},
  {{-11.247657f,14.94f},{0.269055f,0.84f},2.827828f,2.9f,{0,0},21},
  {{-11.752541f,14.94f},{0.235829f,0.84f},2.76388f,2.9f,{0,0},21},
  {{-12.18191f,14.94f},{0.19354f,0.84f},2.68249f,2.9f,{0,0},21},
  {{-12.519262f,14.94f},{0.143813f,0.84f},2.586785f,2.9f,{0,0},21},
  {{-12.751635f,14.94f},{0.08856f,0.84f},2.480443f,2.9f,{0,0},21},
  {{-12.870097f,14.94f},{0.029903f,0.84f},2.367552f,2.9f,{0,0},21},
  {{-9.483891f,14.94f},{0.303609f,0.84f},2.894332f,2.9f,{0,0},21},
  {{-8.88834f,14.94f},{0.291942f,0.84f},2.871876f,2.9f,{0,0},21},
  {{-8.327343f,14.94f},{0.269055f,0.84f},2.827828f,2.9f,{0,0},21},
  {{-7.822459f,14.94f},{0.235829f,0.84f},2.76388f,2.9f,{0,0},21},
  {{-7.39309f,14.94f},{0.19354f,0.84f},2.68249f,2.9f,{0,0},21},
  {{-7.055738f,14.94f},{0.143813f,0.84f},2.586785f,2.9f,{0,0},21},
  {{-6.823365f,14.94f},{0.08856f,0.84f},2.480443f,2.9f,{0,0},21},
  {{-6.704903f,14.94f},{0.029903f,0.84f},2.367552f,2.9f,{0,0},21},
  {{26.697311f,-20.835f},{0.340189f,1.065f},3.17193f,3.18f,{0,0},21},
  {{26.030007f,-20.835f},{0.327115f,1.065f},3.139959f,3.18f,{0,0},21},
  {{25.40142f,-20.835f},{0.301471f,1.065f},3.077247f,3.18f,{0,0},21},
  {{24.835707f,-20.835f},{0.264242f,1.065f},2.986202f,3.18f,{0,0},21},
  {{24.354607f,-20.835f},{0.216858f,1.065f},2.870324f,3.18f,{0,0},21},
  {{23.97661f,-20.835f},{0.16114f,1.065f},2.734067f,3.18f,{0,0},21},
  {{23.716241f,-20.835f},{0.099229f,1.065f},2.582665f,3.18f,{0,0},21},
  {{23.583506f,-20.835f},{0.033506f,1.065f},2.421938f,3.18f,{0,0},21},
  {{27.377689f,-20.835f},{0.340189f,1.065f},3.17193f,3.18f,{0,0},21},
  {{28.044993f,-20.835f},{0.327115f,1.065f},3.139959f,3.18f,{0,0},21},
  {{28.67358f,-20.835f},{0.301471f,1.065f},3.077247f,3.18f,{0,0},21},
  {{29.239293f,-20.835f},{0.264242f,1.065f},2.986202f,3.18f,{0,0},21},
  {{29.720393f,-20.835f},{0.216858f,1.065f},2.870324f,3.18f,{0,0},21},
  {{30.09839f,-20.835f},{0.16114f,1.065f},2.734067f,3.18f,{0,0},21},
  {{30.358759f,-20.835f},{0.099229f,1.065f},2.582665f,3.18f,{0,0},21},
  {{30.491494f,-20.835f},{0.033506f,1.065f},2.421938f,3.18f,{0,0},21}
}};
inline constexpr std::array<Vec,8> kStartsPv1{{{-5.85f,-31.5f},{-1.95f,-32.1f},{1.95f,-32.1f},{5.85f,-31.5f},{-13.35f,-31.95f},{21,-31.5f},{-10.5f,-22.8f},{9.75f,-22.05f}}};
inline constexpr std::array<Volume,234> kSolidsPv2{{
  {{-12.74f,-17.3f},{6.26f,6.1f},0,6.14f,{0,0},0},
  {{10.02f,-20.43f},{4.42f,5.01f},0,5.74f,{0,0},0},
  {{4.2f,-17.1f},{0.7f,0.84f},0,1.24f,{0,0},10},
  {{-17.65f,-3.8f},{3.15f,7.4f},0,7.03f,{0,0},0},
  {{-10.15f,-1.63f},{4.35f,2.27f},0,4.25f,{0,0},16},
  {{-5.3f,9.21f},{2.2f,2.87f},0,7.47f,{0,0},0},
  {{-11,8.74f},{3.5f,2.32f},3.28f,5.26f,{0,0},17},
  {{-16.52f,9.73f},{2.02f,4.87f},0,4.31f,{0,0},16},
  {{-3.54f,-6.98f},{0.925f,0.905f},0,1.24f,{0,0},13},
  {{7.8f,-9.36f},{1.325f,0.95f},0,1.3f,{0,0},1},
  {{8.28f,-9.36f},{0.845f,0.95f},1.3f,2.54f,{0,0},1},
  {{0,6.18f},{0.8f,0.8f},0,8.6f,{0,0},11},
  {{6.45f,12.21f},{3.35f,0.63f},0,1.15f,{0,0},16},
  {{8.56f,9.74f},{0.765f,0.865f},0,2.22f,{0,0},6},
  {{-5.04f,2.52f},{0.925f,0.915f},0,1.28f,{0,0},10},
  {{20,0},{8,12},2.62f,3,{0,0},4},
  {{20,0},{8.38f,12.38f},6.05f,6.51f,{0,0},15},
  {{10.1f,0},{1.9f,5},2.66f,3,{0,0},6},
  {{8.44f,0},{0.24f,5},3,3.94f,{0,0},8},
  {{20,-1.6f},{0.4f,4.2f},0,2.62f,{0,0},3},
  {{17.8f,0.6f},{0.4f,3.9f},3,6.05f,{0,0},3},
  {{27.6f,-7.42f},{0.4f,4.58f},0,2.62f,{0,0},0},
  {{27.6f,7.32f},{0.4f,4.68f},0,2.62f,{0,0},0},
  {{12.4f,-8.1f},{0.4f,3.9f},0,2.62f,{0,0},0},
  {{12.4f,8.1f},{0.4f,3.9f},0,2.62f,{0,0},0},
  {{15.2f,-11.64f},{2.4f,0.36f},0,2.62f,{0,0},3},
  {{16.4f,11.64f},{3.6f,0.36f},0,2.62f,{0,0},3},
  {{26.46f,11.64f},{0.74f,0.36f},0,2.62f,{0,0},3},
  {{27.6f,0},{0.4f,12},3,6.05f,{0,0},0},
  {{12.4f,-8.1f},{0.4f,3.9f},3,6.05f,{0,0},0},
  {{12.4f,8.1f},{0.4f,3.9f},3,6.05f,{0,0},0},
  {{15.2f,-11.64f},{2.4f,0.36f},3,6.05f,{0,0},3},
  {{16.4f,11.64f},{3.6f,0.36f},3,6.05f,{0,0},3},
  {{26.46f,11.64f},{0.74f,0.36f},3,6.05f,{0,0},3},
  {{12.4f,0},{0.4f,4.2f},0,1.02f,{0,0},16},
  {{12.4f,0},{0.4f,4.2f},2.25f,2.62f,{0,0},3},
  {{25,-11.64f},{2.2f,0.36f},3,6.05f,{0,0},3},
  {{22.86f,11.64f},{2.86f,0.36f},5.4f,6.05f,{0,0},6},
  {{22.86f,18},{2.7f,6},0,1.5f,{0,-0.25f},5},
  {{20.2f,-18},{2.54f,6},0,1.5f,{0,0.25f},7},
  {{27.6f,-0.1f},{0.4f,2.74f},2.25f,2.62f,{0,0},3},
  {{-39.5f,-21.95f},{4.5f,11.05f},0,5.42f,{0,0},0},
  {{-34.45f,-13.95f},{0.55f,3.05f},0,3.68f,{0,0},16},
  {{-23.7f,-20.93f},{4.7f,3.51f},0,5.6f,{0,0},0},
  {{-24.82f,-7.57f},{4.02f,3.63f},0,5.82f,{0,0},0},
  {{-30.46f,-6.21f},{1.62f,2.27f},0,2.75f,{0,0},3},
  {{-27.18f,-12.7f},{1.075f,0.75f},0,1.27f,{0,0},19},
  {{-42,-3.63f},{2,7.27f},0,4.82f,{0,0},0},
  {{-38.82f,6},{5.18f,2.36f},0,5.98f,{0,0},0},
  {{-23.14f,0.35f},{2.34f,4.29f},0,3.6f,{0,0},16},
  {{-37.44f,2.22f},{1.21f,0.71f},0,1.3f,{0,0},10},
  {{-21.87f,10.81f},{3.33f,3.75f},0,6.28f,{0,0},0},
  {{-27.38f,9.5f},{1.09f,1.1f},0,1.16f,{0,0},13},
  {{-36.84f,10.38f},{1.39f,0.975f},0,1.27f,{0,0},19},
  {{-28,21.64f},{1.7f,1.7f},0,1.12f,{0,0},18},
  {{-38.14f,21.95f},{1.94f,5.05f},0,3.36f,{0,0},16},
  {{-34.38f,24.62f},{0.905f,1.06f},0,1.28f,{0,0},10},
  {{-20.08f,19.76f},{0.925f,1},0,1.24f,{0,0},10},
  {{-15.43f,17.31f},{0.77f,2.71f},0,3.56f,{0,0},16},
  {{-15.43f,23.72f},{0.77f,3.7f},2.91f,3.56f,{0,0},17},
  {{-11.66f,29.43f},{4.54f,2.01f},0,6.18f,{0,0},0},
  {{-34.48f,32.04f},{6.02f,2.46f},0,6.54f,{0,0},0},
  {{-25.15f,32.04f},{3.31f,1.18f},3.28f,4.87f,{0,0},17},
  {{-20.72f,31.84f},{1.12f,2.36f},0,4.87f,{0,0},16},
  {{-2.45f,21.54f},{4.99f,3.66f},0,5.71f,{0,0},0},
  {{-9.64f,22.84f},{1.1f,0.95f},0,1.26f,{0,0},10},
  {{12.06f,21.87f},{1.34f,4.33f},0,3.8f,{0,0},16},
  {{15.75f,21.79f},{2.35f,1.05f},3.04f,3.8f,{0,0},17},
  {{18.86f,21.95f},{0.76f,2.15f},0,3.8f,{0,0},11},
  {{39.6f,-9.73f},{4.4f,7.07f},0,6.42f,{0,0},0},
  {{40.81f,3.19f},{3.19f,5.85f},0,5.86f,{0,0},0},
  {{35.86f,5.78f},{1.76f,3.26f},0,4.85f,{0,0},0},
  {{31.05f,5.04f},{3.05f,1},1.36f,2.94f,{0,0},14},
  {{31.4f,-12},{1.39f,1.3f},0,1.3f,{0,0},13},
  {{29.28f,20.23f},{1.28f,5.17f},0,5.53f,{0,0},0},
  {{37.1f,18.86f},{1.95f,0.79f},0,1.28f,{0,0},13},
  {{31.6f,14.36f},{1,1},0,3.61f,{0,0},11},
  {{40.98f,14.36f},{1,1},0,3.61f,{0,0},11},
  {{36.29f,14.36f},{5.69f,1},3.61f,4.08f,{0,0},12},
  {{38.66f,27.35f},{5.34f,1.05f},0,2.87f,{0,0},16},
  {{-29.8f,-24.42f},{0.97f,1.11f},0,1.27f,{0,0},10},
  {{-37.8f,-5.04f},{1.37f,0.97f},0,1.25f,{0,0},19},
  {{-29.08f,3.32f},{1.13f,0.88f},0,1.23f,{0,0},13},
  {{-34.22f,17.46f},{1.08f,0.94f},0,1.25f,{0,0},10},
  {{-24.66f,27.68f},{1.27f,0.92f},0,2.38f,{0,0},6},
  {{-11.36f,2.94f},{1.03f,0.86f},0,1.26f,{0,0},10},
  {{-4.96f,-20.22f},{0.91f,1.11f},0,1.28f,{0,0},13},
  {{4.96f,9.08f},{1.05f,0.91f},0,1.27f,{0,0},10},
  {{15.12f,-3.9f},{1.13f,0.82f},0,1.28f,{0,0},1},
  {{25.82f,3.24f},{0.94f,0.94f},3,4.24f,{0,0},1},
  {{39.8f,-23.98f},{1.18f,0.98f},0,1.25f,{0,0},19},
  {{39.26f,11.14f},{1.08f,0.89f},0,1.28f,{0,0},13},
  {{0.55f,-34.27f},{11.25f,1.57f},0,3.74f,{0,0},16},
  {{1.14f,35.19f},{11.54f,1.53f},0,3.88f,{0,0},16},
  {{0.3f,-46.01f},{15.7f,1.91f},0,6.7f,{0,0},0},
  {{-1,45.55f},{16,2.15f},0,6.32f,{0,0},0},
  {{-27.17f,-40.74f},{4.63f,7.66f},0,7.27f,{0,0},0},
  {{28.64f,-42.22f},{5.36f,8},0,6.16f,{0,0},0},
  {{-31.54f,44.39f},{7.5f,4.97f},0,5.9f,{0,0},0},
  {{28.35f,41.37f},{5.13f,6.77f},0,6.1f,{0,0},0},
  {{19.68f,-36.84f},{1,1},0,1.25f,{0,0},10},
  {{-19.62f,44.92f},{1.215f,1},0,1.3f,{0,0},19},
  {{-49,-44.1f},{5,14.44f},0,7.68f,{0,0},0},
  {{-49,-10.65f},{5,19.01f},0,6.73f,{0,0},0},
  {{-50.22f,22.68f},{3.78f,14.32f},0,5.9f,{0,0},0},
  {{-48.15f,56},{5.85f,10},0,6.26f,{0,0},0},
  {{-40.66f,-42.66f},{1.16f,1.535f},0,1.21f,{0,0},13},
  {{48.75f,-52},{5.25f,14},0,6.55f,{0,0},0},
  {{39.65f,-28.33f},{6.95f,1.37f},0,3.77f,{0,0},16},
  {{49,-3.88f},{5,12.92f},0,8.13f,{0,0},0},
  {{50.38f,22.65f},{3.62f,13.61f},0,7.52f,{0,0},0},
  {{48.33f,48.47f},{5.67f,12.21f},0,4.94f,{0,0},0},
  {{38.64f,43.54f},{1.375f,1.06f},0,1.27f,{0,0},10},
  {{39.24f,-20.64f},{1.1f,0.95f},0,1.3f,{0,0},1},
  {{-35.4f,-50.72f},{1.42f,1.04f},0,1.22f,{0,0},19},
  {{-19.46f,-46.7f},{1.04f,1.2f},0,1.25f,{0,0},13},
  {{20.82f,-53.96f},{1.4f,1.04f},0,1.28f,{0,0},10},
  {{36.9f,-37},{1.15f,1.15f},0,2.45f,{0,0},1},
  {{-41.5f,35},{0.97f,1.13f},0,2.42f,{0,0},6},
  {{-27.42f,52.22f},{1.33f,0.96f},0,1.29f,{0,0},10},
  {{19.12f,47.44f},{1.21f,1.17f},0,1.27f,{0,0},13},
  {{37.02f,52.66f},{1.48f,1.12f},0,1.26f,{0,0},19},
  {{-12.74f,-20.35f},{6.26f,3.05f},6.14f,6.9635f,{0,0.27f},20},
  {{-12.74f,-14.25f},{6.26f,3.05f},6.14f,6.9635f,{0,-0.27f},20},
  {{7.81f,-20.43f},{2.21f,5.01f},5.74f,6.3367f,{0.27f,0},20},
  {{12.23f,-20.43f},{2.21f,5.01f},5.74f,6.3367f,{-0.27f,0},20},
  {{-19.224999999999998f,-3.8f},{1.575f,7.4f},7.03f,7.45525f,{0.27f,0},20},
  {{-16.075f,-3.8f},{1.575f,7.4f},7.03f,7.45525f,{-0.27f,0},20},
  {{-11.341408f,8.74f},{0.341408f,2.32f},3.27193f,3.28f,{0,0},21},
  {{-12.011104f,8.74f},{0.328288f,2.32f},3.239959f,3.28f,{0,0},21},
  {{-12.641944f,8.74f},{0.302552f,2.32f},3.177247f,3.28f,{0,0},21},
  {{-13.209685f,8.74f},{0.265189f,2.32f},3.086202f,3.28f,{0,0},21},
  {{-13.692509f,8.74f},{0.217635f,2.32f},2.970324f,3.28f,{0,0},21},
  {{-14.071861f,8.74f},{0.161717f,2.32f},2.834067f,3.28f,{0,0},21},
  {{-14.333163f,8.74f},{0.099585f,2.32f},2.682665f,3.28f,{0,0},21},
  {{-14.466374f,8.74f},{0.033626f,2.32f},2.521938f,3.28f,{0,0},21},
  {{-10.658592f,8.74f},{0.341408f,2.32f},3.27193f,3.28f,{0,0},21},
  {{-9.988896f,8.74f},{0.328288f,2.32f},3.239959f,3.28f,{0,0},21},
  {{-9.358056f,8.74f},{0.302552f,2.32f},3.177247f,3.28f,{0,0},21},
  {{-8.790315f,8.74f},{0.265189f,2.32f},3.086202f,3.28f,{0,0},21},
  {{-8.307491f,8.74f},{0.217635f,2.32f},2.970324f,3.28f,{0,0},21},
  {{-7.928139f,8.74f},{0.161717f,2.32f},2.834067f,3.28f,{0,0},21},
  {{-7.666837f,8.74f},{0.099585f,2.32f},2.682665f,3.28f,{0,0},21},
  {{-7.533626f,8.74f},{0.033626f,2.32f},2.521938f,3.28f,{0,0},21},
  {{15.809999999999999f,0},{4.19f,12.38f},6.51f,7.465002f,{0.227924f,0},20},
  {{24.19f,0},{4.19f,12.38f},6.51f,7.465002f,{-0.227924f,0},20},
  {{-41.75f,-21.95f},{2.25f,11.05f},5.42f,6.0275f,{0.27f,0},20},
  {{-37.25f,-21.95f},{2.25f,11.05f},5.42f,6.0275f,{-0.27f,0},20},
  {{-23.7f,-22.685f},{4.7f,1.755f},5.6f,6.07385f,{0,0.27f},20},
  {{-23.7f,-19.175f},{4.7f,1.755f},5.6f,6.07385f,{0,-0.27f},20},
  {{-24.82f,-9.385f},{4.02f,1.815f},5.82f,6.31005f,{0,0.27f},20},
  {{-24.82f,-5.755000000000001f},{4.02f,1.815f},5.82f,6.31005f,{0,-0.27f},20},
  {{-38.82f,4.82f},{5.18f,1.18f},5.98f,6.2986f,{0,0.27f},20},
  {{-38.82f,7.18f},{5.18f,1.18f},5.98f,6.2986f,{0,-0.27f},20},
  {{-23.535f,10.81f},{1.665f,3.75f},6.28f,6.72955f,{0.27f,0},20},
  {{-20.205000000000002f,10.81f},{1.665f,3.75f},6.28f,6.72955f,{-0.27f,0},20},
  {{-15.43f,23.359083f},{0.77f,0.360917f},2.904236f,2.91f,{0,0},21},
  {{-15.43f,22.651119f},{0.77f,0.347047f},2.881399f,2.91f,{0,0},21},
  {{-15.43f,21.984231f},{0.77f,0.319841f},2.836605f,2.91f,{0,0},21},
  {{-15.43f,21.384048f},{0.77f,0.280343f},2.771573f,2.91f,{0,0},21},
  {{-15.43f,20.873634f},{0.77f,0.230071f},2.688803f,2.91f,{0,0},21},
  {{-15.43f,20.472604f},{0.77f,0.170958f},2.591476f,2.91f,{0,0},21},
  {{-15.43f,20.19637f},{0.77f,0.105276f},2.483332f,2.91f,{0,0},21},
  {{-15.43f,20.055547f},{0.77f,0.035547f},2.368527f,2.91f,{0,0},21},
  {{-15.43f,24.080917f},{0.77f,0.360917f},2.904236f,2.91f,{0,0},21},
  {{-15.43f,24.788881f},{0.77f,0.347047f},2.881399f,2.91f,{0,0},21},
  {{-15.43f,25.455769f},{0.77f,0.319841f},2.836605f,2.91f,{0,0},21},
  {{-15.43f,26.055952f},{0.77f,0.280343f},2.771573f,2.91f,{0,0},21},
  {{-15.43f,26.566366f},{0.77f,0.230071f},2.688803f,2.91f,{0,0},21},
  {{-15.43f,26.967396f},{0.77f,0.170958f},2.591476f,2.91f,{0,0},21},
  {{-15.43f,27.24363f},{0.77f,0.105276f},2.483332f,2.91f,{0,0},21},
  {{-15.43f,27.384453f},{0.77f,0.035547f},2.368527f,2.91f,{0,0},21},
  {{-34.48f,30.81f},{6.02f,1.23f},6.54f,6.8721f,{0,0.27f},20},
  {{-34.48f,33.269999999999996f},{6.02f,1.23f},6.54f,6.8721f,{0,-0.27f},20},
  {{-25.472874f,32.04f},{0.322874f,1.18f},3.27193f,3.28f,{0,0},21},
  {{-26.106216f,32.04f},{0.310467f,1.18f},3.239959f,3.28f,{0,0},21},
  {{-26.70281f,32.04f},{0.286128f,1.18f},3.177247f,3.28f,{0,0},21},
  {{-27.23973f,32.04f},{0.250793f,1.18f},3.086202f,3.28f,{0,0},21},
  {{-27.696344f,32.04f},{0.20582f,1.18f},2.970324f,3.28f,{0,0},21},
  {{-28.055103f,32.04f},{0.152938f,1.18f},2.834067f,3.28f,{0,0},21},
  {{-28.30222f,32.04f},{0.094179f,1.18f},2.682665f,3.28f,{0,0},21},
  {{-28.4282f,32.04f},{0.0318f,1.18f},2.521938f,3.28f,{0,0},21},
  {{-24.827126f,32.04f},{0.322874f,1.18f},3.27193f,3.28f,{0,0},21},
  {{-24.193784f,32.04f},{0.310467f,1.18f},3.239959f,3.28f,{0,0},21},
  {{-23.59719f,32.04f},{0.286128f,1.18f},3.177247f,3.28f,{0,0},21},
  {{-23.06027f,32.04f},{0.250793f,1.18f},3.086202f,3.28f,{0,0},21},
  {{-22.603656f,32.04f},{0.20582f,1.18f},2.970324f,3.28f,{0,0},21},
  {{-22.244897f,32.04f},{0.152938f,1.18f},2.834067f,3.28f,{0,0},21},
  {{-21.99778f,32.04f},{0.094179f,1.18f},2.682665f,3.28f,{0,0},21},
  {{-21.8718f,32.04f},{0.0318f,1.18f},2.521938f,3.28f,{0,0},21},
  {{-2.45f,19.71f},{4.99f,1.83f},5.71f,6.2041f,{0,0.27f},20},
  {{-2.45f,23.369999999999997f},{4.99f,1.83f},5.71f,6.2041f,{0,-0.27f},20},
  {{15.520769f,21.79f},{0.229231f,1.05f},3.032987f,3.04f,{0,0},21},
  {{15.071116f,21.79f},{0.220422f,1.05f},3.005203f,3.04f,{0,0},21},
  {{14.647552f,21.79f},{0.203142f,1.05f},2.950702f,3.04f,{0,0},21},
  {{14.266355f,21.79f},{0.178055f,1.05f},2.87158f,3.04f,{0,0},21},
  {{13.942173f,21.79f},{0.146126f,1.05f},2.770877f,3.04f,{0,0},21},
  {{13.687465f,21.79f},{0.108582f,1.05f},2.652463f,3.04f,{0,0},21},
  {{13.512019f,21.79f},{0.066864f,1.05f},2.520887f,3.04f,{0,0},21},
  {{13.422577f,21.79f},{0.022577f,1.05f},2.381208f,3.04f,{0,0},21},
  {{15.979231f,21.79f},{0.229231f,1.05f},3.032987f,3.04f,{0,0},21},
  {{16.428884f,21.79f},{0.220422f,1.05f},3.005203f,3.04f,{0,0},21},
  {{16.852448f,21.79f},{0.203142f,1.05f},2.950702f,3.04f,{0,0},21},
  {{17.233645f,21.79f},{0.178055f,1.05f},2.87158f,3.04f,{0,0},21},
  {{17.557827f,21.79f},{0.146126f,1.05f},2.770877f,3.04f,{0,0},21},
  {{17.812535f,21.79f},{0.108582f,1.05f},2.652463f,3.04f,{0,0},21},
  {{17.987981f,21.79f},{0.066864f,1.05f},2.520887f,3.04f,{0,0},21},
  {{18.077423f,21.79f},{0.022577f,1.05f},2.381208f,3.04f,{0,0},21},
  {{37.4f,-9.73f},{2.2f,7.07f},6.42f,7.014f,{0.27f,0},20},
  {{41.800000000000004f,-9.73f},{2.2f,7.07f},6.42f,7.014f,{-0.27f,0},20},
  {{39.215f,3.19f},{1.595f,5.85f},5.86f,6.29065f,{0.27f,0},20},
  {{42.405f,3.19f},{1.595f,5.85f},5.86f,6.29065f,{-0.27f,0},20},
  {{-29.485000000000003f,-40.74f},{2.315f,7.66f},7.27f,7.89505f,{0.27f,0},20},
  {{-24.855f,-40.74f},{2.315f,7.66f},7.27f,7.89505f,{-0.27f,0},20},
  {{25.96f,-42.22f},{2.68f,8},6.16f,6.8836f,{0.27f,0},20},
  {{31.32f,-42.22f},{2.68f,8},6.16f,6.8836f,{-0.27f,0},20},
  {{-31.54f,41.905f},{7.5f,2.485f},5.9f,6.57095f,{0,0.27f},20},
  {{-31.54f,46.875f},{7.5f,2.485f},5.9f,6.57095f,{0,-0.27f},20},
  {{25.785f,41.37f},{2.565f,6.77f},6.1f,6.79255f,{0.27f,0},20},
  {{30.915000000000003f,41.37f},{2.565f,6.77f},6.1f,6.79255f,{-0.27f,0},20},
  {{-51.5f,-44.1f},{2.5f,14.44f},7.68f,8.355f,{0.27f,0},20},
  {{-46.5f,-44.1f},{2.5f,14.44f},7.68f,8.355f,{-0.27f,0},20},
  {{-51.5f,-10.65f},{2.5f,19.01f},6.73f,7.405f,{0.27f,0},20},
  {{-46.5f,-10.65f},{2.5f,19.01f},6.73f,7.405f,{-0.27f,0},20},
  {{-52.11f,22.68f},{1.89f,14.32f},5.9f,6.4103f,{0.27f,0},20},
  {{-48.33f,22.68f},{1.89f,14.32f},5.9f,6.4103f,{-0.27f,0},20},
  {{-51.074999999999996f,56},{2.925f,10},6.26f,7.04975f,{0.27f,0},20},
  {{-45.225f,56},{2.925f,10},6.26f,7.04975f,{-0.27f,0},20},
  {{46.125f,-52},{2.625f,14},6.55f,7.25875f,{0.27f,0},20},
  {{51.375f,-52},{2.625f,14},6.55f,7.25875f,{-0.27f,0},20},
  {{46.5f,-3.88f},{2.5f,12.92f},8.13f,8.805f,{0.27f,0},20},
  {{51.5f,-3.88f},{2.5f,12.92f},8.13f,8.805f,{-0.27f,0},20},
  {{48.57f,22.65f},{1.81f,13.61f},7.52f,8.0087f,{0.27f,0},20},
  {{52.190000000000005f,22.65f},{1.81f,13.61f},7.52f,8.0087f,{-0.27f,0},20}
}};
inline constexpr std::array<Vec,8> kStartsPv2{{{-7.8f,-56},{-2.6f,-56.8f},{2.6f,-56.8f},{7.8f,-56},{-27,-56},{25,-56},{-14.7f,-40},{15.1f,-40}}};
inline constexpr std::array<Volume,197> kSolidsPv3{{
  {{-9.555f,-12.975f},{4.695f,4.575f},0,6.14f,{0,0},0},
  {{7.515f,-15.3225f},{3.315f,3.7575f},0,5.74f,{0,0},0},
  {{3.15f,-12.825f},{0.7f,0.84f},0,1.24f,{0,0},10},
  {{-13.2375f,-2.85f},{2.3625f,5.55f},0,7.03f,{0,0},0},
  {{-7.6125f,-1.2225f},{3.2625f,1.7025f},0,4.25f,{0,0},16},
  {{-3.975f,6.9075f},{1.65f,2.1525f},0,7.47f,{0,0},0},
  {{-8.25f,6.555f},{2.625f,1.74f},3.28f,5.26f,{0,0},17},
  {{-12.39f,7.2975f},{1.515f,3.6525f},0,4.31f,{0,0},16},
  {{-2.655f,-5.235f},{0.925f,0.905f},0,1.24f,{0,0},13},
  {{5.85f,-7.02f},{1.325f,0.95f},0,1.3f,{0,0},1},
  {{6.33f,-7.02f},{0.845f,0.95f},1.3f,2.54f,{0,0},1},
  {{0,4.635f},{0.8f,0.8f},0,8.6f,{0,0},11},
  {{4.8375f,9.1575f},{2.5125f,0.4725f},0,1.15f,{0,0},16},
  {{6.42f,7.305f},{0.765f,0.865f},0,2.22f,{0,0},6},
  {{-3.78f,1.89f},{0.925f,0.915f},0,1.28f,{0,0},10},
  {{15,0},{6,9},2.62f,3,{0,0},4},
  {{15,0},{6.285f,9.285f},6.05f,6.51f,{0,0},15},
  {{7.575f,0},{1.425f,3.75f},2.66f,3,{0,0},6},
  {{6.33f,0},{0.18f,3.75f},3,3.94f,{0,0},8},
  {{15,-1.2f},{0.3f,3.15f},0,2.62f,{0,0},3},
  {{13.35f,0.45f},{0.3f,2.925f},3,6.05f,{0,0},3},
  {{20.7f,-5.565f},{0.3f,3.435f},0,2.62f,{0,0},0},
  {{20.7f,5.49f},{0.3f,3.51f},0,2.62f,{0,0},0},
  {{9.3f,-6.075f},{0.3f,2.925f},0,2.62f,{0,0},0},
  {{9.3f,6.075f},{0.3f,2.925f},0,2.62f,{0,0},0},
  {{11.4f,-8.73f},{1.8f,0.27f},0,2.62f,{0,0},3},
  {{12.3f,8.73f},{2.7f,0.27f},0,2.62f,{0,0},3},
  {{19.845f,8.73f},{0.555f,0.27f},0,2.62f,{0,0},3},
  {{20.7f,0},{0.3f,9},3,6.05f,{0,0},0},
  {{9.3f,-6.075f},{0.3f,2.925f},3,6.05f,{0,0},0},
  {{9.3f,6.075f},{0.3f,2.925f},3,6.05f,{0,0},0},
  {{11.4f,-8.73f},{1.8f,0.27f},3,6.05f,{0,0},3},
  {{12.3f,8.73f},{2.7f,0.27f},3,6.05f,{0,0},3},
  {{19.845f,8.73f},{0.555f,0.27f},3,6.05f,{0,0},3},
  {{9.3f,0},{0.3f,3.15f},0,1.02f,{0,0},16},
  {{9.3f,0},{0.3f,3.15f},2.25f,2.62f,{0,0},3},
  {{18.75f,-8.73f},{1.65f,0.27f},3,6.05f,{0,0},3},
  {{17.145f,8.73f},{2.145f,0.27f},5.4f,6.05f,{0,0},6},
  {{17.145f,13.5f},{2.025f,4.5f},0,1.5f,{0,-0.333333f},5},
  {{15.15f,-13.5f},{1.905f,4.5f},0,1.5f,{0,0.333333f},7},
  {{20.7f,-0.075f},{0.3f,2.055f},2.25f,2.62f,{0,0},3},
  {{-29.625f,-16.4625f},{3.375f,8.2875f},0,5.42f,{0,0},0},
  {{-25.8375f,-10.4625f},{0.4125f,2.2875f},0,3.68f,{0,0},16},
  {{-17.775f,-15.6975f},{3.525f,2.6325f},0,5.6f,{0,0},0},
  {{-18.615f,-5.6775f},{3.015f,2.7225f},0,5.82f,{0,0},0},
  {{-22.845f,-4.6575f},{1.215f,1.7025f},0,2.75f,{0,0},3},
  {{-20.385f,-9.525f},{1.075f,0.75f},0,1.27f,{0,0},19},
  {{-31.5f,-2.7225f},{1.5f,5.4525f},0,4.82f,{0,0},0},
  {{-29.115f,4.5f},{3.885f,1.77f},0,5.98f,{0,0},0},
  {{-17.355f,0.2625f},{1.755f,3.2175f},0,3.6f,{0,0},16},
  {{-28.08f,1.665f},{1.21f,0.71f},0,1.3f,{0,0},10},
  {{-16.4025f,8.1075f},{2.4975f,2.8125f},0,6.28f,{0,0},0},
  {{-20.535f,7.125f},{1.09f,1.1f},0,1.16f,{0,0},13},
  {{-27.63f,7.785f},{1.39f,0.975f},0,1.27f,{0,0},19},
  {{-21,16.23f},{1.7f,1.7f},0,1.12f,{0,0},18},
  {{-28.605f,16.4625f},{1.455f,3.7875f},0,3.36f,{0,0},16},
  {{-25.785f,18.465f},{0.905f,1.06f},0,1.28f,{0,0},10},
  {{-15.06f,14.82f},{0.925f,1},0,1.24f,{0,0},10},
  {{-11.5725f,12.9825f},{0.5775f,2.0325f},0,3.56f,{0,0},16},
  {{-11.5725f,17.79f},{0.5775f,2.775f},2.91f,3.56f,{0,0},17},
  {{-8.745f,22.0725f},{3.405f,1.5075f},0,6.18f,{0,0},0},
  {{-25.86f,24.03f},{4.515f,1.845f},0,6.54f,{0,0},0},
  {{-18.8625f,24.03f},{2.4825f,0.885f},3.28f,4.87f,{0,0},17},
  {{-15.54f,23.88f},{0.84f,1.77f},0,4.87f,{0,0},16},
  {{-1.8375f,16.155f},{3.7425f,2.745f},0,5.71f,{0,0},0},
  {{-7.23f,17.13f},{1.1f,0.95f},0,1.26f,{0,0},10},
  {{9.045f,16.4025f},{1.005f,3.2475f},0,3.8f,{0,0},16},
  {{11.8125f,16.3425f},{1.7625f,0.7875f},3.04f,3.8f,{0,0},17},
  {{14.145f,16.4625f},{0.57f,1.6125f},0,3.8f,{0,0},11},
  {{29.7f,-7.2975f},{3.3f,5.3025f},0,6.42f,{0,0},0},
  {{30.6075f,2.3925f},{2.3925f,4.3875f},0,5.86f,{0,0},0},
  {{26.895f,4.335f},{1.32f,2.445f},0,4.85f,{0,0},0},
  {{23.2875f,3.78f},{2.2875f,0.75f},1.36f,2.94f,{0,0},14},
  {{23.55f,-9},{1.39f,1.3f},0,1.3f,{0,0},13},
  {{21.96f,15.1725f},{0.96f,3.8775f},0,5.53f,{0,0},0},
  {{27.825f,14.145f},{1.95f,0.79f},0,1.28f,{0,0},13},
  {{23.7f,10.77f},{0.75f,0.75f},0,3.61f,{0,0},11},
  {{30.735f,10.77f},{0.75f,0.75f},0,3.61f,{0,0},11},
  {{27.2175f,10.77f},{4.2675f,0.75f},3.61f,4.08f,{0,0},12},
  {{28.995f,20.5125f},{4.005f,0.7875f},0,2.87f,{0,0},16},
  {{-22.35f,-18.315f},{0.97f,1.11f},0,1.27f,{0,0},10},
  {{-28.35f,-3.78f},{1.37f,0.97f},0,1.25f,{0,0},19},
  {{-21.81f,2.49f},{1.13f,0.88f},0,1.23f,{0,0},13},
  {{-25.665f,13.095f},{1.08f,0.94f},0,1.25f,{0,0},10},
  {{-18.495f,20.76f},{1.27f,0.92f},0,2.38f,{0,0},6},
  {{-8.52f,2.205f},{1.03f,0.86f},0,1.26f,{0,0},10},
  {{-3.72f,-15.165f},{0.91f,1.11f},0,1.28f,{0,0},13},
  {{3.72f,6.81f},{1.05f,0.91f},0,1.27f,{0,0},10},
  {{11.34f,-2.925f},{1.13f,0.82f},0,1.28f,{0,0},1},
  {{19.365f,2.43f},{0.94f,0.94f},3,4.24f,{0,0},1},
  {{29.85f,-17.985f},{1.18f,0.98f},0,1.25f,{0,0},19},
  {{29.445f,8.355f},{1.08f,0.89f},0,1.28f,{0,0},13},
  {{0.4125f,-25.7025f},{8.4375f,1.1775f},0,3.74f,{0,0},16},
  {{0.855f,26.3925f},{8.655f,1.1475f},0,3.88f,{0,0},16},
  {{16.44f,-27.6525f},{1.17f,2.7225f},0,3.61f,{0,0},16},
  {{-13.515f,28.0275f},{1.11f,2.0325f},0,3.53f,{0,0},16},
  {{29.6625f,-28.8225f},{3.3375f,7.1775f},0,5.55f,{0,0},0},
  {{-28.89f,32.43f},{4.11f,3.57f},0,5.85f,{0,0},0},
  {{27.0075f,30.9975f},{5.9925f,5.0025f},0,6.8f,{0,0},0},
  {{-19.68f,-27.315f},{1.27f,0.83f},0,1.26f,{0,0},19},
  {{16.065f,27.045f},{1.17f,1.06f},0,1.3f,{0,0},10},
  {{-9.555f,-15.2625f},{4.695f,2.2875f},6.14f,6.9635f,{0,0.36f},20},
  {{-9.555f,-10.6875f},{4.695f,2.2875f},6.14f,6.9635f,{0,-0.36f},20},
  {{5.8575f,-15.3225f},{1.6575f,3.7575f},5.74f,6.3367f,{0.36f,0},20},
  {{9.1725f,-15.3225f},{1.6575f,3.7575f},5.74f,6.3367f,{-0.36f,0},20},
  {{-14.418750000000001f,-2.85f},{1.18125f,5.55f},7.03f,7.45525f,{0.36f,0},20},
  {{-12.05625f,-2.85f},{1.18125f,5.55f},7.03f,7.45525f,{-0.36f,0},20},
  {{-8.506056f,6.555f},{0.256056f,1.74f},3.27193f,3.28f,{0,0},21},
  {{-9.008328f,6.555f},{0.246216f,1.74f},3.239959f,3.28f,{0,0},21},
  {{-9.481458f,6.555f},{0.226914f,1.74f},3.177247f,3.28f,{0,0},21},
  {{-9.907264f,6.555f},{0.198892f,1.74f},3.086202f,3.28f,{0,0},21},
  {{-10.269382f,6.555f},{0.163226f,1.74f},2.970324f,3.28f,{0,0},21},
  {{-10.553896f,6.555f},{0.121288f,1.74f},2.834067f,3.28f,{0,0},21},
  {{-10.749873f,6.555f},{0.074689f,1.74f},2.682665f,3.28f,{0,0},21},
  {{-10.849781f,6.555f},{0.025219f,1.74f},2.521938f,3.28f,{0,0},21},
  {{-7.993944f,6.555f},{0.256056f,1.74f},3.27193f,3.28f,{0,0},21},
  {{-7.491672f,6.555f},{0.246216f,1.74f},3.239959f,3.28f,{0,0},21},
  {{-7.018542f,6.555f},{0.226914f,1.74f},3.177247f,3.28f,{0,0},21},
  {{-6.592736f,6.555f},{0.198892f,1.74f},3.086202f,3.28f,{0,0},21},
  {{-6.230618f,6.555f},{0.163226f,1.74f},2.970324f,3.28f,{0,0},21},
  {{-5.946104f,6.555f},{0.121288f,1.74f},2.834067f,3.28f,{0,0},21},
  {{-5.750127f,6.555f},{0.074689f,1.74f},2.682665f,3.28f,{0,0},21},
  {{-5.650219f,6.555f},{0.025219f,1.74f},2.521938f,3.28f,{0,0},21},
  {{11.8575f,0},{3.1425f,9.285f},6.51f,7.464999f,{0.303898f,0},20},
  {{18.1425f,0},{3.1425f,9.285f},6.51f,7.464999f,{-0.303898f,0},20},
  {{-31.3125f,-16.4625f},{1.6875f,8.2875f},5.42f,6.0275f,{0.36f,0},20},
  {{-27.9375f,-16.4625f},{1.6875f,8.2875f},5.42f,6.0275f,{-0.36f,0},20},
  {{-17.775f,-17.013749999999998f},{3.525f,1.31625f},5.6f,6.07385f,{0,0.36f},20},
  {{-17.775f,-14.38125f},{3.525f,1.31625f},5.6f,6.07385f,{0,-0.36f},20},
  {{-18.615f,-7.03875f},{3.015f,1.36125f},5.82f,6.31005f,{0,0.36f},20},
  {{-18.615f,-4.31625f},{3.015f,1.36125f},5.82f,6.31005f,{0,-0.36f},20},
  {{-29.115f,3.615f},{3.885f,0.885f},5.98f,6.2986f,{0,0.36f},20},
  {{-29.115f,5.385f},{3.885f,0.885f},5.98f,6.2986f,{0,-0.36f},20},
  {{-17.65125f,8.1075f},{1.24875f,2.8125f},6.28f,6.72955f,{0.36f,0},20},
  {{-15.15375f,8.1075f},{1.24875f,2.8125f},6.28f,6.72955f,{-0.36f,0},20},
  {{-11.5725f,17.519312f},{0.5775f,0.270688f},2.904236f,2.91f,{0,0},21},
  {{-11.5725f,16.988339f},{0.5775f,0.260285f},2.881399f,2.91f,{0,0},21},
  {{-11.5725f,16.488173f},{0.5775f,0.23988f},2.836605f,2.91f,{0,0},21},
  {{-11.5725f,16.038036f},{0.5775f,0.210257f},2.771573f,2.91f,{0,0},21},
  {{-11.5725f,15.655225f},{0.5775f,0.172553f},2.688803f,2.91f,{0,0},21},
  {{-11.5725f,15.354453f},{0.5775f,0.128219f},2.591476f,2.91f,{0,0},21},
  {{-11.5725f,15.147278f},{0.5775f,0.078957f},2.483332f,2.91f,{0,0},21},
  {{-11.5725f,15.04166f},{0.5775f,0.02666f},2.368527f,2.91f,{0,0},21},
  {{-11.5725f,18.060688f},{0.5775f,0.270688f},2.904236f,2.91f,{0,0},21},
  {{-11.5725f,18.591661f},{0.5775f,0.260285f},2.881399f,2.91f,{0,0},21},
  {{-11.5725f,19.091827f},{0.5775f,0.23988f},2.836605f,2.91f,{0,0},21},
  {{-11.5725f,19.541964f},{0.5775f,0.210257f},2.771573f,2.91f,{0,0},21},
  {{-11.5725f,19.924775f},{0.5775f,0.172553f},2.688803f,2.91f,{0,0},21},
  {{-11.5725f,20.225547f},{0.5775f,0.128219f},2.591476f,2.91f,{0,0},21},
  {{-11.5725f,20.432722f},{0.5775f,0.078957f},2.483332f,2.91f,{0,0},21},
  {{-11.5725f,20.53834f},{0.5775f,0.02666f},2.368527f,2.91f,{0,0},21},
  {{-25.86f,23.1075f},{4.515f,0.9225f},6.54f,6.8721f,{0,0.36f},20},
  {{-25.86f,24.9525f},{4.515f,0.9225f},6.54f,6.8721f,{0,-0.36f},20},
  {{-19.104656f,24.03f},{0.242156f,0.885f},3.27193f,3.28f,{0,0},21},
  {{-19.579662f,24.03f},{0.23285f,0.885f},3.239959f,3.28f,{0,0},21},
  {{-20.027107f,24.03f},{0.214596f,0.885f},3.177247f,3.28f,{0,0},21},
  {{-20.429798f,24.03f},{0.188095f,0.885f},3.086202f,3.28f,{0,0},21},
  {{-20.772258f,24.03f},{0.154365f,0.885f},2.970324f,3.28f,{0,0},21},
  {{-21.041327f,24.03f},{0.114704f,0.885f},2.834067f,3.28f,{0,0},21},
  {{-21.226665f,24.03f},{0.070634f,0.885f},2.682665f,3.28f,{0,0},21},
  {{-21.32115f,24.03f},{0.02385f,0.885f},2.521938f,3.28f,{0,0},21},
  {{-18.620344f,24.03f},{0.242156f,0.885f},3.27193f,3.28f,{0,0},21},
  {{-18.145338f,24.03f},{0.23285f,0.885f},3.239959f,3.28f,{0,0},21},
  {{-17.697893f,24.03f},{0.214596f,0.885f},3.177247f,3.28f,{0,0},21},
  {{-17.295202f,24.03f},{0.188095f,0.885f},3.086202f,3.28f,{0,0},21},
  {{-16.952742f,24.03f},{0.154365f,0.885f},2.970324f,3.28f,{0,0},21},
  {{-16.683673f,24.03f},{0.114704f,0.885f},2.834067f,3.28f,{0,0},21},
  {{-16.498335f,24.03f},{0.070634f,0.885f},2.682665f,3.28f,{0,0},21},
  {{-16.40385f,24.03f},{0.02385f,0.885f},2.521938f,3.28f,{0,0},21},
  {{-1.8375f,14.7825f},{3.7425f,1.3725f},5.71f,6.2041f,{0,0.36f},20},
  {{-1.8375f,17.5275f},{3.7425f,1.3725f},5.71f,6.2041f,{0,-0.36f},20},
  {{11.640577f,16.3425f},{0.171923f,0.7875f},3.032987f,3.04f,{0,0},21},
  {{11.303337f,16.3425f},{0.165316f,0.7875f},3.005203f,3.04f,{0,0},21},
  {{10.985664f,16.3425f},{0.152356f,0.7875f},2.950702f,3.04f,{0,0},21},
  {{10.699766f,16.3425f},{0.133542f,0.7875f},2.87158f,3.04f,{0,0},21},
  {{10.45663f,16.3425f},{0.109595f,0.7875f},2.770877f,3.04f,{0,0},21},
  {{10.265599f,16.3425f},{0.081436f,0.7875f},2.652463f,3.04f,{0,0},21},
  {{10.134014f,16.3425f},{0.050148f,0.7875f},2.520887f,3.04f,{0,0},21},
  {{10.066933f,16.3425f},{0.016933f,0.7875f},2.381208f,3.04f,{0,0},21},
  {{11.984423f,16.3425f},{0.171923f,0.7875f},3.032987f,3.04f,{0,0},21},
  {{12.321663f,16.3425f},{0.165316f,0.7875f},3.005203f,3.04f,{0,0},21},
  {{12.639336f,16.3425f},{0.152356f,0.7875f},2.950702f,3.04f,{0,0},21},
  {{12.925234f,16.3425f},{0.133542f,0.7875f},2.87158f,3.04f,{0,0},21},
  {{13.16837f,16.3425f},{0.109595f,0.7875f},2.770877f,3.04f,{0,0},21},
  {{13.359401f,16.3425f},{0.081436f,0.7875f},2.652463f,3.04f,{0,0},21},
  {{13.490986f,16.3425f},{0.050148f,0.7875f},2.520887f,3.04f,{0,0},21},
  {{13.558067f,16.3425f},{0.016933f,0.7875f},2.381208f,3.04f,{0,0},21},
  {{28.05f,-7.2975f},{1.65f,5.3025f},6.42f,7.014f,{0.36f,0},20},
  {{31.349999999999998f,-7.2975f},{1.65f,5.3025f},6.42f,7.014f,{-0.36f,0},20},
  {{29.411250000000003f,2.3925f},{1.19625f,4.3875f},5.86f,6.29065f,{0.36f,0},20},
  {{31.80375f,2.3925f},{1.19625f,4.3875f},5.86f,6.29065f,{-0.36f,0},20},
  {{27.993750000000002f,-28.8225f},{1.66875f,7.1775f},5.55f,6.15075f,{0.36f,0},20},
  {{31.33125f,-28.8225f},{1.66875f,7.1775f},5.55f,6.15075f,{-0.36f,0},20},
  {{-28.89f,30.645f},{4.11f,1.785f},5.85f,6.4926f,{0,0.36f},20},
  {{-28.89f,34.214999999999996f},{4.11f,1.785f},5.85f,6.4926f,{0,-0.36f},20},
  {{27.0075f,28.49625f},{5.9925f,2.50125f},6.8f,7.70045f,{0,0.36f},20},
  {{27.0075f,33.49875f},{5.9925f,2.50125f},6.8f,7.70045f,{0,-0.36f},20}
}};
inline constexpr std::array<Vec,8> kStartsPv3{{{-5.85f,-31.5f},{-1.95f,-32.1f},{1.95f,-32.1f},{5.85f,-31.5f},{-18,-30},{22.5f,-30},{-10.875f,-21.825f},{3,-22.245f}}};
inline constexpr std::array<Court,4> kCourts{{
  {60,72,2,kSolidsPv0,kStartsPv0},
  {34.5f,36,1.5f,kSolidsPv1,kStartsPv1},
  {54,66,2,kSolidsPv2,kStartsPv2},
  {33,36,1.5f,kSolidsPv3,kStartsPv3}
}};
}  // namespace ac::remix
