// Generated from content/remix.json by node tools/v3/content.mjs.
#pragma once
#include "remix/geometry.hpp"
#include <array>
#include <cstdint>
namespace ac::remix {
inline constexpr std::uint32_t kContent = 0x559d76e3u;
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
inline constexpr std::array<Volume,65> kSolidsPv0{{
  {{0,0},{6,3.2f},2.65f,3,{0,0},4},
  {{0,0},{0.65f,1.35f},0,2.65f,{0,0},11},
  {{0,0},{0.88f,1.04f},3,4.3f,{0,0},1},
  {{4.8f,0},{1.2f,3.2f},0,2.65f,{0,0},3},
  {{-4.8f,0},{1.2f,3.2f},0,2.65f,{0,0},3},
  {{2.8f,-3},{0.92f,0.2f},0,2.65f,{0,0},2},
  {{-2.8f,3},{0.92f,0.2f},0,2.65f,{0,0},2},
  {{0.1f,-3},{1.75f,0.2f},3,4.12f,{0,0},8},
  {{-0.1f,3},{1.75f,0.2f},3,4.12f,{0,0},8},
  {{-4.4f,-3},{1.6f,0.2f},3,4.12f,{0,0},8},
  {{4.4f,3},{1.6f,0.2f},3,4.12f,{0,0},8},
  {{9.5f,0},{3.5f,2.1f},0,1.5f,{-0.42857143f,0},5},
  {{-9.5f,0},{3.5f,2.1f},0,1.5f,{0.42857143f,0},5},
  {{-3,-8},{2.15f,0.84f},0,1.3f,{0,0},1},
  {{3,8},{2.15f,0.84f},0,1.3f,{0,0},1},
  {{-4.1f,-8},{1,0.84f},1.3f,2.6f,{0,0},1},
  {{4.1f,8},{1,0.84f},1.3f,2.6f,{0,0},1},
  {{4.5f,-8.75f},{1.3f,2.2f},0,3.6f,{0,0},0},
  {{-4.5f,8.75f},{1.3f,2.2f},0,3.6f,{0,0},0},
  {{0,-15},{6.2f,0.76f},0,3.65f,{0,0},3},
  {{0,15},{6.2f,0.76f},0,3.65f,{0,0},3},
  {{4.6f,-13.75f},{1.15f,0.55f},0,1.24f,{0,0},1},
  {{-4.6f,13.75f},{1.15f,0.55f},0,1.24f,{0,0},1},
  {{-10.4f,-10.6f},{1.4f,2.5f},0,2.6f,{0,0},6},
  {{10.4f,10.6f},{1.4f,2.5f},0,2.6f,{0,0},6},
  {{-12.7f,-11.6f},{0.9f,1},0,1.28f,{0,0},1},
  {{12.7f,11.6f},{0.9f,1},0,1.28f,{0,0},1},
  {{-8.9f,-16.4f},{0.9f,1.7f},0,1.3f,{0,0},1},
  {{8.9f,16.4f},{0.9f,1.7f},0,1.3f,{0,0},1},
  {{12.3f,-12.1f},{1.4f,4.3f},0,5.1f,{0,0},0},
  {{-12.3f,12.1f},{1.4f,4.3f},0,5.1f,{0,0},0},
  {{9.6f,-11.9f},{1.3f,0.45f},2.85f,4.1f,{0,0},2},
  {{-9.6f,11.9f},{1.3f,0.45f},2.85f,4.1f,{0,0},2},
  {{8,-11.9f},{0.3f,0.45f},0,4.1f,{0,0},11},
  {{-8,11.9f},{0.3f,0.45f},0,4.1f,{0,0},11},
  {{15.7f,-5.4f},{1.4f,0.6f},1.32f,2.8f,{0,0},14},
  {{-15.7f,5.4f},{1.4f,0.6f},1.32f,2.8f,{0,0},14},
  {{14,-5.4f},{0.4f,0.6f},0,2.8f,{0,0},11},
  {{-14,5.4f},{0.4f,0.6f},0,2.8f,{0,0},11},
  {{17.45f,-5.4f},{0.35f,0.6f},0,2.8f,{0,0},11},
  {{-17.45f,5.4f},{0.35f,0.6f},0,2.8f,{0,0},11},
  {{-15.4f,-4},{1.4f,1},0,1.25f,{0,0},1},
  {{15.4f,4},{1.4f,1},0,1.25f,{0,0},1},
  {{0,-26},{8.8f,1.3f},0,5.4f,{0,0},0},
  {{0,26},{8.8f,1.3f},0,5.4f,{0,0},0},
  {{12,-26},{0.82f,2.9f},0,2.75f,{0,0},3},
  {{-12,26},{0.82f,2.9f},0,2.75f,{0,0},3},
  {{-12.8f,-22},{3,0.7f},0,1.3f,{0,0},1},
  {{12.8f,22},{3,0.7f},0,1.3f,{0,0},1},
  {{19.5f,-22},{1.35f,4.6f},0,6.65f,{0,0},0},
  {{-19.5f,22},{1.35f,4.6f},0,6.65f,{0,0},0},
  {{22.7f,-24},{1.86f,0.7f},0,2.55f,{0,0},2},
  {{-22.7f,24},{1.86f,0.7f},0,2.55f,{0,0},2},
  {{18.6f,-9},{0.8f,5.6f},0,5.6f,{0,0},0},
  {{-18.6f,9},{0.8f,5.6f},0,5.6f,{0,0},0},
  {{18.6f,5},{0.8f,3.7f},0,3.3f,{0,0},3},
  {{-18.6f,-5},{0.8f,3.7f},0,3.3f,{0,0},3},
  {{18.6f,12.4f},{0.8f,2.3f},0,3.3f,{0,0},3},
  {{-18.6f,-12.4f},{0.8f,2.3f},0,3.3f,{0,0},3},
  {{25.95f,5.7f},{1.05f,2.27f},0,1.63f,{0,0},9},
  {{-25.95f,-5.7f},{1.05f,2.27f},0,1.63f,{0,0},9},
  {{21.4f,15.8f},{1.31f,1.1f},0,1.3f,{0,0},1},
  {{-21.4f,-15.8f},{1.31f,1.1f},0,1.3f,{0,0},1},
  {{26.4f,-13},{1.2f,2.5f},0,2.64f,{0,0},6},
  {{-26.4f,13},{1.2f,2.5f},0,2.64f,{0,0},6}
}};
inline constexpr std::array<Vec,8> kStartsPv0{{{-5.4f,-31},{-1.8f,-32},{1.8f,-32},{5.4f,-31},{-12,-32},{12,-32},{-4,-20},{4,-20}}};
inline constexpr std::array<Volume,43> kSolidsPv1{{
  {{0,0},{6,3.2f},2.65f,3,{0,0},4},
  {{0,0},{0.65f,1.35f},0,2.65f,{0,0},11},
  {{0,0},{0.88f,1.04f},3,4.3f,{0,0},1},
  {{4.8f,0},{1.2f,3.2f},0,2.65f,{0,0},3},
  {{-4.8f,0},{1.2f,3.2f},0,2.65f,{0,0},3},
  {{2.8f,-3},{0.92f,0.2f},0,2.65f,{0,0},2},
  {{-2.8f,3},{0.92f,0.2f},0,2.65f,{0,0},2},
  {{0.1f,-3},{1.75f,0.2f},3,4.12f,{0,0},8},
  {{-0.1f,3},{1.75f,0.2f},3,4.12f,{0,0},8},
  {{-4.4f,-3},{1.6f,0.2f},3,4.12f,{0,0},8},
  {{4.4f,3},{1.6f,0.2f},3,4.12f,{0,0},8},
  {{9.5f,0},{3.5f,2.1f},0,1.5f,{-0.42857143f,0},5},
  {{-9.5f,0},{3.5f,2.1f},0,1.5f,{0.42857143f,0},5},
  {{-3,-8},{2.15f,0.84f},0,1.3f,{0,0},1},
  {{3,8},{2.15f,0.84f},0,1.3f,{0,0},1},
  {{-4.1f,-8},{1,0.84f},1.3f,2.6f,{0,0},1},
  {{4.1f,8},{1,0.84f},1.3f,2.6f,{0,0},1},
  {{4.5f,-8.75f},{1.3f,2.2f},0,3.6f,{0,0},0},
  {{-4.5f,8.75f},{1.3f,2.2f},0,3.6f,{0,0},0},
  {{0,-15},{6.2f,0.76f},0,3.65f,{0,0},3},
  {{0,15},{6.2f,0.76f},0,3.65f,{0,0},3},
  {{4.6f,-13.75f},{1.15f,0.55f},0,1.24f,{0,0},1},
  {{-4.6f,13.75f},{1.15f,0.55f},0,1.24f,{0,0},1},
  {{-10.4f,-10.6f},{1.4f,2.5f},0,2.6f,{0,0},6},
  {{10.4f,10.6f},{1.4f,2.5f},0,2.6f,{0,0},6},
  {{-12.7f,-11.6f},{0.9f,1},0,1.28f,{0,0},1},
  {{12.7f,11.6f},{0.9f,1},0,1.28f,{0,0},1},
  {{-8.9f,-16.4f},{0.9f,1.7f},0,1.3f,{0,0},1},
  {{8.9f,16.4f},{0.9f,1.7f},0,1.3f,{0,0},1},
  {{12.3f,-12.1f},{1.4f,4.3f},0,5.1f,{0,0},0},
  {{-12.3f,12.1f},{1.4f,4.3f},0,5.1f,{0,0},0},
  {{9.6f,-11.9f},{1.3f,0.45f},2.85f,4.1f,{0,0},2},
  {{-9.6f,11.9f},{1.3f,0.45f},2.85f,4.1f,{0,0},2},
  {{8,-11.9f},{0.3f,0.45f},0,4.1f,{0,0},11},
  {{-8,11.9f},{0.3f,0.45f},0,4.1f,{0,0},11},
  {{15.7f,-5.4f},{1.4f,0.6f},1.32f,2.8f,{0,0},14},
  {{-15.7f,5.4f},{1.4f,0.6f},1.32f,2.8f,{0,0},14},
  {{14,-5.4f},{0.4f,0.6f},0,2.8f,{0,0},11},
  {{-14,5.4f},{0.4f,0.6f},0,2.8f,{0,0},11},
  {{17.45f,-5.4f},{0.35f,0.6f},0,2.8f,{0,0},11},
  {{-17.45f,5.4f},{0.35f,0.6f},0,2.8f,{0,0},11},
  {{-15.4f,-4},{1.4f,1},0,1.25f,{0,0},1},
  {{15.4f,4},{1.4f,1},0,1.25f,{0,0},1}
}};
inline constexpr std::array<Vec,8> kStartsPv1{{{-3.8f,-19},{3.8f,-19},{-1,-20},{1,-20},{-15,-19},{15,-19},{-2.2f,-12.5f},{2.2f,-12.5f}}};
inline constexpr std::array<Volume,63> kSolidsPv2{{
  {{0,0},{1.7f,1.7f},0,1.12f,{0,0},16},
  {{0,0},{0.8f,0.8f},1.12f,8.6f,{0,0},11},
  {{10,0},{4,6},2.62f,3,{0,0},4},
  {{10,0},{4.4f,6.3f},6.05f,6.45f,{0,0},15},
  {{5.05f,0},{0.95f,2.5f},2.66f,3,{0,0},6},
  {{4.22f,0},{0.12f,2.5f},3,3.94f,{0,0},8},
  {{10,-0.8f},{0.2f,2.1f},0,2.62f,{0,0},3},
  {{8.9f,0.3f},{0.2f,1.95f},3,6.05f,{0,0},3},
  {{13.8f,0},{0.2f,6},0,6.05f,{0,0},0},
  {{6.2f,-4.05f},{0.2f,1.95f},0,6.05f,{0,0},0},
  {{6.2f,4.05f},{0.2f,1.95f},0,6.05f,{0,0},0},
  {{6.2f,0},{0.2f,2.1f},0,1.08f,{0,0},16},
  {{6.2f,0},{0.2f,2.1f},2.21f,2.62f,{0,0},3},
  {{7.4f,-5.82f},{1.4f,0.18f},0,6.05f,{0,0},0},
  {{12.7f,-5.82f},{1.3f,0.18f},3,6.05f,{0,0},0},
  {{8,5.82f},{2,0.18f},0,6.05f,{0,0},0},
  {{13.43f,5.82f},{0.57f,0.18f},0,6.05f,{0,0},3},
  {{11.43f,5.82f},{1.43f,0.18f},5.4f,6.05f,{0,0},3},
  {{11.4f,9},{1.35f,3},0,1.5f,{0,-0.5f},5},
  {{10.1f,-9},{1.27f,3},0,1.5f,{0,0.5f},7},
  {{-8,-1.2f},{2.6f,5.4f},0,5.9f,{0,0},0},
  {{-13.6f,-3.6f},{3,1.1f},0,2.33f,{0,0},3},
  {{-12.2f,3.1f},{1.65f,1.25f},0,1.22f,{0,0},10},
  {{-17,1.25f},{2,0.74f},0,3.3f,{0,0},16},
  {{-17.8f,6.8f},{1.2f,1.65f},0,1.28f,{0,0},13},
  {{-10.1f,8},{2.5f,0.55f},0,3.9f,{0,0},2},
  {{-11.75f,12},{0.62f,3.55f},0,3.6f,{0,0},0},
  {{-8.45f,-10.2f},{3.76f,0.54f},0,3.1f,{0,0},16},
  {{-11.7f,-12},{0.51f,1.35f},0,2.95f,{0,0},16},
  {{-7.3f,-12},{1,1.25f},0,1.3f,{0,0},10},
  {{-4.5f,-11.9f},{0.4f,1.2f},0,2.55f,{0,0},11},
  {{-9,-12},{2.3f,1.5f},2.54f,2.92f,{0,0},6},
  {{-14.4f,-8},{1.08f,2.28f},0,1.32f,{0,0},10},
  {{15.55f,2.5f},{1.52f,0.48f},1.38f,2.85f,{0,0},14},
  {{17.3f,2.5f},{0.3f,0.48f},0,2.85f,{0,0},11},
  {{15.7f,-6},{1.5f,1.3f},0,1.3f,{0,0},13},
  {{8.32f,10.1f},{0.6f,0.6f},0,3.5f,{0,0},11},
  {{15.2f,10.1f},{0.6f,0.6f},0,3.5f,{0,0},11},
  {{11.76f,10.1f},{4.06f,0.6f},3.48f,3.95f,{0,0},12},
  {{0,-13.7f},{5.62f,0.81f},0,3.65f,{0,0},16},
  {{0,13.7f},{5.62f,0.81f},0,3.65f,{0,0},16},
  {{-3.1f,-6.3f},{1.33f,0.84f},0,1.23f,{0,0},13},
  {{3.1f,6.3f},{1.33f,0.84f},0,1.23f,{0,0},13},
  {{2.1f,-9.6f},{1.74f,0.62f},0,2.55f,{0,0},3},
  {{-2.1f,9.6f},{1.74f,0.62f},0,2.55f,{0,0},3},
  {{6.8f,-10.8f},{0.5f,0.5f},0,3.12f,{0,0},11},
  {{-6.8f,10.8f},{0.5f,0.5f},0,3.12f,{0,0},11},
  {{0,-23},{8.18f,1.11f},0,5.95f,{0,0},0},
  {{0,23},{8.18f,1.11f},0,5.95f,{0,0},0},
  {{11.9f,-22.2f},{0.93f,2.44f},0,3.5f,{0,0},3},
  {{-11.9f,22.2f},{0.93f,2.44f},0,3.5f,{0,0},3},
  {{-11,-21.4f},{1.56f,0.91f},0,1.3f,{0,0},1},
  {{11,21.4f},{1.56f,0.91f},0,1.3f,{0,0},1},
  {{18.65f,-16.5f},{1.29f,3.2f},0,6.7f,{0,0},0},
  {{-18.65f,16.5f},{1.29f,3.2f},0,6.7f,{0,0},0},
  {{22.35f,-13.95f},{2.55f,0.56f},0,1.82f,{0,0},16},
  {{-22.35f,13.95f},{2.55f,0.56f},0,1.82f,{0,0},16},
  {{-21.3f,-7.5f},{2.1f,2.74f},0,2.82f,{0,0},3},
  {{21.3f,7.5f},{2.1f,2.74f},0,2.82f,{0,0},3},
  {{20.2f,-1.1f},{0.86f,3.93f},0,1.18f,{0,0},13},
  {{-20.2f,1.1f},{0.86f,3.93f},0,1.18f,{0,0},13},
  {{23,7.14f},{1.56f,2.54f},0,1.3f,{0,0},13},
  {{-23,-7.14f},{1.56f,2.54f},0,1.3f,{0,0},13}
}};
inline constexpr std::array<Vec,8> kStartsPv2{{{-5,-29},{-1.6f,-28},{1.6f,-28},{5,-29},{-14,-28},{14,-28},{-3,-17},{3,-17}}};
inline constexpr std::array<Volume,47> kSolidsPv3{{
  {{0,0},{1.7f,1.7f},0,1.12f,{0,0},16},
  {{0,0},{0.8f,0.8f},1.12f,8.6f,{0,0},11},
  {{10,0},{4,6},2.62f,3,{0,0},4},
  {{10,0},{4.4f,6.3f},6.05f,6.45f,{0,0},15},
  {{5.05f,0},{0.95f,2.5f},2.66f,3,{0,0},6},
  {{4.22f,0},{0.12f,2.5f},3,3.94f,{0,0},8},
  {{10,-0.8f},{0.2f,2.1f},0,2.62f,{0,0},3},
  {{8.9f,0.3f},{0.2f,1.95f},3,6.05f,{0,0},3},
  {{13.8f,0},{0.2f,6},0,6.05f,{0,0},0},
  {{6.2f,-4.05f},{0.2f,1.95f},0,6.05f,{0,0},0},
  {{6.2f,4.05f},{0.2f,1.95f},0,6.05f,{0,0},0},
  {{6.2f,0},{0.2f,2.1f},0,1.08f,{0,0},16},
  {{6.2f,0},{0.2f,2.1f},2.21f,2.62f,{0,0},3},
  {{7.4f,-5.82f},{1.4f,0.18f},0,6.05f,{0,0},0},
  {{12.7f,-5.82f},{1.3f,0.18f},3,6.05f,{0,0},0},
  {{8,5.82f},{2,0.18f},0,6.05f,{0,0},0},
  {{13.43f,5.82f},{0.57f,0.18f},0,6.05f,{0,0},3},
  {{11.43f,5.82f},{1.43f,0.18f},5.4f,6.05f,{0,0},3},
  {{11.4f,9},{1.35f,3},0,1.5f,{0,-0.5f},5},
  {{10.1f,-9},{1.27f,3},0,1.5f,{0,0.5f},7},
  {{-8,-1.2f},{2.6f,5.4f},0,5.9f,{0,0},0},
  {{-13.6f,-3.6f},{3,1.1f},0,2.33f,{0,0},3},
  {{-12.2f,3.1f},{1.65f,1.25f},0,1.22f,{0,0},10},
  {{-17,1.25f},{2,0.74f},0,3.3f,{0,0},16},
  {{-17.8f,6.8f},{1.2f,1.65f},0,1.28f,{0,0},13},
  {{-10.1f,8},{2.5f,0.55f},0,3.9f,{0,0},2},
  {{-11.75f,12},{0.62f,3.55f},0,3.6f,{0,0},0},
  {{-8.45f,-10.2f},{3.76f,0.54f},0,3.1f,{0,0},16},
  {{-11.7f,-12},{0.51f,1.35f},0,2.95f,{0,0},16},
  {{-7.3f,-12},{1,1.25f},0,1.3f,{0,0},10},
  {{-4.5f,-11.9f},{0.4f,1.2f},0,2.55f,{0,0},11},
  {{-9,-12},{2.3f,1.5f},2.54f,2.92f,{0,0},6},
  {{-14.4f,-8},{1.08f,2.28f},0,1.32f,{0,0},10},
  {{15.55f,2.5f},{1.52f,0.48f},1.38f,2.85f,{0,0},14},
  {{17.3f,2.5f},{0.3f,0.48f},0,2.85f,{0,0},11},
  {{15.7f,-6},{1.5f,1.3f},0,1.3f,{0,0},13},
  {{8.32f,10.1f},{0.6f,0.6f},0,3.5f,{0,0},11},
  {{15.2f,10.1f},{0.6f,0.6f},0,3.5f,{0,0},11},
  {{11.76f,10.1f},{4.06f,0.6f},3.48f,3.95f,{0,0},12},
  {{0,-13.7f},{5.62f,0.81f},0,3.65f,{0,0},16},
  {{0,13.7f},{5.62f,0.81f},0,3.65f,{0,0},16},
  {{-3.1f,-6.3f},{1.33f,0.84f},0,1.23f,{0,0},13},
  {{3.1f,6.3f},{1.33f,0.84f},0,1.23f,{0,0},13},
  {{2.1f,-9.6f},{1.74f,0.62f},0,2.55f,{0,0},3},
  {{-2.1f,9.6f},{1.74f,0.62f},0,2.55f,{0,0},3},
  {{6.8f,-10.8f},{0.5f,0.5f},0,3.12f,{0,0},11},
  {{-6.8f,10.8f},{0.5f,0.5f},0,3.12f,{0,0},11}
}};
inline constexpr std::array<Vec,8> kStartsPv3{{{-3.5f,-17},{3.5f,-17},{-1,-18},{1,-18},{-15,-17},{15,-17},{-2,-11.6f},{4.8f,-11.6f}}};
inline constexpr std::array<Court,4> kCourts{{
  {28,36,kSolidsPv0,kStartsPv0},
  {18,22,kSolidsPv1,kStartsPv1},
  {25,32,kSolidsPv2,kStartsPv2},
  {19,20,kSolidsPv3,kStartsPv3}
}};
}  // namespace ac::remix
