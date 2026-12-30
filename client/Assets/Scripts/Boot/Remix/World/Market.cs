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
                    if(id%5==2) {
                        item+=V.right*(.143f*j);
                        a.Tube(item-V.up*.263f,item+V.up*.175f,.216f,.201f,Lacquer(Package(id+1)),8);
                        a.Tube(item-V.up*.145f,item+V.up*.088f,.219f,.213f,Package(id),8);
                        a.Tube(item+V.up*.176f,item+V.up*.252f,.124f,.101f,Cream,8);
                    } else {
                        a.Box(item,At(.774f,.49f,.466f),Package(id));
                        a.Box(item+At(.394f*j,.036f,0),At(.019f,.124f,.328f),Cream);
                        a.Box(item+At(.395f*j,-.092f,.046f),At(.015f,.032f,.201f),Package(id+3));
                    }
                    if(i%3==1)
                        a.Box(layer+At(j*(b.W+.021f),-.016f,i*.535f-4.53f),At(.037f,.127f,.316f),Cream);
                }
            }
            for(int i=-1;i<=1;i+=2) a.Tube(foot+At(0,3,i*1.04f),foot+At(0,5.25f,i*1.04f),.033f,.033f,Ink,6);
            int stripe=index%3==0?0x0093b2:index%3==1?0xe85828:0xae3264;
            V header=foot+V.up*5.54f;
            a.Box(header,At(.34f,1.309f,4.22f),Lacquer(stripe),.069f);
            a.Box(header,At(.369f,1.11f,3.995f),Aisle,.043f);
            for(int s=-1;s<=1;s+=2) {
                float turn=-90*s;
                V origin=header+V.right*s*.205f;
                Digit(a,(index+1)/10,origin-V.forward*s*.287f,.39f,turn,Cream);
                Digit(a,(index+1)%10,origin+V.forward*s*.287f,.39f,turn,Cream);
                for(int k=-1;k<=1;k+=2) for(int n=0;n<3;n++)
                    a.Box(origin+V.forward*(k*(1.04f+n*.32f)),At(.051f,.771f,.135f),Lit(n==2?Gold:stripe),0,-17*k,0);
            }
        }
        void Market()
        {
            Atmosphere(0x09162d,0x28316b,0xbfffea,0x9aafc7,0xbafff9,.99f,1,53,137);
            var map=Data.Maps[3];int edge=(int)map.Limit;
            Put(Root,Cached("After hours",a=>{
                a.Box(V.down*.181f,At(edge*2+3,.34f,edge*2+3),Aisle);
                for(int i=-edge/2;i<edge/2;i++) for(int j=-edge/2;j<edge/2;j++)
                    a.Box(At(i*2+1,-.077f,j*2+1),At(1.977f,.15f,1.977f),
                        Finish(Ground.Tile,(i+j)%2==0 ? 0x91aecb:0xb7cfdc));
                for(int j=-1;j<=1;j+=2) {
                    a.Box(At(Data.CartLane*j,.003f,0),At(2.68f,.01f,edge*2),0x3c587d);
                    for(int m=-1;m<=1;m+=2)
                        a.Box(At(Data.CartLane*j+m*1.293f,.013f,0),At(.12f,.01f,edge*2),Lit(Gold));
                    for(int i=0;i<edge/2;i++){
                        V p=At(Data.CartLane*j,.02f,2-edge+i*4);
                        for(int k=-1;k<=1;k+=2) a.Beam(p+V.right*k*.85f,p+V.forward*j*.8f,.16f,.025f,Lit(Cream));
                    }
                }
                foreach(var zone in map.Fields) {
                    V p=At(zone.X,.019f,zone.Z);
                    a.Box(p,At(2*zone.W,.019f,2*zone.D),Finish(Ground.Frost,0x52cefb));
                    for(int k=0;k<3;k++) a.Box(p+V.up*.021f,At(.15f,.014f,4.73f),Lit(Cream),0,0,k*60);
                    for(int k=-1;k<=1;k+=2) a.Box(p+V.right*(zone.W*k),At(.087f,.043f,2*zone.D),Lit(Mint));
                }
                for(int j=-1;j<=1;j+=2) {
                    // Two loading bays at the far end with ground markings.
                    var door=At(j*21,3,edge-.14f);
                    a.Box(door,At(10,6,.23f),Steel);
                    for(int k=0;k<11;k++) a.Box(door+V.up*(k*.49f-2.46f),At(9.8f,.113f,.27f),Aisle);
                    for(int k=0;k<18;k++)
                        a.Box(At(j*21+k*.61f-5,.026f,42),At(.24f,.014f,2.21f),Ink,0,0,34);
                }
                a.Box(At(-30,.011f,-25),At(21,.014f,22),0x499d83);
                for(int i=0;i<8;++i)
                    a.Box(At(-30+(i-3.5f)*2.7f,5.46f,-20),At(2.7f,.47f,17),i%2==0?Cream:0x15966a);
                for(int j=0;j<5;j++) {
                    V p=At(32,6.2f,-1+j*3);
                    a.Box(p,At(18,.42f,.65f),Steel);
                    a.Box(p-V.up*.23f,At(17,.1f,.42f),Lit(AquaColor));
                }
                for(int k=0;k<4;k++) {
                    var rot=Quaternion.Euler(0,k*90,0);
                    for(int j=0;j<edge/2;j++) {
                        V wall=rot*At(2-edge+j*4,3.15f,edge+.48f);
                        a.Box(wall,At(3.97f,6.32f,.56f),Aisle,0,0,k*90);
                        a.Box(wall+rot*V.back*.34f,At(3.59f,5,.14f),Finish(Ground.Pane,j%3==0?0x2c3664:0x122347),0,0,k*90);
                        a.Box(wall+V.up*3,At(4,.444f,1),Lit(k%2==0?Pink:AquaColor),0,0,k*90);
                        a.Box(wall-V.up*2.46f,At(4,.271f,1),Lit(Gold),0,0,k*90);
                        for(int m=0;m<4;m++)
                            a.Box(wall+rot*At(-1+m*.6f,.2f,-.497f),At(.28f,4.37f,.04f),0x334478,0,0,k*90);
                    }
                }
                for(int k=0;k<4;k++) {
                    var rot=Quaternion.Euler(0,k*90,0);
                    for(int i=-2;i<=2;i++) {
                        if(k==0 && Mathf.Abs(i)==1) continue;
                        var p=rot*At(i*18,4.26f,edge-.111f);
                        int color=(k+i+4)%3==0?0x078b9f:(k+i)%2==0?0xbd3869:0x704b9c;
                        a.Box(p,At(8.23f,2.63f,.174f),Lacquer(color),.065f,0,k*90);
                        a.Box(p-rot*V.forward*.091f,At(7.95f,2.36f,.041f),Aisle,0,0,k*90);
                        Digit(a,k+1,p+rot*At(-.64f,0,-.168f),.807f,k*90,Cream);
                        Digit(a,i+3,p+rot*At(.64f,0,-.168f),.807f,k*90,Cream);
                        for(int j=-1;j<=1;j+=2) for(int side=-1;side<=1;side+=2) {
                            V tip=p+rot*At(j*3.46f,0,-.147f);
                            a.Beam(tip,tip+rot*At(-j*.691f,.617f*side,0),.126f,.103f,Lit(Gold));
                        }
                    }
                }
                for(int i=-9;i<=9;i++) {
                    a.Box(At(i*5,8,0),At(.31f,.322f,edge*2+1),Aisle);
                    a.Box(At(0,8.2f,i*5),At(edge*2+1,.216f,.26f),Aisle);
                    for(int j=-6;j<=6;j++)
                        a.Box(At(i*5,7.72f,j*7),At(.38f,.129f,4.6f),Lit(Cream));
                }
                int index=0;
                foreach(var b in Data.Maps[3].Boxes)
                {
                    if(b.Art==8) { Shelf(a,b,index++); continue; }
                    V p=At(b.X,0,b.Z);
                    if(b.Art==20) {
                        a.Box(p+V.up*.58f,At(2*b.W,1.16f,b.D*2),Cherry,.15f);
                        a.Box(p+V.up*1.16f,At(2*b.W+.06f,.14f,b.D*2+.05f),Steel);
                        a.Box(p+V.up*1.24f,At(2*b.W-.49f,.06f,b.D*2-.24f),Ink);
                        for(int j=-5;j<=5;j++) a.Box(p+At(0,1.28f,j*.56f),At(b.W*1.62f,.032f,.054f),Aisle);
                        var screen=p+At(-.46f,1.57f,1.68f);
                        a.Box(screen,At(1.22f,.7f,.46f),Aisle,.05f);
                        a.Box(screen+V.back*.24f,At(1,.46f,.048f),Finish(Ground.Pane,0x0e3046));
                        Digit(a,2,screen+At(-.211f,0,-.277f),.139f,0,Mint);
                        Digit(a,8,screen+At(.018f,0,-.277f),.139f,0,Mint);
                        Digit(a,6,screen+At(.249f,0,-.277f),.139f,0,Mint);
                        for(int k=0;k<4;k++)
                            a.Box(screen+At(k*.164f-.24f,-.373f,-.344f),At(.138f,.05f,.183f),k==3?Red:Cream,.012f);
                        a.Box(p+V.up*5.7f,At(3.11f,.94f,.19f),Aisle,.08f);
                        a.Star(p+At(0,5.7f,-.14f),.4f,Lit(Gold));
                    } else if(b.Art==21) {
                        for(int level=0;level<3;level++) {
                            var v=p+V.up*((level+.5f)*b.H/3);
                            a.Box(v,At(2*b.W,b.H/3-.04f,2*b.D),level%2==0?0xb57945:0xe89a58,.08f);
                            a.Box(v,At(b.W*.23f,b.H/3,2*b.D+.043f),Cream);
                            for(int j=-1;j<=1;j+=2)
                                a.Box(v+V.right*(b.W*.69f*j),At(.14f,b.H/3+.01f,2*b.D+.034f),Steel);
                        }
                    } else if(b.Art==9) {
                        a.Box(p+V.up*.7f,At(2*b.W,1.37f,b.D*2),0x006c8d,.16f);
                        a.Box(p+V.up*1.37f,At(2*b.W+.12f,.19f,b.D*2+.14f),Lit(Mint));
                        for(int k=0;k<6;++k)
                            a.Box(p+At((k-2.5f)*b.W/3f,1.49f,0),At(b.W*.29f,.138f,b.D*1.81f),Finish(Ground.Pane,0x295481),.044f);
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
                movers.Add(t=>cart.localPosition=At(lane*Data.CartLane,0,lane*(((t*Data.Hz+(lane>0?Data.CartOffsetTicks:0))%Data.CartPeriod)*Data.CartSpeed-(edge+Data.Offstage))));
            }
        }
    }
}
