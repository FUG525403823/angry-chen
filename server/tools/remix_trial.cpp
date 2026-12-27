// Native, deterministic black-box playthroughs of the production Run. Only lobby
// options, the seed, join and player inputs are supplied. No server-side cheats.
#include "remix/service.hpp"
#include <algorithm>
#include <chrono>
#include <cmath>
#include <cstdio>
#include <cstdlib>
#include <string_view>
#include <vector>

namespace {
using namespace ac::remix;
struct Trial {
  Run run;
  int route = 0, exitAfter = 1, hero = 0, pistolShots = 0, shieldTicks = 0, shieldStarts = 0;
  bool shielding = false;
  std::size_t peak = 0;
  std::array<Tick,4> seq{};
  std::vector<int> micros;
  std::uint32_t snapshots = 0;
  std::uint64_t bytes = 0;
  bool completed = false;

  void press(int slot, Op op, int value = 0) {
    auto& q = run.players[slot].input;
    const auto c = q.controls;
    q.receive({++seq[slot],run.now,run.epoch,op,value,c.yaw,c.pitch,c.x,c.z});
  }
  const Sheep* threat(const Fighter& f, int slot) const {
    const Sheep* target = nullptr;
    float best = 1e6f;
    for (const auto& s:run.herd) {
      if (s.hp<=0) continue;
      const Vec gap = s.at-f.at;
      const float dist=gap.len();
      const float slope=(s.radius*1.63f-1.55f-f.height)/std::max(.01f,dist);
      bool clear = run.arena().trace(f.at,gap.unit(),dist,1.55f+f.height,slope) >= dist-.01f;
      float cost = dist + (clear ? 0 : 80) + (s.boss() && dist>5 ? 5.f : 0.f);
      if(s.escort) cost *= .65f;
      if (run.goal==Goal::Escort && (s.at-run.objective).len()<2.5f) cost*=.2f;
      if (s.id%run.team==slot) cost*=.91f;
      if(cost<best) { best=cost;target=&s; }
    }
    return target;
  }
  static int axis(float n) { return n>.4f ? 1 : n<-.4f ? -1 : 0; }
  void pilot(int slot) {
    auto& r=run;
    auto& p=r.players[slot];
    auto& f=p.body;
    p.heard=r.now;
    auto& q=p.input;
    Controls c{r.now+1,r.now};
    if (r.phase!=Phase::Fight) {
      q.sample(c,r.now);
      if (r.phase==Phase::Lobby) {
        press(slot,Op::Loadout,96+hero);
        press(slot,Op::Ready,1);
      }
      if (r.phase==Phase::Loading) press(slot,Op::Loaded);
      if (r.phase==Phase::Draft) press(slot,Op::Pick,(r.stage+slot)%3);
      if (r.phase==Phase::Vote) press(slot,Op::Vote,(route>>(r.stage/2))&1);
      return;
    }
    if (f.hp<=0) { c.held=Use;q.sample(c,r.now);return; }
    const Sheep* focus=threat(f,slot);
    Vec walk{};
    bool aim=false;
    if(focus) {
      const auto off=focus->at-f.at;
      const float d=off.len();
      c.yaw=off.yaw();
      c.pitch=std::clamp(std::atan2(focus->radius*1.61f-1.55f-f.height,d)/kRad,-81.f,81.f);
      aim=r.arena().trace(f.at,off.unit(),d,1.55f+f.height,std::tan(c.pitch*kRad))>=d-.02f;
      if(!aim || d>21) walk=(r.paths[0].next(f.at,focus->at)-f.at).unit();
      else walk=off.unit() * (d<4 ? -1.f : d>13 ? .7f : 0.f)
              +off.unit().right()*(((r.elapsed/142+slot)%2==0) ? .84f : -.84f);
    }
    if(focus && f.melee()) {
      const auto delta=focus->at-f.at;
      const float d=delta.len();
      const float range=f.spec(f.gun).range+focus->radius;
      if(!aim || d>range-.55f) walk=(r.paths[0].next(f.at,focus->at)-f.at).unit();
      else walk={};
      aim=aim && d<=range;
    }
    if(r.goal==Goal::Hold || r.goal==Goal::Escort || r.goal==Goal::Evac) {
      Vec dest=r.objective;
      if (r.goal==Goal::Escort || r.transporting()) dest.z+=r.goal==Goal::Escort && r.sector ? 1.75f:-1.75f;
      if (r.goal==Goal::Evac && r.picked!=15) {
        for (int j=0;j<4;++j) {
          int cache=(slot+j)%4;
          if (!(r.picked&(1<<cache))) { dest=r.layout().nodes[cache+1];break; }
        }
        c.held|=Use;
      } else dest=dest+forward(static_cast<float>(slot*90))*1.16f;
      walk=(dest-f.at).len()>.93f ? (r.paths[0].next(f.at,dest)-f.at).unit() : Vec{};
    }
    for(const auto& mate : r.players) if(mate.present && mate.body.hp==0) {
      if((mate.body.at-f.at).len()<2.6f) { c.held|=Use;walk={}; }
      else if (slot==0 || r.team==2) walk=(r.paths[0].next(f.at,mate.body.at)-f.at).unit();
      break;
    }
    if (walk.len()>.1f) {
      c.x=axis(walk.unit().dot(forward(c.yaw).right()));
      c.z=axis(walk.unit().dot(forward(c.yaw)));
      c.held|=Sprint;
    }
    if (aim && f.automatic()) c.held|=Automatic;
    if (aim && hero==3) c.held|=Aim;
    q.sample(c,r.now);
    if (p.toolLock==0 && f.hp<=63) press(slot,Op::Tool);
    if (f.rage>=100 && focus) press(slot,Op::Rage);
    if (f.melee()) {
      if (focus && f.gun==1 && !f.parryLock && (focus->boss() || focus->breed==Breed::Ram)) {
        const float gap=(focus->at-f.at).len()-focus->radius-.73f;
        if ((focus->state==Intent::Windup && focus->timer<=4 && gap<1.9f) ||
            (focus->state==Intent::Rush && gap<2.55f)) press(slot,Op::Parry);
      }
      int nearby=0;
      for (const auto& enemy:r.herd) if ((enemy.at-f.at).len()<=3.5f) ++nearby;
      const int weapon=nearby>=3 && !(focus && focus->boss()) ? 2 : 1;
      if (f.gun!=weapon && !f.cooldown) press(slot,Op::Switch,weapon);
      else if (aim && !f.cooldown && !f.parry && !f.stagger) press(slot,Op::Fire);
      if (r.mode==Mode::Endless && r.wave>exitAfter) press(slot,Op::Extract,1);
      return;
    }
    if (focus && focus->state==Intent::Windup && focus->timer==8 && f.dashLock==0) press(slot,Op::Dash);
    if (f.ammo[f.gun]==0 && f.reserve[f.gun]==0) press(slot,Op::Switch,0);
    else if (f.gun==0 && f.reserve[1]>20) press(slot,Op::Switch,1);
    else if (!f.reload && !f.ammo[f.gun]) press(slot,Op::Reload);
    else if (aim && !f.automatic() && !f.cooldown && !f.reload) press(slot,Op::Fire);
    if(r.mode==Mode::Endless && r.wave>exitAfter) press(slot,Op::Extract,1);
  }
  bool play(Mode mode,int map,int team,int difficulty,int seed) {
    run.mode=mode;run.map=map;run.difficulty=difficulty;run.seed=static_cast<unsigned>(seed)|1u;
    for(int i=0;i<team;++i) run.add("Squad");
    int cap=(mode==Mode::Endless ? 200*exitAfter+90 : mode==Mode::Tour ? 1300 : mode==Mode::Ranch ? 400 : 250)*kHz;
    while (run.phase!=Phase::Result && cap-->0) {
      for (int i=0;i<team;++i) pilot(i);
      const auto start=std::chrono::steady_clock::now();
      run.step();
      if (hero==2) for(int i=0;i<team;++i) if(run.players[i].body.gun==0) ++pistolShots;
      if (const auto* boss=run.leader();boss && boss->shielded) {
        if (!shielding) ++shieldStarts;
        shielding=true;
        ++shieldTicks;
      } else shielding=false;
      if (std::getenv("AC_TRIAL_TRACE") && run.phase==Phase::Fight && run.now%50==0 && (run.timer<450 || std::getenv("AC_TRIAL_ALL"))) {
        std::printf("frame=%u stage=%d left=%d herd=%zu progress=%d\n",run.now,run.stage,run.timer,run.herd.size(),run.progress);
        for (const auto& s:run.herd) std::printf(" unit=%d at %.2f %.2f target %.2f %.2f hp=%d size=%.2f state=%d\n",s.id,s.at.x,s.at.z,s.target.x,s.target.z,s.hp,s.radius,static_cast<int>(s.state));
        for(int k=0;k<team;++k){
          const auto& p=run.players[k].body; const auto& c=run.players[k].input.controls;
          std::printf(" seat=%d at %.2f %.2f hp=%d shots=%d held=%d controls=%d %d\n",k,p.at.x,p.at.z,p.hp,p.shots,c.held,c.x,c.z);
        }
      }
      if (run.now%2==0) {
        auto account=[&](const Writer& packet) {
          peak=std::max(peak,packet.bytes.size());
          bytes+=packet.bytes.size();++snapshots;
        };
        for (int i=0;i<team;++i) {
          account(statePacket(run,11,i)); account(herdPacket(run,11));
          if (!run.events.empty() && run.events.back().tick+14>=run.now) account(eventPacket(run,11));
        }
      }
      const auto dt=std::chrono::steady_clock::now()-start;
      micros.push_back(static_cast<int>(std::chrono::duration_cast<std::chrono::microseconds>(dt).count()));
      for (const auto& p : run.players)
        if (p.present && (!std::isfinite(p.body.at.x) || !std::isfinite(p.body.at.z) ||
            !run.arena().free(p.body.at,.38f))) return false;
      if (peak>kMaxDatagram || run.herd.size()>36 || run.hazards.size()>28) return false;
    }
    std::sort(micros.begin(),micros.end());
    completed=run.phase==Phase::Result && run.result!=Result::None;
    const bool won=run.result==Result::Victory || run.result==Result::Evacuated;
    if(hero==2 && pistolShots!=0) return false;
    std::printf("%s map=%d mode=%d players=%d level=%d seed=%d route=%d stage=%d wave=%d outcome=%d seconds=%.2f progress=%d/%d killed=%d peak=%zu traffic=%llu packets=%u p95us=%d p99us=%d maxus=%d role=%d shields=%d shieldTicks=%d pistolTicks=%d\n",
      won?"PASS":completed?"LOSS":"INVALID",map,static_cast<int>(mode),team,difficulty,seed,route,run.stage,run.wave,
      static_cast<int>(run.result),static_cast<double>(run.played)/kHz,run.progress,run.required,run.slain,
      peak,static_cast<unsigned long long>(bytes),snapshots,micros[micros.size()*95/100],
      micros[micros.size()*99/100],micros.back(),hero,shieldStarts,shieldTicks,pistolShots);
    std::fflush(stdout);
    return won;
  }
};
}  // namespace

