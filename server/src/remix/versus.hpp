#pragma once
#include "remix/run.hpp"
#include <deque>

namespace ac::remix {

constexpr int kSeats=8;
struct Contribution { Tick at; int attacker,amount; };
struct Duelist : Member {
  bool departed=false;
  int side=0,swap=-1,pingMs=0;
  int life=0,respawn=0,shieldClock=0,marked=0;
  int deaths=0,assists=0,streak=0,best=0;
  int killer=-1,cause=0,taken=0,dealt=0;
  Tick born=0;
  float castYaw=0;
  Vec contact{};
  float contactY=0;
  std::deque<Contribution> receipts;
};
struct Frag {
  Tick serial=0,tick=0;
  int attacker=0,victim=0,weapon=0,assists=0,streak=0;
  bool head=false;
};
struct TeamPing { int life=0,owner=0; Vec at{}; float y=0; };
struct StrikeReport {
  int source,target,amount,weapon;
  bool head;
  Vec at;
  float y;
};
struct Versus {
  std::array<Duelist,kSeats> players{};
  Phase phase=Phase::Lobby;
  int host=0,map=0,size=0,timer=0,elapsed=0;
  int winner=-1; // 0 red, 1 blue, 2 draw
  bool extra=false,forfeit=false;
  Tick now=0,epoch=1,instance=0,runId=0,eventId=0,revision=1,serial=0;
  std::array<int,2> score{};
  std::array<TeamPing,2> pings{};
  std::deque<Event> events;
  std::deque<Frag> feed;
  std::vector<StrikeReport> damage;
  int target() const {return size*kPvKillsPerPlayer;}
  const Court& layout() const {return kCourts[map*2+(size<=2?1:0)];}
  Arena arena() const {return layout().arena();}
  // Preserve the ordered input stream across deaths but invalidate every old
  // edge and movement sample, including a click retransmitted after respawn.
  Tick inputEpoch(int slot) const {return (epoch<<8)|static_cast<Tick>(players[slot].life);}
  int people(int side=-1,int role=-1) const;
  int add(std::string name);
  void remove(int slot);
  void step();
  void action(int slot,const Action& a);
  void begin();
  void finish(int side,bool left=false);
  void battle();
  void spawn(int slot,bool initial);
  void resolve();
  void emit(Fx kind,int slot,Vec at={},Vec dest={},int amount=0,int flags=0);
  void attack(int slot,Shot& shot);
  void skill(int slot,float yaw,bool first);
  void slash(int slot,Vec origin,Vec axis,bool first);
 private:
  void change(Phase next,int ticks=0);
  void reselect();
  void swapSide(int slot,int targetSlot);
  void clearReady();
  bool balanced() const;
  bool allReady() const;
  void pickHost();
  void resetScore(Duelist& p);
};
Writer rosterPacket(const Versus& game,Token key);
Writer versusPacket(const Versus& game,Token key,int slot);
Writer eventPacket(const Versus& game,Token key);
}  // namespace ac::remix
