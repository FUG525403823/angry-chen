using UnityEngine;
using static Ac.Remix.Art;
using V=UnityEngine.Vector3;

namespace Ac.Remix
{
    internal static class WormArt
    {
        const int Coral=0xe64553, Peach=0xff875d, Butter=0xffd376;
        const int Violet=0x54236e, Plum=0x291834, Venom=0xbeff38, Cyan=0x55f6ff;
        static V Dial(float angle,float r,float z=0) =>
            Quaternion.AngleAxis(angle,V.forward)*(V.up*r)+V.forward*z;

        // A bevel around a plane normal to the spine. Unlike a flat decal the
        // seam is readable in profile and from either side of a curved body.
        static void Band(Art a,float z,float r,float width,int color,int sides=16)
        {
            for(int j=0;j<sides;j++) {
                var p=Dial(j*360f/sides,r,z);
                var q=Dial((j+1)*360f/sides,r,z);
                var d=V.forward*(width*.5f);
                a.Quad(p-d,q-d,q+d,p+d,(p+q-V.forward*(z*2)).normalized,color);
            }
        }
        public static void Segment(Art a,int id,int style,bool cut)
        {
            int light=Lit(id==12?0xffde55:id==13?Cyan:Venom);
            bool alt=(style&1)!=0, tail=style==2;
            int skin=id==12?(alt?0xfa7554:0xff9561):id==13?(alt?Steel:0x3b7295):alt?Violet:0x793889;
            int edge=id==12?0xba2648:id==13?Ink:Plum;
            skin=id==12?SkinTone(skin):id==13?Metallic(skin):Lacquer(skin);
            edge=id==13?Metallic(edge):Lacquer(edge);
            int sides=id==13?16:18;
            a.Ball(V.zero,At(.702f,.706f,.812f),skin,sides,8);
            a.Tube(V.back*.27f,V.back*.13f,.677f,.735f,edge,sides);
            a.Tube(V.back*.131f,V.forward*.043f,.731f,.74f,cut?light:edge,sides);
            Band(a,.063f,.738f,.056f,edge,sides);
            if(id==12) {
                for(int j=-1;j<=1;j+=2) {
                    a.Ball(At(j*.574f,.257f,.253f),At(.077f,.086f,.103f),Butter);
                    a.Ball(At(j*.456f,.415f,.34f),At(.067f,.062f,.078f),Cream);
                    a.Ball(At(j*.383f,-.435f,.26f),At(.253f,.154f,.23f),Coral);
                }
                a.Ball(At(0,.633f,.24f),At(.205f,.089f,.137f),alt?Peach:Butter);
                if(tail) {
                    a.Tube(At(0,0,-.4f),At(0,.29f,-.99f),.49f,.196f,Coral);
                    a.Round(At(0,.34f,-1.07f),.306f,Gold);
                }
            } else if(id==13) {
                for(int k=0;k<8;k++) {
                    float angle=k*45f+22.5f;
                    a.Box(Dial(angle,.662f,.286f),At(.457f,.129f,.334f),
                        Metallic(k%4==0?Gold:alt?0x8db8d2:0x567892),.037f,0,0,angle);
                    a.Box(Dial(angle,.733f,.26f),At(.111f,.028f,.086f),Ink,0,0,0,angle);
                }
                a.Tube(At(0,0,-.425f),At(0,0,-.32f),.605f,.69f,0x1b3550,10);
                if(tail) for(int j=-1;j<=1;j+=2) {
                    var p=At(j*.26f,0,-.44f);
                    a.Tube(p,p+V.back*.49f,.237f,.204f,Ink,9);
                    a.Tube(p+V.back*.49f,p+V.back*.58f,.156f,.091f,light,9);
                }
            } else {
                for(int k=-1;k<=1;k++) {
                    var p=Dial(k*51,.58f,.276f);
                    a.Tube(p,p+Dial(k*51,alt?.312f:.437f,-.34f),.135f,.013f,alt?0xc267fb:0xf178b1,7);
                }
                for(int j=-1;j<=1;j+=2) {
                    a.Ball(At(.587f*j,.036f,.261f),At(.12f,.168f,.165f),Plum);
                    a.Round(At(.657f*j,.044f,.265f),.10f,light);
                    a.Tube(At(.45f*j,-.29f,.211f),At(.86f*j,-.52f,-.01f),.174f,.041f,0x903cb5,6);
                }
                if(tail) a.Tube(V.back*.37f,At(0,.57f,-1.17f),.486f,.02f,0xd655bf);
            }
        }
        public static void Fracture(Art a)
        {
            for(int i=0;i<6;i++) {
                float k=i*60;
                a.Tube(Dial(k,.762f,-.211f),Dial(k+9,.788f,-.06f),.046f,.04f,Lit(0xff5c14),5);
                a.Tube(Dial(k+9,.788f,-.06f),Dial(k+2,.76f,.107f),.042f,.01f,Lit(Cream),5);
                a.Tube(Dial(k-4,.728f,-.05f),Dial(k-4,.96f,-.12f),.061f,0,Lit(Gold),4);
            }
        }

