using UnityEngine;
using static Ac.Remix.Art;
using V=UnityEngine.Vector3;

namespace Ac.Remix
{
    internal enum Surface { Wool, Metal, Shield, Shell }

    internal sealed partial class RemixGame
    {
        struct Contact
        {
            public Effect Event;
            public V Point,Direction;
            public Surface Surface;
            public int Victim,Step;
            public uint Attack;
            public float Due;
        }

        // The server sends one Swing or Shot followed by its individual Hits.
        // Nothing here applies damage. If a packet is missed, a standalone Hit
        // still gets its confirmation, never a fabricated second swing.
        readonly Contact[] contactsDue=new Contact[192];
        int contactCount,actionSlot,actionStep;
        uint actionId,previousFx,lastImpact;
        float impactTime,actionDue,actionExpires,response,tilt;
        V actionOrigin,actionEnd;
        CombatLight combatLight;
        void ResetImpacts()
        {
            combatLight.Clear();
            contactCount=0;
            previousFx=actionId=lastImpact=0;
            actionStep=actionSlot=-1;
            impactTime=actionDue=response=tilt=0;
        }
        void Notice(Effect e)
        {
            bool own=e.Slot==session.Slot;
            var p=session.State.Players[e.Slot];
            bool hit=e.Kind==Fx.Hit;
            if(e.Kind==Fx.Ability && e.Flags!=3 && e.Amount>=0 && e.Amount<4)
                Schedule(new Contact { Event=e, Step=-1, Point=XZ(e.At), Due=impactTime });
            if(e.Kind==Fx.Shatter || e.Kind==Fx.Split) {
                var point=XZ(e.At,e.Kind==Fx.Shatter?1.74f:.81f);
                float when=impactTime;
                // Breaks can be attributed to the host rather than the attacker.
                // Match by the impact on that shell, even on the last armour tick.
                for(int i=contactCount-1;i>=0;i--) {
                    var prior=contactsDue[i];
                    if(prior.Event.Kind!=Fx.Hit || prior.Step<0 ||
                       (XZ(prior.Event.At)-XZ(e.At)).sqrMagnitude>6.25f) continue;
                    when=Mathf.Max(when,prior.Due);
                    if(e.Kind==Fx.Shatter) contactsDue[i].Surface=Surface.Shield;
                    break;
                }
                Schedule(new Contact {Event=e,Point=point,Due=when,Step=-1});
            }
            // A finishing stroke launches its wave at hand contact. Keep
            // the cast, all of its hits and the death cue on one timeline.
            if(e.Kind==Fx.Roar) {
                bool cut=e.Amount==2;
                bool follow=cut && e.Flags==1 && actionId!=0 && actionSlot==e.Slot &&
                    actionStep>=0 && actionStep<=3 && e.Id==previousFx+1 && impactTime<=actionExpires;
                float start=follow?Mathf.Max(impactTime,actionDue):impactTime;
                Schedule(new Contact {Event=e,Due=start,Step=-1,Point=XZ(e.At,p.Height)});
                previousFx=e.Id;
                actionId=cut?e.Id:0;
                if(cut) {
                    if(own && e.Flags==0 && p.Melee) weapon.CastBlade();
                    actionStep=4; actionSlot=e.Slot;
                    actionOrigin=XZ(e.At); actionEnd=XZ(e.Dest);
                    actionDue=start; actionExpires=start+.21f;
                }
                return;
            }
            if(e.Id!=previousFx+1 || actionSlot!=e.Slot || impactTime>actionExpires ||
               !hit && !(e.Kind==Fx.Pickup && e.Flags==4)) actionId=0;
            previousFx=e.Id;
            if(e.Kind==Fx.Swing || e.Kind==Fx.Shot) {
                actionId=e.Id; actionSlot=e.Slot;
                actionOrigin=XZ(e.At,p.Height);
                actionEnd=XZ(e.Dest,e.Height);
                actionStep=e.Kind==Fx.Shot?-1:e.Amount==6?0:Mathf.Clamp(e.Flags,1,3);
                actionDue=impactTime;
                actionExpires=impactTime+.21f;
                if(actionStep>=0) {
                    actionEnd.y=p.Height;
                    float delay=own?weapon.UntilContact(actionStep,p):
                        Strike.Contact(actionStep)*Strike.Duration(actionStep,p);
                    actionDue+=delay;
                    if(actionStep==0) Schedule(new Contact { Event=e, Step=0, Due=actionDue,
                        Point=actionOrigin,Direction=actionEnd-actionOrigin,Attack=actionId });
                }
            }
            if(hit && session.State.PvP) {
                int target=e.Flags>>2;
                if(target>=session.State.Players.Length) return;
                var victim=session.State.Players[target];
                V point=XZ(e.At,e.Height);
                int step=actionId!=0?actionStep:p.Melee?p.Weapon==6?0:Mathf.Clamp(p.Combo,1,3):-1;
                float when=actionId==0?impactTime:actionDue;
                if(step==4) when+=CombatLight.CutDelay(actionOrigin,actionEnd,point);
                Schedule(new Contact {Event=e,Point=point,Direction=(point-XZ(p.At,p.Eye)).normalized,
                    Surface=victim.Shield>0?Surface.Shield:Surface.Shell,Victim=target,Step=step,
                    Attack=actionId==0?e.Id:actionId,Due=when});
                return;
            }
            if(hit) {
                if(actionId!=0 && actionStep>=0 && actionStep!=4 && actionDue>impactTime &&
                   (e.Id==actionId+1 || e.Id==actionId+2)) AlignPerks(e);
                V point=XZ(e.At);
                V from=actionId!=0?actionOrigin:XZ(p.At);
                V push=(point-from).normalized;
                int step=actionId==0?-1:actionStep;
                var surface=Locate(ref point,out int victim,out float size);
                // Use the actual primary ray for a struck surface. Secondary
                // pellets and chain hits use the contact supplied for that foe.
                if(actionId!=0 && step<0 && (point-actionEnd).sqrMagnitude<(size+.72f)*(size+.72f))
                    point=actionEnd-push*.1f;
                else point-=push*Mathf.Min(size*.91f,V.Distance(from,XZ(e.At))*.57f);
                float when=actionId==0?impactTime:actionDue;
                if(step==4) when+=CombatLight.CutDelay(actionOrigin,actionEnd,XZ(e.At));
                Schedule(new Contact { Event=e, Point=point,Direction=push,Surface=surface,
                    Victim=victim,Step=step,Attack=actionId==0?e.Id:actionId,Due=when });
            }
            if(e.Kind==Fx.Pulse) {
                // Pulse carries the victim id. Reconcile a lethal hit before
                // retiring the rig, even if it vanished from the newest herd.
                var death=new Contact {Event=e,Point=XZ(e.At,.85f),Due=impactTime,Step=-1,
                    Direction=(XZ(e.At)-XZ(p.At)).normalized,Victim=e.Amount };
                bool found=sheep.TryGetValue(e.Amount,out var model);
                if(found) death.Surface=ContactMaterial(model.Kind);
                for(int i=contactCount-1;i>=0;i--) {
                    ref var c=ref contactsDue[i];
                    if(c.Event.Kind!=Fx.Hit || (c.Event.Flags&2)==0 || c.Event.Slot!=e.Slot ||
                       (XZ(c.Event.At)-XZ(e.At)).sqrMagnitude>.55f) continue;
                    c.Victim=e.Amount;
                    if(found) c.Surface=death.Surface;
                    death.Due=c.Due; death.Step=c.Step; death.Direction=c.Direction;
                    break;
                }
                if(found) model.Retire(Mathf.Max(0,death.Due-impactTime),death.Direction);
                Schedule(death);
            }
        }
        // Run::trigger emits perks BEFORE the Swing. Match the contiguous
        // prefix to the primary hit coordinates. Never delay independent
        // healing, tools, or an earlier echo from a different impact point.
        void AlignPerks(Effect hit)
        {
            uint before=actionId;
            bool area=false;
            for(int i=contactCount-1;i>=0;i--) {
                ref var c=ref contactsDue[i];
                var e=c.Event;
                if(e.Id>=actionId) continue;
                if(e.Id+1!=before || e.Slot!=hit.Slot || c.Due!=impactTime) break;
                if(e.Kind==Fx.Ability && e.Amount!=3 && e.At.X==hit.At.X && e.At.Z==hit.At.Z) {
                    area=e.Amount==1 || e.Amount==2;
                    c.Attack=actionId;
                } else if(!area || e.Kind!=Fx.Hit || c.Attack!=e.Id) break;
                c.Due=actionDue;
                before=e.Id;
            }
        }
        Surface ContactMaterial(Breed kind)
        {
            var s=session.State;
            if(kind==Breed.Boss) {
                if(s.Barrier>0) return Surface.Shield;
                if(s.BossId>=12) return Surface.Shell;
                if(s.BossId>=5) return Surface.Metal;
            }
            return kind>=Breed.Copper || kind==Breed.Tank?Surface.Metal:Surface.Wool;
        }
        Surface Locate(ref V at,out int id,out float size)
        {
            var state=session.State;
            var herd=session.Herd;
            id=-1; size=.63f;
            float best=1.05f;
            if(state.Barrier>0) for(int i=0;i<4;i++) {
                if(state.Parts[i]>0 && (at-XZ(state.Nodes[i])).sqrMagnitude<.15f) {
                    at.y=state.NodeY[i];size=.49f;
                    return Surface.Shield;
                }
            }
            Surface material=Surface.Wool;
            float y=.93f;
            for(int i=0;i<herd.Count;i++) {
                var row=herd.Rows[i];
                float gap=(at-XZ(row.At)).sqrMagnitude;
                if(gap<best) {
                    best=gap;id=row.Id;size=row.Radius;material=ContactMaterial(row.Breed);
                    y=row.Breed==Breed.Boss?row.Worm?1:Mathf.Min(1.65f,row.Radius):size*1.4f;
                }
                if(!row.Worm) continue;
                for(int j=1;j<row.Length;j++) {
                    gap=(at-XZ(herd.Links[row.First+j].At)).sqrMagnitude;
                    if(gap>=best) continue;
                    best=gap;size=y=Data.WormRadius;material=Surface.Shell;id=-1;
                }
            }
            foreach(var pair in sheep) {
                var model=pair.Value;
                if(model.Retiring) continue;
                var delta=model.Root.position-at;
                float gap=delta.x*delta.x+delta.z*delta.z;
                if(gap>=best) continue;
                best=gap;id=pair.Key;material=ContactMaterial(model.Kind);
                size=model.Kind==Breed.Boss?1.45f:.7f*model.Root.localScale.x;
                y=Mathf.Min(1.8f,model.AimPoint.y);
            }
            at.y=y;
            return material;
        }
        void Schedule(Contact c)
        {
            if(contactCount==contactsDue.Length) { PresentContact(c);return; }
            contactsDue[contactCount++]=c;
        }
        void StepImpacts(float dt)
        {
            int write=0;
            for(int i=0;i<contactCount;i++) {
                var c=contactsDue[i];
                if(c.Due<=impactTime) PresentContact(c);
                else contactsDue[write++]=c;
            }
            contactCount=write;
            impactTime+=dt;
        }
        void PresentContact(Contact c)
        {
            var e=c.Event;
            bool own=e.Slot==session.Slot;
            if(e.Kind==Fx.Roar) {
                audioRig.Emit(e,session.Slot,c.Point.y);
                combatLight.Utility(e,own,c.Point.y);
                StudyRoleFx(e);
                ObserveAbility(e);
                return;
            }
            if(e.Kind==Fx.Shatter) {
                combatLight.Break(c.Point,Surface.Shield,true);
                V shell=c.Point;
                foreach(var pair in sheep) {
                    var leader=pair.Value;
                    if(leader.Retiring || leader.Kind!=Breed.Boss) continue;
                    shell=leader.VisibleContact(view.transform,shell,true,false);
                    break;
                }
                combatLight.Fracture(shell,0x44cbff,true,false);
                audioRig.Play(60,c.Point,false,.79f);
                ObserveAbility(e);
                return;
            }
            if(e.Kind==Fx.Split) {
                V joint=(c.Point+XZ(e.Dest,c.Point.y))*.5f;
                float lead=Mathf.Clamp(V.Distance(joint,view.transform.position)-.57f,0,Data.WormRadius+.18f);
                V cut=V.MoveTowards(joint,view.transform.position,lead);
                combatLight.Fracture(cut,e.Flags==13?0x61e6ff:e.Flags==14?0xaff839:0xff963b,false,true);
                combatLight.Break(c.Point,Surface.Shell,true);
                audioRig.Play(29,c.Point,false,.93f);
                ObserveAbility(e);
                return;
            }
            if(e.Kind==Fx.Ability) {
                if(proofSchool>=0 && own && c.Attack!=0)
                    Debug.Log("[proof] perk paired attack="+c.Attack+" perk="+e.Id+" step="+weapon.StrikeStep+
                        " phase="+weapon.StrikePhase+" due="+c.Due+" presented="+impactTime);
                V source=c.Point;
                if(e.Amount==0) {
                    Locate(ref source,out int id,out _);
                    if(sheep.TryGetValue(id,out var target)) source=target.VisibleContact(view.transform,source,true,own);
                    source=V.MoveTowards(source,view.transform.position,Mathf.Min(.14f,.14f*V.Distance(source,view.transform.position)));
                }
                combatLight.Core(e,own,source);
                audioRig.Play(56+e.Amount,c.Point,own,own?(e.Amount==0?.27f:.48f):.31f);
                if(own) ui.PulseCore(e.Amount,false);
                ObserveAbility(e);
                return;
            }
            if(e.Kind==Fx.Swing) {
                V ahead=c.Direction.normalized;
                V foot=c.Point+ahead*1.49f;
                bool free=session.State.PvP?session.State.Court.Visible(e.At,c.Point.y+.1f,
                    new Point(foot.x,foot.z),c.Point.y+.1f):Data.Maps[session.State.Map].Free(foot.x,foot.z,.08f);
                combatLight.Slam(c.Point,Mathf.Clamp(c.Direction.magnitude,1,8),own,free?ahead:V.zero);
                audioRig.Play(54,c.Point,own,own?.54f:.34f);
                return;
            }
            if(e.Kind==Fx.Pulse) {
                combatLight.Break(c.Point,c.Surface,e.Flags==1);
                if(c.Surface==Surface.Wool) {
                    int count=e.Flags==1?24:6;
                    for(int i=0;i<count;++i)
                        Particle(c.Point,Radius(137*i,1.6f+i%4)+V.up*(1.2f+i%5),Trail.Wool);
                }
                return;
            }
            bool weak=(e.Flags&1)!=0, kill=(e.Flags&2)!=0;
            float force=c.Step==0?1.36f:c.Step>=3?1.15f:c.Step>0?.87f:weak?.87f:.54f;
            if(sheep.TryGetValue(c.Victim,out var model)) {
                c.Point=model.VisibleContact(view.transform,c.Point,c.Step>=0,own);
                if(!model.Retiring) model.Stumble(c.Direction,force);
            }
            combatLight.Hit(c.Point,c.Direction,c.Surface,c.Step,weak,kill,own);
            if(!own) return;
            ui.Confirm(e,c.Attack,c.Surface);
            if(lastImpact==c.Attack) return;
            lastImpact=c.Attack;
            if(reviewStrikes) ObserveHit(c);
            if(Testing && report==null && session.State.Mode==Mode.Challenge && c.Step>=0) Capture("contact-"+c.Step);
            audioRig.Contact(c.Surface,c.Step,weak,kill,c.Point);
            if(c.Step==4) {
                kick=Mathf.Max(kick,.54f);
                return;
            }
            if(c.Step>=0 && session.Me.Melee && (c.Step==0)==(session.Me.Weapon==6) &&
               session.Me.Hp>0 && page==Page.Battle) {
                weapon.Catch(c.Step,weak || kill?1.1f:1);
                response=1;
                tilt=c.Step==1?-.84f:c.Step==2?.84f:c.Step==0?1.12f:-.94f;
                kick=Mathf.Max(kick,force*(c.Step==0?1.16f:.63f));
            }
        }
    }
}
