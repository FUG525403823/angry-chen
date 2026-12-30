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
        readonly Squad[] allies = new Squad[4];
        readonly Transform[] danger = new Transform[28];
        readonly Dictionary<int,Flock> sheep = new Dictionary<int,Flock>();
        readonly Stack<Flock>[] pool = new Stack<Flock>[(int)Breed.Iridium+1];
        readonly List<int> gone = new List<int>();
        Transform arenaRoot, actors, ping;
        V feet, dashDir, correction;
        float kick, swayClock, localDash, shotTime;
        uint resetOn;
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
            for(int i=0;i<4;i++) allies[i]=new Squad(arenaRoot,i);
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
            if (resetOn!=s.Instance)
            {
                feet=latest;
                resetOn=s.Instance;
                pose.Yaw=p.Yaw; pose.Pitch=p.Pitch;
                shotsPredicted=p.Shots;
                aim=default;
                arenaRoot.gameObject.SetActive(true);
            }
            V unconfirmed=delta;
            for(uint i=0;i<frameId.Length;++i) if(frameId[i]>s.Frame) unconfirmed+=frameDelta[i];
            correction=latest+unconfirmed-feet;
            if (correction.sqrMagnitude>12 || p.Hp==0 || p.Bound>0) { feet=latest; correction=V.zero; }
            if (p.Shots>shotsPredicted) { PredictShot(); shotsPredicted=p.Shots; }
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
            if (HeldKey(Bind.Sprint)>0) pose.Held|=Held.Sprint;
            if (HeldKey(Bind.Use)>0) pose.Held|=Held.Use;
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
            if (Down(Bind.Dash) && p.Bound==0 && p.DashLock==0 && localDash<=0)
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
            if (Down(Bind.Tool)) Press(Op.Tool);
            if (Down(Bind.Gadget)) ActivateGadget();
            if (Down(Bind.Next) || Input.mouseScrollDelta.y!=0)
                Press(Op.Switch,(session.SelectedGun+(Input.mouseScrollDelta.y<0?2:1))%3);
            for(int i=0;i<3;i++) if (Down(Bind.Pistol+i)) Press(Op.Switch,i);
        }
        void Predict(float dt)
        {
            var p=session.Me;
            V start=feet;
            var origin=new Point(feet.x,feet.z);
            contacts.Read(session.State,session.Herd,session.Slot,origin,localDash>0 || p.Dash>0);
            if(p.Hp<=0 || p.Bound>0 || session.Resuming) { feet=XZ(p.At); correction=V.zero; return; }
            if(p.Hp>0 && p.Stagger==0 && page==Page.Battle && !session.Resuming)
            {
                float speed=(pose.Held&Held.Aim)!=0?Data.Walk*.68f:(pose.Held&Held.Sprint)!=0?Data.Sprint:Data.Walk;
                V dir=Quaternion.Euler(0,pose.Yaw,0)*At(pose.X,0,pose.Z).normalized;
                bool ice=session.State.Map==3 && Data.Maps[3].Special(origin.X,origin.Z);
                var change=dir*speed*p.Speed*dt*(ice?Data.IceSpeed:1f);
                if (localDash>0)
                {
                    change=dashDir*(Data.DashMeters*Data.Hz/(float)Data.DashTicks)*Mathf.Min(dt,localDash);
                    localDash=Mathf.Max(0,localDash-dt);
                }
                change+=XZ(session.State.Force)*dt;
                feet=XZ(contacts.Move(origin,change.x,change.z,dt));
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
            var moved=XZ(contacts.Move(new Point(feet.x,feet.z),adj.x,adj.z));
            // Reconciliation must not interpolate through a wall. If a turn
            // stranded prediction on the wrong side, recover at the server pose.
            if(correction.sqrMagnitude>.36f && (moved-feet).sqrMagnitude<adj.sqrMagnitude*.01f &&
                Data.Maps[session.State.Map].Free(p.At.X,p.At.Z,Data.PlayerRadius-.011f)) {
                moved=XZ(p.At);
                correction=delta=V.zero;
                Array.Clear(frameId,0,frameId.Length);
            } else correction-=moved-feet;
            feet=moved;
            bump=Mathf.MoveTowards(bump,0,dt*5);
        }
        void OnEffect(Effect e)
        {
            audioRig.Emit(e,session.Slot);
            Notice(e);
            if(e.Kind==Fx.Split) {
                var cut=XZ(e.At,.81f);
                for(int j=0;j<24;j++) Particle(cut,Radius(j*137,4+j%5)+V.up*(j%7),Trail.Spark);
                Particle(cut+At(-.7f,-.48f,0),At(1.5f,1.6f,0),Trail.Line);
                Particle(cut+At(0,-.48f,-.7f),At(0,1.6f,1.5f),Trail.Line);
            }
            if(e.Kind==Fx.Snort) {
                if(e.Amount==4) LaunchGlob(e);
                if(e.Amount==2) for(int j=0;j<23;++j)
                    Particle(XZ(e.At,1.12f)+Radius(360f*j/23,1.5f),Radius(360f*j/23,9)+V.up*3,Trail.Spark);
            }
            if(e.Kind==Fx.Ability) {
                if(e.Slot==session.Slot) ui.PulseCore(e.Amount,e.Flags==3);
                if(e.Amount!=0 && e.Flags!=3) {
                    float radius=e.Amount==1?(e.Flags>0?Data.ShockMasterMeters:Data.ShockMeters):
                        e.Amount==2?Data.FrostMeters:Data.AidMeters;
                    for(int k=0;k<28;k++) {
                        var axis=Radius(k*360f/28,1);
                        Particle(XZ(e.At,.24f)+axis*radius*.72f,axis*4+V.up*(e.Amount==3?7:2),Trail.Spark);
                    }
                }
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
                V center=XZ(e.At,own?1.52f:1.31f)+to.normalized*Mathf.Min(.65f,to.magnitude*.5f);
                if(own) center=V.Lerp(center,view.transform.position+view.transform.forward*.61f,.74f);
                combatLight.Parry(center,own);
            }
            if(e.Kind==Fx.Shatter || e.Kind==Fx.Canister) {
                combatLight.Break(XZ(e.At,e.Kind==Fx.Shatter?2:.4f),Surface.Shield,true);
                for(int i=0;i<16;i++) Particle(XZ(e.At,e.Kind==Fx.Shatter?2:.4f),
                    UnityEngine.Random.onUnitSphere*9+V.up*2,Trail.Spark);
                audioRig.Play(e.Kind==Fx.Shatter?7:9,XZ(e.At),false,.86f);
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
                    allies[e.Slot].Fire(e.Amount,e.ShotStep):XZ(e.At,1.32f+owner.Height);
                TraceRound(start,XZ(e.Dest,e.Height),e.Flags>0,5,e.Slot==session.Slot);
                for(int i=0;i<e.Count;++i) {
                    var pellet=e.Extra[i];
                    TraceRound(start,XZ(pellet.At,pellet.Height),pellet.Solid,1,e.Slot==session.Slot);
                }
            }
        }
        void TraceRound(V start,V end,bool impact,int sparks,bool own)
        {
            V line=end-start;
            if(line.sqrMagnitude<.004f) return;
            Particle(start,line,Trail.Line);
            if(!impact) return;
            if(own) MarkSurface(end);
            var back=-line.normalized;
            for(int i=0;i<sparks;++i) {
                V dir=UnityEngine.Random.insideUnitSphere*3.2f+back*2.1f;
                if(end.y<.16f) dir.y=Mathf.Abs(dir.y);
                Particle(end+back*.04f,dir,Trail.Spark);
            }
        }

        // Leave a short-lived grouping on fixed cover or the ground only.
        // Enemy and moving prop contacts still have sparks, never floating holes.
        void MarkSurface(V point)
        {
            var map=Data.Maps[session.State.Map];
            if(Mathf.Max(Mathf.Abs(point.x),Mathf.Abs(point.z))>map.Limit) return;
            if(point.y==0) {
                Particle(point+V.up*.027f,V.up,Trail.Mark);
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
                Particle(point+normal*.013f,normal,Trail.Mark);
                return;
            }
        }

        enum Trail { Line, Wool, Spark, Mark }
        struct Pop
        {
            public Transform Mesh;
            public V Motion;
            public float Life;
            public Trail Kind;
        }
        const int Lines=48, Tufts=88, Sparks=116, Marks=64;
        static readonly int[] trailStarts={0,Lines,Lines+Tufts,Lines+Tufts+Sparks,Lines+Tufts+Sparks+Marks};
        readonly Pop[] pops=new Pop[Lines+Tufts+Sparks+Marks];
        readonly int[] trailCursor=new int[4];
        void Particle(V at,V motion,Trail kind)
        {
            int group=(int)kind;
            int begin=trailStarts[group],count=trailStarts[group+1]-begin;
            ref Pop p=ref pops[begin+trailCursor[group]++%count];
            if (!p.Mesh) {
                Mesh mesh=kind==Trail.Line
                    ?Cached("Tracer",a=>a.Tube(V.zero,V.forward,.0036f,.018f,Lit(0xffeba5),5))
                    :kind==Trail.Mark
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
            p.Life=kind==Trail.Line?.058f:kind==Trail.Spark?.165f:kind==Trail.Mark?3.5f:.53f;
            p.Mesh.localScale=kind==Trail.Line?At(1,1,motion.magnitude):V.one;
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
            StepImpacts(dt);
            var p=session.Me;
            bool moving=pose.X!=0 || pose.Z!=0;
            swayClock+=dt*(moving?11:2.7f);
            view.transform.position=feet+V.up*((p.Hp<=0?.64f:1.55f+p.Height)+Mathf.Sin(swayClock)*(moving?.019f:.005f));
            aim.Step(s,p,dt);
            float pitch=Mathf.Clamp(pose.Pitch+aim.Offset.y,-85,85);
            if(!p.Melee || p.Hp<=0 || page!=Page.Battle) response=0;
            float wave=response*Mathf.Cos((1-response)*5.3f);
            view.transform.rotation=Quaternion.Euler(-pitch-kick+bump,pose.Yaw+aim.Offset.x,
                -pose.X*(p.Dash>0?4:.77f)+tilt*wave);
            view.transform.position+=view.transform.forward*(.035f*wave);
            response=Mathf.MoveTowards(response,0,dt*6.2f);
            kick=Mathf.MoveTowards(kick,0,dt*8);
            float fov=(pose.Held&Held.Aim)!=0 && p.Reload==0 && !s.Carrying && p.Hp>0?Fov*(p.Weapon==7?.37f:.7324f):p.Dash>0?Fov+15:p.Fury>0?Fov+8:Fov;
            view.fieldOfView=Mathf.Lerp(view.fieldOfView,fov,dt*17);
            if(page==Page.Battle && !s.Carrying) weapon.Animate(p,pose,dt,Clock,view.fieldOfView);
            else weapon.Stow();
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
            ping.gameObject.SetActive(s.PingTime>0);
            if(s.PingTime>0) { ping.position=XZ(s.Ping); ping.rotation=Quaternion.Euler(0,Clock*90,0); }
            for(int i=0;i<pops.Length;i++)
            {
                ref Pop fx=ref pops[i];
                if(!fx.Mesh || !fx.Mesh.gameObject.activeSelf || fx.Life<=0) continue;
                fx.Life-=dt;
                if(fx.Life<=0) { fx.Mesh.gameObject.SetActive(false); continue; }
                if(fx.Kind==Trail.Line) continue;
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
            combatLight.Draw(view.transform,dt);
            scenery.Animate(s.Elapsed/(float)Data.Hz);
        }
    }
}
