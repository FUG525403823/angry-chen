using UnityEngine;
using static Ac.Remix.Art;
using V = UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class Scenery
    {
        const int Violet=0x6035ad, Pink=0xff4288, Blue=0x294076;
        static void Tent(Art a,V foot,float h,float r)
        {
            for(int i=0;i<16;++i)
            {
                V p=foot+Radius(i*22.5f,r);
                V q=foot+Radius((i+1)*22.5f,r);
                int c=Fabric(i%2==0 ? Pink:Cream);
                a.Quad(p,q,q+V.up*h,p+V.up*h,p-foot,c);
                a.Tri(p+V.up*h,q+V.up*h,foot+V.up*(h+r*1.28f),p-foot+V.up,c);
                a.Round(p+V.up*h,.13f,Lit(Gold),6);
            }
            var peak=foot+V.up*(h+r*1.28f);
            a.Tube(peak,peak+V.up*2,.09f,.071f,Ink);
            a.Tri(peak+V.up*2,peak+At(1.8f,1.6f,0),peak+V.up*1.13f,V.back,Lit(Gold));
        }
        void Fairground()
        {
            Atmosphere(0x160e52,0xff909a,0xffefce,0x9381ae,0xffdeb6,1.08f,.97f,50,126);
            int edge=(int)Data.Maps[1].Limit;
            Put(Root,Cached("Boardwalk",a=>{
                a.Box(At(0,-.31f,0),At(125,.6f,125),0x322651);
                for(int i=-edge;i<edge;++i)
                    for(int j=0;j<edge/4;++j)
                        a.Box(At(i+.5f,-.045f,-edge+4+8*j+(i%2)*1.3f),At(.974f,.09f,7.93f),
                            Finish(Ground.Boardwalk,(i+j)%3==0 ? 0x604375:0x704b81));
                for(int j=0;j<4;++j) {
                    var rot=Quaternion.Euler(0,j*90,0);
                    for(int i=0;i<=2*edge/3;++i) {
                        var p=rot*At(-edge+i*3,0,edge);
                        a.Tube(p,p+V.up*1.4f,.15f,.13f,Blue,7);
                        a.Round(p+V.up*1.5f,.23f,Lit(i%2==0?Gold:Mint));
                        if(i<2*edge/3) a.Beam(p+V.up,p+V.up+rot*V.right*3,.17f,.2f,Pink);
                    }
                }
                for(int i=0;i<440;++i)
                {
                    V p=At(R(-edge,edge),.016f,R(-edge,edge));
                    a.Box(p,At(.045f,.004f,.14f),i%2==0?Gold:Pink,0,0,R(0,360));
                }
                for(int i=-1;i<=1;i+=2)
                    a.Box(At(0,.025f,Data.TrainZ+i*.73f),At(edge*2+7,.04f,.092f),Lit(Gold));
                for(int i=-edge/2;i<=edge/2;i++) a.Box(At(2*i,.008f,Data.TrainZ),At(.25f,.046f,1.88f),Ink);
                for(int i=0;i<8;++i)
                {
                    var p=Radius(i*45f+18,58);
                    Tent(a,p,5+2*(i%2),6);
                    for(int j=0;j<6;++j) {
                        var end=p+At(R(-5,5),R(12,19),R(-3,3));
                        a.Beam(p+V.up*9,end,.03f,.03f,Cream);
                        a.Ball(end,At(.85f,1.1f,.85f),Lacquer(j%3==0?Pink:j%3==1?Gold:Mint),14,8);
                    }
                }
                // Concentric paving around the wheel and striped ticket lanes.
                for(int j=0;j<4;++j) {
                    a.Ring(At(-8,.017f,23),5+j*.44f,.14f,Lit(j%2==0?Gold:Pink),48,true);
                    a.Ring(At(Data.CarouselX,.017f,Data.CarouselZ),Data.CarouselHalf+.4f+j*.19f,.08f,Lit(j%2==0?Mint:Pink),42,true);
                }
                for(int j=-1;j<=1;j+=2) {
                    for(int k=0;k<16;++k) {
                        var p=At(j*(8+k*1.4f),.02f,-19);
                        a.Box(p,At(.69f,.018f,1.8f),k%2==0?Gold:Pink);
                    }
                    for(int k=0;k<13;++k)
                        a.Box(At(j*31,.02f,-30+k*5),At(.28f,.01f,2.7f),Lit(Mint));
                }
                foreach (var b in Data.Maps[1].Boxes)
                {
                    V p=At(b.X,0,b.Z);
                    if(b.Art==18) {
                        a.Box(p+V.up*b.H*.5f,At(2*b.W,b.H,2*b.D),Blue,.16f);
                        for(int j=0;j<4;++j)
                            a.Box(p+V.up*(.5f+j*.63f),At(2*b.W+.07f,.22f,2*b.D+.07f),Lit(j%2==0?Gold:Pink));
                    } else if (b.Art==3) {
                        a.Tube(p,p+V.up*5,1.63f,1.63f,Violet,12);
                        for(int i=0;i<12;i++) a.Beam(p+Radius(i*30,1.65f),p+Radius(i*30,1.65f)+V.up*5,.12f,.12f,Lit(Gold));
                        for(int i=0;i<24;++i) {
                            V u=p+V.up*4.8f+Radius(i*15,6.34f),v=p+V.up*4.8f+Radius((i+1)*15,6.34f);
                            a.Tri(u,v,p+V.up*8.3f,u-p,i%2==0?Pink:Cream);
                            a.Tri(u,v,p+V.up*8.3f,p-u,Violet);
                            a.Beam(u,v,.15f,.21f,Gold);
                            a.Round(u,.18f,Lit(i%2==0?AquaColor:Gold));
                        }
                    } else if(b.Art==4) {
                        V dim=At(2*b.W,b.H,2*b.D);
                        a.Box(p+V.up*b.H*.5f,dim,0x273361,.1f);
                        for(int s=-1;s<=1;s+=2) {
                            V fascia=p+At(s*(b.W+.03f),b.H*.44f,0);
                            a.Box(fascia,At(.14f,b.H*.68f,b.D*1.76f),Lacquer(Pink),.051f);
                            a.Box(fascia+V.right*s*.071f,At(.081f,b.H*.617f,b.D*1.627f),Violet,.034f);
                            for(int n=0;n<4;n++) {
                                float r=.69f-.143f*n;
                                V center=fascia+V.right*s*(.105f+n*.06f);
                                a.Tube(center,center+V.right*s*.078f,r,r,n%2==0?Cream:Lacquer(Red),24);
                            }
                            for(int k=-1;k<=1;k+=2)
                                a.Tube(p+At(s*b.W,.01f,k*b.D),p+At(s*b.W,b.H,k*b.D),.083f,.069f,Metallic(Gold));
                        }
                        for(int j=-1;j<=1;j+=2) {
                            a.Box(p+At(0,1,j*b.D),At(dim.x+.4f,.18f,.64f),Gold);
                            for(int k=-2;k<=2;k++) {
                                var prize=p+At(k*b.W*.34f,1.34f,j*(b.D+.07f));
                                int dye=k%2==0?Pink:Mint;
                                a.Round(prize,.24f,Woolly(dye),10);
                                for(int s=-1;s<=1;s+=2) {
                                    a.Round(prize+At(.17f*s,.147f,0),.099f,Woolly(dye));
                                    a.Round(prize+At(.095f*s,.031f,.219f*j),.032f,Ink,7);
                                }
                                a.Ball(prize+At(0,-.059f,.221f*j),At(.082f,.052f,.049f),Cream);
                                a.Round(p+At(k*b.W*.36f,.57f,j*(b.D+.02f)),.099f,Lit(Gold));
                            }
                        }
                        for(int j=0;j<10;++j) {
                            float w=dim.x+.66f;
                            a.Box(p+At((j-4.5f)*w*.1f,b.H,0),At(w*.101f,.52f,dim.z+.63f),j%2==0?Pink:Cream,.035f);
                        }
                        a.Star(p+At(0,b.H+.6f,-b.D-.36f),.76f,Lit(Gold));
                    } else {
                        a.Box(p+V.up*(b.H/2),At(2*b.W,b.H,2*b.D),Lacquer(Pink),.16f);
                        a.Box(p+V.up*(b.H/2),At(.42f,b.H+.03f,2*b.D+.04f),Gold);
                        a.Box(p+V.up*(b.H/2),At(2*b.W+.04f,b.H+.05f,.42f),Gold);
                        a.Box(p+V.up*(b.H-.12f),At(2*b.W+.1f,.26f,2*b.D+.1f),0xff80b0,.07f);
                        var ribbon=p+V.up*(b.H+.075f);
                        for(int j=-1;j<=1;j+=2) {
                            V Loop(float t) {
                                float arc=t*Mathf.PI*2;
                                return ribbon+At(.324f*j*(1-Mathf.Cos(arc)),.17f*Mathf.Sin(arc)+.163f*(1-Mathf.Cos(arc)),0);
                            }
                            a.Sweep(24,7,Loop,t=>.083f,k=>C(Metallic(Gold)),true);
                            a.Beam(ribbon,ribbon+At(j*.507f,.007f,.491f),.221f,.04f,Metallic(Gold));
                        }
                        a.Round(ribbon,.194f,Lacquer(0xff7436));
                    }
                }
                // Elevated coaster track on the eastern skyline.
                V Rail(float k) => At(46+Mathf.Sin(k*6)*4,9+Mathf.Sin(k*8)*5,-49+98*k);
                for(int i=0;i<48;i++)
                {
                    V p=Rail(i/48f),q=Rail((i+1)/48f);
                    if(i%3==0) a.Tube(At(p.x,0,p.z),p,.16f,.15f,Blue);
                    for(int j=-1;j<=1;j+=2) a.Beam(p+V.right*j,q+V.right*j,.17f,.2f,Lit(Mint));
                    a.Beam(p-V.right,p+V.right,.09f,.1f,Pink);
                }
            }));
            V hub=At(-8,15,31);
            Put(Root,Cached("Ferris legs",a=>{
                for(int k=-1;k<=1;k+=2) a.Beam(V.zero,At(k*6,-15,0),.58f,.79f,Blue);
            }),hub);
            Transform wheel=Put(Root,Cached("Star wheel",a=>{
                a.Star(V.back,2.1f,Lit(Gold));
                for(int i=0;i<48;i++) {
                    V u=Quaternion.Euler(0,0,i*7.5f)*V.up, v=Quaternion.Euler(0,0,(i+1)*7.5f)*V.up;
                    a.Beam(u*10,v*10,.37f,.31f,Lit(Pink));
                    a.Beam(u*8.6f,v*8.6f,.14f,.16f,Lit(Mint));
                    a.Round(u*9.4f,.18f,Lit(Cream));
                    if(i%4==0) {
                        a.Beam(V.zero,u*10,.15f,.15f,Ink);
                        a.Tube(u*10-V.forward*1.01f,u*10+V.forward*1.01f,.112f,.112f,Metallic(Gold));
                        a.Beam(u*8.6f,Quaternion.Euler(0,0,(i+2)*7.5f)*V.up*10,.076f,.096f,Blue);
                        a.Beam(u*8.6f,Quaternion.Euler(0,0,(i-2)*7.5f)*V.up*10,.076f,.096f,Blue);
                    }
                }
            }),hub);
            var cabins=new Transform[12];
            for(int i=0;i<cabins.Length;i++) {
                int paint=i%3==0?Red:i%3==1?Violet:0x137f99;
                V peg=Quaternion.Euler(0,0,30*i)*V.up*10;
                cabins[i]=Put(wheel,Cached("Gondola "+paint,a=>{
                    a.Box(V.down*.57f,At(1.98f,.36f,1.71f),Lacquer(paint),.116f);
                    a.Box(V.down*1.79f,At(1.86f,.72f,1.55f),Lacquer(paint),.167f);
                    a.Box(V.down*1.49f,At(1.95f,.103f,1.65f),Metallic(Gold),.043f);
                    a.Box(V.down*1.087f,At(1.68f,.814f,1.46f),Finish(Ground.Pane,0xffb858),.068f);
                    for(int j=-1;j<=1;j+=2) {
                        a.Beam(At(0,0,j*.91f),At(0,-.53f,j*.76f),.138f,.127f,Blue);
                        a.Box(At(0,-1.067f,j*.74f),At(.073f,.804f,.071f),Blue);
                        for(int s=-1;s<=1;s+=2)
                            a.Box(At(s*.854f,-1.067f,j*.731f),At(.118f,.847f,.124f),Blue,.024f);
                        a.Round(At(j*.65f,-1.796f,-.783f),.076f,Lit(Cream));
                    }
                }),peg);
            }
            // The axle moves around the rim, cabins hang below each axle.
            movers.Add(t=>{
                float turn=t*6;
                wheel.localRotation=Quaternion.Euler(0,0,turn);
                for(int i=0;i<cabins.Length;i++)
                    cabins[i].localRotation=Quaternion.Euler(0,0,-turn+1.42f*Mathf.Sin(t*2.1f+i*.51f));
            });
            var spin=Put(Root,Cached("Merry go round",a=>{
                for(int j=-1;j<=1;j+=2)
                {
                    a.Box(At(0,.75f,j*(Data.CarouselHalf*.5f+.75f)),At(.61f,.48f,Data.CarouselHalf-1.57f),Red,.09f);
                    a.Box(At(0,.89f,j*(Data.CarouselHalf*.5f+.75f)),At(.64f,.18f,Data.CarouselHalf-1.51f),Lit(Gold));
                    V p=At(0,1.3f,j*(Data.CarouselHalf-.3f));
                    a.Tube(p-V.up*1.22f,p+V.up*3.4f,.079f,.076f,Cream);
                    a.Ball(p,At(.96f,.43f,.39f),Cream);
                    a.Box(p+At(j*.72f,.4f,0),At(.5f,1,.42f),Cream,.08f,0,0,-j*23);
                    a.Ball(p+At(j*1.03f,.88f,0),At(.52f,.26f,.31f),Gold);
                    a.Ball(p+V.up*.3f,At(.41f,.22f,.4f),Pink);
                }
            }),At(Data.CarouselX,0,Data.CarouselZ));
            var train=Put(Root,Cached("Cotton express",a=>{
                for(int i=-1;i<=1;++i)
                {
                    V p=At(i*Data.TrainHalf*.9f,.69f,0);
                    a.Box(p,At(1.9f,.93f,1.6f),i==0?0x23a2e8:Red,.15f);
                    a.Box(p+V.up*.53f,At(1.94f,.23f,1.7f),Metallic(Gold),.064f);
                    if(i<=0) {
                        a.Box(p+V.up*1.074f,At(1.56f,.931f,1.37f),Lacquer(i==0?Blue:Violet),.081f);
                        a.Box(p+V.up*1.53f,At(1.919f,.174f,1.648f),Red,.061f);
                        for(int s=-1;s<=1;s+=2) for(int pane=-1;pane<=1;pane+=2)
                            a.Box(p+At(.355f*pane,1.056f,s*.694f),At(.54f,.586f,.073f),Finish(Ground.Pane,0xffb84f),.032f);
                    }
                    for(int j=-1;j<=1;j+=2)
                        for(int k=-1;k<=1;k+=2) {
                            var hubPoint=p+At(j*.57f,-.32f,k*.72f);
                            V axle=V.forward*k;
                            a.Tube(hubPoint,hubPoint+axle*.16f,.34f,.34f,Ink,18);
                            a.Tube(hubPoint+axle*.152f,hubPoint+axle*.195f,.251f,.238f,Metallic(Gold),18);
                            a.Tube(hubPoint+axle*.195f,hubPoint+axle*.232f,.131f,.121f,Steel,12);
                            a.Tube(hubPoint+axle*.231f,hubPoint+axle*.254f,.066f,.059f,Cream,8);
                        }
                    for(int k=-1;k<=1;k+=2)
                        a.Beam(p+At(-.591f,-.32f,.956f*k),p+At(.591f,-.32f,.956f*k),.039f,.081f,Metallic(0xcf5332));
                }
                a.Tube(At(2,1,0),At(2,1.88f,0),.25f,.41f,Blue);
                a.Round(At(2.86f,.87f,0),.37f,Lit(Cream));
            }));
            movers.Add(t=>{
                spin.localRotation=Quaternion.Euler(0,t*Data.Hz*Data.CarouselDegrees,0);
                train.localPosition=At(-(edge+Data.Offstage)+(t*Data.Hz%Data.TrainPeriod)*Data.TrainSpeed,0,Data.TrainZ);
            });
        }
        const int AquaColor=0x53f2ff;
    }
}
