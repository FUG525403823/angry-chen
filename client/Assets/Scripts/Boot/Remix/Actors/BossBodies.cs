using UnityEngine;
using static Ac.Remix.Art;
using V=UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class Flock
    {
        sealed partial class BossRig
        {
            static void FleeceRim(Art a,float x,float z,float y,float r,int color)
            {
                for(int i=0;i<14;i++) {
                    var v=Radius(i*360/14f,1);
                    a.Ball(At(v.x*x,y+(i%2)*.027f,v.z*z),At(r,r*1.1f,r),color,7,5);
                }
            }
            static void Band(Art a,V center,float r,float thickness,int color,int n=24)
            {
                for(int i=0;i<n;i++)
                    a.Beam(center+Radius(i*360f/n,r),center+Radius((i+1)*360f/n,r),
                        thickness,thickness,color);
            }
            void Torso(Art a)
            {
                switch(map) {
                    case 0: // broad, layered leather breastplate and a high saddle
                        a.Ball(V.zero,At(.73f,.58f,.91f),Cream,14,8);
                        FleeceRim(a,.59f,.71f,.09f,.23f,Cream);
                        a.Ball(At(0,-.13f,.33f),At(.78f,.54f,.55f),0x832b27,14,8);
                        for(int i=0;i<3;i++) {
                            a.Box(At(0,-.13f-i*.145f,.687f+i*.048f),At(1.33f-i*.18f,.235f,.33f),
                                i%2==0?Cherry:0xb32123,.088f,-12);
                        }
                        a.Box(At(0,-.43f,.946f),At(.29f,.25f,.109f),Gold,.044f);
                        a.Star(At(0,-.43f,1.012f),.102f,Coal);
                        a.Box(At(0,.53f,-.26f),At(1.25f,.23f,.93f),Brown,.096f);
                        for(int j=-1;j<=1;j+=2) {
                            a.Box(At(j*.61f,.23f,.05f),At(.52f,.53f,1.01f),Brown,.119f,0,0,-j*18);
                            a.Box(At(j*.67f,.27f,.09f),At(.48f,.43f,1),Cherry,.09f,0,0,-j*18);
                            a.Box(At(j*.73f,.32f,.09f),At(.35f,.47f,.19f),Gold,.052f,0,0,-j*18);
                            for(int k=-1;k<=1;k+=2)
                                a.Round(At(j*.88f,.24f,k*.26f+.08f),.054f,Gold,7);
                            a.Box(At(j*.49f,.28f,-.58f),At(.23f,.58f,.57f),Brass,.053f,24);
                        }
                        a.Round(At(0,.09f,-.99f),.218f,Cream);
                        break;
                    case 1: // upright ringmaster with a folded, scalloped cape
                        a.Ball(V.zero,At(.47f,.75f,.52f),Violet,13,9);
                        a.Ball(At(0,.02f,.204f),At(.396f,.61f,.37f),Cream);
                        a.Tube(At(0,-.61f,0),At(0,.19f,0),.69f,.39f,Pink,14);
                        for(int i=0;i<18;i++) {
                            var u=Radius(i*20,.83f);var v=Radius(i*20+20,.83f);
                            int c=i%2==0?Violet:Cherry;
                            var collar=At(0,.38f,0);
                            a.Quad(collar+u*.51f,collar+v*.51f,v+V.up*.11f,u+V.up*.11f,u+V.up,c);
                            a.Ball(u+V.up*.115f,At(.155f,.14f,.16f),i%2==0?Cream:Gold,7,5);
                            if(i>4 && i<14) {
                                V tail=V.down*(.59f+.21f*Mathf.Abs(u.z));
                                a.Quad(u+V.up*.11f,v+V.up*.11f,v*1.29f+tail,u*1.29f+tail,u,c);
                                a.Quad(v+V.up*.11f,u+V.up*.11f,u*1.29f+tail,v*1.29f+tail,-u,0x9e2649);
                                a.Beam(u*1.29f+tail,v*1.29f+tail,.052f,.049f,Gold);
                            }
                        }
                        a.Star(At(0,-.22f,.625f),.24f,Lit(Gold));
                        for(int j=-1;j<=1;j+=2) {
                            a.Ball(At(j*.18f,.025f,.63f),At(.19f,.107f,.058f),Pink,8,5,15*j);
                            a.Beam(At(.26f*j,.22f,-.23f),At(j*.62f,.47f,-.76f),.15f,.14f,Gold);
                        }
                        break;
                    case 2: // asymmetric basalt blocks around a molten interior
                        a.Ball(V.zero,At(.87f,.68f,.85f),Lit(Ember),10,6);
                        for(int i=0;i<9;i++) {
                            float angle=i*40;
                            a.Box(Radius(angle,.69f),At(.525f,.91f,.41f),i%2==0?Coal:0x503040,.069f,
                                7*(i%3-1),angle,i%2==0?7:-5);
                            a.Box(Radius(angle,.49f)+V.up*.41f,At(.45f,.38f,.46f),Coal,.05f,17,angle);
                        }
                        for(int j=-1;j<=1;j+=2) {
                            V foot=At(j*.36f,.31f,-.32f);
                            a.Tube(foot,foot+V.up*.49f,.42f,.26f,Coal,7);
                            a.Tube(foot+V.up*.44f,foot+V.up*.5f,.237f,.23f,Lit(Gold),9);
                            for(int k=0;k<3;k++) {
                                var p=At(j*(.29f+.17f*k),.16f,-.67f+k*.21f);
                                a.Tube(p,p+At(.26f*j,.95f-.2f*k,-.37f),.29f,.038f,0x211c32,5);
                            }
                        }
                        a.Tube(At(0,.34f,-.68f),At(.04f,1.36f,-.95f),.39f,.059f,Coal,6);
                        break;
                    case 3: // low cargo chassis, a loaded wire basket and overhanging belly
                        a.Ball(At(0,.05f,.12f),At(.85f,.61f,.76f),Cream,14,8);
                        FleeceRim(a,.62f,.56f,.21f,.25f,Cream);
                        a.Box(At(0,-.42f,-.025f),At(1.65f,.26f,1.9f),Blue,.084f);
                        a.Box(At(0,-.29f,.02f),At(1.68f,.13f,1.89f),Cherry,.054f);
                        a.Box(At(0,-.29f,.985f),At(.88f,.2f,.084f),Gold,.035f);
                        for(int j=-1;j<=1;j+=2) {
                            V u=At(.706f*j,-.22f,-.97f),v=At(.8f*j,.99f,-1.17f);
                            a.Beam(u,v,.069f,.066f,Alloy);
                            a.Beam(v,v+At(0,.24f,-.19f),.071f,.072f,Alloy);
                            for(int k=0;k<5;k++) {
                                var p=V.Lerp(u,v,k*.25f);
                                a.Beam(p,p+At(0,0,1.23f),.037f,.046f,k==4?Red:Alloy);
                                if(j==1) a.Beam(p,p+V.left*2*p.x,.046f,.046f,Alloy);
                            }
                            for(int i=1;i<6;i++) a.Beam(u+V.forward*i*.21f,v+V.forward*i*.21f,.031f,.034f,Alloy);
                        }
                        a.Tube(At(-.91f,1.23f,-1.36f),At(.91f,1.23f,-1.36f),.086f,.086f,Red);
                        for(int i=-3;i<=3;i++) a.Beam(At(.18f*i,-.24f,-.97f),At(.21f*i,.98f,-1.17f),.033f,.027f,Alloy);
                        break;
                    case 4:
                        a.Round(V.zero,.766f,0x242650,20);
                        a.Ball(V.up*.018f,At(.742f,.774f,.742f),0x5750b4,20,12);
                        for(int i=-2;i<=2;i++) {
                            float y=i*.224f, r=Mathf.Sqrt(.612f-y*y);
                            Band(a,V.up*y,r,.046f,i==0?Lit(Pink):Alloy);
                        }
                        for(int i=0;i<6;i++) a.Round(Radius(i*60,.49f)+V.up*.58f,.092f,Lit(Cyan),7);
                        break;
                    default:
                        a.Box(V.zero,At(.82f,1,.87f),Ink,.21f);
                        a.Box(At(0,.03f,-.41f),At(.64f,.93f,.39f),Alloy,.089f);
                        a.Tube(At(0,-.54f,0),At(0,.6f,0),.28f,.25f,Lit(Cyan),8);
                        for(int j=-1;j<=1;j+=2) {
                            for(int i=0;i<4;i++) {
                                V baseAt=At(j*.21f,i*.215f-.39f,-.29f);
                                a.Beam(baseAt,baseAt+At(j*.36f,.097f,.18f),.138f,.13f,Cream);
                                a.Beam(baseAt+At(j*.36f,.097f,.18f),baseAt+At(j*.095f,-.04f,.84f),.17f,.13f,Alloy);
                            }
                            a.Box(At(j*.52f,.047f,-.52f),At(.42f,.82f,.51f),Blue,.097f,33);
                            a.Tube(At(j*.51f,.03f,-.55f),At(j*.51f,-.17f,-.72f),.15f,.202f,Coal,10);
                            a.Tube(At(j*.51f,-.17f,-.72f),At(j*.51f,-.18f,-.73f),.17f,.18f,Lit(Cyan),10);
                        }
                        a.Box(At(0,-.28f,.53f),At(.47f,.28f,.113f),Blue,.036f);
                        a.Box(At(0,-.28f,.596f),At(.29f,.092f,.02f),Lit(Cyan));
                        break;
                }
            }

            void Leg(Art a,int side,bool front)
            {
                float h=LegHeight;
                if(map==3) {
                    a.Box(V.down*.13f,At(.177f,.37f,.22f),Steel,.033f);
                    return;
                }
                if(map==4) {
                    for(int i=0;i<36;i++) {
                        V Coil(float t) => Radius(t*40,.113f)+V.down*(t*.0134f);
                        a.Beam(Coil(i),Coil(i+1),.047f,.047f,i%9<3?Lit(Cyan):Alloy);
                    }
                    a.Tube(V.down*.442f,V.down*.55f,.195f,.224f,Violet,10);
                    a.Tube(V.down*.53f,V.down*.57f,.224f,.22f,Lit(Pink),10);
                    return;
                }
                bool bulky=map==2 || (map==0 && front);
                float r=bulky?.234f:map==0?.156f:map==1?.105f:.113f;
                int dark=map==2?0x291e35:Ink;
                int accent=map==0?Gold:map==1?Pink:map==2?Lit(Ember):Lit(Cyan);
                var knee=At(.043f*side,-h*.56f,front?.082f:-.076f);
                V end=V.down*(h-.094f);
                a.Tube(V.up*.14f,knee,r*1.19f,r,map==5?Alloy:map==2?Coal:map==1?Violet:Brown,8);
                a.Tube(knee,end,r*.9f,r*.81f,dark,8);
                a.Ball(knee,At(r*1.08f,r*.8f,r*1.1f),accent,9,5);
                if(map==5) a.Beam(At(.1f*side,0,0),end+V.right*side*.105f,.061f,.062f,Steel);
                a.Box(end+V.forward*.039f,At(2.17f*r,.188f,2.51f*r),dark,.047f);
                a.Box(end+At(0,.085f,.021f),At(2.25f*r,.067f,2.56f*r),accent,.022f);
                if(bulky) a.Box(end+At(0,-.026f,r*1.23f),At(.032f,.134f,.16f),Coal);
            }
            static void Caster(Art a)
            {
                a.Tube(V.left*.104f,V.right*.104f,.197f,.197f,Ink,12);
                for(int j=-1;j<=1;j+=2) {
                    a.Tube(V.right*(j*.1f),V.right*(j*.12f),.149f,.149f,Alloy);
                    for(int i=0;i<3;i++) a.Box(At(j*.124f,0,0),At(.016f,.26f,.054f),Cherry,0,(i+1)*60);
                    a.Tube(V.right*(j*.12f),V.right*(j*.14f),.061f,.056f,Gold);
                }
            }
        }
    }
}
