#pragma once
#include "remix/geometry.hpp"
#include <vector>

namespace ac::remix {
// Visibility graph over expanded cover corners. Each map loads two clearances,
// so a large boss never plans a route through a gap for the small flock.
class Paths {
  Arena arena_{};
  float pad_ = 0;
  std::vector<Vec> points_;
  std::vector<float> distance_;

  // Players and smaller bodies may stand closer to a shelf than the clearance
  // of this graph. Project those endpoints out before tracing to a corner.
  Vec project(Vec v) const {
    const float limit=arena_.limit-pad_-.02f;
    v={std::clamp(v.x,-limit,limit),std::clamp(v.z,-limit,limit)};
    for (const auto& b:arena_.boxes) {
      Vec offset=v-b.center;
      const float x=b.half.x+pad_+.018f-std::abs(offset.x);
      const float z=b.half.z+pad_+.018f-std::abs(offset.z);
      if (x<=0 || z<=0) continue;
      if(x<z) v.x+=std::copysign(x,offset.x);
      else v.z+=std::copysign(z,offset.z);
    }
    return v;
  }

  bool visible(Vec a, Vec b) const {
    const Vec d = b - a;
    return arena_.trace(a, d.unit(), d.len(), .1f, 0, pad_) >= d.len() - .001f;
  }

 public:
  void build(Arena a, float pad) {
    if (a.boxes.data()==arena_.boxes.data() && a.boxes.size()==arena_.boxes.size() &&
        pad==pad_ && a.limit==arena_.limit) return;
    arena_ = a;
    pad_ = pad;
    points_.clear();
    for (const auto& b : a.boxes)
      for (int i : {-1, 1}) for (int j : {-1, 1}) {
        Vec p = b.center + Vec{static_cast<float>(i) * (b.half.x + pad + .12f),
                               static_cast<float>(j) * (b.half.z + pad + .12f)};
        if (a.free(p, pad)) points_.push_back(p);
      }
    const auto n = points_.size();
    distance_.assign(n*n, 1e6f);
    for (std::size_t i = 0; i < n; ++i) for (std::size_t j = 0; j <= i; ++j)
      if (visible(points_[i], points_[j]))
        distance_[i*n+j] = distance_[j*n+i] = (points_[i] - points_[j]).len();
    for (std::size_t k = 0; k < n; ++k) for (std::size_t i = 0; i < n; ++i)
      for (std::size_t j = 0; j < n; ++j)
        distance_[i*n+j] = std::min(distance_[i*n+j], distance_[i*n+k] + distance_[k*n+j]);
  }
  Vec next(Vec from, Vec to) const {
    from=project(from);
    const auto destination=to;
    to=project(to);
    if (visible(from, to)) return destination;
    const auto n = points_.size();
    std::vector<float> tail(n, 1e6f);
    for (std::size_t j = 0; j < n; ++j)
      if (visible(points_[j], to)) tail[j] = (points_[j] - to).len();
    float best = 1e6f;
    Vec result = to;
    for (std::size_t i = 0; i < n; ++i) {
      const Vec p = points_[i];
      const float first = (from - p).len();
      if (first < .08f || first+(p-to).len()>=best || !visible(from, p)) continue;
      for (std::size_t j = 0; j < n; ++j) {
        const float cost = first + distance_[i*n+j] + tail[j];
        if (cost < best) { best = cost; result = p; }
      }
    }
    return result;
  }
};
}  // namespace ac::remix
