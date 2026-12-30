#pragma once
#include "remix/input.hpp"
#include <deque>
#include <vector>

namespace ac::remix {

constexpr int kRewind = kHz / 5;
struct History {
  struct Pose { Tick time = 0; Vec at{}; float height = 0; bool crouched = false;
    float eye() const { return height+(crouched?kLowEye:kStandEye); }
  };
  std::array<Pose, kRewind + 1> samples{};
  void record(Tick now, Vec at, float height = 0, bool low=false) { samples[now % samples.size()] = {now, at, height,low}; }
  Pose past(Tick now, Tick seen, Vec at, float height = 0, bool low=false) const {
    const Pose fallback{now, at, height,low};
    if (seen == 0 || seen >= now) return fallback;
    const Tick when = now - std::min<Tick>(now - seen, kRewind);
    const auto& p = samples[when % samples.size()];
    return p.time == when ? p : fallback;
  }
  Vec rewind(Tick now, Tick seen, Vec fallback) const {
    return past(now, seen, fallback).at;
  }
};
enum class Breed { Wool, Ram, Runner, Tank, Spitter, Boss, Copper, Silver, Gold, Platinum, Palladium, Iridium };
enum class Intent { Chase, Windup, Rush, Dizzy, Cast, Leap, Burrow };
struct WeakPart {
  Vec at{};
  float height = 0;
  int hp = 0;
  History history{};
};
struct Barrier {
  int hp = 0, maximum = 0, participants = 0, durability = 0;
  std::array<WeakPart,4> parts{};
  int hit(int slot, int amount, int part = -1);
  int half(int slot) { return hit(slot, maximum / 2); }
  void scale(int online, int difficulty);
};
struct Link {
  Vec at{};
  History history{};
  int wear=0;
};
struct Sheep {
  int id = 0;
  Breed breed = Breed::Wool;
  int bossId = 0;
  Vec at{}, heading{0, -1}, impulse{}, target{};
  int hp = 80, maxHp = 80;
  float radius = kWoolRadius, speed = 2.4f;
  int elite = 0, timer = 0, cooldown = 0, slow = 0, burn = 0, mark = 0;
  int killer = -1, flashes = 0, freeze = 0, burnOwner = -1;
  Tick rammed = 0;
  bool shielded = false, escort = false;
  Barrier barrier{};
  int exposed = 0;
  // A chain occupies one AI slot. Only the 24 segments own rewind data.
  std::vector<Link> links;
  std::vector<Vec> trail;
  int firstLink=0, focus=-1, originalHealth=0;
  int jointHealth() const { return std::max(1,(originalHealth*kCutPercent+99)/100); }
  bool canCut(int i) const {
    return i>=kMinLinks && i+kMinLinks<=static_cast<int>(links.size());
  }
  Vec landing{};
  int rally = 0, volley = 0, skill = 0;
  int bounce = 0, contacts = 0, chargeTarget = -1;
  Intent state = Intent::Chase;
  History history{};
  bool king() const { return boss() && bossId>=6 && bossId<12; }
  bool worm() const { return boss() && bossId>=12; }
  bool pig() const { return breed >= Breed::Copper; }
  const PigSpec& pigSpec() const { return kPigs[static_cast<int>(breed)-static_cast<int>(Breed::Copper)]; }
  bool charger() const { return breed==Breed::Ram || breed==Breed::Copper || breed==Breed::Boss; }
  bool buried() const { return state==Intent::Burrow; }
  float lift() const {
    return state==Intent::Leap ? std::sin(static_cast<float>(timer)*kRad*6.f)*2.15f : 0.f;
  }
  bool boss() const { return breed == Breed::Boss; }
  float centerY() const { return boss()?kBossShapes[bossId].center:radius * 1.15f; }
};
struct Tuning {
  float speed = 1, damage = 1, reload = 1, rate = 1, critical = 1.6f;
  float knockback = 1, spread = 1;
  int energyRate = 100;
  int dashCooldown = kDashCooldown, dashTicks = kDashTicks, rageTicks = kSkillTicks;
  int chain = 0, burn = 0, slow = 0, pierce = 0, heal = 0, onDash = 0;
  std::array<int, 3> capacity{12, 30, 6};
  std::array<float, 3> gunDamage{1,1,1}, interval{1,1,1}, reloadTime{1,1,1}, dispersion{1,1,1};
  bool quickDraw = false, opening = false, extend = false, kindle = false;
  bool focus = false, mark = false, refund = false, switchPower = false, exploit = false;
};
struct Hit {
  int id = 0, amount = 0;
  bool critical = false, killed = false, weakKill = false;
  Vec at{};
  bool technique = false;
};
// One firing event carries every pellet's first visible impact. Extra rays
// have no separate trigger, ammunition cost, sound, or recoil.
struct Impact {
  Vec at{};
  float height = 0;
  bool solid = false;
};
struct ShotPattern {
  float height = 0;
  int count = 0;
  std::array<Impact, 8> extra{};
  int step = 0;
};
struct Ray {Vec dir{}; float slope=0, stop=0;};
struct Shot {
  int weapon = 0;
  Vec start{}, end{};
  std::vector<Hit> hits;
  float endHeight = -1.f;
  ShotPattern pattern{};
  bool precise = false, cleave = false, relay = false;
  // PvP tests these rays only after all players have moved this tick.
  std::array<Ray,9> rays{};
  float eye=0;
  Tick seen=0;
  bool counter=false;
};

struct Recoil {
  float pitch = 0, yaw = 0, bloom = 0, motion = 0;
  int quiet = 0, next = 0;
  void settle(const GunPattern& pattern, const Controls& input, bool dashing);
  void kick(int weaponId, bool aimed, int sustained, float stability=1.f);
};
struct Fighter {
  Vec at{}, dashDir{}, force{};
  float yaw = 0, pitch = 0;
  int hp = 100, maxHp = 100, shield = 0;
  int dash = 0, dashLock = 0, immune = 0, rage = 0, fury = 0;
  // Wire names are stable. Rage is energy, fury is the remaining role skill.
  int energyRemainder = 0, styleLock = 0, steady = 0;
  int lastHitGun = -1, lastFired = -1, skillAge = 0, extension = 0;
  void addEnergy(int points);
  void earnStyle();
  void skillStep(const Controls& input);
  bool active(int hero) const { return fury>0 && role==hero; }
  int bound = 0;  // Stops locomotion only. Firing and turning still work.
  int air = 0, owner = -1, refundHits = 0;
  bool aimed = false, switched = false;
  float height = 0, vertical = 0;
  bool grounded = true, crouched = false, tucked = false, competitive = false;
  int landing = 0;
  float eye() const { return height+(crouched?kLowEye:kStandEye); }
  float torso() const { return height+(crouched?.73f:1.1f); }
  void land(float y=0) {
    height=y; vertical=0; grounded=true; crouched=tucked=false; air=landing=0;
  }
  void climb(const Arena& arena, Vec delta, bool low);
  Recoil recoil{};
  float cone(bool afterShot = false) const;
  int role = 0, parry = 0, parryLock = 0, stagger = 0, riposte = 0;
  int combo = 0, comboTime = 0, sustained = 0, streakTime = 0;
  float bladeReach = 0, hammerReach = 0, partDamage = 1;
  float followup = 1, armorPower = 1;
  int meleeHeal = 5;
  int upgrades = 0, secondSeries = 0;
  int weaponId(int slot) const { return kLoadouts[role][slot]; }
  const Weapon& spec(int slot) const {
    const int base = weaponId(slot);
    if (!(upgrades & (1 << slot))) return kWeapons[base];
    return kUpgrades[base + ((secondSeries & (1 << slot)) ? kWeapons.size() : 0)];
  }
  bool melee() const { return role == 2 && gun != 0; }
  bool shellLoad() const { return spec(gun).pellets > 1; }
  bool automatic() const { return weaponId(gun) == 1 || weaponId(gun) == 3 || weaponId(gun) == 8; }
  int baseReserve(int slot) const {
    const int n = spec(slot).reserve;
    return n > 0 && role == 1 ? n * 5 / 4 : n;
  }
  void choose(int id);
  int gun = 1, reload = 0, cooldown = 0, shots = 0, hits = 0, damage = 0, kills = 0;
  std::array<int, 3> ammo{}, reserve{}, recovery{};
  Tuning tune{};
  History history{};
  std::deque<Action> clicks;
  Fighter();
  bool startReload();
  bool press(const Action& action);
  void walk(const Controls& input, const Arena& arena, float speedScale = 1);
  std::optional<Shot> step(Tick now, const Controls& input, const Arena& arena,
                           std::span<Sheep> herd, float speedScale = 1);
  void reward();
  void hurt(Sheep& sheep, int amount, bool critical, Shot& report, int part = -1, bool technique = false);
 private:
  Shot swing(Tick now, const Action& action, const Arena& arena, std::span<Sheep> herd);
  Shot shoot(Tick now, const Action& action, const Arena& arena, std::span<Sheep> herd);
};
}  // namespace ac::remix
