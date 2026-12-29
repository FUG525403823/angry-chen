using UnityEngine;
using static Ac.Remix.Art;
using V=UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class SignatureView
    {
        void Shears() {
            float gate=beat==0?2.4f:-2.4f;
            float gap=cast.Fierce?1.28f:1.72f;
            V lane=center+facing*gate;
            Panel(lane,right*8.5f,facing*gap,0x02d7ac,.22f);
            for(int side=-1;side<=1;side+=2) {
                V path=lane+facing*(gap*side);
                Stripe(path-right*8.5f,path+right*8.5f,.21f,Night);
                Stripe(path-right*8.5f,path+right*8.5f,.12f,Cool);
                for(int i=-4;i<=4;i++) {
                    V v=path+right*(i*1.85f)-facing*(.52f*side);
                    for(int k=-1;k<=1;k+=2)
                        Stripe(v,v+facing*(side*.32f)+right*(k*.31f),.13f,Cool);
                }
                for(int j=-1;j<=1;j+=2) {
                    V inner=path+right*(j*cast.Span);
                    V outer=center+right*(j*cast.Span)+facing*(side*8.5f);
                    V dir=right*(-j);
                    // The two blades leave a true, full-height opening
                    // exactly where the blue arrows point.
                    Stripe(inner,outer,1.32f,0xf03c65,.42f);
                    Wall(inner,outer,.83f,0x4f96ff,.64f);
                    Stripe(inner+dir*.66f,outer+dir*.66f,.14f,Danger);
                    V a=inner+Up*.51f,b=outer+Up*.51f;
                    Line(a,b,.28f,Night);
                    Line(a,b,.18f,theme);
                    Line(a+Up*.057f,b+Up*.057f,.052f,White);
                    int teeth=Mathf.CeilToInt((b-a).magnitude/.86f);
                    for(int i=0;i<teeth;i++) {
                        V foot=V.Lerp(a,b,(i+.5f)/teeth);
                        V tip=foot+dir*.63f+Up*(.34f+.14f*Mathf.Cos(time*5+i));
                        V w=facing*.39f;
                        Face(foot-w,foot+w,tip,tip,Inked(0x3667ad),Inked(White));
                        Line(foot-w,tip,.088f,White);
                    }
                    Line(a,inner+dir*.63f,.17f,theme,1,.04f);
                    Flash(a,.32f,White);
                    if(tick>=0) Sparks(inner,.38f,1.4f,6,theme,time*2);
                }
            }
        }

        static Mesh Royal() => Cached("Edict crown",a=>{
            a.Tube(Up*-.25f,Up*.28f,1.36f,1.58f,0x9e3b09,12);
            a.Tube(Up*-.29f,Up*-.122f,1.47f,1.49f,Lit(0xffc432),12);
            a.Tube(Up*.07f,Up*.29f,1.63f,1.62f,Lit(Cream),12);
            for(int i=0;i<12;i++) {
                V v=Ray(i*30), center=v*1.56f+Up*.22f;
                V tip=v*1.83f+Up*(i%2==0?1.64f:1.09f);
                a.Tube(center,tip,.47f,.073f,0xffad19,5);
                a.Beam(center+v*.36f,tip,.115f,.11f,Lit(0xffef82));
                a.Round(tip,.152f,Lit(Cream),6);
                a.Ball(center+v*.29f,At(.16f,.26f,.16f),Lit(i%2==0?0xff2347:0x50e5fa),6,4);
            }
        });
        void Crown() {
            V top=source+Up*(5.13f+Mathf.Sin(time*4)*.12f);
            float spin=time*57f+charge*charge*151;
            float d=V.Distance(camera,top);
            float scale=Mathf.SmoothStep(.32f,1,(d-4)*.17f);
            Solid(Royal(),top,Quaternion.Euler(0,spin,0),scale);
            Arc(top,across,vertical,scale*1.6f,scale*3,theme,.51f,0,0,360,42);
            for(int i=0;i<6;i++) {
                V p=top+(Ray(spin+i*60,1.83f)+Up*1.64f)*scale;
                Flash(p,.37f*scale,theme);
            }
            V ground=source+Up*.08f;
            Halo(ground,2.69f,5.43f,0xffa600,.57f,-1.1f);
            Dots(ground,3.33f,spin,14,theme,.18f);
            Sparks(ground,3.1f,5.47f,38,theme,time);
            // The ring drains as the squad damages the king. The growing
            // outer spikes use the timer, independent of interruption damage.
            float r=3.28f*scale;
            Arc(top,across,vertical,r*.917f,r,Night,.88f,.88f,0,360,54);
            Arc(top,across,vertical,r*.936f,r*.985f,theme,1,1,0,360*(1-cast.Gauge*.01f),54);
            for(int j=0;j<12;j++) {
                float t=j*30*Mathf.Deg2Rad;
                V axis=across*Mathf.Sin(t)+vertical*Mathf.Cos(t);
                Line(top+axis*r,top+axis*(r*(1.04f+charge*.32f)),.24f,charge>.75f?Danger:theme,.95f,0);
            }
            if(charge>.8f) {
                V local=XZ(party[slot].At,.08f);
                float u=(1-charge)*5;
                Ring(local,2.4f+4*u,.27f,Danger,.88f);
                Halo(local,2.4f+4*u,1.12f,theme,.76f);
            }
        }

        readonly V[] vents=new V[4];
        int lastBurst;
        void Furnace() {
            for(int i=0;i<party.Length;i++) {
                var player=party[i];
                if(!player.Online || player.Hp<=0) continue;
                bool burst=cast.Marked(i);
                float heat=i==slot?cast.Gauge*.01f:0;
                if(!burst && heat<=.01f) continue;
                V p=XZ(player.At,.085f);
                float r=i==slot?2.03f:1.24f;
                if(burst) {
                    if((lastBurst&(1<<i))==0) vents[i]=p;
                    p=vents[i];
                    Field(p,r,0xffde44,.78f,.22f);
                    Halo(p,r,2.15f,0xff5c19,.52f);
                    Fire(p,r,i==slot?1.27f:2.66f,31,1);
                    Sparks(p,r,2.91f,34,0xffb428,time*2.4f);
                    continue;
                }
                float radius=r+(1-heat)*1.22f;
                int hue=heat>.72f?Danger:0xff9b24;
                Halo(p,radius,.27f+heat*.75f,hue,heat*.73f);
                Ring(p,radius,.24f,0x4d1939,.75f);
                Dots(p,radius-.05f,time*25,24,hue,.16f,.78f);
                for(int j=0;j<16;j++) {
                    V d=Ray(j*22.5f-time*17);
                    Stripe(p+d*radius,p+d*(radius+.67f*heat),.16f,hue);
                }
                if(heat>.34f) Fire(p,radius,.62f*heat,18,heat);
                Sparks(p,radius,1.26f,17,theme,time*1.43f,heat);
            }
            lastBurst=cast.Mask;
        }
    }
}
