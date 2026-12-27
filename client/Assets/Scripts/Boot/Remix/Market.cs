using UnityEngine;
using static Ac.Remix.Art;
using V = UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class Scenery
    {
        const int Tile=0xc0dfe9, Aisle=0x294970, Cherry=0xf12a56;
        static int Package(int seed)
        {
            switch(seed%7)
            {
                case 0:return Cherry; case 1:return Gold; case 2:return 0x73c24c;
                case 3:return 0x5444a6; case 4:return 0x058bd2; case 5:return Cream; default:return 0xff8135;
            }
        }
        static void ShoppingCart(Art a)
        {
            for(int j=-1;j<=1;j+=2)
            {
                for(int k=-1;k<=1;k+=2)
                {
                    V wheel=At(j*.61f,.24f,k*.772f);
                    a.Tube(wheel,wheel+V.right*j*.18f,.218f,.218f,Ink);
                    a.Tube(wheel,wheel+V.right*j*.19f,.112f,.112f,Gold);
                    a.Beam(wheel,At(.75f*j,1.43f,k),.062f,.073f,Cream);
                }
                a.Beam(At(.69f*j,.43f,-.91f),At(j*.77f,1.62f,-1.18f),.097f,.097f,Cream);
                for(int i=0;i<6;i++) {
                    float y=.72f+i*.137f;
                    int color=i==5?Cherry:Tile;
                    a.Beam(At(.73f*j,y,-1),At(.73f*j,y,1),.064f,.065f,color);
                    a.Beam(At(-.73f,y,j),At(.73f,y,j),.064f,.065f,color);
                }
            }
            a.Box(At(0,1.65f,-1.18f),At(1.86f,.182f,.18f),Cherry,.04f);
            a.Box(At(0,.67f,0),At(1.49f,.146f,2.03f),Aisle,.05f);
            a.Box(At(-.23f,1.212f,-.43f),At(.82f,1.16f,.76f),0xffab2c,.061f,11,12,-8);
            a.Tube(At(.363f,1,-.54f),At(.64f,1.87f,-.31f),.237f,.29f,Cherry,10);
            a.Round(At(.14f,1.108f,.353f),.58f,0x6fd436);
            a.Box(At(0,1.142f,1.048f),At(1,.355f,.058f),Lit(Gold));
        }
        static void Shelf(Art a,Obstacle b,int index)
        {
            V foot=At(b.X,0,b.Z);
            a.Box(foot+V.up*1.529f,At(.25f,3.05f,b.D*2),Aisle);
            for(int j=-1;j<=1;j+=2)
            {
                a.Box(foot+At(0,1.5f,j*b.D),At(2*b.W,3,.14f),Aisle);
                a.Box(foot+At(0,1.647f,j*(b.D+.079f)),At(b.W*1.81f,2.32f,.06f),index%2==0?Cherry:0x028cd3);
                a.Star(foot+At(0,1.76f,j*(b.D+.121f)),.89f,Lit(Gold));
                for(int i=-1;i<=1;i+=2)
                    a.Box(foot+At(i*.86f,.729f,j*(b.D+.136f)),At(.44f,.11f,.08f),Cream);
            }
            for(int tier=0;tier<5;++tier) {
                V layer=foot+V.up*(.228f+tier*.71f);
                a.Box(layer,At(b.W*2,.178f,b.D*2),Aisle);
                a.Box(layer,At(b.W*2+.027f,.076f,b.D*2+.021f),Lit(Gold));
                if(tier==4) continue;
                for(int j=-1;j<=1;j+=2) for(int i=0;i<18;++i) {
                    int id=index*16+i/3+tier;
                    V item=layer+At(j*.891f,.36f,i*.535f-4.53f);
                    if((index+2*i+tier)%17==0) continue;
                    a.Box(item,At(.774f,.49f,.466f),Package(id));
                    a.Box(item+At(.394f*j,.036f,0),At(.019f,.124f,.328f),Cream);
                }
            }
            for(int i=-1;i<=1;i+=2) a.Tube(foot+At(0,3,i*1.04f),foot+At(0,5.25f,i*1.04f),.033f,.033f,Ink,6);
            a.Box(foot+V.up*5.54f,At(.34f,1.133f,4.22f),Cherry,.059f);
            for(int k=0;k<5;k++) a.Box(foot+At(0,5.54f,(k-2)*.69f),At(.36f,.82f,.243f),Lit(Cream),0,23);
        }
        void Market()
        {
            Atmosphere(0x09162d,0x28316b,0xbfffea,0x9aafc7,0xbafff9,.99f,1,33,81);
            Put(Root,Cached("After hours",a=>{
                a.Box(V.down*.181f,At(51,.34f,51),Aisle);
                for(int i=-12;i<12;i++) for(int j=-12;j<12;j++)
                    a.Box(At(i*2+1,-.077f,j*2+1),At(1.977f,.15f,1.977f),
                        (i+j)%2==0 ? 0x99b5d2:0xc0d8de);
                for(int j=-1;j<=1;j+=2) {
                    a.Box(At(5*j,.003f,0),At(2.68f,.01f,48),0x3c587d);
                    for(int m=-1;m<=1;m+=2)
                        a.Box(At(5*j+m*1.293f,.013f,0),At(.12f,.01f,48),Lit(Gold));
                    for(int i=0;i<12;i++){
                        V p=At(5*j,.02f,-22+i*4);
                        for(int k=-1;k<=1;k+=2) a.Beam(p+V.right*k*.85f,p+V.forward*j*.8f,.16f,.025f,Lit(Cream));
                    }
                    for(int m=-1;m<=1;m+=2){
                        V p=At(j*13,.019f,m*10);
                        a.Box(p,At(10,.019f,6),0x52cefb);
                        for(int k=0;k<3;k++)
                            a.Box(p+V.up*.021f,At(.15f,.014f,4.73f),Lit(Cream),0,0,k*60);
                        for(int k=-1;k<=1;k+=2) a.Box(p+V.right*(5*k),At(.087f,.043f,6),Lit(Mint));
                    }
                }
                for(int k=0;k<4;k++) {
                    var rot=Quaternion.Euler(0,k*90,0);
                    for(int j=0;j<12;j++) {
                        V wall=rot*At(-22+j*4,3.15f,24.48f);
                        a.Box(wall,At(3.97f,6.32f,.56f),Aisle,0,0,k*90);
                        a.Box(wall+rot*V.back*.34f,At(3.59f,5,.14f),j%3==0?0x2c3664:0x122347,0,0,k*90);
                        a.Box(wall+V.up*3,At(4,.444f,1),Lit(k%2==0?Pink:AquaColor),0,0,k*90);
                        a.Box(wall-V.up*2.46f,At(4,.271f,1),Lit(Gold),0,0,k*90);
                        for(int m=0;m<4;m++)
                            a.Box(wall+rot*At(-1+m*.6f,.2f,-.497f),At(.28f,4.37f,.04f),0x334478,0,0,k*90);
                    }
                }
                for(int i=-5;i<=5;i++) {
                    a.Box(At(i*5,8,0),At(.31f,.322f,51),Aisle);
                    a.Box(At(0,8.2f,i*5),At(51,.216f,.26f),Aisle);
                    for(int j=-3;j<=3;j++)
                        a.Box(At(i*5,7.72f,j*7),At(.38f,.129f,4.6f),Lit(Cream));
                }
                int index=0;
                foreach(var b in Data.Maps[3].Boxes)
                {
                    if(b.Art==8) { Shelf(a,b,index++); continue; }
                    V p=At(b.X,0,b.Z);
                    if(b.Art==9) {
                        a.Box(p+V.up*.7f,At(2*b.W,1.37f,b.D*2),0x006c8d,.16f);
                        a.Box(p+V.up*1.37f,At(2*b.W+.12f,.19f,b.D*2+.14f),Lit(Mint));
                        for(int k=0;k<6;++k)
                            a.Box(p+At((k-2.5f)*b.W/3f,1.49f,0),At(b.W*.29f,.138f,b.D*1.81f),0x295481,.044f);
                    } else {
                        a.Box(p+V.up*.54f,At(2*b.W,1.08f,b.D*2),Cherry,.081f);
                        a.Box(p+V.up,At(2*b.W+.06f,.19f,b.D*2+.03f),Cream);
                        for(int j=0;j<3;++j) for(int l=0;l<4;++l)
                            a.Ball(p+At((j-1)*.757f,1.39f,(l-1.5f)*.646f),At(.38f,.42f,.33f),l%2==0?Gold:0x9ee93b);
                    }
                }
            }));
            for(int j=-1;j<=1;j+=2)
            {
                int lane=j;
                var cart=Put(Root,Cached("Shopping spree",ShoppingCart));
                cart.localRotation=Quaternion.Euler(0,j>0?0:180,0);
                movers.Add(t=>cart.localPosition=At(lane*5,0,lane*(((t*50+(lane>0?245:0))%455)*.223f-29)));
            }
        }
    }
}
