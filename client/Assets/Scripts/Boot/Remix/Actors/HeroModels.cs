using UnityEngine;
using static Ac.Remix.Art;
using V=UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class Squad
    {
        static Mesh Portrait(int role) => Cached("Hero portrait "+role,a=>{
            bool heavy=role==1, duelist=role==2;
            int skin=SkinTone(heavy?0xd38c61:duelist?0xf3ab80:0xffc6a1);
            int hair=heavy?0x492b20:duelist?0x161d34:0x45306c;
            int iris=heavy?0x775033:duelist?0xe64538:0x38ccb9;
            float w=heavy?.337f:duelist?.287f:.269f;
            // Cheeks, jaw and brow have different proportions on each silhouette.
            a.Ball(At(0,.042f,.025f),At(w,heavy?.297f:.317f,.279f),skin,24,14);
            if(heavy) a.Box(At(0,-.093f,.091f),At(.58f,.292f,.363f),skin,.107f);
            else a.Ball(At(0,-.087f,.099f),At(w*.87f,.194f,.203f),skin,12,7);
            a.Ball(At(0,.137f,-.066f),At(w+.034f,.284f,.301f),hair,14,9);
            for(int j=-1;j<=1;j+=2) {
                float x=j*w*.46f;
                a.Ball(At(j*w,.012f,0),At(.06f,.094f,.055f),skin);
                a.Ball(At(x,.022f,.26f),At(.082f,duelist?.048f:.064f,.038f),Cream,10,6,j*8);
                a.Ball(At(x-j*.007f,.021f,.293f),At(.034f,duelist?.04f:.052f,.017f),Lacquer(iris),14,8);
                a.Round(At(x-j*.008f,.024f,.306f),.022f,Ink);
                a.Round(At(x-j*.015f,.042f,.324f),.011f,Lit(Cream));
                a.Round(At(x+.008f,.013f,.328f),.0045f,Lit(0xfffff2));
                a.Box(At(x,.088f,.278f),At(.156f,heavy?.041f:.027f,.032f),hair,.009f,0,j*19,j*(duelist?19:8));
                a.Ball(At(x*1.27f,-.054f,.241f),At(.058f,.022f,.02f),heavy?0xb76747:0xf3917c);
            }
            a.Ball(At(0,-.04f,.297f),At(heavy?.064f:.034f,.033f,.032f),0xd98263);
            a.Box(At(0,-.136f,.278f),At(.098f,.018f,.023f),0x883542,.008f);
            if(heavy) {
                a.Ball(At(0,-.174f,.093f),At(.313f,.163f,.207f),hair,12,8);
                a.Box(At(0,-.121f,.293f),At(.129f,.024f,.026f),Cream,.009f);
                for(int j=-1;j<=1;j+=2) {
                    a.Box(At(j*.096f,-.08f,.293f),At(.179f,.066f,.079f),hair,.024f,0,j*11,-j*11);
                    a.Box(At(j*.335f,.031f,-.031f),At(.112f,.243f,.233f),Gold,.04f);
                    a.Box(At(j*.392f,.031f,-.031f),At(.035f,.165f,.14f),Ink,.016f);
                }
                a.Ball(At(0,.241f,-.016f),At(.394f,.208f,.362f),Lacquer(0xe57922),24,14);
                a.Box(At(0,.181f,.121f),At(.767f,.081f,.597f),Metallic(Gold),.037f);
                for(int j=-1;j<=1;j+=2) for(int k=0;k<3;k++) {
                    float angle=j*(54+k*11);
                    a.Box(Radius(angle,.37f)+V.up*.275f,At(.029f,.073f,.032f),0x943e22,.007f,0,angle);
                }
                a.Box(At(0,.289f,.316f),At(.235f,.132f,.076f),Ink,.023f);
                a.Box(At(0,.286f,.359f),At(.165f,.079f,.022f),Lit(Cream),.007f);
            } else if(duelist) {
                a.Ball(At(0,.417f,-.172f),At(.187f,.184f,.186f),hair,13,9);
                a.Tube(At(0,.319f,-.16f),At(0,.361f,-.16f),.164f,.161f,Red,12);
                for(int k=-3;k<=3;k++) {
                    V Lock(float t) => At(.059f*k+(.021f*k+.12f)*t,.225f+(.215f-.016f*k*k)*t+
                        .079f*Mathf.Sin(Mathf.PI*t),.139f-.376f*t);
                    a.Sweep(14,9,Lock,t=>.113f-.105f*t*t,i=>C(hair));
                }
                a.Tube(At(0,.112f,0),At(0,.191f,0),.329f,.348f,Fabric(0xb42339),28);
                a.Box(At(0,.153f,.339f),At(.105f,.056f,.02f),Gold,.009f);
                a.Beam(At(.18f,.106f,.267f),At(.099f,-.086f,.295f),.013f,.012f,0xc34b3d);
                for(int j=-1;j<=1;j+=2) a.Tube(At(.232f*j,.18f,.068f),At(.24f*j,-.16f,.099f),.091f,.011f,hair,8);
                a.Beam(At(.185f,.135f,-.23f),At(.43f,.047f,-.64f),.087f,.034f,Red);
            } else {
                a.Ball(At(-.242f,.107f,-.387f),At(.159f,.216f,.19f),0x362052,12,8);
                a.Ball(At(-.211f,-.153f,-.458f),At(.134f,.312f,.121f),hair,12,8,-12);
                a.Tube(At(-.208f,-.029f,-.439f),At(-.208f,.014f,-.439f),.141f,.155f,Gold);
                for(int j=-1;j<=1;j+=2) {
                    a.Ball(At(.233f*j,.083f,.092f),At(.095f,.257f,.129f),hair,10,7,7*j);
                    a.Tube(At(.23f*j,.192f,.173f),At(.23f*j,-.204f,.19f),.081f,.018f,0x6b4c91,8);
                    a.Beam(At(.17f*j,.059f,.282f),At(.214f*j,.088f,.27f),.016f,.014f,Ink);
                }
                a.Ball(At(-.059f,.269f,0),At(.355f,.166f,.319f),0x583987,14,9,9);
                a.Beam(At(-.071f,.297f,.191f),At(.199f,.11f,.25f),.137f,.082f,hair,.026f);
                a.Star(At(-.177f,.263f,.295f),.079f,Lit(Mint));
                a.Box(At(-.119f,.026f,.304f),At(.218f,.133f,.039f),Ink,.03f);
                a.Box(At(-.119f,.025f,.33f),At(.172f,.084f,.023f),Lacquer(0x218384),.018f);
                a.Box(At(-.125f,.042f,.345f),At(.117f,.014f,.012f),Lit(Mint));
            }
        });
        static Mesh Kit(int role) => Cached("Field gear "+role,a=>{
            if(role==1) {
                a.Box(At(0,0,-.325f),At(.593f,.601f,.278f),Steel,.063f);
                for(int j=-2;j<=2;j++) {
                    a.Tube(At(j*.099f,-.21f,-.467f),At(j*.099f,.177f,-.467f),.042f,.042f,BrassColor);
                    a.Tube(At(j*.099f,.177f,-.467f),At(j*.099f,.247f,-.467f),.042f,0,Gold);
                }
            } else if(role==2) {
                a.Beam(At(-.42f,-.62f,-.284f),At(.32f,.415f,-.266f),.082f,.084f,Ink,.019f);
                V hilt=At(.297f,.383f,-.266f),pommel=At(.415f,.541f,-.266f);
                a.Beam(hilt,pommel,.066f,.066f,Fabric(0x842331),.013f);
                for(int k=0;k<4;k++)
                    a.Box(V.Lerp(hilt,pommel,k/3f),At(.072f,.014f,.072f),Metallic(Gold),.004f,0,0,-37);
                a.Box(hilt,At(.25f,.035f,.095f),BrassColor,.012f,0,0,-37);
                a.Beam(At(.256f,.108f,-.191f),At(-.399f,-.397f,-.307f),.177f,.04f,Red);
            } else {
                a.Box(At(0,-.025f,-.239f),At(.393f,.466f,.147f),0x39304d,.046f);
                for(int j=-1;j<=1;j+=2) a.Tube(At(j*.168f,-.219f,-.29f),At(j*.168f,.203f,-.29f),.06f,.06f,0x71529f);
                a.Box(At(0,.044f,-.321f),At(.174f,.051f,.021f),Lit(Mint),.009f);
            }
        });
        static readonly int BrassColor=Metallic(0xc48a35);
        static void Coat(Art a,int role,int dye)
        {
            bool heavy=role==1;
            dye=Fabric(dye);
            a.Box(V.zero,At(heavy?.64f:.515f,.579f,heavy?.482f:.408f),dye,.085f);
            if(heavy) {
                for(int j=-1;j<=1;j+=2) a.Box(At(j*.323f,.212f,0),At(.255f,.276f,.467f),Steel,.058f,0,0,-j*17);
                a.Box(At(0,.045f,.215f),At(.561f,.422f,.136f),Ink,.04f);
                for(int i=-3;i<=3;i++) a.Tube(At(i*.065f,-.012f,.294f),At(i*.065f,.172f,.294f),.029f,.028f,Gold);
            } else if(role==2) {
                for(int j=-1;j<=1;j+=2) a.Beam(At(j*.193f,.247f,.155f),At(-j*.161f,-.211f,.213f),.14f,.052f,Ink);
                a.Tube(At(0,.169f,0),At(0,.301f,0),.323f,.3f,0xac1c30);
                a.Box(At(0,-.184f,0),At(.591f,.099f,.451f),Gold,.026f);
                for(int j=-1;j<=1;j+=2) a.Box(At(j*.246f,-.284f,0),At(.092f,.331f,.425f),dye,.027f,0,0,15*j);
            } else {
                a.Box(At(0,.051f,.194f),At(.348f,.327f,.095f),0x353452,.03f);
                for(int j=-1;j<=1;j+=2) a.Beam(At(j*.193f,.16f,.214f),At(0,-.031f,.25f),.041f,.043f,Mint);
                a.Tube(At(0,.118f,0),At(0,.294f,0),.302f,.335f,Fabric(0x5c4788),24);
                a.Box(At(.153f,.2f,.259f),At(.122f,.101f,.072f),0x3d3969,.023f);
                a.Star(At(.153f,.2f,.301f),.061f,Lit(Mint));
            }
            a.Box(At(0,-.226f,0),At(heavy?.676f:.56f,.095f,.466f),Cloth,.014f);
            a.Box(At(0,-.226f,.238f),At(.161f,.091f,.032f),Gold,.016f);
        }
    }
}
