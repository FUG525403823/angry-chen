using UnityEngine;
using V=UnityEngine.Vector3;
using static Ac.Remix.Art;

namespace Ac.Remix
{
    internal sealed partial class Squad
    {
        // Keep the hero's face, hair, proportions and animation skeleton. The
        // headpiece moves with the head and the armour follows the limb joints.
        void WearSuit(int suit,int role)
        {
            if(headgear) { headgear.gameObject.SetActive(false); Object.Destroy(headgear.gameObject); }
            if(suit!=0) headgear=Put(head,Uniform.Headpiece(suit,role));
            pack.GetComponent<MeshFilter>().sharedMesh=suit!=0?Uniform.Pack(suit):role==0?defaultPack:Kit(role);
            for(int i=0;i<2;i++) {
                upper[i].GetComponent<MeshFilter>().sharedMesh=suit!=0?Uniform.Armor(suit,0):defaultSleeve;
                lower[i].GetComponent<MeshFilter>().sharedMesh=suit!=0?Uniform.Armor(suit,1):defaultBracer;
                shin[i].GetComponent<MeshFilter>().sharedMesh=suit!=0?Uniform.Armor(suit,2):defaultShin;
            }
        }
    }

    internal static class Uniform
    {
        public static readonly int[] Fabric={0,0x309cda,0xb22536,0x57329c};
        public static readonly int[] Light={0,0x86f6ff,0xffbb39,0x53ffb2};
        static readonly int[] Trim={0,0xeaf7ff,0xff9e25,0xf458dd};
        const int Seal=0x12192e;
        public static Mesh Armor(int suit,int piece) => Cached("Uniform joint "+suit+"-"+piece,a=>{
            float r=piece==0?.149f:.121f;
            float end=piece==1?.081f:piece==2?.1f:.118f;
            a.Tube(V.zero,V.forward,r,end,Fabric[suit],12);
            a.Round(V.zero,r,piece==0?Trim[suit]:Seal,10);
            int segments=suit==2?3:1;
            for(int j=0;j<segments;j++) {
                float z=(piece==0?.09f:.29f)+j*.18f;
                float b=Mathf.Lerp(r,end,z)+.012f;
                a.Tube(V.forward*z,V.forward*(z+.15f),b,b+.002f,suit==1?Trim[suit]:Seal,12);
                a.Tube(V.forward*(z+.15f),V.forward*(z+.2f),b+.002f,b+.003f,Lit(Light[suit]),12);
            }
            if(suit==3) a.Tube(V.forward*.58f,V.forward*.67f,r-.005f,r-.004f,Trim[suit],10);
        });

        public static Mesh Jacket(int suit,int role) => Cached("Uniform "+suit+"-"+role,a=>{
            float width=role==1?.65f:.55f;
            int cloth=Fabric[suit], trim=Trim[suit], light=Lit(Light[suit]);
            a.Box(V.zero,At(width,.594f,.436f),cloth,.086f);
            a.Tube(V.up*.204f,V.up*.318f,width*.59f,width*.53f,suit==1?Cream:Seal,16);
            a.Box(At(0,-.236f,0),At(width+.041f,.101f,.478f),Seal,.021f);
            a.Box(At(0,-.232f,.241f),At(.135f,.093f,.035f),trim,.011f);
            if(suit==1) {
                a.Box(At(0,.015f,.217f),At(.238f,.291f,.083f),Ink,.026f);
                for(int j=0;j<3;j++) a.Box(At(0,.077f-.066f*j,.263f),At(.148f,.025f,.019f),j==2?Gold:light);
            } else if(suit==2) {
                for(int i=0;i<4;++i) {
                    a.Box(At(0,.155f-.098f*i,.227f),At(width*.83f,.101f,.067f),i%2==0?Seal:0x641d2d,.018f);
                    a.Box(At(0,.119f-.098f*i,.263f),At(width*.81f,.014f,.013f),trim);
                }
                a.Star(At(0,.068f,.273f),.098f,light,6);
            } else {
                a.Box(At(0,-.012f,.2f),At(width*.77f,.381f,.084f),Seal,.041f);
                a.Star(At(0,.029f,.248f),.093f,light,4);
            }
            for(int s=-1;s<=1;s+=2) {
                float side=s*width*.45f;
                a.Box(At(side,-.228f,.169f),At(.122f,.146f,.138f),cloth,.022f);
                a.Box(At(side,-.211f,.244f),At(.103f,.029f,.015f),trim);
                if(suit==1) {
                    a.Beam(At(side,.244f,.154f),At(side*.67f,-.18f,.212f),.079f,.065f,trim,.014f);
                    a.Box(At(side,.203f,0),At(.247f,.201f,.431f),trim,.061f,0,0,-s*14);
                } else if(suit==2) {
                    for(int j=0;j<3;j++) {
                        V baseAt=At(side+s*(.023f+.041f*j),.234f-.076f*j,-.01f);
                        a.Box(baseAt,At(.223f,.093f,.468f),j==1?Seal:cloth,.021f,0,0,-s*17);
                        a.Box(baseAt+V.up*.027f,At(.228f,.026f,.474f),trim,.006f,0,0,-s*17);
                    }
                } else {
                    a.Beam(At(side,.159f,.218f),At(0,-.116f,.248f),.046f,.033f,trim,.007f);
                    a.Box(At(side,.241f,-.026f),At(.156f,.153f,.427f),Seal,.04f,0,0,-s*32);
                    a.Box(At(side,.25f,.189f),At(.119f,.041f,.016f),light,.006f,0,0,-s*32);
                }
            }
        });

