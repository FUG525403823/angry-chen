using UnityEngine;
using static Ac.Remix.Art;
using V=UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class SignatureView
    {
        // Tapered, faceted teeth tilt toward the sinkhole. An open centre
        // leaves the sight unobscured when the player is being pulled in.
        void Jaws(V p,float radius,float jaw,int hue) {
            int teeth=Mathf.CeilToInt(radius*5.8f);
            Field(p,radius,0x160e2a,.95f,.81f);
            Rim(p,radius,hue);
            for(int i=0;i<teeth;i++) {
                var dir=Ray(360f*i/teeth);
                V foot=p+dir*(radius-.15f);
                V side=Right(dir)*(.405f+.054f*jaw);
                V tip=foot-dir*(.24f+jaw*.79f)+Up*(.095f+(.83f+.29f*(i%2))*jaw);
                V edge=foot-dir*.32f;
                Face(foot-side,edge,tip,tip,Inked(0xffd49c),Inked(White));
                Face(edge,foot+side,tip,tip,Inked(0xaa6647),Inked(0xffe695));
                Line(foot-side,tip,.054f,0x522c3f,1,.16f);
                Line(tip,foot+side,.028f,0x522c3f);
                if(i%3==0) Flash(tip,.11f+.09f*jaw,hue);
            }
        }
        void Traffic() {
            bool stop=tick>=hit;
            float warn=Mathf.Clamp01((tick-hit+22f)/22f);
            V p=center+facing*6.31f+right*2.3f;
            V lamp=p+Up*1.94f;
            int tint=stop?Danger:warn>.36f?0xffb417:Cool;
            // Duplex signal with a square stop light and triangular go sign.
            Line(p,p+Up*1.81f,.21f,Night);
            Panel(lamp,across*.625f,vertical*1.2f,Night,1);
            for(int j=-1;j<=1;j+=2) {
                V pos=lamp+vertical*(.55f*j);
                bool on=(j==1)==stop;
                int lit=on?tint:0x514566;
                Arc(pos,across,vertical,0,.46f,lit,1,1,0,360,22);
                if(on) Arc(pos,across,vertical,.44f,.86f,tint,.59f,0,0,360,22);
                if(j==1) Panel(pos,across*.213f,vertical*.21f,0x3b1829,1);
                else {
                    var ink=Inked(0x0a3538);
                    Face(pos-across*.16f-vertical*.26f,pos-across*.16f+vertical*.26f,
                         pos+across*.29f,pos+across*.29f,ink,ink);
                }
            }
            Ring(p,.85f,.15f,tint);
            float scan=stop?1-(tick-hit)/38f:1-charge;
            for(int i=0;i<party.Length;i++) {
                var player=party[i];
                if(!player.Online || player.Hp<=0) continue;
                V at=XZ(player.At,.08f);
                if(cast.Marked(i)) {
                    float jaw=Mathf.Clamp01((period-tick)/8f);
                    Jaws(at,i==slot?2.38f:1.72f,jaw,Danger);
                    Sparks(at,2,1.69f,28,Danger,time*2);
                } else {
                    float radius=(i==slot?2.4f:1.32f)+(stop?.7f:3f)*scan;
                    Dots(at,radius,time*32,22,tint,.134f);
                    Halo(at,radius,stop?.88f:.44f,tint,stop?.76f:.47f);
                }
            }
        }

        void ShortCircuit() {
            bool hot=tick>=hit;
            for(int axis=0;axis<2;axis++) {
                if(beat==1-axis) continue;
                V offset=axis==0?right:facing;
                V dir=axis==0?facing:right;
                for(int i=-2;i<=2;i++) {
                    V mid=center+offset*(4*i);
                    V a=mid-dir*8.6f,b=mid+dir*8.6f;
                    TrapLine(a,b,cast.Fierce?.83f:.61f,hot?theme:0xff3e9f,hot);
                    for(int j=-1;j<=1;j+=2) {
                        V p=mid+dir*(8.6f*j);
                        Line(p,p+Up*1.17f,.33f,Night);
                        Line(p,p+Up*1.17f,.159f,theme);
                        Shine(p+Up*1.21f,.26f,theme);
                        Flash(p+Up*1.21f,.23f,White);
                        Ring(p,.48f,.12f,theme);
                    }
                    if(hot) {
                        ArcBolt(a+Up,b+Up,theme,1,i);
                        ArcBolt(a+Up*.27f,b+Up*.27f,theme,.95f,i+4);
                    } else {
                        float pos=Mathf.Repeat(.55f*i+time*.91f,1);
                        V jolt=V.Lerp(a,b,pos);
                        ArcBolt(jolt,jolt+dir*Mathf.Min(1.16f,17.2f*(1-pos)),theme,.79f,i);
                    }
                }
            }
        }

        void Abyss() {
            float radius=cast.Span;
            float jaw=tick>=hit?Mathf.Clamp01((period-tick)/7f):.065f+charge*charge*.32f;
            Jaws(center,radius,jaw,theme);
            Dots(center,radius+.19f,time*37,24,theme,.12f);
            if(tick>=hit) {
                Halo(center,radius,1.68f,theme,.85f,-.63f);
                Ring(center,radius+(tick-hit)*.21f,.22f,White,(period-tick)/14f);
            } else {
                Ring(center,radius-.34f,.19f,theme,.85f,-time*90,charge*360);
                Sparks(center,radius-.36f,1.22f,23,theme,time*.94f);
            }
            for(int j=0;j<7;j++) {
                float angle=j*360f/7-time*117;
                for(int i=0;i<24;i++) {
                    float u=i/24f;
                    V a=center+Ray(angle+u*103,radius*(.1f+.82f*u));
                    V b=center+Ray(angle+(u+1/24f)*103,radius*(.1f+.82f*(u+1/24f)));
                    Stripe(a,b,.2f+(1-u)*.25f,0x623582,.9f);
                    Stripe(a,b,.074f,theme,u*(1-u)*2.4f);
                }
                for(int k=0;k<3;k++) {
                    float t=Mathf.Repeat(time*.97f+k/3f,1);
                    V a=center+Ray(angle+12*t,radius+5.4f*(1-t))+Up*(.83f-.61f*t);
                    V b=center+Ray(angle+12*t+11,radius+5.4f*(1-t)+1)+Up*(1-.72f*t);
                    Line(a,b,.17f,theme,Mathf.Sin(t*Mathf.PI)*.72f,0);
                }
            }
        }
    }
}
