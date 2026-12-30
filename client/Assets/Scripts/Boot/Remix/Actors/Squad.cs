using UnityEngine;
using static Ac.Remix.Art;
using V = UnityEngine.Vector3;

namespace Ac.Remix
{
    // Compact third-person rig. Upper arms and forearms solve to the same grip
    // points used for weapon inspection. Cosmetic choices never alter hit tests.
    internal sealed partial class Squad
    {
        public readonly Transform Root;
        readonly Transform chest,head,gun,burst,signal,pack,shadow;
        readonly System.Collections.Generic.List<MeshRenderer> parts=new System.Collections.Generic.List<MeshRenderer>();
        readonly MaterialPropertyBlock tint=new MaterialPropertyBlock();
        int coverage=-1,side=-1,life;
        Transform ribbon;
        void Team(int next)
        {
            if(next==side) return;
            side=next;coverage=-1;parts.Clear();
            if(ribbon) ribbon.gameObject.SetActive(side>=0);
            if(side<0) return;
            int color=side==0?0xff3927:0x2e9dff;
            var mesh=Cached("Team bands "+side,a=>{
                for(int i=-1;i<=1;i+=2) {
                    a.Box(At(.29f*i,.16f,0),At(.178f,.127f,.351f),Lit(color),.04f);
                    a.Box(At(.29f*i,.167f,0),At(.185f,.024f,.355f),Cream,.008f);
                    a.Box(At(i*.065f,.062f,-.408f),At(.168f,.055f,.025f),Lit(color),.008f,0,0,i*32);
                }
            });
            if(ribbon) ribbon.GetComponent<MeshFilter>().sharedMesh=mesh;
            else ribbon=Put(chest,mesh);
        }
        readonly Transform[] thigh=new Transform[2], shin=new Transform[2], boot=new Transform[2],
            upper=new Transform[2], lower=new Transform[2], hand=new Transform[2];
        Transform outfit, model, mechanism, magazine, headgear;
        ReloadMotion loader;
        float shotAge=1,cut;
        int shotStep;
        int cutStep;
        BladeStroke strokeLight;
        Strike.Pose startStrike;
        readonly MuzzleBloom plume;
        public void Dispose() { strokeLight?.Dispose();plume.Dispose(); }
        int marks=-1,lastWeapon=-1;
        float cycle,motion,lean,down,reviving,stagger,lastWound,turn,air,crouch,impact;
        V last;
        readonly int seat;
        readonly Mesh defaultHead,defaultPack,defaultSleeve,defaultBracer,defaultShin;
        static readonly int[] TeamColors={0x348efd,0x19bd91,0xff9a18,0xeb4f4f};
        const int DarkRubber=0x10192e, Hair=0x3b2130;
        static readonly int Cloth=Fabric(0x222b40),Trim=Metallic(0x607593),Skin=SkinTone(0xfbb17c);
        public Squad(Transform parent,int slot)
        {
            seat=slot;
            Root=Child(parent,"Squad "+slot);
            chest=Child(Root,"Jacket");
            head=Put(chest,Cached("Chen • head",a=>{
                a.Ball(At(0,.026f,.016f),At(.301f,.321f,.295f),Skin,24,13);
                a.Ball(At(0,.129f,-.068f),At(.348f,.278f,.311f),Hair,13,9);
                a.Ball(At(0,.231f,0),At(.363f,.211f,.351f),Cloth,24,13);
                a.Round(At(0,.434f,0),.034f,Trim);
                for(int k=0;k<6;k++) {
                    V Seam(float t) {
                        float arc=t*1.47f;
                        V ring=Radius(k*60+30,Mathf.Cos(arc));
                        return At(.365f*ring.x,.231f+.212f*Mathf.Sin(arc),.353f*ring.z);
                    }
                    a.Sweep(10,5,Seam,t=>.004f,i=>C(0x394769));
                }
                a.Box(At(0,.205f,.224f),At(.655f,.077f,.348f),Ink,.032f,-6);
                a.Box(At(0,.218f,.318f),At(.596f,.037f,.215f),Trim,.017f,-6);
                a.Box(At(0,.291f,.303f),At(.217f,.109f,.055f),Ink,.022f);
                a.Star(At(0,.303f,.337f),.076f,Lit(Gold));
                a.Box(At(0,.036f,.291f),At(.156f,.058f,.051f),DarkRubber,.016f);
                a.Ball(At(0,-.056f,.303f),At(.053f,.04f,.038f),0xe9885c);
                a.Box(At(0,-.136f,.26f),At(.119f,.019f,.034f),Hair,.008f);
                for(int i=-1;i<=1;i+=2) {
                    V p=At(i*.159f,.033f,.276f);
                    a.Box(p,At(.296f,.178f,.099f),DarkRubber,.032f,0,15*i,9*i);
                    a.Box(p+At(i*.01f,0,.033f),At(.249f,.136f,.068f),Lacquer(0x183859),.023f,0,15*i,9*i);
                    a.Box(p+At(-i*.031f,.032f,.078f),At(.145f,.021f,.01f),Lit(Mint),.002f,0,15*i,9*i);
                    a.Box(At(i*.159f,.146f,.287f),At(.259f,.045f,.058f),Hair,.01f,0,16*i,12*i);
                    a.Tube(At(.274f*i,.015f,-.019f),At(.371f*i,.015f,-.019f),.122f,.102f,DarkRubber,12);
                    a.Tube(At(.371f*i,.015f,-.019f),At(.387f*i,.015f,-.019f),.088f,.071f,Trim);
                    a.Tube(At(.387f*i,.015f,-.019f),At(.391f*i,.015f,-.019f),.044f,.041f,Lit(Mint));
                }
                a.Beam(At(-.36f,-.031f,.023f),At(-.305f,-.128f,.282f),.028f,.031f,Ink);
                a.Beam(At(-.305f,-.128f,.282f),At(-.167f,-.142f,.315f),.029f,.032f,Ink);
                a.Box(At(-.161f,-.141f,.315f),At(.091f,.045f,.051f),DarkRubber,.022f);
            }),At(0,.54f,.015f));
            pack=Put(chest,Cached("Utility pack",a=>{
                a.Box(At(0,.011f,-.238f),At(.438f,.51f,.185f),Ink,.048f);
                a.Box(At(0,.01f,-.333f),At(.372f,.419f,.052f),Steel,.024f);
                a.Box(At(0,.057f,-.372f),At(.22f,.061f,.033f),Lit(Mint));
                a.Box(At(0,.057f,-.372f),At(.065f,.227f,.033f),Lit(Mint));
                for(int i=-1;i<=1;i+=2) {
                    a.Box(At(i*.162f,.011f,-.371f),At(.045f,.41f,.046f),Cloth,.011f);
                    a.Box(At(i*.202f,-.186f,.193f),At(.1f,.157f,.074f),Cloth,.018f);
                    a.Box(At(i*.202f,-.149f,.228f),At(.093f,.057f,.023f),Trim,.009f);
                }
                a.Tube(At(-.145f,.2f,-.29f),At(-.147f,.526f,-.296f),.014f,.009f,Ink);
                a.Box(At(0,-.139f,-.368f),At(.249f,.055f,.039f),Ink,.01f);
                a.Box(At(0,-.252f,0),At(.591f,.079f,.447f),DarkRubber,.021f);
                a.Box(At(0,-.242f,.215f),At(.157f,.089f,.031f),Gold,.019f);
            }));
            defaultHead=head.GetComponent<MeshFilter>().sharedMesh;
            defaultPack=pack.GetComponent<MeshFilter>().sharedMesh;
            gun=Child(chest,"Long gun");
            gun.localScale=V.one*1.47f;
            burst=Child(gun,"Muzzle");
            plume=new MuzzleBloom(burst);
            shadow=FlareBatch.Contact(Root,"Ranger shadow",.78f,.69f);
            signal=Put(Root,Cached("Rescue sign",a=>{
                a.Box(V.zero,At(.33f,.11f,.11f),Lit(Mint),.023f);
                a.Box(V.zero,At(.11f,.33f,.11f),Lit(Mint),.023f);
            }),default,false);
            for(int i=0;i<2;i++) {
                thigh[i]=Put(Root,Cached("Trousers",a=>{
                    a.Tube(V.zero,V.forward,.139f,.123f,Cloth,10);
                    a.Tube(V.forward*.48f,V.forward*.62f,.142f,.145f,Steel);
                }));
                shin[i]=Put(Root,Cached("Greave",a=>{
                    a.Tube(V.zero,V.forward,.119f,.094f,Ink,9);
                    a.Round(V.zero,.128f,Trim);
                    a.Tube(V.forward*.56f,V.forward*.72f,.121f,.128f,DarkRubber);
                }));
                boot[i]=Put(Root,Cached("Boot",a=>{
                    a.Box(At(0,.011f,.038f),At(.235f,.195f,.331f),Cloth,.047f);
                    a.Box(At(0,-.086f,.035f),At(.243f,.057f,.341f),DarkRubber,.015f);
                    a.Box(At(0,.017f,.131f),At(.221f,.14f,.168f),Steel,.033f);
                    for(int j=-1;j<=1;j++) {
                        a.Box(At(0,-.115f,.046f+j*.101f),At(.221f,.015f,.051f),0x2d3848,.004f);
                        a.Box(At(0,.097f,.031f+j*.037f),At(.154f,.019f,.021f),Trim,.005f);
                    }
                    a.Box(At(0,.058f,-.109f),At(.163f,.054f,.037f),Gold,.008f);
                }));
                upper[i]=Put(chest,Cached("Sleeve",a=>{
                    a.Tube(V.zero,V.forward,.149f,.115f,Steel);
                    a.Round(V.zero,.148f,Cloth,10);
                    a.Tube(V.forward*.23f,V.forward*.41f,.147f,.142f,Cream);
                }));
                lower[i]=Put(chest,Cached("Bracer",a=>{
                    a.Tube(V.zero,V.forward,.118f,.077f,Cloth);
                    a.Tube(V.forward*.45f,V.forward*.8f,.107f,.097f,Ink,9);
                    a.Tube(V.forward*.66f,V.forward*.756f,.109f,.108f,Lit(Mint),9);
                }));
                hand[i]=Put(chest,Cached("Gauntlet",a=>{
                    a.Ball(V.zero,At(.081f,.093f,.104f),DarkRubber);
                    for(int k=0;k<3;k++) a.Box(At(0,-.024f+k*.031f,.076f),At(.128f,.026f,.065f),Cloth,.012f);
                }));
            }
            defaultSleeve=upper[0].GetComponent<MeshFilter>().sharedMesh;
            defaultBracer=lower[0].GetComponent<MeshFilter>().sharedMesh;
            defaultShin=shin[0].GetComponent<MeshFilter>().sharedMesh;
            Root.gameObject.SetActive(false);
        }
        void Dress(int skin,int weapon,int mod,int role,FieldKit kit) {
            int suit=kit.Suit;
            int uniform=skin+6*role+24*suit;
            if(marks!=uniform) {
                marks=uniform;
                head.GetComponent<MeshFilter>().sharedMesh=role==0?defaultHead:Portrait(role);
                WearSuit(suit,role);
                if(outfit) {outfit.gameObject.SetActive(false);Object.Destroy(outfit.gameObject);}
                int dye=skin==0?(role==0?TeamColors[seat%4]:role==1?0x995032:role==2?0x8f2540:0x684395):GearMesh.Paint[skin];
                outfit=Put(chest,suit!=0?Uniform.Jacket(suit,role):Cached("Jacket "+dye+"-"+role,a=>{
                    if(role>0) { Coat(a,role,dye);return; }
                    a.Box(V.zero,At(.535f,.602f,.408f),Fabric(dye),.081f);
                    a.Tube(V.up*.214f,V.up*.329f,.29f,.261f,Fabric(Red),18);
                    a.Box(At(0,.071f,.187f),At(.426f,.334f,.114f),Cloth,.041f);
                    for(int s=-1;s<=1;s+=2) {
                        a.Box(At(s*.194f,.104f,.173f),At(.066f,.301f,.12f),Trim,.025f,0,0,-s*14);
                        a.Box(At(s*.181f,.171f,.234f),At(.069f,.056f,.04f),Gold,.013f);
                    }
                    a.Star(At(0,.081f,.25f),.099f,Lit(Gold));
                    a.Box(At(-.15f,.178f,-.162f),At(.147f,.243f,.16f),Red,.045f,22,0,25);
                }));
                lastWeapon=-1;
            }
            int code=weapon*4+mod+kit.Variant(weapon)*16;
            if(lastWeapon==code) return;
            lastWeapon=code;
            if(model) {model.gameObject.SetActive(false);Object.Destroy(model.gameObject);}
            model=Child(gun,"Equipment");
            GearMesh.Mount(model,weapon,skin,mod,Part.Frame,false,role,kit);
            for(Part part=Part.Mechanic;part<=Part.Accessory;part++)
                if(GearMesh.HasPart(Data.Loadouts[role,weapon],part))
                    GearMesh.Mount(model,weapon,skin,mod,part,false,role,kit);
            mechanism=GearMesh.Mount(model,weapon,skin,mod,Part.Slide,false,role,kit);
            magazine=GearMesh.Mount(model,weapon,skin,mod,Part.Feed,false,role,kit);
            loader=default; shotAge=1;shotStep=0;
            parts.Clear();
            coverage=-1;
        }
        // A teammate can cross the sight with their barrel even when their head
        // is beside the camera. Test the short stretch just ahead of the eye too.
        float Clearance(V point)
        {
            float gap=Mathf.Min(V.Distance(point,head.position)-.41f,V.Distance(point,chest.position)-.43f);
            if(!model.gameObject.activeSelf) return gap;
            var grip=gun.position;
            var barrel=burst.position-grip;
            float t=Mathf.Clamp01(V.Dot(point-grip,barrel)/Mathf.Max(.001f,barrel.sqrMagnitude));
            return Mathf.Min(gap,V.Distance(point,grip+t*barrel)-.17f);
        }
        public bool ClearSight(Transform camera,bool friendly=true)
        {
            V eye=camera.position;
            int next=16;
            if(friendly && (eye-chest.position).sqrMagnitude<16) {
                float gap=Mathf.Min(Clearance(eye),Clearance(eye+camera.forward*.72f));
                next=Mathf.RoundToInt(Mathf.SmoothStep(2,16,(gap-.07f)/.74f));
            }
            if(next!=coverage) {
                coverage=next;
                if(parts.Count==0) Root.GetComponentsInChildren(true,parts);
                tint.SetColor("_BaseColor",new Color(1,1,1,coverage/16f));
                tint.SetColor("_SquadRim",side<0?Color.clear:side==0?new Color(1,.05f,.026f,.84f):new Color(.04f,.48f,1,.87f));
                foreach(var part in parts)
                    if(part && part.transform!=signal && part.transform!=shadow) part.SetPropertyBlock(coverage==16 && side<0?null:tint);
            }
            return coverage<=3;
        }
        static void Limb(Transform piece,V a,V b)
        {
            V axis=b-a;
            piece.localPosition=a;piece.localScale=At(1,1,axis.magnitude);
            piece.localRotation=Quaternion.LookRotation(axis,Mathf.Abs(axis.normalized.y)>.97f?V.forward:V.up);
        }
        public void Hide() {strokeLight?.Hide();Root.gameObject.SetActive(false);shotAge=1;stagger=motion=down=reviving=air=lean=cut=0;lastWound=0;loader=default;}
        public void Swing(int step) {
            cutStep=step;cut=1;
            startStrike=new Strike.Pose(gun.localPosition,gun.localRotation);
        }
        public V Fire(int id,int step) {
            shotAge=0;shotStep=step;
            if(id==4) burst.localPosition=Armory.Muzzle(id,0,step+1);
            return burst.position;
        }
        public void Pose(Player p,float dt,float t,bool display=false,Court field=null,
                         RemotePose previous=default,float blend=1)
        {
            bool fresh=!Root.gameObject.activeSelf || p.Life!=life;
            life=p.Life;
            Team(field!=null?p.Side:-1);
            Root.gameObject.SetActive(true);
            int g=p.Gun;
            int mod=(p.Mods>>(2*g))&3;
            Dress(p.Skin,g,mod,p.Role,p.Kit);
            burst.localPosition=Armory.Muzzle(p.Weapon,mod,p.Weapon==4?shotStep+1:p.Shots);
            V pos=display?V.zero:XZ(p.At,p.Height);
            float heading=p.Yaw;
            if(field!=null && !fresh && previous.Life==p.Life && blend<1) {
                V start=XZ(previous.At,previous.Y);
                V guess=V.Lerp(start,pos,blend);
                if((pos-start).sqrMagnitude<25 && field.Support(new Point(guess.x,guess.z),guess.y,
                    p.Crouched?Data.LowHeight:Data.StandHeight,0,out _,out _)) pos=guess;
                heading=Mathf.LerpAngle(previous.Heading,heading,blend);
            }
            float rate=fresh || field!=null?1:1-Mathf.Exp(-dt*27);
            V from=fresh?pos:Root.localPosition;
            Root.localPosition=V.Lerp(from,pos,rate);
            if(fresh) {last=pos;turn=heading;crouch=p.Crouched?1:0;impact=motion=0;lastWound=0;}
            float speed=(Root.localPosition-last).magnitude/Mathf.Max(dt,.001f);
            last=Root.localPosition;
            motion=Mathf.Lerp(motion,Mathf.Clamp01(speed*.28f),dt*11);
            lean=Mathf.Lerp(lean,p.Dash>0?1:0,dt*17);
            turn=Mathf.LerpAngle(turn,heading,rate);
            Root.localRotation=Quaternion.Euler(0,turn,0);
            if(lastWound<p.LastHit) stagger=1;
            lastWound=p.LastHit;
            stagger=Mathf.MoveTowards(stagger,0,dt*6);
            down=Mathf.MoveTowards(down,p.Hp<=0?1:0,dt*5);
            reviving=Mathf.MoveTowards(reviving,p.Revive>0 && p.Hp>0?1:0,dt*6);
            air=Mathf.Lerp(air,p.Grounded?0:1,dt*14);
            crouch=Mathf.MoveTowards(crouch,p.Crouched?1:0,dt*9);
            impact=Mathf.MoveTowards(impact,p.Landing>4?1:0,dt*15);
            cycle+=dt*(7+Mathf.Clamp(speed,0,11));
            float pace=Mathf.Sin(cycle)*motion*(1-down-reviving);
            float breath=.012f*Mathf.Sin(3.4f*t+seat);
            float kneel=Mathf.Max(Mathf.Max(down,reviving*.74f),crouch);
            float height=1.097f+breath+.059f*Mathf.Abs(pace)-.18f*lean-.56f*kneel-.074f*impact;
            chest.localPosition=At(0,height,0);
            chest.localRotation=Quaternion.Euler(5+lean*18+down*49+reviving*17-stagger*16,
                2*pace,-pace*3-stagger*7);
            head.localRotation=Quaternion.Euler(-p.Pitch*.65f-5+down*11,display?17:0,-2+stagger*8);
            int rig=p.Weapon==8?1:g;
            loader.Step(rig,p.Reload,dt);
            float load=loader.Tilt;
            var shot=ShotMotion.Sample(p.Weapon,shotStep,shotAge,p.Sustained);
            shot.Cycle(mechanism);
            V rest=g==0?At(-.037f,-.084f,-.01f):At(-.033f,-.043f,.217f);
            if(rig==2) rest+=mechanism.localPosition;
            V offHand=loader.MoveFeed(magazine,rig,p.Weapon==3?3:mod,rest,out var rotation);
            gun.localPosition=At(.156f,.142f+load*.014f,.508f)+shot.Grip;
            gun.localRotation=Quaternion.Euler(At(-p.Pitch*.72f+8+load*18+reviving*26-(display?17:0),
                -7-load*34+(display?-31:0),-6-load*28)+shot.Angles);
            if(p.Role==1) {
                gun.localPosition+=At(.025f,-.055f,-.023f);
                chest.localRotation*=Quaternion.Euler(-3,7,0);
            }
            if(p.Role==3 && p.Aiming) {
                gun.localPosition+=At(-.07f,.11f,-.05f);
                head.localRotation*=Quaternion.Euler(6,5,-11);
            }
            if(!p.Melee || p.Parry>0 || p.Stagger>0 || p.Hp<=0 || reviving>=.83f ||
               (p.Weapon==6)!=(cutStep==0)) cut=0;
            if(cut<=0) strokeLight?.Hide();
            if(p.Melee) {
                float guard=p.Parry>0?1:0, miss=p.Stagger>0?1:0;
                var stance=new Strike.Pose(At(.165f,.047f+guard*.2f-miss*.16f,.38f),
                    At(-38+guard*31+miss*62-p.Pitch*.38f,-14-guard*54,-11));
                var strike=stance;
                if(cut>0) {
                    float phase=1-cut;
                    strike=Strike.Sample(cutStep,phase,startStrike,stance,true,p.Pitch);
                    if(cutStep>0) {
                        if(strokeLight==null) strokeLight=new BladeStroke(Root.parent);
                        if(cut==1) strokeLight.Begin(cutStep,Root.position+V.up*(p.Eye-p.Height),
                            Quaternion.Euler(-p.Pitch,p.Yaw,0),Strike.Reach(p),true);
                        strokeLight.Draw(phase);
                    }
                    float twist=Mathf.Sin(phase*Mathf.PI)*(cutStep==2?1:-1);
                    chest.localRotation*=Quaternion.Euler((cutStep==0 || cutStep==3?19:7)*Mathf.Abs(twist),twist*19,0);
                    cut=Mathf.MoveTowards(cut,0,dt/Strike.Duration(cutStep,p));
                }
                gun.localPosition=strike.Position;
                gun.localRotation=strike.Rotation;
                offHand=At(-.026f,-.011f,p.Weapon==6?.203f:-.105f);
                chest.localRotation*=Quaternion.Euler(16*miss,0,9*miss);
            }
            model.gameObject.SetActive(p.Hp>0 && reviving<.83f);
            if(p.Melee || !model.gameObject.activeSelf || coverage>0 && coverage<=3) plume.Hide();
            else plume.Draw(p.Weapon,p.Shots,shot.Flash,0,.77f);
            shotAge=Mathf.Min(1,shotAge+dt);
            for(int i=0;i<2;++i) {
                int side=2*i-1;
                float walk=side*pace;
                V foot=At(side*(.169f+.119f*kneel),.13f+Mathf.Max(0,side*Mathf.Cos(cycle))*.146f*motion+
                    air*(i==1?.261f:.06f)*(1-crouch),walk*.286f+side*.07f-.344f*kneel);
                V hip=At(.163f*side,height-.206f,0);
                V knee=V.Lerp(foot,hip,.55f)+At(side*.02f,-.08f*kneel,.093f+.221f*kneel+Mathf.Abs(walk)*.093f);
                if(kneel>0) knee.y=Mathf.Lerp(knee.y,.139f,kneel);
                Limb(thigh[i],hip,knee);Limb(shin[i],knee,foot);
                boot[i].localPosition=foot;
                boot[i].localRotation=Quaternion.Euler(walk*16+58*kneel,side*7,0);
                V shoulder=At(side*.285f,.16f,0);
                V grip=i==1?(p.Melee?At(.021f,0,.025f):At(.018f,-.066f,-.038f)):offHand;
                V wrist=gun.localPosition+gun.localRotation*(grip*1.47f);
                wrist=V.Lerp(wrist,At(side*.245f,-.327f,.432f),Mathf.Max(down,reviving));
                V elbow=V.Lerp(shoulder,wrist,.49f)+At(side*.122f,-.228f,-.054f);
                Limb(upper[i],shoulder,elbow);Limb(lower[i],elbow,wrist);
                hand[i].localPosition=wrist;hand[i].localRotation=i==0?gun.localRotation*rotation:gun.localRotation;
            }
            float ground=0;
            if(field!=null) field.Support(new Point(pos.x,pos.z),pos.y,Data.LowHeight,0,out ground,out _);
            shadow.localPosition=V.up*(.024f+ground-Root.localPosition.y);
            shadow.gameObject.SetActive(!display);
            signal.gameObject.SetActive(p.Hp<=0);
            signal.localPosition=V.up*(1.57f+breath*4);
            signal.localRotation=Quaternion.Euler(0,t*70,0);
        }
    }
}
