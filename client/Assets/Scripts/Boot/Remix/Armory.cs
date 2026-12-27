using UnityEngine;
using static Ac.Remix.Art;
using V = UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed class Armory
    {
        readonly Transform hands,flash;
        readonly Transform[] gun=new Transform[3], slide=new Transform[3], feed=new Transform[3],
                             support=new Transform[3];
        readonly int[] built={-1,-1,-1};
        int active=-1, reloadMax, previousReload;
        float ads,recoil,bob,lower,pump,lean,spring,sway,swaySpeed,inspect;
        public V Barrel => flash.position;
        public Armory(Transform parent)
        {
            hands=Child(parent,"View model");
            flash=Put(hands,Cached("Flash",a=>{
                a.Round(V.zero,.037f,Lit(0xfffacc));
                for(int j=0;j<7;++j) {
                    var t=Quaternion.Euler(0,0,j*360/7)*V.up;
                    a.Tube(V.zero,t*(j%2==0?.124f:.078f)+V.forward*.04f,.022f,0,Lit(Gold),6);
                    a.Tube(V.zero,t*.07f+V.forward*.025f,.028f,0,Lit(0xfff7bd),5);
                }
            }),default,false);
            flash.gameObject.SetActive(false);
        }
        void Rig(int g,int skin,int mod)
        {
            if(built[g]==skin*4+mod) return;
            if(gun[g]) { gun[g].gameObject.SetActive(false); Object.Destroy(gun[g].gameObject); }
            built[g]=skin*4+mod;
            var rig=gun[g]=Child(hands,Data.Weapons[g].Name);
            Transform Add(Part part)=>GearMesh.Mount(rig,g,skin,mod,part,true);
            Add(Part.Frame);slide[g]=Add(Part.Slide);feed[g]=Add(Part.Feed);
            Add(Part.Grip);support[g]=Add(Part.Support);
            rig.gameObject.SetActive(false);
        }
        public void Ready(Player p) {
            for(int g=0;g<3;g++) Rig(g,p.Skin,(p.Mods>>(g*2))&3);
        }
        public void Reset() {
            hands.gameObject.SetActive(false);
            active=-1;reloadMax=previousReload=0;recoil=ads=pump=spring=inspect=0;
        }
        public void Fire() { recoil=1; pump=1; spring=Mathf.Min(spring+.6f,1.0f); inspect=0; }
        public void Inspect() { inspect=1.8f; }
        static float Ease(float v) => Mathf.SmoothStep(0,1,Mathf.Clamp01(v));
        public void Animate(Player p, Sample pose, float dt, float time)
        {
            hands.gameObject.SetActive(p.Hp>0);
            int g=p.Gun;
            int mod=(p.Mods>>(g*2))&3;
            if(active!=g) {
                Rig(g,p.Skin,mod);active=g;
                for(int i=0;i<3;++i) if(gun[i]) gun[i].gameObject.SetActive(i==g);
                flash.localPosition=g==0?At(0,.031f,mod==1?.229f:.2f):g==1?At(0,.007f,mod==2?.56f:.515f):
                    At((p.Shots&1)==1?.026f:-.026f,.009f,mod==1?.572f:.52f);
                lower=1; reloadMax=previousReload=0;inspect=recoil=pump=0;
            }
            if(g==2) flash.localPosition=At((p.Shots&1)==1?.026f:-.026f,.009f,mod==1?.572f:.52f);
            if(p.Reload>previousReload) reloadMax=p.Reload;
            previousReload=p.Reload;
            float q=p.Reload>0?1-p.Reload/(float)Mathf.Max(1,reloadMax):0;
            float reload=Ease(q/.24f)*Ease((1-q)/.23f);
            float outwards=Ease((q-.16f)/.25f)*Ease((.8f-q)/.22f);
            bool aiming=(pose.Held&Held.Aim)!=0 && p.Reload==0;
            if(aiming || p.Reload>0) inspect=0;
            float look=inspect<=0?0:Ease(inspect/.43f)*Ease((1.8f-inspect)/.39f);
            inspect=Mathf.Max(0,inspect-dt);
            float angle=Ease(1-inspect/1.8f);
            ads=Mathf.MoveTowards(ads,aiming?1:0,dt*6.3f);
            float focus=Ease(ads);
            lower=Mathf.MoveTowards(lower,0,dt*4);
            bob=Mathf.Lerp(bob,pose.X!=0 || pose.Z!=0 ? 1:0,dt*10);
            lean=Mathf.Lerp(lean,pose.X,dt*9);
            sway=Mathf.SmoothDamp(sway,Mathf.Clamp(Input.GetAxisRaw("Mouse X"),-4,4),ref swaySpeed,.11f);
            float f=1-focus, kick=recoil*(g==2?1.5f:g==0?1.2f:1);
            float gait=Mathf.Sin(time*11)*bob*f;
            float idle=(Mathf.Sin(time*2.1f)*.0021f+Mathf.Abs(gait)*.006f)*f;
            V hip=g==0?At(.165f,-.165f,.432f):At(.222f,-.181f,.448f);
            V pos=V.Lerp(hip,At(0,g==0?-.084f:g==1?-.096f:-.071f,.367f),focus);
            pos=V.Lerp(pos,At(-.044f,-.087f,.52f),look);
            var offset=At(gait*.007f+reload*.035f-sway*.003f*f,
                idle+kick*.009f-Ease(lower)*.24f+reload*.056f,-kick*.026f-spring*.018f);
            hands.localPosition=pos+offset;
            hands.localRotation=Quaternion.Euler(3.2f*f-kick*5.2f-reload*17+Ease(lower)*27+look*8,
                (-9-sway*.77f)*f+reload*22+look*(51+angle*28),(-4-gait*1.6f-lean*2.2f)*f-reload*49+look*(39-60*angle));
            flash.gameObject.SetActive(recoil>.64f);
            flash.localRotation=Quaternion.Euler(0,0,time*2371);
            flash.localScale=V.one*(Mathf.Lerp(.61f,1.14f,recoil)*(g==2?1.33f:1));
            float stroke=g==2?Mathf.Sin(Mathf.PI*pump):g==1?recoil:Mathf.Max(recoil,p.Ammo[0]==0&&q<.84f?.9f:0);
            slide[g].localPosition=V.back*(stroke*(g==2?.078f:g==1?.039f:.046f));
            if(g==2) {
                feed[g].gameObject.SetActive(p.Reload>0);
                feed[g].localPosition=At(-.048f,-.088f,-.16f)*outwards;
                support[g].localPosition=slide[g].localPosition+At(-.02f,-.066f,-.139f)*reload;
                support[g].localRotation=Quaternion.identity;
            } else {
                feed[g].localPosition=(g==0?At(-.069f,-.24f,-.11f):At(-.076f,-.24f,.084f))*outwards;
                feed[g].localRotation=Quaternion.Euler(outwards*7,0,-outwards*16);
                float grasp=Ease(q/.17f)*Ease((1-q)/.21f);
                support[g].localPosition=(g==0?At(-.02f,-.057f,-.038f):At(.014f,-.077f,-.114f))*grasp+
                    feed[g].localPosition*.9f;
                support[g].localRotation=Quaternion.Euler(0,0,-10*grasp);
            }
            recoil=Mathf.MoveTowards(recoil,0,dt*(g==2?6:10));
            pump=Mathf.MoveTowards(pump,0,dt*2.56f);
            spring=Mathf.MoveTowards(spring,0,dt*6.2f);
        }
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
