using UnityEngine;
using static Ac.Remix.Art;
using V=UnityEngine.Vector3;

namespace Ac.Remix
{
    // The six silhouettes read at squad distance even without the metal tint.
    internal static class Boar
    {
        public static readonly int[] Metal={0xd77337,0xaad9f8,0xffbc20,0xd8f4fb,0xb696f8,0x694474,0x90c7ff};
        public static readonly int[] Edge={0xffb275,0xf7fcff,0xfff295,0x8fdbe8,0xfbd3ff,0xc971fc,0xffecf3};
        public static readonly int[] Dark={0x793527,0x426687,0xb35019,0x24576f,0x522e88,0x341f45,0x513eb3};
        static readonly int[] Flesh={0xf28b77,0xffaaa0,0xf88d68,0xe38581,0xd98091,0xa45671,0xff7796};
        public static void Feet(Art a,int pair)
        {
            for(int j=-1;j<=1;j+=2) {
                var p=At(.316f*j,0,j*pair*.368f);
                a.Tube(p+V.up*.16f,p-V.up*.315f,.163f,.116f,0xcf6870,8);
                a.Tube(p-V.up*.18f,p-V.up*.29f,.143f,.148f,Gold,8);
                for(int k=-1;k<=1;k+=2) a.Box(p+At(k*.067f,-.357f,.04f),At(.124f,.178f,.248f),Ink,.037f,0,k*7);
            }
        }

        // Used by piglets and kings, with different brows and separate regalia.
        public static void Face(Art a,int n,bool king)
        {
            int skin=Flesh[n],metal=Metal[n],edge=Edge[n],dark=Dark[n];
            a.Ball(V.zero,At(.525f,.45f,.491f),skin,14,9);
            a.Ball(At(0,-.122f,.287f),At(.462f,.287f,.227f),0xffb290,12,7);
            a.Ball(At(0,-.193f,.416f),At(.233f,.12f,.109f),0x65213a);
            a.Ball(At(0,-.246f,.467f),At(.146f,.054f,.064f),0xff577c);
            for(int j=-1;j<=1;j+=2) {
                var ear=At(j*.46f,.295f,-.075f);
                a.Ball(ear,At(.14f,.292f,.108f),skin,9,6,-j*44);
                a.Ball(ear+At(0,.02f,.059f),At(.092f,.193f,.08f),0xbc475d,9,6,-j*44);
                a.Round(ear+At(j*.08f,.022f,.09f),.045f,edge);
                // Thick cheek strap and a recurved ivory tusk.
                a.Box(At(j*.437f,-.063f,.16f),At(.156f,.332f,.292f),dark,.058f,-13,0,j*13);
                a.Round(At(j*.459f,-.048f,.321f),.062f,edge);
                var root=At(j*.286f,-.252f,.37f);
                var bend=root+At(j*.122f,.074f,.143f);
                var end=bend+At(j*.052f,king?.214f:n==0?.23f:.146f,-.027f);
                a.Tube(root,bend,.087f,.057f,Cream,8);
                a.Tube(bend,end,.058f,.006f,king?edge:Cream,8);
                a.Ball(At(j*.225f,.074f,.383f),At(.151f,.151f,.099f),Ink,10,6);
                a.Ball(At(j*.215f,.068f,.404f),At(.129f,.122f,.096f),Lit(Cream),9,6);
                a.Ball(At(j*.185f,.048f,.49f),At(.069f,.083f,.025f),king?Lit(Red):Ink);
                a.Round(At(j*.175f-.019f,.076f,.515f),.019f,Lit(0xffffff),6);
                a.Box(At(j*.205f,.184f,.417f),At(.4f,.097f,.146f),Ink,.023f,0,0,j*(king?27:21));
            }
            // Raised disk and bevel around the muzzle, oval nostrils.
            a.Ball(At(0,-.097f,.503f),At(.288f,.191f,.16f),0xc64859,14,8);
            a.Ball(At(0,-.086f,.553f),At(.27f,.176f,.146f),0xff8992,14,8);
            for(int j=-1;j<=1;j+=2) {
                a.Ball(At(j*.103f,-.09f,.683f),At(.052f,.081f,.025f),0x681e3e,8,5,-j*12);
                a.Ball(At(j*.092f,-.071f,.695f),At(.031f,.05f,.02f),Ink,7,5);
            }
            if(n==2 || king) {
                for(int i=0;i<10;i++) {
                    V Link(int k) {float ang=k*Mathf.PI/5; return At(.12f*Mathf.Cos(ang),-.26f+.12f*Mathf.Sin(ang),.667f);}
                    a.Tube(Link(i),Link(i+1),.029f,.029f,i<6?Gold:Lit(0xffdc64),6);
                }
            }
            if(king) return;
            a.Ball(At(0,.292f,-.09f),At(.512f,.239f,.46f),dark,12,6);
            a.Ball(At(0,.33f,-.091f),At(.5f,.226f,.458f),metal,12,6);
            a.Box(At(0,.303f,.321f),At(.76f,.095f,.178f),edge,.041f);
            if(n==0 || n==3) {
                a.Box(At(0,.35f,.294f),At(.143f,.328f,.18f),dark,.04f,21);
                a.Round(At(0,.363f,.389f),.069f,edge);
                if(n==0) for(int i=-2;i<=2;i++)
                    a.Box(At(0,.566f,-.12f+i*.09f),At(.113f,.205f,.097f),0xf93b35,.02f,-i*9);
            }
            if(n==1) for(int j=-1;j<=1;j+=2) for(int i=0;i<3;i++) {
                var p=At(j*(.25f+i*.084f),.457f,-.01f);
                a.Tube(p,p+At(j*.097f,.24f-i*.025f,-.55f),.08f,.003f,edge,6);
            }
            if(n==2) a.Star(At(0,.435f,.4f),.146f,Lit(Cream));
            if(n==4) for(int j=-1;j<=1;j+=2) {
                a.Box(At(j*.213f,.127f,.496f),At(.315f,.143f,.082f),dark,.033f,0,0,j*9);
                a.Box(At(j*.213f,.122f,.54f),At(.24f,.048f,.028f),Lit(Mint),.01f,0,0,j*9);
            }
            if(n==5) a.Tube(At(0,.37f,.186f),At(0,.83f,.473f),.148f,.009f,edge);
        }

