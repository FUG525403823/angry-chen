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
                int c=i%2==0 ? Pink:Cream;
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
                            (i+j)%3==0 ? 0x604375:0x704b81);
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
                        a.Ball(end,At(.85f,1.1f,.85f),j%3==0?Pink:j%3==1?Gold:Mint);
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
                        for(int j=-1;j<=1;j+=2) {
                            a.Box(p+At(0,1,j*b.D),At(dim.x+.4f,.18f,.64f),Gold);
                            for(int k=-2;k<=2;k++) {
                                a.Round(p+At(k*b.W*.34f,1.3f,j*(b.D+.07f)),.24f,k%2==0?Pink:Mint);
                                a.Round(p+At(k*b.W*.36f,.57f,j*(b.D+.02f)),.099f,Lit(Gold));
                            }
                        }
                        for(int j=0;j<10;++j) {
                            float w=dim.x+.66f;
                            a.Box(p+At((j-4.5f)*w*.1f,b.H,0),At(w*.101f,.52f,dim.z+.63f),j%2==0?Pink:Cream,.035f);
                        }
                        a.Star(p+At(0,b.H+.6f,-b.D-.36f),.76f,Lit(Gold));
                    } else {
                        a.Box(p+V.up*(b.H/2),At(2*b.W,b.H,2*b.D),Pink,.16f);
                        a.Box(p+V.up*(b.H/2),At(.42f,b.H+.03f,2*b.D+.04f),Gold);
                        a.Box(p+V.up*(b.H/2),At(2*b.W+.04f,b.H+.05f,.42f),Gold);
                        a.Box(p+V.up*(b.H-.12f),At(2*b.W+.1f,.26f,2*b.D+.1f),0xff80b0,.07f);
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
                        a.Box(u*10,At(2,1.77f,1.7f),i%8==0?Red:Violet,.23f);
                        a.Box(u*10,At(1.46f,.68f,1.81f),Lit(Gold));
                    }
                }
            }),hub);
            movers.Add(t=>wheel.localRotation=Quaternion.Euler(0,0,t*6));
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
                    a.Box(p+V.up*.53f,At(1.94f,.23f,1.7f),Gold,.064f);
                    for(int j=-1;j<=1;j+=2)
                        for(int k=-1;k<=1;k+=2)
                            a.Tube(p+At(j*.57f,-.32f,k*.72f),p+At(j*.57f,-.32f,k*.88f),.34f,.34f,Ink);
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
