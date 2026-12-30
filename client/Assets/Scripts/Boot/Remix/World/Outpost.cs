using UnityEngine;
using static Ac.Remix.Art;
using V = UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class Scenery
    {
        void Outpost()
        {
            Atmosphere(0x010320,0x101430,0x99edff,0x8798b3,0xd5f5ff,1.41f,2,63,150);
            var map=Data.Maps[5];int edge=(int)map.Limit;
            key.transform.rotation=Quaternion.Euler(31,-42,0);
            const int Alloy=0x536580, Pale=0xc2d2e4, Basin=0x28344c, Cyan=0x35ebfd;
            Put(Root,Cached("Far side • airlock deck",a=>{
                a.Box(V.down*.74f,At(edge*2+2,1.44f,edge*2+2),Basin);
                for(int i=-edge/4;i<edge/4;++i) for(int j=-edge/4;j<edge/4;++j) {
                    V p=At(2+4*i,-.158f,2+4*j);
                    a.Box(p,At(3.96f,.32f,3.96f),Finish(Ground.Deck,(i+j)%2==0 ? 0x72839d : 0x8094b1),.079f);
                    for(int n=-1;n<=1;n+=2) {
                        a.Box(p+At(n*1.65f,.167f,0),At(.079f,.012f,2.84f),Alloy);
                        for(int k=-1;k<=1;k+=2)
                            a.Box(p+At(n*1.44f,.171f,k*1.66f),At(.45f,.011f,.079f),k>0?Basin:Pale);
                    }
                }
                for(int j=-1;j<=1;j+=2) {
                    for(int i=-1;i<=1;i+=2) {
                        V p=At((edge-8)*j,.025f,6.93f*i);
                        a.Box(p,At(16,.015f,.19f),Lit(Gold));
                        for(int k=0;k<9;k++) a.Box(p+V.right*(k-4)*1.68f,At(.36f,.022f,.49f),Ink,0,0,33);
                    }
                    for(int i=0;i<4;++i) {
                        V p=At((edge-11+i*2.4f)*j,.037f,0);
                        for(int k=-1;k<=1;k+=2) a.Beam(p+V.forward*k*2,p+V.right*j*1.6f,.32f,.02f,Cream);
                    }
                    a.Box(At((edge+.48f)*j,3.6f,0),At(.87f,7.41f,14.42f),Basin,.19f);
                    for(int k=0;k<10;++k)
                        a.Box(At(edge*j,.39f+k*.7f,0),At(.21f,.55f,13.8f),Alloy,.044f);
                    for(int k=-1;k<=1;k+=2)
                        a.Box(At(edge*j,3.6f,k*7),At(1.48f,7.49f,.54f),Pale,.071f);
                    a.Box(At(j*edge,7.6f,0),At(1.66f,.81f,15),Pale,.066f);
                    var number=At(j*(edge-.212f),3.56f,0);
                    a.Box(number,At(.227f,3.84f,6.8f),Basin,.073f);
                    Digit(a,0,number+At(-j*.146f,0,-j*1.11f),1.37f,-90*j,Pale);
                    Digit(a,j<0?1:2,number+At(-j*.146f,0,j*1.11f),1.37f,-90*j,Pale);
                    for(int k=-1;k<=1;k+=2) {
                        a.Box(number+At(0,0,4.43f*k),At(.331f,5.97f,.19f),Finish(Ground.Neon,Cyan));
                        a.Box(number+At(0,0,5.31f*k),At(.29f,5.96f,.54f),Basin,.037f);
                        for(int n=0;n<10;n++) a.Box(number+At(-.152f*j,-2.67f+n*.59f,5.31f*k),At(.064f,.245f,.541f),
                            Gold,0,31);
                    }
                }
                for(int k=0;k<4;++k) {
                    var rot=Quaternion.Euler(0,k*90,0);
                    for(int i=0;i<edge/2;i++) {
                        if(k%2==1 && i>=edge/4-2 && i<edge/4+2) continue;
                        V p=rot*At(4*i+2-edge,0,edge+.37f);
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
                foreach(var tile in map.Fields) {
                    var p=At(tile.X,.023f,tile.Z);
                    a.Box(p,At(tile.W*2,.012f,tile.D*2),0x51458c);
                    for(int k=0;k<4;k++) a.Ring(p+V.up*.013f,tile.D*(.53f+.14f*k),.09f,Lit(0xd8a6ff),32,true);
                    for(int j=-1;j<=1;j+=2) {
                        a.Box(p+At(j*tile.W,.022f,0),At(.11f,.018f,tile.D*2),Lit(0xda81ff));
                        a.Box(p+At(0,.022f,j*tile.D),At(tile.W*2,.018f,.11f),Lit(0xda81ff));
                    }
                }
                for(int j=-1;j<=1;j+=2) {
                    a.Box(At(24*j,.015f,0),At(2,.012f,77),Basin);
                    for(int i=0;i<14;i++)
                        a.Box(At(24*j,.024f,-38+i*5.75f),At(.22f,.016f,3),Lit(Cyan));
                    for(int i=0;i<7;i++) {
                        var beam=At(j*30,6.9f,(j>0?18:-39)+i*3.4f);
                        a.Box(beam,At(19,.62f,.82f),Alloy);
                        a.Box(beam-V.up*.35f,At(16,.11f,.5f),Lit(j>0?Mint:Gold));
                    }
                }
                foreach(var b in Data.Maps[5].Boxes) {
                    V p=At(b.X,0,b.Z);
                    if(b.Art==13) {
                        a.Box(p+V.up*b.H*.5f,At(b.W*2,b.H,b.D*2),Metallic(Alloy),.109f);
                        for(int s=-1;s<=1;s+=2) {
                            var panel=p+At(b.W*s,b.H*.5f,0);
                            a.Box(panel,At(.056f,b.H*.767f,b.D*1.641f),Basin,.021f);
                            a.Box(panel+V.right*s*.031f,At(.046f,b.H*.691f,b.D*1.561f),Alloy,.018f);
                            for(int g=-1;g<=1;g+=2) {
                                var holder=panel+At(.075f*s,0,b.D*.62f*g);
                                a.Box(holder,At(.091f,b.H*.684f,.133f),Metallic(Pale),.023f);
                                a.Box(holder+At(s*.047f,.102f,0),At(.055f,.241f,.253f),Ink,.017f);
                                a.Box(holder+At(s*.079f,.113f,0),At(.034f,.135f,.135f),Metallic(Gold),.009f);
                            }
                            for(int k=-2;k<=2;k++) {
                                V vent=panel+At(s*.052f,k*.115f,0);
                                a.Box(vent,At(.067f,.052f,b.D*.794f),k==2?Lit(Cyan):Basin,.013f,9);
                            }
                        }
                        for(int i=-1;i<=1;i+=2)
                        {
                            a.Box(p+At(0,b.H*.5f,i*b.D),At(b.W*1.76f,b.H*.74f,.055f),Pale,.02f);
                            a.Box(p+At(b.W*.69f*i,b.H*.5f,0),At(.229f,b.H+.083f,b.D*2+.18f),Ink,.04f);
                            a.Box(p+At(0,b.H*.5f,i*(b.D+.06f)),At(.69f,.36f,.077f),Ink);
                            a.Box(p+At(0,b.H*.5f,i*(b.D+.11f)),At(.46f,.097f,.074f),Lit(Cyan));
                            for(int s=-1;s<=1;s+=2) {
                                var tab=p+At(s*b.W*.69f,b.H*.5f,i*(b.D+.118f));
                                a.Box(tab,At(.34f,.441f,.118f),Metallic(0x849cae),.039f);
                                a.Box(tab+V.forward*i*.065f,At(.227f,.205f,.073f),Basin,.031f);
                                a.Box(tab+V.forward*i*.117f,At(.273f,.077f,.049f),Metallic(Gold),.016f);
                                for(int k=0;k<3;k++)
                                    a.Box(tab+At(-s*b.W*(.219f+k*.074f),b.H*.216f,-i*.077f),
                                        At(.057f,.176f,.053f),k==0?Basin:Alloy,0,0,0,-17);
                            }
                        }
                    }
                    else
                    {
                        for(int i=-1;i<=1;i+=2) {
                            V v=p+V.forward*i*.976f;
                            a.Tube(v,v+V.up*b.H,.979f,.979f,Metallic(Basin),24);
                            for(int k=0;k<6;k++) {
                                V rail=Radius(60*k,1.051f);
                                a.Beam(v+rail+V.up*.142f,v+rail+V.up*(b.H-.094f),.094f,.082f,Metallic(Pale));
                            }
                            a.Tube(v+V.up*(b.H-.063f),v+V.up*(b.H+.08f),.892f,.689f,Metallic(Steel),24);
                            a.Tube(v+V.up*(b.H+.082f),v+V.up*(b.H+.099f),.617f,.61f,Finish(Ground.Neon,Mint),24);
                            a.Tube(v+V.up*.49f,v+V.up*(b.H-.49f),1,1,Finish(Ground.Pane,0x208fac),24);
                            for(int k=0;k<4;k++) {
                                float y=.477f+k*(b.H-.971f)/3;
                                a.Tube(v+V.up*y,v+V.up*(y+.086f),1.035f,1.035f,Finish(Ground.Neon,Mint),24);
                            }
                        }
                    }
                }
            }));
            var core=Put(Root,Cached("Magnetic confinement",a=>{
                a.Ball(V.zero,At(1.52f,1.87f,1.52f),Lit(Cyan),18,9);
                for(int j=0;j<3;j++) {
                    var q=Quaternion.Euler(j*54,0,12+j*21);
                    a.Sweep(96,10,t=>q*Radius(t*360,2.4f+j*.39f),t=>.109f,
                        k=>C(k%12<3?Lit(Gold):Metallic(Pale)),true);
                    for(int k=0;k<6;k++) {
                        var led=q*Radius(k*60,2.4f+j*.39f);
                        a.Round(led,.197f,Metallic(Basin));
                        a.Round(led*1.044f,.113f,Lit(Cyan));
                    }
                }
            }),V.up*9);
            movers.Add(t=>core.localRotation=Quaternion.Euler(t*13,t*28,0));
            Put(Root,Cached("Blue planet and orbitals",a=>{
                V p=At(-15,27,78);
                a.Round(p,19.18f,Finish(Ground.Planet,0x195bcd),80);
                for(int i=0;i<80;++i) {
                    V v=Radius(i*4.5f,R(75,92))+V.up*R(-8,27);
                    a.Ball(v,At(R(.7f,3.6f),R(.7f,2.3f),R(.7f,2.6f)),i%2==0?0x555578:0x3b365c,6,4);
                }
                for(int j=-1;j<=1;j+=2) {
                    V sat=At(43*j,14,56);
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
                }),V.right*edge*j,false);
                var arrows=Put(Root,Cached("Air jet",a=>{
                    for(int i=0;i<28;++i) a.Box(At(R(-5,5),R(.27f,3.5f),R(-6.2f,6.2f)),
                        At(R(.39f,2.64f),.041f,.025f),Lit(AquaColor));
                }),default,false);
                movers.Add(t=>{
                    int tick=Mathf.RoundToInt(t*50);
                    bool on=side==(tick/600%2==0?1:-1);
                    light.gameObject.SetActive(on && tick%600>=310 && (tick%600>=410 || tick%25<15));
                    arrows.gameObject.SetActive(on && tick%600>=410);
                    arrows.localPosition=V.right*(side*(edge-10+(t*15)%6));
                });
            }
        }
    }
}