        public static void Torso(Art a,int n)
        {
            int metal=Metal[n], edge=Edge[n], dark=Dark[n];
            float breadth=n==1?.479f:n==3?.658f:.555f;
            a.Ball(V.zero,At(breadth,.5f,.76f),Flesh[n],12,7);
            a.Ball(At(0,-.196f,.004f),At(breadth*.85f,.355f,.681f),0xffb589,11,6);
            a.Ball(At(0,.136f,-.088f),At(breadth+.024f,.433f,.68f),dark,12,6);
            a.Ball(At(0,.187f,-.109f),At(breadth+.02f,.412f,.659f),metal,12,6);
            for(int j=-1;j<=1;j+=2) {
                a.Box(At(j*breadth*.91f,.099f,-.133f),At(.084f,.355f,.16f),dark,.032f,0,0,-j*6);
                a.Round(At(j*breadth,.058f,-.152f),.061f,edge);
            }
            V Tail(int i) {
                float t=i*.55f+.96f;
                return At(.114f*Mathf.Sin(t),.139f-.117f*Mathf.Cos(t),-.707f-i*.019f);
            }
            for(int i=0;i<15;i++) a.Tube(Tail(i),Tail(i+1),.04f,.038f,0xff8293,6);
            if(n==1) for(int j=-1;j<=1;j+=2) {
                a.Tube(At(j*.436f,.184f,.12f),At(j*.682f,.411f,-.918f),.141f,0,edge,6);
                a.Tube(At(j*.436f,.15f,.098f),At(j*.658f,.175f,-.725f),.105f,0,Lit(0x62f4ff),6);
            }
            if(n==2) {
                a.Tube(At(0,.37f,-.16f),At(0,.842f,-.29f),.162f,.094f,dark);
                a.Tube(At(0,.747f,-.264f),At(0,1.05f,-.46f),.108f,.348f,Gold);
                a.Tube(At(0,1.05f,-.46f),At(0,1.111f,-.49f),.37f,.37f,edge);
                a.Tube(At(0,1.111f,-.49f),At(0,1.12f,-.494f),.291f,.291f,dark);
            }
            if(n==3) for(int j=-1;j<=1;j+=2) {
                a.Box(At(j*.62f,.091f,.18f),At(.34f,.91f,.836f),dark,.103f,0,-j*17);
                a.Box(At(j*.657f,.122f,.195f),At(.358f,.816f,.804f),metal,.083f,0,-j*17);
                for(int k=-1;k<=1;++k) a.Box(At(j*.822f,.128f+k*.189f,.26f),At(.051f,.065f,.413f),Lit(0x149cb5),.019f,0,-j*17);
            }
            if(n==4) for(int j=-1;j<=1;j+=2) {
                var p=At(j*.344f,.548f,-.248f); var d=At(0,.55f,.83f);
                a.Tube(p-d*.35f,p+d*.41f,.18f,.176f,dark);
                a.Tube(p,p+d*.29f,.189f,.189f,metal);
                a.Tube(p+d*.33f,p+d*.465f,.226f,.226f,edge);
                a.Round(p+d*.454f,.161f,Lit(Mint));
            }
            if(n==5) for(int j=-1;j<=1;++j) for(int i=-1;i<=1;i++) {
                var p=At(j*.367f,.518f-.16f*Mathf.Abs(j),i*.297f-.192f);
                a.Tube(p,p+At(j*.282f,.469f,-.236f),.148f,.008f,edge,6);
                a.Round(p,.172f,dark,7);
            }
        }
    }
}
