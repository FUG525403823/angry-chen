#include "remix/service.hpp"
#include "server/shutdown.hpp"
#include <algorithm>
#include <charconv>
#include <chrono>
#include <cstdio>
#include <thread>

namespace ac::remix {
namespace {
bool validName(std::string_view name) {
  if (name.empty()) return false;
  for (const unsigned char ch : name)
    if (ch < 32 || ch == 127 || ch == '<' || ch == '>') return false;
  return true;
}
}  // namespace

void Service::send(net::Endpoint to, const Writer& w) {
  if (w.bytes.size() <= kMaxDatagram) socket.sendTo(to, w.bytes);
}

void Service::reject(net::Endpoint to, Token nonce, Reject why) {
  Writer w(Packet::Reject);
  w.token(nonce);
  w.u8(static_cast<int>(why));
  send(to, w);
}
void Service::welcome(int code, int slot) {
  auto& room = rooms.at(code);
  const auto& peer = room.peers[slot];
  const auto& p = room.member(slot);
  Writer w(Packet::Welcome);
  w.token(peer.nonce); w.token(peer.token); w.u16(code); w.u8(slot);
  w.u32(p.input.ack); w.u32(p.input.controls.frame);
  send(peer.address, w);
  if(room.match) {
    send(peer.address,rosterPacket(*room.match,peer.token));
    send(peer.address,versusPacket(*room.match,peer.token,slot));
    return;
  }
  send(peer.address, statePacket(room.run, peer.token, slot));
  for(int page=0;page<herdPages(room.run);++page) send(peer.address, herdPacket(room.run, peer.token,page));
}
void Service::receive(net::Endpoint from, std::span<const std::uint8_t> bytes) {
  Reader r{bytes};
  Packet type{};
  if (!r.header(type)) {
    if (bytes.size() >= 16 && bytes[0] == 'A' && bytes[1] == 'C' && bytes[3] == 1) {
      Reader version{bytes.subspan(8)};
      reject(from, version.token(), Reject::Version);
    }
    return;
  }
  const Token key = r.token();
  if (!key || !r.valid) return;
  if (type == Packet::Hello) {
    int code = r.u16();
    const int mode = r.u8(), map = r.u8(), level = r.u8();
    const auto name = r.str(24);
    // In a challenge the destination byte is a boss ID. Only the server
    // resolves its home, including when a client retries the greeting.
    const bool challenge=mode==static_cast<int>(Mode::Challenge);
    const bool versus=mode==static_cast<int>(Mode::Versus);
    if (!r.done() || !validName(name) || mode > static_cast<int>(Mode::Versus) || (solo && versus) ||
        map >= (versus?2:challenge?kBossCount:static_cast<int>(kMaps.size())) || level >= static_cast<int>(kDifficulties.size()))
      return reject(from, key, Reject::Invalid);
    for (auto& [id, room] : rooms) {
      for (int i = 0; i < room.limit(); ++i) {
        const auto& old = room.peers[i];
        if (old.address == from && old.nonce == key && room.member(i).present)
          return welcome(id, i);
      }
    }
    if (!code) {
      if (rooms.size() >= (solo ? 1u : 64u)) return reject(from, key, Reject::Busy);
      code = 1000 + static_cast<int>(entropy() % 9000);
      while (rooms.contains(code)) code = code == 9999 ? 1000 : code + 1;
      if(versus) {
        auto& match=rooms[code].match;
        match=std::make_unique<Versus>();
        match->map=map;match->runId=entropy()>>1;
      }
      auto& run = rooms[code].run;
      run.mode = static_cast<Mode>(mode);
      run.selectedBoss=challenge?map:-1;
      run.map = run.story() ? 0 : challenge?kBossHome[map]:map;
      run.difficulty = level;
      run.seed = entropy() | 1;
      run.local = solo;
    } else if (solo || !rooms.contains(code)) {
      return reject(from, key, Reject::Missing);
    }
    auto& room = rooms.at(code);
    if(versus!=static_cast<bool>(room.match)) return reject(from,key,Reject::WrongRoom);
    if (room.phase() != Phase::Lobby) return reject(from, key, Reject::Playing);
    const int slot = room.match?room.match->add(name):room.run.add(name);
    if (slot < 0) return reject(from, key, Reject::Full);
    const Token token = (static_cast<Token>(entropy()) << 32) | entropy();
    room.peers[slot] = {from, token ? token : 1u, key};
    joined = true;
    return welcome(code, slot);
  }
  for (auto& [code, room] : rooms) {
    for (int i = 0; i < room.limit(); ++i) {
      auto& peer = room.peers[i];
      auto& p = room.member(i);
      if (!p.present || peer.token != key) continue;
      if (type == Packet::Resume) {
        const auto nonce = r.token();
        if (!nonce || nonce != peer.nonce || !r.done()) return;
        peer.address = from;
        p.heard = room.tick();
        p.online = true;
        return welcome(code, i);
      }
      if (!(peer.address == from)) return;
      if (type == Packet::Bye && r.done()) {
        if(room.match) room.match->remove(i); else room.run.remove(i);
        return;
      }
      const auto frame=p.input.controls.frame;
      if (type == Packet::Input && acceptInput(r, room.tick(), room.inputEpoch(i), p.input)) {
        if(room.match && p.input.controls.frame!=frame) {
          auto& delay=room.match->players[i].pingMs;
          const auto seen=p.input.controls.seen;
          if(seen>0 && seen<=room.tick()) {
            const int lag=static_cast<int>(std::min<Tick>(room.tick()-seen,100))*1000/kHz;
            const int measured=std::max(0,lag-(room.phase()==Phase::Fight?40:0));
            delay=delay?(delay*4+measured)/5:measured;
          }
        }
        p.heard = room.tick();
        p.online = true;
      }
      return;
    }
  }
  if (type == Packet::Resume) {
    const auto nonce = r.token();
    if (r.done()) reject(from, nonce, Reject::Expired);
  }
}
void Service::poll() {
  std::array<std::uint8_t, kMaxDatagram + 1> buf{};
  net::Endpoint from{};
  for (int i = 0; i < 256; ++i) {
    const int n = socket.recvFrom(from, buf);
    if (n <= 0) break;
    if (n <= kMaxDatagram) receive(from, std::span(buf).first(static_cast<std::size_t>(n)));
  }
}
void Service::step() {
  ++idle;
  for (auto& [code, room] : rooms) {
    (void)code;
    if(room.match) {
      auto& match=*room.match;
      match.step();
      for(int i=0;i<kSeats;++i) {
        const auto& p=match.players[i];
        if(!p.present || !p.online) continue;
        idle=0;
        if(match.now%(match.phase==Phase::Fight?2:5)) continue;
        auto& dst=room.peers[i];
        // State is intentionally undecodable without the matching roster.
        // Repeat changes for a short burst so losing one update cannot freeze
        // the view or trigger an unnecessary socket replacement.
        if(dst.roster!=match.revision) dst.repeatUntil=match.now+16;
        if(match.now<dst.repeatUntil || match.now%(match.phase==Phase::Fight?kHz:20)==0) {
          send(dst.address,rosterPacket(match,dst.token));
          dst.roster=match.revision;
        }
        send(dst.address,versusPacket(match,dst.token,i));
        if(match.phase==Phase::Fight && !match.events.empty() && match.events.back().tick+14>=match.now)
          send(dst.address,eventPacket(match,dst.token));
      }
      continue;
    }
    auto& run = room.run;
    run.step();
    for (int i = 0; i < room.limit(); ++i) {
      const auto& p = run.players[i];
      if (!p.present || !p.online) continue;
      if (run.now - p.heard < 2 * kHz) idle = 0;
      if (run.now % (run.phase == Phase::Fight ? 2 : 5)) continue;
      const auto& dst = room.peers[i];
      send(dst.address, statePacket(run, dst.token, i));
      if (run.phase == Phase::Fight) {
        for(int page=0;page<herdPages(run);++page) send(dst.address, herdPacket(run, dst.token,page));
        if (!run.events.empty() && run.events.back().tick + 14 >= run.now)
          send(dst.address, eventPacket(run, dst.token));
      }
    }
  }
  std::erase_if(rooms, [](const auto& item) { return !item.second.people(); });
}

int serve(int argc, char** argv) {
  using namespace std::chrono;
  Service service;
  int port = 8788;
  bool loopback = false;
  for (int i = 1; i < argc; ++i) {
    const std::string_view arg(argv[i]);
    if (arg == "--v3" || arg == "--serve") continue;
    if (arg == "--loopback") { loopback = true; continue; }
    if (arg == "--solo") { service.solo = true; continue; }
    if (!arg.starts_with("--udp-port=")) return 2;
    const auto value = arg.substr(std::string_view("--udp-port=").size());
    const auto result = std::from_chars(value.data(), value.data() + value.size(), port);
    if (result.ec != std::errc{} || result.ptr != value.data() + value.size() || port < 0 || port > 65535)
      return 2;
  }
  if (!service.socket.bind(service.solo ? 0 : static_cast<std::uint16_t>(port), service.solo || loopback)) {
    std::fprintf(stderr, "Cannot bind remix UDP port\n");
    return 1;
  }
  ac::server::installShutdownHandlers();
  std::printf("AC4 %u %08x\n", static_cast<unsigned>(service.socket.boundPort()), kContent);
  std::fflush(stdout);
  auto next = steady_clock::now();
  while (!ac::server::isStopRequested()) {
    service.poll();
    const auto now = steady_clock::now();
    if (now >= next) {
      service.step();
      next += milliseconds(1000 / kHz);
      if (now > next + milliseconds(200)) next = now;
      if (service.solo && ((service.joined && service.rooms.empty()) || service.idle >= 32 * kHz)) break;
    }
    std::this_thread::sleep_for(milliseconds(1));
  }
  return 0;
}
}  // namespace ac::remix