        public static void Mask(Art a,int id)
        {
            if(id==12) Comic(a);
            else if(id==13) Machine(a);
            else Maw(a);
        }
        static void Comic(Art a)
        {
            a.Ball(V.zero,At(.89f,.883f,.856f),SkinTone(Peach),26,14);
            a.Ball(At(0,-.19f,.456f),At(.73f,.562f,.502f),SkinTone(Butter),22,13);
            a.Ball(At(0,-.371f,.824f),At(.451f,.243f,.141f),0x6a2134,15,9);
            a.Ball(At(0,-.491f,.895f),At(.288f,.098f,.076f),Coral);
            a.Tube(At(0,.449f,0),At(0,.645f,0),.805f,.694f,Fabric(0xdc1833),28);
            a.Tube(At(0,.47f,0),At(0,.524f,0),.81f,.786f,Fabric(Cream),28);
            for(int j=-1;j<=1;j+=2) {
                a.Box(At(j*.122f,-.296f,.96f),At(.212f,.166f,.077f),Cream,.028f,0,0,j*5);
                a.Ball(At(j*.342f,.239f,.63f),At(.367f,.405f,.263f),Ink,13,9,j*14);
                a.Ball(At(j*.342f,.242f,.677f),At(.321f,.355f,.247f),Lit(0xfff6d9),14,9,j*14);
                a.Ball(At(j*.235f,.21f,.885f),At(.126f,.177f,.069f),Ink,12,8);
                a.Round(At(j*.219f-.035f,.273f,.947f),.043f,Lit(0xffffff));
                a.Box(At(j*.342f,.509f,.841f),At(.743f,.152f,.185f),0x522037,.043f,0,0,j*19);
                a.Ball(At(j*.561f,-.081f,.77f),At(.139f,.068f,.049f),Coral,9,6);
                a.Sweep(14,10,t=>At(j*(.218f+.23f*t*t),.637f+.418f*t,-.124f-.153f*t),t=>.084f-.033f*t,
                    k=>C(Lacquer(k==11?Gold:0x8c2736)));
                a.Round(At(.46f*j,1.098f,-.284f),.157f,Gold);
                a.Ball(At(j*.78f,-.231f,0),At(.26f,.216f,.34f),Coral);
            }
            a.Ball(At(0,-.053f,.979f),At(.286f,.217f,.219f),Lacquer(0xff5c18),20,12);
            a.Ball(At(-.069f,.029f,1.16f),At(.086f,.044f,.028f),Lit(0xffd590));
            a.Round(At(.653f,.518f,-.227f),.172f,Red);
            a.Tube(At(.647f,.52f,-.224f),At(1.266f,.64f,-.664f),.093f,.17f,Red,6);
            a.Tube(At(.667f,.52f,-.266f),At(.813f,.307f,-1.19f),.091f,.147f,0xd62e3c,6);
        }
        public static void Glove(Art a,int side)
        {
            a.Tube(V.zero,At(.218f*side,-.167f,.51f),.138f,.181f,Peach);
            a.Tube(At(.218f*side,-.167f,.35f),At(.218f*side,-.15f,.57f),.276f,.27f,Cream);
            var p=At(.207f*side,-.023f,.797f);
            a.Ball(p,At(.341f,.371f,.39f),0xc71f38,12,9);
            a.Ball(p+At(0,.084f,.077f),At(.344f,.317f,.354f),Lacquer(Red),18,12);
            a.Ball(p+At(-side*.23f,-.131f,.156f),At(.164f,.184f,.241f),0xe5223f);
            a.Ball(p+At(0,.289f,.287f),At(.133f,.056f,.061f),0xffaaa2);
            a.Star(p+V.forward*.443f,.147f,Lit(Cream));
        }
        static void Machine(Art a)
        {
            a.Tube(V.back*.51f,V.forward*.369f,.76f,.914f,Ink,12);
            a.Tube(V.back*.57f,V.back*.38f,.835f,.876f,0x2185b7,12);
            a.Tube(V.back*.276f,V.back*.165f,.868f,.89f,Lit(Cyan),12);
            a.Tube(V.forward*.317f,V.forward*.56f,.974f,.873f,Metallic(0x89adcb),24);
            for(int i=0;i<12;i++) {
                float angle=i*30;
                a.Tube(Dial(angle,.82f,.548f),Dial(angle,.82f,.598f),.044f,.038f,Steel,6);
                a.Tube(Dial(angle,.82f,.595f),Dial(angle,.82f,.602f),.019f,.016f,Lit(Cyan),8);
            }
            a.Tube(V.forward*.569f,V.forward*.62f,.782f,.739f,Ink,12);
            for(int j=-1;j<=1;j+=2) {
                a.Box(At(j*.336f,.423f,.644f),At(.597f,.144f,.074f),Lit(Cyan),.027f,0,0,21*j);
                a.Box(At(j*.356f,.576f,.624f),At(.714f,.157f,.23f),0x146595,.047f,0,0,24*j);
                a.Tube(At(j*.78f,0,0),At(j*1.035f,0,0),.466f,.447f,0xfbb91d,9);
                a.Tube(At(j*1.04f,0,0),At(j*1.078f,0,0),.296f,.27f,Ink,9);
                a.Round(At(j*1.079f,0,0),.165f,Lit(Cyan));
                a.Box(At(j*.59f,-.463f,.346f),At(.271f,.379f,.734f),0x204564,.043f,0,-9*j,19*j);
                a.Box(At(j*.59f,-.463f,.739f),At(.173f,.192f,.028f),Lit(Gold),.01f);
                a.Tube(At(.49f*j,.6f,-.24f),At(.826f*j,1.16f,-.59f),.147f,.024f,0x258cc3,6);
            }
            a.Box(At(0,.791f,0),At(.495f,.246f,1.131f),Gold,.062f);
            a.Tube(At(0,-.13f,.558f),At(0,-.13f,.747f),.566f,.573f,0xeb8219,12);
        }
        public static void Drill(Art a)
        {
            a.Tube(V.zero,V.forward*1.16f,.511f,.012f,Metallic(0xb7dfec),28);
            for(int k=0;k<2;k++) {
                a.Sweep(56,10,t=>Dial(k*180+t*598,.516f-t*.504f,t*1.127f),
                    t=>.07f-t*.0552f,i=>C(Metallic(k==0?Steel:0xffaa19)));
            }
        }
        static void Maw(Art a)
        {
            a.Ball(V.zero,At(1,.936f,.873f),Lacquer(Violet),28,15);
            a.Tube(V.forward*.299f,V.forward*.636f,.928f,.819f,Lacquer(0xb43d81),32);
            a.Tube(V.forward*.617f,V.forward*.684f,.745f,.695f,Lacquer(Plum),32);
            for(int k=0;k<8;k++) {
                V p=Dial(k*45+22.5f,.774f,-.157f);
                a.Tube(p,p*1.57f+V.back*.535f,.247f,.029f,0xc357ba,8);
                a.Round(p*1.515f+V.back*.471f,.071f,Lit(Venom),6);
            }
            for(int k=-1;k<=1;k++) {
                V p=Dial(k*35,.833f,.517f);
                a.Ball(p,At(.229f,.202f,.158f),Plum,10,7,k*35);
                a.Ball(p+V.forward*.076f,At(.19f,.151f,.146f),Lit(Venom),10,7,k*35);
                a.Ball(p+V.forward*.212f,At(.039f,.121f,.04f),Ink,9,6,k*35);
            }
            for(int i=0;i<18;i++) {
                a.Sweep(8,9,t=>Dial(i*20+8*t,.656f-.205f*t*t,.689f+.182f*t),t=>.104f-.099f*t,
                    k=>C(k<2?0xe98a77:Cream));
                a.Tube(Dial(i*20,.346f,.711f),Dial(i*20-15,.231f,.821f),.049f,.003f,0xff6a71,6);
            }
            a.Round(V.forward*.751f,.148f,Lit(Venom));
        }
        public static void Pincer(Art a,int j)
        {
            var bend=At(.313f*j,-.409f,.473f);
            a.Tube(V.zero,bend,.18f,.227f,0xc051a4,8);
            a.Sweep(18,12,t=>bend+At(-.572f*j*t*t,.305f*t,.58f*(1-(1-t)*(1-t))),t=>.227f-.21f*t*t,
                k=>C(k>=10?0xf5ffc4:Lacquer(0xf48fbe)));
            a.Round(At(.227f*j,-.29f,.528f),.102f,Lit(Venom));
        }
    }
}
