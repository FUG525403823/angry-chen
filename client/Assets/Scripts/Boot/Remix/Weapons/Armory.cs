using UnityEngine;
using static Ac.Remix.Art;
using V = UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class Armory
    {
        readonly Transform hands,flash;
        readonly Brass brass;
        readonly AudioRig audio;
        float ejectAt=-1, sprint, shotAge=1;
        int kickStep, firedRound,pendingId=-1,pendingStep;
        bool pendingPrediction;
        ReloadMotion loader;
        int ejectedGun;
        bool reloadClack;
        public int ShellCount => brass.Count;
        public bool Firing => flash.gameObject.activeSelf;
        public float LoadFraction => loader.Fraction;
        public bool Inspecting => inspect>0;
        readonly Transform[] gun=new Transform[3], slide=new Transform[3], feed=new Transform[3], accessory=new Transform[3],
                             support=new Transform[3], grip=new Transform[3], mechanic=new Transform[3],
                             fingers=new Transform[3], index=new Transform[3], leftSleeve=new Transform[3], rightSleeve=new Transform[3];
        readonly int[] built={-1,-1,-1};
        int active=-1, activeId=-1;
        float slash,parryPose,miss;
        int slashStep;
        float ads,bob,lower,lean,sway,swaySpeed,inspect;
        public V Barrel => flash.position;
        public V ShotOrigin(int id,int step) => id==4 && activeId==4?
            hands.TransformPoint(Muzzle(id,0,step+1)):Barrel;
        public Armory(Transform parent,Transform world,AudioRig rig)
        {
            audio=rig;
            brass=new Brass(world,rig);
            bladeLight=new BladeStroke(world);
            hands=Child(parent,"View model");
            flash=Put(hands,FlashMesh(),default,false);
            flash.gameObject.SetActive(false);
        }
        public static Mesh FlashMesh() => Cached("Flash",a=>{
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
            });
        public static V Muzzle(int g,int mod,int shots=0) =>
            g==3?At(0,.007f,.601f):g==4?At((shots&1)==1?.026f:-.026f,.009f,.383f):
            g==7?At(0,.007f,.718f):g==8?At(0,.007f,.397f):
            g==0?At(0,.031f,mod==1?.229f:.2f):g==1?At(0,.007f,mod==2?.56f:.515f):
            At((shots&1)==1?.026f:-.026f,.009f,mod==1?.572f:.52f);
        void Rig(int g,int skin,int mod,int role,FieldKit kit)
        {
            int code=mod|(skin<<2)|(role<<5)|(kit.Suit<<7)|(kit.Variant(g)<<10);
            if(built[g]==code) return;
            if(gun[g]) { gun[g].gameObject.SetActive(false); Object.Destroy(gun[g].gameObject); }
            built[g]=code;
            var rig=gun[g]=Child(hands,kit.Weapon(role,g).Name);
            Transform Add(Part part)=>GearMesh.Mount(rig,g,skin,mod,part,true,role,kit);
            Add(Part.Frame);slide[g]=Add(Part.Slide);feed[g]=Add(Part.Feed);
            grip[g]=Add(Part.Grip);support[g]=Add(Part.Support);
            mechanic[g]=Add(Part.Mechanic);
            accessory[g]=Add(Part.Accessory);
            fingers[g]=Add(Part.Fingers);index[g]=Add(Part.Index);
            fingers[g].SetParent(support[g],false);
            index[g].SetParent(grip[g],false);
            leftSleeve[g]=Add(Part.LeftSleeve);rightSleeve[g]=Add(Part.RightSleeve);
            rig.gameObject.SetActive(false);
        }
        public void Ready(Player p) {
            for(int g=0;g<3;g++) Rig(g,p.Skin,(p.Mods>>(g*2))&3,p.Role,p.Kit);
        }
        public void Stow() {
            CancelInspect();
            pendingId=-1;
            slash=0;
            bladeLight.Hide();
            hands.gameObject.SetActive(false);
        }
        public void Reset() {
            hands.gameObject.SetActive(false);
            bladeLight.Hide();
            brass.Clear();ejectAt=-1;sprint=0;shotAge=1;kickStep=firedRound=0;
            flash.gameObject.SetActive(false);
            active=activeId=pendingId=-1;slash=parryPose=miss=0;loader=default;ads=inspect=0;
            lower=bob=sway=lean=swaySpeed=0;
            System.Array.Clear(quickNext,0,quickNext.Length);
        }
        public void Fire(Player p,bool predicted,int step)
        {
            if(activeId!=p.Weapon) {
                pendingId=p.Weapon;pendingStep=step;pendingPrediction=predicted;
                return;
            }
            if(activeId==5 || activeId==6) {
                BeginStrike(p,predicted);
                return;
            }
            shotAge=inspect=sprint=0;
            ejectedGun=active;ejectAt=ShotMotion.EjectAt(activeId);
            kickStep=step;
            firedRound=activeId==4?step+1:p.Shots+(predicted?1:0);
        }
        static float Ease(float v) => Mathf.SmoothStep(0,1,Mathf.Clamp01(v));
        void Forearm(Transform sleeve,V joint,V elbow,bool left)
        {
            var direction=elbow-(hands.localPosition+hands.localRotation*joint);
            // Elbows stay on their own side of the torso. Transport the cuff from
            // a rear-facing rest axis to avoid a 180 degree flip near vertical.
            var palm=hands.localRotation*(left?support[active]:grip[active]).localRotation;
            V across=palm*V.right;
            // A near-vertical blade can cross the Euler pole. Use the projected
            // knuckle direction so neither sleeve snaps when pitch crosses it.
            float roll=Mathf.Asin(Mathf.Clamp(across.y,-1,1))*Mathf.Rad2Deg;
            var axis=Quaternion.FromToRotation(V.back,direction.normalized);
            var twist=Quaternion.Euler(0,0,(left?17:-13)+roll*.52f);
            sleeve.localPosition=joint;
            sleeve.localRotation=Quaternion.Inverse(hands.localRotation)*axis*twist*Quaternion.AngleAxis(180,V.up);
            sleeve.localScale=At(1,1,Mathf.Clamp(direction.magnitude/.69f,.63f,1.26f));
        }
        public void Animate(Player p, Sample pose, float dt, float time,float fieldOfView)
        {
            viewAngle=fieldOfView;
            hands.gameObject.SetActive(p.Hp>0);
            int g=p.Gun;
            int mod=(p.Mods>>(g*2))&3;
            if(active!=g) {
                Rig(g,p.Skin,mod,p.Role,p.Kit);active=g; activeId=p.Weapon;
                slash=parryPose=miss=0;slashStep=0;bladeLight.Hide();
                for(int i=0;i<3;++i) if(gun[i]) gun[i].gameObject.SetActive(i==g);
                lower=1;loader=default;inspect=ads=0;shotAge=1;kickStep=firedRound=0;ejectAt=-1;
            }
            if(pendingId==p.Weapon && p.Hp>0) Fire(p,pendingPrediction,pendingStep);
            pendingId=-1;
            if(p.Hp<=0) slash=0;
            if(p.Hp<=0 || p.Reload>0 || p.Dash>0 || p.Parry>0 || p.Stagger>0 ||
               (pose.Held&(Held.Aim|Held.Automatic))!=0) CancelInspect();
            RestoreParts(g);
            if(p.Melee) { AnimateMelee(p,pose,dt,time); return; }
            int rig=p.Weapon==8?1:g;
            flash.localPosition=Muzzle(p.Weapon,mod,firedRound);
            if(loader.Step(rig,p.Reload,dt)) {
                reloadClack=false;
                audio.Play(13,hands.position,true,g==2?.41f:.54f);
            }
            float q=loader.Fraction;
            if(q>.69f && !reloadClack) {
                reloadClack=true;audio.Play(14,hands.position,true,.42f);
            }
            float reload=loader.Tilt;
            bool aiming=(pose.Held&Held.Aim)!=0 && p.Reload==0;
            // The scope overlay replaces the opaque exterior of the ocular.
            // Continue animating the bolt and brass while looking through it.
            if(p.Weapon==7 && aiming) hands.gameObject.SetActive(false);
            bool running=(pose.Held&Held.Sprint)!=0 && (pose.X!=0 || pose.Z!=0) &&
                (pose.Held&Held.Automatic)==0 && !aiming && inspect<=0 && p.Reload==0 && shotAge>.2f;
            sprint=Mathf.MoveTowards(sprint,running?1:0,dt*(running?4.8f:9));
            ads=Mathf.MoveTowards(ads,aiming?1:0,dt*6.3f);
            float focus=p.Weapon==7?0:Ease(ads);
            lower=Mathf.MoveTowards(lower,0,dt*(p.Role==0?7:4));
            bob=Mathf.Lerp(bob,pose.X!=0 || pose.Z!=0 ? 1:0,dt*10);
            lean=Mathf.Lerp(lean,pose.X,dt*9);
            sway=Mathf.SmoothDamp(sway,Mathf.Clamp(Input.GetAxisRaw("Mouse X"),-4,4),ref swaySpeed,.11f);
            float f=1-focus;
            var shot=ShotMotion.Sample(p.Weapon,kickStep,shotAge,p.Sustained);
            var travel=shot.Grip*(1-.52f*focus);
            var rotation=shot.Angles*(1-.78f*focus);
            float gait=Mathf.Sin(time*11)*bob*f;
            float run=Ease(sprint);
            float stride=run*Mathf.Sin(time*14);
            float idle=(Mathf.Sin(time*2.1f)*.0021f+Mathf.Abs(gait)*.006f)*f;
            V hip=g==0?At(.165f,-.165f,.432f):At(.222f,-.181f,.448f);
            V pos=V.Lerp(hip,At(0,g==0?-.084f:p.Weapon==7?-.106f:p.Weapon==3?-.104f:p.Weapon==8?-.091f:g==1?-.096f:-.071f,.367f),focus);
            var offset=travel+At(gait*.007f+reload*.035f-sway*.003f*f,
                idle-Ease(lower)*.24f+reload*(g==0?.097f:.056f),reload*(g==0?.1f:.016f));
            hands.localPosition=pos+offset+At(.035f*run+.017f*stride,-.05f*run+.014f*Mathf.Abs(stride),.02f*run);
            hands.localRotation=Quaternion.Euler(rotation+At(3.2f*f-reload*17+Ease(lower)*27+run*13+stride*2,
                (-9-sway*.77f)*f+reload*22-run*23,(-4-gait*1.6f-lean*2.2f)*f-reload*49+run*14));
            brass.Step(dt);
            if(ejectAt>=0 && (ejectAt-=dt)<=0) {
                if(ejectedGun==active) brass.Eject(hands,rig);
                ejectAt=-1;
            }
            flash.gameObject.SetActive(shot.Flash>.24f);
            flash.localRotation=Quaternion.Euler(0,0,time*2371);
            flash.localScale=V.one*((.26f+.78f*shot.Flash)*(g==0?.72f:1)*(1-.67f*focus));
            shot.Cycle(slide[g],g==0 && p.Ammo[0]==0 && q<.84f?.042f:0);
            if(activeId==3) Pivot(mechanic[g],At(-.05f,0,.085f),Quaternion.Euler(0,0,-shot.Slide*180));
            if(activeId==8) accessory[g].localPosition=V.forward*shot.Slide*2.6f;
            V palm=g==0?At(0,-.121f,-.004f):rig==1?At(0,-.066f,.246f):At(0,-.077f,.269f);
            var rest=rig==2?palm+slide[g].localPosition:palm;
            var reach=loader.MoveFeed(feed[g],rig,p.Weapon==3?3:mod,rest,out var wrist);
            support[g].localRotation=wrist;
            support[g].localPosition=reach-wrist*palm;
            Present(g,rig,mod,palm,dt);
            Sleeves(g,GearMesh.Wrist(rig,true),GearMesh.Wrist(rig,false),
                    At(-.184f-.091f*reload,-.438f,.042f),At(.294f,-.467f,.021f));
            shotAge=Mathf.Min(1,shotAge+dt);
        }
    }
}
