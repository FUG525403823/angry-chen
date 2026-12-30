#pragma once
#include <algorithm>
#include <array>
#include <cmath>
#include <span>

namespace ac::remix {

constexpr float kRad = 0.01745329252f;
struct Vec {
  float x = 0, z = 0;
  Vec operator+(Vec b) const { return {x + b.x, z + b.z}; }
  Vec operator-(Vec b) const { return {x - b.x, z - b.z}; }
  Vec operator*(float s) const { return {x * s, z * s}; }
  float dot(Vec b) const { return x * b.x + z * b.z; }
  float len() const { return std::sqrt(dot(*this)); }
  Vec unit() const { const float n = len(); return n > 0.0001f ? (*this) * (1.f / n) : Vec{}; }
  Vec right() const { return {z, -x}; }
  float yaw() const { return std::atan2(x, z) / kRad; }
};
inline Vec forward(float yaw) { return {std::sin(yaw * kRad), std::cos(yaw * kRad)}; }

struct Box {
  Vec center, half;
  float height;
  int material;
};
// A zero height disc is a live actor. Only physical props stop a shot.
struct Disc { Vec center; float radius, height = 0; };
// Solid volume with an optional inclined top. The two gradients are the
// height change per horizontal metre. Overlapping floors share an XZ footprint.
struct Volume {
  Vec center, half;
  float bottom, top;
  Vec grade;
  int material;
  bool near(Vec at, float radius) const {
    return std::abs(at.x-center.x)<half.x+radius && std::abs(at.z-center.z)<half.z+radius;
  }
  float roof(Vec at) const {
    auto v=at-center;
    return top+std::clamp(v.x,-half.x,half.x)*grade.x+std::clamp(v.z,-half.z,half.z)*grade.z;
  }
};
struct Arena {
  float limit = 24;
  std::span<const Box> boxes{};
  std::span<const Disc> contacts{};
  float step = .15f;
  std::span<const Volume> volumes{};
  float endZone=0;
  bool layered() const { return endZone>0; }
  // Test the complete body, including overhead clearance after a step up.
  bool support(Vec at, float radius, float feet, float body, float rise,
               float& floor, float& ceiling) const {
    if(std::abs(at.x)+radius>limit || std::abs(at.z)+radius> endZone) return false;
    floor=0; ceiling=100;
    for(const auto& b:volumes) {
      if(!b.near(at,radius)) continue;
      const float y=b.roof(at);
      if(y<=feet+rise+.001f) floor=std::max(floor,y);
      else ceiling=std::min(ceiling,b.bottom);
    }
    return std::max(floor,feet)+body<=ceiling+.001f;
  }
  Vec travel(Vec p, Vec delta, float radius,float body,float& feet,float rise) const {
    const int steps=1+static_cast<int>(delta.len()/step);
    delta=delta*(1.f/static_cast<float>(steps));
    auto advance=[&](Vec dest) {
      float bottom=0,top=0;
      if(!support(dest,radius,feet,body,rise,bottom,top)) return;
      p=dest;
      if(bottom>feet || (rise>0 && feet-bottom<=rise)) feet=bottom;
    };
    for(int i=0;i<steps;++i) {
      if(delta.x!=0) advance({p.x+delta.x,p.z});
      if(delta.z!=0) advance({p.x,p.z+delta.z});
    }
    return p;
  }
  bool free(Vec p, float r) const {
    if (std::max(std::abs(p.x), std::abs(p.z)) + r > limit) return false;
    for (const auto& b : boxes)
      if (std::abs(p.x - b.center.x) < b.half.x + r &&
          std::abs(p.z - b.center.z) < b.half.z + r) return false;
    return true;
  }
  // Project each short movement onto the contact tangent. A constraint may
  // push against another wall/body, so accept only positions that improve or
  // preserve every separation. This also lets a reconnected player escape.
  Vec move(Vec p, Vec delta, float r) const {
    const int steps = 1 + static_cast<int>(delta.len() / step);
    delta = delta * (1.f / static_cast<float>(steps));
    for (int i = 0; i < steps; ++i) {
      Vec v = p;
      if (free({v.x + delta.x, v.z}, r)) v.x += delta.x;
      if (free({v.x, v.z + delta.z}, r)) v.z += delta.z;
      bool touched = false;
      for (const auto& b : contacts) {
        const float gap = r + b.radius;
        const Vec d = v - b.center;
        if (d.dot(d) >= gap*gap) continue;
        const Vec normal = d.dot(d) < 1e-8f ? Vec{1,0} : d.unit();
        const Vec next = b.center + normal * (gap + .0001f);
        if (free(next,r)) v = next;
        touched = true;
      }
      if (touched) for (const auto& b : contacts) {
        const Vec d = v-b.center, before=p-b.center;
        const float gap=r+b.radius;
        if (d.dot(d)+.00001f < std::min(gap*gap,before.dot(before))) { v=p; break; }
      }
      p = v;
    }
    return p;
  }
  // Segment vs extruded scenery. The horizontal ray uses metres along XZ.
  static bool slab(float start, float dir, float half, float& nearT, float& farT) {
    if (std::abs(dir) < .00001f) return std::abs(start) <= half;
    float a = (-half - start) / dir, b = (half - start) / dir;
    if (a > b) std::swap(a, b);
    nearT = std::max(nearT, a);
    farT = std::min(farT, b);
    return nearT <= farT;
  }
  float trace(Vec origin, Vec dir, float distance, float y = 1.55f, float slope = 0, float pad = 0) const {
    for (const auto& b : boxes) {
      float nearT = 0, farT = distance;
      const Vec p = origin - b.center;
      if (slab(p.x, dir.x, b.half.x + pad, nearT, farT) &&
          slab(p.z, dir.z, b.half.z + pad, nearT, farT) &&
          slab(y - b.height * .5f, slope, b.height * .5f, nearT, farT))
        distance = nearT;
    }
    for(const auto& b:volumes) {
      float lo=0,hi=distance;
      const Vec v=origin-b.center;
      if(!slab(v.x,dir.x,b.half.x+pad,lo,hi) ||
         !slab(v.z,dir.z,b.half.z+pad,lo,hi)) continue;
      // Clip against y>=bottom and y<=top+grade.(p-center).
      auto clip=[&](float h,float dh) {
        if(std::abs(dh)<.00001f) return h>=0;
        if(dh>0) lo=std::max(lo,-h/dh);
        else hi=std::min(hi,-h/dh);
        return lo<=hi;
      };
      if(clip(y-b.bottom,slope) && clip(b.top+b.grade.dot(v)-y,b.grade.dot(dir)-slope))
        distance=lo;
    }
    for (const auto& body:contacts) {
      if (body.height<=0) continue;
      const auto offset=body.center-origin;
      const float along=offset.dot(dir), across=offset.dot(dir.right());
      const float chord=(body.radius+pad)*(body.radius+pad)-across*across;
      if(chord<0) continue;
      const float extent=std::sqrt(chord);
      float first=std::max(0.f,along-extent),last=std::min(distance,along+extent);
      if(first<=last && slab(y-body.height*.5f,slope,body.height*.5f,first,last)) distance=first;
    }
    return distance;
  }
};
}  // namespace ac::remix
