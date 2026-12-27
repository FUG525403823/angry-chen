using UnityEngine;
using static Ac.Remix.Art;
using V = UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed class Armory
    {
        readonly Transform hands,flash;
        readonly Brass brass;
        readonly AudioRig audio;
        float ejectAt=-1, sprint, slideRoll, reloadTicks, loading;
        int ejectedGun;
        bool reloadClack;
        public int ShellCount => brass.Count;
        public bool Firing => flash.gameObject.activeSelf;
        public float LoadFraction { get; private set; }
        public float Bloom => recoil*11+spring*4;
        readonly Transform[] gun=new Transform[3], slide=new Transform[3], feed=new Transform[3],
                             support=new Transform[3];
        readonly int[] built={-1,-1,-1};
        int active=-1, reloadMax, previousReload;
        float ads,recoil,bob,lower,pump,lean,spring,sway,swaySpeed,inspect;
        public V Barrel => flash.position;
        public Armory(Transform parent,Transform world,AudioRig rig)
        {
            audio=rig;
            brass=new Brass(world,rig);
            hands=Child(parent,"View model");
            flash=Put(hands,Cached("Flash",a=>{
                a.Round(V.zero,.037f,Lit(0xfffacc));
                a.Tube(V.zero,V.forward*.185f,.044f,0,Lit(0xfffce1),8);
                for(int k=0;k<8;k++) {
                    V dir=Quaternion.AngleAxis(45*k,V.forward)*V.up;
                    a.Tube(V.forward*.014f,dir*(k%2==0?.067f:.046f)+V.forward*(.15f+k*.011f),.014f,0,Lit(0xff8c21),4);
                    a.Tube(dir*.09f+V.forward*.17f,dir*.11f+V.forward*.23f,.005f,0,Lit(Gold),4);
                }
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
        public void Stow() => hands.gameObject.SetActive(false);
        public void Reset() {
            hands.gameObject.SetActive(false);
            brass.Clear();ejectAt=-1;sprint=slideRoll=0;
            flash.gameObject.SetActive(false);
            active=-1;reloadMax=previousReload=0;recoil=ads=pump=spring=inspect=0;
            loading=reloadTicks=lower=bob=sway=lean=swaySpeed=0;
        }
        public void Fire()
        {
            recoil=1;pump=1;spring=Mathf.Min(spring+.6f,1.0f);inspect=0;sprint=0;
            if(active<0) return;
            ejectedGun=active;ejectAt=active==2?.146f:.025f;
            slideRoll=active==0?-2.2f:active==2?3.6f:Mathf.Sin(brass.Count*2.7f)*1.25f;
        }
        public void Inspect() { inspect=1.8f; }
        static float Ease(float v) => Mathf.SmoothStep(0,1,Mathf.Clamp01(v));
        void HandleFeed(int g,int mod,float q,bool reloading)
        {
            // Transform the palm's grip point into the moving magazine's frame.
            // A longer pistol grip and a drum require different wrist offsets.
            var magazine=feed[g];
            var hand=support[g];
            V rest=slide[g].localPosition;
            if(g!=2) rest=V.zero;
            if(!reloading) {
                magazine.gameObject.SetActive(g!=2);
                hand.localPosition=rest;
                hand.localRotation=magazine.localRotation=Quaternion.identity;
                magazine.localPosition=V.zero;
                return;
            }
            bool drum=g==1 && mod==3;
            V palm=g==0?At(0,-.121f,-.004f):g==1?At(0,-.066f,.246f):At(0,-.077f,.269f);
            V hold=g==0?(mod==2?At(0,-.179f,-.065f):At(0,-.143f,-.054f)):
                g==1?(drum?At(-.037f,-.178f,.108f):At(0,-.136f,.12f)):At(0,-.052f,.111f);
            float grasp;
            if(g==2) {
                float outwards=1-Ease((q-.22f)/.54f);
                magazine.gameObject.SetActive(q>=.14f && q<.83f);
                magazine.localPosition=At(-.049f,-.083f,-.136f)*outwards;
                magazine.localRotation=Quaternion.Euler(-18*outwards,-12*outwards,0);
                grasp=Ease(q/.21f)*Ease((1-q)/.24f);
            } else {
                float outwards=Ease((q-.18f)/.26f)*Ease((.79f-q)/.24f);
                float turn=Mathf.Sin(Ease((q-.22f)/.5f)*Mathf.PI);
                V sweep=g==0?At(-.053f,-.219f,-.087f):At(-.057f,-.213f,.059f);
                magazine.localPosition=sweep*outwards+V.left*(turn*.033f);
                magazine.localRotation=Quaternion.Euler(outwards*6,turn*9,-outwards*11);
                grasp=Ease(q/.18f)*Ease((1-q)/.21f);
            }
            var rotation=magazine.localRotation*Quaternion.Euler(g==2?0:g==0?14:-12,0,drum?-28:-7);
            V contact=magazine.localPosition+magazine.localRotation*hold;
            hand.localRotation=Quaternion.Slerp(Quaternion.identity,rotation,grasp);
            var reach=V.Lerp(rest+palm,contact,grasp);
            float clearance=4*grasp*(1-grasp);
            hand.localPosition=reach-hand.localRotation*palm+At(-.068f,-.064f,0)*clearance;
        }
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
                lower=1; reloadMax=previousReload=0;inspect=recoil=pump=loading=reloadTicks=0;
            }
            if(g==2) flash.localPosition=At((p.Shots&1)==1?.026f:-.026f,.009f,mod==1?.572f:.52f);
            if(p.Reload>previousReload) {
                reloadTicks=reloadMax=p.Reload;reloadClack=false;
                audio.Play(13,hands.position,true,g==2?.41f:.54f);
            }
            if(p.Reload==0) reloadTicks=0;
            else if(p.Reload<=previousReload)
                reloadTicks=Mathf.Clamp(reloadTicks-dt*Data.Hz,Mathf.Max(0,p.Reload-2.5f),p.Reload+1);
            previousReload=p.Reload;
            float q=p.Reload>0?1-reloadTicks/Mathf.Max(1,reloadMax):0;
            LoadFraction=q;
            if(q>.69f && !reloadClack) {
                reloadClack=true;audio.Play(14,hands.position,true,.42f);
            }
            // Keep the shotgun tilted while several shells are fed in succession.
            loading=Mathf.MoveTowards(loading,p.Reload>0?1:0,dt*(g==2?8f:11f));
            float reload=g==2?Ease(loading):Ease(q/.24f)*Ease((1-q)/.23f);
            bool aiming=(pose.Held&Held.Aim)!=0 && p.Reload==0;
            if(aiming || p.Reload>0) inspect=0;
            bool running=(pose.Held&Held.Sprint)!=0 && (pose.X!=0 || pose.Z!=0) &&
                (pose.Held&Held.Automatic)==0 && !aiming && inspect<=0 && p.Reload==0 && spring<=0;
            sprint=Mathf.MoveTowards(sprint,running?1:0,dt*(running?4.8f:9));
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
            float run=Ease(sprint);
            float stride=run*Mathf.Sin(time*14);
            float idle=(Mathf.Sin(time*2.1f)*.0021f+Mathf.Abs(gait)*.006f)*f;
            V hip=g==0?At(.165f,-.165f,.432f):At(.222f,-.181f,.448f);
            V pos=V.Lerp(hip,At(0,g==0?-.084f:g==1?-.096f:-.071f,.367f),focus);
            pos=V.Lerp(pos,At(-.044f,-.087f,.52f),look);
            var offset=At(gait*.007f+reload*.035f-sway*.003f*f,
                idle+kick*.009f-Ease(lower)*.24f+reload*.056f,-kick*.026f-spring*.018f);
            hands.localPosition=pos+offset+At(.035f*run+.017f*stride,-.05f*run+.014f*Mathf.Abs(stride),.02f*run);
            hands.localRotation=Quaternion.Euler(3.2f*f-kick*5.2f-reload*17+Ease(lower)*27+look*8+run*13+stride*2,
                (-9-sway*.77f)*f+reload*22+look*(51+angle*28)-run*23,(-4-gait*1.6f-lean*2.2f)*f-reload*49+look*(39-60*angle)+run*14+slideRoll*kick*f);
            brass.Step(dt);
            if(ejectAt>=0 && (ejectAt-=dt)<=0) {
                if(ejectedGun==active) brass.Eject(hands,active);
                ejectAt=-1;
            }
            flash.gameObject.SetActive(recoil>.64f);
            flash.localRotation=Quaternion.Euler(0,0,time*2371);
            flash.localScale=V.one*(Mathf.Lerp(.45f,1.03f,recoil)*(g==2?1.2f:g==0?.72f:1)*(1-.67f*focus));
            float stroke=g==2?Mathf.Sin(Mathf.PI*pump):g==1?recoil:Mathf.Max(recoil,p.Ammo[0]==0&&q<.84f?.9f:0);
            slide[g].localPosition=V.back*(stroke*(g==2?.078f:g==1?.039f:.046f));
            HandleFeed(g,mod,q,p.Reload>0);
            recoil=Mathf.MoveTowards(recoil,0,dt*(g==2?6:10));
            pump=Mathf.MoveTowards(pump,0,dt*2.56f);
            spring=Mathf.MoveTowards(spring,0,dt*6.2f);
        }
    }
}