int main(int argc,char** argv) {
  // Coverage separates terminal game losses from timeouts and broken invariants.
  // --routes, --matrix and single-case runs still require a win or evacuation.
  if (argc==2 && std::string_view(argv[1])=="--roles") {
    int failed=0;
    for(int hero=0;hero<4;++hero) for(int map=0;map<6;++map) for(int n:{1,4}) {
      Trial t; t.hero=hero; t.exitAfter=5;
      if(!t.play(Mode::Endless,map,n,1,61001+map*20+n) || t.run.defeated[map]!=1 ||
         (t.shieldStarts<1 || t.shieldStarts>2) || (hero==2 && t.pistolShots)) ++failed;
    }
    std::printf("HEROES cases=48 failed=%d\n",failed);
    return failed==0?0:1;
  }
  if (argc==2 && std::string_view(argv[1])=="--campaign") {
    int failed=0;
    for(int hero=0;hero<4;++hero) for(int n:{1,4}) {
      for(int route=-1;route<8;++route) {
        Trial t;
        t.hero=hero;
        t.route=std::max(0,route);
        const bool ranch=route<0;
        const int seed=ranch ? 15007+n : 23001+route*80+n;
        if(!t.play(ranch?Mode::Ranch:Mode::Tour,0,n,1,seed) ||
           t.run.stage!=(ranch?1:5) || t.run.result!=Result::Victory ||
           (!ranch && t.run.route!=route) || (hero==2 && t.pistolShots)) ++failed;
      }
    }
    std::printf("CAMPAIGN cases=72 failed=%d\n",failed);
    return failed==0?0:1;
  }
  if (argc==2 && std::string_view(argv[1])=="--coverage") {
    int failed=0;
    for (int level=0;level<4;++level) {
      int wins=0, losses=0, invalid=0;
      for (int n=1;n<=4;++n) {
        auto attempt=[&](Mode mode,int map,int seed,int route=0) {
          Trial t;
          t.route=route;
          const bool won=t.play(mode,map,n,level,seed);
          if (!t.completed) {
            std::fprintf(stderr,"Invalid trial mode=%d map=%d team=%d level=%d seed=%d route=%d\n",
                         static_cast<int>(mode),map,n,level,seed,route);
            ++invalid;
          } else if (won) ++wins;
          else ++losses;
        };
        attempt(Mode::Ranch,0,15007+n);
        for(int route=0;route<8;++route) attempt(Mode::Tour,0,23001+route*80+n,route);
        for(int g=2;g<=6;++g) for(int m=0;m<6;++m)
          attempt(static_cast<Mode>(g),m,15007+m*500+g*8+n);
      }
      std::printf("COVERAGE level=%d cases=%d wins=%d losses=%d invalid=%d\n",
                  level,wins+losses+invalid,wins,losses,invalid);
      failed+=invalid;
    }
    return failed==0?0:1;
  }
  if (argc==2 && std::string_view(argv[1])=="--matrix") {
    int failed=0;
    for(int m=0;m<6;++m) for(int g=2;g<=6;++g) for(int n=1;n<=4;++n) {
      Trial t;
      if (!t.play(static_cast<Mode>(g),m,n,1,15007+m*500+g*8+n)) ++failed;
    }
    std::printf("MATRIX cases=120 failed=%d\n",failed);
    return failed==0?0:1;
  }
  if (argc==2 && std::string_view(argv[1])=="--routes") {
    int failed=0;
    for(int route=0;route<8;++route) for(int n=1;n<=4;++n) {
      Trial t;
      t.route=route;
      if (!t.play(Mode::Tour,0,n,1,23001+route*80+n)) ++failed;
    }
    std::printf("ROUTES cases=32 failed=%d\n",failed);
    return failed==0?0:1;
  }
  if(argc!=8 && argc!=9) {
    std::puts("ac_remix_trial --routes | --matrix | --coverage | --roles | --campaign | mode map team difficulty seed route waves [hero]");
    return 2;
  }
  const int mode=std::atoi(argv[1]),map=std::atoi(argv[2]),team=std::atoi(argv[3]),level=std::atoi(argv[4]);
  Trial t;
  t.route=std::atoi(argv[6]);t.exitAfter=std::atoi(argv[7]);
  if(argc==9) t.hero=std::atoi(argv[8]);
  if(t.hero<0 || t.hero>3 || mode<0 || mode>6 || map<0 || map>5 || team<1 || team>4 || level<0 || level>3 ||
      t.route<0 || t.route>7 || t.exitAfter<1 || t.exitAfter>1000) return 2;
  return t.play(static_cast<Mode>(mode),map,team,level,std::atoi(argv[5]))?0:1;
}
