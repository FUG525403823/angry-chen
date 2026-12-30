using UnityEngine;
using static Ac.Remix.Art;
using V=UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class Flock
    {
        sealed partial class BossRig
        {
            void Mask(Art a)
            {
                Face(a,Breed.Boss,map==2?Woolly(0x674052):map==5?Alloy:Woolly(Cream));
                for(int j=-1;j<=1;j+=2) {
                    var temple=At(.338f*j,.291f,.04f);
                    switch(map) {
                        case 0:
                            // A forward spiral reads as a ram even in a head-on silhouette.
                            V Curl(float k) {
                                float theta=(-42+19*k)*Mathf.Deg2Rad,r=.54f-.0205f*k;
                                return At(j*(.79f-r*Mathf.Cos(theta)),.115f+r*Mathf.Sin(theta),-.016f+.021f*k);
                            }
                            a.Sweep(57,14,t=>Curl(t*19),t=>(.181f-.14f*t)*(1+.034f*Mathf.Cos(38*Mathf.PI*t)),
                                k=>C(Metallic(k%12<2?0xd9781b:k%3==0?0xffd665:Gold)));
                            a.Box(At(.35f*j,.27f,.2f),At(.24f,.32f,.35f),0xb02825,.058f,0,0,j*18);
                            break;
                        case 1:
                            for(int k=0;k<6;k++) {
                                float d=(k*26-52)*Mathf.Deg2Rad;
                                var p=At(j*.5f*Mathf.Cos(d),.17f+.54f*Mathf.Sin(d),.032f);
                                a.Round(p,.23f,Woolly(k%3==0?0xff4783:k%3==1?0x28c9c7:Gold),12);
                            }
                            a.Tube(temple,temple+At(.29f*j,.32f,0),.14f,.089f,Brass,8);
                            a.Tube(temple+At(.29f*j,.32f,0),temple+At(.48f*j,.22f,.17f),.097f,.014f,Gold,8);
                            a.Star(At(j*.4f,-.096f,.344f),.077f,Lit(Cyan));
                            a.Round(temple+At(.48f*j,.22f,.17f),.072f,Metallic(Gold));
                            a.Box(temple+At(.48f*j,.2f,.237f),At(.01f,.039f,.013f),Brown);
                            break;
                        case 2:
                            var bend=At(.88f*j,.54f,.09f);
                            a.Tube(temple,bend,.26f,.192f,Coal,6);
                            a.Tube(bend,bend+At(.02f*j,.093f,-.01f),.202f,.196f,Lit(Ember),6);
                            a.Tube(bend+V.up*.08f,At(j*1.02f,1.17f,-.25f),.209f,0,0x21182f,5);
                            a.Tube(At(.45f*j,.191f,.02f),At(1.09f*j,.03f,-.27f),.172f,0,Coal,5);
                            a.Box(At(j*.369f,-.17f,.26f),At(.179f,.41f,.32f),0x51314b,.042f,0,0,j*19);
                            for(int k=-1;k<=1;k++) a.Box(At(j*(.369f-.028f*k),-.17f+.086f*k,.421f),
                                At(.102f,.025f,.014f),Lit(k==0?Gold:Ember),.004f,0,0,j*29);
                            a.Tube(At(j*.19f,.3f,.17f),At(j*.32f,.7f,-.13f),.197f,.02f,Coal,5);
                            break;
                        case 3:
                            a.Tube(temple,At(.655f*j,.37f,.138f),.151f,.103f,Gold,9);
                            a.Tube(At(.655f*j,.37f,.138f),At(.78f*j,.22f,.13f),.103f,.027f,Brass,9);
                            a.Ball(At(j*.35f,-.172f,.29f),At(.136f,.127f,.089f),SkinTone(0xff9374));
                            for(int k=-1;k<=1;k++) a.Box(At(j*(.35f+k*.045f),-.17f,.376f),
                                At(.013f,.052f,.011f),0xd44234,.003f,0,0,-22);
                            break;
                        case 4:
                            a.Tube(temple,At(j*.68f,.46f,.01f),.16f,.12f,Violet);
                            a.Tube(At(j*.68f,.46f,.01f),At(j*.88f,.32f,.147f),.132f,.019f,Lit(Cyan));
                            a.Round(At(j*.53f,.09f,.216f),.16f,Metallic(Ink),16);
                            a.Tube(At(j*.53f,.09f,.271f),At(j*.53f,.09f,.32f),.18f,.173f,Lit(Cyan),24);
                            a.Star(At(j*.53f,.09f,.388f),.13f,Lit(Pink));
                            break;
                        case 5:
                            a.Box(At(.426f*j,.21f,.023f),At(.18f,.45f,.462f),Ink,.045f);
                            a.Beam(temple,At(.74f*j,.575f,-.14f),.145f,.151f,Alloy);
                            a.Beam(At(.74f*j,.575f,-.14f),At(j*.61f,.98f,-.49f),.107f,.1f,Cream);
                            a.Beam(At(.74f*j,.59f,-.091f),At(j*.69f,.77f,-.227f),.117f,.119f,Lit(Cyan));
                            a.Tube(At(.56f*j,.21f,.02f),At(.56f*j,.21f,.24f),.117f,.107f,Metallic(Steel),16);
                            a.Tube(At(.56f*j,.21f,.239f),At(.56f*j,.21f,.261f),.072f,.063f,Lit(Cyan),16);
                            break;
                    }
                }
                if(map==0) {
                    a.Ball(At(0,.406f,.036f),At(.509f,.285f,.456f),Cherry,24,12);
                    for(int k=-3;k<=3;k++) {
                        if(k==0) continue;
                        a.Round(At(k*.135f,.425f,.536f),.027f,Brass);
                    }
                    a.Box(At(0,.42f,.24f),At(.99f,.121f,.586f),Metallic(Gold),.05f);
                    a.Box(At(0,.565f,.04f),At(.155f,.334f,.7f),Brass,.061f);
                    a.Star(At(0,.494f,.548f),.172f,Lit(Gold));
                } else if(map==1) {
                    a.Round(At(0,-.125f,.521f),.134f,Lit(Red));
                    V u=At(0,.55f,.02f),v=At(-.237f,1.35f,-.04f);
                    a.Tube(u-V.up*.107f,u,.47f,.49f,Gold,14);
                    for(int k=0;k<6;k++) a.Tube(V.Lerp(u,v,k/6f),V.Lerp(u,v,(k+1)/6f),
                        .392f-.062f*k,.33f-.062f*k,k%2==0?Pink:Cream);
                    a.Round(v,.147f,Lit(Gold));
                } else if(map==2) {
                    a.Box(At(0,.374f,.272f),At(.779f,.193f,.31f),Coal,.029f);
                    a.Star(At(0,.405f,.458f),.173f,Lit(Ember),6);
                } else if(map==3) {
                    a.Box(At(0,.547f,.012f),At(.79f,.337f,.653f),Cherry,.077f,0,-9,5);
                    a.Box(At(0,.42f,.29f),At(.89f,.086f,.46f),Gold,.034f);
                    a.Box(At(0,.572f,.373f),At(.52f,.148f,.04f),Cream);
                    for(int k=0;k<9;k++)
                        a.Box(At(-.214f+.05f*k,.572f,.397f),At(k%3==0?.035f:.015f,.104f,.028f),Ink);
                } else if(map==4) {
                    a.Ball(At(0,.383f,.024f),At(.515f,.344f,.475f),Violet,12,8);
                    a.Box(At(0,.378f,.162f),At(.96f,.107f,.67f),Lit(Pink),.04f);
                    a.Star(At(0,.583f,.49f),.213f,Lit(Gold));
                } else {
                    a.Ball(At(0,.422f,-.06f),At(.513f,.298f,.464f),Blue,11,7);
                    a.Box(At(0,.053f,.48f),At(.791f,.178f,.127f),Ink,.026f);
                    a.Box(At(0,.053f,.548f),At(.68f,.058f,.024f),Lit(0xff254f));
                    a.Box(At(0,.463f,.35f),At(.187f,.388f,.161f),Cream,.03f,26);
                }
            }

            void Arm(Art a,int j)
            {
                int c=map==3?Cherry:Alloy;
                V elbow=At(j*.32f,-.35f,.19f), wrist=At(j*.33f,-.31f,.65f);
                a.Beam(V.zero,elbow,.197f,.204f,Steel,.027f);
                a.Round(elbow,.178f,Ink);
                a.Tube(elbow,wrist,.155f,.207f,c);
                a.Tube(wrist-V.forward*.06f,wrist,.219f,.22f,map==3?Gold:Lit(Cyan));
                if(map==3) {
                    a.Box(wrist+V.forward*.09f,At(.37f,.36f,.31f),Blue,.071f);
                    for(int k=-1;k<=1;k++)
                        a.Box(wrist+At(.1f*k,0,.255f),At(.082f,.26f,.132f),Alloy,.026f,16);
                    a.Box(wrist+At(-j*.173f,.073f,.202f),At(.119f,.14f,.185f),Alloy,.025f);
                } else {
                    a.Box(wrist,At(.29f,.23f,.33f),Steel,.049f);
                    for(int k=-1;k<=1;k+=2)
                        a.Tube(wrist+At(k*.114f,0,0),wrist+At(k*.128f,-.037f,.29f),.075f,.024f,Cream,6);
                }
            }
            void Pauldron(Art a,int j)
            {
                if(map==2) {
                    for(int i=0;i<3;i++) {
                        V p=At(-i*.084f*j,.232f-i*.233f,-.26f);
                        a.Box(p,At(.374f,.213f,.81f),Coal,.044f,0,0,-j*19);
                        a.Box(p+At(.16f*j,.008f,0),At(.063f,.043f,.69f),Lit(Ember));
                    }
                } else {
                    a.Box(At(0,0,-.31f),At(.486f,.474f,.881f),Blue,.066f);
                    a.Box(At(0,.169f,-.34f),At(.531f,.216f,.896f),Cream,.055f);
                    a.Tube(V.back*.11f,V.forward*.44f,.195f,.191f,Steel,12);
                    a.Tube(V.forward*.35f,V.forward*.49f,.219f,.208f,Ink,12);
                    a.Tube(V.forward*.486f,V.forward*.501f,.138f,.14f,Lit(Cyan));
                    a.Beam(At(j*.089f,.21f,-.68f),At(j*.38f,.75f,-1),.155f,.206f,Alloy);
                    a.Beam(At(j*.38f,.75f,-1),At(j*.447f,.91f,-1.073f),.146f,.155f,Lit(Mint));
                }
            }
            void Jet(Art a)
            {
                int color=map==2?Ember:Cyan;
                for(int k=0;k<6;k++) {
                    var p=Radius(k*60,.086f);
                    a.Tube(p,p*1.7f+V.up*(k%2==0?.37f:.21f),.088f,.006f,Lit(color),6);
                }
                a.Tube(V.zero,V.up*.427f,.11f,0,Lit(map==2?Gold:Cream),8);
            }
            static void Dust(Art a)
            {
                for(int k=0;k<10;k++)
                    a.Ball(At((k%2==0?-1:1)*(.33f+k*.061f),.038f*(k%4),-.17f*(k%5)),
                        At(.11f+k*.015f,.116f,.18f),k%2==0?0xddb478:0xfce294,6,4);
            }
            static void Drum(Art a)
            {
                var x=V.right;
                a.Tube(x*-.62f,x*.62f,.438f,.438f,Violet,16);
                for(int i=0;i<12;i++) {
                    var u=Quaternion.Euler(i*30,0,0)*V.up*.443f;
                    a.Beam(u-x*.61f,u+x*.61f,.075f,.063f,i%2==0?Gold:Pink);
                }
                for(int j=-1;j<=1;j+=2) {
                    a.Tube(x*j*.579f,x*j*.66f,.491f,.491f,Gold,14);
                    a.Tube(x*j*.66f,x*j*.689f,.392f,.392f,Cream,14);
                    for(int k=0;k<5;k++)
                        a.Round(x*j*.694f+Quaternion.Euler(k*72,0,0)*V.up*.275f,.072f,Pink,7);
                }
            }
            static void Bulbs(Art a)
            {
                for(int i=0;i<14;i++) a.Round(Radius(i*360/14f,.918f)+V.up*.115f,.051f,Lit(i%2==0?Mint:Pink),6);
            }
            static void Magma(Art a)
            {
                for(int i=0;i<9;i++) {
                    var q=Quaternion.Euler(0,40*i,0);
                    V a0=q*At(.018f,.36f,.913f),b=q*At(-.091f,.021f,.915f),c=q*At(.11f,-.114f,.916f);
                    a.Beam(a0,b,.048f,.047f,Lit(Ember)); a.Beam(b,c,.057f,.043f,Lit(Gold));
                    a.Beam(c,q*At(.018f,-.37f,.915f),.041f,.042f,Lit(Ember));
                }
            }
            static void Cargo(Art a)
            {
                for(int i=0;i<5;i++) {
                    V v=At((i-2)*.258f,.145f,-.104f+i%2*.27f);
                    if(i%2==0) {
                        a.Box(v,At(.252f,.714f,.297f),i==2?Mint:Gold,.034f,13,0,(i-2)*6);
                        a.Box(v+V.up*.083f,At(.267f,.171f,.306f),Cream,.01f,13,0,(i-2)*6);
                    } else {
                        a.Tube(v-V.up*.24f,v+V.up*.347f,.139f,.13f,0x279acf);
                        a.Tube(v+V.up*.338f,v+V.up*.427f,.096f,.085f,Red);
                    }
                }
            }
            static void Gyro(Art a)
            {
                Band(a,V.zero,.932f,.077f,Lit(Pink),32);
                for(int i=0;i<8;i++) {
                    V v=Radius(45*i,.95f);
                    a.Box(v,At(.191f,.146f,.093f),Steel,.033f,0,45*i);
                    a.Round(v+v*.047f,.074f,Lit(Cyan),7);
                }
            }
            static void StarPlates(Art a)
            {
                for(int i=0;i<6;i++) {
                    var q=Quaternion.Euler(0,i*60,0);
                    var p=q*At(0,-.241f,.731f);
                    a.Tube(p*.96f,p*1.07f,.209f,.21f,Ink,10);
                    for(int k=0;k<5;k++) {
                        var v=q*Quaternion.Euler(0,0,k*72)*V.up;
                        a.Tube(p*1.081f,p*1.081f+v*.268f,.091f,0,Lit(Gold),5);
                    }
                }
            }
            static void Orbit(Art a)
            {
                Band(a,V.zero,1.17f,.043f,Lit(Cyan),36);
                for(int i=0;i<3;i++) {
                    var v=Radius(i*120,1.17f);
                    a.Box(v,At(.329f,.099f,.142f),Cream,.027f,0,i*120);
                }
            }
            static void Halo(Art a)
            {
                Band(a,V.zero,.71f,.068f,Alloy);
                Band(a,V.up*.061f,.676f,.024f,Lit(Mint));
            }
        }
    }
}
