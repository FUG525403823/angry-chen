#include "remix/run.hpp"
#include <algorithm>

namespace ac::remix {
int Run::nearest(Vec at) const {
  int index = -1;
  float best = 1e6f;
  for (int i = 0; i < 4; ++i) {
    const auto& p = players[i];
    if (!p.present || !p.online || p.body.hp <= 0) continue;
    const float d = (p.body.at - at).len();
    if (d < best) { best = d; index = i; }
  }
  return index;
}

void Run::spawn(Breed breed, Vec position) {
  Sheep s;
  s.id = nextSheep++;
  s.at = position;
  s.breed = breed;
  s.cooldown = 45 + random(36);
  int hp = 86;
  switch (breed) {
    case Breed::Wool: break;
    case Breed::Ram: hp = 127; s.radius = kRamRadius; s.speed = 2.8f; break;
    case Breed::Runner: hp = 54; s.radius = kRunnerRadius; s.speed = 4.1f; break;
    case Breed::Tank: hp = 212; s.radius = kTankRadius; s.speed = 1.95f; break;
    case Breed::Spitter: hp = 90; s.speed = 2.5f; break;
    case Breed::Copper: case Breed::Silver: case Breed::Gold:
    case Breed::Platinum: case Breed::Palladium: case Breed::Iridium: {
      const auto& spec=s.pigSpec();
      hp=spec.hp; s.radius=spec.radius; s.speed=spec.speed;
      break;
    }
    case Breed::Boss:
      hp = (mode==Mode::Challenge ? kChallengeHealth : goal == Goal::King ? 14100 : story() ? 8780 : 6750) * (3 * team + 1) / 4;
      s.bossId=bossId();
      s.radius=kBossShapes[s.bossId].radius;
      s.speed = 3.35f;
      break;
  }
  const auto& level = kDifficulties[difficulty];
  const float waveBonus=mode==Mode::Endless ? .018f*static_cast<float>(std::min(30,wave-1)) : 0.f;
  s.speed *= level.speed + waveBonus*.38f;
  hp=static_cast<int>(std::lround(static_cast<float>(hp)*(level.health+waveBonus)));
  const bool waveElite = mode == Mode::Endless && wave%3 == 0 && spawned%7 == 0;
  const bool fieldElite = mode != Mode::Endless &&
      ((story() && goal == Goal::Cull && (spawned + 1) % (quota / 3) == 0) ||
       (difficulty >= 2 && spawned % (difficulty == 2 ? 10 : 6) == 4) ||
       (mode == Mode::Tour && stage >= 2 && spawned % 17 == 7));
  if (!s.boss() && (waveElite || fieldElite)) {
    s.elite = 1 + ((waveElite ? wave / 3 - 1 + spawned / 7 : map + stage + s.id) % kElites);
    hp = hp * (s.elite == 1 ? 20 : 16) / 10;
    if (s.elite == 1) s.speed *= 1.35f;
  }
  s.hp = s.maxHp = hp;
  if (s.boss()) bossHp = bossMax = hp;
  s.history.record(now, position);
  if(s.worm()) growWorm(s);
  herd.push_back(std::move(s));
}

void Run::attack(Sheep& s, int slot) {
  if(s.worm()) { wormStep(s,slot); return; }
  auto& f = players[slot].body;
  const Vec to = f.at - s.at;
  const float distance = to.len();
  const bool big = s.boss();
  const float contact = s.radius + .73f;
  if (s.bounce && s.bossId==10 && s.state==Intent::Rush && map!=4) --s.bounce;
  if (s.timer > 0) --s.timer;
  if (s.cooldown > 0) --s.cooldown;
  if (s.rally>0 && --s.rally%3==0 && s.cooldown>0) --s.cooldown;
  if (s.state == Intent::Dizzy) {
    if (s.timer == 0) s.state = Intent::Chase;
    return;
  }
  // Hold the pose during the stare and the crown channel. Complete an
  // already advertised charge first so its warning never lies.
  if (big && cast.age && s.state==Intent::Chase &&
      ((s.bossId==0 && cast.age<=kGazeTicks+40 && distance<22) ||
       (s.bossId==7 && !cast.broken && (distance<22 ||
          arena().trace(s.at,to.unit(),distance,1.55f)>=distance)))) {
    if(distance>.05f) s.heading=to.unit();
    return;
  }
  if (s.state == Intent::Windup) {
    if (s.timer == 0) {
      s.state = Intent::Rush;
      s.timer = s.bossId==6 ? 29 : s.bossId==10 ? (s.hp*2<s.maxHp?94:68) : big ? 65 : s.breed==Breed::Copper ? 36 : 43;
    }
    return;
  }
  if (s.state == Intent::Rush) {
    const Vec delta = s.heading * ((s.bossId==6?25.f:big ? 22.f : 17.f) / kHz);
    if(s.bossId==8 && s.timer%7==0) warn({2,s.at,{},1.64f,86,24,10});
    if (!arena().free(s.at + delta, s.radius)) {
      if (big && s.shielded && shieldCrash(s, s.at + delta, s.chargeTarget >= 0 ? s.chargeTarget : slot)) return;
      if (big && (s.bossId==4 || (s.bossId==10 && s.volley>0)) && s.timer > 12 && s.bounce == 0) {
        const auto edge = s.at + delta;
        if (!arena().free({edge.x,s.at.z},s.radius)) s.heading.x *= -1;
        if (!arena().free({s.at.x,edge.z},s.radius)) s.heading.z *= -1;
        if(s.bossId==10) --s.volley;
        s.bounce = 7;
        event(Fx::Crash,slot,s.at,{},0);
        return;
      }
      s.state = Intent::Dizzy;
      s.timer = big ? 112 : 80;
      if (!s.shielded) s.hp -= big ? 190 : 80;
      event(Fx::Crash, slot, s.at, {}, big ? 190 : 80);
      return;
    }
    std::array<Disc,8> contacts{};
    const auto field=movement(-1,contacts);
    const Vec before=s.at;
    s.at=field.move(before,delta,s.radius);
    for (int i = 0; i < 4; ++i) {
      if (!players[i].online || players[i].body.hp <= 0 || (s.contacts & (1 << i)) ||
          (players[i].body.at - s.at).len() >= contact) continue;
      s.contacts |= 1 << i;
      if (deflect(i, s)) return;
      wound(i, big ? 24 : s.pig() ? s.pigSpec().damage : 15, s.at, s.heading * 15.f);
    }
    // A pinned hero stops a charge. Keep the contact check above, including
    // its exact parry timing, before ending the rush.
    if ((s.at-before).dot(s.heading)<.02f) {
      s.state=Intent::Dizzy;
      s.timer=big ? 35 : 26;
      event(Fx::Crash,slot,s.at);
    } else if (s.timer == 0) {
      s.state = Intent::Chase;
      if(s.bossId==6 && s.volley>0) {
        --s.volley;
        s.state=Intent::Windup; s.timer=32; s.contacts=0;
        s.chargeTarget=slot; s.heading=to.unit();
        event(Fx::Charge,slot,s.at,f.at);
      }
    }
    return;
  }
  const bool clear = arena().trace(s.at, to.unit(), distance, .8f) >= distance - .05f;
  if (s.pig() && pigAttack(s,slot,clear)) return;
  if (s.cooldown == 0 && s.charger() && (big || roomForAttack(false)) && distance < 21 && distance > 2 && clear) {
    s.state = Intent::Windup;
    s.contacts = 0;
    s.chargeTarget = slot;
    s.heading = to.unit();
    s.timer = big ? 53 : 36;
    s.cooldown = big ? 204 : s.pig() ? s.pigSpec().recovery : 242;
    if (s.pig()) event(Fx::Snort,slot,s.at,f.at,0);
    event(Fx::Charge, slot, s.at, f.at);
    if(s.king()) { kingCharge(s,slot); return; }
    if (big && s.bossId == 1) {
      for (int i = 0; i < 5; ++i)
        warn({1, f.at + forward(static_cast<float>(i * 72)) * 3.4f, {}, 2.1f, 14, 65 + i * 6, 13});
    }
    if (big && s.bossId == 5) {
      for (int n = 0; n < 7; ++n) {
        const auto start = s.at + s.heading * static_cast<float>(2 + n*3);
        warn({4, start, {}, 1.97f, 16, 46 + n*3, 17});
      }
    }
    if (big && s.bossId == 3) {
      for (int i = -1; i <= 1; ++i) {
        const auto start = s.at + s.heading.right() * (static_cast<float>(i) * 3.6f);
        warn({3, start, s.heading * 12.f, 1.18f, 143, 35, 16});
      }
    }
    if (big && s.bossId == 2) {
      for (int i = 0; i < 6; ++i) {
        const auto dir = forward(static_cast<float>(i * 60) + s.heading.yaw());
        warn({2, s.at + dir * 2.f, dir * 6.5f, 1.7f, 134, 47, 17});
      }
    }
    if (big && s.hp < s.maxHp / 2) {
      warn({1, f.at, {}, 3.2f, 14, 66, 18});
    }
    return;
  }
  if (s.breed == Breed::Spitter && distance < 16 && clear && !s.cooldown && roomForAttack(true)) {
    s.cooldown = 164;
    warn({1, f.at, {}, 2.25f, 14, 54, 10});
    return;
  }
  if (distance < contact && clear) {
    if (s.cooldown == 0) {
      s.cooldown = big ? 83 : s.breed==Breed::Platinum ? s.pigSpec().recovery : 64;
      s.heading=to.unit();
      wound(slot, big ? 18 : s.pig() ? s.pigSpec().damage : 8, s.at, to.unit() * 6.f);
    }
    return;
  }
  if ((now + s.id) % 12 == 0 || s.target.len() == 0 || (s.at - s.target).len() < .083f)
    s.target = paths[s.radius > kRamRadius ? 1 : 0].next(s.at, f.at);
  if(s.breed==Breed::Silver && distance>5 && distance<15 && clear && !s.volley) {
    const Vec flank=f.at-forward(f.yaw)*3.f + forward(f.yaw).right()*((s.id&1)?3.5f:-3.5f);
    const auto d=flank-s.at;
    if(arena().free(flank,s.radius) && arena().trace(s.at,d.unit(),d.len(),.4f,0,s.radius)>=d.len())
      s.target=flank;
  }
  s.heading = (s.target - s.at).unit();
  Vec push{};
  for (const auto& o : herd) {
    if (s.id == o.id || o.hp <= 0 || big) continue;
    const Vec d = s.at - o.at;
    const float gap = (s.radius + o.radius) * .92f - d.len();
    if (gap > 0) push = push + d.unit() * (gap * 3.f);
  }
  const float speed = s.speed * (s.slow ? .45f : 1.f);
  std::array<Disc,8> contacts{};
  auto field=movement(-1,contacts);
  // Steer around movable cargo instead of walking forever into its centre.
  for(const auto& item:field.contacts) {
    if(item.height<=0) continue;
    const auto delta=item.center-s.at;
    const float width=s.radius+item.radius;
    if(delta.len()>width+.42f || delta.dot(s.heading)<=0) continue;
    const auto tangent=delta.unit().right();
    push=push+tangent*((tangent.dot(s.heading)<0?-1.f:1.f)*speed);
  }
  s.at = field.move(s.at, (s.heading * speed + push) * (1.f / kHz), s.radius);
}

void Run::enemies() {
  int seconds = goal == Goal::Evac ? 109 : bossRound() ? 90 : (goal == Goal::Hold || goal == Goal::Escort) ? 82 : 60;
  if (story()) {
    constexpr int span[] = {119,126,128,119,137,167};
    seconds=span[static_cast<int>(goal)];
  }
  if (mode==Mode::Endless && !bossRound()) seconds=std::min(38,20+wave);
  const int spacing = seconds*kHz/std::max(1,quota-3);
  int due = std::max(0, spawned - 3) * spacing;
  if (story() && goal==Goal::Cull) {
    // Bursts overlap slightly. The last member of each flight is an elite.
    const int batch=quota/3, offset=spawned%batch;
    const int tempo=spawned/batch;
    due = tempo*40*kHz + (offset/3)*3*38*kHz/batch + (offset%3)*12;
  }
  // Keep room for shield escorts and for every live worm head, even
  // when the players leave a whole wave alive.
  int reserve=0;
  if(bossRound()) {
    if(bossId()>=12) reserve=kMaxChains-static_cast<int>(std::count_if(herd.begin(),herd.end(),
        [](const auto& enemy){return enemy.worm();}));
    else if(bossId()==1 || bossId()==3 || bossId()==7 || bossId()==9) reserve=2;
  }
  if (spawned < quota && elapsed >= due &&
      static_cast<int>(herd.size()) < (difficulty?kMaxHerd:36)-reserve && elapsed % 4 == 0) {
    for (int tries = 0; tries < 12; ++tries) {
      // Alternate named sectors and nearby flanks. No global centre ring:
      // the fight follows the group even in the far corners of a large map.
      Vec at;
      if (spawned<3 && !tries) at=layout().start+Vec{static_cast<float>(spawned*6-6),19};
      else if (tries<4) {
        const auto& sectors=layout().zones;
        at=sectors[random(static_cast<int>(sectors.size()))]+
           forward(static_cast<float>(random(360)))*static_cast<float>(random(7));
      } else {
        int seat=random(4);
        for(int j=0;j<4;++j,seat=(seat+1)%4)
          if(players[seat].online && players[seat].body.hp>0) break;
        at=players[seat].body.at+forward(static_cast<float>(random(360)))*
           static_cast<float>(12+random(12));
      }
      const int near=nearest(at);
      if (near<0 || !arena().free(at,1.1f)) continue;
      const auto distance=(players[near].body.at-at).len();
      if (distance<9 || distance>27) continue;
      if (std::any_of(herd.begin(),herd.end(),[&](const Sheep& other){
            return (other.at-at).len()<other.radius+1.f;
          })) continue;
      const int roll = random(10);
      const auto breed=pickEnemy(roll);
      spawn(breed, at);
      ++spawned;
      break;
    }
  }
  for (auto& s : herd) {
    if (s.flashes) --s.flashes;
    if (s.exposed) --s.exposed;
    if (s.slow) --s.slow;
    if (s.mark) --s.mark;
    if (s.burn && --s.burn % 20 == 0 && !s.shielded && s.hp > 0) {
      const int damage = std::min(s.hp, s.elite == 3 ? 6 : 12);
      s.hp -= damage;
      if (s.burnOwner >= 0 && players[s.burnOwner].present) {
        auto& f = players[s.burnOwner].body;
        f.damage += damage;
        if (!s.hp) { s.killer = s.burnOwner; if(!s.worm()) f.reward(); }
      }
    }
    if (s.hp <= 0) continue;
    std::array<Disc,8> contacts{};
    s.at = movement(-1,contacts).move(s.at, s.impulse * (1.f / kHz), s.radius);
    s.impulse = s.impulse * .84f;
    const int index = s.worm()?wormTarget(s):nearest(s.at);
    if (s.freeze) --s.freeze;
    else if (index >= 0) {
      if (s.elite) eliteStep(s, index);
      attack(s, index);
    }
    if (map == 0 && !s.buried()) {
      for (const auto& b : layout().boxes) {
        if (b.material != 2 || std::abs(s.at.x - b.center.x) > s.radius + .8f ||
            std::abs(s.at.z - b.center.z) > b.half.z + .8f || now % 15 != 0) continue;
        if (!s.shielded) s.hp -= 48;
        s.slow = 60;
        event(Fx::Hazard, 0, s.at, {}, 48);
      }
    }
    s.history.record(now, s.at, s.lift());
    if(s.worm()) followWorm(s);
  }
  // All players hit the same pre-cut topology during a tick. Split only
  // after processing their shots, then credit the last chain exactly once.
  if (bossRound() && bossId()>=12) splitWorms();
  const Sheep* last=nullptr;
  int total=0;
  for(const auto& s:herd) if(s.boss()) {
    total+=std::max(0,s.hp);
    if(s.worm() && s.hp<=0 && (!last || s.killer>=0)) last=&s;
  }
  if(bossRound()) bossHp=total;
  for (const auto& s : herd) {
    if(s.worm() && s.hp<=0) {
      if(total>0 || &s!=last) continue;
      if(s.killer>=0 && players[s.killer].present) players[s.killer].body.reward();
    }
    if (s.hp <= 0) {
      if (s.escort) {
        auto* king = leader();
        if (king && king->shielded) king->barrier.half(s.killer);
      }
      ++slain;
      dropAmmo(s);
      score += s.boss() ? 2500 : s.elite ? 220 : 100;
      if (s.elite == 2 && hazards.size() < 24)
        warn({7, s.at, {}, 3.5f, 12, 52, 21});
      event(Fx::Pulse, std::max(0, s.killer), s.at, {}, s.id, s.boss() ? 1 : 0);
    }
  }
  std::erase_if(herd, [](const Sheep& s) { return s.hp <= 0; });
}

void Run::resupply(int rifle, int shield) {
  for (auto& p : players) if (p.present) {
    p.stock(rifle,12);
    if (p.body.hp > 0) p.body.hp = std::min(p.body.maxHp, p.body.hp + 15);
    p.body.shield = std::min(100, p.body.shield + shield);
  }
  event(Fx::Pickup,host,objective);
}

void Run::hazardsStep() {
  for (auto& h : hazards) {
    if (h.delay > 0) { --h.delay; continue; }
    if (h.life <= 0) continue;
    --h.life;
    if (!h.damage) continue;
    if(h.kind!=19) h.at = h.at + h.dir * (1.f / kHz);
    if (h.dir.dot(h.dir)>0 && !arena().free(h.at,.14f)) { h.life=0; continue; }
    for (int i = 0; i < 4; ++i) {
      auto& p = players[i];
      if (!p.present || (p.body.at - h.at).len() > h.radius) continue;
      const auto gap=p.body.at-h.at;
      if(arena().trace(h.at,gap.unit(),gap.len(),1.f)<gap.len()-.04f) continue;
      if(h.kind==12) {
        if(!p.body.dash && !p.body.immune) p.body.force=p.body.force-gap.unit()*.83f;
        continue;
      }
      wound(i, h.damage, h.at, gap.unit() * 9.f);
    }
  }
  std::erase_if(hazards, [](const Hazard& h) { return h.life <= 0; });
}
}  // namespace ac::remix
