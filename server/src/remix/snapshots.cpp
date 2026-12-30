#include "remix/service.hpp"

namespace ac::remix {
namespace {
template<class Game>
Writer header(Packet type, const Game& r, Token key) {
  Writer w(type);
  w.token(key);
  w.u32(r.now);
  w.u32(r.epoch);
  w.u32(r.instance);
  return w;
}
void member(Writer& w, const Member& p) {
  const auto& f = p.body;
  const int flags = int(p.present) | (p.online << 1) | (p.ready << 2) | (p.loaded << 3) |
                    (p.selfSave << 4) | (int(p.backToLobby) << 5) | ((p.input.controls.held & Aim) << 5) | (p.wantsOut << 7);
  w.u8(flags);
  if (!p.present) return;
  w.str(p.name);
  w.pos(f.at); w.fixed(f.height); w.fixed(f.yaw); w.fixed(f.pitch);
  w.u8(int(f.grounded) | (int(f.crouched)<<1) | (int(f.tucked)<<2) | (f.landing<<3));
  w.fixed(f.vertical);
  w.u16(f.hp); w.u16(f.maxHp); w.u16(f.shield);
  w.u8(p.role); w.u8(f.parry); w.u8(f.parryLock); w.u8(f.stagger);
  w.u8(f.riposte); w.u8(f.combo); w.u8(f.sustained);
  w.u8(f.gun); w.u8(f.rage); w.u16(f.fury);
  w.u8(f.dash); w.u16(f.dashLock); w.u16(f.immune);
  w.u16(f.reload); w.u8(f.cooldown);
  for (int i = 0; i < 3; ++i) {
    w.u8(f.ammo[i]); w.u8(f.tune.capacity[i]); w.u16(f.reserve[i]);
  }
  w.u32(f.shots); w.u32(f.hits); w.u32(f.kills); w.u32(f.damage);
  w.u8(p.loot + 1); w.u8(p.channel);
  w.u16(p.rescues); w.u8(p.revive); w.u8(p.target + 1);
  w.u8(p.tool); w.u16(p.toolLock); w.u8(p.lastHit);
  w.u32(p.cards | (static_cast<std::uint32_t>(p.build.tactic)<<kCards));
  w.u8((p.build.primary+1) | ((p.build.secondary+1)<<3) | (p.build.halfway?64:0));
  w.u8(p.mods); w.u8(p.contract); w.u8(p.relics); w.u8(p.lastRelic + 1);
  w.u32(p.bonus); w.u8(p.skin); w.u8(p.title); w.u16(p.kit);
  w.u8(p.choice + 1); w.u8(p.vote + 1);
  for (int card : p.offer) w.u8(card);
  w.fixed(f.tune.speed); w.u8(f.tune.dashTicks); w.u16(p.build.tactic==Tactic::Agility ? f.tune.dashCooldown*3/5 : f.tune.dashCooldown);
}
}  // namespace

Writer statePacket(const Run& r, Token key, int slot) {
  auto w = header(Packet::State, r, key);
  w.u32(r.runId);
  w.u32(r.players[slot].input.ack);
  w.u32(r.players[slot].input.controls.frame);
  w.u8(static_cast<int>(r.phase)); w.u8(static_cast<int>(r.mode));
  w.u8(static_cast<int>(r.goal)); w.u8(static_cast<int>(r.result));
  w.u8(r.map); w.u8(r.difficulty); w.u8(r.host); w.u8(r.team); w.u8(r.paused);
  w.u8(r.route); w.u8(std::min(255,r.stage)); w.u16(std::min(65535,r.wave)); w.u32(r.timer); w.u32(r.elapsed); w.u32(r.played);
  w.u16(r.quota); w.u16(r.slain); w.u32(r.progress); w.u32(r.required);
  w.u8(r.incident); w.u8(r.combo); w.u16(r.cooling); w.u8(r.contested);
  w.u16(r.integrity); w.u32(r.score); w.pos(r.objective);
  w.u8(r.sector);
  w.u8(r.bossId());
  if(r.phase==Phase::Vote) { w.u8(r.routeBoss(0)); w.u8(r.routeBoss(1)); }
  for (int count : r.defeated) w.u16(count);
  const auto* boss = r.leader();
  const auto& self = r.players[slot];
  w.u16(self.breaks);
  w.u8(self.carrying);
  w.u16(boss ? boss->exposed : 0);
  w.u16(boss && boss->shielded ? boss->barrier.hp : 0);
  if (boss && boss->shielded && boss->barrier.hp > 0) {
    const auto& b = boss->barrier;
    w.u16(b.maximum);
    for (const auto& part : b.parts) {
      w.u8(part.hp ? (part.hp*100+b.durability-1)/b.durability : 0);
      if (part.hp) { w.pos(part.at); w.fixed(part.height); }
    }
    for (int lock : r.canLocks) w.u8(lock);
    for (const auto& can : r.cans) {
      w.u8(can.life);
      if (can.life) { w.pos(can.at); w.fixed(can.y); }
    }
  }
  w.u8(r.carried); w.u8(r.picked); w.u8(r.escorts); w.u16(r.pingTime); w.u8(r.pingOwner); w.pos(r.ping);
  for (const auto& p : r.players) member(w, p);
  w.pos(self.body.force);
  const auto& recoil = self.body.recoil;
  w.fixed(recoil.yaw); w.fixed(recoil.pitch); w.fixed(self.body.cone());
  // Only the owner predicts. Preserve modifiers and bracing in the next cone.
  w.u8(recoil.next); w.fixed(self.body.cone(true));
  const auto& build=self.build;
  w.u8(build.hunt); w.u8(build.surge); w.u8(build.frost); w.u16(build.emergency);
  w.u8(self.body.styleLock);
  w.u8(self.gadgetUses); w.u16(self.gadgetLock);
  for (int cooldown : r.players[slot].stationLock) w.u16(cooldown);
  // Pack size flags as a bitset to make room for airborne poses in the
  // largest four-player boss packet without dropping hazards or supplies.
  static_assert(kMaxPacks<=24);
  int visible=0,large=0;
  for(const auto& pack:r.packs) if(!(pack.collected&(1<<slot))) {
    if(pack.large) large|=1<<visible;
    ++visible;
  }
  w.u8(visible);
  for(int bit=0;bit<visible;bit+=8) w.u8(large>>bit);
  for(const auto& pack:r.packs) if(!(pack.collected&(1<<slot))) w.pos(pack.at);
  const auto count = static_cast<int>(std::min<std::size_t>(r.hazards.size(), 28));
  w.u8(count);
  for (int i = 0; i < count; ++i) {
    const auto& h = r.hazards[i];
    w.u8(h.kind); w.pos(h.at); w.fixed(h.radius); w.u8(h.life); w.u8(h.delay); w.u8(static_cast<int>(std::lround(h.dir.yaw()*256.f/360.f)));
  }
  // No dependency on an effects packet. A new or resumed client sees
  // the whole field immediately. The largest variant adds just 26 bytes.
  if(r.phase==Phase::Fight && r.bossRound()) {
    const int id=r.bossId();
    const auto& a=r.cast;
    w.u16(a.age);
    if(id==0) for(const auto& p:r.players) w.u8(p.body.bound);
    if(a.age) {
      w.u8(a.mask | (a.fierce?16:0) | (a.broken?32:0));
      w.u8(a.gauge[slot]);
      w.pos(a.center); w.fixed(a.yaw);
      if(id==3 || id==4) for(const auto& point:a.points) w.pos(point);
      else {
        w.fixed(a.span);
        if(id==5) w.fixed(a.points[0].x);
      }
    }
  }
  return w;
}

Writer herdPacket(const Run& r, Token key, int page) {
  auto w = header(Packet::Herd, r, key);
  const int size=static_cast<int>(r.herd.size());
  w.u8(size); w.u8(page);
  for(int i=page*kPackRows;i<std::min(size,(page+1)*kPackRows);++i) {
    const auto& s=r.herd[i];
    w.u32(s.id); w.u8(static_cast<int>(s.breed)); w.u8(static_cast<int>(s.state));
    w.pos(s.at); w.fixed(s.heading.yaw()); w.fixed(s.radius);
    w.u32(std::max(0, s.hp)); w.u32(s.maxHp); w.u8(s.elite); w.u16(s.timer);
    w.u8((s.flashes > 0) | ((s.slow > 0) << 1) | ((s.burn > 0) << 2) | ((s.mark > 0) << 3) | (s.shielded << 4) | (s.escort << 5) | ((s.freeze > 0) << 6) | ((s.bounce > 0) << 7));
    w.u8(s.skill);
    if(s.boss()) {
      w.u8(s.bossId);
      if(s.worm()) {
        w.u8(s.firstLink); w.u8(static_cast<int>(s.links.size()));
        for(int j=1;j<static_cast<int>(s.links.size());++j) {
          const auto& link=s.links[j];
          w.pos(link.at);
          w.u8(s.canCut(j) ? std::min(100,(link.wear*100)/s.jointHealth()) : 255);
        }
      }
    }
  }
  return w;
}
template<class Game>
Writer effects(const Game& r, Token key, bool versus) {
  auto w = header(Packet::Effects, r, key);
  auto start = r.events.size();
  // Keep whole shots and the newest events. Leave space for the 40 byte
  // online wrapper, even for overlapping four-player shotgun volleys.
  std::size_t bytes = w.bytes.size() + 1;
  while (start && r.events.size() - start < 46 && r.events[start-1].tick + 14 >= r.now) {
    const auto& e = r.events[start-1];
    bytes += 19;
    if(versus && e.kind==Fx::Hit) bytes+=2;
    if (e.kind == Fx::Shot) bytes += 3 + 7 * static_cast<std::size_t>(e.pattern.count);
    if (bytes > kMaxDatagram - 40) break;
    --start;
  }
  w.u8(static_cast<int>(r.events.size() - start));
  for (; start < r.events.size(); ++start) {
    const auto& e = r.events[start];
    w.u32(e.id); w.u8(static_cast<int>(e.kind)); w.u8(e.slot); w.u32(e.amount);
    // The low shot bit is the primary impact. The upper bits name the
    // original impulse for teammate animations, even if snapshots skip a shot.
    w.u8(e.kind == Fx::Shot ? e.flags | (e.pattern.step << 1) : e.flags);
    w.pos(e.at); w.pos(e.dest);
    if(versus && e.kind==Fx::Hit) w.fixed(e.pattern.height);
    if (e.kind == Fx::Shot) {
      auto height = [&](float y) { w.u16(static_cast<int>(std::lround(y * 32.f))); };
      height(e.pattern.height);
      w.u8(e.pattern.count);
      for (int i = 0; i < e.pattern.count; ++i) {
        const auto& extra = e.pattern.extra[i];
        w.pos(extra.at); height(extra.height); w.u8(extra.solid);
      }
    }
  }
  return w;
}
Writer eventPacket(const Run& r, Token key) {return effects(r,key,false);}
Writer eventPacket(const Versus& r, Token key) {return effects(r,key,true);}

Writer rosterPacket(const Versus& game,Token key) {
  auto w=header(Packet::Roster,game,key);
  w.u32(game.revision);
  for(const auto& p:game.players) {
    w.str(p.name);w.u8(p.role);w.u8(p.side);w.u8(p.skin);w.u8(p.kit);
  }
  return w;
}
Writer versusPacket(const Versus& r,Token key,int slot) {
  auto w=header(Packet::Versus,r,key);
  const auto& self=r.players[slot];
  w.u32(r.revision);w.u32(r.runId);w.u32(self.input.ack);w.u32(self.input.controls.frame);
  w.u8(static_cast<int>(r.phase));w.u8(r.map);w.u8(r.host);w.u8(r.size);
  w.u32(r.timer);w.u32(r.elapsed);
  w.u8(r.score[0]);w.u8(r.score[1]);w.u8(r.winner+1);w.u8(int(r.extra)|(int(r.forfeit)<<1));
  const auto& ping=r.pings[self.side];
  w.u8(ping.life);w.u8(ping.owner);w.pos(ping.at);w.fixed(ping.y);
  for(const auto& p:r.players) {
    const auto& f=p.body;
    w.u8(int(p.present)|(p.online<<1)|(p.ready<<2)|(p.loaded<<3)|(p.departed<<4)|
         (p.backToLobby<<5)|(f.aimed<<6));
    if(!p.present && !p.departed) continue;
    w.u8(p.swap+1);w.u16(p.pingMs);w.u8(p.life);w.u8(p.respawn);
    w.pos(f.at);w.fixed(f.height);w.fixed(f.yaw);w.fixed(f.pitch);
    w.u8(int(f.grounded)|(int(f.crouched)<<1)|(int(f.tucked)<<2)|(f.landing<<3));
    w.fixed(f.vertical);
    w.u8(f.hp);w.u8(f.maxHp);w.u8(f.shield);w.u8(f.immune);
    w.u8(f.gun);w.u8(f.rage);w.u16(f.fury);w.u8(f.reload);w.u8(f.cooldown);
    w.u8(f.dash);w.u8(f.dashLock);w.u8(f.parry);w.u8(f.parryLock);w.u8(f.stagger);
    w.u8(f.riposte);w.u8(f.combo);w.u8(f.sustained);w.u8(p.lastHit);
    w.u16(f.shots);w.u16(f.hits);w.u8(f.kills);w.u8(p.assists);w.u8(p.deaths);w.u32(f.damage);
    w.u8(p.best);w.u8(p.streak);
    const int visible=p.side==self.side?0:p.marked;
    w.u8(visible);
    if(visible) {w.pos(p.contact);w.fixed(p.contactY);}
  }
  const auto& f=self.body;
  w.u8(self.killer+1);w.u8(self.cause);w.u16(self.taken);w.u16(self.dealt);
  w.u8(f.styleLock);w.u8(self.shieldClock);
  for(int i=0;i<3;++i) {w.u8(f.ammo[i]);w.u16(f.reserve[i]);}
  w.fixed(f.recoil.yaw);w.fixed(f.recoil.pitch);w.fixed(f.cone());w.u8(f.recoil.next);w.fixed(f.cone(true));
  w.u8(static_cast<int>(r.feed.size()));
  for(const auto& frag:r.feed) {
    w.u32(frag.serial);w.u32(frag.tick);w.u8(frag.attacker);w.u8(frag.victim);
    w.u8(frag.weapon);w.u8(frag.assists);w.u8(frag.streak);w.u8(frag.head);
  }
  return w;
}
}  // namespace ac::remix
