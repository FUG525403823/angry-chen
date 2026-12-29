using System;

namespace Ac.Remix
{
    // The same planar contact solver as Arena::move. Only use authoritative
    // shapes from the snapshot here, never the interpolated render transforms.
    internal sealed class Contacts
    {
        readonly Point[] center=new Point[Data.MaxHerd+8];
        readonly float[] radii=new float[Data.MaxHerd+8];
        int count;
        MapData map;
        float pushX,pushZ;

        void Add(float x,float z,float r)
        {
            center[count]=new Point(x,z);
            radii[count++]=r+Data.PlayerRadius;
        }

        public void Read(State s,Herd flock,int slot,Point at,bool dashing=false)
        {
            map=Data.Maps[s.Map]; count=0; pushX=pushZ=0;
            if(s.Goal==Goal.Evac && s.Picked!=15) {
                for(int i=0;i<4;i++) if((s.Picked&(1<<i))==0) {
                    var p=map.Nodes[i+1];
                    Add(p.X,p.Z,Data.CacheRadius);
                }
            } else if(s.Goal==Goal.Escort || s.Transporting) {
                bool shuttle=s.Mode==Mode.Tour && s.Goal==Goal.Escort;
                float t=s.Progress*(shuttle?8f:4f)/Math.Max(1,s.Required);
                int k=Math.Max(0,Math.Min(3,(int)(t>=4?8-t:t)));
                var a=map.Route[k];var b=map.Route[k+1];
                float x=b.X-a.X,z=b.Z-a.Z;
                float scale=Data.CartOffset/(float)Math.Sqrt(x*x+z*z);
                for(int i=-1;i<=1;i++) Add(s.Objective.X+x*scale*i,s.Objective.Z+z*scale*i,Data.CartRadius);
            }
            MovingParts(s,at);
            for(int i=0;i<flock.Count;i++) {
                var sheep=flock.Rows[i];
                if(sheep.Hp<=0 || sheep.Intent==Intent.Burrow) continue;
                Add(sheep.At.X,sheep.At.Z,sheep.Radius);
                if(!sheep.Worm || dashing) continue;
                for(int j=1;j<sheep.Length;j++) {
                    var link=flock.Links[sheep.First+j].At;
                    float x=at.X-link.X,z=at.Z-link.Z,d=(float)Math.Sqrt(x*x+z*z);
                    float gap=Data.PlayerRadius+Data.WormRadius-d;
                    if(gap<=0 || d<.0001f) continue;
                    pushX+=x/d*gap*3; pushZ+=z/d*gap*3;
                }
            }
            for(int i=0;i<4;i++) {
                var p=s.Players[i];
                if(i==slot || !p.Online || p.Hp<=0) continue;
                float x=at.X-p.At.X,z=at.Z-p.At.Z,d=(float)Math.Sqrt(x*x+z*z);
                float width=Data.PlayerRadius*2;
                if(d>=width) continue;
                float weight=(1-d/width)*Data.AllyPush;
                pushX+=(d<.0001f?(slot<i?-1:1):x/d)*weight;
                pushZ+=(d<.0001f?0:z/d)*weight;
            }
        }
        void Segment(Point at,float x,float z,float dx,float dz,float from,float to,float radius)
        {
            float t=Math.Max(from,Math.Min(to,(at.X-x)*dx+(at.Z-z)*dz));
            Add(x+dx*t,z+dz*t,radius);
        }
        // Sample the same encounter tick as the animated meshes. Actor snapshots
        // remain authoritative if a rotating arm pushes a player against cargo.
        void MovingParts(State s,Point at)
        {
            int t=s.Elapsed;
            if(s.Map==1) {
                float a=t*Data.CarouselDegrees*(float)Math.PI/180;
                Segment(at,Data.CarouselX,Data.CarouselZ,(float)Math.Sin(a),(float)Math.Cos(a),-Data.CarouselHalf,Data.CarouselHalf,Data.CarouselRadius);
                Segment(at,-(map.Limit+Data.Offstage)+(t%Data.TrainPeriod)*Data.TrainSpeed,Data.TrainZ,1,0,-Data.TrainHalf,Data.TrainHalf,Data.TrainRadius);
            } else if(s.Map==3) {
                for(int lane=-1;lane<=1;lane+=2) {
                    int time=(t+(lane>0?Data.CartOffsetTicks:0))%Data.CartPeriod;
                    Segment(at,lane*Data.CartLane,lane*(time*Data.CartSpeed-map.Limit-Data.Offstage),0,1,-Data.TrolleyHalf,Data.TrolleyHalf,Data.TrolleyRadius);
                }
            } else if(s.Map==4) {
                float a=(Data.PaddleAngle-Data.PaddleArc*(float)Math.Sin(t*Data.PaddleRate))*(float)Math.PI/180;
                for(int side=-1;side<=1;side+=2)
                    Segment(at,side*Data.PaddleX,Data.PaddleZ,(float)Math.Sin(-side*a),(float)Math.Cos(a),0,Data.PaddleLength,Data.PaddleRadius);
            }
        }

        public Point Move(Point p,float dx,float dz,float dt=0)
        {
            dx+=pushX*dt; dz+=pushZ*dt;
            int steps=1+(int)((float)Math.Sqrt(dx*dx+dz*dz)/Data.TravelStep);
            dx/=steps; dz/=steps;
            const float r=Data.PlayerRadius;
            for(int n=0;n<steps;n++) {
                float x=p.X,z=p.Z;
                if(map.Free(x+dx,z,r)) x+=dx;
                if(map.Free(x,z+dz,r)) z+=dz;
                bool touch=false;
                for(int i=0;i<count;i++) {
                    float u=x-center[i].X,v=z-center[i].Z,d=u*u+v*v,gap=radii[i];
                    if(d>=gap*gap) continue;
                    float k=(gap+.0001f)/(float)Math.Sqrt(Math.Max(d,1e-8f));
                    float a=center[i].X+(d<1e-8f?gap+.0001f:u*k),b=center[i].Z+(d<1e-8f?0:v*k);
                    if(map.Free(a,b,r)) {x=a;z=b;}
                    touch=true;
                }
                if(touch) for(int i=0;i<count;i++) {
                    float u=x-center[i].X,v=z-center[i].Z,oldX=p.X-center[i].X,oldZ=p.Z-center[i].Z;
                    if(u*u+v*v+.00001f<Math.Min(radii[i]*radii[i],oldX*oldX+oldZ*oldZ)) { x=p.X;z=p.Z;break; }
                }
                p=new Point(x,z);
            }
            return p;
        }
    }
}
