using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static Ac.Remix.Art;
using V = UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class Scenery : IDisposable
    {
        public readonly Transform Root;
        public readonly int Map;
        public readonly Court Field;
        readonly Material sky;
        readonly List<Action<float>> movers = new List<Action<float>>();
        readonly System.Random rng;
        float R(float low, float high) => low + (high-low)*(float)rng.NextDouble();
        readonly Light key;
        public Scenery(Transform parent, int map,Court field=null)
        {
            Map = map;
            Field=field;
            Root = Child(parent, field?.Name??Data.Maps[map].Name);
            key = Child(Root, "Afternoon").gameObject.AddComponent<Light>();
            key.type = LightType.Directional;
            key.transform.localRotation = Quaternion.Euler(46,-38,0);
            key.shadows = LightShadows.Soft;
            key.shadowStrength = .84f;
            key.shadowBias = .22f;
            key.shadowNormalBias = .24f;
            key.shadowNearPlane = .15f;
            sky = new Material(Resources.Load<Material>("RemixSky"));
            rng = new System.Random(map + 4608);
            if(field!=null) {BuildCourt(field);return;}
            switch (map)
            {
                case 1: Fairground(); break;
                case 2: Volcano(); break;
                case 3: Market(); break;
                case 4: Pinball(); break;
                case 5: Outpost(); break;
                default: Ranch(); break;
            }
            AirAndShade();
        }
        void Atmosphere(int top, int low, int sun, int ambient, int light, float intensity, float stars = 0,
                        float fogStart = 31, float fogEnd = 91)
        {
            key.color = C(light);
            key.intensity = intensity;
            sky.SetColor("_Top", C(top)); sky.SetColor("_Low", C(low)); sky.SetColor("_Sun", C(sun));
            sky.SetFloat("_Stars", stars);
            sky.SetFloat("_Map",Map);
            fill=C(ambient); fog=C(low); start=fogStart; end=fogEnd;
            Activate();
        }
        Color fill, fog;
        float start, end;
        public void Activate()
        {
            RenderSettings.sun=key;
            RenderSettings.skybox=sky;
            RenderSettings.ambientMode=AmbientMode.Flat;
            RenderSettings.fog=true;
            RenderSettings.fogMode=FogMode.Linear;
            RenderSettings.ambientLight=fill;
            RenderSettings.fogColor=fog;
            RenderSettings.fogStartDistance=start;
            RenderSettings.fogEndDistance=end;
        }
        public void Animate(float seconds)
        {
            if(air) air.SetFloat(Breeze,seconds);
            foreach (var move in movers) move(seconds);
        }
        public void Dispose()
        {
            if (Root) { Root.gameObject.SetActive(false); UnityEngine.Object.Destroy(Root.gameObject); }
            contact?.Dispose();
            if(air) UnityEngine.Object.Destroy(air);
            UnityEngine.Object.Destroy(sky);
        }

        void Ranch()
        {
            Atmosphere(0x1685eb,0xc2f7ff,0xfff0a0,0x9da2b3,0xffedd3,1.22f,0,49,122);
            float edge=Data.Maps[0].Limit;
            Put(Root,Cached("Ranch · foothills", a =>
            {
                for (int i=0; i<32; ++i)
                {
                    float angle = i*11.25f;
                    V p = Radius(angle,R(73,92));
                    float h = R(9,25);
                    a.Ball(p+V.down*3,At(15,h,16),i%2==0 ? 0x347fb0 : 0x50a9bc,9,6);
                    if (i%3 == 0) a.Ball(p+V.up*(h*.73f-3),At(9,h*.31f,9),0xfffdf6,9,5);
                    var q = Radius(angle,R(65,75));
                    a.Ball(q+V.down*3,At(12,R(5,11),11),i%3==0 ? 0x78ba5f : 0x399971,9,5);
                    var c = Radius(angle,R(63,76)) + V.up*R(11,26);
                    if (i%2==0) for(int j=0;j<5;++j)
                        a.Ball(c+At((j-2)*2, j==2 ? 1.4f : 0,0),At(3,R(1,2.5f),3),Finish(Ground.Cloud,0xfffbee),14,8);
                }
                for (int i=0; i<74; ++i)
                {
                    V t = Radius(i*360f/74,1);
                    t*=(edge+R(4.5f,13))/Mathf.Max(Mathf.Abs(t.x),Mathf.Abs(t.z));
                    float h = R(3.5f,7.8f);
                    a.Tube(t,t+V.up*(h*.8f),.38f,.19f,Finish(Ground.Bark,0x77382a),10);
                    if (i%3!=0)
                    {
                        for (int j=0;j<3;++j)
                            a.Tube(t+V.up*(.24f+j*.2f)*h,t+V.up*(.7f+j*.2f)*h,
                                h*(.31f-j*.047f),0,j==1 ? 0x208765 : 0x145c55,8);
                    }
                    else
                    {
                        a.Ball(t+V.up*h, At(2.3f,2.6f,2.3f), 0x78c63e);
                        a.Round(t+At(1,h-.9f,-1),1.6f,0x339950);
                    }
                }
            }),default,false);
            Put(Root,Cached("Ranch · clover and dust", a =>
            {
                a.Box(At(0,-.41f,0),At(96,.8f,96),Finish(Ground.Grass,0x8fcb4d));
                for (int i=0; i<24; ++i)
                    a.Box(At(-edge+1.5f+i*3,-.023f,0),At(2.995f,.04f,edge*2+1),Finish(Ground.Grass,i%2==0?0x9edc51:0x8bd04b));
                for (int i=0;i<3;++i)
                    a.Box(At(0,.001f+i*.002f,0),At(i==0?5:3,.004f,edge*2.15f),Finish(Ground.Dirt,0xf2bf6e),0,0,i*60);
                for (int i=0; i<2350; ++i)
                {
                    V p = At(R(-edge,edge),.008f+R(0,.004f),R(-edge,edge));
                    bool road = Mathf.Abs(p.x) < 2.5f || Mathf.Abs(p.x*.5f+p.z*.866f)<1.55f || Mathf.Abs(p.x*.5f-p.z*.866f)<1.55f;
                    if (!road && i%4==0)
                    {
                        for (int j=-1;j<2;++j)
                            a.Tri(p+V.left*.065f,p+V.right*.065f,p+At(j*.17f,R(.08f,.31f),.025f),V.back,0x559d36);
                        if (i%5==0) a.Round(p+V.up*.22f,.077f,i%3==0?Cream:Gold,5);
                    }
                    else
                    {
                        float s = R(.04f,.4f);
                        a.Tri(p,p+At(s,0,.08f),p+At(-s,0,s*.71f),V.up,road ? 0xd99c54 : 0x79b13c);
                    }
                }
                a.Ring(V.up*.019f,4.6f,.15f,Cream,40,true);
                for (int i=0;i<4;++i)
                {
                    var q = Quaternion.Euler(0,90*i,0);
                    for (int j=0;j<=edge*2/3;++j)
                    {
                        V foot = q*At(j*3-edge,0,edge);
                        a.Box(foot+V.up*.83f,At(.29f,1.67f,.29f),Finish(Ground.Bark,0x975333),.037f);
                        a.Box(foot+V.up*1.64f,At(.34f,.22f,.34f),Cream);
                        if (j==edge*2/3) continue;
                        for(int k=0;k<2;++k) a.Beam(foot+V.up*(.56f+k*.62f),
                            foot+V.up*(.56f+k*.62f)+q*V.right*3,.13f,.23f,Finish(Ground.Timber,k==1?0xf6c484:0xcd8542));
                    }
                }
            }));
            Put(Root,Cached("Ranch · wheat and paddock tracks",a=>{
                for(int k=-1;k<=1;k+=2) {
                    a.Box(At(0,.006f,19*k),At(69,.006f,2.72f),Finish(Ground.Dirt,0xd9b260));
                    a.Box(At(21*k,.009f,0),At(2.43f,.006f,65),Finish(Ground.Dirt,0xe4b75e));
                }
                for(int row=0;row<11;row++) for(int col=0;col<20;col++) {
                    var p=At(17+col*.81f+R(-.13f,.13f),.03f,-32+row*.92f);
                    if(Mathf.Abs(p.x-21)<1.5f || Mathf.Abs(p.x-26)<1.5f) continue;
                    var end=p+At(.12f,R(.32f,.66f),0);
                    a.Beam(p,end,.04f,.04f,0x8d9e31);
                    a.Tube(end,end+At(.081f,.21f,0),.084f,.02f,Gold,5);
                }
            }),default,false);
            Put(Root,Cached("Ranch · meadow",Meadow),default,false);
            Put(Root,Cached("Ranch · barn and obstacles", a =>
            {
                Barn(a, At(0,0,28));
                Silo(a, At(-11,0,28));
                foreach (var b in Data.Maps[0].Boxes)
                {
                    var foot = At(b.X,0,b.Z);
                    if (b.Art == 0) { Hay(a,b); Bundle(a,b); }
                    if (b.Art==15) {
                        a.Box(foot+V.up*b.H*.5f,At(b.W*2,b.H,b.D*2),0xc73839);
                        bool side=b.D>b.W;
                        int boards=side?14:6;
                        for(int k=0;k<boards;k++) {
                            float u=(k+.5f)/boards*2-1;
                            a.Box(foot+At(side?0:b.W*u,2.91f,side?b.D*u:0),
                                At(side?b.W*2+.04f:.51f,5.77f,side?.55f:b.D*2+.04f),Finish(Ground.Bark,k%2==0?0xd93936:0xe54937));
                        }
                    }
                    if (b.Art==17) {
                        V axis=b.W>b.D?V.right:V.forward;
                        float span=Mathf.Max(b.W,b.D);
                        for (int n=0;n<5;n++) {
                            V peg=foot+axis*(span*(n*.5f-1));
                            a.Box(peg+V.up*.72f,At(.31f,1.44f,.31f),0x713b26,.045f);
                            a.Box(peg+V.up*1.45f,At(.36f,.15f,.36f),Cream);
                        }
                        for(int n=0;n<3;n++) a.Beam(foot-axis*span+V.up*(n*.41f+.31f),
                            foot+axis*span+V.up*(n*.41f+.31f),.16f,.23f,0xe9a051,.025f);
                    }
                    if (b.Art == 1)
                    {
                        Crate(a,b);
                        a.Box(foot+V.up*b.H*.5f,At(b.W*2,b.H,b.D*2),Finish(Ground.Timber,0xac5c32),.09f);
                        for (int j=-1;j<=1;j+=2)
                        {
                            a.Box(foot+At(0,b.H*.5f,j*(b.D+.04f)),At(2*b.W,.21f,.14f),0xeb9943);
                            for(int k=-1;k<=1;k+=2) {
                                var p = foot+At(k*(b.W-.13f),b.H*.5f,j*b.D);
                                a.Box(p,At(.24f,b.H,.2f),Cream);
                                a.Beam(foot+At(k*b.W,0,j*(b.D+.13f)),foot+At(-k*b.W,b.H,j*(b.D+.13f)),.14f,.21f,0xffdb91);
                            }
                        }
                        a.Box(foot+V.up*(b.H-.1f),At(2*b.W+.2f,.24f,2*b.D+.2f),0x23617a);
                    }
                    if (b.Art == 2)
                    {
                        for(int j=-1;j<=1;j+=2)
                        {
                            V p = foot+V.forward*(j*b.D);
                            a.Box(p+V.up*.9f,At(.53f,1.8f,.53f),Ink,.06f);
                            for(int k=0;k<4;++k) a.Box(p+V.up*(.26f+k*.45f),At(.55f,.19f,.55f),Gold);
                            a.Round(p+V.up*1.9f,.24f,Lit(Mint));
                        }
                        for (int j=0;j<4;++j) a.Box(foot+V.up*(.31f+j*.4f),At(.09f,.07f,b.D*2),Lit(0x58ffff));
                    }
                }
                for(int k=0;k<6;++k) {
                    var p=At(-20+8*k,4,edge);
                    a.Tube(p-V.up*4,p,.09f,.07f,Brown);
                    if (k==5) continue;
                    for(int j=0;j<10;++j) {
                        var left = p+At(.8f*j,-Mathf.Sin(j*.31416f)*.87f,0);
                        var right = p+At(.8f*(j+1),-Mathf.Sin((j+1)*.31416f)*.87f,0);
                        a.Beam(left,right,.025f,.024f,Ink);
                        var bottom = (left+right)*.5f+V.down*.67f;
                        a.Tri(left,right,bottom,V.back,j%3==0?Red:j%3==1?Gold:0x0cb9d0);
                        a.Tri(left,right,bottom,V.forward,j%3==0?Red:j%3==1?Gold:0x0cb9d0);
                    }
                }
                for (int k=0;k<2;++k)
                {
                    V p = k==0 ? At(17,0,28) : At(-27,0,-8);
                    a.Tube(p,p+V.up*9,2.4f,1.2f,Cream,24);
                    for(int m=0;m<6;m++) {
                        float angle=m*60;
                        a.Box(p+Radius(angle,1.821f)+V.up*4.31f,At(.815f,1.26f,.17f),Finish(Ground.Pane,0x264764),.034f,-7,angle);
                        a.Box(p+Radius(angle,1.911f)+V.up*4.31f,At(.081f,1.29f,.064f),Cream,0,-7,angle);
                        a.Box(p+Radius(angle,1.911f)+V.up*4.31f,At(.83f,.081f,.064f),Cream,0,-7,angle);
                    }
                    a.Tube(p+V.up*5.79f,p+V.up*6.01f,1.83f,1.83f,Finish(Ground.Timber,Brown),24);
                    a.Tube(p+V.up*8.8f,p+V.up*11.2f,2,.1f,Red);
                }
            }));
            for(int k=0;k<2;++k)
            {
                var rotor = Put(Root, Cached("Ranch · windmill",a => {
                    for (int i=0; i<4; ++i)
                    {
                        var rot=Quaternion.Euler(0,0,i*90);
                        a.Beam(V.zero,rot*V.up*5,.18f,.2f,Brown);
                        a.Box(rot*At(.38f,3.1f,0),At(.78f,3.8f,.13f),Cream,0,0,0,90*i);
                        for(int k=0;k<5;k++) {
                            V rib=rot*At(.39f,1.46f+.68f*k,-.069f);
                            a.Box(rib,At(.81f,.062f,.15f),Finish(Ground.Timber,0xb1753c),0,0,0,90*i);
                        }
                        a.Box(rot*At(.38f,4.8f,.01f),At(.79f,.33f,.2f),Red,0,0,0,90*i);
                    }
                    a.Tube(V.back*.25f,V.forward*.25f,.634f,.634f,Metallic(0x854128),24);
                    a.Round(V.zero,.58f,Metallic(Gold),18);
                }),k==0 ? At(17,8,26) : At(-25,8,-8));
                float yRot=k==0?0:90;
                movers.Add(t=>rotor.localRotation=Quaternion.Euler(0,yRot,t*24));
            }
        }
        static void Barn(Art a,V p)
        {
            a.Box(p+V.up*.011f,At(12.8f,.02f,8),0xad6440);
            for(int i=-7;i<=7;i++) {
                a.Box(p+At(i*.78f,.019f,0),At(.75f,.021f,7.9f),Finish(Ground.Boardwalk,i%2==0?0xd18a57:0xc88152));
                if(i%3==0) a.Beam(p+At(-6,5.43f,i*.51f),p+At(6,5.43f,i*.51f),.25f,.3f,Brown);
            }
            for(int k=-1;k<=1;k+=2) {
                V lamp=p+At(0,4.66f,k*2.6f);
                a.Tube(lamp,lamp+V.up*.9f,.03f,.03f,Ink);
                a.Tube(lamp,lamp+V.up*.34f,.5f,.1f,0x256378);
                a.Round(lamp,.21f,Lit(Gold));
                a.Box(p+At(k*5.78f,1.89f,0),At(.07f,.42f,7.72f),Cream);
            }
            for(int i=0;i<2;++i)
            {
                int d = i==0?1:-1;
                a.Tri(p+At(-6.5f,5.7f,d*4),p+At(6.5f,5.7f,d*4),p+At(0,10,d*4),V.forward*d,0xeb413d);
                a.Box(p+At(d*3.45f,7.8f,0),At(8.5f,.44f,9),0x2c4559,.08f,0,0,-d*33);
                a.Box(p+At(d*3.45f,7.65f,-4.49f),At(8.55f,.38f,.25f),Cream,0,0,0,-d*33);
                a.Box(p+At(d*5,3,-4.12f),At(2.3f,2.3f,.4f),Cream);
                a.Box(p+At(d*5,3,-4.34f),At(1.94f,1.94f,.1f),0x245478);
                for(int k=0;k<2;++k) a.Box(p+At(d*5,3,-4.44f),At(.14f,2.1f,.1f),Cream,0,0,0,90*k);
                for(int k=-1;k<=1;k+=2) {
                    a.Box(p+At(d*3.18f,2.72f,k*4.1f),At(.25f,5.5f,.34f),Cream);
                    a.Box(p+At(0,5.52f,k*4.08f),At(12.7f,.48f,.32f),Cream);
                }
            }
            a.Box(p+At(0,5.5f,-4.37f),At(13,.37f,.42f),Cream);
            for(int j=-1;j<=1;j+=2) {
                var end=p+V.forward*(j*4.19f);
                a.Tube(end+V.up*7.47f,end+V.up*7.47f+V.forward*j*.09f,1.44f,1.37f,Cream,32);
                a.Tube(end+V.up*7.47f+V.forward*j*.09f,end+V.up*7.47f+V.forward*j*.108f,1.27f,1.27f,0x842732,32);
                a.Star(end+At(0,7.49f,.13f*j),1.17f,Metallic(Gold));
                for(int k=-1;k<=1;k+=2)
                    a.Beam(end+At(2.92f*k,5.7f,0),end+At(1.35f*k,6.95f,0),.15f,.19f,Cream);
            }
            for(int k=-4;k<=4;k++) for(int j=-1;j<=1;j+=2)
                a.Box(p+At(j*3.45f,8,k*1.007f),At(8.57f,.17f,.101f),Metallic(0x536776),0,0,0,-j*33);
        }
        static void Silo(Art a,V p)
        {
            a.Tube(p,p+V.up*10,1.84f,1.84f,Metallic(0xf5e6c9),28);
            for(int j=-1;j<=1;j+=2) a.Tube(p+At(j*.34f,.06f,-1.957f),p+At(j*.34f,10,-1.957f),.05f,.05f,Steel);
            for(int k=0;k<=20;k++) {
                var bar=p+At(0,.311f+.465f*k,-1.955f);
                a.Beam(bar-V.right*.36f,bar+V.right*.36f,.062f,.062f,Metallic(Steel));
                if(k%4==0) for(int j=-1;j<=1;j+=2)
                    a.Beam(bar+V.right*.34f*j,bar+V.right*.34f*j+V.forward*.22f,.071f,.071f,Steel);
            }
            for (int j=1;j<5;++j) a.Tube(p+V.up*(j*2),p+V.up*(j*2+.24f),1.87f,1.87f,Lacquer(Red),28);
            a.Ball(p+V.up*10,At(1.97f,1.4f,1.97f),Metallic(0x367088),28,14);
        }
        static void Hay(Art a,Obstacle b)
        {
            var p=At(b.X,b.H*.5f,b.Z);
            a.Box(p,At(b.W*2,b.H,b.D*2),Finish(Ground.Straw,0xf8bb2e),.22f);
            for(int j=-1;j<=1;j+=2) {
                a.Box(p+V.right*(j*b.W*.56f),At(.13f,b.H+.025f,b.D*2+.025f),0x9d542c,.04f);
                a.Box(p+V.forward*(j*b.D*.56f),At(b.W*2+.025f,b.H+.04f,.14f),0xbf6c26,.04f);
                for(int k=1;k<10;++k)
                {
                    float y=(k*.09f-.45f)*b.H;
                    a.Box(p+At(Mathf.Sin(k)*b.W*.34f,y,b.D*j),At(b.W*.53f,.055f,.015f),k%2==0?0xffe365:0xe99217,0,0,0,3*Mathf.Cos(k));
                    a.Box(p+At(b.W*j,y,Mathf.Cos(k)*b.D*.34f),At(.015f,.046f,b.D*.51f),k%2==0?0xffe365:0xe99217);
                }
            }
        }
    }
}