        public static Mesh Pack(int suit) => Cached("Uniform pack "+suit,a=>{
            int trim=Trim[suit], light=Lit(Light[suit]);
            a.Box(At(0,.017f,-.288f),At(.443f,.504f,.194f),Seal,.051f);
            if(suit==3) {
                for(int i=0;i<16;i++) {
                    V Rad(int j)=>At(.167f*Mathf.Sin(j*Mathf.PI/8),.167f*Mathf.Cos(j*Mathf.PI/8),-.399f);
                    a.Beam(Rad(i),Rad(i+1),.037f,.032f,i%4==0?trim:light);
                }
                a.Star(At(0,0,-.402f),.096f,trim,4);
            }
            for(int s=-1;s<=1;s+=2) {
                if(suit==1) {
                    a.Tube(At(s*.154f,-.27f,-.378f),At(s*.154f,.249f,-.378f),.083f,.103f,trim,12);
                    a.Tube(At(s*.154f,-.293f,-.378f),At(s*.154f,-.228f,-.378f),.076f,.084f,light,12);
                    a.Beam(At(s*.195f,-.066f,-.336f),At(s*.661f,.38f,-.451f),.13f,.071f,trim,.019f);
                    a.Beam(At(s*.225f,-.081f,-.347f),At(s*.623f,.221f,-.451f),.067f,.068f,Fabric[1]);
                    a.Beam(At(s*.578f,.327f,-.424f),At(s*.698f,.43f,-.455f),.13f,.079f,Gold,.01f);
                } else if(suit==2) {
                    V pole=At(s*.464f,.804f,-.33f);
                    a.Beam(At(s*.12f,-.186f,-.3f),pole,.037f,.037f,trim);
                    a.Round(pole,.045f,trim);
                    a.Box(At(s*.455f,.464f,-.346f),At(.222f,.513f,.027f),Fabric[2],.007f,0,0,-s*19);
                    a.Star(At(s*.455f,.464f,-.328f),.089f,light,6);
                    a.Star(At(s*.455f,.464f,-.364f),.089f,light,6);
                } else {
                    a.Tube(At(s*.207f,-.148f,-.312f),At(s*.267f,.412f,-.319f),.046f,.029f,Fabric[3]);
                    a.Round(At(s*.267f,.412f,-.319f),.034f,light);
                }
            }
        });

        public static Mesh Headpiece(int suit,int role) => Cached("Headpiece "+suit+"-"+role,a=>{
            float w=role==1?.412f:role==0?.385f:.342f;
            int cloth=Fabric[suit], trim=Trim[suit], light=Lit(Light[suit]);
            for(int s=-1;s<=1;s+=2) {
                V cup=At(s*w,.04f,-.026f);
                a.Tube(cup-V.right*(s*.126f),cup,.148f,.141f,Seal,14);
                a.Tube(cup,cup+V.right*(s*.038f),.135f,.118f,cloth,12);
                a.Tube(cup+V.right*(s*.038f),cup+V.right*(s*.045f),.079f,.074f,light,10);
                if(suit==1) {
                    V g=At(s*.155f,.035f,.329f);
                    a.Box(g,At(.325f,.2f,.092f),trim,.041f,0,s*15,-s*6);
                    a.Box(g+V.forward*.036f,At(.287f,.161f,.075f),0x154878,.033f,0,s*15,-s*6);
                    a.Box(g+V.forward*.078f+V.up*.016f,At(.207f,.027f,.012f),light,.006f,0,s*15,-s*6);
                    a.Beam(cup+V.up*.04f,At(s*.256f,.08f,.349f),.041f,.097f,cloth);
                    a.Beam(cup+V.up*.108f,At(s*(w+.085f),.307f,-.172f),.046f,.041f,trim);
                    a.Round(At(s*(w+.085f),.307f,-.172f),.037f,Gold);
                } else if(suit==2) {
                    for(int j=0;j<3;j++) a.Box(At(s*w,.091f-j*.102f,-.038f),At(.139f,.105f,.428f),
                        j==1?trim:cloth,.014f,0,0,s*15);
                    V horn=At(s*.329f,.291f,.367f);
                    a.Tube(At(s*.063f,.203f,.385f),horn,.069f,.058f,trim,8);
                    a.Tube(horn,At(s*.485f,.601f,.271f),.061f,0,light,8);
                } else {
                    V l=At(s*.107f,.276f,.106f), r=At(s*(w+.054f),.203f,.043f), tip=At(s*.361f,.633f,.026f);
                    V mid=(l+r+tip)/3;
                    a.Tri(l,r,tip,V.forward,Seal);
                    a.Tri(l,r,tip,V.back,cloth);
                    a.Tri(V.Lerp(l,mid,.24f)+V.forward*.016f,V.Lerp(r,mid,.24f)+V.forward*.016f,
                        V.Lerp(tip,mid,.24f)+V.forward*.016f,V.forward,trim);
                    a.Beam(l,tip,.048f,.073f,cloth,.013f);
                    a.Beam(r,tip,.036f,.071f,light,.011f);
                    a.Box(At(s*.152f,-.076f,.309f),At(.103f,.018f,.022f),light,0,0,s*12,-s*15);
                }
            }
            if(suit==1) a.Box(At(0,.058f,.389f),At(.082f,.057f,.029f),Seal,.011f);
            if(suit==2) {
                a.Box(At(0,.195f,.34f),At(.726f,.088f,.115f),Seal,.033f);
                a.Box(At(0,.201f,.399f),At(.704f,.027f,.02f),trim,.01f);
                a.Star(At(0,.269f,.414f),.122f,light,6);
            }
        });
    }
}
