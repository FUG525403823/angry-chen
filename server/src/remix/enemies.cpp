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
    case Breed::Ram: hp = 127; s.radius = .77f; s.speed = 2.8f; break;
    case Breed::Runner: hp = 54; s.radius = .52f; s.speed = 4.1f; break;
    case Breed::Tank: hp = 212; s.radius = .93f; s.speed = 1.95f; break;
    case Breed::Spitter: hp = 90; s.speed = 2.5f; break;
    case Breed::Boss:
      hp = (goal == Goal::King ? 14100 : story() ? 8780 : 6750) * (3 * team + 1) / 4;
      s.radius = 1.55f;
      s.speed = 3.35f;
      break;
  }
  constexpr float vitality[] = {.74f,1.f,1.24f,1.51f};
  constexpr float pace[] = {.81f,1.f,1.12f,1.26f};
  const float waveBonus=mode==Mode::Endless ? .018f*static_cast<float>(std::min(30,wave-1)) : 0.f;
  s.speed *= pace[difficulty] + waveBonus*.38f;
  hp=static_cast<int>(std::lround(static_cast<float>(hp)*(vitality[difficulty]+waveBonus)));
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
  herd.push_back(s);
}

void Run::attack(Sheep& s, int slot) {
  auto& f = players[slot].body;
  const Vec to = f.at - s.at;
  const float distance = to.len();
  const bool big = s.boss();
  const float contact = s.radius + .73f;
  if (s.timer > 0) --s.timer;
  if (s.cooldown > 0) --s.cooldown;
  if (s.state == Intent::Dizzy) {
    if (s.timer == 0) s.state = Intent::Chase;
    return;
  }
  if (s.state == Intent::Windup) {
    if (s.timer == 0) {
      s.state = Intent::Rush;
      s.timer = big ? 65 : 43;
    }
    return;
  }
  if (s.state == Intent::Rush) {
    const Vec delta = s.heading * ((big ? 22.f : 17.f) / kHz);
    if (!arena().free(s.at + delta, s.radius)) {
      if (big && map == 4 && s.timer > 12 && s.bounce == 0) {
        const auto edge = s.at + delta;
        if (!arena().free({edge.x,s.at.z},s.radius)) s.heading.x *= -1;
        if (!arena().free({s.at.x,edge.z},s.radius)) s.heading.z *= -1;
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
    s.at = s.at + delta;
    for (int i = 0; i < 4; ++i)
      if (players[i].present && (players[i].body.at - s.at).len() < contact)
        wound(i, big ? 24 : 15, s.at, s.heading * 15.f);
    if (s.timer == 0) s.state = Intent::Chase;
    return;
  }
  const bool clear = arena().trace(s.at, to.unit(), distance, .8f) >= distance - .05f;
  if (s.cooldown == 0 && (big || s.breed == Breed::Ram) && distance < 21 && distance > 2 && clear) {
    s.state = Intent::Windup;
    s.heading = to.unit();
    s.timer = big ? 53 : 36;
    s.cooldown = big ? 204 : 242;
    event(Fx::Charge, slot, s.at, f.at);
    if (big && map == 1) {
      for (int i = 0; i < 5; ++i)
        hazards.push_back({1, f.at + forward(static_cast<float>(i * 72)) * 3.4f, {}, 2.1f, 14, 65 + i * 6, 13});
    }
    if (big && map == 5) {
      for (int n = 0; n < 7; ++n) {
        const auto start = s.at + s.heading * static_cast<float>(2 + n*3);
        hazards.push_back({4, start, {}, 1.97f, 16, 46 + n*3, 17});
      }
    }
    if (big && map == 3) {
      for (int i = -1; i <= 1; ++i) {
        const auto start = s.at + s.heading.right() * (static_cast<float>(i) * 3.6f);
        hazards.push_back({3, start, s.heading * 12.f, 1.18f, 143, 35, 16});
      }
    }
    if (big && map == 2) {
      for (int i = 0; i < 6; ++i) {
        const auto dir = forward(static_cast<float>(i * 60) + s.heading.yaw());
        hazards.push_back({2, s.at + dir * 2.f, dir * 6.5f, 1.7f, 134, 47, 17});
      }
    }
    if (big && s.hp < s.maxHp / 2) {
      hazards.push_back({1, f.at, {}, 3.2f, 14, 66, 18});
    }
    return;
  }
  if (s.breed == Breed::Spitter && distance < 16 && clear && !s.cooldown) {
    s.cooldown = 164;
    hazards.push_back({1, f.at, {}, 2.25f, 14, 54, 10});
    return;
  }
  if (distance < contact && clear) {
    if (s.cooldown == 0) {
      s.cooldown = big ? 83 : 64;
      wound(slot, big ? 18 : 8, s.at, to.unit() * 6.f);
    }
    return;
  }
  if ((now + s.id) % 12 == 0 || s.target.len() == 0 || (s.at - s.target).len() < .083f)
    s.target = paths[s.radius > .8f ? 1 : 0].next(s.at, f.at);
  s.heading = (s.target - s.at).unit();
  Vec push{};
  for (const auto& o : herd) {
    if (s.id == o.id || o.hp <= 0 || big) continue;
    const Vec d = s.at - o.at;
    const float gap = (s.radius + o.radius) * .92f - d.len();
    if (gap > 0) push = push + d.unit() * (gap * 3.f);
  }
  const float speed = s.speed * (s.slow ? .45f : 1.f);
  s.at = arena().move(s.at, (s.heading * speed + push) * (1.f / kHz), s.radius);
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
  if (spawned < quota && elapsed >= due &&
      herd.size() < 36 && elapsed % 4 == 0) {
    for (int tries = 0; tries < 12; ++tries) {
      Vec at = forward(static_cast<float>(random(360))) * 21.f;
      if (spawned < 3 && tries == 0) at = {static_cast<float>(spawned * 6 - 6), 3.f};
      const int near = nearest(at);
      if (near < 0 || !arena().free(at, 1.1f) || (players[near].body.at - at).len() < 8) continue;
      const int roll = random(10);
      const auto breed = spawned == 0 || roll < 4 ? Breed::Wool : roll < 6 ? Breed::Runner :
                         roll < 8 ? Breed::Ram : roll == 8 ? Breed::Tank : Breed::Spitter;
      spawn(breed, at);
      ++spawned;
      break;
    }
  }
  for (auto& s : herd) {
    if (s.flashes) --s.flashes;
    if (s.slow) --s.slow;
    if (s.mark) --s.mark;
    if (s.burn && --s.burn % 20 == 0 && !s.shielded && s.hp > 0) {
      const int damage = std::min(s.hp, s.elite == 3 ? 6 : 12);
      s.hp -= damage;
      if (s.burnOwner >= 0 && players[s.burnOwner].present) {
        auto& f = players[s.burnOwner].body;
        f.damage += damage;
        if (!s.hp) { s.killer = s.burnOwner; f.reward(); }
      }
    }
    if (s.hp <= 0) continue;
    s.at = arena().move(s.at, s.impulse * (1.f / kHz), s.radius);
    s.impulse = s.impulse * .84f;
    const int index = nearest(s.at);
    if (s.freeze) --s.freeze;
    else if (index >= 0) {
      if (s.elite) eliteStep(s, index);
      attack(s, index);
    }
    if (map == 0) {
      for (const auto& b : layout().boxes) {
        if (b.material != 2 || std::abs(s.at.x - b.center.x) > s.radius + .8f ||
            std::abs(s.at.z - b.center.z) > b.half.z + .8f || now % 15 != 0) continue;
        if (!s.shielded) s.hp -= 48;
        s.slow = 60;
        event(Fx::Hazard, 0, s.at, {}, 48);
      }
    }
    s.history.record(now, s.at);
  }
  for (const auto& s : herd) {
    if (s.boss()) bossHp = std::max(0, s.hp);
    if (s.hp <= 0) {
      ++slain;
      score += s.boss() ? 2500 : s.elite ? 220 : 100;
      if (s.elite == 2 && hazards.size() < 24)
        hazards.push_back({7, s.at, {}, 3.5f, 12, 52, 21});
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

void Run::guards() {
  for (int i = 0; i < 3 + team && herd.size() < 36; ++i) {
    const auto pos = layout().nodes[1 + (i + formations + sector) % 4];
    Vec spare = pos + Vec{2, -2};
    if (i >= 4 && !arena().free(spare, 1)) spare = pos + Vec{-2, 2};
    spawn(i % 3 == 0 ? Breed::Tank : i % 3 == 1 ? Breed::Spitter : Breed::Ram,
          i < 4 || !arena().free(spare, 1) ? pos : spare);
    auto& guard = herd.back();
    guard.escort = true;
    guard.hp = guard.maxHp = guard.maxHp * 3 / 2;
    ++escorts;
  }
}

void Run::rally() {
  if (seals == 0) return;
  const int target = nearest(objective);
  if (target < 0 || (players[target].body.at - objective).len() > 2.75f) return;
  score += 140;
  resupply(42,8);
  --seals;
  if (seals == 0) return;
  // Cross the arena instead of circling an inactive boss. Touching each
  // relay releases one new squad. There is never a mandatory wait timer.
  objective=layout().nodes[1+(formations+seals*3)%4];
  guards();
}

void Run::regroup() {
  if (bossHp <= 0) return;
  if (escorts > 0 || seals > 0) {
    escorts = static_cast<int>(std::count_if(herd.begin(), herd.end(), [](const Sheep& s) { return s.escort; }));
    if (escorts == 0 && seals > 0) rally();
    if (escorts == 0 && seals == 0) {
      for (auto& s : herd) if (s.boss()) {
        s.shielded = false;
        s.state = Intent::Dizzy;
        s.timer = 115;
        event(Fx::Crash, host, s.at);
      }
      resupply(60,10);
    }
    return;
  }
  const int rounds = goal == Goal::King ? 3 : 2;
  if (formations >= rounds || bossHp * (rounds+1) > bossMax * (rounds-formations)) return;
  ++formations;
  if (story()) {
    seals = goal == Goal::King ? 4 : 3;
    objective = layout().nodes[1+(formations+seals*3)%4];
  }
  for (auto& s : herd) if (s.boss()) s.shielded = true;
  guards();
  if (!escorts && !seals) for (auto& s : herd) s.shielded = false;
}

void Run::hazardsStep() {
  for (auto& h : hazards) {
    if (h.delay > 0) { --h.delay; continue; }
    if (h.life <= 0) continue;
    --h.life;
    h.at = h.at + h.dir * (1.f / kHz);
    for (int i = 0; i < 4; ++i) {
      auto& p = players[i];
      if (!p.present || (p.body.at - h.at).len() > h.radius) continue;
      wound(i, h.damage, h.at, (p.body.at - h.at).unit() * 9.f);
    }
  }
  std::erase_if(hazards, [](const Hazard& h) { return h.life <= 0; });
}
}  // namespace ac::remix
