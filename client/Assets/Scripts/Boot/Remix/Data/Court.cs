using System;

namespace Ac.Remix
{
    internal readonly struct Zone
    {
        public readonly string Name;
        public readonly float X,Z;
        public Zone(string name,float x,float z) {Name=name;X=x;Z=z;}
    }

    internal readonly struct Solid
    {
        public readonly float X,Z,W,D,Bottom,Top,Gx,Gz;
        public readonly Data.Surface Art;
        public Solid(float x,float z,float w,float d,float bottom,float top,float gx,float gz,Data.Surface art)
        { X=x; Z=z; W=w; D=d; Bottom=bottom; Top=top; Gx=gx; Gz=gz; Art=art; }
        public float Roof(float x,float z) =>
            Top+Math.Max(-W,Math.Min(W,x-X))*Gx+Math.Max(-D,Math.Min(D,z-Z))*Gz;
        static bool Clip(float h,float slope,ref float first,ref float last)
        {
            if(Math.Abs(slope)<.00001f) return h>=0;
            if(slope>0) first=Math.Max(first,-h/slope);
            else last=Math.Min(last,-h/slope);
            return first<=last;
        }
        public bool Blocks(Point a,float y,float dx,float dy,float dz)
        {
            float first=0,last=1,x=a.X-X,z=a.Z-Z;
            return Clip(W+x,dx,ref first,ref last) && Clip(W-x,-dx,ref first,ref last) &&
                   Clip(D+z,dz,ref first,ref last) && Clip(D-z,-dz,ref first,ref last) &&
                   Clip(y-Bottom,dy,ref first,ref last) &&
                   Clip(Top+x*Gx+z*Gz-y,dx*Gx+dz*Gz-dy,ref first,ref last);
        }
    }

    // Mirrors the authority's support, clearance and axis-slide rules. Ground
    // height is per occupant, so a player in a tunnel never snaps to the roof.
    internal sealed class Court
    {
        public readonly int Id;
        public readonly string Name,Hint;
        public readonly float Width,Depth,Scale;
        public readonly bool Small;
        public readonly Solid[] Solids;
        public readonly Point[] Starts;
        public readonly Zone[] Zones;
        public Court(int id,string name,string hint,float width,float depth,float scale,bool small,
                     Solid[] solids,Point[] starts,Zone[] zones)
        { Id=id;Name=name;Hint=hint;Width=width;Depth=depth;Scale=scale;Small=small;Solids=solids;Starts=starts;Zones=zones; }

        public Point World(float x,float z) => new Point(x*Scale,z*Scale);

        public string Area(Point position,float y) {
            // Named passage boundaries use the street plan. Heights remain in metres.
            var at=new Point(position.X/Scale,position.Z/Scale);
            if(Math.Abs(at.X)<9.5f && Math.Abs(at.Z)>Depth/Scale-(Small?5.5f:7.7f))
                return Id==0?(at.Z<0?"南集市营地":"北城营地"):(at.Z<0?"橙瓦门廊":"蓝藤门廊");
            if(Id==0) {
                if(at.X>=-19.3f && at.X<=-11.9f && at.Z>=-9.1f && at.Z<5.45f) return "西地道";
                if(at.X>-11.9f && at.X<-3.65f && at.Z>-5.45f && at.Z<-2.05f) return "茶铺低道";
                if(at.X>=4 && at.X<=15.2f && at.Z>=-1.9f && at.Z<=1.6f && y<2.63f) return "吊桥下";
                if(at.X>=4 && at.X<=14.4f && at.Z>=4.7f && at.Z<8.6f && y>=2.63f) return "吊桥";
                if(at.X>=4 && at.X<=7.4f && at.Z>=-11.5f && at.Z<4.7f) return "拱廊近道";
                if(at.X>=9.6f && at.X<=19.1f && at.Z>=8.6f && at.Z<=15.6f) return Zones[0].Name;
                if(at.X>=16.1f && at.X<=19.1f && at.Z>=2.6f && at.Z<8.6f) return "长街上坡";
            } else {
                if(at.X>=6 && at.X<14 && Math.Abs(at.Z)<6) return y<2.62f?"公寓一层":"公寓二层";
                if(at.X>=4.1f && at.X<6 && Math.Abs(at.Z)<2.5f && y>=2.66f) return "公寓阳台";
                if(at.X>=14 && at.X<17.05f && at.Z>=1.6f && at.Z<=3.4f) return "洗衣巷低道";
                if(at.X<-13 && at.Z>=-5.45f && at.Z<5.98f) return "香蕉弯巷";
                if(at.X>=-18.1f && at.X<=-9.27f && at.Z>=7.3f && at.Z<14.75f) return Zones[1].Name;
            }
            float best=float.MaxValue;
            string found=Name;
            foreach(var zone in Zones) {
                float x=zone.X-position.X,z=zone.Z-position.Z,d=x*x+z*z;
                if(d<best) {best=d;found=zone.Name;}
            }
            return found;
        }
        public bool Visible(Point a,float y,Point b,float h) {
            float dx=b.X-a.X,dz=b.Z-a.Z,dy=h-y;
            foreach(var s in Solids) if(s.Blocks(a,y,dx,dy,dz)) return false;
            return true;
        }
        public bool Support(Point p,float y,float size,float step,out float floor,out float cap) {
            const float r=Data.PlayerRadius;
            floor=0;cap=100;
            // Use the authority's exact playable extent. A horizontal slide
            // checks both axes, so even a small excess can block the next step.
            if(Math.Abs(p.X)+r>Width || Math.Abs(p.Z)+r>Depth) return false;
            foreach(var s in Solids) {
                if(Math.Abs(p.X-s.X)>=s.W+r || Math.Abs(p.Z-s.Z)>=s.D+r) continue;
                float top=s.Roof(p.X,p.Z);
                if(top<=y+step+.001f) floor=Math.Max(floor,top);
                else cap=Math.Min(cap,s.Bottom);
            }
            return Math.Max(floor,y)+size<=cap+.001f;
        }
        void Slide(ref Point p,Point next,float size,float rise,ref float y) {
            if(!Support(next,y,size,rise,out float floor,out _)) return;
            p=next;
            if(floor>y || (rise>0 && y-floor<=rise)) y=floor;
        }
        public Point Move(Point p,float dx,float dz,bool crouched,bool grounded,ref float y) {
            float size=crouched?Data.LowHeight:Data.StandHeight,rise=grounded?Data.StepUp:0;
            int steps=1+(int)((float)Math.Sqrt(dx*dx+dz*dz)/Data.TravelStep);
            float scale=1f/steps;
            dx*=scale;dz*=scale;
            for(int i=0;i<steps;i++) {
                if(dx!=0) Slide(ref p,new Point(p.X+dx,p.Z),size,rise,ref y);
                if(dz!=0) Slide(ref p,new Point(p.X,p.Z+dz),size,rise,ref y);
            }
            return p;
        }
    }
}
