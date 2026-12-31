using System;
using System.Collections.Generic;

namespace Ac.Remix
{
    // A loopback-only fixture shared by the packet harness and the Windows
    // player proof. It walks the same solids and submits the same controls.
    internal sealed class DuelPath
    {
        uint nextPath,tap;
        Point way;
        public static float Gap(Point a,Point b) => (float)Math.Sqrt((a.X-b.X)*(a.X-b.X)+(a.Z-b.Z)*(a.Z-b.Z));
        // All simulated seats on a thread share each court's static edges
        // and reuse search buffers. No map-sized allocations per pursuit.
        [ThreadStatic] static Dictionary<Court,Grid> grids;
        public static Point Route(Court field,Point a,Point target) {
            if(grids==null) grids=new Dictionary<Court,Grid>();
            if(!grids.TryGetValue(field,out var grid)) grids.Add(field,grid=new Grid(field));
            return grid.Next(field,a,target);
        }
        sealed class Grid
        {
            readonly int halfX,halfZ,stride;
            readonly int[] offsets,path,todo;
            readonly byte[] exits;
            Point At(int k)=>new Point(k%stride-halfX,k/stride-halfZ);
            public Grid(Court field) {
                // Border cells cannot be entered, even when the start rounds
                // onto the last metre of the map. This also prevents row wrap.
                halfX=(int)Math.Ceiling(field.Width)+2;
                halfZ=(int)Math.Ceiling(field.Depth)+2;
                stride=halfX*2+1;
                offsets=new[]{1,-1,stride,-stride};
                int count=stride*(halfZ*2+1);
                path=new int[count];todo=new int[count];exits=new byte[count];
                bool Free(Point p) {
                    // Keep centimetre-rounded snapshots clear of cover.
                    const float margin=Data.PlayerRadius+.06f;
                    if(Math.Abs(p.X)+margin>field.Width || Math.Abs(p.Z)+margin>field.Depth) return false;
                    foreach(var s in field.Solids)
                        if(s.Bottom<Data.StandHeight && Math.Abs(p.X-s.X)<s.W+margin &&
                           Math.Abs(p.Z-s.Z)<s.D+margin && s.Roof(p.X,p.Z)>.001f) return false;
                    return true;
                }
                // Check destination and midpoint. A player whose nearest
                // grid point is inside cover can still walk away from it.
                for(int k=0;k<count;k++) {
                    var dest=At(k);
                    if(!Free(dest)) continue;
                    for(int i=0;i<offsets.Length;i++) {
                        int from=k-offsets[i];
                        var p=At(from);
                        if(Free(new Point((dest.X+p.X)*.5f,(dest.Z+p.Z)*.5f)))
                            exits[from]|=(byte)(1<<i);
                    }
                }
            }
            public Point Next(Court field,Point a,Point target) {
                int x=(int)Math.Round(a.X),z=(int)Math.Round(a.Z);
                if(Math.Abs(x)>=halfX || Math.Abs(z)>=halfZ) throw new ArgumentOutOfRangeException(nameof(a));
                int start=halfX+x+stride*(halfZ+z),best=start;
                Array.Clear(path,0,path.Length);
                path[start]=-1;todo[0]=start;
                float dist=Gap(a,target);
                for(int first=0,count=1;first<count;first++) {
                    int at=todo[first];
                    float gap=Gap(At(at),target);
                    if(gap<dist) {best=at;dist=gap;}
                    if(dist<1.1f) break;
                    for(int i=0;i<offsets.Length;i++) {
                        if((exits[at]&(1<<i))==0) continue;
                        int k=at+offsets[i];
                        if(path[k]!=0) continue;
                        path[k]=at;
                        todo[count++]=k;
                    }
                }
                // Skip only corners which are clear for a standing character.
                while(best!=start) {
                    Point b=At(best);
                    float h=0;
                    if(Gap(a,b)<4 && Gap(field.Move(a,b.X-a.X,b.Z-a.Z,false,true,ref h),b)<.06f)
                        return b;
                    if(path[best]==start) return b;
                    best=path[best];
                }
                return target;
            }
        }
        // Hold fire until the last runner is clear of the firing line.
        // Put the two sword users on opposite ends, away from the other side.
        static readonly int[] lanes={0,-2,1,-1,3,-3,2,0};
        static Point Position(State s,int id) {
            float z=s.Court.Starts[0].Z;
            return id==0?new Point(-6,z):new Point(3,z+lanes[id]*.96f);
        }
        public static bool InPosition(State s) {
            for(int i=0;i<8;++i) if(s.Players[i].Hp<=0 || Gap(s.Players[i].At,Position(s,i))>.43f) return false;
            return true;
        }
        public Sample Lineup(Session g)
        {
            var s=g.State;var p=g.Me;int id=g.Slot;
            Point end=Position(s,id);
            var range=Gap(p.At,end);
            if(range>.26f) {
                bool close=range<3.5f;
                if(nextPath<=s.Tick || Gap(p.At,way)<.53f || close) {
                    nextPath=s.Tick+12;way=close?end:Route(s.Court,p.At,end);
                }
                return new Sample {Z=1,Held=range>2?Held.Sprint:range<.82f?Held.Crouch:0,
                    Yaw=(float)(Math.Atan2(way.X-p.At.X,way.Z-p.At.Z)*180/Math.PI)};
            }
            if(id==0 || !InPosition(s)) return new Sample {Yaw=90,Pitch=-1};
            int t=(s.Elapsed+id*14)%119;
            var use=new Sample {Yaw=90,Pitch=-7,Held=Held.Automatic | (t>20 && t<64?Held.Crouch:0)};
            if(t<3 && p.Grounded && !g.Pending) g.Press(Op.Jump,use);
            if(p.Rage==100 && !g.Pending) g.Press(Op.Rage,use);
            if(!p.Automatic && p.Cooldown<2 && tap<s.Tick) {
                tap=s.Tick+7;
                g.Press(Op.Fire,use);
            }
            return use;
        }
        public Sample Input(Session g)
        {
            var s=g.State;var me=g.Me;
            if(me.Hp==0) {nextPath=0;return default;}
            var court=s.Court;
            Player foe=null;
            float best=float.MaxValue;
            foreach(var p in s.Players) if(p.Present && p.Side!=me.Side && p.Hp>0) {
                float range=Gap(me.At,p.At);
                float rank=range+(court.Visible(me.At,me.Eye,p.At,p.Eye)?0:100)+(p.Immune>0?30:0);
                if(rank<best) {best=rank;foe=p;}
            }
            if(foe==null) return default;
            float d=Gap(me.At,foe.At);
            bool shoot=best<100 && d<(me.Role==2?2.95f:24);
            Point aim=foe.At;
            if(!shoot) {
                if(nextPath<=s.Tick || Gap(me.At,way)<.6f) {
                    nextPath=s.Tick+13;way=Route(court,me.At,foe.At);
                }
                aim=way;
            }
            var pose=new Sample {Yaw=(float)(Math.Atan2(aim.X-me.At.X,aim.Z-me.At.Z)*180/Math.PI),
                Pitch=shoot?(float)(Math.Atan2(foe.Eye-me.Eye,Math.Max(.01f,d))*180/Math.PI):0,
                Held=shoot?Held.Aim:Held.Sprint,Z=shoot?0:1};
            if(shoot) {
                pose.Yaw-=s.RecoilYaw;
                pose.Pitch-=s.RecoilPitch;
                if(pose.Yaw<-180) pose.Yaw+=360;
                if(pose.Yaw>180) pose.Yaw-=360;
                if(me.Automatic) pose.Held|=Held.Automatic;
                else if(me.Cooldown<=1 && tap<=s.Tick) {
                    tap=s.Tick+5;g.Press(Op.Fire,pose);
                }
                if(me.Rage>=100 && !g.Pending) g.Press(Op.Rage,pose);
                if(!me.Melee && me.Reserve[me.Gun]==0 && me.Ammo[me.Gun]==0 && !g.Pending)
                    g.Press(Op.Switch,pose,0);
            }
            return pose;
        }
    }
}
