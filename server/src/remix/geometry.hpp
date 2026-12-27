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
struct Arena {
  float limit = 24;
  std::span<const Box> boxes{};
  bool free(Vec p, float r) const {
    if (std::max(std::abs(p.x), std::abs(p.z)) + r > limit) return false;
    for (const auto& b : boxes)
      if (std::abs(p.x - b.center.x) < b.half.x + r &&
          std::abs(p.z - b.center.z) < b.half.z + r) return false;
    return true;
  }
  // Separate axes for wall slides. Substeps keep dash and knockback inside thin rails.
  Vec move(Vec p, Vec delta, float r) const {
    const int steps = 1 + static_cast<int>(delta.len() * 4);
    delta = delta * (1.f / static_cast<float>(steps));
    for (int i = 0; i < steps; ++i) {
      if (free({p.x + delta.x, p.z}, r)) p.x += delta.x;
      if (free({p.x, p.z + delta.z}, r)) p.z += delta.z;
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
    return distance;
  }
};
}  // namespace ac::remix
