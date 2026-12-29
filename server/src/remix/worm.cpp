#include "remix/run.hpp"
#include <algorithm>
#include <cmath>

namespace ac::remix {
void Run::growWorm(Sheep& s) {
  const auto tail=forward(kWormSpawnAngles[map]);
  s.heading=tail*-1.f;
  s.originalHealth=s.maxHp;
  s.links.resize(kWormLinks);
  s.trail.reserve(512);
  for(int i=0;i<kWormLinks;i++) {
    auto& node=s.links[i];
    node.at=s.at+tail*(i*kWormSpacing);
    node.history.record(now,node.at,i?kWormRadius:1.f);
    s.trail.push_back(node.at);
  }
  s.speed*=1.29f;
}

namespace {
// Traverse the path by arc length, not by simulation age. Stopping a head
// stops its tail too, and dashes cannot stretch it across a corner.
struct Cursor {
  const std::vector<Vec>& line;
  std::size_t next=1;
  Vec pos;
  explicit Cursor(const std::vector<Vec>& path):line(path),pos(path.front()){}
  Vec advance(float meters) {
    while(next<line.size() && meters>.00001f) {
      const Vec delta=line[next]-pos;
      const float distance=delta.len();
      if(distance>meters) {pos=pos+delta*(meters/distance);break;}
      pos=line[next++];
      meters-=distance;
    }
    return pos;
  }
};
}

void Run::followWorm(Sheep& s) {
  if(s.links.empty()) return;
  auto& path=s.trail;
  if((path.front()-s.at).len()>.001f) {
    if(path.size()>1 && (path.front()-path[1]).len()<.037f) path[0]=s.at;
    else path.insert(path.begin(),s.at);
  }
  Cursor curve(path);
  for(std::size_t j=0;j<s.links.size();++j) {
    auto& joint=s.links[j];
    joint.at=j?curve.advance(kWormSpacing):s.at;
    // A comic tail swipe is physical. The sampled side displacement is what
    // a gun, blade, reconnecting client and the ground warning will see.
    if(s.bossId==12 && s.state==Intent::Cast && s.skill==2 && j>0 && j+5>=s.links.size()) {
      float weight=static_cast<float>(j+6-s.links.size())*.19f;
      Vec side=(s.links[j-1].at-joint.at).unit().right();
      joint.at=arena().move(joint.at,side*(std::sin(s.timer*kRad*8.f)*weight*1.2f),kWormRadius);
    }
    joint.history.record(now,joint.at,j?kWormRadius:1.f+s.lift());
  }
  if(curve.next+1<path.size()) path.resize(curve.next+1);
}

int Run::wormTarget(const Sheep& s) const {
  int seats[4]{},count=0;
  for(int i=0;i<4;++i) if(players[i].online && players[i].body.hp>0) seats[count++]=i;
  if(!count) return -1;
  int ordinal=0;
  for(const auto& other:herd) if(other.worm() && other.hp>0 && other.id<s.id) ++ordinal;
  if(!ordinal) return nearest(s.at);
  const auto* root=leader();
  const int first=root?nearest(root->at):seats[0];
  for(int i=0;i<count;++i) if(seats[i]==first) return seats[(i+ordinal)%count];
  return seats[ordinal%count];
}

void Run::splitWorms() {
  int live=static_cast<int>(std::count_if(herd.begin(),herd.end(),[](const Sheep& s) {
    return s.worm() && s.hp>0;
  }));
  // Scan again after a cut so distinct joints hit in one tick can both
  // break. Never hold a reference into the vector across an insertion.
  for(std::size_t index=0;index<herd.size();) {
    auto& s=herd[index];
    if(!s.worm() || s.hp<2) { ++index;continue; }
    int cut=-1;
    for(int j=kMinLinks;s.canCut(j);++j) {
      if(s.links[j].wear<s.jointHealth()) continue;
      if(live<kMaxChains && herd.size()<kMaxHerd) { cut=j;break; }
      s.links[j].wear=0;
    }
    if(cut<0) { ++index;continue; }
    if(s.bossId==13 && cast.age) cast.broken=true;
    const int length=static_cast<int>(s.links.size());
    Sheep tail;
    tail.id=nextSheep++;
    tail.breed=Breed::Boss; tail.bossId=s.bossId;
    tail.radius=s.radius; tail.speed=s.speed; tail.originalHealth=s.originalHealth;
    tail.firstLink=s.firstLink+cut;
    tail.links.assign(s.links.begin()+cut,s.links.end());
    s.links.resize(cut);
    tail.at=tail.links.front().at;
    tail.heading=(tail.at-tail.links[1].at).unit();
    tail.history=tail.links.front().history;
    for(auto& pose:tail.history.samples) pose.height=0;
    tail.history.record(now,tail.at);
    Cursor curve(s.trail);
    curve.advance(kWormSpacing*cut);
    tail.trail.push_back(tail.at);
    tail.trail.insert(tail.trail.end(),s.trail.begin()+static_cast<std::ptrdiff_t>(curve.next),s.trail.end());
    s.trail.resize(curve.next);
    tail.hp=std::clamp(s.hp*(length-cut)/length,1,s.hp-1);
    tail.maxHp=std::clamp(s.maxHp*(length-cut)/length,tail.hp,s.maxHp-(s.hp-tail.hp));
    s.hp-=tail.hp;
    s.maxHp-=tail.maxHp;
    for(auto* head:{&s,&tail}) {
      head->state=Intent::Dizzy; head->timer=kSplitStun;
      head->cooldown=kSplitStun+36+(head->id%4)*14;
      head->impulse=head->target={};
      head->links[0].wear=0;
      head->contacts=0;
    }
    event(Fx::Split,std::max(0,s.killer),tail.at,s.links.back().at,tail.id,s.bossId);
    herd.push_back(std::move(tail));
    ++live;
  }
}
}  // namespace ac::remix
