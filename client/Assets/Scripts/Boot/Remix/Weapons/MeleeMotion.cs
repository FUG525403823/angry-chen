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
        public int StrikeStep => slash>0?slashStep:-1;
        public float StrikePhase {get;private set;}
        public void Dispose() => bladeLight.Dispose();
        void BeginStrike(Player p,bool predicted)
        {
            CancelInspect();
            // The local edge starts immediately. A snapshot already includes
            // the advanced combo, even when we missed the corresponding FX.
            slashStep=activeId==6?0:predicted?p.Combo%3+1:Mathf.Clamp(p.Combo,1,3);
            strikeOrigin=new Strike.Pose(hands.localPosition,hands.localRotation);
            strikeSeconds=Strike.Duration(slashStep,p);
            if(slashStep!=0) bladeLight.Begin(slashStep,hands.parent.position,hands.parent.rotation,Strike.Reach(p));
            slash=1;
        }
        public void FailGuard() {
            miss=Mathf.Max(miss,.15f); slash=0; inspect=0;
        }
        void AnimateMelee(Player p,Sample pose,float dt,float time)
        {
            int g=p.Gun;
            bool blade=g==1;
            flash.gameObject.SetActive(false);
            brass.Step(dt);
            lower=Mathf.MoveTowards(lower,0,dt*5);
            bob=Mathf.Lerp(bob,pose.X!=0 || pose.Z!=0?1:0,dt*10);
            if(p.Stagger>0) { miss=Mathf.MoveTowards(miss,1,dt*13); slash=inspect=0; }
            else miss=Mathf.MoveTowards(miss,0,dt*8);
            parryPose=Mathf.MoveTowards(parryPose,p.Parry>0?1:0,dt*19);
            if(p.Parry>0) { inspect=0; slash=0; }
            float guard=Ease(parryPose);
            float t=StrikePhase=1-slash;
            float drop=Ease(miss);
            V pos=At(.209f,-.194f+Mathf.Sin(time*9)*.009f*bob,.403f);
            V angle=blade?At(-31,-6,22):At(-30,13,8);
            var rest=new Strike.Pose(pos,angle);
            var strike=slash>0?Strike.Sample(slashStep,t,strikeOrigin,rest):rest;
            var block=new Strike.Pose(At(.274f,-.091f,.432f),At(-9,-68,6));
            strike=Strike.Pose.Blend(strike,block,guard);
            hands.localPosition=strike.Position+At(.003f*drop,-.072f*drop-.23f*lower,.021f*drop);
            hands.localRotation=strike.Rotation*Quaternion.Euler(47*drop+27*lower,-19*drop,20*drop);
            if(blade && slash>0 && p.Hp>0) bladeLight.Draw(t);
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
            slash=Mathf.MoveTowards(slash,0,dt/strikeSeconds);
        }
    }
}
