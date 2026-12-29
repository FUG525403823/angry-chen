using UnityEngine;
using static Ac.Remix.Art;
using V=UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class SignatureView
    {
        // A clock with an iris instead of hands. The iris opens for the
        // current observer only. Three detached marks fill one by one.
        void Watch() {
            if((source-camera).sqrMagnitude<16f) return;
            float u=cast.Gauge/(float)Data.GazeTicks;
            float wake=Mathf.SmoothStep(.04f,1,cast.Age/20f);
            bool locked=party[slot].Bound>0;
            float open=wake*(locked?.22f:.57f+u*.46f);
            V p=source+Up*(5.48f+Mathf.Sin(time*3)*.14f);
            V x=across, y=vertical;
            int tint=locked || u>.66f?0xff6235:theme;
            float r=1.48f*wake;
            Arc(p,x,y,r*.86f,r*1.35f,tint,.47f,0,0,360,52);
            Arc(p,x,y,r*.86f,r,Night,.98f,.98f,0,360,52);
            Arc(p,x,y,r*.91f,r*.97f,tint,1,1,0,360,52);
            for(int j=0;j<12;j++) {
                float a=Mathf.Deg2Rad*(30*j+time*12);
                V dir=x*Mathf.Sin(a)+y*Mathf.Cos(a);
                Line(p+dir*r,p+dir*r*(j%3==0?1.44f:1.18f),j%3==0?.28f:.12f,tint,.99f,0);
            }
            for(int k=-1;k<=1;k+=2) {
                for(int j=0;j<3;j++) {
                    V start=p+x*k*(1.62f+.41f*j)*wake-y*(.08f+.22f*j);
                    V end=start+x*k*(1.38f-.26f*j)+y*(.35f+.39f*j);
                    Line(start,end,.28f,Night,.96f,0);
                    Line(start,end,.17f,tint,1,0);
                }
                Flash(p+x*k*3.27f*wake,.29f,tint);
            }
            V edge=p-x*r*1.38f;
            for(int i=1;i<=24;i++) {
                float t=i/12f-1;
                V q=p+x*t*r*1.38f, delta=y*((1-t*t)*1.12f*open);
                float last=t-1/12f;
                V tail=y*((1-last*last)*1.12f*open);
                var black=Inked(Night);
                Face(edge-tail,q-delta,q+delta,edge+tail,black,black);
                for(int k=-1;k<=1;k+=2) {
                    Line(edge+tail*k,q+delta*k,.21f,Night);
                    Line(edge+tail*k,q+delta*k,.107f,tint);
                }
                edge=q;
            }
            Arc(p,x,y*open,0,.91f,tint,1,1,0,360,28);
            Shine(p,.315f,Night,1,2.6f*open);
            Shine(p-x*.26f+y*.36f*open,.14f,White);
            for(int i=0;i<3;i++) {
                V at=p-y*1.84f+x*(i-1)*.55f;
                Shine(at,.28f,Night);
                Shine(at,.195f,tint,locked?1:.19f+.81f*Mathf.Clamp01(u*3-i));
            }
            V ground=source+Up*.077f;
            Dots(ground,3.3f,time*51,12,tint,.165f);
            Halo(ground,3.27f,1.43f,tint,.47f,.78f);
            Sparks(ground,3.28f,4.35f,38,tint,time*.73f);
        }
        void Chains(V p,int left,bool mine) {
            float t=Mathf.Clamp01(left/17f);
            float slam=Mathf.Clamp01((Data.BindTicks-left)/12f);
            float radius=(mine?2.19f:1.18f)+(1-slam)*.85f;
            var tint=0xff9f2e;
            Halo(p,radius,.93f,tint,.68f*t);
            Ring(p,radius,.14f,tint,t);
            Dots(p,radius+.21f,0,16,White,.07f);
            for(int i=0;i<10;i++) {
                V d=Ray(i*36), edge=p+d*radius;
                Line(edge,edge+Up*(mine?.53f:1.55f),.17f,Night,t,.36f);
                Line(edge,edge+Up*(mine?.53f:1.55f),.09f,tint,t,.27f);
            }
            int links=mine?32:22;
            for(int i=0;i<links;i++) {
                V dir=Ray(360f*i/links);
                float edge=mine?Mathf.Abs(V.Dot(dir,across)):0;
                V c=p+dir*radius+Up*((mine?.26f+edge*.69f:.93f)+.09f*Mathf.Cos(i*4*Mathf.PI/links));
                V h=Right(dir)*.243f;
                V v=(i%2==0?Up:(Up*.47f+dir*.79f))*.127f;
                for(int j=-1;j<=1;j+=2) {
                    Line(c+h*j,c+v,.088f,Night,t);
                    Line(c+h*j,c-v,.088f,Night,t);
                    Line(c+h*j,c+v,.051f,White,t);
                    Line(c+h*j,c-v,.051f,tint,t);
                }
            }
            Sparks(p,radius,1.87f,21,tint,time*.85f,t);
        }
    }
}
