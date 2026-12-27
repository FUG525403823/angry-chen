using UnityEngine;
using static Ac.Remix.Art;
using V = UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed class Armory
    {
        readonly Transform hands;
        readonly Transform[] gun = new Transform[3];
        readonly Transform flash;
        int active=-1;
        float ads, recoil, bob, lower;
        public V Barrel => flash.position;
        public Armory(Transform parent)
        {
            hands=Child(parent,"Chen • hands");
            for (int i=0;i<3;++i) {
                int g=i;
                gun[g]=Put(hands,Cached(Data.Weapons[i].Name,a=>Weapon(a,g,true)),default,false);
                gun[g].gameObject.SetActive(false);
            }
            flash=Put(hands,Cached("Flash",a=>{
                a.Round(V.zero,.061f,Lit(0xfffaad));
                for(int j=0;j<6;++j) {
                    var t=Quaternion.Euler(0,0,j*60)*V.up;
                    a.Tube(V.zero,t*(j%2==0?.113f:.082f)+V.forward*.04f,.024f,0,Lit(Gold),5);
                }
            }),default,false);
            flash.gameObject.SetActive(false);
        }
        public void Reset() { hands.gameObject.SetActive(false); active=-1; recoil=ads=0; }
        public void Fire() { recoil=1; }
        public void Animate(Player p, Sample pose, float dt, float time)
        {
            hands.gameObject.SetActive(p.Hp>0);
            if(active!=p.Gun) {
                active=p.Gun;
                for(int i=0;i<3;++i) gun[i].gameObject.SetActive(i==active);
                flash.localPosition=At(0,.023f,active==0?.258f:active==1?.498f:.538f);
                lower=1;
            }
            bool aiming=(pose.Held&Held.Aim)!=0;
            ads=Mathf.MoveTowards(ads,aiming?1:0,dt*7.3f);
            lower=Mathf.MoveTowards(lower,0,dt*5);
            bob=Mathf.Lerp(bob, pose.X!=0 || pose.Z!=0 ? 1:0,dt*9);
            float reload= p.Reload>0 ? Mathf.Sin(Mathf.PI*(float)p.Reload/Data.Weapons[active].Reload) : 0;
            float kick=recoil*(active==2?1.6f:1);
            float sway=Mathf.Sin(time*11)*bob;
            float idle=Mathf.Sin(time*2.1f)*.003f+Mathf.Abs(sway)*.009f;
            V pos=V.Lerp(At(.207f,-.181f,.368f),At(.0f,-.098f,.302f),ads);
            hands.localPosition=pos+At(sway*.011f*(1-ads)+reload*.07f,
                idle+kick*.01f-lower*.18f-reload*.10f,-kick*.047f);
            hands.localRotation=Quaternion.Euler(3.5f*(1-ads)-kick*8-reload*18+lower*30,
                -8*(1-ads)+reload*22,-2-sway*2-reload*51);
            flash.gameObject.SetActive(recoil>.66f);
            recoil=Mathf.MoveTowards(recoil,0,dt*8.4f);
        }
        static void Weapon(Art a,int g,bool fp)
        {
            int shell=g==0?0xffad22:g==1?0xf84c2f:0x1abcb2;
            float length=g==0?.185f:g==1?.34f:.384f;
            const int steel=0x48526d, black=0x151932, ivory=0xffe7b1;
            a.Box(At(0,-.064f,-.027f),At(.071f,.157f,.074f),black,.009f,14);
            a.Box(At(0,.004f,.041f),At(.092f,.108f,.272f),black,.012f);
            a.Box(At(0,.012f,.041f),At(.096f,.08f,.255f),shell,.009f);
            a.Box(At(0,.041f,.038f),At(.08f,.039f,.241f),ivory,.007f);
            a.Box(At(0,.058f,.019f),At(.053f,.013f,.22f),steel,.004f);
            a.Box(At(0,.024f,-.085f),At(.076f,.078f,.04f),steel,.009f);
            a.Box(At(0,.019f,-.109f),At(.048f,.043f,.011f),black,.003f);
            a.Box(At(0,.023f,-.116f),At(.032f,.011f,.006f),Lit(Mint),.001f);
            for(int j=-1;j<=1;j+=2)
            {
                a.Box(At(j*.026f,.079f,-.046f),At(.014f,.039f,.028f),black,.003f);
                a.Box(At(j*.026f,.087f,-.062f),At(.008f,.009f,.005f),Lit(Mint));
                for(int i=0;i<4;i++)
                    a.Box(At(j*.048f,.018f,.089f+i*.016f),At(.006f,.043f,.007f),black,.001f,25);
                a.Tube(At(j*.047f,.006f,-.008f),At(j*.051f,.006f,-.008f),.021f,.021f,ivory,9);
            }
            a.Box(At(0,.075f,.144f),At(.012f,.034f,.03f),black,.003f);
            a.Box(At(0,.094f,.144f),At(.01f,.013f,.02f),Lit(CoralColor),.003f);
            if(g!=0)
            {
                a.Box(At(0,-.102f,.094f),At(.067f,.142f,.084f),steel,.01f,-8);
                a.Box(At(0,-.012f,-.15f),At(.074f,.094f,.125f),shell,.011f);
                a.Box(At(0,-.016f,-.211f),At(.09f,.108f,.04f),black,.009f);
                a.Box(At(0,.014f,.255f),At(.083f,.078f,.195f),steel,.009f);
                for(int j=0;j<8;j++)
                    a.Box(At(0,.008f,.179f+j*.022f),At(.094f,.103f,.012f),j==0 || j==7?shell:black,.003f);
                if(g==2) a.Tube(At(0,-.032f,.29f),At(0,-.032f,.444f),.024f,.024f,shell);
            }
            float r=g==2?.041f:.027f;
            a.Barrel(At(0,.023f,length),r,r*.6f,g==0?.09f:.24f,C(black),C(0x090f21));
            a.Barrel(At(0,.023f,length+(g==0?.034f:.081f)),r*1.24f,r*.7f,.043f,C(shell),C(black));
            if(!fp) return;
            // Viewer-facing gauntlets, knuckles and rolled sleeve.
            a.Ball(At(.039f,-.098f,-.054f),At(.071f,.074f,.09f),0x4a2f35);
            a.Tube(At(.04f,-.13f,-.064f),At(.14f,-.26f,-.239f),.059f,.086f,0xe39059);
            a.Tube(At(.06f,-.15f,-.084f),At(.08f,-.18f,-.124f),.08f,.087f,ivory);
            if (g==0) return;
            a.Tube(At(-.044f,-.077f,.209f),At(-.28f,-.249f,-.082f),.054f,.09f,0xe5945d);
            a.Tube(At(-.135f,-.143f,.1f),At(-.28f,-.249f,-.082f),.087f,.126f,0x2e4564);
            a.Tube(At(-.125f,-.14f,.112f),At(-.159f,-.163f,.07f),.09f,.105f,ivory);
            a.Tube(At(-.066f,-.087f,.187f),At(-.104f,-.116f,.14f),.069f,.071f,black);
            a.Box(At(-.107f,-.046f,.143f),At(.069f,.024f,.061f),black,.006f,-18,34,35);
            a.Box(At(-.117f,-.033f,.143f),At(.05f,.011f,.049f),Lit(Mint),.004f,-18,34,35);
            a.Ball(At(-.038f,-.052f,.242f),At(.069f,.066f,.083f),0x453044);
            for(int j=0;j<4;++j)
                a.Box(At(-.044f,-.034f,.207f+j*.029f),At(.051f,.067f,.026f),j%2==0?steel:black,.007f,0,0,-17);
        }
        const int CoralColor=0xff3660;
        public static Transform TeamMate(Transform root,int i)
        {
            return Put(root,Cached("Squad "+i,a=>{
                int clr=i==0?0x258ee7:i==1?Mint:i==2?Gold:0xff6f47;
                a.Box(At(0,1,0),At(.62f,.76f,.42f),clr,.091f);
                a.Box(At(0,1,-.226f),At(.43f,.50f,.13f),Ink,.049f);
                a.Box(At(0,1,-.31f),At(.31f,.07f,.034f),Lit(Mint));
                a.Box(At(0,1,-.31f),At(.07f,.31f,.034f),Lit(Mint));
                a.Ball(At(0,1.57f,0),At(.36f,.34f,.32f),0xffbe7d);
                a.Ball(At(0,1.72f,-.04f),At(.404f,.281f,.382f),Ink);
                a.Box(At(0,1.71f,.216f),At(.77f,.1f,.52f),clr,.044f);
                for(int j=-1;j<=1;j+=2)
                {
                    a.Box(At(j*.15f,1.56f,.282f),At(.292f,.15f,.12f),Ink,.043f);
                    a.Box(At(j*.15f,1.59f,.355f),At(.193f,.045f,.023f),Lit(Mint));
                    a.Box(At(j*.17f,.42f,0),At(.27f,.69f,.324f),Steel,.05f);
                    a.Box(At(j*.17f,.124f,.06f),At(.29f,.24f,.462f),Ink,.046f);
                    a.Beam(At(j*.3f,1.29f,0),At(j*.12f,1.11f,.49f),.234f,.189f,clr,.04f);
                }
                a.Box(At(.08f,1.24f,.49f),At(.2f,.219f,.82f),Ink,.04f);
                a.Barrel(At(.08f,1.24f,.86f),.079f,.054f,.38f,C(Red),C(Ink));
            }));
        }
    }
}
