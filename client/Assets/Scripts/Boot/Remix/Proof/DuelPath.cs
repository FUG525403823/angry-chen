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
        public static Point Route(Court field, Point a,Point target) {
            // Two identical controllers can otherwise mirror each other
            // forever around the pillar in the freight tunnel.
            if(field.Id==0 && Math.Abs(a.X)<3.2f && Math.Abs(a.Z)<3.6f &&
               Math.Abs(target.X)<3.2f && Math.Abs(target.Z)<3.6f && a.Z*target.Z<0 &&
               !field.Visible(a,Data.StandEye,target,Data.StandEye)) target=new Point(-2,0);
            int X(int key)=>key%80-40;
            int Z(int key)=>key/80-40;
            Point At(int key)=>new Point(X(key),Z(key));
            // Replicated positions are rounded to centimetres. A grid point
            // exactly tangent to cover can still be several millimetres
            // inside it on the server. Keep the fixture clear of both edges.
            bool Free(Point p) {
                const float margin=Data.PlayerRadius+.06f;
                if(Math.Abs(p.X)+margin>field.Width || Math.Abs(p.Z)+margin>field.Depth) return false;
                foreach(var s in field.Solids)
                    if(s.Bottom<Data.StandHeight && Math.Abs(p.X-s.X)<s.W+margin &&
                       Math.Abs(p.Z-s.Z)<s.D+margin && s.Roof(p.X,p.Z)>.001f) return false;
                return true;
            }
            var path=new int[6400];
            int[] offsets={1,-1,80,-80};
            var todo=new Queue<int>();
            int start=40+(int)Math.Round(a.X)+80*(40+(int)Math.Round(a.Z)),best=start;
            path[start]=-1;todo.Enqueue(start);
            float dist=Gap(a,target);
            while(todo.Count>0) {
                int at=todo.Dequeue();var p=At(at);
                float gap=Gap(p,target);
                if(gap<dist) {best=at;dist=gap;}
                if(dist<1.1f) break;
                foreach(int offset in offsets) {
                    int k=at+offset;
                    if(path[k]!=0 || !Free(At(k))) continue;
                    if(!Free(new Point((X(k)+p.X)*.5f,(Z(k)+p.Z)*.5f))) continue;
                    path[k]=at;
                    todo.Enqueue(k);
                }
            }
            if(best==start) return target;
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
        // Hold fire until the last runner is clear of the firing line.
        // Put the two sword users on opposite ends, away from the other side.
        static readonly int[] lanes={0,-2,1,-1,3,-3,2,0};
        static Point Position(State s,int id) {
            float z=s.Map==0?-31.5f:-28;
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
