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
        public readonly float Width,Depth;
        public readonly Solid[] Solids;
        public readonly Point[] Starts;
        public readonly Zone[] Zones;
        public Court(int id,string name,string hint,float width,float depth,Solid[] solids,Point[] starts,Zone[] zones)
        { Id=id;Name=name;Hint=hint;Width=width;Depth=depth;Solids=solids;Starts=starts;Zones=zones; }

        public string Area(Point at,float y) {
            if(Math.Abs(at.Z)>Depth-(Depth>25?7.7f:4.5f))
                return Id==0?(at.Z<0?"沙丘营地":"风车营地"):(at.Z<0?"橙瓦门廊":"蓝藤门廊");
            if(Id==0 && Math.Abs(at.X)<6 && Math.Abs(at.Z)<3.2f && y<2.65f) return "地下货道";
            if(Id==1 && at.X>4 && at.X<14 && Math.Abs(at.Z)<6)
                return y<2.6f?"公寓一层":(at.X<6?"公寓阳台":"公寓二层");
            float best=float.MaxValue;
            string found=Name;
            foreach(var zone in Zones) {
                float x=zone.X-at.X,z=zone.Z-at.Z,d=x*x+z*z;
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
