using UnityEngine;
using static Ac.Remix.Art;
using V = UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class Flock
    {
        public readonly Transform Root;
        readonly Transform eyes,puppet,depth, body, head, legsA, legsB, shadow, cue, dizzy;
        readonly MeshRenderer[] renderers;
        readonly MaterialPropertyBlock tint = new MaterialPropertyBlock();
        readonly Breed kind;
        readonly BossRig boss;
        readonly WormRig worm;
        int lastTone, lastCoverage=16;
        public void Plates(State s) => boss?.Plates(s);
        public void ShowShadow(bool on) => shadow.gameObject.SetActive(on);
        public bool CloseToCamera => lastCoverage<8 || depth && depth.localScale.z<.6f;
        public int Id { get; private set; }
        public Breed Kind => kind;
        public V AimPoint => boss!=null || worm!=null ? head.position : Root.position + V.up * (Root.localScale.x * .91f);
        public Flock(Transform parent, Breed breed, int map)
        {
            kind = breed;
            Root = Child(parent, "Flock • " + kind);
            // A close-range boss can extend its snout beyond the player's eye.
            // Tuck it along the horizontal line of sight without moving its
            // footprint, shield nodes, guide model or telegraphs.
            if(kind==Breed.Boss && map<12) depth=Child(Root,"Close stance");
            puppet = Child(depth?depth:Root,"Puppet");
            int wool=Woolly(kind==Breed.Runner?0xffb23e:kind==Breed.Spitter?0x95f692:
                kind==Breed.Tank?0x8db0cf:kind==Breed.Boss?0xfaf1cd:0xfffaf2);
            if(kind==Breed.Boss && map>=12) {
                worm=new WormRig(puppet,map);
                body=head=worm.Head;
            } else if(kind==Breed.Boss) {
                boss=new BossRig(puppet,map);
                body=boss.Body;head=boss.Head;
            } else if(kind>=Breed.Copper) {
                int n=(int)kind-(int)Breed.Copper;
                body=Put(puppet,Cached("Boar haunches "+n,a=>Boar.Torso(a,n)));
                head=Put(body,Cached("Boar mask "+n,a=>Boar.Face(a,n,false)),At(0,.056f,.48f));
                legsA=Put(puppet,Cached("Trotters L",a=>Boar.Feet(a,1)));
                legsB=Put(puppet,Cached("Trotters R",a=>Boar.Feet(a,-1)));
            } else {
                body = Put(puppet, Cached("Fleece "+kind, a => {
                    a.Ball(V.zero, At(.62f,.55f,.69f),wool,11,7);
                    for (int i=0;i<13;++i)
                    {
                        var p = Radius(i*360/13f,.48f);
                        a.Ball(p+V.up*(.08f*Mathf.Sin(3*i)),At(.255f,.34f,.28f),wool,7,5);
                    }
                    for (int i=0;i<8;++i) a.Round(Radius(i*45,.29f)+V.up*.35f,.26f,wool,7);
                    a.Round(At(0,.08f,-.76f),.17f,Cream,7);
                    a.Ball(At(0,-.085f,.44f),At(.65f,.45f,.4f),Fabric(Red));
                    a.Box(At(0,-.4f,.61f),At(.24f,.24f,.16f),Gold,.05f);
                    a.Box(At(0,-.45f,.71f),At(.12f,.04f,.05f),Brown);
                    if (kind == Breed.Tank)
                    {
                        for (int j=-1;j<=1;j+=2) {
                            a.Box(At(j*.58f,.28f,-.12f),At(.49f,.42f,.92f),Ink,.12f,0,0,-j*15);
                            a.Box(At(j*.61f,.33f,-.12f),At(.51f,.33f,.8f),Metallic(0x667fa1),.08f,0,0,-j*15);
                            for(int k=-1;k<=1;++k) a.Tube(At(j*.71f,.44f,k*.23f-.12f),At(j*.88f,.77f,k*.23f-.12f),.116f,0,Gold,6);
                        }
                    }
                }));
                head = Put(body, Cached("Scowl "+kind,
                    a => Face(a,kind,wool)),At(0,.13f,.57f));
                for (int i=0;i<2;++i)
                {
                    int n=i;
                    var t = Put(puppet,Cached("Hooves "+i,a=>{
                        for (int j=-1;j<=1;j+=2)
                        {
                            var p=At(j*.33f,0,(n==0?1:-1)*j*.36f);
                            a.Tube(p,p+V.down*.4f,.14f,.087f,0x57313a,7);
                            a.Box(p+At(0,-.4f,.028f),At(.19f,.19f,.24f),Lacquer(Ink),.04f);
                            a.Box(p+At(0,-.405f,.136f),At(.017f,.122f,.033f),0x100f26,.005f);
                            if(kind==Breed.Tank || kind==Breed.Ram)
                                a.Tube(p-V.up*.21f,p-V.up*.282f,.129f,.13f,Metallic(Gold));
                        }
                    }));
                    if(i==0) legsA=t; else legsB=t;
                }
            }
            if(worm==null && !(boss!=null && map==5)) {
                bool king=boss!=null && map>=6;
                bool pig=king || kind>=Breed.Copper;
                if(pig) eyes=Put(head,Cached(king?"Royal eyes":"Boar eyes",a=>Boar.Eyes(a,king)),default,false);
                else eyes=Put(head,Cached("Flock eyes",Eyes),default,false);
                gazeHeight=pig?.066f:.052f;
            }
            renderers=puppet.GetComponentsInChildren<MeshRenderer>(true);
            shadow=FlareBatch.Contact(Root,"Hoof shadow",1.23f,1.36f);
            cue=Put(Root,Cached("Rush line",a=>{
                for(int i=-1;i<=1;i+=2) a.Box(At(i*.76f,0,.5f),At(.08f,.025f,1),Lit(0xff3923));
                for(int i=0;i<6;++i)
                {
                    float z=.04f+i*.16f;
                    a.Tri(At(-.5f,0,z), At(.5f,0,z), At(0,0,z+.08f),V.up,Lit(0xff8840));
                }
            }),V.up*.047f,false);
            dizzy=Put(Root,Cached("Dizzy stars",a=>{
                for(int i=0;i<3;i++) a.Star(Radius(i*120,.57f),.21f,Lit(Gold));
            }),V.up*1.94f,false);
            cue.gameObject.SetActive(false); dizzy.gameObject.SetActive(false);
        }
        static void Eyes(Art a)
        {
            for(int j=-1;j<=1;j+=2) {
                a.Ball(At(j*.182f,.052f,.353f),At(.18f,.172f,.094f),Ink,10,6);
                a.Ball(At(j*.182f,.058f,.379f),At(.158f,.145f,.097f),Lit(0xfff9dc),10,7);
                a.Ball(At(j*.14f,.027f,.463f),At(.077f,.091f,.028f),Lit(0xeb3929),9,6);
                a.Ball(At(j*.14f,.027f,.482f),At(.045f,.065f,.018f),Lacquer(Ink),12,7);
                a.Round(At(j*.14f-.018f,.062f,.497f),.019f,Lit(0xffffff),8);
                a.Round(At(j*.14f+.021f,.005f,.499f),.008f,Lit(0xffe492),6);
            }
        }

        // Scale both eyes about the sockets, even when a scaled head is
        // reparented for guide display or the puppet leans under a blow.
        readonly float gazeHeight;
        void Expression(Sheep s,float t,bool wind,bool dazed,bool frozen)
        {
            if(!eyes) return;
            float beat=Mathf.Repeat(t*.31f+s.Id*.381966f,1);
            float blink=1-Mathf.SmoothStep(0,1,Mathf.Abs(beat-.62f)*40);
            float open=wind?.58f:dazed?.43f:s.Intent==Intent.Cast?1.13f:frozen?1:1-.93f*blink;
            open=Mathf.Lerp(open,.19f,Mathf.SmoothStep(0,1,flinch));
            eyes.localScale=At(1,open,1);
            eyes.localPosition=V.up*((1-open)*gazeHeight);
        }

        static void Face(Art a, Breed kind, int wool)
        {
            const int face = 0x43293b, muzzle = 0xad5b5e;
            bool large = kind == Breed.Ram;
            for (int j=-1;j<=1;j+=2)
            {
                a.Ball(At(j*.49f,.07f,.05f),At(.29f,.128f,.093f),face,9,5,j*18);
                a.Ball(At(j*.54f,.07f,.109f),At(.16f,.084f,.049f),0xff948a,9,5,j*18);
                if (kind == Breed.Spitter || kind == Breed.Runner || kind==Breed.Boss) continue;
                float scale=large?1.21f:.77f;
                V Horn(float k)
                {
                    float t=k*.58f-.29f;
                    return At(j*(.42f+scale*(.115f+k*.014f)),.14f+scale*(.34f-k*.018f)*Mathf.Cos(t),
                              .066f+scale*(.31f-k*.015f)*Mathf.Sin(t));
                }
                a.Sweep(30,10,t=>Horn(t*10),t=>scale*(.15f-.13f*t)*(1+.046f*Mathf.Cos(20*Mathf.PI*t)),
                    k=>C(k%3==0?(large?0xdb762d:0xba7c48):large?0xffbe33:0xffd996));
            }
            a.Ball(V.zero,At(.48f,.51f,.4f),SkinTone(face),20,12);
            a.Ball(At(0,-.20f,.29f),At(.336f,.24f,.196f),SkinTone(muzzle),18,10);
            a.Ball(At(0,-.304f,.441f),At(.2f,.089f,.046f),Ink);
            for(int j=-1;j<=1;j+=2)
            {
                a.Box(At(.049f*j,-.28f,.485f),At(.083f,.113f,.031f),Cream,.009f,0,0,j*4);
                a.Ball(At(.076f*j,-.173f,.472f),At(.045f,.024f,.013f),Lacquer(face),9,5,12*j);
                for(int k=0;k<3;k++) {
                    float x=.146f+(k==1?.048f:0),y=-.206f+k*.033f;
                    float z=.29f+.196f*Mathf.Sqrt(1-(x*x)/(.336f*.336f)-(y+.2f)*(y+.2f)/(.24f*.24f));
                    a.Round(At(j*x,y,z-.003f),.011f,0x763748,6);
                }
                a.Box(At(j*.178f,.166f,.454f),At(.409f,.11f,.123f),Ink,.025f,0,0,j*23);
                a.Box(At(j*.177f,.195f,.495f),At(.356f,.036f,.057f),kind==Breed.Spitter?Mint:Red,.012f,0,0,j*23);
                a.Ball(At(j*.32f,-.096f,.344f),At(.06f,.03f,.014f),0xee6f6c,7,4);
            }
            for (int i=-2;i<=2;i++) a.Round(At(i*.14f,.392f-.027f*i*i,.19f),.157f,wool);
            if (kind==Breed.Runner)
                for(int i=-1;i<=1;++i) a.Tube(At(.16f*i,.37f,0),At(.3f*i,.79f,-.24f),.15f,0,Red);
            if (kind==Breed.Spitter)
                for(int j=-1;j<=1;j+=2) a.Round(At(.32f*j,.39f,.02f),.143f,0x87249b);
        }
        public void Place(Sheep s, float dt, float t, bool hero = false, V? eye = null, Herd snap=null)
        {
            bool fresh = Id != s.Id || !Root.gameObject.activeSelf;
            if(fresh) ResetReaction();
            Id = s.Id;
            Root.gameObject.SetActive(true);
            var target = XZ(s.At);
            var r = Quaternion.Euler(0,s.Yaw,0);
            float blend = fresh || hero || (boss!=null && (s.Flags&16)!=0) ? 1 : 1-Mathf.Exp(-dt*32);
            Root.position=V.Lerp(Root.position,target,blend);
            Root.rotation=Quaternion.Slerp(Root.rotation,r,blend);
            float scale = worm!=null?1:boss==null?s.Radius/.7f:2*s.Radius/boss.Shape.Radius;
            Root.localScale=V.one*scale;
            if(depth) CloseStance(s.Radius,eye);
            Recoil(dt);
            Trait(s.Elite,t);
            bool frozen=(s.Flags&64)!=0;
            bool wind=!frozen && s.Intent==Intent.Windup, dazed=s.Intent==Intent.Dizzy;
            Expression(s,t,wind,dazed,frozen);
            float stride=hero?.21f:dazed||frozen?0:wind?.45f:1;
            float cycle=t*(hero?3:wind?39:s.Intent==Intent.Rush?26:13)+s.Id*.31f;
            float kick=Mathf.Sin(cycle)*stride;
            if(worm!=null) {
                worm.Drive(s,t,hero,fresh,blend,snap,eye);
                dizzy.localPosition=V.up*2.56f;
                if(!hero) ShowShadow(s.Intent!=Intent.Burrow);
            } else if(boss!=null) {
                boss.Drive(s,t,hero,wind,dazed,kick);
                shadow.localScale=At(boss.Shape.Radius*.66f,1,.99f);
                dizzy.localPosition=V.up*(boss.Shape.FaceY*.5f+1.12f);
            } else {
                bool cast=s.Intent==Intent.Cast;
                float lift=s.Intent==Intent.Leap?Mathf.Sin(s.Timer*Mathf.Deg2Rad*6)*2.15f/scale:0;
                float bounce=lift+Mathf.Abs(kick)*.108f-(wind || cast?.14f:0);
                body.localPosition=At(0,.78f+bounce,0);
                body.localRotation=Quaternion.Euler(dazed?16:wind?10:kick*4,0,dazed?Mathf.Sin(t*6)*24:2*kick);
                head.localRotation=Quaternion.Euler(cast?-24:wind?27:hero?-4:Mathf.Sin(cycle-.4f)*7,hero?Mathf.Sin(t)*6:0,hero?-8:0);
                legsA.localPosition=legsB.localPosition=V.up*(.48f+bounce*.7f+lift*.3f);
                legsA.localRotation=Quaternion.Euler(kick*36,0,0); legsB.localRotation=Quaternion.Euler(-kick*36,0,0);
                shadow.localScale=V.one*(1-Mathf.Abs(kick)*.075f-Mathf.Clamp01(lift)*.33f);
            }
            cue.gameObject.SetActive(wind);
            if (wind) cue.localScale=At(1,1,Mathf.Min(27,kind==Breed.Boss?26:15)/scale);
            dizzy.gameObject.SetActive(dazed);
            if (dazed) dizzy.localRotation=Quaternion.Euler(0,t*127,0);
            // Rush and dash paths can overlap a player. Fade the *whole*
            // puppet at contact, including the forward-projecting face.
            // Guide and menu cameras always render solid models.
            int coverage=16;
            if(eye.HasValue && (Root.position-eye.Value).sqrMagnitude<25) {
                float clearance=Mathf.Min(V.Distance(body.position,eye.Value)-.79f*scale,
                    V.Distance(head.position,eye.Value)-.57f*scale);
                if(worm!=null) clearance=Mathf.Min(clearance,V.Distance(head.position,eye.Value)-
                    (s.BossId==13?2.05f:1.83f));
                if(boss!=null) {
                    float gap=(new Vector2(Root.position.x-eye.Value.x,Root.position.z-eye.Value.z)).magnitude;
                    clearance=gap-s.Radius*.84f-.23f;
                    coverage=Mathf.RoundToInt(Mathf.SmoothStep(3,16,(clearance+.22f)/.67f));
                } else coverage=Mathf.RoundToInt(Mathf.SmoothStep(3,16,(clearance+.08f)/.96f));
            }
            bool struck=flinch>.75f || (s.Flags&1)!=0 && !Retiring;
            int tone=wind?2:(s.Flags&16)!=0?4:struck?1:(s.Flags&66)!=0?3:(s.Flags&4)!=0?2:s.Elite>0?5:0;
            if (tone!=lastTone || coverage!=lastCoverage) {
                lastTone=tone;
                lastCoverage=coverage;
                var color=tone==1?(boss!=null?new Color(1.32f,1.19f,1.16f):new Color(1.68f,1.44f,1.34f)):
                    tone==2?new Color(1.45f,.62f,.48f):
                    tone==3?new Color(.47f,1.2f,1.5f):tone==4?new Color(.53f,.83f,1.5f):tone==5?new Color(1.52f,.92f,.49f):Color.white;
                color.a=coverage/16f;
                tint.SetColor("_BaseColor",color);
                foreach(var mr in renderers) mr.SetPropertyBlock(tint);
            }
        }
    }
}
