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
        public static readonly int[] Fabric={0,0x309cda,0xb22536,0x57329c,0x16684f,0xb16330,0x185a87};
        public static readonly int[] Light={0,0x86f6ff,0xffbb39,0x53ffb2,0xc8fc73,0xffc770,0x68edff};
        static readonly int[] Trim={0,0xeaf7ff,0xff9e25,0xf458dd,0xe5bf7b,0xe33f26,0xffab32};
        const int Seal=0x12192e;
        public static Mesh Armor(int suit,int piece) => Cached("Uniform joint "+suit+"-"+piece,a=>{
            float r=piece==0?.149f:.121f;
            float end=piece==1?.081f:piece==2?.1f:.118f;
            a.Tube(V.zero,V.forward,r,end,Art.Fabric(Fabric[suit]),14);
            a.Round(V.zero,r,piece==0?Trim[suit]:Seal,10);
            int segments=suit==2?3:1;
            for(int j=0;j<segments;j++) {
                float z=(piece==0?.09f:.29f)+j*.18f;
                float b=Mathf.Lerp(r,end,z)+.012f;
                a.Tube(V.forward*z,V.forward*(z+.15f),b,b+.002f,suit==1?Trim[suit]:Seal,12);
                a.Tube(V.forward*(z+.15f),V.forward*(z+.2f),b+.002f,b+.003f,Lit(Light[suit]),12);
            }
            if(suit==3) a.Tube(V.forward*.58f,V.forward*.67f,r-.005f,r-.004f,Trim[suit],10);
            if(suit>=4) {
                int band=suit==4?Brown:Trim[suit];
                a.Tube(V.forward*.52f,V.forward*.71f,r+.004f,r,band,12);
                a.Tube(V.forward*.66f,V.forward*.72f,r+.009f,r+.005f,suit==5?Cream:Trim[suit],12);
                if(suit==6) a.Tube(V.forward*.76f,V.forward*.85f,r,r-.002f,Seal,12);
            }
        });

        public static Mesh Jacket(int suit,int role) => Cached("Uniform "+suit+"-"+role,a=>{
            float width=role==1?.65f:.55f;
            int cloth=Art.Fabric(Fabric[suit]), trim=Metallic(Trim[suit]), light=Lit(Light[suit]);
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
            } else if(suit==3) {
                a.Box(At(0,-.012f,.2f),At(width*.77f,.381f,.084f),Seal,.041f);
                a.Star(At(0,.029f,.248f),.093f,light,4);
            } else if(suit==4) {
                a.Tube(V.up*.187f,V.up*.295f,width*.67f,width*.57f,0x62a233,12);
                a.Beam(At(-.239f,.19f,.232f),At(.195f,-.18f,.232f),.106f,.046f,Brown,.009f);
                a.Box(At(0,.002f,.263f),At(.144f,.144f,.037f),trim,.012f,0,0,45);
                a.Star(At(0,.002f,.286f),.067f,light,4);
            } else if(suit==5) {
                a.Tube(V.up*.156f,V.up*.286f,width*.69f,width*.6f,trim,14);
                a.Tri(At(-.219f,.207f,.301f),At(.234f,.207f,.301f),At(.048f,-.075f,.295f),V.forward,trim);
                a.Beam(At(-.28f,.206f,-.092f),At(-.519f,.123f,-.32f),.092f,.045f,trim);
                a.Star(At(-.161f,.016f,.27f),.077f,light,6);
                for(int j=0;j<4;j++) a.Round(At(.145f,-.129f+j*.054f,.244f),.021f,Gold);
            } else {
                a.Tube(V.up*.171f,V.up*.303f,width*.74f,width*.68f,trim,16);
                a.Box(At(0,-.019f,.219f),At(.396f,.331f,.086f),Seal,.029f);
                a.Tube(At(0,0,.26f),At(0,0,.29f),.129f,.123f,trim,12);
                a.Tube(At(0,0,.29f),At(0,0,.3f),.102f,.102f,light,12);
                a.Beam(At(0,0,.308f),At(.047f,.069f,.308f),.016f,.014f,Ink);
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
                } else if(suit==3) {
                    a.Beam(At(side,.159f,.218f),At(0,-.116f,.248f),.046f,.033f,trim,.007f);
                    a.Box(At(side,.241f,-.026f),At(.156f,.153f,.427f),Seal,.04f,0,0,-s*32);
                    a.Box(At(side,.25f,.189f),At(.119f,.041f,.016f),light,.006f,0,0,-s*32);
                } else if(suit==4) {
                    for(int j=0;j<3;j++)
                        a.Ball(At(side+s*(.051f+j*.021f),.159f-j*.047f,.14f-j*.144f),
                            At(.089f,.164f,.084f),j==1?0x729d43:cloth,8,5,s*33);
                } else if(suit==5) {
                    a.Box(At(side,.007f,.167f),At(.089f,.422f,.158f),Brown,.019f,0,0,s*9);
                    a.Box(At(side,.187f,0),At(.211f,.117f,.436f),0xe6af6a,.018f,0,0,-s*18);
                } else {
                    a.Box(At(side,.137f,0),At(.247f,.215f,.428f),Seal,.061f);
                    a.Beam(At(side,.168f,.21f),At(s*.132f,-.16f,.255f),.069f,.07f,trim,.021f);
                }
            }
        });

        public static Mesh Pack(int suit) => Cached("Uniform pack "+suit,a=>{
            int trim=Trim[suit], light=Lit(Light[suit]);
            a.Box(At(0,.017f,-.288f),At(.443f,.504f,.194f),Seal,.051f);
            if(suit==4) {
                V low=At(-.235f,-.287f,-.417f), high=At(.249f,.34f,-.417f);
                a.Tube(low,high,.094f,.137f,Brown,10);
                for(int j=0;j<3;j++) {
                    V point=V.Lerp(low,high,.14f+.406f*j);
                    a.Tube(point,point+(high-low)*.051f,.119f+.014f*j,.12f+.014f*j,trim,10);
                }
                for(int j=-1;j<=1;j++) {
                    var tip=At(.492f+j*.09f,.643f-j*.02f,-.418f);
                    a.Beam(high,tip,.021f,.021f,trim);
                    a.Beam(V.Lerp(high,tip,.61f),tip,.084f,.039f,j==0?Red:light,.011f);
                }
                return;
            }
            if(suit==5) {
                a.Box(At(0,-.055f,-.352f),At(.57f,.446f,.231f),Brown,.072f);
                a.Box(At(0,.029f,-.467f),At(.543f,.178f,.044f),Fabric[suit],.021f);
                a.Tube(At(-.427f,.23f,-.347f),At(.427f,.23f,-.347f),.135f,.135f,0xffd18d,16);
                for(int s=-1;s<=1;s+=2) {
                    a.Tube(At(s*.429f,.23f,-.347f),At(s*.44f,.23f,-.347f),.091f,.09f,0xa95931,14);
                    a.Tube(At(s*.44f,.23f,-.347f),At(s*.449f,.23f,-.347f),.058f,.056f,0xffd18d,14);
                    a.Tube(At(s*.18f,.23f,-.347f),At(s*.25f,.23f,-.347f),.148f,.148f,Brown,16);
                    a.Box(At(s*.179f,-.048f,-.478f),At(.057f,.328f,.043f),Seal,.01f);
                    a.Box(At(s*.179f,-.065f,-.503f),At(.091f,.065f,.028f),Gold,.007f);
                }
                return;
            }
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
                } else if(suit==3) {
                    a.Tube(At(s*.207f,-.148f,-.312f),At(s*.267f,.412f,-.319f),.046f,.029f,Fabric[3]);
                    a.Round(At(s*.267f,.412f,-.319f),.034f,light);
                } else {
                    V center=At(s*.171f,0,-.434f);
                    a.Tube(center-V.up*.286f,center+V.up*.276f,.143f,.143f,trim,16);
                    a.Round(center+V.up*.27f,.141f,trim,12);
                    a.Tube(center+V.up*.364f,center+V.up*.461f,.052f,.058f,Seal,12);
                    a.Tube(center+V.up*.433f,At(s*.35f,.31f,-.144f),.035f,.035f,Ink,10);
                    for(int j=-1;j<=1;j++) {
                        V band=center+V.up*(j*.221f);
                        a.Tube(band-V.up*.044f,band+V.up*.044f,.151f,.151f,j==0?light:Ink,16);
                    }
                }
            }
        });

        public static Mesh Headpiece(int suit,int role) => Cached("Headpiece "+suit+"-"+role,a=>{
            float w=role==1?.412f:role==0?.385f:.342f;
            int cloth=Art.Fabric(Fabric[suit]), trim=Metallic(Trim[suit]), light=Lit(Light[suit]);
            if(suit==4) {
                a.Tube(V.up*.191f,V.up*.265f,w+.05f,w+.029f,cloth,18);
                a.Beam(At(-.336f,.208f,.357f),At(.336f,.208f,.357f),.089f,.126f,cloth,.017f);
                a.Star(At(0,.248f,.425f),.119f,light,4);
                for(int s=-1;s<=1;s+=2) {
                    V root=At(s*.249f,.246f,.148f), fork=At(s*.425f,.444f,.071f);
                    V joint=At(s*.49f,.531f,.024f);
                    a.Tube(root,fork,.069f,.05f,Brown,8);
                    a.Tube(fork,joint,.056f,.04f,trim,8);
                    a.Tube(joint,At(s*.469f,.693f,-.053f),.052f,.008f,Cream,8);
                    a.Tube(fork,At(s*.333f,.617f,.114f),.043f,.006f,trim,8);
                    a.Tube(joint,At(s*.648f,.612f,-.035f),.036f,.005f,trim,8);
                    a.Ball(At(s*.443f,.203f,.044f),At(.092f,.183f,.071f),cloth,10,6,-s*64);
                    a.Ball(At(s*.441f,.201f,.088f),At(.061f,.135f,.035f),trim,10,6,-s*64);
                    a.Round(At(s*.31f,.291f,.265f),.055f,light);
                    a.Beam(At(s*.309f,.219f,.341f),At(s*.037f,.269f,.411f),.041f,.033f,trim);
                }
                return;
            }
            if(suit==5) {
                a.Tube(V.up*.188f,V.up*.228f,.654f,.653f,Brown,24);
                a.Tube(V.up*.225f,V.up*.253f,.659f,.648f,0xeeb56b,24);
                a.Tube(V.up*.247f,V.up*.519f,.458f,.348f,cloth,20);
                a.Tube(V.up*.512f,V.up*.561f,.356f,.308f,0xc38446,20);
                a.Tube(V.up*.25f,V.up*.346f,.461f,.429f,trim,20);
                a.Star(At(0,.336f,.461f),.111f,light,6);
                for(int s=-1;s<=1;s+=2) {
                    a.Beam(At(s*.49f,.224f,-.328f),At(s*.595f,.287f,.011f),.118f,.075f,cloth,.02f);
                    a.Beam(At(s*.595f,.287f,.011f),At(s*.493f,.224f,.336f),.118f,.075f,cloth,.02f);
                    a.Tube(At(s*.37f,.11f,.021f),At(s*.39f,.206f,.021f),.067f,.058f,trim);
                    a.Round(At(s*.37f,.081f,.021f),.041f,Gold);
                }
                return;
            }
            if(suit==6) {
                // Keep the porthole clear of every hero's glasses and cap.
                a.Ball(At(0,.077f,-.028f),At(.491f,.479f,.483f),0xc57928,20,13);
                a.Tube(At(0,.053f,.21f),At(0,.053f,.453f),.397f,.364f,trim,20);
                a.Tube(At(0,.053f,.452f),At(0,.053f,.477f),.316f,.316f,Seal,20);
                a.Ball(At(0,.053f,.467f),At(.293f,.293f,.083f),0x10476b,20,10);
                for(int j=0;j<12;j++) {
                    float t=j*Mathf.PI/6;
                    a.Round(At(.341f*Mathf.Cos(t),.053f+.341f*Mathf.Sin(t),.452f),.024f,Seal);
                }
                for(int s=-1;s<=1;s+=2) {
                    a.Tube(At(s*.414f,.069f,0),At(s*.551f,.069f,0),.194f,.168f,cloth,12);
                    a.Tube(At(s*.549f,.069f,0),At(s*.569f,.069f,0),.133f,.13f,trim,12);
                    a.Tube(At(s*.568f,.069f,0),At(s*.583f,.069f,0),.083f,.081f,light,12);
                    a.Ball(At(s*.121f,.061f,.544f),At(.034f,.078f,.016f),light);
                }
                a.Beam(At(-.191f,.154f,.534f),At(-.111f,.224f,.534f),.027f,.025f,Lit(Cream));
                a.Tube(At(0,.467f,.086f),At(0,.467f,.381f),.135f,.124f,Seal,14);
                a.Tube(At(0,.467f,.38f),At(0,.467f,.411f),.131f,.124f,trim,14);
                a.Tube(At(0,.467f,.411f),At(0,.467f,.431f),.092f,.091f,Lit(Cream),14);
                for(int j=0;j<=role;j++)
                    a.Box(At((j-role*.5f)*.059f,.064f,-.512f),At(.027f,.181f,.024f),light);
                return;
            }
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
