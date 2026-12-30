using UnityEngine;

namespace Ac.Remix
{
    internal sealed partial class RemixGame
    {
        bool reviewStrikes;
        int strikeMask;
        int lastPress=-1,contactMask;
        void ObserveHit(Contact c)
        {
            if(c.Step<0) return;
            contactMask|=1<<c.Step;
            Debug.Log("[proof] contact="+c.Step+" hand="+weapon.StrikeStep+" phase="+weapon.StrikePhase+
                " material="+c.Surface+" damage="+c.Event.Amount+" id="+c.Attack+" flags="+c.Event.Flags);
            Capture("hit-"+c.Step);
        }

        // Sample after the actual grip and blade poses have been computed.
        void CaptureStrike()
        {
            int step=weapon.StrikeStep;
            if(step<0) return;
            float t=weapon.StrikePhase;
            if(t<Strike.Contact(step)) return;
            bool late=t>=.55f;
            int bit=1<<(step+(late?4:0));
            if((strikeMask&bit)!=0 || captureName!=null) return;
            strikeMask|=bit;
            Capture((late?"follow-":"strike-")+step);
            Debug.Log("[proof] strike="+step+" phase="+t+" shots="+session.Me.Shots+" hits="+session.Me.Hits);
        }

        void ReviewStrikes(State s)
        {
            var p=session.Me;
            if(p.Role!=2 || s.Elapsed>900 || p.Hp==0) {
                Debug.LogError("[proof] strike timeout mask="+strikeMask);
                Application.Quit(4); return;
            }
            if(p.Shots<3) { // First test the complete combo in open space.
                // Turn and strafe during both diagonal releases and the finisher.
                pose.Yaw=Mathf.Sin(s.Elapsed*.051f)*14;
                pose.Pitch=-3;
                pose.X=s.Elapsed<49?1:-1;
                if(p.Gun!=1) { if(session.SelectedGun!=1) Press(Op.Switch,1);return; }
                if(s.Elapsed>=23 && p.Cooldown==0 && lastPress<p.Shots) {
                    lastPress=p.Shots;
                    Press(Op.Fire);
                }
                return;
            }
            if(p.Shots==3 && (p.Cooldown>0 || weapon.StrikeStep>=0)) return;
            int gun=p.Shots<4?2:1;
            if(p.Shots==4 && (p.Cooldown>0 || weapon.StrikeStep>=0)) return;
            if(p.Gun!=gun) {
                if(session.SelectedGun!=gun) Press(Op.Switch,gun);
                return;
            }
            if(weapon.StrikeStep>=0 && weapon.StrikePhase<.54f) return;
            if(strikeMask==255 && contactMask>1 && p.Shots>=6 && p.Hits>0) {
                if(weapon.StrikeStep>=0) return;
                Debug.Log("[proof] three straight cuts and hammer complete hits="+p.Hits+" damage="+p.Damage);
                Application.Quit(); return;
            }
            Pilot();
        }
    }
}
