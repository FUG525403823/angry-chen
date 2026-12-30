#include "remix/run.hpp"

namespace ac::remix {
void Run::dropAmmo(const Sheep& s) {
  if (s.boss() || (!s.elite && ++ordinaryKills % (difficulty?5:6) != 0)) return;
  if (packs.size() >= kMaxPacks) packs.pop_front();
  packs.push_back({s.at, s.elite != 0});
}

void Run::supplies(int slot) {
  auto& p = players[slot];
  for (int& ticks : p.stationLock) if (ticks > 0) --ticks;
  const auto& f = p.body;
  if (!f.grounded || f.hp <= 0 || f.role == 2) return;
  for (auto& pack : packs) {
    const int mask = 1 << slot;
    if ((pack.collected & mask) || (pack.at - f.at).len() > 1.65f) continue;
    pack.collected |= mask;
    p.stock(pack.large ? 45 : 15, pack.large ? 9 : 3);
    event(Fx::Pickup, slot, pack.at, {}, 0, pack.large ? 2 : 1);
  }
  if (f.stagger || p.revive || !(p.input.controls.held & Use)) return;
  for (int i = 0; i < 2; ++i) {
    const auto pos = layout().stations[i];
    if (p.stationLock[i] || (f.at - pos).len() > 2.5f) continue;
    p.stock(90, 18);
    p.stationLock[i] = 45 * kHz;
    event(Fx::Pickup, slot, pos, {}, 0, 3);
  }
}
}  // namespace ac::remix
