#pragma once
#include "remix/combat.hpp"
#include "remix/path.hpp"
#include "remix/wire.hpp"
#include <array>
#include <string>
#include <vector>

namespace ac::remix {

enum class Mode { Ranch, Tour, Cull, Hold, Escort, Evac, Endless, Challenge, Versus };
enum class Goal { Cull, Captain, Hold, Escort, Evac, King };
enum class Phase { Lobby, Loading, Fight, Draft, Vote, Result, Opening };
enum class Result { None, Victory, Defeat, Time, Lost, Evacuated };
enum class Fx { Shot, Damage, Dodge, Roar, Hit, Heal, Ping, Charge, Crash, Tool, Hazard, Pickup, Pulse, Shatter, Canister, Swing, Deflect, Stagger, Ability, Snort, Split };
struct Event {
  Tick id = 0, tick = 0;
  Fx kind{};
  int slot = 0, amount = 0, flags = 0;
  Vec at{}, dest{};
  ShotPattern pattern{};
};
enum School { Hunt, Surge, Frost, Aid };
// Temporary choices follow the permanent ids on the wire, never in the save mask.
enum class Tactic { None, Assault, Regen, Tools, Ready, Fortify, Agility };
static_assert(static_cast<int>(Tactic::Agility)==kTactics && kCards==24);
struct Build {
  Tactic tactic = Tactic::None;
  int primary = -1, secondary = -1;
  bool halfway = false;
  int hunt = 0, surge = 0, frost = 0, emergency = 0, echo = 0;
  Vec origin{};
  bool has(int school) const { return primary==school || secondary==school; }
};
struct Member {
  Build build{};
  int count(int school) const;
  bool tier(int school,int step) const {
    return build.primary==school && ((step==0 && build.halfway) || count(school)>=kThresholds[step]);
  }
  bool wantsOut = false, backToLobby = false;
  bool present = false, online = false, ready = false, loaded = false, selfSave = true;
  Tick heard = 0;
  std::string name;
  Inbox input{};
  Fighter body{};
  std::array<int,3> offer{};
  int loot = -1, channel = 0, bounce = 0;
  int choice = -1, vote = -1, revive = 0, target = -1, rescues = 0;
  int tool = 0, toolLock = 0, pingLock = 0, lastHit = 0;
  std::uint32_t cards = 0;
  int contract = 0, mods = 0, relics = 0, lastRelic = -1, bonus = 0;
  int role = 0, skin = 0, title = 0, weakKills = 0, breaks = 0;
  // FieldKit preserves the 3.2 low bits. Bits 7/8 extend suit/gadget and
  // bits 9..11 choose the second weapon series per upgraded slot.
  int kit = 0, gadgetUses = 0, gadgetLock = 0;
  static int gadgetId(int value) { return ((value >> 5) & 3) | ((value >> 6) & 4); }
  int gadget() const { return gadgetId(kit); }
  static bool validKit(int value) {
    if (value < 0 || value >= 4096) return false;
    const int suit = (value & 3) | ((value >> 5) & 4);
    const int upgrades = (value >> 2) & 7, second = value >> 9;
    return suit <= 6 && gadgetId(value) <= static_cast<int>(kGadgetAmounts.size()) &&
           (second & ~upgrades) == 0;
  }
  bool carrying = false, justFailed = false;
  std::array<int,2> stationLock{};
  bool endured = false;
  int mod(int gun) const { return (mods >> (gun * 2)) & 3; }
  bool card(int i) const { return (cards & (1u << i)) != 0; }
  bool relic(int i) const { return (relics & (1 << i)) != 0; }
  int rescueTicks() const { return (card(13) ? 2 : 3) * kHz; }
  void configure(int option);
  void equip(int slot);
  void discover(int relic);
  void stock(int rifle, int shell);
};
struct AmmoPack {
  Vec at{};
  bool large = false;
  int collected = 0;
  int life = 45 * kHz;
};
constexpr int kMaxPacks = 24;
struct Canister {
  Vec at{}, velocity{};
  float y = 0, vy = 0;
  int owner = -1, life = 0;
};
struct Hazard {
  int kind = 0;
  Vec at{}, dir{};
  float radius = 0;
  int life = 0, delay = 0, damage = 0;
};
// One cast belongs to the encounter, even when a worm has four heads.
// age=0 is idle. The first active tick is 1. The last tick is length().
struct Signature {
  int age = 0, wait = 2*kHz, mask = 0, hits = 0, goal = 0;
  bool fierce = false, broken = false;
  Vec center{};
  float yaw = 0, span = 0;
  std::array<Vec,4> points{};
  std::array<int,4> gauge{}, struck{};
  int beat(int id) const { return std::max(0, age-1-kCastTimes[id].lead)/kCastTimes[id].beat; }
  int time(int id) const { return age-1-kCastTimes[id].lead-beat(id)*kCastTimes[id].beat; }
};
struct Run {
  Mode mode = Mode::Ranch;
  Phase phase = Phase::Lobby;
  Result result = Result::None;
  Goal goal = Goal::Cull;
  int map = 0, difficulty = 1, host = 0, team = 0;
  int route = 0;
  int stage = 0, wave = 1, timer = 0, elapsed = 0, played = 0;
  int quota = 0, spawned = 0, slain = 0, nextSheep = 1, bossHp = 0, bossMax = 0;
  int progress = 0, required = 0, integrity = 100, carried = 0, score = 0;
  int picked = 0, formations = 0, escorts = 0;
  int sector = 0;
  // -1 selects the arena's original sheep. Active overrides never change the arena.
  int selectedBoss = -1;
  int rotation = 0;
  int routeBoss(int side) const {
    const int act=stage/2, arenaId=act+side*3;
    if(act==0) return arenaId+((rotation&1)==side?6:0);
    if(act==2) return ((rotation>>1)&1)==side ? 12+(rotation/8)%3 : arenaId+((rotation&4)?6:0);
    return arenaId;
  }
  int bossId() const { return selectedBoss < 0 ? map : selectedBoss; }
  std::array<int,kBossCount> defeated{};
  std::array<int,2> canLocks{};
  std::array<Canister,4> cans{};
  bool story() const { return mode == Mode::Ranch || mode == Mode::Tour; }
  bool transporting() const { return mode == Mode::Tour && goal == Goal::Evac && picked == 15 && sector == 0; }
  void resupply(int rifle, int shield);
  Sheep* leader();
  const Sheep* leader() const;
  void guards();
  void regroup();
  void weakParts(Sheep& boss);
  void canisters();
  void throwCan(int slot, const Action& action);
  bool usesCans() const { return bossId()==2 || bossId()==3 || bossId()==8; }
  bool shieldCrash(Sheep& boss, Vec edge, int slot);
  void endless();
  bool evacuating() const;
  Vec objective{}, ping{};
  int pingTime = 0, pingOwner = 0, cooling = 0;
  bool contested = false;
  int combo = 0, chainClock = 0, incident = 0;
  Tick now = 0, epoch = 1, instance = 0, runId = 0, eventId = 0;
  std::uint32_t seed = 1;
  bool paused = false, local = false, grouped = false;
  std::array<Member, 4> players{};
  std::array<Paths,2> paths{};
  std::vector<Sheep> herd;
  std::vector<Hazard> hazards;
  Signature cast{};
  bool watching(int slot, const Sheep& boss) const;
  void signatureStep();
  void startSignature(Sheep& boss, int target);
  void resolveSignature(Sheep& boss);
  void contest(Sheep& boss);
  int ordinaryKills = 0;
  std::deque<AmmoPack> packs;
  void dropAmmo(const Sheep& sheep);
  void supplies(int slot);
  std::deque<Event> events;

