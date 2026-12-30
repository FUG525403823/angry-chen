#pragma once
#include "remix/input.hpp"
#include <string>
#include <string_view>
#include <vector>

namespace ac::remix {
using Token = std::uint64_t;
enum class Packet { Hello = 1, Welcome, Input, State, Reject, Resume, Herd, Bye, Effects, Roster, Versus };
constexpr int kMaxDatagram = 1200;
constexpr int kBurst = 12;

// Explicit little-endian encoding. Never serialize native padding, enum widths or floats.
struct Writer {
  std::vector<std::uint8_t> bytes;
  explicit Writer(Packet type) {
    bytes.reserve(256);
    u16(0x4341); u8(kProtocol); u8(static_cast<int>(type)); u32(kContent);
  }
  void u8(int x) { bytes.push_back(static_cast<std::uint8_t>(x)); }
  void u16(int x) { u8(x); u8(static_cast<std::uint16_t>(x) >> 8); }
  void u32(std::uint32_t x) { u16(static_cast<int>(x & 65535)); u16(static_cast<int>(x >> 16)); }
  void token(Token x) { u32(static_cast<Tick>(x)); u32(static_cast<Tick>(x >> 32)); }
  void fixed(float x) { u16(static_cast<int>(std::lround(x * 100.f))); }
  void pos(Vec v) { fixed(v.x); fixed(v.z); }
  void str(std::string_view s) {
    u8(static_cast<int>(s.size()));
    bytes.insert(bytes.end(), s.begin(), s.end());
  }
};
struct Reader {
  std::span<const std::uint8_t> bytes;
  std::size_t index = 0;
  bool valid = true;
  int u8() {
    if (index >= bytes.size()) { valid = false; return 0; }
    return bytes[index++];
  }
  int i8() { return static_cast<std::int8_t>(u8()); }
  int u16() { const int a = u8(); return a | (u8() << 8); }
  Tick u32() { const auto a = static_cast<Tick>(u16()); return a | (static_cast<Tick>(u16()) << 16); }
  Token token() { const auto a = u32(); return a | (static_cast<Token>(u32()) << 32); }
  float fixed() { return static_cast<float>(static_cast<std::int16_t>(u16())) * .01f; }
  std::string str(int limit) {
    const int size = u8();
    if (size > limit || index + size > bytes.size()) { valid = false; return {}; }
    const std::string s(bytes.begin() + index, bytes.begin() + index + size);
    index += size;
    return s;
  }
  bool done() const { return valid && index == bytes.size(); }
  bool header(Packet& kind) {
    if (bytes.size() > kMaxDatagram || u16() != 0x4341 || u8() != kProtocol) return false;
    kind = static_cast<Packet>(u8());
    return u32() == kContent && valid;
  }
  template<class T> void pose(T& a) {
    a.yaw = fixed(); a.pitch = fixed(); a.x = i8(); a.z = i8();
    if (std::abs(a.yaw) > 180.01f || std::abs(a.pitch) > 85.01f ||
        std::abs(a.x) > 1 || std::abs(a.z) > 1) valid = false;
  }
};

// The token is consumed by the endpoint router first. Decode to temporary storage
// so a malformed tail cannot acknowledge actions or mutate movement.
inline bool acceptInput(Reader& r, Tick now, Tick phase, Inbox& inbox) {
  Controls c{};
  c.frame = r.u32();
  c.seen = r.u32();
  const Tick fromPhase = r.u32();
  r.pose(c);
  c.held = r.u8();
  const int count = r.u8();
  if (count > kBurst || c.held > 31 || c.seen > now || c.frame == 0) return false;
  std::array<Action, kBurst> actions{};
  for (int i = 0; i < count; ++i) {
    auto& a = actions[i];
    a.seq = r.u32(); a.seen = r.u32(); a.phase = r.u32();
    a.op = static_cast<Op>(r.u8());
    a.value = a.op == Op::Kit || a.op == Op::Configure ? r.u16() : r.u8();
    r.pose(a);
    if (a.op < Op::Fire || a.op >= Op::Max || a.seen > now || !a.seq) return false;
  }
  if (!r.done()) return false;
  if (fromPhase == phase) inbox.sample(c, now);
  for (int i = 0; i < count; ++i) inbox.receive(actions[i]);
  return true;
}
}  // namespace ac::remix
