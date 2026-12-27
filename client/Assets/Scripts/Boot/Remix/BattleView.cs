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
        readonly Transform[] allies = new Transform[4], danger = new Transform[28];
        readonly Dictionary<int,Flock> sheep = new Dictionary<int,Flock>();
        readonly Stack<Flock>[] pool = new Stack<Flock>[6];
        readonly List<int> gone = new List<int>();
        Transform arenaRoot, actors, ping;
        V feet, dashDir, correction;
        float kick, swayClock, localDash, shotTime;
        uint resetOn;
        readonly V[] frameDelta = new V[128];
        readonly uint[] frameId = new uint[128];
        V delta;
        int shotsPredicted;
        public V Feet => feet;
        public Sample Pose => pose;
        public bool TryPoint(int id, out V p)
        {
            if (sheep.TryGetValue(id,out var model)) { p=model.AimPoint; return true; }
            p=default; return false;
        }

        void SetupView()
        {
            arenaRoot=Child(transform,"Field");
            actors=Child(arenaRoot,"Flock");
            for(int i=0;i<6;i++) pool[i]=new Stack<Flock>();
            for(int i=0;i<4;i++) allies[i]=Armory.TeamMate(arenaRoot,i);
            weapon=new Armory(view.transform);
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
            arenaRoot.gameObject.SetActive(false);
            foreach(var m in sheep.Values) m.Root.gameObject.SetActive(false);
            sheep.Clear();
            foreach(var q in pool) q.Clear();
            if (actors) Destroy(actors.gameObject);
            actors=Child(arenaRoot,"Flock");
            foreach (var t in allies) t.gameObject.SetActive(false);
            foreach (var t in danger) if (t) t.gameObject.SetActive(false);
            ping.gameObject.SetActive(false);
            resetOn=0;
            kick=localDash=shotTime=0;
            correction=delta=V.zero;
            Array.Clear(frameId,0,frameId.Length);
        }
        void OnState(State s)
        {
            if(s.Phase!=Phase.Fight) return;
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
            kick=Mathf.Min(2.8f,kick+(session.Me.Gun==2?2.17f:.71f));
        }
        static bool Down(KeyCode key) => Input.GetKeyDown(key);
        static int HeldKey(KeyCode key) => Input.GetKey(key) ? 1:0;
        void InputStep()
        {
            if (Down(KeyCode.Escape))
            {
                if(Solo) Press(Op.Pause,1);
                Show(Page.Pause);
                return;
            }
            if (!Application.isFocused || session.Resuming || proof!=null) return;
            pose.Seen=session.Seen;
            pose.X=HeldKey(KeyCode.D)-HeldKey(KeyCode.A);
            pose.Z=HeldKey(KeyCode.W)-HeldKey(KeyCode.S);
            if (Down(KeyCode.X) && session.State.Mode==Mode.Endless)
                Press(Op.Extract,session.Me.WantsOut?0:1);
            if (HeldKey(KeyCode.LeftShift)>0) pose.Held|=Held.Sprint;
            if (HeldKey(KeyCode.E)>0) pose.Held|=Held.Use;
            if (Input.GetMouseButton(1)) pose.Held|=Held.Aim;
            float sens=(pose.Held&Held.Aim)!=0?1.24f:2.37f;
            pose.Yaw=Mathf.DeltaAngle(0,pose.Yaw+Input.GetAxisRaw("Mouse X")*sens);
            pose.Pitch=Mathf.Clamp(pose.Pitch+Input.GetAxisRaw("Mouse Y")*sens,-82,82);
            var p=session.Me;
            if (p.Hp<=0) return;
            if (Down(KeyCode.Space) && p.DashLock==0 && localDash<=0)
            {
                Press(Op.Dash);
                dashDir=Quaternion.Euler(0,pose.Yaw,0)*(pose.X==0&&pose.Z==0?V.forward:At(pose.X,0,pose.Z).normalized);
                localDash=p.DashTicks/(float)Data.Hz;
            }
            if (Input.GetMouseButtonDown(0))
            {
                Press(Op.Fire);
                if (p.Ammo[p.Gun]>0 && (p.Reload==0 || p.Gun==2) && p.Cooldown<=1)
                { PredictShot(); ++shotsPredicted; }
            }
            if (Input.GetMouseButton(0)) pose.Held|=Held.Automatic;
            if (Input.GetMouseButtonDown(2)) Press(Op.Ping);
            if (Down(KeyCode.V)) weapon.Inspect();
            if (Down(KeyCode.R)) Press(Op.Reload);
            if (Down(KeyCode.F)) Press(Op.Rage);
            if (Down(KeyCode.G)) Press(Op.Tool);
            if (Down(KeyCode.Q) || Input.mouseScrollDelta.y!=0)
                Press(Op.Switch,(p.Gun+(Input.mouseScrollDelta.y<0?2:1))%3);
            for(int i=0;i<3;i++) if (Down(KeyCode.Alpha1+i)) Press(Op.Switch,i);
        }
        void Predict(float dt)
        {
            var p=session.Me;
            var map=Data.Maps[session.State.Map];
            V start=feet;
            if(p.Hp>0 && page==Page.Battle && !session.Resuming)
            {
                float speed=(pose.Held&Held.Aim)!=0?Data.Walk*.68f:(pose.Held&Held.Sprint)!=0?Data.Sprint:Data.Walk;
                V dir=Quaternion.Euler(0,pose.Yaw,0)*At(pose.X,0,pose.Z).normalized;
                var change=dir*speed*p.Speed*dt;
                if (localDash>0)
                {
                    change=dashDir*(Data.DashMeters*Data.Hz/(float)Data.DashTicks)*Mathf.Min(dt,localDash);
                    localDash=Mathf.Max(0,localDash-dt);
                }
                if (map.Free(feet.x+change.x,feet.z,.38f)) feet.x+=change.x;
                if (map.Free(feet.x,feet.z+change.z,.38f)) feet.z+=change.z;
            }
            delta+=feet-start;
            uint frame=session.Frame;
            if(frame>0 && frameId[frame%128]!=frame)
            {
                frameDelta[frame%128]=delta; frameId[frame%128]=frame; delta=V.zero;
            }
            var adj=correction*(1-Mathf.Exp(-dt*17));
            feet+=adj; correction-=adj;
        }
        void OnEffect(Effect e)
        {
            audioRig.Emit(e,session.Slot);
            if (e.Kind==Fx.Hit && e.Slot==session.Slot) ui.Confirm(e);
            if (e.Kind==Fx.Pulse || e.Kind==Fx.Crash)
            {
                int n=e.Kind==Fx.Crash?7:e.Flags==1?35:11;
                for(int i=0;i<n;++i) {
                    var v=UnityEngine.Random.insideUnitSphere*4.6f;
                    v.y=Mathf.Abs(v.y)+1;
                    Particle(XZ(e.At,.8f),v,false);
                }
            }
            if (e.Kind==Fx.Shot)
            {
                V start=e.Slot==session.Slot ? weapon.Barrel:XZ(e.At,1.32f);
                V end=XZ(e.Dest,1.55f+Mathf.Tan(session.State.Players[e.Slot].Pitch*Mathf.Deg2Rad)*
                    (XZ(e.At)-XZ(e.Dest)).magnitude);
                Particle(start,end-start,true);
            }
        }
        struct Pop
        {
            public Transform Mesh;
            public V Motion;
            public float Life;
            public bool Line;
        }
        readonly Pop[] pops=new Pop[120];
        int head;
        void Particle(V at,V motion,bool line)
        {
            ref Pop p=ref pops[head++%pops.Length];
            if (!p.Mesh || p.Line!=line)
            {
                if (p.Mesh) Destroy(p.Mesh.gameObject);
                p.Mesh=Put(actors,line?Cached("Tracer",a=>a.Box(V.forward*.5f,At(.017f,.017f,1),Lit(0xffeba5))):
                    Cached("Tuft",a=>a.Round(V.zero,.145f,0xfff5df,6)),default,false);
            }
            p.Mesh.gameObject.SetActive(true); p.Mesh.position=at;
            p.Motion=motion; p.Life=line?.064f:.54f; p.Line=line;
            if (line && motion.sqrMagnitude>.01f) {
                p.Mesh.rotation=Quaternion.LookRotation(motion);
                p.Mesh.localScale=At(1,1,motion.magnitude);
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
                model.Place(row,dt,Clock);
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
            view.transform.rotation=Quaternion.Euler(-pose.Pitch-kick,pose.Yaw,-pose.X*(p.Dash>0?4:.77f));
            kick=Mathf.MoveTowards(kick,0,dt*8);
            float fov=(pose.Held&Held.Aim)!=0?52:p.Dash>0?86:p.Fury>0?79:71;
            view.fieldOfView=Mathf.Lerp(view.fieldOfView,fov,dt*17);
            weapon.Animate(p,pose,dt,Clock);
            DrawGoal(s);
            Flocks(dt);
            for(int i=0;i<4;++i)
            {
                var other=s.Players[i]; var buddy=allies[i];
                buddy.gameObject.SetActive(other.Present && session.Slot!=i);
                if(!buddy.gameObject.activeSelf) continue;
                buddy.position=V.Lerp(buddy.position,XZ(other.At,other.Height),dt*27);
                buddy.rotation=Quaternion.Euler(0,other.Yaw,other.Hp<=0?78:0);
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
                if(!fx.Mesh || fx.Life<=0) continue;
                fx.Life-=dt;
                if(fx.Life<=0) { fx.Mesh.gameObject.SetActive(false); continue; }
                if(fx.Line) continue;
                fx.Motion+=V.down*(dt*12);
                fx.Mesh.position+=fx.Motion*dt;
                fx.Mesh.localScale=V.one*Mathf.Min(1,fx.Life*5);
            }
            scenery.Animate(s.Elapsed/(float)Data.Hz);
        }
    }
}
