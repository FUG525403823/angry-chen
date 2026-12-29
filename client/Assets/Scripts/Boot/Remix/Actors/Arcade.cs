using UnityEngine;
using static Ac.Remix.Art;
using V=UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class SignatureView
    {
        void Coupons() {
            bool claimed=cast.Marked(slot),expired=tick>=hit;
            int hue=claimed?Cool:expired?Danger:theme;
            for(int i=0;i<party.Length;i++) {
                if(!party[i].Present || !party[i].Online) continue;
                V p=XZ(cast.Points[i],.086f);
                Field(p,1.35f,hue,.13f,.59f);
                Rim(p,1.35f,hue);
                Halo(p,1.28f,2.36f,hue,.41f);
                Dots(p,1.64f,time*84,12,White);
                Sparks(p,1.19f,2.2f,16,hue,time*.74f);
                if((p-camera).sqrMagnitude<4.1f) continue;
                V mid=p+Up*(.72f+Mathf.Sin(time*4)*.082f);
                var rot=Quaternion.AngleAxis(Mathf.Sin(time*2)*11+11,(mid-camera).normalized);
                V u=rot*across*.78f,v=rot*vertical*.78f;
                Panel(mid,.78f*u,.43f*v,Night,1);
                Panel(mid,.71f*u,.36f*v,hue,1);
                for(int j=-1;j<=1;j+=2) {
                    Shine(mid+u*(.72f*j),.128f,Night);
                    Line(mid+v*.25f+u*.17f*j,mid+v*.25f+u*.41f*j,.043f,Night);
                    Line(mid-v*.25f+u*.17f*j,mid-v*.25f+u*.41f*j,.043f,Night);
                }
                for(int j=-2;j<=2;j++) Panel(mid+u*.47f+v*.119f*j,u*.02f,v*.033f,Night,1);
                Shine(mid-u*.08f,.256f,Night);
                Flash(mid-u*.08f,.224f,White);
                Flash(mid+u*.68f+v*.34f,.31f+.08f*Mathf.Sin(time*9),White);
                V feet=XZ(party[slot].At,.09f),d=(p-feet).normalized;
                if(!claimed && !expired && i==slot) for(int j=0;j<3;j++) {
                    V tip=feet+d*(1.2f+.47f*j+.45f*Mathf.Repeat(time*2,1));
                    if(V.Distance(tip,feet)>V.Distance(p,feet)-.68f) break;
                    for(int k=-1;k<=1;k+=2) {
                        V tail=tip-d*.23f+Right(d)*k*.28f;
                        Stripe(tail,tip,.16f,Night); Stripe(tail,tip,.081f,theme);
                    }
                }
            }
        }

        static Mesh Marble() => Cached("Arcade bumper",a=>{
            a.Round(V.zero,.845f,0x51129d,14);
            a.Tube(V.down*.16f,Up*.16f,.875f,.875f,Lit(0xff6bd6),20);
            for(int i=-1;i<=1;i+=2) {
                a.Tube(Up*(.16f*i),Up*(.21f*i),.868f,.84f,Lit(Cream),20);
                a.Tube(Up*(.71f*i),Up*(.83f*i),.48f,.34f,Ink,14);
                a.Tube(Up*(.83f*i),Up*(.856f*i),.3f,.26f,Lit(0xffda36),12);
            }
            for(int i=0;i<8;i++) {
                V d=Ray(45*i,.88f);
                a.Round(d,.108f,Lit(Cream));
            }
        });
        static float Bounce(float value) => Mathf.PingPong(value+7,14)-7;
        V MarbleAt(int j,float t) {
            float x=j==0?-4.6f+t*7.25f:j==1?4.65f-t*6.1f:-6+t*7.6f;
            float z=j==0?6.15f-t*8.9f:j==1?6.36f-t*7.3f:-5+t*6.6f;
            return center+right*Bounce(x)+facing*Bounce(z);
        }
        void Pinball() {
            for(int i=0;i<4;i++) {
                V p=center+Ray(cast.Yaw+i*90,7),side=Ray(cast.Yaw+i*90+90,7);
                Stripe(p-side,p+side,.26f,Night);
                Stripe(p-side,p+side,.14f,theme);
                Wall(p-side,p+side,1.15f,theme,.67f);
                Line(p-side+Up*.26f,p+side+Up*.26f,.062f,White);
                Line(p+side,p+side+Up*1.1f,.22f,theme);
            }
            for(int j=0;j<(cast.Fierce?3:2);j++) {
                V p=XZ(cast.Points[j],center.y),mid=p+Up*.91f;
                int hue=j==0?theme:j==1?0x47eaff:0xffc339;
                float t=Mathf.Max(tick,0)/(float)Data.Hz;
                for(int i=0;i<13;i++) {
                    V from=MarbleAt(j,t+i*.079f), to=MarbleAt(j,t+i*.079f+.047f);
                    Stripe(from,to,.166f,Night);
                    Stripe(from,to,.084f,hue);
                }
                if(tick>=0) for(int i=0;i<7;i++) {
                    V at=MarbleAt(j,Mathf.Max(0,t-.048f*(i+1)))+Up*.91f;
                    Shine(at,.81f-i*.084f,hue,.51f-i*.062f);
                }
                Rim(p,1.08f,hue);
                float size=Mathf.SmoothStep(.12f,1,(V.Distance(camera,mid)-.6f)/1.28f);
                if(size>.17f) Solid(Marble(),mid,Quaternion.Euler(t*474,j*114,time*250),size);
                Arc(mid,across,vertical,.89f*size,1.28f*size,hue,.65f,0,0,360,32);
                Flash(mid+(vertical-across)*(.6f*size),.42f*size,White);
            }
        }

        void Eclipse() {
            V top=center+Up*3.04f;
            float scale=Mathf.SmoothStep(.06f,1,V.Distance(camera,top)*.21f);
            Arc(top,across,vertical,scale,scale*2f,theme,.64f,0,0,360,44);
            Arc(top,across,vertical,0,scale*1.19f,Night,1,1,0,360,44);
            Arc(top,across,vertical,scale*1.05f,scale*1.22f,White,1,1,0,360,44);
            Arc(top+across*(.22f*scale),across,vertical,0,scale*1.025f,Night,1,1,0,360,44);
            Flash(top-vertical*scale,.46f,theme);
            Halo(center,1.34f,4.33f,theme,.73f,-.45f);
            Dots(center,1.48f,cast.Yaw,12,White);
            MoonBeam(facing,cast.Span);
            if(cast.Fierce) MoonBeam(-facing,cast.Reverse);
        }
        void MoonBeam(V d,float length) {
            if(length<=1.3f) return;
            V a=center+d*1.3f,b=center+d*length;
            V side=Right(d)*.72f;
            Stripe(a,b,1.44f,theme,tick<0?.24f:.65f);
            for(int j=-1;j<=1;j+=2) {
                Stripe(a+side*j,b+side*j,.1f,Night);
                Stripe(a+side*j,b+side*j,.05f,White);
            }
            if(tick<0) {
                for(float z=1.5f;z<length;z+=.95f) {
                    V point=center+d*z;
                    Stripe(point,point+d*Mathf.Min(length-z,.51f),.23f,theme);
                    Shine(point+Up*(.31f+charge),.12f,theme);
                }
                return;
            }
            Wall(a,b,1.45f,0x611aff,.78f);
            Wall(a+Up*1.04f,b+Up*1.04f,-.72f,theme,.77f);
            Line(a+Up*1.04f,b+Up*1.04f,.17f,theme,.91f);
            Line(a+Up*1.04f,b+Up*1.04f,.068f,White);
            for(float z=1.6f;z<length;z+=1.4f) {
                V q=center+d*z;
                Line(q+Up*1.04f,q-Right(d)*z*.19f+Up*.71f,.33f,theme,.49f,0);
            }
            Flash(b+Up*1.04f,.62f+.17f*Mathf.Sin(time*25),theme);
            Sparks(b,.39f,2.1f,12,theme,time*2);
        }
    }
}
