using UnityEngine;
using static Ac.Remix.Art;
using V = UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class Scenery
    {
        const int NeonPink=0xff2f95, NeonBlue=0x22e5ff;
        readonly Transform[] scoreDigits=new Transform[6];
        static void Digit(Art a,int digit)
        {
            int bits=new[]{63,6,91,79,102,109,125,7,127,111}[digit];
            for(int i=0;i<7;++i) {
                var p=new[]{At(0,1,0),At(.56f,.5f,0),At(.56f,-.5f,0),At(0,-1,0),
                    At(-.56f,-.5f,0),At(-.56f,.5f,0),V.zero}[i];
                bool vertical=i!=0 && i!=3 && i!=6;
                a.Box(p,vertical?At(.17f,.9f,.1f):At(1.1f,.17f,.1f),(bits&(1<<i))==0?0x38244d:Lit(Gold),.047f);
            }
        }
        void DisplayScore(int score)
        {
            for (int i=0;i<6;++i) {
                int digit=score%10;score/=10;
                var filter=scoreDigits[i].GetComponent<MeshFilter>();
                if(filter.sharedMesh!=numbers[digit]) filter.sharedMesh=numbers[digit];
            }
        }
        readonly Mesh[] numbers = new Mesh[10];
        void Pinball()
        {
            Atmosphere(0x210f57,0x4d26a7,0xff729b,0x8ca1c7,0xffc8ea,1.14f,1.45f,39,84);
            for(int i=0;i<10;i++) {
                int j=i;
                numbers[i]=Cached("Arcade digit "+j,a=>Digit(a,j));
            }
            for(int i=0;i<6;i++) scoreDigits[i]=Put(Root,numbers[0],At(4.25f-1.7f*i,6.8f,23.98f),false);
            Put(Root,Cached("Pinball • circuit",a=>{
                a.Box(V.down*.354f,At(51,.7f,51),0x131b4c);
                for(int j=-24;j<=24;j+=3)
                {
                    a.Box(At(j,.002f,0),At(.028f,.009f,48),Lit(0x554086));
                    a.Box(At(0,.002f,j),At(48,.009f,.028f),Lit(0x554086));
                }
                for(int i=0;i<7;i++) a.Ring(At(0,.017f,2),3.6f+i*.34f,.149f,
                    Lit(i%3==0?NeonPink:0x903edf),36,true);
                for(int j=-1;j<=1;j+=2)
                {
                    a.Beam(At(j*18,.024f,18),At(j*4,.024f,5),.18f,.012f,Lit(NeonBlue));
                    a.Beam(At(j*18,.024f,-18),At(j*4,.024f,-6),.19f,.012f,Lit(NeonPink));
                    for(int k=-1;k<=1;k+=2)
                    {
                        a.Ring(At(j*15,.023f,k*14),3,.081f,Lit(Gold));
                        a.Ring(At(j*15,.023f,k*14),2.8f,.081f,Lit(NeonPink));
                    }
                    for(int i=0;i<9;++i)
                        a.Beam(At(j*7,.022f,i-11),At(j*6,.022f,i-12),.41f,.019f,Lit(i%2==0?Gold:NeonPink));
                }
                for(int k=0;k<4;k++)
                {
                    var rot=Quaternion.Euler(0,k*90,0);
                    for(int i=0;i<24;++i)
                    {
                        V p=rot*At(-23+2*i,0,24.35f);
                        a.Box(p+V.up*.81f,At(2,1.66f,.66f),0x482466,0,0,k*90);
                        a.Box(p+V.up*1.61f,At(2,.21f,.76f),Lit(k%2==0?NeonBlue:NeonPink),0,0,k*90);
                        a.Round(p-rot*V.forward*.38f+V.up*.8f,.143f,Lit(Gold));
                        float h=R(7,29);
                        V building=rot*At(-34+3*i,h/2,R(33,58));
                        a.Box(building,At(3.18f,h,3.14f),i%2==0?0x1e174a:0x31176b);
                        for(int n=0;n<h-2;n+=2) a.Box(building+V.up*(n+1-h/2),At(3.23f,.38f,3.17f),
                            Lit(i%3==0?0x7137a9:0x354aa1));
                    }
                }
                a.Box(At(0,6.6f,25),At(17,5.48f,1.51f),0x1c132c,.35f);
                for(int j=-1;j<=1;j+=2)
                {
                    a.Box(At(0,6.67f+j*2.48f,24.03f),At(16.8f,.22f,.31f),Lit(NeonPink));
                    a.Box(At(8.2f*j,6.67f,24.03f),At(.24f,5.07f,.32f),Lit(NeonBlue));
                    a.Box(At(7*j,2.06f,24.69f),At(.88f,4.29f,.67f),0x3b235d);
                    a.Star(At(6.73f*j,6.82f,23.93f),.97f,Lit(NeonBlue));
                }
                foreach(var b in Data.Maps[4].Boxes) {
                    V p=At(b.X,0,b.Z);
                    if(b.Art==11)
                    {
                        int light=b.X<0?NeonBlue:NeonPink;
                        a.Tube(p,p+V.up*.3f,1.81f,1.68f,0x592a78,16);
                        a.Tube(p+V.up*.29f,p+V.up*1.24f,1.35f,1.35f,0x443961,14);
                        a.Tube(p+V.up*1.18f,p+V.up*1.55f,1.83f,1.68f,Lit(light),16);
                        a.Ball(p+V.up*1.51f,At(1.41f,.23f,1.41f),0xf2eafb,14,6);
                        a.Ring(p+V.up*.033f,2.09f,.11f,Lit(light),26,true);
                        for(int i=0;i<16;i++)
                            a.Tube(p+Radius(i*22.5f,1.39f)+V.up*.34f,p+Radius(i*22.5f,1.39f)+V.up*1.25f,
                                 .071f,.071f,Lit(i%2==0?Gold:light),6);
                    }
                    else
                    {
                        a.Box(p+V.up*.86f,At(b.W*2,b.H,b.D*2),0x7434ad,.24f);
                        for(int i=0;i<8;i++)
                            a.Box(p+At(0,1,-3.22f+i*.91f),At(b.W*2+.07f,.73f,.32f),Lit(Gold),.053f,31);
                    }
                }
            }));
            for(int j=-1;j<=1;j+=2)
            {
                int side=j;
                Transform paddle=Put(Root,Cached("Flipper",a=>{
                    a.Beam(V.up*.58f,At(0,.58f,7.4f),1,.86f,NeonPink,.21f);
                    a.Beam(V.up*.91f,At(0,.91f,7.4f),1.09f,.14f,Lit(Gold));
                    a.Tube(V.zero,V.up*1.17f,.86f,.81f,0x512274);
                    a.Tube(V.up*1.14f,V.up*1.3f,.57f,.57f,Lit(Mint));
                }),At(side*12,0,-15));
                movers.Add(t=>paddle.rotation=Quaternion.Euler(0,-side*(72-31*Mathf.Sin(t*2.6f)),0));
            }
        }
    }
}
