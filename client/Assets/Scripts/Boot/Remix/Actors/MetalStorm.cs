using UnityEngine;
using static Ac.Remix.Art;
using V=UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class SignatureView
    {
        void ArcBolt(V start,V end,int tint,float strength,int seed) {
            V side=Right((end-start).normalized),prev=start;
            float n=time*29+seed*3.17f;
            for(int i=1;i<=16;i++) {
                V q=V.Lerp(start,end,i/16f);
                if(i!=16) q+=side*(.21f*Mathf.Sin(i*31.3f+n))+Up*(.145f*Mathf.Sin(i*4.63f+n));
                Line(prev,q,.17f,tint,.58f*strength);
                Line(prev,q,.061f,White,.97f*strength);
                prev=q;
            }
        }
        void Poles() {
            for(int i=-1;i<=1;i+=2) {
                bool pull=i==(beat==0?-1:1);
                V p=center+right*(4.5f*i),body=p+Up*(1.41f+.16f*Mathf.Sin(time*5));
                int hue=pull?0x2de5ff:0xff384b;
                float d=pull?cast.Span:1.38f;
                Rim(p,d,hue);
                Field(p,d,hue,pull?.12f:.05f,pull?.35f:.18f);
                Halo(p,.93f,2.66f,hue,.58f,-.44f);
                Dots(p,1.08f,time*111*i,9,hue,.12f);
                // Ingoing/outgoing trails make polarity legible without colour.
                for(int j=0;j<14;j++) {
                    float u=Mathf.Repeat(j*.21f+time*.93f,1);
                    V dir=Ray(j*360f/14);
                    V tip=p+dir*(.81f+4.41f*(pull?1-u:u));
                    V axis=pull?-dir:dir;
                    float a=Mathf.Sin(u*Mathf.PI);
                    Stripe(tip-axis*.75f,tip,.19f,Night,.97f*a);
                    Stripe(tip-axis*.75f,tip,.11f,hue,a);
                    for(int k=-1;k<=1;k+=2) Stripe(tip,tip-axis*.35f+Right(dir)*(.25f*k),.125f,hue,a);
                }
                if(V.Distance(camera,body)>1.65f) {
                    Arc(body,across,vertical,0,.87f,Night,1,1,0,360,28);
                    Arc(body,across,vertical,.76f,.88f,hue,1,1,0,360,28);
                    Panel(body,across*.48f,vertical*.11f,hue,1);
                    if(!pull) Panel(body,vertical*.48f,across*.11f,hue,1);
                    Arc(body,across,vertical,.94f,1.06f,White,.9f,.6f,time*144*i,125,14);
                }
                if(pull) {
                    Ring(p,d-.14f,.17f,White,.86f,0,charge*360);
                    if(tick>=hit) {
                        Halo(p,d,2.3f,hue,.86f,-.32f);
                        for(int j=0;j<7;j++) ArcBolt(body,p+Ray(j*360f/7,d),hue,.95f,j);
                    }
                }
            }
        }

        static Mesh Prism() => Cached("Prism transmitter",a=>{
            a.Tube(Up*-.16f,Up*1.14f,.53f,.035f,0x41f2ee,5);
            a.Tube(Up*-.16f,Up*-.97f,.53f,.02f,0x6030b5,5);
            a.Tube(Up*-.18f,Up*-.09f,.56f,.55f,Lit(Cream),5);
            for(int i=0;i<5;i++) {
                V p=Ray(i*72,.52f)-Up*.12f;
                a.Beam(p,Up*1.14f,.046f,.046f,Lit(0xe4fffa));
                a.Beam(p,-Up*.97f,.042f,.042f,Lit(0x35fdff));
            }
        });
        void TrapLine(V from,V to,float radius,int hue,bool hot) {
            var side=Right((to-from).normalized)*radius;
            Stripe(from,to,radius*2,hue,(hot?.36f:.16f)+.1f*charge);
            for(int j=-1;j<=1;j+=2) {
                Stripe(from+side*j,to+side*j,.13f,Night,.92f);
                Stripe(from+side*j,to+side*j,.062f,hue);
            }
            Stripe(from,to,.126f,hue);
            if(hot) {
                Wall(from,to,1.18f,hue,.46f);
                Line(from+Up*.74f,to+Up*.74f,.092f,White,.82f);
            } else {
                float u=Mathf.Repeat(time*1.62f,1);
                Stripe(V.Lerp(from,to,u),V.Lerp(from,to,u+.12f),.21f,White);
            }
        }
        void Mirrors() {
            bool hot=tick>=hit;
            for(int j=0;j<5;j++) {
                V from=center+Ray(cast.Yaw+j*72,7.6f);
                V to=beat<2?center+Ray(cast.Yaw+(j+1+beat)*72,7.6f):center;
                TrapLine(from,to,cast.Fierce?.96f:.74f,hot?White:0x03e9e3,hot);
                V mid=from+Up*(1.16f+.12f*Mathf.Sin(j+time*4));
                float scale=Mathf.SmoothStep(.08f,1,(V.Distance(camera,mid)-.55f)*.66f);
                Solid(Prism(),mid,Quaternion.Euler(0,j*72+time*71,0),scale);
                Dots(from,.85f,time*56,6,White,.13f);
                Halo(from,.94f,1.61f,theme,.82f,-.4f);
                Flash(mid+Up*scale,scale*(hot?.71f:.38f),theme);
                if(hot) {
                    Line(from+Up*.74f,to+Up*.74f,.33f,theme,.51f);
                    Sparks(from,.52f,2.46f,11,theme,time*2);
                }
            }
        }

        static Mesh Nova() => Cached("Orbit core",a=>{
            a.Round(V.zero,.51f,0x223d93,10);
            for(int i=0;i<6;i++) {
                V axis=Quaternion.Euler(0,0,60*i)*Up;
                a.Tube(axis*.21f,axis*1.14f,.31f,0,Lit(0xffd459),5);
                a.Tube(axis*.25f-V.forward*.08f,axis*1.04f,.22f,0,Lit(Cream),4);
            }
            a.Ball(V.back*.41f,At(.35f,.35f,.23f),Lit(0x54e6ff));
            a.Star(V.back*.66f,.27f,Lit(Cream));
        });
        void Orbit() {
            bool collapse=tick>=period-14;
            int n=cast.Fierce?4:3;
            Dots(center,3.35f,-time*48,18,collapse?Danger:theme,.16f);
            if(phase>.63f) {
                Rim(center,3.35f,Danger);
                Field(center,3.35f,0x5f37ce,.56f,.16f);
                Ring(center,Mathf.Max(.05f,3.35f*(1-charge)/.34f),.18f,White);
            }
            if(collapse) {
                float u=Mathf.Clamp01((tick-hit)/10f);
                Halo(center,3.35f,3,theme,.66f,-2.8f);
                Sparks(center,3.21f,2.57f,46,White,time*1.21f);
                Ring(center,3.35f+u*8,.43f,White,1-u);
                return;
            }
            for(int j=0;j<n;j++) {
                float heading=cast.Yaw+360f*j/n;
                V StarAt(float t) => center+Ray(heading+t*510,11*(1-t));
                V p=center+Ray(heading+phase*510,cast.Span);
                for(int k=0;k<17;k++) {
                    float t=phase+k*.012f;
                    if(t>.93f) break;
                    Stripe(StarAt(t),StarAt(t+.008f),.13f,theme);
                }
                if(tick>=0) for(int k=0;k<14;k++) {
                    float t=Mathf.Max(0,phase-k*.005f);
                    V a=StarAt(t)+Up*1.08f,b=StarAt(Mathf.Max(0,t-.005f))+Up*1.08f;
                    Line(a,b,.87f*(1-k/14f),theme,.67f*(1-k/14f));
                    Line(a,b,.13f,White,.61f*(1-k/14f));
                }
                Rim(p,1.24f,theme);
                V mid=p+Up*1.08f;
                float scale=Mathf.SmoothStep(.11f,1,(V.Distance(camera,mid)-.9f)*.66f);
                Solid(Nova(),mid,Quaternion.LookRotation((mid-camera).normalized)*Quaternion.Euler(0,0,time*152),scale);
                Sparks(p,1.11f,1.9f,11,theme,time*1.96f);
            }
        }
    }
}
