using System;

namespace Ac.Remix
{
    // The same planar contact solver as Arena::move. Only use authoritative
    // shapes from the snapshot here, never the interpolated render transforms.
    internal sealed class Contacts
    {
        readonly Point[] center=new Point[52];
        readonly float[] radii=new float[52];
        int count;
        MapData map;
        float pushX,pushZ;

        void Add(float x,float z,float r)
        {
            center[count]=new Point(x,z);
            radii[count++]=r+Data.PlayerRadius;
        }

        public void Read(State s,Herd flock,int slot,Point at)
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
            for(int i=0;i<flock.Count;i++) {
                var sheep=flock.Rows[i];
                if(sheep.Hp>0) Add(sheep.At.X,sheep.At.Z,sheep.Radius);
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
