using UnityEngine;
using static Ac.Remix.Art;
using V = UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class Scenery
    {
        const int NeonPink=0xff2f95, NeonBlue=0x22e5ff;
        readonly Transform[] scoreDigits=new Transform[6];
        static readonly int[] segments={63,6,91,79,102,109,125,7,127,111};
        static readonly V[] digitParts={At(0,1,0),At(.56f,.5f,0),At(.56f,-.5f,0),
            At(0,-1,0),At(-.56f,-.5f,0),At(-.56f,.5f,0),V.zero};
        static void Digit(Art a,int digit,V center=default,float scale=1,float angle=0,int lamp=Gold)
        {
            int bits=segments[digit];
            var rotate=Quaternion.Euler(0,angle,0);
            for(int i=0;i<7;++i) {
                var p=center+rotate*digitParts[i]*scale;
                bool vertical=i!=0 && i!=3 && i!=6;
                a.Box(p,(vertical?At(.17f,.9f,.1f):At(1.1f,.17f,.1f))*scale,
                    (bits&(1<<i))==0?0x38244d:Lit(lamp),.047f*scale,0,angle);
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
            Atmosphere(0x210f57,0x4d26a7,0xff729b,0x8ca1c7,0xffc8ea,1.14f,1.45f,52,120);
            int edge=(int)Data.Maps[4].Limit;
            for(int i=0;i<10;i++) {
                int j=i;
                numbers[i]=Cached("Arcade digit "+j,a=>Digit(a,j));
            }
            for(int i=0;i<6;i++) scoreDigits[i]=Put(Root,numbers[0],At(4.25f-1.7f*i,6.8f,edge-.02f),false);
            Put(Root,Cached("Pinball • circuit",a=>{
                a.Box(V.down*.354f,At(edge*2+3,.7f,edge*2+3),Finish(Ground.Arcade,0x101538));
                for(int j=-edge;j<=edge;j+=3)
                {
                    a.Box(At(j,.002f,0),At(.028f,.009f,edge*2),Lit(0x554086));
                    a.Box(At(0,.002f,j),At(edge*2,.009f,.028f),Lit(0x554086));
                }
                for(int i=0;i<7;i++) a.Ring(At(0,.017f,2),3.6f+i*.34f,.149f,
                    Lit(i%3==0?NeonPink:0x903edf),36,true);
                for(int j=-1;j<=1;j+=2)
                {
                    int rail=j<0?NeonBlue:NeonPink;
                    a.Box(At(j*Data.BoostX,.014f,0),At(Data.BoostWidth*2,.013f,Data.BoostLength*2),0x483479);
                    for(int side=-1;side<=1;side+=2) {
                        a.Box(At(j*Data.BoostX+Data.BoostWidth*side,.026f,0),At(.094f,.014f,Data.BoostLength*2),Lit(rail));
                        for(int z=-20;z<=20;z+=4)
                            a.Beam(At(j*Data.BoostX+1.36f*side,.032f,z-j),At(j*Data.BoostX,.032f,z+j),.29f,.019f,Lit(rail));
                    }
                    // Traces link consecutive rebound targets along each outer lane.
                    V prev=At(j*8,.019f,-24);
                    foreach(V next in new[]{At(j*23,.019f,-12),At(j*22,.019f,11),At(j*15,.019f,22),At(j*7,.019f,28)}) {
                        a.Beam(prev,next,.11f,.018f,Lit(rail));
                        a.Ring(next,2.58f,.094f,Lit(Gold),28,true);
                        prev=next;
                    }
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
                    for(int i=0;i<edge;++i)
                    {
                        V p=rot*At(1-edge+2*i,0,edge+.35f);
                        a.Box(p+V.up*.81f,At(2,1.66f,.66f),0x482466,0,0,k*90);
                        a.Box(p+V.up*1.61f,At(2,.21f,.76f),Lit(k%2==0?NeonBlue:NeonPink),0,0,k*90);
                        a.Round(p-rot*V.forward*.38f+V.up*.8f,.143f,Lit(Gold));
                        float h=R(7,29);
                        V building=rot*At(-52+3*i,h/2,R(edge+8,edge+29));
                        a.Box(building,At(3.18f,h,3.14f),Finish(Ground.Pane,i%2==0?0x1e174a:0x31176b));
                        float heading=90*k;
                        for(int n=0;n<h-2;n+=2) {
                            V deck=building+V.up*(n+1-h/2);
                            for(int window=-1;window<=1;window++) {
                                if((n+3*i+window+k)%4==0) continue;
                                var pos=deck+rot*At(window*.869f,.798f,-1.607f);
                                int tint=(i*3+n+window)%7==0?0xa576a3:i%3==0?0x5a398b:0x2b438f;
                                a.Box(pos,At(.501f,.443f,.039f),Finish(Ground.Neon,tint),0,0,heading);
                            }
                        }
                        if(i%3==0) {
                            V top=building+V.up*(h*.5f);
                            a.Box(top,At(1.92f,1.49f,1.93f),0x2d2055);
                            a.Beam(top,top+V.up*3.21f,.132f,.122f,Blue);
                            a.Round(top+V.up*3.24f,.137f,Finish(Ground.Neon,NeonPink));
                        }
                        for(int n=0;n<h-2;n+=2) a.Box(building+V.up*(n+1-h/2),At(3.23f,.275f,3.19f),
                            Finish(Ground.Neon,i%3==0?0x7137a9:0x354aa1));
                    }
                }
                a.Box(At(0,6.6f,edge+1),At(17,5.48f,1.51f),0x1c132c,.35f);
                for(int j=-1;j<=1;j+=2)
                {
                    a.Box(At(0,6.67f+j*2.48f,edge+.03f),At(16.8f,.22f,.31f),Lit(NeonPink));
                    a.Box(At(8.2f*j,6.67f,edge+.03f),At(.24f,5.07f,.32f),Lit(NeonBlue));
                    a.Box(At(7*j,2.06f,edge+.69f),At(.88f,4.29f,.67f),0x3b235d);
                    a.Star(At(6.73f*j,6.82f,edge-.07f),.97f,Lit(NeonBlue));
                }
                foreach(var b in Data.Maps[4].Boxes) {
                    V p=At(b.X,0,b.Z);
                    if(b.Art==11)
                    {
                        int light=b.X<0?NeonBlue:NeonPink;
                        a.Tube(p,p+V.up*.3f,1.81f,1.68f,Metallic(0x592a78),24);
                        a.Tube(p+V.up*.149f,p+V.up*.22f,1.824f,1.799f,Finish(Ground.Neon,light),32);
                        a.Tube(p+V.up*1.151f,p+V.up*1.21f,1.84f,1.85f,Metallic(Violet),32);
                        a.Tube(p+V.up*.29f,p+V.up*1.24f,1.35f,1.35f,0x443961,14);
                        a.Tube(p+V.up*1.18f,p+V.up*1.55f,1.83f,1.68f,Finish(Ground.Neon,light),32);
                        a.Ball(p+V.up*1.51f,At(1.41f,.23f,1.41f),Lacquer(0xf2eafb),26,12);
                        a.Ring(p+V.up*.033f,2.09f,.11f,Lit(light),40,true);
                        a.Ring(p+V.up*1.697f,1.095f,.101f,Lit(light),36,true);
                        for(int k=0;k<8;k++) {
                            var screw=p+Radius(k*45,1.58f);
                            a.Tube(screw+V.up*1.51f,screw+V.up*1.599f,.089f,.074f,Steel,6);
                            a.Tube(screw+V.up*1.591f,screw+V.up*1.61f,.04f,.035f,Lit(Cream),8);
                        }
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
                    a.Beam(V.up*.58f,At(0,.58f,Data.PaddleLength),Data.PaddleRadius*2,.86f,NeonPink,.21f);
                    a.Beam(V.up*.91f,At(0,.91f,Data.PaddleLength),1.09f,.14f,Lit(Gold));
                    a.Tube(V.zero,V.up*1.17f,.86f,.81f,0x512274);
                    a.Tube(V.up*1.14f,V.up*1.3f,.57f,.57f,Lit(Mint));
                }),At(side*Data.PaddleX,0,Data.PaddleZ));
                movers.Add(t=>paddle.rotation=Quaternion.Euler(0,-side*(Data.PaddleAngle-Data.PaddleArc*Mathf.Sin(t*Data.Hz*Data.PaddleRate)),0));
            }
        }
    }
}
