using UnityEngine;
using static Ac.Remix.Art;
using V=UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class Armory
    {
        const float HammerGrip=.312f;
        readonly BladeStroke bladeLight;
        Strike.Pose strikeOrigin;
        float strikeSeconds=.31f;
        float contactHold,shock;
        bool caught;

        // Time is measured on the view model only. An acknowledged hit can
        // momentarily arrest the weapon without slowing input, aim or the room.
        public float UntilContact(int step,Player p)
        {
            if(slash>0 && slashStep==step) return Mathf.Max(0,(Strike.Contact(step)-(1-slash))*strikeSeconds);
            return Strike.Contact(step)*Strike.Duration(step,p);
        }
        public void Catch(int step,float force)
        {
            if(slash<=0 || slashStep!=step || caught || 1-slash>Strike.Finish(step)+.09f) return;
            // Account for a frame which crossed the contact sample at low FPS.
            if(1-slash-Strike.Contact(step)<.078f) slash=1-Strike.Contact(step);
            caught=true;
            contactHold=Mathf.Min(.19f*strikeSeconds,(step==0?.054f:step==3?.043f:.026f)*force);
            shock=force;
        }
        public int StrikeStep => slash>0?slashStep:-1;
        public float StrikePhase {get;private set;}
        public void Dispose() { bladeLight.Dispose();fireball.Dispose(); }
        float casting;
        public void CastBlade()
        {
            if(activeId!=5 && activeId!=6) return;
            CancelInspect();
            if(slash<=0) casting=1;
        }
        void BeginStrike(Player p,bool predicted)
        {
            CancelInspect();
            casting=0;
            // The local edge starts immediately. A snapshot already includes
            // the advanced combo, even when we missed the corresponding FX.
            slashStep=activeId==6?0:predicted?p.Combo%3+1:Mathf.Clamp(p.Combo,1,3);
            strikeOrigin=new Strike.Pose(hands.localPosition,hands.localRotation);
            strikeSeconds=Strike.Duration(slashStep,p);
            contactHold=shock=0;
            caught=false;
            slash=1;
        }
        public void FailGuard() {
            miss=Mathf.Max(miss,.15f); slash=0; inspect=0;
        }
        void AnimateMelee(Player p,Sample pose,float dt,float time)
        {
            int g=p.Gun;
            bool blade=g==1;
            Firing=false;fireball.Hide();
            brass.Step(dt);
            lower=Mathf.MoveTowards(lower,0,dt*5);
            bob=Mathf.Lerp(bob,pose.X!=0 || pose.Z!=0?1:0,dt*10);
            if(p.Stagger>0) { miss=Mathf.MoveTowards(miss,1,dt*13); slash=inspect=0; }
            else miss=Mathf.MoveTowards(miss,0,dt*8);
            parryPose=Mathf.MoveTowards(parryPose,p.Parry>0?1:0,dt*19);
            if(p.Parry>0) { inspect=0; slash=0; }
            float guard=Ease(parryPose);
            if(slash<=0) contactHold=shock=0;
            float t=StrikePhase=1-slash;
            float drop=Ease(miss);
            V pos=At(.209f,-.194f+Mathf.Sin(time*9)*.009f*bob,.403f);
            V angle=blade?At(-31,-6,22):At(-30,13,8);
            var rest=new Strike.Pose(pos,angle);
            var strike=slash>0?Strike.Sample(slashStep,t,strikeOrigin,rest):rest;
            if(casting>0) {
                // Two-handed thrust independent of the normal swing. Any
                // subsequent cut can blend out of this pose immediately.
                if(p.Hp<=0 || p.Parry>0 || p.Stagger>0) casting=0;
                float phase=1-casting;
                float draw=Hold(phase,0,.08f,.115f,.26f);
                float push=Hold(phase,.095f,.245f,.39f,1);
                var tucked=new Strike.Pose(At(.267f,-.116f,.337f),At(-42,4,42));
                var extended=new Strike.Pose(At(.086f,-.162f,.602f),blade?At(-14,-6,58):At(-16,6,22));
                strike=Strike.Pose.Blend(Strike.Pose.Blend(strike,tucked,draw),extended,push);
                casting=Mathf.Max(0,casting-dt/.393f);
            }
            var block=new Strike.Pose(At(.274f,-.091f,.432f),At(-9,-68,6));
            strike=Strike.Pose.Blend(strike,block,guard);
            hands.localPosition=strike.Position+At(.003f*drop,-.072f*drop-.23f*lower,.021f*drop);
            hands.localRotation=strike.Rotation*Quaternion.Euler(47*drop+27*lower,-19*drop,20*drop);
            if(shock>0) {
                hands.localPosition+=hands.localRotation*At(0,-.006f,-.022f)*shock;
                hands.localRotation*=Quaternion.Euler(-3*shock,0,(slashStep==1?-2:2)*shock);
                if(!blade) {
                    mechanic[g].localPosition=V.back*(.015f*shock);
                    mechanic[g].localRotation=Quaternion.AngleAxis(-4*shock,V.forward);
                    moved[g]=true;
                }
                shock=Mathf.MoveTowards(shock,0,dt*13);
            }
            if(blade && slash>0 && p.Hp>0) {
                // The current frame's mouse delta and camera are both final.
                if(t==0) bladeLight.Begin(slashStep,hands.parent.position,hands.parent.rotation,Strike.Reach(p));
                bladeLight.Draw(t);
            }
            else bladeLight.Hide();
            // Keep the support hand behind the guard. Let the pommel pass
            // under the right forearm on the two one-handed cross cuts.
            if(blade && slash>0 && slashStep!=3) {
                float free=Hold(t,.01f,.18f,.62f,.95f);
                var inverse=Quaternion.Inverse(hands.localRotation);
                var wrist=inverse*(At(-.197f,-.332f,.312f)-hands.localPosition);
                Reach(support[g],At(-.029f,-.008f,-.109f),wrist,
                      inverse*Quaternion.Euler(-13,26,-15),free,At(-.051f,-.053f,0));
                Pivot(fingers[g],At(-.026f,.02f,-.109f),Quaternion.AngleAxis(27*free,V.forward));
                moved[g]=true;
            } else if(!blade) {
                // The off hand braces the shaft above the main grip.
                support[g].localPosition=V.forward*(HammerGrip+.072f*Hold(t,.15f,.34f,.43f,.67f));
            }
            Present(g,g,(p.Mods>>(g*2))&3,V.zero,dt);
            Sleeves(g,At(-.049f,-.019f,-.129f),At(.043f,-.017f,.015f),
                    At(-.239f,-.416f,.092f),At(.337f,-.421f,.084f));
            float hold=Mathf.Min(contactHold,dt);
            contactHold-=hold;
            float recover=caught && t>Strike.Finish(slashStep)?1.36f:1;
            slash=Mathf.MoveTowards(slash,0,(dt-hold)*recover/strikeSeconds);
        }
    }
}
