using UnityEngine;
using static Ac.Remix.Art;
using V=UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class Armory
    {
        public void ConfirmSwing(int step) {
            if(step>=1 && step<=3) slashStep=step;
            if(slash<.2f) slash=1;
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
            float swing=1-slash, arc=Mathf.Sin(Mathf.PI*swing);
            float wind=Mathf.Sin(Mathf.PI*Mathf.Clamp01(swing*4));
            float cross=Mathf.Sin(2*Mathf.PI*swing);
            float look=inspect<=0?0:Ease(inspect/.43f)*Ease((1.8f-inspect)/.39f);
            float tilt=blade?1:0;
            int side=slashStep==2?-1:1;
            float vertical=blade && slashStep!=3?0:1;
            V pos=At(.208f,-.191f+Mathf.Sin(time*9)*.011f*bob,.397f);
            V angle=At(blade?-41:-36,blade?-9:15,blade?13:6);
            pos+=At(-.165f*arc+side*.076f*cross,.103f*wind-.052f*vertical*arc,.125f*arc);
            angle+=At(-32*wind+62*vertical*arc+24*arc*(1-vertical),
                      side*(34*wind-69*arc)*(1-vertical)-18*arc,side*(31*cross-15*arc));
            pos=V.Lerp(pos,At(.31f,-.057f,.405f),guard);
            angle=V.Lerp(angle,At(-7,-82,4),guard);
            pos=V.Lerp(pos,At(.159f,-.185f,.54f),look);
            angle=V.Lerp(angle,At(-21,-65,51*tilt),look);
            float drop=Ease(miss);
            pos+=At(.003f*drop,-.072f*drop-.23f*lower,.021f*drop);
            angle+=At(53*drop+27*lower,-31*drop,47*drop);
            hands.localPosition=pos;
            hands.localRotation=Quaternion.Euler(angle);
            Forearm(leftSleeve[g],At(-.049f,-.019f,-.129f),At(-.239f,-.416f,.092f),true);
            Forearm(rightSleeve[g],At(.043f,-.017f,.015f),At(.337f,-.421f,.084f),false);
            slash=Mathf.MoveTowards(slash,0,dt/(blade?(slashStep==3?.35f:.264f):.54f));
            inspect=Mathf.Max(0,inspect-dt);
        }
    }
}
