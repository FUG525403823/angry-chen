using System;
using System.Collections.Generic;
using UnityEngine;
using static Ac.Remix.Art;
using V = UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class RemixGame
    {
        Sample pose;
        Armory weapon;
        SignatureView signature;
        readonly Squad[] allies = new Squad[8];
        readonly Transform[] danger = new Transform[28];
        readonly Dictionary<int,Flock> sheep = new Dictionary<int,Flock>();
        readonly Stack<Flock>[] pool = new Stack<Flock>[(int)Breed.Iridium+1];
        readonly List<int> gone = new List<int>();
        Transform arenaRoot, actors, ping;
        V feet, dashDir, correction;
        float kick, swayClock, localDash, shotTime;
        uint resetOn;
        int predictedLife;
        int poolMap=-1,poolBoss=-1;
        readonly V[] frameDelta = new V[128];
        readonly uint[] frameId = new uint[128];
        readonly Contacts contacts=new Contacts();
        V delta;
        float bump;
        int shotsPredicted;
        public V Feet => feet;
        AimMotion aim;
        public float AimSpread => aim.Cone;
        public bool Inspecting => weapon.Inspecting;
        public Sample Pose => pose;
        public bool TryPoint(int id, out V p)
        {
            if (sheep.TryGetValue(id,out var model)) { p=model.AimPoint; return true; }
            p=default; return false;
        }

        void SetupView()
        {
            arenaRoot=Child(transform,"Field");
            for(int i=0;i<pool.Length;i++) pool[i]=new Stack<Flock>();
            for(int i=0;i<allies.Length;i++) allies[i]=new Squad(arenaRoot,i);
            weapon=new Armory(view.transform,arenaRoot,audioRig);
            signature=new SignatureView(arenaRoot,audioRig);
            combatLight=new CombatLight(arenaRoot);
            ping=Put(arenaRoot,Cached("Ping",a=>{
                a.Ring(V.up*.05f,1,.11f,Lit(Mint),24,true);
                a.Tube(V.up*1.83f,V.up*1.27f,.25f,0,Lit(Mint),4);
                a.Tube(V.up*1.83f,V.up*2.35f,.25f,0,Lit(Cream),4);
            }),default,false);
            ResetView();
        }
        void ResetView()
        {
            weapon.Reset();
            Array.Clear(strides,0,strides.Length);
            signature.Reset();
            ResetImpacts();
            supplyUntil=0;
            arenaRoot.gameObject.SetActive(false);
            // Pool between waves as well as between spawns. A new boss type
            // can take over without a map transition.
            foreach(var m in sheep.Values) {
                m.Root.gameObject.SetActive(false);
                pool[(int)m.Kind].Push(m);
            }
            sheep.Clear();
            if(session==null || poolBoss!=session.State.BossId) {
                var leaders=pool[(int)Breed.Boss];
                while(leaders.Count>0) Destroy(leaders.Pop().Root.gameObject);
                poolBoss=session==null?-1:session.State.BossId;
            }
            if(session==null || poolMap!=session.State.Map) {
                foreach(var q in pool) q.Clear();
                if (actors) Destroy(actors.gameObject);
                actors=Child(arenaRoot,"Flock");
                poolMap=session==null?-1:session.State.Map;
            }
            foreach (var t in allies) t.Hide();
            foreach (var p in pops) if(p.Mesh) p.Mesh.gameObject.SetActive(false);
            HideAll(danger);
            HideAll(incoming);
            HideAll(missiles);
            ping.gameObject.SetActive(false);
            HideAll(weak); HideAll(flights); HideAll(bottles); HideAll(dots); HideAll(guards);
            HideAll(lockers); HideAll(drops); HideAll(caches);
            if(bottle) bottle.gameObject.SetActive(false);
            if(cart) cart.gameObject.SetActive(false);
            if(objective) objective.gameObject.SetActive(false);
            predictedLife=0;
            resetOn=0;
            kick=localDash=shotTime=bump=0;
            aim=default;
            correction=delta=V.zero;
            Array.Clear(frameId,0,frameId.Length);
        }
        void OnState(State s)
        {
            if(s.Phase!=Phase.Fight) return;
            Progress(s);
            Prepare(s);
            var p=session.Me;
            var latest=XZ(p.At);
            if(p.Bound>0) {
                localDash=0;
                delta=V.zero;
                Array.Clear(frameId,0,frameId.Length);
            }
            if (resetOn!=s.Instance || predictedLife!=p.Life)
            {
                if(s.PvP) {
                    predictedLife=p.Life;
                    weapon.Reset();weapon.Ready(p);
                    kick=bump=localDash=response=shotTime=0;
                    correction=delta=V.zero;
                    Array.Clear(frameId,0,frameId.Length);
                    pose=default;
                    ui.ClearDuelDamage();
                }
                feet=latest;
                ResetMotion(p);
                resetOn=s.Instance;
                pose.Yaw=p.Yaw; pose.Pitch=p.Pitch;
                shotsPredicted=p.Shots;
                aim=default;
                arenaRoot.gameObject.SetActive(true);
            }
            SyncMotion(p);
            V unconfirmed=delta;
            for(uint i=0;i<frameId.Length;++i) if(frameId[i]>s.Frame) unconfirmed+=frameDelta[i];
            correction=latest+unconfirmed-feet;
            if (correction.sqrMagnitude>12 || p.Hp==0 || p.Bound>0) { feet=latest; correction=V.zero; }
            if (p.Shots>shotsPredicted) {
                if(p.Shots>shotsPredicted+1 && !session.Resuming) weapon.CatchUpBrass(p,p.Shots-shotsPredicted-1);
                PredictShot();
                shotsPredicted=p.Shots;
            }
            if (p.Cooldown==0 && Clock-shotTime>.32f) shotsPredicted=p.Shots;
        }
        void PredictShot(bool predicted=false)
        {
            var p=session.Me;
            shotTime=Clock;
            if(p.Melee) {
                weapon.Fire(p,predicted,0);
                kick=Mathf.Min(3.05f,kick+.19f);
                return;
            }
            var state=session.State;
            int size=Data.Patterns[p.Weapon].Kicks.Length;
            // A snapshot names the next impulse. For an already accepted shot,
            // animate the preceding one, never advance the camera a second time.
            int step=(state.NextKick+(predicted?Mathf.Max(0,shotsPredicted-p.Shots):size-1))%size;
            weapon.Fire(p,predicted,step);
            if(predicted) aim.Predict(state,p,shotsPredicted+1,step,(pose.Held&Held.Aim)!=0);
        }
        void InputStep()
        {
            if(Testing) return;
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if(Solo) Press(Op.Pause,1);
                Show(Page.Pause);
                return;
            }
            if (!Application.isFocused || session.Resuming || proof!=null) return;
            pose.X=HeldKey(Bind.Right)-HeldKey(Bind.Left);
            pose.Z=HeldKey(Bind.Forward)-HeldKey(Bind.Back);
            if (Down(Bind.Extract) && session.State.Mode==Mode.Endless)
                Press(Op.Extract,session.Me.WantsOut?0:1);
            if (HeldKey(Bind.Crouch)>0) pose.Held|=Held.Crouch;
            if (HeldKey(Bind.Sprint)>0) pose.Held|=Held.Sprint;
            if (!session.State.PvP && HeldKey(Bind.Use)>0) pose.Held|=Held.Use;
            bool sword=session.Me.Weapon==5;
            if (!session.Me.Melee && HeldKey(Bind.Aim)>0) pose.Held|=Held.Aim;
            float sens=MouseSpeed*.01f*((pose.Held&Held.Aim)!=0?(session.Me.Weapon==7?.63f:1.24f)*AimSpeed*.01f:2.37f);
            pose.Yaw=Mathf.DeltaAngle(0,pose.Yaw+Input.GetAxisRaw("Mouse X")*sens);
            pose.Pitch=Mathf.Clamp(pose.Pitch+Input.GetAxisRaw("Mouse Y")*sens*(Invert?-1:1),-82,82);
            var p=session.Me;
            if (p.Hp<=0) return;
            if (p.Bound>0) { pose.X=pose.Z=0; localDash=0; }
            if(p.Stagger>0) {
                pose.X=pose.Z=0; pose.Held=0; localDash=0;
                return;
            }
            if(p.Parry>0) return;
            if(Down(Bind.Inspect) && localDash<=0 && !session.State.Carrying) weapon.Inspect();
            if(Down(Bind.Aim)) weapon.CancelInspect();
            if(sword && Down(Bind.Aim) && !session.State.Carrying && p.ParryLock==0) {
                Press(Op.Parry);return;
            }
            if(Down(Bind.Jump) && p.Grounded && p.Landing<=Data.LandingTicks/2 && p.Dash==0 && p.Bound==0) {
                if(session.Press(Op.Jump,pose)) BeginJump();
            }
            if (Down(Bind.Dash) && p.Grounded && !Down(Bind.Jump) && p.Bound==0 && p.DashLock==0 && localDash<=0)
            {
                Press(Op.Dash);
                dashDir=Quaternion.Euler(0,pose.Yaw,0)*(pose.X==0&&pose.Z==0?V.forward:At(pose.X,0,pose.Z).normalized);
                localDash=p.DashTicks/(float)Data.Hz;
            }
            if (session.State.Carrying) {
                if (Down(Bind.Shoot)) Press(Op.Fire);
                return;
            }
            if (Down(Bind.Shoot))
            {
                Press(Op.Fire);
                if ((p.Melee || p.Ammo[p.Gun]>0 && (p.Reload==0 || p.ShellLoad)) && p.Cooldown<=1)
                { PredictShot(true); ++shotsPredicted; }
            }
            if (HeldKey(Bind.Shoot)>0) pose.Held|=Held.Automatic;
            if (Down(Bind.Ping)) Press(Op.Ping);
            if (Down(Bind.Reload)) Press(Op.Reload);
            if (Down(Bind.Rage)) Press(Op.Rage);
            if (!session.State.PvP && Down(Bind.Tool)) Press(Op.Tool);
            if (!session.State.PvP && Down(Bind.Gadget)) ActivateGadget();
            if (Down(Bind.Next) || Input.mouseScrollDelta.y!=0)
                Press(Op.Switch,(session.SelectedGun+(Input.mouseScrollDelta.y<0?2:1))%3);
            for(int i=0;i<3;i++) if (Down(Bind.Pistol+i)) Press(Op.Switch,i);
        }
        void Predict(float dt)
        {
            var p=session.Me;
            V start=feet;
            var origin=new Point(feet.x,feet.z);
            var field=session.State.PvP?session.State.Court:null;
            if(field==null) contacts.Read(session.State,session.Herd,session.Slot,origin,localDash>0 || p.Dash>0);
            if(p.Hp<=0 || p.Bound>0 || session.Resuming) { feet=XZ(p.At); correction=V.zero; return; }
            if(p.Hp>0 && p.Stagger==0 && page==Page.Battle && !session.Resuming)
            {
                float speed=LowStance(p)?Data.Walk*Data.CrouchScale:(pose.Held&Held.Aim)!=0?Data.Walk*(p.Role==3 && p.Fury>0?1f:.68f):(pose.Held&Held.Sprint)!=0?Data.Sprint:Data.Walk;
                V dir=Quaternion.Euler(0,pose.Yaw,0)*At(pose.X,0,pose.Z).normalized;
                bool ice=session.State.Map==3 && Data.Maps[3].Special(origin.X,origin.Z);
                var change=dir*speed*p.Speed*dt*(ice?Data.IceSpeed:1f);
                if (localDash>0)
                {
                    change=dashDir*(Data.DashMeters*Data.Hz/(float)Data.DashTicks)*Mathf.Min(dt,localDash);
                    localDash=Mathf.Max(0,localDash-dt);
                }
                change+=XZ(session.State.Force)*dt;
                feet=XZ(field!=null?field.Move(origin,change.x,change.z,LowStance(p),!rising,ref predictedFeet):
                    contacts.Move(origin,change.x,change.z,dt));
                if(change.sqrMagnitude>.00001f && (feet-start).sqrMagnitude<change.sqrMagnitude*.2f &&
                    (p.Dash>0 || localDash>0)) bump=.85f;
            }
            delta+=feet-start;
            uint frame=session.Frame;
            if(frame>0 && frameId[frame%128]!=frame)
            {
                frameDelta[frame%128]=delta; frameId[frame%128]=frame; delta=V.zero;
            }
            var adj=correction*(1-Mathf.Exp(-dt*17));
            var end=new Point(feet.x,feet.z);
            var moved=XZ(field!=null?field.Move(end,adj.x,adj.z,LowStance(p),!rising,ref predictedFeet):
                contacts.Move(end,adj.x,adj.z));
            // Reconciliation must not interpolate through a wall. If a turn
            // stranded prediction on the wrong side, recover at the server pose.
            if(correction.sqrMagnitude>.36f && (moved-feet).sqrMagnitude<adj.sqrMagnitude*.01f &&
                (field!=null || Data.Maps[session.State.Map].Free(p.At.X,p.At.Z,Data.PlayerRadius-.011f))) {
                predictedFeet=p.Height;
                moved=XZ(p.At);
                correction=delta=V.zero;
                Array.Clear(frameId,0,frameId.Length);
            } else correction-=moved-feet;
            feet=moved;
            bump=Mathf.MoveTowards(bump,0,dt*5);
        }
        void OnEffect(Effect e)
        {
            float baseY=session.State.Players[e.Slot].Height;
            if(e.Kind!=Fx.Roar) audioRig.Emit(e,session.Slot,baseY);
            Notice(e);
            if(e.Kind==Fx.Damage && e.Slot==session.Slot) {ui.Hurt(e);ObserveAbility(e);}
            if(e.Kind==Fx.Snort) {
                if(e.Amount==4) LaunchGlob(e);
                if(e.Amount==2) for(int j=0;j<23;++j)
                    Particle(XZ(e.At,1.12f)+Radius(360f*j/23,1.5f),Radius(360f*j/23,9)+V.up*3,Trail.Spark);
            }
            if(e.Kind==Fx.Ability && e.Slot==session.Slot && e.Flags==3)
                ui.PulseCore(e.Amount,true);
            if(e.Kind==Fx.Tool || e.Kind==Fx.Heal || e.Kind==Fx.Dodge) {
                combatLight.Utility(e,e.Slot==session.Slot,baseY);
                ObserveAbility(e);
            }
            if(e.Kind==Fx.Pickup && e.Slot==session.Slot && e.Flags>0 && e.Flags<SupplyNames.Length) {
                supplyUntil=Clock+1.7f;
                supplyMessage=SupplyNames[e.Flags];
            }
            if(e.Kind==Fx.Pickup && e.Flags>=5 && e.Flags<5+Data.GadgetNames.Length) GadgetFeedback(e);
            if(e.Kind==Fx.Swing) {
                // Own swings are driven only by input + the authoritative shot
                // count. A delayed FX packet must never replay an old blade pass.
                if(e.Slot!=session.Slot) allies[e.Slot].Swing(e.Amount==6?0:Mathf.Clamp(e.Flags,1,3));
            }
            if(e.Kind==Fx.Stagger && e.Slot==session.Slot) { weapon.FailGuard(); localDash=0; }
            if(e.Kind==Fx.Deflect) {
                bool own=e.Slot==session.Slot;
                if(own) { kick=Mathf.Max(kick,1.32f); response=1;tilt=-1.24f; }
                V to=XZ(e.Dest)-XZ(e.At);
                V center=XZ(e.At,baseY+(own?1.52f:1.31f))+to.normalized*Mathf.Min(.65f,to.magnitude*.5f);
                if(own) center=V.Lerp(center,view.transform.position+view.transform.forward*.61f,.74f);
                combatLight.Parry(center,own);
            }
            if(e.Kind==Fx.Canister) {
                var p=XZ(e.At,.41f);
                combatLight.Break(p,Surface.Shield,false);
                combatLight.Fracture(p,e.Amount>0?0x75f6eb:0xabdaff,false,false);
                audioRig.Play(61,p,false,.79f);
            }
            if (e.Kind==Fx.Crash)
            {
                combatLight.Slam(XZ(e.At),1.63f,false);
                int n=5;
                for(int i=0;i<n;++i) {
                    var v=UnityEngine.Random.insideUnitSphere*4.6f;
                    v.y=Mathf.Abs(v.y)+1;
                    Particle(XZ(e.At,.8f),v,Trail.Wool);
                }
            }
            if (e.Kind==Fx.Shot)
            {
                var owner=session.State.Players[e.Slot];
                V start=e.Slot==session.Slot ? weapon.ShotOrigin(e.Amount,e.ShotStep):allies[e.Slot].Root.gameObject.activeSelf?
                    allies[e.Slot].Fire(e.Amount,e.ShotStep):XZ(e.At,owner.Eye-.23f);
                bool own=e.Slot==session.Slot;
                TraceRound(start,XZ(e.Dest,e.Height),e.Flags>0,e.Amount,own,true);
                for(int i=0;i<e.Count;++i) {
                    var pellet=e.Extra[i];
                    TraceRound(start,XZ(pellet.At,pellet.Height),pellet.Solid,e.Amount,own,false);
                }
            }
        }
        void TraceRound(V start,V end,bool impact,int id,bool own,bool primary)
        {
            if((end-start).sqrMagnitude<.004f) return;
            combatLight.Round(start,end,id,own,primary);
            if(impact) MarkSurface(end,own,primary);
        }
        // Solid scenery gets a spray of chips. A moving target's response is
        // driven by Fx.Hit and never leaves a floating hole or a second burst.
        void MarkSurface(V point,bool own,bool primary)
        {
            if(session.State.PvP) {DuelSurface(point,own,primary);return;}
            var map=Data.Maps[session.State.Map];
            if(Mathf.Max(Mathf.Abs(point.x),Mathf.Abs(point.z))>map.Limit) return;
            if(point.y==0) {
                if(own) Particle(point+V.up*.027f,V.up,Trail.Mark);
                combatLight.Chip(point,V.up,session.State.Map,primary,own);
                return;
            }
            foreach(var box in map.Boxes) {
                float x=point.x-box.X,z=point.z-box.Z;
                float dx=Mathf.Abs(x)-box.W,dz=Mathf.Abs(z)-box.D;
                if(dx>.01f || dz>.01f || point.y>box.H+.02f) continue;
                V normal;
                if(Mathf.Abs(point.y-box.H)<.02f) normal=V.up;
                else if(Mathf.Abs(dx)<.01f) normal=V.right*Mathf.Sign(x);
                else if(Mathf.Abs(dz)<.01f) normal=V.forward*Mathf.Sign(z);
                else continue;
                if(own) Particle(point+normal*.013f,normal,Trail.Mark);
                combatLight.Chip(point,normal,session.State.Map,primary,own);
                return;
            }
        }

        enum Trail { Wool, Spark, Mark }
        struct Pop
        {
            public Transform Mesh;
            public V Motion;
            public float Life;
            public Trail Kind;
        }
        const int Tufts=88, Sparks=116, Marks=64;
        static readonly int[] trailStarts={0,Tufts,Tufts+Sparks,Tufts+Sparks+Marks};
        readonly Pop[] pops=new Pop[Tufts+Sparks+Marks];
        readonly int[] trailCursor=new int[3];
        void Particle(V at,V motion,Trail kind)
        {
            int group=(int)kind;
            int begin=trailStarts[group],count=trailStarts[group+1]-begin;
            ref Pop p=ref pops[begin+trailCursor[group]++%count];
            if (!p.Mesh) {
                Mesh mesh=kind==Trail.Mark
                    ?Cached("Bullet mark",a=>{
                        a.Tube(V.zero,V.forward*.003f,.056f,.047f,0xd89146,9);
                        a.Tube(V.forward*.003f,V.forward*.006f,.04f,.038f,Ink,9);
                    })
                    :kind==Trail.Spark
                    ?Cached("Spark",a=>{
                        a.Tube(V.zero,V.forward*.055f,.002f,.022f,Lit(Gold),5);
                        a.Tube(V.forward*.055f,V.forward*.183f,.021f,0,Lit(Cream),5);
                    })
                    :Cached("Tuft",a=>{
                        a.Round(V.zero,.135f,0xfff5df,6);
                        a.Round(V.right*.092f,.093f,Cream,6);
                        a.Round(V.up*.096f,.082f,Cream,6);
                    });
                p.Mesh=Put(arenaRoot,mesh,default,false);
            }
            p.Mesh.gameObject.SetActive(true); p.Mesh.position=at;
            p.Motion=motion;
            p.Kind=kind;
            p.Life=kind==Trail.Spark?.165f:kind==Trail.Mark?3.5f:.53f;
            p.Mesh.localScale=V.one;
            if(motion.sqrMagnitude>.0001f)
                p.Mesh.rotation=Quaternion.LookRotation(motion,Mathf.Abs(motion.normalized.y)>.99f?V.forward:V.up);
        }
        // Generate the shared geometry during scene loading. Later spawns
        // reuse these actors or the cached meshes, including cut-off heads.
        void PrimeActors(State s)
        {
            for(int i=0;i<pool.Length;i++) {
                var kind=(Breed)i;
                bool boss=kind==Breed.Boss;
                if(boss && s.Goal!=Goal.Captain && s.Goal!=Goal.King) continue;
                if(!boss && s.Mode==Mode.Challenge) {
                    Breed guard=s.BossId==1?Breed.Ram:s.BossId==3?Breed.Tank:
                        s.BossId==7?Breed.Gold:s.BossId==9?Breed.Palladium:Breed.Boss;
                    if(kind!=guard) continue;
                }
                int count=boss?s.BossId>=12?Data.MaxChains:1:2;
                while(pool[i].Count<count) {
                    var model=new Flock(actors,kind,s.BossId);
                    model.Root.gameObject.SetActive(false);
                    pool[i].Push(model);
                }
            }
        }
        void Flocks(float dt)
        {
            var h=session.Herd;
            combatLight.BeginSurvey(session.State.Players);
            gone.Clear();
            foreach(var kv in sheep)
            {
                bool found=false;
                for(int j=0;j<h.Count;++j) if(h.Rows[j].Id==kv.Key){found=true;break;}
                if(!found && !kv.Value.Departing(dt)) gone.Add(kv.Key);
            }
            foreach(var key in gone)
            {
                var model=sheep[key];
                model.Root.gameObject.SetActive(false);
                pool[(int)model.Kind].Push(model);
                sheep.Remove(key);
            }
            for(int i=0;i<h.Count;i++)
            {
                var row=h.Rows[i];
                if(row.Breed>=Breed.Copper) runPigs|=1<<(row.Breed-Breed.Copper);
                if(row.Elite>0) runFoes|=1<<(row.Elite-1);
                if (!sheep.TryGetValue(row.Id,out var model)) {
                    var q=pool[(int)row.Breed];
                    model=q.Count==0 ? new Flock(actors,row.Breed,session.State.BossId) : q.Pop();
                    sheep.Add(row.Id,model);
                }
                model.Place(row,dt,Clock,eye:view.transform.position,snap:h);
                if(row.Breed==Breed.Boss) model.Plates(session.State);
                if((row.Flags&8)!=0 && row.Hp>0 && row.Intent!=Intent.Burrow)
                    combatLight.Track(model.AimPoint,row.Radius);
                if(Testing && report==null && row.Breed==Breed.Boss && model.CloseToCamera)
                    Capture("boss-contact");
            }
        }
        void Draw(float dt)
        {
            dt=Mathf.Min(.05f,dt);
            var s=session.State;
            if (s.Paused) return;
            Predict(dt);
            StepMotion(p:session.Me,dt:dt);
            StepImpacts(dt);
            var p=session.Me;
            bool moving=pose.X!=0 || pose.Z!=0;
            swayClock+=dt*(moving?11:2.7f);
            view.transform.position=feet+V.up*((p.Hp<=0?.64f+p.Height:eyeLevel)+Mathf.Sin(swayClock)*(moving?.019f:.005f));
            aim.Step(s,p,dt);
            float pitch=Mathf.Clamp(pose.Pitch+aim.Offset.y,-85,85);
            if(!p.Melee || p.Hp<=0 || page!=Page.Battle) response=0;
            float wave=response*Mathf.Cos((1-response)*5.3f);
            view.transform.rotation=Quaternion.Euler(-pitch-kick+bump,pose.Yaw+aim.Offset.x,
                -pose.X*(p.Dash>0?4:.77f)+tilt*wave);
            view.transform.position+=view.transform.forward*(.035f*wave);
            response=Mathf.MoveTowards(response,0,dt*6.2f);
            kick=Mathf.MoveTowards(kick,0,dt*8);
            float fov=(pose.Held&Held.Aim)!=0 && p.Reload==0 && !s.Carrying && p.Hp>0?Fov*(p.Weapon==7?.37f:.7324f):p.Dash>0?Fov+15:p.Fury>0 && (p.Role==0 || p.Role==2)?Fov+6:Fov;
            view.fieldOfView=Mathf.Lerp(view.fieldOfView,fov,dt*17);
            if(page==Page.Battle && !s.Carrying && (!s.PvP || p.Hp>0)) weapon.Animate(p,pose,dt,Clock,view.fieldOfView);
            else weapon.Stow();
            weapon.StepImpact(landingDip);
            if(s.PvP) DrawDuel(s,dt);
            else DrawCoop(s,dt);
            ping.gameObject.SetActive(s.PingTime>0 && !s.PvP);
            if(s.PingTime>0) { ping.position=XZ(s.Ping,s.PvP?s.PingY:0); ping.rotation=Quaternion.Euler(0,Clock*90,0); }
            DrawParticles(dt);
            combatLight.Draw(view.transform,dt);
            scenery.Animate(s.Elapsed/(float)Data.Hz);
        }
        void DrawCoop(State s,float dt)
        {
            DrawGoal(s);
            DrawSupplies(s);
            Flocks(dt);
            for(int i=0;i<4;++i)
            {
                var other=s.Players[i]; var buddy=allies[i];
                if(!other.Online || session.Slot==i) {buddy.Hide();continue;}
                buddy.Pose(other,dt,Clock);
                if(buddy.ClearSight(view.transform) && Testing && report==null) Capture("ally-contact");
            }
            DrawWarnings(s);
            V caster=XZ(s.Cast.Center);
            if(s.Cast.Age>0) {
                var h=session.Herd;
                for(int i=0;i<h.Count;i++) {
                    var b=h.Rows[i];
                    if(b.Breed!=Breed.Boss || !sheep.TryGetValue(b.Id,out var model)) continue;
                    caster=model.Root.position;
                    break;
                }
            }
            signature.Draw(session,view.transform,caster,dt);
        }
        void DrawParticles(float dt)
        {
            for(int i=0;i<pops.Length;i++)
            {
                ref Pop fx=ref pops[i];
                if(!fx.Mesh || !fx.Mesh.gameObject.activeSelf || fx.Life<=0) continue;
                fx.Life-=dt;
                if(fx.Life<=0) { fx.Mesh.gameObject.SetActive(false); continue; }
                if(fx.Kind==Trail.Mark) {
                    fx.Mesh.localScale=V.one*Mathf.Min(1,fx.Life*4);
                    continue;
                }
                fx.Motion+=V.down*(dt*12);
                fx.Mesh.position+=fx.Motion*dt;
                bool spark=fx.Kind==Trail.Spark;
                if(!spark) fx.Mesh.Rotate(0,dt*180,dt*160);
                fx.Mesh.localScale=V.one*Mathf.Min(1,fx.Life*(spark?8:4));
            }
        }
    }
}
