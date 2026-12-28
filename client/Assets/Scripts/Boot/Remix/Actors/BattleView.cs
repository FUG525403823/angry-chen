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
        readonly Squad[] allies = new Squad[4];
        readonly Transform[] danger = new Transform[28];
        readonly Dictionary<int,Flock> sheep = new Dictionary<int,Flock>();
        readonly Stack<Flock>[] pool = new Stack<Flock>[6];
        readonly List<int> gone = new List<int>();
        Transform arenaRoot, actors, ping;
        V feet, dashDir, correction;
        float kick, swayClock, localDash, shotTime;
        uint resetOn;
        int poolMap=-1;
        readonly V[] frameDelta = new V[128];
        readonly uint[] frameId = new uint[128];
        readonly Contacts contacts=new Contacts();
        V delta;
        float bump;
        int shotsPredicted;
        public V Feet => feet;
        public float AimSpread => weapon.Bloom;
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
            for(int i=0;i<6;i++) pool[i]=new Stack<Flock>();
            for(int i=0;i<4;i++) allies[i]=new Squad(arenaRoot,i);
            weapon=new Armory(view.transform,arenaRoot,audioRig);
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
            supplyUntil=0;
            arenaRoot.gameObject.SetActive(false);
            // Pool between waves as well as between spawns. Only the boss
            // wears a map-specific outfit. A changed map needs a fresh one.
            foreach(var m in sheep.Values) {
                m.Root.gameObject.SetActive(false);
                pool[(int)m.Kind].Push(m);
            }
            sheep.Clear();
            if(session==null || poolMap!=session.State.Map) {
                foreach(var q in pool) q.Clear();
                if (actors) Destroy(actors.gameObject);
                actors=Child(arenaRoot,"Flock");
                poolMap=session==null?-1:session.State.Map;
            }
            foreach (var t in allies) t.Hide();
            foreach (var p in pops) if(p.Mesh) p.Mesh.gameObject.SetActive(false);
            foreach (var t in danger) if (t) t.gameObject.SetActive(false);
            ping.gameObject.SetActive(false);
            resetOn=0;
            kick=localDash=shotTime=bump=0;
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
            if (resetOn!=s.Instance)
            {
                feet=latest;
                resetOn=s.Instance;
                pose.Yaw=p.Yaw; pose.Pitch=p.Pitch;
                shotsPredicted=p.Shots;
                arenaRoot.gameObject.SetActive(true);
            }
            V unconfirmed=delta;
            for(uint i=0;i<frameId.Length;++i) if(frameId[i]>s.Frame) unconfirmed+=frameDelta[i];
            correction=latest+unconfirmed-feet;
            if (correction.sqrMagnitude>12 || p.Hp==0) { feet=latest; correction=V.zero; }
            if (p.Shots>shotsPredicted) { PredictShot(); shotsPredicted=p.Shots; }
            if (p.Cooldown==0 && Clock-shotTime>.32f) shotsPredicted=p.Shots;
        }
        void PredictShot()
        {
            weapon.Fire(); shotTime=Clock;
            var p=session.Me;
            float push=p.Melee?.19f:p.Weapon==7?2.76f:p.Weapon==8?.46f:p.Weapon==3?1.03f-p.Sustained*.045f:
                p.Gun==2?2.24f:p.Gun==0?.48f:.82f;
            kick=Mathf.Min(3.05f,kick+push);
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
            if (Down(Bind.Dash) && p.DashLock==0 && localDash<=0)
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
                { PredictShot(); ++shotsPredicted; }
            }
            if (HeldKey(Bind.Shoot)>0) pose.Held|=Held.Automatic;
            if (Down(Bind.Ping)) Press(Op.Ping);
            if (Down(Bind.Reload)) Press(Op.Reload);
            if (Down(Bind.Rage)) Press(Op.Rage);
            if (Down(Bind.Tool)) Press(Op.Tool);
            if (Down(Bind.Next) || Input.mouseScrollDelta.y!=0)
                Press(Op.Switch,(session.SelectedGun+(Input.mouseScrollDelta.y<0?2:1))%3);
            for(int i=0;i<3;i++) if (Down(Bind.Pistol+i)) Press(Op.Switch,i);
        }
        void Predict(float dt)
        {
            var p=session.Me;
            V start=feet;
            var origin=new Point(feet.x,feet.z);
            contacts.Read(session.State,session.Herd,session.Slot,origin);
            if(p.Hp<=0 || session.Resuming) { feet=XZ(p.At); correction=V.zero; return; }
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
            if (e.Kind==Fx.Hit && e.Slot==session.Slot) ui.Confirm(e);
            if(e.Kind==Fx.Swing) {
                if(e.Slot==session.Slot) weapon.ConfirmSwing(e.Flags);
                else allies[e.Slot].Fire();
                var dir=(XZ(e.Dest)-XZ(e.At)).normalized;
                if(e.Amount==6) {
                    for(int i=0;i<24;i++) Particle(XZ(e.At,.12f),Radius(15*i,17)+V.up*1.6f,Trail.Spark);
                } else for(int j=-6;j<=6;j++) {
                    var from=Quaternion.AngleAxis(j*9,V.up)*dir;
                    Particle(XZ(e.At,1.19f+.04f*j)+from*1.1f,from*8,Trail.Spark);
                }
            }
            if(e.Kind==Fx.Stagger && e.Slot==session.Slot) { weapon.FailGuard(); localDash=0; }
            if(e.Kind==Fx.Deflect) {
                if(e.Slot==session.Slot) kick=Mathf.Max(kick,1.72f);
                V center=(XZ(e.At)+XZ(e.Dest))*.5f+V.up*1.29f;
                V side=V.Cross(V.up,XZ(e.Dest)-XZ(e.At)).normalized;
                Particle(center-side*1.3f-V.up*.42f,side*2.6f+V.up*.84f,Trail.Line);
                Particle(center-side*.92f+V.up*.79f,side*1.84f-V.up*1.58f,Trail.Line);
                for(int i=0;i<30;i++) Particle(center,UnityEngine.Random.onUnitSphere*8,Trail.Spark);
            }
            if(e.Kind==Fx.Shatter || e.Kind==Fx.Canister) {
                for(int i=0;i<38;i++) Particle(XZ(e.At,e.Kind==Fx.Shatter?2:.4f),
                    UnityEngine.Random.onUnitSphere*9+V.up*2,Trail.Spark);
                audioRig.Play(e.Kind==Fx.Shatter?7:9,XZ(e.At),false,.86f);
            }
            if (e.Kind==Fx.Pulse || e.Kind==Fx.Crash)
            {
                int n=e.Kind==Fx.Crash?7:e.Flags==1?35:11;
                for(int i=0;i<n;++i) {
                    var v=UnityEngine.Random.insideUnitSphere*4.6f;
                    v.y=Mathf.Abs(v.y)+1;
                    Particle(XZ(e.At,.8f),v,Trail.Wool);
                }
            }
            if (e.Kind==Fx.Shot)
            {
                var owner=session.State.Players[e.Slot];
                V start=e.Slot==session.Slot ? weapon.Barrel:allies[e.Slot].Root.gameObject.activeSelf?
                    allies[e.Slot].Fire():XZ(e.At,1.32f+owner.Height);
                float height=e.Flags>0?(e.Flags-1)/32f:1.55f+owner.Height+
                    Mathf.Tan(owner.Pitch*Mathf.Deg2Rad)*(XZ(e.At)-XZ(e.Dest)).magnitude;
                V end=XZ(e.Dest,height);
                V line=end-start;
                if(line.sqrMagnitude<.004f) return;
                Particle(start,line,Trail.Line);
                if(e.Flags>0) {
                    var recoil=-line.normalized;
                    for(int i=0;i<5;i++) {
                        V dir=UnityEngine.Random.insideUnitSphere*3.2f+recoil*2.1f;
                        if(height<.16f) dir.y=Mathf.Abs(dir.y);
                        Particle(end+recoil*.04f,dir,Trail.Spark);
                    }
                }
            }
        }

        enum Trail { Line, Wool, Spark }
        struct Pop
        {
            public Transform Mesh;
            public V Motion;
            public float Life;
            public Trail Kind;
        }
        readonly Pop[] pops=new Pop[216];
        readonly int[] trailCursor=new int[3];
        void Particle(V at,V motion,Trail kind)
        {
            int group=(int)kind;
            int begin=group==0?0:group==1?12:100;
            int count=group==0?12:group==1?88:116;
            ref Pop p=ref pops[begin+trailCursor[group]++%count];
            if (!p.Mesh) {
                Mesh mesh=kind==Trail.Line
                    ?Cached("Tracer",a=>a.Box(V.forward*.5f,At(.011f,.011f,1),Lit(0xffeba5)))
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
            p.Life=kind==Trail.Line?.046f:kind==Trail.Spark?.165f:.53f;
            p.Mesh.localScale=kind==Trail.Line?At(1,1,motion.magnitude):V.one;
            if(motion.sqrMagnitude>.0001f) p.Mesh.rotation=Quaternion.LookRotation(motion);
        }
        void Flocks(float dt)
        {
            var h=session.Herd;
            gone.Clear();
            foreach(var kv in sheep)
            {
                bool found=false;
                for(int j=0;j<h.Count;++j) if(h.Rows[j].Id==kv.Key){found=true;break;}
                if(!found) gone.Add(kv.Key);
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
                if(row.Elite>0) runFoes|=1<<(row.Elite-1);
                if (!sheep.TryGetValue(row.Id,out var model)) {
                    var q=pool[(int)row.Breed];
                    model=q.Count==0 ? new Flock(actors,row.Breed,scenery.Map) : q.Pop();
                    sheep.Add(row.Id,model);
                }
                model.Place(row,dt,Clock,eye:view.transform.position);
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
            var p=session.Me;
            bool moving=pose.X!=0 || pose.Z!=0;
            swayClock+=dt*(moving?11:2.7f);
            view.transform.position=feet+V.up*((p.Hp<=0?.64f:1.55f+p.Height)+Mathf.Sin(swayClock)*(moving?.019f:.005f));
            view.transform.rotation=Quaternion.Euler(-pose.Pitch-kick+bump,pose.Yaw,-pose.X*(p.Dash>0?4:.77f));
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
            }
            for (int i=0;i<danger.Length;++i)
            {
                if(i>=s.Count){if(danger[i]) danger[i].gameObject.SetActive(false); continue;}
                var h=s.Threats[i];
                if(!danger[i]) danger[i]=Put(arenaRoot,Cached("Impact",a=>{
                    a.Ring(V.zero,1,.074f,Lit(Red)); a.Ring(V.up*.004f,.9f,.047f,Lit(Gold),18,true);
                }),default,false);
                danger[i].gameObject.SetActive(true);
                danger[i].position=XZ(h.At,.053f);
                danger[i].localScale=V.one*h.Radius;
                danger[i].rotation=Quaternion.Euler(0,Clock*108,0);
            }
            ping.gameObject.SetActive(s.PingTime>0);
            if(s.PingTime>0) { ping.position=XZ(s.Ping); ping.rotation=Quaternion.Euler(0,Clock*90,0); }
            for(int i=0;i<pops.Length;i++)
            {
                ref Pop fx=ref pops[i];
                if(!fx.Mesh || !fx.Mesh.gameObject.activeSelf || fx.Life<=0) continue;
                fx.Life-=dt;
                if(fx.Life<=0) { fx.Mesh.gameObject.SetActive(false); continue; }
                if(fx.Kind==Trail.Line) continue;
                fx.Motion+=V.down*(dt*12);
                fx.Mesh.position+=fx.Motion*dt;
                bool spark=fx.Kind==Trail.Spark;
                if(!spark) fx.Mesh.Rotate(0,dt*180,dt*160);
                fx.Mesh.localScale=V.one*Mathf.Min(1,fx.Life*(spark?8:4));
            }
            scenery.Animate(s.Elapsed/(float)Data.Hz);
        }
    }
}
