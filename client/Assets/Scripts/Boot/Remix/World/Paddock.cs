using UnityEngine;
using static Ac.Remix.Art;
using V=UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class Scenery
    {
        static void Tuft(Art a,V p,float scale,float angle,int count)
        {
            for(int k=0;k<count;k++) {
                var axis=Radius(angle+133*k,1);
                V x=V.Cross(axis,V.up)*scale*.034f;
                V o=p+axis*.043f*scale;
                V blade=o+(axis*(.117f+.044f*(k%3))+V.up*(k%2==0?.209f:.142f))*scale;
                int color=Finish(Ground.BladeGrass,k%3==0?0x62ad32:k%3==1?0x92c33e:0x418f35);
                a.Tri(o-x,o+x,blade,V.up+axis,color);
                a.Tri(o+x,o-x,blade,V.up-axis,color);
            }
        }
        void Meadow(Art a)
        {
            var prng=new System.Random(741);
            float Pick(float x,float y) => x+(float)prng.NextDouble()*(y-x);
            var map=Data.Maps[0];
            float edge=map.Limit;
            for(int i=0;i<2040;i++) {
                float x=Pick(-edge,edge),z=Pick(-edge,edge);
                if(Mathf.Abs(x)<2.64f || Mathf.Abs(x*.5f+z*.866f)<1.62f || Mathf.Abs(x*.5f-z*.866f)<1.62f ||
                    Mathf.Abs(Mathf.Abs(z)-19)<1.44f || Mathf.Abs(Mathf.Abs(x)-21)<1.33f ||
                    Mathf.Abs(x)<6.6f && z>23.76f && z<32.28f || !map.Free(x,z,.052f)) continue;
                V p=At(x,-.008f,z);
                Tuft(a,p,Pick(.49f,1.58f),Pick(0,360),5);
                if(i%14!=0) continue;
                V stem=p+At(.038f,Pick(.197f,.344f),.014f);
                int flower=Finish(Ground.BladeGrass,i%6==0?0xffa4a8:0xfffce1);
                a.Beam(p,stem,.019f,.021f,Finish(Ground.BladeGrass,0x25763b));
                for(int j=0;j<5;j++) {
                    V tip=Radius(72*j,.081f)+V.up*.017f;
                    var side=V.Cross(tip,V.up)*.49f;
                    a.Quad(stem,stem+tip*.54f-side,stem+tip,stem+tip*.54f+side,V.up,flower);
                    a.Quad(stem,stem+tip*.54f+side,stem+tip,stem+tip*.54f-side,V.down,flower);
                }
                a.Round(stem+V.up*.014f,.036f,Finish(Ground.BladeGrass,0xffaa20),5);
            }
            // Broken wagon ruts and the pebbles caught at the path edges.
            for(int j=-1;j<=1;j+=2) {
                for(int k=0;k<130;k++) {
                    float z=k*.53f-35.7f;
                    V start=At(j*(1.17f+.121f*Mathf.Sin(z*.384f)),.011f,z);
                    if(k%5!=0) a.Box(start,At(.121f,.004f,Pick(.17f,.51f)),0xe5ae63);
                    V p=At(j*Pick(2.25f,2.81f),.012f,z);
                    if(k%3==0) a.Ball(p,At(.096f,.061f,.12f)*Pick(.48f,1.3f),k%2==0?0xb68357:0xffdc96,5,3);
                    if(k%7==0) Tuft(a,p+V.right*j*.24f,1.13f,37*k,6);
                }
            }
        }

        static void Bundle(Art a,Obstacle b)
        {
            V p=At(b.X,b.H*.5f,b.Z);
            var roll=new System.Random(1127+Mathf.RoundToInt(b.X*103+b.Z*89));
            float Pick(float x,float y) => x+(float)roll.NextDouble()*(y-x);
            for(int d=0;d<4;d++) {
                V face=Radius(d*90,1),axis=Radius(d*90+90,1);
                float depth=d%2==0?b.D:b.W,w=d%2==0?b.W:b.D;
                var center=p+face*(depth+.009f);
                for(int k=0;k<40;k++) {
                    V start=center+axis*Pick(-w+.24f,w-.26f)+V.up*Pick(-b.H*.38f,b.H*.38f);
                    V end=start+face*Pick(.009f,.049f)+axis*Pick(-.28f,.27f)+V.up*Pick(-.046f,.045f);
                    a.Tri(start,start+V.up*Pick(.011f,.037f),end,face,k%4==0?0xcc7a1a:0xffde64);
                }
                for(int j=-1;j<=1;j+=2) {
                    V strap=center+axis*(j*w*.56f)+face*.014f;
                    var buckle=strap+V.up*(b.H*.167f);
                    a.Box(buckle,At(.179f,.226f,.044f),Metallic(0xa25d26),.014f,0,90*d);
                    a.Box(buckle+face*.025f,At(.103f,.142f,.015f),Brown,.006f,0,90*d);
                    a.Box(buckle+face*.037f,At(.13f,.034f,.018f),Metallic(0xffd779),0,0,90*d);
                    a.Box(strap,At(.018f,b.H-.39f,.021f),0xd79252,0,0,90*d);
                }
                for(int k=0;k<7;k++) {
                    V foot=center+axis*Pick(-w,w)+face*Pick(.063f,.33f);
                    foot.y=0;
                    Tuft(a,foot,Pick(.58f,1.33f),k*47,5);
                }
            }
        }

        static void Crate(Art a,Obstacle b)
        {
            V p=At(b.X,0,b.Z);
            for(int d=0;d<4;d++) {
                V face=Radius(d*90,1),axis=Radius(d*90+90,1);
                float depth=d%2==0?b.D:b.W,w=d%2==0?b.W:b.D;
                var center=p+face*(depth+.002f);
                int planks=Mathf.CeilToInt(b.H/.36f);
                for(int j=1;j<planks;j++) {
                    V v=center+V.up*(b.H*j/planks);
                    a.Beam(v-axis*(w-.096f),v+axis*(w-.096f),.022f,.018f,0x733628);
                }
                for(int j=-1;j<=1;j+=2) {
                    V x=center+axis*(j*(w-.16f));
                    if(d%2==1) a.Box(x+V.up*b.H*.5f,At(.24f,b.H,.19f),Cream,.016f,0,90*d);
                    for(int k=0;k<3;k++) {
                        V n=x+V.up*(.193f+k*(b.H-.386f)*.5f);
                        a.Tube(n+face*.079f,n+face*.14f,.061f,.053f,Metallic(Steel),6);
                    }
                }
                if(d%2==1) {
                    a.Box(center+V.up*(b.H*.5f),At(w*2,.196f,.091f),Finish(Ground.Timber,0xe58946),0,0,90*d);
                    for(int j=-1;j<=1;j+=2)
                        a.Beam(center+V.up*.17f+axis*j*(w-.24f)+face*.066f,center+V.up*(b.H-.14f)-axis*j*(w-.24f)+face*.066f,
                            .111f,.173f,Finish(Ground.Timber,0xffda8c),.018f);
                }
            }
        }
    }
}
