using UnityEngine;
using static Ac.Remix.Art;
using V = UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class Scenery
    {
        void Outpost()
        {
            Atmosphere(0x010320,0x101430,0x99edff,0x8798b3,0xd5f5ff,1.41f,2,56,125);
            key.transform.rotation=Quaternion.Euler(31,-42,0);
            const int Alloy=0x536580, Pale=0xc2d2e4, Basin=0x28344c, Cyan=0x35ebfd;
            Put(Root,Cached("Far side • airlock deck",a=>{
                a.Box(V.down*.74f,At(51,1.44f,51),Basin);
                for(int i=-6;i<6;++i) for(int j=-6;j<6;++j) {
                    V p=At(2+4*i,-.158f,2+4*j);
                    a.Box(p,At(3.96f,.32f,3.96f),(i+j)%2==0 ? 0x72839d : 0x8094b1,.079f);
                    for(int n=-1;n<=1;n+=2) {
                        a.Box(p+At(n*1.65f,.167f,0),At(.079f,.012f,2.84f),Alloy);
                        for(int k=-1;k<=1;k+=2)
                            a.Box(p+At(n*1.44f,.171f,k*1.66f),At(.45f,.011f,.079f),k>0?Basin:Pale);
                    }
                }
                for(int j=-1;j<=1;j+=2) {
                    for(int i=-1;i<=1;i+=2) {
                        V p=At(16*j,.025f,6.93f*i);
                        a.Box(p,At(16,.015f,.19f),Lit(Gold));
                        for(int k=0;k<9;k++) a.Box(p+V.right*(k-4)*1.68f,At(.36f,.022f,.49f),Ink,0,0,33);
                    }
                    for(int i=0;i<4;++i) {
                        V p=At((13+i*2.4f)*j,.037f,0);
                        for(int k=-1;k<=1;k+=2) a.Beam(p+V.forward*k*2,p+V.right*j*1.6f,.32f,.02f,Cream);
                    }
                    a.Box(At(24.48f*j,3.6f,0),At(.87f,7.41f,14.42f),Basin,.19f);
                    for(int k=0;k<10;++k)
                        a.Box(At(24*j,.39f+k*.7f,0),At(.21f,.55f,13.8f),Alloy,.044f);
                    for(int k=-1;k<=1;k+=2)
                        a.Box(At(24*j,3.6f,k*7),At(1.48f,7.49f,.54f),Pale,.071f);
                    a.Box(At(j*24,7.6f,0),At(1.66f,.81f,15),Pale,.066f);
                }
                for(int k=0;k<4;++k) {
                    var rot=Quaternion.Euler(0,k*90,0);
                    for(int i=0;i<12;i++) {
                        if(k%2==1 && i>=4 && i<=7) continue;
                        V p=rot*At(4*i-22,0,24.37f);
                        a.Box(p+V.up*.72f,At(4,1.56f,.82f),Basin,0,0,k*90);
                        a.Box(p+V.up*1.53f,At(4,.11f,.95f),Lit(Cyan),0,0,k*90);
                        a.Box(p+V.up*8.74f,At(4,.65f,1.92f),Pale,0,0,k*90);
                        if(i%3==0) {
                            a.Beam(p,p+V.up*9,.55f,.58f,Alloy);
                            a.Beam(p+V.up*6,p+V.up*9+rot*V.right*3,.39f,.42f,Alloy);
                            a.Beam(p+V.up*8.7f,p+V.up*10.42f-rot*V.forward*7,.37f,.47f,Pale);
                        }
                    }
                }
                foreach(var b in Data.Maps[5].Boxes) {
                    V p=At(b.X,0,b.Z);
                    if(b.Art==13) {
                        a.Box(p+V.up*b.H*.5f,At(b.W*2,b.H,b.D*2),Alloy,.109f);
                        for(int i=-1;i<=1;i+=2)
                        {
                            a.Box(p+At(0,b.H*.5f,i*b.D),At(b.W*1.76f,b.H*.74f,.055f),Pale,.02f);
                            a.Box(p+At(b.W*.69f*i,b.H*.5f,0),At(.229f,b.H+.083f,b.D*2+.18f),Ink,.04f);
                            a.Box(p+At(0,b.H*.5f,i*(b.D+.06f)),At(.69f,.36f,.077f),Ink);
                            a.Box(p+At(0,b.H*.5f,i*(b.D+.11f)),At(.46f,.097f,.074f),Lit(Cyan));
                        }
                    }
                    else
                    {
                        for(int i=-1;i<=1;i+=2) {
                            V v=p+V.forward*i*.976f;
                            a.Tube(v,v+V.up*b.H,.979f,.979f,Basin,12);
                            a.Tube(v+V.up*.49f,v+V.up*(b.H-.49f),1,1,0x208fac,12);
                            for(int k=0;k<4;k++)
                                a.Tube(v+V.up*(.57f+k*.61f),v+V.up*(.67f+k*.61f),1.07f,1.07f,Lit(Mint),12);
                        }
                    }
                }
            }));
            Put(Root,Cached("Blue planet and orbitals",a=>{
                V p=At(-15,20,63);
                a.Round(p,18.9f,Lit(0x2379d8),28);
                a.Ball(p,At(19.12f,18.85f,19.06f),Lit(0x2887f3),28,17);
                for(int i=0;i<24;++i)
                {
                    var n=At(R(-1,1),R(-1,1),R(-1,0)).normalized;
                    a.Ball(p+n*18.04f,At(R(1,4),R(1,3),R(1,3)),Lit(i%3==0?0x8ee0db:0x49b492),8,5);
                }
                for(int i=0;i<77;++i)
                {
                    V normal=At(R(-1,1),R(-1,1),R(-1,0)).normalized;
                    a.Ball(p+normal*19.1f,At(R(.5f,2.8f),R(.2f,.64f),R(.35f,.89f)),Lit(0xc2e6fd),7,4,-14);
                }
                for(int i=0;i<80;++i) {
                    V v=Radius(i*4.5f,R(39,66))+V.up*R(-8,27);
                    a.Ball(v,At(R(.7f,3.6f),R(.7f,2.3f),R(.7f,2.6f)),i%2==0?0x555578:0x3b365c,6,4);
                }
                for(int j=-1;j<=1;j+=2) {
                    V sat=At(32*j,9,43);
                    a.Tube(sat-V.up*2,sat+V.up*2,1.2f,1.19f,Pale,9);
                    for(int k=-1;k<=1;k+=2) for(int l=0;l<6;l++) {
                        var center=sat+V.right*k*(1.87f+1.33f*l);
                        a.Box(center,At(1.27f,3.96f,.29f),Alloy);
                        a.Box(center,At(1.11f,3.77f,.32f),0x2953d1);
                        for(int n=-2;n<=2;n++) a.Box(center+V.up*n*.64f,At(1.14f,.031f,.346f),Lit(Cyan));
                    }
                }
            }),default,false);
            for(int j=-1;j<=1;j+=2) {
                int side=j;
                Transform light=Put(Root,Cached("Hatch alert",a=>{
                    a.Box(At(0,7.61f,0),At(1.84f,.45f,13.78f),Lit(Red));
                    for(int k=-1;k<=1;k+=2)
                        a.Box(At(0,3.73f,k*6.69f),At(1.64f,7.1f,.27f),Lit(Red));
                }),V.right*24*j,false);
                var arrows=Put(Root,Cached("Air jet",a=>{
                    for(int i=0;i<28;++i) a.Box(At(R(-5,5),R(.27f,3.5f),R(-6.2f,6.2f)),
                        At(R(.39f,2.64f),.041f,.025f),Lit(AquaColor));
                }),default,false);
                movers.Add(t=>{
                    int tick=Mathf.RoundToInt(t*50);
                    bool on=side==(tick/600%2==0?1:-1);
                    light.gameObject.SetActive(on && tick%600>=310 && (tick%600>=410 || tick%25<15));
                    arrows.gameObject.SetActive(on && tick%600>=410);
                    arrows.localPosition=V.right*(side*(14+(t*15)%6));
                });
            }
        }
    }
}