  const MapInfo& layout() const { return kMaps[map]; }
  Arena arena() const { return {layout().limit, layout().solids, {}, kTravelStep}; }
  Arena movement(int slot, std::span<Disc> buffer) const;
  Vec cartAxis() const;
  struct MovingBody {
    Vec pivot, axis;
    float low, high, radius;
    Vec nearest(Vec p) const {
      return pivot + axis * std::clamp((p-pivot).dot(axis),low,high);
    }
    bool touches(Vec p,float r) const {
      // Movement leaves a fraction of a millimetre of separation.
      return (p-nearest(p)).len() <= r+radius+.002f;
    }
  };
  std::array<MovingBody,2> movingBodies() const;
  void pushAside(Vec& at, float radius, Vec center, float margin, int slot);
  int people(bool connected = false) const;
  int add(std::string name);
  void remove(int slot);
  int random(int bound);
  void change(Phase next, int ticks = 0);
  void configureRoom(int selection);
  void resetMatch();
  void returnToLobby();
  void begin();
  void advance();
  void load();
  void fight();
  void complete();
  void finish(Result why);
  void apply(int slot, int card);
  void action(int slot, const Action& a);
  void step();
  void playerStep(int slot);
  void reportHits(int slot, const Shot& report);
  void pulseSkill(int slot, float yaw, bool first);
  void cutLine(int slot, Vec origin, Vec axis, bool first);
  void rescue(int slot);
  void rewardStage();
  void offer(Member& p);
  void advanceBuilds();
  void trigger(int slot, const Shot& shot);
  void shock(int slot, Vec at, bool echo);
  void frost(int slot, Vec at);
  void shelter(int slot, bool emergency);
  void useTool(int slot);
  void useGadget(int slot);
  void ram(int slot);
  bool deflect(int slot, Sheep& s);
  void failParry(int slot);
  void parryStep();
  void eliteStep(Sheep& s, int target);
  void impact(int slot, Sheep& s, int damage);
  void wound(int slot, int damage, Vec source, Vec impulse = {});
  void event(Fx kind, int slot, Vec at, Vec dest = {}, int amount = 0, int flags = 0);
  void spawn(Breed breed, Vec position);
  void enemies();
  void attack(Sheep& sheep, int target);
  bool pigAttack(Sheep& s, int slot, bool clear);
  bool roomForAttack(bool ranged) const;
  Breed pickEnemy(int roll) const;
  void warn(Hazard h) { if (hazards.size()<28) hazards.push_back(h); }
  void kingCharge(Sheep& s, int slot);
  void growWorm(Sheep& s);
  void followWorm(Sheep& s);
  void splitWorms();
  void wormStep(Sheep& s, int slot);
  int wormTarget(const Sheep& s) const;
  void hazardsStep();
  void mechanisms();
  void carnival();
  void hold();
  void escort();
  void evacuate();
  void volcano();
  void market();
  void pinball();
  void station();
  bool frozen(Vec at) const {
    return map == 3 && layout().special(at);
  }
  int lastStage() const;
  void objectiveStep();
  bool bossRound() const { return goal == Goal::Captain || goal == Goal::King; }
  int nearest(Vec position) const;
  bool allReady() const;
};
}  // namespace ac::remix
