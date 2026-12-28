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
            Atmosphere(0x311747,0xff7139,0xffd976,0x97849d,0xffcd89,1.42f,.47f,54,143);
            var map=Data.Maps[2]; int edge=(int)map.Limit;
            key.transform.rotation=Quaternion.Euler(28,38,0);
            const int Stone=0x453144,Lava=0xff4721,Orange=0xff972a;
            Put(Root,Cached("Caldera",a=>{
                a.Box(At(0,-1,0),At(edge*2,1.97f,edge*2),0x66394a);
                a.Box(At(0,-1.77f,0),At(169,.24f,169),Lit(Lava));
                for(int i=-edge/4;i<edge/4;i++) for(int j=-edge/4;j<edge/4;j++) {
                    V p=At(4*i+2,-.199f,4*j+2);
                    a.Box(p,At(3.96f,.4f,3.96f),(i+j)%2==0?0x633e4c:0x573648,.096f);
                    for(int k=0;k<5;k++) {
                        V v=p+At(R(-1.55f,1.55f),.209f,R(-1.56f,1.56f));
                        a.Tri(v,v+At(.14f,0,.22f),v+At(.37f,0,-.18f),V.up,k%3==0?0x91463e:Stone);
                    }
                }
                foreach(var tile in map.Fields) {
                    V p=At(tile.X,.013f,tile.Z);
                    a.Box(p,At(tile.W*2,.018f,tile.D*2),0x421932);
                    for(float x=.25f;x<tile.W*2;x+=.67f) {
                        var v=p+At(x-tile.W,.013f,0);
                        a.Box(v,At(.131f,.012f,tile.D*2),0x9d402d);
                        for(int side=-1;side<=1;side+=2)
                            a.Box(v+V.forward*(tile.D*side),At(.22f,.02f,.27f),Gold,0,0,30);
                    }
                }
                foreach(int z in new[]{-22,22}) foreach(float x in new[]{-27.5f,0,27.5f}) {
                    var p=At(x,.032f,z);
                    float w=x==0?9.92f:8.92f;
                    for(int i=-5;i<=5;++i) a.Box(p+V.forward*(i*.51f),At(w,.04f,.48f),Steel);
                    for(int j=-1;j<=1;j+=2)
                        a.Box(p+At((w/2-.25f)*j,.028f,0),At(.21f,.029f,5.56f),Lit(Mint));
                }
                // Ore tramway, with a siding under the south hoist.
                for(int j=-1;j<=1;j+=2) a.Box(At(-30+j*.82f,.031f,-24),At(.12f,.05f,34),Steel);
                for(int j=0;j<25;j++) a.Box(At(-30,.019f,-40+j*1.34f),At(2.58f,.031f,.28f),Brown);
                for(int j=0;j<6;++j) a.Ring(At(-2,.028f,35),4+j*.54f,.24f,
                    j%2==0?0x9f4935:0x48223b,44,true);
                for(int i=0;i<24;++i)
                {
                    V p=Radius(i*15,R(82,97))-V.up*2;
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
                    for(int i=0;i<edge/2;i++)
                    {
                        V p=rot*At(i*4-edge+2,0,edge+1.13f);
                        a.Tube(p-V.up*2,p+V.up*R(.48f,2),1.31f,.92f,Stone,6);
                        a.Box(p+V.up*.3f,At(4,.19f,.14f),Lit(Orange),0,0,90*k);
                    }
                }
                foreach(var b in Data.Maps[2].Boxes)
                {
                    V p=At(b.X,0,b.Z), d=At(b.W*2,b.H,b.D*2);
                    if(b.Art==19) {
                        a.Tube(p,p+V.up*b.H,b.W,b.W*.71f,Steel,12);
                        for(int k=0;k<5;k++) {
                            float y=b.H*(.2f+k*.179f),r=b.W*(1.04f-.047f*k);
                            a.Tube(p+V.up*y,p+V.up*(y+.23f),r,r,k==4?Lit(Mint):Cream,12);
                        }
                        for(int k=0;k<6;k++) {
                            V v=Radius(60*k,b.W*.75f);
                            a.Beam(p+v*1.27f,p+v+V.up*b.H,.19f,.19f,Ink);
                            a.Ball(p+V.up*(b.H+.47f+k*.61f)+v*.32f,At(.65f,.46f,.65f),0x89a6b7,7,4);
                        }
                    } else if(b.Art==6) {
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
                foreach(var tile in map.Fields) {
                    a.Box(At(tile.X,.039f,tile.Z),At(tile.W*2,.024f,tile.D*2),Lit(Lava));
                    for(int i=0;i<20;i++)
                        a.Ball(At(tile.X+R(-tile.W,tile.W),.046f,tile.Z+R(-tile.D,tile.D)),At(.34f,R(.05f,.31f),.21f),Lit(i%2==0?Orange:Gold),6,4);
                }
            }),default,false);
            warning=Put(Root,Cached("Tide signal",a=>{
                foreach(var tile in map.Fields)
                    for(float x=1;x<tile.W*2;x+=1.65f)
                        a.Box(At(tile.X+x-tile.W,.044f,tile.Z),At(.35f,.012f,tile.D*2),Lit(Orange),0,0,23);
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
                    a.Box(At(R(-edge,edge),R(-5,20),R(-edge,edge)),At(.051f,.1f,.05f),Lit(i%2==0?Orange:Gold));
            }),default,false);
            movers.Add(t=>{
                sparks.localPosition=At(Mathf.Sin(t)*2,Mathf.Sin(t*.46f)*4,Mathf.Cos(t));
                tide.localPosition=V.up*(.056f+.04f*Mathf.Sin(t*3.23f));
                steam.localPosition=V.up*(.24f+.22f*Mathf.Sin(t*7));
            });
        }
    }
}
