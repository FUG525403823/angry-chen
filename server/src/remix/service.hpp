#pragma once
#include "net/udp_socket.hpp"
#include "remix/run.hpp"
#include <map>
#include <random>

namespace ac::remix {
struct Peer {
  net::Endpoint address{};
  Token token = 0, nonce = 0;
};
struct Table {
  Run run;
  std::array<Peer,4> peers{};
};
enum class Reject { Version = 1, Invalid, Missing, Playing, Full, Expired, Busy };
struct Service {
  net::UdpSocket socket;
  std::map<int, Table> rooms;
  std::random_device entropy;
  bool solo = false;
  Tick idle = 0;
  bool joined = false;
  void poll();
  void receive(net::Endpoint from, std::span<const std::uint8_t> packet);
  void step();
  void send(net::Endpoint to, const Writer& w);
  void welcome(int code, int slot);
  void reject(net::Endpoint to, Token nonce, Reject why);
};
Writer statePacket(const Run& r, Token key, int slot);
inline int herdPages(const Run& r) {
  static_assert(kMaxHerd==2*kPackRows);
  return r.herd.size()>kPackRows ? 2 : 1;
}
Writer herdPacket(const Run& r, Token key, int page=0);
Writer eventPacket(const Run& r, Token key);
int serve(int argc, char** argv);
}  // namespace ac::remix
