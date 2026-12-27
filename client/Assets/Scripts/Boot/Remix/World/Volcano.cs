using UnityEngine;
using static Ac.Remix.Art;
using V = UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class Scenery
    {
        Transform tide, warning, steam;
        public void Effects(State s)
        {
            if(Map==4) DisplayScore(s.Score);
            if(Map!=2) return;
            int t=s.Elapsed%850;
            tide.gameObject.SetActive(s.Cooling==0 && t>=575);
            warning.gameObject.SetActive(s.Cooling==0 && t>=425 && t<575 && t%16<11);
            steam.gameObject.SetActive(s.Cooling>0);
        }
        void Volcano()
        {
            Atmosphere(0x311747,0xff7139,0xffd976,0x97849d,0xffcd89,1.42f,.47f,22,77);
            key.transform.rotation=Quaternion.Euler(28,38,0);
            const int Stone=0x453144,Lava=0xff4721,Orange=0xff972a;
            Put(Root,Cached("Caldera",a=>{
                a.Box(At(0,-1,0),At(48,1.97f,48),0x66394a);
                a.Box(At(0,-1.77f,0),At(111,.24f,111),Lit(Lava));
                for(int i=-6;i<6;i++) for(int j=-6;j<6;j++) {
                    V p=At(4*i+2,-.199f,4*j+2);
                    a.Box(p,At(3.96f,.4f,3.96f),(i+j)%2==0?0x633e4c:0x573648,.096f);
                    for(int k=0;k<5;k++) {
                        V v=p+At(R(-1.55f,1.55f),.209f,R(-1.56f,1.56f));
                        a.Tri(v,v+At(.14f,0,.22f),v+At(.37f,0,-.18f),V.up,k%3==0?0x91463e:Stone);
                    }
                }
                for(int j=-1;j<=1;j+=2) {
                    a.Box(At(0,.011f,j*8),At(20,.019f,3.2f),0x331e33);
                    for(int i=0;i<36;++i) {
                        a.Box(At(-9.73f+i*.55f,.024f,j*8),At(.137f,.014f,3.2f),0x92452c);
                        for(int k=-1;k<=1;k+=2)
                            a.Box(At(-9.73f+i*.55f,.022f,j*8+k*1.63f),At(.25f,.021f,.34f),Gold,0,0,32);
                    }
                }
                for(int i=0;i<24;++i)
                {
                    V p=Radius(i*15,R(37,53))-V.up*2;
                    float h=i%6==0 ? 34 : R(6,21);
                    a.Tube(p,p+V.up*h,13,4,i%3==0?0x4b293d:0x341e36,8);
                    for(int k=0;k<(i%3==0?9:3);++k)
                    {
                        V v=Radius(k*40,1);
                        a.Beam(p+v*13,p+V.up*h+v*4,.24f,.37f,Lit(Lava));
                    }
                    a.Tube(p+V.up*(h-.28f),p+V.up*(h+.12f),4.5f,4.37f,Lit(Orange),8);
                    if (i%3!=0) continue;
                    for(int k=0;k<8;k++)
                        a.Ball(p+V.up*(h+R(.31f,6))+Radius(k*45,2),At(2.3f,R(3,7),2.8f),k%3==0?0x331930:0x713544);
                }
                for (int k=0;k<4;++k) {
                    var rot=Quaternion.Euler(0,90*k,0);
                    for(int i=0;i<12;i++)
                    {
                        V p=rot*At(i*4-22,0,24.47f);
                        a.Tube(p-V.up*2,p+V.up*R(.48f,2),1.31f,.92f,Stone,6);
                        a.Box(p+V.up*.3f,At(4,.19f,.14f),Lit(Orange),0,0,90*k);
                    }
                }
                foreach(var b in Data.Maps[2].Boxes)
                {
                    V p=At(b.X,0,b.Z), d=At(b.W*2,b.H,b.D*2);
                    if(b.Art==6) {
                        a.Box(p+V.up*b.H*.5f,d,0x332334,.25f);
                        for(int i=0;i<9;++i) {
                            var v=p+At(R(-b.W*.78f,b.W*.78f),b.H*.66f,R(-b.D*.81f,b.D*.81f));
                            float r=R(.47f,1.02f);
                            a.Tube(v,v+V.up*R(.54f,1.85f),r,r*.67f,i%2==0?Stone:0x623849,6);
                        }
                        for(int j=1;j<3;j++) a.Box(p+V.up*(b.H*j/3),At(d.x+.017f,.145f,d.z+.022f),Lit(Lava),.03f);
                    }
                    else {
                        a.Box(p+V.up*b.H*.5f,d,0x31445c,.15f);
                        for(int j=-1;j<=1;j+=2) {
                            a.Box(p+At(0,b.H*.5f,j*b.D),At(b.W*1.4f,b.H*.53f,.04f),Ink);
                            for(int k=-2;k<=2;k++) {
                                a.Box(p+At(k*b.W*.22f,b.H*.5f,j*(b.D+.04f)),At(.11f,b.H*.42f,.041f),Lit(Orange));
                                a.Box(p+At(j*b.W,b.H*.5f,k*b.D*.29f),At(.12f,b.H*.71f,.14f),Lit(Red));
                            }
                        }
                    }
                }
                foreach(int i in new[]{1,4}) {
                    var p=XZ(Data.Maps[2].Nodes[i],.047f);
                    a.Ring(p,2.74f,.102f,Lit(Mint),32,true);
                    a.Tube(p,p+V.up*.12f,1.32f,1.32f,Steel,12);
                    a.Ring(p+V.up*.132f,1.21f,.14f,Lit(AquaColor));
                    for(int k=0;k<6;k++) a.Box(p+V.up*.136f,At(1.91f,.04f,.11f),Lit(Mint),0,0,30*k);
                }
            }));
            tide=Put(Root,Cached("High tide",a=>{
                for(int j=-1;j<=1;j+=2) {
                    a.Box(At(0,.039f,j*8),At(20,.024f,3.2f),Lit(Lava));
                    for(int i=0;i<60;i++)
                        a.Ball(At(R(-9.7f,9.7f),.046f,j*8+R(-1.4f,1.4f)),At(.34f,R(.05f,.34f),.24f),Lit(i%2==0?Orange:Gold),6,4);
                }
            }),default,false);
            warning=Put(Root,Cached("Tide signal",a=>{
                for(int j=-1;j<=1;j+=2) for(int i=0;i<12;i++)
                    a.Box(At(i*1.65f-9,.044f,j*8),At(.35f,.012f,3.38f),Lit(Orange),0,0,23);
            }),default,false);
            steam=Put(Root,Cached("Cool steam",a=>{
                foreach(int i in new[]{1,4}) for(int j=0;j<11;j++)
                {
                    var p=XZ(Data.Maps[2].Nodes[i])+At(R(-1,1),R(.26f,1.87f),R(-1,1));
                    a.Ball(p,At(.16f,.31f,.15f),Lit(i%2==0?Cream:Mint),6,4);
                }
            }),default,false);
            var sparks=Put(Root,Cached("Embers",a=>{
                for(int i=0;i<560;++i)
                    a.Box(At(R(-30,30),R(-5,20),R(-30,30)),At(.051f,.1f,.05f),Lit(i%2==0?Orange:Gold));
            }),default,false);
            movers.Add(t=>{
                sparks.localPosition=At(Mathf.Sin(t)*2,Mathf.Sin(t*.46f)*4,Mathf.Cos(t));
                tide.localPosition=V.up*(.056f+.04f*Mathf.Sin(t*3.23f));
                steam.localPosition=V.up*(.24f+.22f*Mathf.Sin(t*7));
            });
        }
    }
}
