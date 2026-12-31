// Generated from content/remix.json by node tools/v3/content.mjs.
#pragma once
#include "remix/geometry.hpp"
#include <array>
#include <cstdint>
namespace ac::remix {
inline constexpr std::uint32_t kContent = 0x613cca3au;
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
struct Court { float width,depth; std::span<const Volume> solids; std::span<const Vec> starts;
  Arena arena() const {return {width,{},{},kTravelStep,solids,depth};}
};
inline constexpr std::array<Volume,170> kSolidsPv0{{
  {{-8.525f,-9.125f},{3.375f,3.675f},0,6.7f,{0,0},22},
  {{-4.385f,-10.95f},{0.765f,1.85f},0,2.85f,{0,0},16},
  {{-2.15f,-8},{1.35f,0.84f},0,1.3f,{0,0},1},
  {{-4.32f,-8},{0.82f,0.84f},0,2.58f,{0,0},1},
  {{-7.775f,0.45f},{4.125f,2.5f},0,6.25f,{0,0},0},
  {{-3.035f,3.35f},{0.615f,0.9f},0,5.4f,{0,0},16},
  {{3.21f,3.35f},{0.79f,0.9f},0,5.4f,{0,0},16},
  {{0,3.35f},{2.42f,0.65f},3.05f,5.4f,{0,0},17},
  {{-1.79f,3.09f},{0.63f,0.19f},0,3.05f,{0,0},2},
  {{1.79f,3.61f},{0.63f,0.19f},0,3.05f,{0,0},2},
  {{0,7.42f},{2.85f,0.52f},0,3.55f,{0,0},3},
  {{3.95f,8.9f},{0.75f,0.9f},0,1.23f,{0,0},1},
  {{-11.25f,-3.75f},{0.6f,1.7f},1.36f,3.35f,{0,0},14},
  {{-21.15f,-4.05f},{1.85f,10.55f},0,7.35f,{0,0},0},
  {{-15.6f,-1.825f},{3.7f,7.275f},3.25f,4.15f,{0,0},4},
  {{-17.525f,-10.325f},{1.775f,1.225f},0,5.8f,{0,0},16},
  {{-13.825f,-9.675f},{1.925f,0.575f},3.25f,5.8f,{0,0},17},
  {{-13.4f,4.2f},{1.5f,1.25f},0,3.25f,{0,0},3},
  {{-17.1f,5.975f},{2.2f,0.525f},3.1f,5.15f,{0,0},17},
  {{-12.4f,5.975f},{2.5f,0.525f},0,5.15f,{0,0},16},
  {{-18.5f,-2.75f},{0.8f,1.05f},0,2.55f,{0,0},1},
  {{-13,-0.6f},{1.1f,0.825f},0,1.25f,{0,0},1},
  {{-9.25f,9.075f},{0.65f,2.575f},0,4.05f,{0,0},3},
  {{-6.525f,9.96f},{2.075f,0.56f},2.9f,4.15f,{0,0},17},
  {{-3.865f,10.635f},{0.585f,1.285f},0,4.15f,{0,0},16},
  {{-12,9.15f},{1.2f,0.95f},0,1.3f,{0,0},1},
  {{-12.38f,9.15f},{0.82f,0.95f},1.3f,2.55f,{0,0},1},
  {{-17.55f,12.9f},{1.8f,0.825f},0,1.24f,{0,0},1},
  {{-19.9f,9.6f},{0.875f,1.05f},0,2.42f,{0,0},6},
  {{-13.05f,16.15f},{2.45f,1.45f},0,5.55f,{0,0},22},
  {{-20.025f,15.95f},{1.175f,0.55f},0,2.6f,{0,0},3},
  {{5.7f,-8},{1.7f,3.5f},0,1.5f,{0,0.42857143f},7},
  {{5.7f,2.05f},{1.7f,6.55f},2.63f,3,{0,0},4},
  {{5.7f,-3.2f},{1.7f,1.3f},0,2.63f,{0,0},16},
  {{5.7f,3.15f},{1.7f,1.55f},0,2.63f,{0,0},3},
  {{4.145f,-1.525f},{0.145f,2.375f},3,4.02f,{0,0},8},
  {{4.145f,5.88f},{0.145f,1.18f},3,4.12f,{0,0},8},
  {{10.9f,6.65f},{3.5f,1.95f},2.63f,3,{0,0},4},
  {{10.1f,8.455f},{1.4f,0.145f},3,4.08f,{0,0},8},
  {{11.3f,-6.025f},{3.9f,4.125f},0,7.55f,{0,0},0},
  {{11.3f,3.15f},{3.9f,1.55f},0,6.53f,{0,0},0},
  {{11.3f,-0.15f},{3.9f,1.75f},3.1f,5.9f,{0,0},4},
  {{8.5f,6.11f},{0.55f,0.55f},0,2.63f,{0,0},11},
  {{6.54f,3.2f},{0.81f,0.9f},3,4.28f,{0,0},1},
  {{11.675f,-13.9f},{4.025f,1.5f},0,6.33f,{0,0},22},
  {{21.675f,-13.9f},{1.325f,1.5f},0,5.15f,{0,0},16},
  {{18.025f,-13.89f},{2.325f,0.71f},3.18f,5.15f,{0,0},17},
  {{16.315f,-14.09f},{0.615f,0.21f},0,3.18f,{0,0},2},
  {{20,-13.59f},{0.35f,0.21f},0,3.18f,{0,0},2},
  {{21.78f,-5.3f},{1.05f,2.27f},0,1.63f,{0,0},9},
  {{16.19f,-8.46f},{0.94f,1.125f},0,1.3f,{0,0},1},
  {{14.35f,12.1f},{4.75f,3.5f},0,3,{0,0},16},
  {{17.6f,5.6f},{1.5f,3},0,1.5f,{0,0.5f},5},
  {{6.6f,12.25f},{3,1.6f},0,1.5f,{0.5f,0},5},
  {{9.8f,9.575f},{0.2f,0.975f},3,4.1f,{0,0},8},
  {{15.335f,8.775f},{0.685f,0.175f},3,4.1f,{0,0},8},
  {{11.61f,10.51f},{0.975f,1.275f},3,4.24f,{0,0},1},
  {{17.02f,13.82f},{1.175f,0.92f},3,4.3f,{0,0},1},
  {{17.29f,13.82f},{0.865f,0.92f},4.3f,5.55f,{0,0},1},
  {{20.975f,14.125f},{1.875f,2.125f},0,7.7f,{0,0},0},
  {{20.28f,6.91f},{0.975f,1.3f},0,1.2f,{0,0},1},
  {{11.9f,18.6f},{1.8f,3},0,1.5f,{0,-0.5f},7},
  {{0,-25.92f},{8.4f,1.22f},0,6.95f,{0,0},0},
  {{0,25.65f},{8.6f,1.25f},0,5.53f,{0,0},0},
  {{-0.27f,-17.175f},{4.71f,0.675f},0,3.86f,{0,0},3},
  {{0,17.16f},{5,0.71f},0,3.6f,{0,0},16},
  {{-13.6f,-22.55f},{3.25f,2.65f},0,5.74f,{0,0},0},
  {{12.95f,-22.525f},{2.75f,2.825f},0,6.41f,{0,0},0},
  {{-13.49f,22.13f},{3.01f,2.39f},0,6.38f,{0,0},0},
  {{18.75f,23.5f},{3.25f,2.74f},0,5.71f,{0,0},0},
  {{-6.92f,-23.45f},{1.375f,1.235f},0,1.3f,{0,0},1},
  {{5.7f,22.98f},{1.775f,0.8f},0,1.27f,{0,0},1},
  {{-18.98f,-21.55f},{1.2f,1.1f},0,2.6f,{0,0},6},
  {{23.25f,17.55f},{1.2f,0.875f},0,2.6f,{0,0},1},
  {{-26.5f,-18.91f},{3.5f,10.09f},0,7.2f,{0,0},0},
  {{-24.625f,-2.96f},{1.625f,5.86f},0,5.61f,{0,0},0},
  {{-28.125f,-2.96f},{1.875f,5.86f},0,5.73f,{0,0},0},
  {{-26.5f,4.7f},{3.5f,1.8f},0,6.5f,{0,0},0},
  {{-27.725f,11.05f},{2.275f,4.55f},0,7.5f,{0,0},0},
  {{-22.275f,15.95f},{1.075f,0.55f},0,3.6f,{0,0},2},
  {{-25.36f,26.16f},{4.64f,5.16f},0,7.65f,{0,0},0},
  {{26,-25.26f},{4,5.54f},0,4.9f,{0,0},0},
  {{26.5f,-10.625f},{3.5f,4.775f},0,6.38f,{0,0},0},
  {{26.8f,-2.825f},{3.2f,3.025f},0,4.75f,{0,0},0},
  {{28,5.45f},{2,5.25f},0,5.9f,{0,0},0},
  {{24.425f,9.675f},{1.575f,3.275f},0,5.39f,{0,0},0},
  {{27.7f,24.37f},{2.3f,6.77f},0,7,{0,0},0},
  {{-19.95f,18.8f},{1.35f,0.9f},0,1.3f,{0,0},1},
  {{19.35f,-22.4f},{1.05f,2.27f},0,1.63f,{0,0},9},
  {{23.95f,2.75f},{0.92f,1.4f},0,2.6f,{0,0},6},
  {{-0.236059f,3.35f},{0.236059f,0.65f},3.042891f,3.05f,{0,0},21},
  {{-0.699106f,3.35f},{0.226988f,0.65f},3.014726f,3.05f,{0,0},21},
  {{-1.135287f,3.35f},{0.209193f,0.65f},2.959479f,3.05f,{0,0},21},
  {{-1.527839f,3.35f},{0.183359f,0.65f},2.879273f,3.05f,{0,0},21},
  {{-1.861677f,3.35f},{0.150479f,0.65f},2.77719f,3.05f,{0,0},21},
  {{-2.123972f,3.35f},{0.111816f,0.65f},2.657154f,3.05f,{0,0},21},
  {{-2.304644f,3.35f},{0.068856f,0.65f},2.523776f,3.05f,{0,0},21},
  {{-2.39675f,3.35f},{0.02325f,0.65f},2.382183f,3.05f,{0,0},21},
  {{0.236059f,3.35f},{0.236059f,0.65f},3.042891f,3.05f,{0,0},21},
  {{0.699106f,3.35f},{0.226988f,0.65f},3.014726f,3.05f,{0,0},21},
  {{1.135287f,3.35f},{0.209193f,0.65f},2.959479f,3.05f,{0,0},21},
  {{1.527839f,3.35f},{0.183359f,0.65f},2.879273f,3.05f,{0,0},21},
  {{1.861677f,3.35f},{0.150479f,0.65f},2.77719f,3.05f,{0,0},21},
  {{2.123972f,3.35f},{0.111816f,0.65f},2.657154f,3.05f,{0,0},21},
  {{2.304644f,3.35f},{0.068856f,0.65f},2.523776f,3.05f,{0,0},21},
  {{2.39675f,3.35f},{0.02325f,0.65f},2.382183f,3.05f,{0,0},21},
  {{-14.012774f,-9.675f},{0.187774f,0.575f},3.24193f,3.25f,{0,0},21},
  {{-14.381107f,-9.675f},{0.180558f,0.575f},3.209959f,3.25f,{0,0},21},
  {{-14.728069f,-9.675f},{0.166404f,0.575f},3.147247f,3.25f,{0,0},21},
  {{-15.040327f,-9.675f},{0.145854f,0.575f},3.056202f,3.25f,{0,0},21},
  {{-15.30588f,-9.675f},{0.119699f,0.575f},2.940324f,3.25f,{0,0},21},
  {{-15.514524f,-9.675f},{0.088945f,0.575f},2.804067f,3.25f,{0,0},21},
  {{-15.65824f,-9.675f},{0.054772f,0.575f},2.652665f,3.25f,{0,0},21},
  {{-15.731506f,-9.675f},{0.018494f,0.575f},2.491938f,3.25f,{0,0},21},
  {{-13.637226f,-9.675f},{0.187774f,0.575f},3.24193f,3.25f,{0,0},21},
  {{-13.268893f,-9.675f},{0.180558f,0.575f},3.209959f,3.25f,{0,0},21},
  {{-12.921931f,-9.675f},{0.166404f,0.575f},3.147247f,3.25f,{0,0},21},
  {{-12.609673f,-9.675f},{0.145854f,0.575f},3.056202f,3.25f,{0,0},21},
  {{-12.34412f,-9.675f},{0.119699f,0.575f},2.940324f,3.25f,{0,0},21},
  {{-12.135476f,-9.675f},{0.088945f,0.575f},2.804067f,3.25f,{0,0},21},
  {{-11.99176f,-9.675f},{0.054772f,0.575f},2.652665f,3.25f,{0,0},21},
  {{-11.918494f,-9.675f},{0.018494f,0.575f},2.491938f,3.25f,{0,0},21},
  {{-17.314599f,5.975f},{0.214599f,0.525f},3.09241f,3.1f,{0,0},21},
  {{-17.735551f,5.975f},{0.206352f,0.525f},3.062343f,3.1f,{0,0},21},
  {{-18.132079f,5.975f},{0.190175f,0.525f},3.003363f,3.1f,{0,0},21},
  {{-18.488945f,5.975f},{0.16669f,0.525f},2.917738f,3.1f,{0,0},21},
  {{-18.792434f,5.975f},{0.136799f,0.525f},2.808757f,3.1f,{0,0},21},
  {{-19.030884f,5.975f},{0.101651f,0.525f},2.68061f,3.1f,{0,0},21},
  {{-19.195131f,5.975f},{0.062596f,0.525f},2.538221f,3.1f,{0,0},21},
  {{-19.278864f,5.975f},{0.021136f,0.525f},2.387061f,3.1f,{0,0},21},
  {{-16.885401f,5.975f},{0.214599f,0.525f},3.09241f,3.1f,{0,0},21},
  {{-16.464449f,5.975f},{0.206352f,0.525f},3.062343f,3.1f,{0,0},21},
  {{-16.067921f,5.975f},{0.190175f,0.525f},3.003363f,3.1f,{0,0},21},
  {{-15.711055f,5.975f},{0.16669f,0.525f},2.917738f,3.1f,{0,0},21},
  {{-15.407566f,5.975f},{0.136799f,0.525f},2.808757f,3.1f,{0,0},21},
  {{-15.169116f,5.975f},{0.101651f,0.525f},2.68061f,3.1f,{0,0},21},
  {{-15.004869f,5.975f},{0.062596f,0.525f},2.538221f,3.1f,{0,0},21},
  {{-14.921136f,5.975f},{0.021136f,0.525f},2.387061f,3.1f,{0,0},21},
  {{-6.727406f,9.96f},{0.202406f,0.56f},2.894332f,2.9f,{0,0},21},
  {{-7.12444f,9.96f},{0.194628f,0.56f},2.871876f,2.9f,{0,0},21},
  {{-7.498438f,9.96f},{0.17937f,0.56f},2.827828f,2.9f,{0,0},21},
  {{-7.835027f,9.96f},{0.157219f,0.56f},2.76388f,2.9f,{0,0},21},
  {{-8.121273f,9.96f},{0.129026f,0.56f},2.68249f,2.9f,{0,0},21},
  {{-8.346175f,9.96f},{0.095875f,0.56f},2.586785f,2.9f,{0,0},21},
  {{-8.50109f,9.96f},{0.05904f,0.56f},2.480443f,2.9f,{0,0},21},
  {{-8.580065f,9.96f},{0.019935f,0.56f},2.367552f,2.9f,{0,0},21},
  {{-6.322594f,9.96f},{0.202406f,0.56f},2.894332f,2.9f,{0,0},21},
  {{-5.92556f,9.96f},{0.194628f,0.56f},2.871876f,2.9f,{0,0},21},
  {{-5.551562f,9.96f},{0.17937f,0.56f},2.827828f,2.9f,{0,0},21},
  {{-5.214973f,9.96f},{0.157219f,0.56f},2.76388f,2.9f,{0,0},21},
  {{-4.928727f,9.96f},{0.129026f,0.56f},2.68249f,2.9f,{0,0},21},
  {{-4.703825f,9.96f},{0.095875f,0.56f},2.586785f,2.9f,{0,0},21},
  {{-4.54891f,9.96f},{0.05904f,0.56f},2.480443f,2.9f,{0,0},21},
  {{-4.469935f,9.96f},{0.019935f,0.56f},2.367552f,2.9f,{0,0},21},
  {{17.798208f,-13.89f},{0.226792f,0.71f},3.17193f,3.18f,{0,0},21},
  {{17.353338f,-13.89f},{0.218077f,0.71f},3.139959f,3.18f,{0,0},21},
  {{16.93428f,-13.89f},{0.200981f,0.71f},3.077247f,3.18f,{0,0},21},
  {{16.557138f,-13.89f},{0.176161f,0.71f},2.986202f,3.18f,{0,0},21},
  {{16.236405f,-13.89f},{0.144572f,0.71f},2.870324f,3.18f,{0,0},21},
  {{15.984407f,-13.89f},{0.107427f,0.71f},2.734067f,3.18f,{0,0},21},
  {{15.810827f,-13.89f},{0.066153f,0.71f},2.582665f,3.18f,{0,0},21},
  {{15.722337f,-13.89f},{0.022337f,0.71f},2.421938f,3.18f,{0,0},21},
  {{18.251792f,-13.89f},{0.226792f,0.71f},3.17193f,3.18f,{0,0},21},
  {{18.696662f,-13.89f},{0.218077f,0.71f},3.139959f,3.18f,{0,0},21},
  {{19.11572f,-13.89f},{0.200981f,0.71f},3.077247f,3.18f,{0,0},21},
  {{19.492862f,-13.89f},{0.176161f,0.71f},2.986202f,3.18f,{0,0},21},
  {{19.813595f,-13.89f},{0.144572f,0.71f},2.870324f,3.18f,{0,0},21},
  {{20.065593f,-13.89f},{0.107427f,0.71f},2.734067f,3.18f,{0,0},21},
  {{20.239173f,-13.89f},{0.066153f,0.71f},2.582665f,3.18f,{0,0},21},
  {{20.327663f,-13.89f},{0.022337f,0.71f},2.421938f,3.18f,{0,0},21}
}};
inline constexpr std::array<Vec,8> kStartsPv0{{{-3.9f,-31.5f},{-1.3f,-31.9f},{1.3f,-31.9f},{3.9f,-31.5f},{-12,-30},{14.5f,-31},{-6.8f,-20},{7.5f,-19}}};
inline constexpr std::array<Volume,148> kSolidsPv1{{
  {{-8.525f,-9.125f},{3.375f,3.675f},0,6.7f,{0,0},22},
  {{-4.385f,-10.95f},{0.765f,1.85f},0,2.85f,{0,0},16},
  {{-2.15f,-8},{1.35f,0.84f},0,1.3f,{0,0},1},
  {{-4.32f,-8},{0.82f,0.84f},0,2.58f,{0,0},1},
  {{-7.775f,0.45f},{4.125f,2.5f},0,6.25f,{0,0},0},
  {{-3.035f,3.35f},{0.615f,0.9f},0,5.4f,{0,0},16},
  {{3.21f,3.35f},{0.79f,0.9f},0,5.4f,{0,0},16},
  {{0,3.35f},{2.42f,0.65f},3.05f,5.4f,{0,0},17},
  {{-1.79f,3.09f},{0.63f,0.19f},0,3.05f,{0,0},2},
  {{1.79f,3.61f},{0.63f,0.19f},0,3.05f,{0,0},2},
  {{0,7.42f},{2.85f,0.52f},0,3.55f,{0,0},3},
  {{3.95f,8.9f},{0.75f,0.9f},0,1.23f,{0,0},1},
  {{-11.25f,-3.75f},{0.6f,1.7f},1.36f,3.35f,{0,0},14},
  {{-21.15f,-4.05f},{1.85f,10.55f},0,7.35f,{0,0},0},
  {{-15.6f,-1.825f},{3.7f,7.275f},3.25f,4.15f,{0,0},4},
  {{-17.525f,-10.325f},{1.775f,1.225f},0,5.8f,{0,0},16},
  {{-13.825f,-9.675f},{1.925f,0.575f},3.25f,5.8f,{0,0},17},
  {{-13.4f,4.2f},{1.5f,1.25f},0,3.25f,{0,0},3},
  {{-17.1f,5.975f},{2.2f,0.525f},3.1f,5.15f,{0,0},17},
  {{-12.4f,5.975f},{2.5f,0.525f},0,5.15f,{0,0},16},
  {{-18.5f,-2.75f},{0.8f,1.05f},0,2.55f,{0,0},1},
  {{-13,-0.6f},{1.1f,0.825f},0,1.25f,{0,0},1},
  {{-9.25f,9.075f},{0.65f,2.575f},0,4.05f,{0,0},3},
  {{-6.525f,9.96f},{2.075f,0.56f},2.9f,4.15f,{0,0},17},
  {{-3.865f,10.635f},{0.585f,1.285f},0,4.15f,{0,0},16},
  {{-12,9.15f},{1.2f,0.95f},0,1.3f,{0,0},1},
  {{-12.38f,9.15f},{0.82f,0.95f},1.3f,2.55f,{0,0},1},
  {{-17.55f,12.9f},{1.8f,0.825f},0,1.24f,{0,0},1},
  {{-19.9f,9.6f},{0.875f,1.05f},0,2.42f,{0,0},6},
  {{-13.05f,16.15f},{2.45f,1.45f},0,5.55f,{0,0},22},
  {{-20.025f,15.95f},{1.175f,0.55f},0,2.6f,{0,0},3},
  {{5.7f,-8},{1.7f,3.5f},0,1.5f,{0,0.42857143f},7},
  {{5.7f,2.05f},{1.7f,6.55f},2.63f,3,{0,0},4},
  {{5.7f,-3.2f},{1.7f,1.3f},0,2.63f,{0,0},16},
  {{5.7f,3.15f},{1.7f,1.55f},0,2.63f,{0,0},3},
  {{4.145f,-1.525f},{0.145f,2.375f},3,4.02f,{0,0},8},
  {{4.145f,5.88f},{0.145f,1.18f},3,4.12f,{0,0},8},
  {{10.9f,6.65f},{3.5f,1.95f},2.63f,3,{0,0},4},
  {{10.1f,8.455f},{1.4f,0.145f},3,4.08f,{0,0},8},
  {{11.3f,-6.025f},{3.9f,4.125f},0,7.55f,{0,0},0},
  {{11.3f,3.15f},{3.9f,1.55f},0,6.53f,{0,0},0},
  {{11.3f,-0.15f},{3.9f,1.75f},3.1f,5.9f,{0,0},4},
  {{8.5f,6.11f},{0.55f,0.55f},0,2.63f,{0,0},11},
  {{6.54f,3.2f},{0.81f,0.9f},3,4.28f,{0,0},1},
  {{11.675f,-13.9f},{4.025f,1.5f},0,6.33f,{0,0},22},
  {{21.675f,-13.9f},{1.325f,1.5f},0,5.15f,{0,0},16},
  {{18.025f,-13.89f},{2.325f,0.71f},3.18f,5.15f,{0,0},17},
  {{16.315f,-14.09f},{0.615f,0.21f},0,3.18f,{0,0},2},
  {{20,-13.59f},{0.35f,0.21f},0,3.18f,{0,0},2},
  {{21.78f,-5.3f},{1.05f,2.27f},0,1.63f,{0,0},9},
  {{16.19f,-8.46f},{0.94f,1.125f},0,1.3f,{0,0},1},
  {{14.35f,12.1f},{4.75f,3.5f},0,3,{0,0},16},
  {{17.6f,5.6f},{1.5f,3},0,1.5f,{0,0.5f},5},
  {{6.6f,12.25f},{3,1.6f},0,1.5f,{0.5f,0},5},
  {{9.8f,9.575f},{0.2f,0.975f},3,4.1f,{0,0},8},
  {{15.335f,8.775f},{0.685f,0.175f},3,4.1f,{0,0},8},
  {{11.61f,10.51f},{0.975f,1.275f},3,4.24f,{0,0},1},
  {{17.02f,13.82f},{1.175f,0.92f},3,4.3f,{0,0},1},
  {{17.29f,13.82f},{0.865f,0.92f},4.3f,5.55f,{0,0},1},
  {{20.975f,14.125f},{1.875f,2.125f},0,7.7f,{0,0},0},
  {{20.28f,6.91f},{0.975f,1.3f},0,1.2f,{0,0},1},
  {{11.9f,18.6f},{1.8f,3},0,1.5f,{0,-0.5f},7},
  {{-0.34f,-17.17f},{4.66f,0.67f},0,3.9f,{0,0},3},
  {{0,17.16f},{5,0.71f},0,3.6f,{0,0},16},
  {{12.305f,-18.915f},{0.585f,1.335f},0,3,{0,0},3},
  {{-12.305f,18.8f},{0.595f,1.2f},0,3.25f,{0,0},3},
  {{-20.6f,-20.705f},{2.4f,3.295f},0,6.12f,{0,0},0},
  {{19.55f,21.55f},{3.45f,2.45f},0,5.8f,{0,0},0},
  {{-0.236059f,3.35f},{0.236059f,0.65f},3.042891f,3.05f,{0,0},21},
  {{-0.699106f,3.35f},{0.226988f,0.65f},3.014726f,3.05f,{0,0},21},
  {{-1.135287f,3.35f},{0.209193f,0.65f},2.959479f,3.05f,{0,0},21},
  {{-1.527839f,3.35f},{0.183359f,0.65f},2.879273f,3.05f,{0,0},21},
  {{-1.861677f,3.35f},{0.150479f,0.65f},2.77719f,3.05f,{0,0},21},
  {{-2.123972f,3.35f},{0.111816f,0.65f},2.657154f,3.05f,{0,0},21},
  {{-2.304644f,3.35f},{0.068856f,0.65f},2.523776f,3.05f,{0,0},21},
  {{-2.39675f,3.35f},{0.02325f,0.65f},2.382183f,3.05f,{0,0},21},
  {{0.236059f,3.35f},{0.236059f,0.65f},3.042891f,3.05f,{0,0},21},
  {{0.699106f,3.35f},{0.226988f,0.65f},3.014726f,3.05f,{0,0},21},
  {{1.135287f,3.35f},{0.209193f,0.65f},2.959479f,3.05f,{0,0},21},
  {{1.527839f,3.35f},{0.183359f,0.65f},2.879273f,3.05f,{0,0},21},
  {{1.861677f,3.35f},{0.150479f,0.65f},2.77719f,3.05f,{0,0},21},
  {{2.123972f,3.35f},{0.111816f,0.65f},2.657154f,3.05f,{0,0},21},
  {{2.304644f,3.35f},{0.068856f,0.65f},2.523776f,3.05f,{0,0},21},
  {{2.39675f,3.35f},{0.02325f,0.65f},2.382183f,3.05f,{0,0},21},
  {{-14.012774f,-9.675f},{0.187774f,0.575f},3.24193f,3.25f,{0,0},21},
  {{-14.381107f,-9.675f},{0.180558f,0.575f},3.209959f,3.25f,{0,0},21},
  {{-14.728069f,-9.675f},{0.166404f,0.575f},3.147247f,3.25f,{0,0},21},
  {{-15.040327f,-9.675f},{0.145854f,0.575f},3.056202f,3.25f,{0,0},21},
  {{-15.30588f,-9.675f},{0.119699f,0.575f},2.940324f,3.25f,{0,0},21},
  {{-15.514524f,-9.675f},{0.088945f,0.575f},2.804067f,3.25f,{0,0},21},
  {{-15.65824f,-9.675f},{0.054772f,0.575f},2.652665f,3.25f,{0,0},21},
  {{-15.731506f,-9.675f},{0.018494f,0.575f},2.491938f,3.25f,{0,0},21},
  {{-13.637226f,-9.675f},{0.187774f,0.575f},3.24193f,3.25f,{0,0},21},
  {{-13.268893f,-9.675f},{0.180558f,0.575f},3.209959f,3.25f,{0,0},21},
  {{-12.921931f,-9.675f},{0.166404f,0.575f},3.147247f,3.25f,{0,0},21},
  {{-12.609673f,-9.675f},{0.145854f,0.575f},3.056202f,3.25f,{0,0},21},
  {{-12.34412f,-9.675f},{0.119699f,0.575f},2.940324f,3.25f,{0,0},21},
  {{-12.135476f,-9.675f},{0.088945f,0.575f},2.804067f,3.25f,{0,0},21},
  {{-11.99176f,-9.675f},{0.054772f,0.575f},2.652665f,3.25f,{0,0},21},
  {{-11.918494f,-9.675f},{0.018494f,0.575f},2.491938f,3.25f,{0,0},21},
  {{-17.314599f,5.975f},{0.214599f,0.525f},3.09241f,3.1f,{0,0},21},
  {{-17.735551f,5.975f},{0.206352f,0.525f},3.062343f,3.1f,{0,0},21},
  {{-18.132079f,5.975f},{0.190175f,0.525f},3.003363f,3.1f,{0,0},21},
  {{-18.488945f,5.975f},{0.16669f,0.525f},2.917738f,3.1f,{0,0},21},
  {{-18.792434f,5.975f},{0.136799f,0.525f},2.808757f,3.1f,{0,0},21},
  {{-19.030884f,5.975f},{0.101651f,0.525f},2.68061f,3.1f,{0,0},21},
  {{-19.195131f,5.975f},{0.062596f,0.525f},2.538221f,3.1f,{0,0},21},
  {{-19.278864f,5.975f},{0.021136f,0.525f},2.387061f,3.1f,{0,0},21},
  {{-16.885401f,5.975f},{0.214599f,0.525f},3.09241f,3.1f,{0,0},21},
  {{-16.464449f,5.975f},{0.206352f,0.525f},3.062343f,3.1f,{0,0},21},
  {{-16.067921f,5.975f},{0.190175f,0.525f},3.003363f,3.1f,{0,0},21},
  {{-15.711055f,5.975f},{0.16669f,0.525f},2.917738f,3.1f,{0,0},21},
  {{-15.407566f,5.975f},{0.136799f,0.525f},2.808757f,3.1f,{0,0},21},
  {{-15.169116f,5.975f},{0.101651f,0.525f},2.68061f,3.1f,{0,0},21},
  {{-15.004869f,5.975f},{0.062596f,0.525f},2.538221f,3.1f,{0,0},21},
  {{-14.921136f,5.975f},{0.021136f,0.525f},2.387061f,3.1f,{0,0},21},
  {{-6.727406f,9.96f},{0.202406f,0.56f},2.894332f,2.9f,{0,0},21},
  {{-7.12444f,9.96f},{0.194628f,0.56f},2.871876f,2.9f,{0,0},21},
  {{-7.498438f,9.96f},{0.17937f,0.56f},2.827828f,2.9f,{0,0},21},
  {{-7.835027f,9.96f},{0.157219f,0.56f},2.76388f,2.9f,{0,0},21},
  {{-8.121273f,9.96f},{0.129026f,0.56f},2.68249f,2.9f,{0,0},21},
  {{-8.346175f,9.96f},{0.095875f,0.56f},2.586785f,2.9f,{0,0},21},
  {{-8.50109f,9.96f},{0.05904f,0.56f},2.480443f,2.9f,{0,0},21},
  {{-8.580065f,9.96f},{0.019935f,0.56f},2.367552f,2.9f,{0,0},21},
  {{-6.322594f,9.96f},{0.202406f,0.56f},2.894332f,2.9f,{0,0},21},
  {{-5.92556f,9.96f},{0.194628f,0.56f},2.871876f,2.9f,{0,0},21},
  {{-5.551562f,9.96f},{0.17937f,0.56f},2.827828f,2.9f,{0,0},21},
  {{-5.214973f,9.96f},{0.157219f,0.56f},2.76388f,2.9f,{0,0},21},
  {{-4.928727f,9.96f},{0.129026f,0.56f},2.68249f,2.9f,{0,0},21},
  {{-4.703825f,9.96f},{0.095875f,0.56f},2.586785f,2.9f,{0,0},21},
  {{-4.54891f,9.96f},{0.05904f,0.56f},2.480443f,2.9f,{0,0},21},
  {{-4.469935f,9.96f},{0.019935f,0.56f},2.367552f,2.9f,{0,0},21},
  {{17.798208f,-13.89f},{0.226792f,0.71f},3.17193f,3.18f,{0,0},21},
  {{17.353338f,-13.89f},{0.218077f,0.71f},3.139959f,3.18f,{0,0},21},
  {{16.93428f,-13.89f},{0.200981f,0.71f},3.077247f,3.18f,{0,0},21},
  {{16.557138f,-13.89f},{0.176161f,0.71f},2.986202f,3.18f,{0,0},21},
  {{16.236405f,-13.89f},{0.144572f,0.71f},2.870324f,3.18f,{0,0},21},
  {{15.984407f,-13.89f},{0.107427f,0.71f},2.734067f,3.18f,{0,0},21},
  {{15.810827f,-13.89f},{0.066153f,0.71f},2.582665f,3.18f,{0,0},21},
  {{15.722337f,-13.89f},{0.022337f,0.71f},2.421938f,3.18f,{0,0},21},
  {{18.251792f,-13.89f},{0.226792f,0.71f},3.17193f,3.18f,{0,0},21},
  {{18.696662f,-13.89f},{0.218077f,0.71f},3.139959f,3.18f,{0,0},21},
  {{19.11572f,-13.89f},{0.200981f,0.71f},3.077247f,3.18f,{0,0},21},
  {{19.492862f,-13.89f},{0.176161f,0.71f},2.986202f,3.18f,{0,0},21},
  {{19.813595f,-13.89f},{0.144572f,0.71f},2.870324f,3.18f,{0,0},21},
  {{20.065593f,-13.89f},{0.107427f,0.71f},2.734067f,3.18f,{0,0},21},
  {{20.239173f,-13.89f},{0.066153f,0.71f},2.582665f,3.18f,{0,0},21},
  {{20.327663f,-13.89f},{0.022337f,0.71f},2.421938f,3.18f,{0,0},21}
}};
inline constexpr std::array<Vec,8> kStartsPv1{{{-3.9f,-21},{-1.3f,-21.4f},{1.3f,-21.4f},{3.9f,-21},{-8.9f,-21.3f},{14,-21},{-7,-15.2f},{6.5f,-14.7f}}};
inline constexpr std::array<Volume,214> kSolidsPv2{{
  {{-6.37f,-8.65f},{3.13f,3.05f},0,6.14f,{0,0},0},
  {{5.01f,-10.215f},{2.21f,2.505f},0,5.74f,{0,0},0},
  {{2.1f,-8.55f},{0.7f,0.84f},0,1.24f,{0,0},10},
  {{-8.825f,-1.9f},{1.575f,3.7f},0,7.03f,{0,0},0},
  {{-5.075f,-0.815f},{2.175f,1.135f},0,4.25f,{0,0},16},
  {{-2.65f,4.605f},{1.1f,1.435f},0,7.47f,{0,0},0},
  {{-5.5f,4.37f},{1.75f,1.16f},3.28f,5.26f,{0,0},17},
  {{-8.26f,4.865f},{1.01f,2.435f},0,4.31f,{0,0},16},
  {{-1.77f,-3.49f},{0.925f,0.905f},0,1.24f,{0,0},13},
  {{3.9f,-4.68f},{1.325f,0.95f},0,1.3f,{0,0},1},
  {{4.38f,-4.68f},{0.845f,0.95f},1.3f,2.54f,{0,0},1},
  {{0,3.09f},{0.8f,0.8f},0,8.6f,{0,0},11},
  {{3.225f,6.105f},{1.675f,0.315f},0,1.15f,{0,0},16},
  {{4.28f,4.87f},{0.765f,0.865f},0,2.22f,{0,0},6},
  {{-2.52f,1.26f},{0.925f,0.915f},0,1.28f,{0,0},10},
  {{10,0},{4,6},2.62f,3,{0,0},4},
  {{10,0},{4.19f,6.19f},6.05f,6.51f,{0,0},15},
  {{5.05f,0},{0.95f,2.5f},2.66f,3,{0,0},6},
  {{4.22f,0},{0.12f,2.5f},3,3.94f,{0,0},8},
  {{10,-0.8f},{0.2f,2.1f},0,2.62f,{0,0},3},
  {{8.9f,0.3f},{0.2f,1.95f},3,6.05f,{0,0},3},
  {{13.8f,-3.71f},{0.2f,2.29f},0,2.62f,{0,0},0},
  {{13.8f,3.66f},{0.2f,2.34f},0,2.62f,{0,0},0},
  {{6.2f,-4.05f},{0.2f,1.95f},0,2.62f,{0,0},0},
  {{6.2f,4.05f},{0.2f,1.95f},0,2.62f,{0,0},0},
  {{7.6f,-5.82f},{1.2f,0.18f},0,2.62f,{0,0},3},
  {{8.2f,5.82f},{1.8f,0.18f},0,2.62f,{0,0},3},
  {{13.23f,5.82f},{0.37f,0.18f},0,2.62f,{0,0},3},
  {{13.8f,0},{0.2f,6},3,6.05f,{0,0},0},
  {{6.2f,-4.05f},{0.2f,1.95f},3,6.05f,{0,0},0},
  {{6.2f,4.05f},{0.2f,1.95f},3,6.05f,{0,0},0},
  {{7.6f,-5.82f},{1.2f,0.18f},3,6.05f,{0,0},3},
  {{8.2f,5.82f},{1.8f,0.18f},3,6.05f,{0,0},3},
  {{13.23f,5.82f},{0.37f,0.18f},3,6.05f,{0,0},3},
  {{6.2f,0},{0.2f,2.1f},0,1.02f,{0,0},16},
  {{6.2f,0},{0.2f,2.1f},2.25f,2.62f,{0,0},3},
  {{12.5f,-5.82f},{1.1f,0.18f},3,6.05f,{0,0},3},
  {{11.43f,5.82f},{1.43f,0.18f},5.4f,6.05f,{0,0},6},
  {{11.43f,9},{1.35f,3},0,1.5f,{0,-0.5f},5},
  {{10.1f,-9},{1.27f,3},0,1.5f,{0,0.5f},7},
  {{13.8f,-0.05f},{0.2f,1.37f},2.25f,2.62f,{0,0},3},
  {{-19.75f,-10.975f},{2.25f,5.525f},0,5.42f,{0,0},0},
  {{-17.225f,-6.975f},{0.275f,1.525f},0,3.68f,{0,0},16},
  {{-11.85f,-10.465f},{2.35f,1.755f},0,5.6f,{0,0},0},
  {{-12.41f,-3.785f},{2.01f,1.815f},0,5.82f,{0,0},0},
  {{-15.23f,-3.105f},{0.81f,1.135f},0,2.75f,{0,0},3},
  {{-13.59f,-6.35f},{1.075f,0.75f},0,1.27f,{0,0},19},
  {{-21,-1.815f},{1,3.635f},0,4.82f,{0,0},0},
  {{-19.41f,3},{2.59f,1.18f},0,5.98f,{0,0},0},
  {{-11.57f,0.175f},{1.17f,2.145f},0,3.6f,{0,0},16},
  {{-18.72f,1.11f},{1.21f,0.71f},0,1.3f,{0,0},10},
  {{-10.935f,5.405f},{1.665f,1.875f},0,6.28f,{0,0},0},
  {{-13.69f,4.75f},{1.09f,1.1f},0,1.16f,{0,0},13},
  {{-18.42f,5.19f},{1.39f,0.975f},0,1.27f,{0,0},19},
  {{-14,10.82f},{1.7f,1.7f},0,1.12f,{0,0},18},
  {{-19.07f,10.975f},{0.97f,2.525f},0,3.36f,{0,0},16},
  {{-17.19f,12.31f},{0.905f,1.06f},0,1.28f,{0,0},10},
  {{-10.04f,9.88f},{0.925f,1},0,1.24f,{0,0},10},
  {{-7.715f,8.655f},{0.385f,1.355f},0,3.56f,{0,0},16},
  {{-7.715f,11.86f},{0.385f,1.85f},2.91f,3.56f,{0,0},17},
  {{-5.83f,14.715f},{2.27f,1.005f},0,6.18f,{0,0},0},
  {{-17.24f,16.02f},{3.01f,1.23f},0,6.54f,{0,0},0},
  {{-12.575f,16.02f},{1.655f,0.59f},3.28f,4.87f,{0,0},17},
  {{-10.36f,15.92f},{0.56f,1.18f},0,4.87f,{0,0},16},
  {{-1.225f,10.77f},{2.495f,1.83f},0,5.71f,{0,0},0},
  {{-4.82f,11.42f},{1.1f,0.95f},0,1.26f,{0,0},10},
  {{6.03f,10.935f},{0.67f,2.165f},0,3.8f,{0,0},16},
  {{7.875f,10.895f},{1.175f,0.525f},3.04f,3.8f,{0,0},17},
  {{9.43f,10.975f},{0.38f,1.075f},0,3.8f,{0,0},11},
  {{19.8f,-4.865f},{2.2f,3.535f},0,6.42f,{0,0},0},
  {{20.405f,1.595f},{1.595f,2.925f},0,5.86f,{0,0},0},
  {{17.93f,2.89f},{0.88f,1.63f},0,4.85f,{0,0},0},
  {{15.525f,2.52f},{1.525f,0.5f},1.36f,2.94f,{0,0},14},
  {{15.7f,-6},{1.39f,1.3f},0,1.3f,{0,0},13},
  {{14.64f,10.115f},{0.64f,2.585f},0,5.53f,{0,0},0},
  {{18.55f,9.43f},{1.95f,0.79f},0,1.28f,{0,0},13},
  {{15.8f,7.18f},{0.5f,0.5f},0,3.61f,{0,0},11},
  {{20.49f,7.18f},{0.5f,0.5f},0,3.61f,{0,0},11},
  {{18.145f,7.18f},{2.845f,0.5f},3.61f,4.08f,{0,0},12},
  {{19.33f,13.675f},{2.67f,0.525f},0,2.87f,{0,0},16},
  {{0.275f,-17.135f},{5.625f,0.785f},0,3.74f,{0,0},16},
  {{0.57f,17.595f},{5.77f,0.765f},0,3.88f,{0,0},16},
  {{0.15f,-23.005f},{7.85f,0.955f},0,6.7f,{0,0},0},
  {{-0.5f,22.775f},{8,1.075f},0,6.32f,{0,0},0},
  {{-13.585f,-20.37f},{2.315f,3.83f},0,7.27f,{0,0},0},
  {{14.32f,-21.11f},{2.68f,4},0,6.16f,{0,0},0},
  {{-15.77f,22.195f},{3.75f,2.485f},0,5.9f,{0,0},0},
  {{14.175f,20.685f},{2.565f,3.385f},0,6.1f,{0,0},0},
  {{9.84f,-18.42f},{1,1},0,1.25f,{0,0},10},
  {{-9.81f,22.46f},{1.215f,1},0,1.3f,{0,0},19},
  {{-24.5f,-22.05f},{2.5f,7.22f},0,7.68f,{0,0},0},
  {{-24.5f,-5.325f},{2.5f,9.505f},0,6.73f,{0,0},0},
  {{-25.11f,11.34f},{1.89f,7.16f},0,5.9f,{0,0},0},
  {{-24.075f,28},{2.925f,5},0,6.26f,{0,0},0},
  {{-20.33f,-21.33f},{1.16f,1.535f},0,1.21f,{0,0},13},
  {{24.375f,-26},{2.625f,7},0,6.55f,{0,0},0},
  {{19.825f,-14.165f},{3.475f,0.685f},0,3.77f,{0,0},16},
  {{24.5f,-1.94f},{2.5f,6.46f},0,8.13f,{0,0},0},
  {{25.19f,11.325f},{1.81f,6.805f},0,7.52f,{0,0},0},
  {{24.165f,24.235f},{2.835f,6.105f},0,4.94f,{0,0},0},
  {{19.32f,21.77f},{1.375f,1.06f},0,1.27f,{0,0},10},
  {{19.62f,-10.32f},{1.1f,0.95f},0,1.3f,{0,0},1},
  {{-6.37f,-10.175f},{3.13f,1.525f},6.14f,6.9635f,{0,0.54f},20},
  {{-6.37f,-7.125f},{3.13f,1.525f},6.14f,6.9635f,{0,-0.54f},20},
  {{3.905f,-10.215f},{1.105f,2.505f},5.74f,6.3367f,{0.54f,0},20},
  {{6.115f,-10.215f},{1.105f,2.505f},5.74f,6.3367f,{-0.54f,0},20},
  {{-9.612499999999999f,-1.9f},{0.7875f,3.7f},7.03f,7.45525f,{0.54f,0},20},
  {{-8.0375f,-1.9f},{0.7875f,3.7f},7.03f,7.45525f,{-0.54f,0},20},
  {{-5.670704f,4.37f},{0.170704f,1.16f},3.27193f,3.28f,{0,0},21},
  {{-6.005552f,4.37f},{0.164144f,1.16f},3.239959f,3.28f,{0,0},21},
  {{-6.320972f,4.37f},{0.151276f,1.16f},3.177247f,3.28f,{0,0},21},
  {{-6.604842f,4.37f},{0.132594f,1.16f},3.086202f,3.28f,{0,0},21},
  {{-6.846254f,4.37f},{0.108817f,1.16f},2.970324f,3.28f,{0,0},21},
  {{-7.035931f,4.37f},{0.080859f,1.16f},2.834067f,3.28f,{0,0},21},
  {{-7.166582f,4.37f},{0.049793f,1.16f},2.682665f,3.28f,{0,0},21},
  {{-7.233187f,4.37f},{0.016813f,1.16f},2.521938f,3.28f,{0,0},21},
  {{-5.329296f,4.37f},{0.170704f,1.16f},3.27193f,3.28f,{0,0},21},
  {{-4.994448f,4.37f},{0.164144f,1.16f},3.239959f,3.28f,{0,0},21},
  {{-4.679028f,4.37f},{0.151276f,1.16f},3.177247f,3.28f,{0,0},21},
  {{-4.395158f,4.37f},{0.132594f,1.16f},3.086202f,3.28f,{0,0},21},
  {{-4.153746f,4.37f},{0.108817f,1.16f},2.970324f,3.28f,{0,0},21},
  {{-3.964069f,4.37f},{0.080859f,1.16f},2.834067f,3.28f,{0,0},21},
  {{-3.833418f,4.37f},{0.049793f,1.16f},2.682665f,3.28f,{0,0},21},
  {{-3.766813f,4.37f},{0.016813f,1.16f},2.521938f,3.28f,{0,0},21},
  {{7.904999999999999f,0},{2.095f,6.19f},6.51f,7.464999f,{0.455847f,0},20},
  {{12.095f,0},{2.095f,6.19f},6.51f,7.464999f,{-0.455847f,0},20},
  {{-20.875f,-10.975f},{1.125f,5.525f},5.42f,6.0275f,{0.54f,0},20},
  {{-18.625f,-10.975f},{1.125f,5.525f},5.42f,6.0275f,{-0.54f,0},20},
  {{-11.85f,-11.3425f},{2.35f,0.8775f},5.6f,6.07385f,{0,0.54f},20},
  {{-11.85f,-9.5875f},{2.35f,0.8775f},5.6f,6.07385f,{0,-0.54f},20},
  {{-12.41f,-4.6925f},{2.01f,0.9075f},5.82f,6.31005f,{0,0.54f},20},
  {{-12.41f,-2.8775000000000004f},{2.01f,0.9075f},5.82f,6.31005f,{0,-0.54f},20},
  {{-19.41f,2.41f},{2.59f,0.59f},5.98f,6.2986f,{0,0.54f},20},
  {{-19.41f,3.59f},{2.59f,0.59f},5.98f,6.2986f,{0,-0.54f},20},
  {{-11.7675f,5.405f},{0.8325f,1.875f},6.28f,6.72955f,{0.54f,0},20},
  {{-10.102500000000001f,5.405f},{0.8325f,1.875f},6.28f,6.72955f,{-0.54f,0},20},
  {{-7.715f,11.679541f},{0.385f,0.180459f},2.904236f,2.91f,{0,0},21},
  {{-7.715f,11.325559f},{0.385f,0.173524f},2.881399f,2.91f,{0,0},21},
  {{-7.715f,10.992115f},{0.385f,0.15992f},2.836605f,2.91f,{0,0},21},
  {{-7.715f,10.692024f},{0.385f,0.140171f},2.771573f,2.91f,{0,0},21},
  {{-7.715f,10.436817f},{0.385f,0.115036f},2.688803f,2.91f,{0,0},21},
  {{-7.715f,10.236302f},{0.385f,0.085479f},2.591476f,2.91f,{0,0},21},
  {{-7.715f,10.098185f},{0.385f,0.052638f},2.483332f,2.91f,{0,0},21},
  {{-7.715f,10.027774f},{0.385f,0.017774f},2.368527f,2.91f,{0,0},21},
  {{-7.715f,12.040459f},{0.385f,0.180459f},2.904236f,2.91f,{0,0},21},
  {{-7.715f,12.394441f},{0.385f,0.173524f},2.881399f,2.91f,{0,0},21},
  {{-7.715f,12.727885f},{0.385f,0.15992f},2.836605f,2.91f,{0,0},21},
  {{-7.715f,13.027976f},{0.385f,0.140171f},2.771573f,2.91f,{0,0},21},
  {{-7.715f,13.283183f},{0.385f,0.115036f},2.688803f,2.91f,{0,0},21},
  {{-7.715f,13.483698f},{0.385f,0.085479f},2.591476f,2.91f,{0,0},21},
  {{-7.715f,13.621815f},{0.385f,0.052638f},2.483332f,2.91f,{0,0},21},
  {{-7.715f,13.692226f},{0.385f,0.017774f},2.368527f,2.91f,{0,0},21},
  {{-17.24f,15.405f},{3.01f,0.615f},6.54f,6.8721f,{0,0.54f},20},
  {{-17.24f,16.634999999999998f},{3.01f,0.615f},6.54f,6.8721f,{0,-0.54f},20},
  {{-12.736437f,16.02f},{0.161437f,0.59f},3.27193f,3.28f,{0,0},21},
  {{-13.053108f,16.02f},{0.155233f,0.59f},3.239959f,3.28f,{0,0},21},
  {{-13.351405f,16.02f},{0.143064f,0.59f},3.177247f,3.28f,{0,0},21},
  {{-13.619865f,16.02f},{0.125396f,0.59f},3.086202f,3.28f,{0,0},21},
  {{-13.848172f,16.02f},{0.10291f,0.59f},2.970324f,3.28f,{0,0},21},
  {{-14.027551f,16.02f},{0.076469f,0.59f},2.834067f,3.28f,{0,0},21},
  {{-14.15111f,16.02f},{0.04709f,0.59f},2.682665f,3.28f,{0,0},21},
  {{-14.2141f,16.02f},{0.0159f,0.59f},2.521938f,3.28f,{0,0},21},
  {{-12.413563f,16.02f},{0.161437f,0.59f},3.27193f,3.28f,{0,0},21},
  {{-12.096892f,16.02f},{0.155233f,0.59f},3.239959f,3.28f,{0,0},21},
  {{-11.798595f,16.02f},{0.143064f,0.59f},3.177247f,3.28f,{0,0},21},
  {{-11.530135f,16.02f},{0.125396f,0.59f},3.086202f,3.28f,{0,0},21},
  {{-11.301828f,16.02f},{0.10291f,0.59f},2.970324f,3.28f,{0,0},21},
  {{-11.122449f,16.02f},{0.076469f,0.59f},2.834067f,3.28f,{0,0},21},
  {{-10.99889f,16.02f},{0.04709f,0.59f},2.682665f,3.28f,{0,0},21},
  {{-10.9359f,16.02f},{0.0159f,0.59f},2.521938f,3.28f,{0,0},21},
  {{-1.225f,9.855f},{2.495f,0.915f},5.71f,6.2041f,{0,0.54f},20},
  {{-1.225f,11.684999999999999f},{2.495f,0.915f},5.71f,6.2041f,{0,-0.54f},20},
  {{7.760384f,10.895f},{0.114616f,0.525f},3.032987f,3.04f,{0,0},21},
  {{7.535558f,10.895f},{0.110211f,0.525f},3.005203f,3.04f,{0,0},21},
  {{7.323776f,10.895f},{0.101571f,0.525f},2.950702f,3.04f,{0,0},21},
  {{7.133177f,10.895f},{0.089028f,0.525f},2.87158f,3.04f,{0,0},21},
  {{6.971086f,10.895f},{0.073063f,0.525f},2.770877f,3.04f,{0,0},21},
  {{6.843732f,10.895f},{0.054291f,0.525f},2.652463f,3.04f,{0,0},21},
  {{6.756009f,10.895f},{0.033432f,0.525f},2.520887f,3.04f,{0,0},21},
  {{6.711289f,10.895f},{0.011289f,0.525f},2.381208f,3.04f,{0,0},21},
  {{7.989616f,10.895f},{0.114616f,0.525f},3.032987f,3.04f,{0,0},21},
  {{8.214442f,10.895f},{0.110211f,0.525f},3.005203f,3.04f,{0,0},21},
  {{8.426224f,10.895f},{0.101571f,0.525f},2.950702f,3.04f,{0,0},21},
  {{8.616823f,10.895f},{0.089028f,0.525f},2.87158f,3.04f,{0,0},21},
  {{8.778914f,10.895f},{0.073063f,0.525f},2.770877f,3.04f,{0,0},21},
  {{8.906268f,10.895f},{0.054291f,0.525f},2.652463f,3.04f,{0,0},21},
  {{8.993991f,10.895f},{0.033432f,0.525f},2.520887f,3.04f,{0,0},21},
  {{9.038711f,10.895f},{0.011289f,0.525f},2.381208f,3.04f,{0,0},21},
  {{18.7f,-4.865f},{1.1f,3.535f},6.42f,7.014f,{0.54f,0},20},
  {{20.900000000000002f,-4.865f},{1.1f,3.535f},6.42f,7.014f,{-0.54f,0},20},
  {{19.6075f,1.595f},{0.7975f,2.925f},5.86f,6.29065f,{0.54f,0},20},
  {{21.2025f,1.595f},{0.7975f,2.925f},5.86f,6.29065f,{-0.54f,0},20},
  {{-14.742500000000001f,-20.37f},{1.1575f,3.83f},7.27f,7.89505f,{0.54f,0},20},
  {{-12.4275f,-20.37f},{1.1575f,3.83f},7.27f,7.89505f,{-0.54f,0},20},
  {{12.98f,-21.11f},{1.34f,4},6.16f,6.8836f,{0.54f,0},20},
  {{15.66f,-21.11f},{1.34f,4},6.16f,6.8836f,{-0.54f,0},20},
  {{-15.77f,20.9525f},{3.75f,1.2425f},5.9f,6.57095f,{0,0.54f},20},
  {{-15.77f,23.4375f},{3.75f,1.2425f},5.9f,6.57095f,{0,-0.54f},20},
  {{12.8925f,20.685f},{1.2825f,3.385f},6.1f,6.79255f,{0.54f,0},20},
  {{15.457500000000001f,20.685f},{1.2825f,3.385f},6.1f,6.79255f,{-0.54f,0},20},
  {{-25.75f,-22.05f},{1.25f,7.22f},7.68f,8.355f,{0.54f,0},20},
  {{-23.25f,-22.05f},{1.25f,7.22f},7.68f,8.355f,{-0.54f,0},20},
  {{-25.75f,-5.325f},{1.25f,9.505f},6.73f,7.405f,{0.54f,0},20},
  {{-23.25f,-5.325f},{1.25f,9.505f},6.73f,7.405f,{-0.54f,0},20},
  {{-26.055f,11.34f},{0.945f,7.16f},5.9f,6.4103f,{0.54f,0},20},
  {{-24.165f,11.34f},{0.945f,7.16f},5.9f,6.4103f,{-0.54f,0},20},
  {{-25.537499999999998f,28},{1.4625f,5},6.26f,7.04975f,{0.54f,0},20},
  {{-22.6125f,28},{1.4625f,5},6.26f,7.04975f,{-0.54f,0},20},
  {{23.0625f,-26},{1.3125f,7},6.55f,7.25875f,{0.54f,0},20},
  {{25.6875f,-26},{1.3125f,7},6.55f,7.25875f,{-0.54f,0},20},
  {{23.25f,-1.94f},{1.25f,6.46f},8.13f,8.805f,{0.54f,0},20},
  {{25.75f,-1.94f},{1.25f,6.46f},8.13f,8.805f,{-0.54f,0},20},
  {{24.285f,11.325f},{0.905f,6.805f},7.52f,8.0087f,{0.54f,0},20},
  {{26.095000000000002f,11.325f},{0.905f,6.805f},7.52f,8.0087f,{-0.54f,0},20}
}};
inline constexpr std::array<Vec,8> kStartsPv2{{{-3.9f,-28},{-1.3f,-28.4f},{1.3f,-28.4f},{3.9f,-28},{-13.5f,-28},{12.5f,-28},{-7.35f,-20},{7.55f,-20}}};
inline constexpr std::array<Volume,183> kSolidsPv3{{
  {{-6.37f,-8.65f},{3.13f,3.05f},0,6.14f,{0,0},0},
  {{5.01f,-10.215f},{2.21f,2.505f},0,5.74f,{0,0},0},
  {{2.1f,-8.55f},{0.7f,0.84f},0,1.24f,{0,0},10},
  {{-8.825f,-1.9f},{1.575f,3.7f},0,7.03f,{0,0},0},
  {{-5.075f,-0.815f},{2.175f,1.135f},0,4.25f,{0,0},16},
  {{-2.65f,4.605f},{1.1f,1.435f},0,7.47f,{0,0},0},
  {{-5.5f,4.37f},{1.75f,1.16f},3.28f,5.26f,{0,0},17},
  {{-8.26f,4.865f},{1.01f,2.435f},0,4.31f,{0,0},16},
  {{-1.77f,-3.49f},{0.925f,0.905f},0,1.24f,{0,0},13},
  {{3.9f,-4.68f},{1.325f,0.95f},0,1.3f,{0,0},1},
  {{4.38f,-4.68f},{0.845f,0.95f},1.3f,2.54f,{0,0},1},
  {{0,3.09f},{0.8f,0.8f},0,8.6f,{0,0},11},
  {{3.225f,6.105f},{1.675f,0.315f},0,1.15f,{0,0},16},
  {{4.28f,4.87f},{0.765f,0.865f},0,2.22f,{0,0},6},
  {{-2.52f,1.26f},{0.925f,0.915f},0,1.28f,{0,0},10},
  {{10,0},{4,6},2.62f,3,{0,0},4},
  {{10,0},{4.19f,6.19f},6.05f,6.51f,{0,0},15},
  {{5.05f,0},{0.95f,2.5f},2.66f,3,{0,0},6},
  {{4.22f,0},{0.12f,2.5f},3,3.94f,{0,0},8},
  {{10,-0.8f},{0.2f,2.1f},0,2.62f,{0,0},3},
  {{8.9f,0.3f},{0.2f,1.95f},3,6.05f,{0,0},3},
  {{13.8f,-3.71f},{0.2f,2.29f},0,2.62f,{0,0},0},
  {{13.8f,3.66f},{0.2f,2.34f},0,2.62f,{0,0},0},
  {{6.2f,-4.05f},{0.2f,1.95f},0,2.62f,{0,0},0},
  {{6.2f,4.05f},{0.2f,1.95f},0,2.62f,{0,0},0},
  {{7.6f,-5.82f},{1.2f,0.18f},0,2.62f,{0,0},3},
  {{8.2f,5.82f},{1.8f,0.18f},0,2.62f,{0,0},3},
  {{13.23f,5.82f},{0.37f,0.18f},0,2.62f,{0,0},3},
  {{13.8f,0},{0.2f,6},3,6.05f,{0,0},0},
  {{6.2f,-4.05f},{0.2f,1.95f},3,6.05f,{0,0},0},
  {{6.2f,4.05f},{0.2f,1.95f},3,6.05f,{0,0},0},
  {{7.6f,-5.82f},{1.2f,0.18f},3,6.05f,{0,0},3},
  {{8.2f,5.82f},{1.8f,0.18f},3,6.05f,{0,0},3},
  {{13.23f,5.82f},{0.37f,0.18f},3,6.05f,{0,0},3},
  {{6.2f,0},{0.2f,2.1f},0,1.02f,{0,0},16},
  {{6.2f,0},{0.2f,2.1f},2.25f,2.62f,{0,0},3},
  {{12.5f,-5.82f},{1.1f,0.18f},3,6.05f,{0,0},3},
  {{11.43f,5.82f},{1.43f,0.18f},5.4f,6.05f,{0,0},6},
  {{11.43f,9},{1.35f,3},0,1.5f,{0,-0.5f},5},
  {{10.1f,-9},{1.27f,3},0,1.5f,{0,0.5f},7},
  {{13.8f,-0.05f},{0.2f,1.37f},2.25f,2.62f,{0,0},3},
  {{-19.75f,-10.975f},{2.25f,5.525f},0,5.42f,{0,0},0},
  {{-17.225f,-6.975f},{0.275f,1.525f},0,3.68f,{0,0},16},
  {{-11.85f,-10.465f},{2.35f,1.755f},0,5.6f,{0,0},0},
  {{-12.41f,-3.785f},{2.01f,1.815f},0,5.82f,{0,0},0},
  {{-15.23f,-3.105f},{0.81f,1.135f},0,2.75f,{0,0},3},
  {{-13.59f,-6.35f},{1.075f,0.75f},0,1.27f,{0,0},19},
  {{-21,-1.815f},{1,3.635f},0,4.82f,{0,0},0},
  {{-19.41f,3},{2.59f,1.18f},0,5.98f,{0,0},0},
  {{-11.57f,0.175f},{1.17f,2.145f},0,3.6f,{0,0},16},
  {{-18.72f,1.11f},{1.21f,0.71f},0,1.3f,{0,0},10},
  {{-10.935f,5.405f},{1.665f,1.875f},0,6.28f,{0,0},0},
  {{-13.69f,4.75f},{1.09f,1.1f},0,1.16f,{0,0},13},
  {{-18.42f,5.19f},{1.39f,0.975f},0,1.27f,{0,0},19},
  {{-14,10.82f},{1.7f,1.7f},0,1.12f,{0,0},18},
  {{-19.07f,10.975f},{0.97f,2.525f},0,3.36f,{0,0},16},
  {{-17.19f,12.31f},{0.905f,1.06f},0,1.28f,{0,0},10},
  {{-10.04f,9.88f},{0.925f,1},0,1.24f,{0,0},10},
  {{-7.715f,8.655f},{0.385f,1.355f},0,3.56f,{0,0},16},
  {{-7.715f,11.86f},{0.385f,1.85f},2.91f,3.56f,{0,0},17},
  {{-5.83f,14.715f},{2.27f,1.005f},0,6.18f,{0,0},0},
  {{-17.24f,16.02f},{3.01f,1.23f},0,6.54f,{0,0},0},
  {{-12.575f,16.02f},{1.655f,0.59f},3.28f,4.87f,{0,0},17},
  {{-10.36f,15.92f},{0.56f,1.18f},0,4.87f,{0,0},16},
  {{-1.225f,10.77f},{2.495f,1.83f},0,5.71f,{0,0},0},
  {{-4.82f,11.42f},{1.1f,0.95f},0,1.26f,{0,0},10},
  {{6.03f,10.935f},{0.67f,2.165f},0,3.8f,{0,0},16},
  {{7.875f,10.895f},{1.175f,0.525f},3.04f,3.8f,{0,0},17},
  {{9.43f,10.975f},{0.38f,1.075f},0,3.8f,{0,0},11},
  {{19.8f,-4.865f},{2.2f,3.535f},0,6.42f,{0,0},0},
  {{20.405f,1.595f},{1.595f,2.925f},0,5.86f,{0,0},0},
  {{17.93f,2.89f},{0.88f,1.63f},0,4.85f,{0,0},0},
  {{15.525f,2.52f},{1.525f,0.5f},1.36f,2.94f,{0,0},14},
  {{15.7f,-6},{1.39f,1.3f},0,1.3f,{0,0},13},
  {{14.64f,10.115f},{0.64f,2.585f},0,5.53f,{0,0},0},
  {{18.55f,9.43f},{1.95f,0.79f},0,1.28f,{0,0},13},
  {{15.8f,7.18f},{0.5f,0.5f},0,3.61f,{0,0},11},
  {{20.49f,7.18f},{0.5f,0.5f},0,3.61f,{0,0},11},
  {{18.145f,7.18f},{2.845f,0.5f},3.61f,4.08f,{0,0},12},
  {{19.33f,13.675f},{2.67f,0.525f},0,2.87f,{0,0},16},
  {{0.275f,-17.135f},{5.625f,0.785f},0,3.74f,{0,0},16},
  {{0.57f,17.595f},{5.77f,0.765f},0,3.88f,{0,0},16},
  {{10.96f,-18.435f},{0.78f,1.815f},0,3.61f,{0,0},16},
  {{-9.01f,18.685f},{0.74f,1.355f},0,3.53f,{0,0},16},
  {{19.775f,-19.215f},{2.225f,4.785f},0,5.55f,{0,0},0},
  {{-19.26f,21.62f},{2.74f,2.38f},0,5.85f,{0,0},0},
  {{18.005f,20.665f},{3.995f,3.335f},0,6.8f,{0,0},0},
  {{-6.37f,-10.175f},{3.13f,1.525f},6.14f,6.9635f,{0,0.54f},20},
  {{-6.37f,-7.125f},{3.13f,1.525f},6.14f,6.9635f,{0,-0.54f},20},
  {{3.905f,-10.215f},{1.105f,2.505f},5.74f,6.3367f,{0.54f,0},20},
  {{6.115f,-10.215f},{1.105f,2.505f},5.74f,6.3367f,{-0.54f,0},20},
  {{-9.612499999999999f,-1.9f},{0.7875f,3.7f},7.03f,7.45525f,{0.54f,0},20},
  {{-8.0375f,-1.9f},{0.7875f,3.7f},7.03f,7.45525f,{-0.54f,0},20},
  {{-5.670704f,4.37f},{0.170704f,1.16f},3.27193f,3.28f,{0,0},21},
  {{-6.005552f,4.37f},{0.164144f,1.16f},3.239959f,3.28f,{0,0},21},
  {{-6.320972f,4.37f},{0.151276f,1.16f},3.177247f,3.28f,{0,0},21},
  {{-6.604842f,4.37f},{0.132594f,1.16f},3.086202f,3.28f,{0,0},21},
  {{-6.846254f,4.37f},{0.108817f,1.16f},2.970324f,3.28f,{0,0},21},
  {{-7.035931f,4.37f},{0.080859f,1.16f},2.834067f,3.28f,{0,0},21},
  {{-7.166582f,4.37f},{0.049793f,1.16f},2.682665f,3.28f,{0,0},21},
  {{-7.233187f,4.37f},{0.016813f,1.16f},2.521938f,3.28f,{0,0},21},
  {{-5.329296f,4.37f},{0.170704f,1.16f},3.27193f,3.28f,{0,0},21},
  {{-4.994448f,4.37f},{0.164144f,1.16f},3.239959f,3.28f,{0,0},21},
  {{-4.679028f,4.37f},{0.151276f,1.16f},3.177247f,3.28f,{0,0},21},
  {{-4.395158f,4.37f},{0.132594f,1.16f},3.086202f,3.28f,{0,0},21},
  {{-4.153746f,4.37f},{0.108817f,1.16f},2.970324f,3.28f,{0,0},21},
  {{-3.964069f,4.37f},{0.080859f,1.16f},2.834067f,3.28f,{0,0},21},
  {{-3.833418f,4.37f},{0.049793f,1.16f},2.682665f,3.28f,{0,0},21},
  {{-3.766813f,4.37f},{0.016813f,1.16f},2.521938f,3.28f,{0,0},21},
  {{7.904999999999999f,0},{2.095f,6.19f},6.51f,7.464999f,{0.455847f,0},20},
  {{12.095f,0},{2.095f,6.19f},6.51f,7.464999f,{-0.455847f,0},20},
  {{-20.875f,-10.975f},{1.125f,5.525f},5.42f,6.0275f,{0.54f,0},20},
  {{-18.625f,-10.975f},{1.125f,5.525f},5.42f,6.0275f,{-0.54f,0},20},
  {{-11.85f,-11.3425f},{2.35f,0.8775f},5.6f,6.07385f,{0,0.54f},20},
  {{-11.85f,-9.5875f},{2.35f,0.8775f},5.6f,6.07385f,{0,-0.54f},20},
  {{-12.41f,-4.6925f},{2.01f,0.9075f},5.82f,6.31005f,{0,0.54f},20},
  {{-12.41f,-2.8775000000000004f},{2.01f,0.9075f},5.82f,6.31005f,{0,-0.54f},20},
  {{-19.41f,2.41f},{2.59f,0.59f},5.98f,6.2986f,{0,0.54f},20},
  {{-19.41f,3.59f},{2.59f,0.59f},5.98f,6.2986f,{0,-0.54f},20},
  {{-11.7675f,5.405f},{0.8325f,1.875f},6.28f,6.72955f,{0.54f,0},20},
  {{-10.102500000000001f,5.405f},{0.8325f,1.875f},6.28f,6.72955f,{-0.54f,0},20},
  {{-7.715f,11.679541f},{0.385f,0.180459f},2.904236f,2.91f,{0,0},21},
  {{-7.715f,11.325559f},{0.385f,0.173524f},2.881399f,2.91f,{0,0},21},
  {{-7.715f,10.992115f},{0.385f,0.15992f},2.836605f,2.91f,{0,0},21},
  {{-7.715f,10.692024f},{0.385f,0.140171f},2.771573f,2.91f,{0,0},21},
  {{-7.715f,10.436817f},{0.385f,0.115036f},2.688803f,2.91f,{0,0},21},
  {{-7.715f,10.236302f},{0.385f,0.085479f},2.591476f,2.91f,{0,0},21},
  {{-7.715f,10.098185f},{0.385f,0.052638f},2.483332f,2.91f,{0,0},21},
  {{-7.715f,10.027774f},{0.385f,0.017774f},2.368527f,2.91f,{0,0},21},
  {{-7.715f,12.040459f},{0.385f,0.180459f},2.904236f,2.91f,{0,0},21},
  {{-7.715f,12.394441f},{0.385f,0.173524f},2.881399f,2.91f,{0,0},21},
  {{-7.715f,12.727885f},{0.385f,0.15992f},2.836605f,2.91f,{0,0},21},
  {{-7.715f,13.027976f},{0.385f,0.140171f},2.771573f,2.91f,{0,0},21},
  {{-7.715f,13.283183f},{0.385f,0.115036f},2.688803f,2.91f,{0,0},21},
  {{-7.715f,13.483698f},{0.385f,0.085479f},2.591476f,2.91f,{0,0},21},
  {{-7.715f,13.621815f},{0.385f,0.052638f},2.483332f,2.91f,{0,0},21},
  {{-7.715f,13.692226f},{0.385f,0.017774f},2.368527f,2.91f,{0,0},21},
  {{-17.24f,15.405f},{3.01f,0.615f},6.54f,6.8721f,{0,0.54f},20},
  {{-17.24f,16.634999999999998f},{3.01f,0.615f},6.54f,6.8721f,{0,-0.54f},20},
  {{-12.736437f,16.02f},{0.161437f,0.59f},3.27193f,3.28f,{0,0},21},
  {{-13.053108f,16.02f},{0.155233f,0.59f},3.239959f,3.28f,{0,0},21},
  {{-13.351405f,16.02f},{0.143064f,0.59f},3.177247f,3.28f,{0,0},21},
  {{-13.619865f,16.02f},{0.125396f,0.59f},3.086202f,3.28f,{0,0},21},
  {{-13.848172f,16.02f},{0.10291f,0.59f},2.970324f,3.28f,{0,0},21},
  {{-14.027551f,16.02f},{0.076469f,0.59f},2.834067f,3.28f,{0,0},21},
  {{-14.15111f,16.02f},{0.04709f,0.59f},2.682665f,3.28f,{0,0},21},
  {{-14.2141f,16.02f},{0.0159f,0.59f},2.521938f,3.28f,{0,0},21},
  {{-12.413563f,16.02f},{0.161437f,0.59f},3.27193f,3.28f,{0,0},21},
  {{-12.096892f,16.02f},{0.155233f,0.59f},3.239959f,3.28f,{0,0},21},
  {{-11.798595f,16.02f},{0.143064f,0.59f},3.177247f,3.28f,{0,0},21},
  {{-11.530135f,16.02f},{0.125396f,0.59f},3.086202f,3.28f,{0,0},21},
  {{-11.301828f,16.02f},{0.10291f,0.59f},2.970324f,3.28f,{0,0},21},
  {{-11.122449f,16.02f},{0.076469f,0.59f},2.834067f,3.28f,{0,0},21},
  {{-10.99889f,16.02f},{0.04709f,0.59f},2.682665f,3.28f,{0,0},21},
  {{-10.9359f,16.02f},{0.0159f,0.59f},2.521938f,3.28f,{0,0},21},
  {{-1.225f,9.855f},{2.495f,0.915f},5.71f,6.2041f,{0,0.54f},20},
  {{-1.225f,11.684999999999999f},{2.495f,0.915f},5.71f,6.2041f,{0,-0.54f},20},
  {{7.760384f,10.895f},{0.114616f,0.525f},3.032987f,3.04f,{0,0},21},
  {{7.535558f,10.895f},{0.110211f,0.525f},3.005203f,3.04f,{0,0},21},
  {{7.323776f,10.895f},{0.101571f,0.525f},2.950702f,3.04f,{0,0},21},
  {{7.133177f,10.895f},{0.089028f,0.525f},2.87158f,3.04f,{0,0},21},
  {{6.971086f,10.895f},{0.073063f,0.525f},2.770877f,3.04f,{0,0},21},
  {{6.843732f,10.895f},{0.054291f,0.525f},2.652463f,3.04f,{0,0},21},
  {{6.756009f,10.895f},{0.033432f,0.525f},2.520887f,3.04f,{0,0},21},
  {{6.711289f,10.895f},{0.011289f,0.525f},2.381208f,3.04f,{0,0},21},
  {{7.989616f,10.895f},{0.114616f,0.525f},3.032987f,3.04f,{0,0},21},
  {{8.214442f,10.895f},{0.110211f,0.525f},3.005203f,3.04f,{0,0},21},
  {{8.426224f,10.895f},{0.101571f,0.525f},2.950702f,3.04f,{0,0},21},
  {{8.616823f,10.895f},{0.089028f,0.525f},2.87158f,3.04f,{0,0},21},
  {{8.778914f,10.895f},{0.073063f,0.525f},2.770877f,3.04f,{0,0},21},
  {{8.906268f,10.895f},{0.054291f,0.525f},2.652463f,3.04f,{0,0},21},
  {{8.993991f,10.895f},{0.033432f,0.525f},2.520887f,3.04f,{0,0},21},
  {{9.038711f,10.895f},{0.011289f,0.525f},2.381208f,3.04f,{0,0},21},
  {{18.7f,-4.865f},{1.1f,3.535f},6.42f,7.014f,{0.54f,0},20},
  {{20.900000000000002f,-4.865f},{1.1f,3.535f},6.42f,7.014f,{-0.54f,0},20},
  {{19.6075f,1.595f},{0.7975f,2.925f},5.86f,6.29065f,{0.54f,0},20},
  {{21.2025f,1.595f},{0.7975f,2.925f},5.86f,6.29065f,{-0.54f,0},20},
  {{18.662499999999998f,-19.215f},{1.1125f,4.785f},5.55f,6.15075f,{0.54f,0},20},
  {{20.8875f,-19.215f},{1.1125f,4.785f},5.55f,6.15075f,{-0.54f,0},20},
  {{-19.26f,20.43f},{2.74f,1.19f},5.85f,6.4926f,{0,0.54f},20},
  {{-19.26f,22.810000000000002f},{2.74f,1.19f},5.85f,6.4926f,{0,-0.54f},20},
  {{18.005f,18.9975f},{3.995f,1.6675f},6.8f,7.70045f,{0,0.54f},20},
  {{18.005f,22.3325f},{3.995f,1.6675f},6.8f,7.70045f,{0,-0.54f},20}
}};
inline constexpr std::array<Vec,8> kStartsPv3{{{-3.9f,-21},{-1.3f,-21.4f},{1.3f,-21.4f},{3.9f,-21},{-12,-20},{15,-20},{-7.25f,-14.55f},{2,-14.83f}}};
inline constexpr std::array<Court,4> kCourts{{
  {30,36,kSolidsPv0,kStartsPv0},
  {23,24,kSolidsPv1,kStartsPv1},
  {27,33,kSolidsPv2,kStartsPv2},
  {22,24,kSolidsPv3,kStartsPv3}
}};
}  // namespace ac::remix
