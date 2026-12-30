using UnityEngine;

namespace Ac.Remix
{
    internal sealed partial class RemixGame
    {
        bool reviewSkill,preferTactic;
        int skillPulses,expectedWave,expectedTactic=-1,relayShot=-1;
        uint expectedCards;
        float chargedAt=-1,castAt=-1,firstPulse=-1;
        bool skillActive;
        void StudyRoleFx(Effect e)
        {
            if(!reviewSkill || e.Slot!=session.Slot || e.Kind!=Fx.Roar) return;
            if(e.Amount!=session.Me.Role) { Debug.LogError("[proof] wrong skill"); Application.Quit(4);return; }
            if(e.Flags==0) castAt=Clock;
            else {
                ++skillPulses;
                if(firstPulse<0) firstPulse=Clock;
            }
        }
        bool CanUseSkill(Player p)
        {
            if(p.Fury>0 || p.Rage<100) return false;
            return !reviewSkill || chargedAt>0 && Clock-chargedAt>.38f;
        }
        void ReviewSkill(State s)
        {
            var p=session.Me;
            if(s.Elapsed>10) Capture("energy");
            if(s.StyleLock>0) Capture("style");
            if(p.Rage==100 && chargedAt<0) {
                chargedAt=Clock;
                Debug.Log("[proof] charged role="+p.Role+" tick="+s.Elapsed+" shots="+p.Shots);
            }
            if(p.Rage==100 && p.Fury==0) Capture("ready");
            if(p.Fury>0) {
                skillActive=true;
                if(p.Rage!=0) {
                    Debug.LogError("[proof] energy gained during skill "+p.Role+" energy="+p.Rage);
                    Application.Quit(4);return;
                }
            }
            if(castAt>0 && Clock-castAt>.086f) Capture("skill");
            if(castAt>0 && Clock-castAt>.24f) Capture("skill-late");
            if(firstPulse>0 && Clock-firstPulse>.09f) Capture("follow");
            if(skillActive && p.Fury==0) {
                // A qualifying shot on the same server tick as expiry can
                // earn the next style award. Require its replicated cooldown.
                int bonus=s.StyleLock>=Data.StyleTicks-3 ? Data.StyleBonus:0;
                if(castAt<0 || skillPulses==0 || !captured.Contains("style") || p.Rage!=bonus) {
                    Debug.LogError("[proof] incomplete role skill "+p.Role+" cast="+castAt+" pulses="+skillPulses+
                        " lock="+s.StyleLock+" energy="+p.Rage);
                    Application.Quit(4);return;
                }
                Debug.Log("[proof] skill verified role="+p.Role+" pulses="+skillPulses+" end="+s.Elapsed+
                    " lock="+s.StyleLock+" energy="+p.Rage);
                Application.Quit();return;
            }
            if(p.Role==2) {
                // Land the hammer at its centre first. Small enemies can die
                // on the first cut, so begin the next combo on the approach.
                int desired=captured.Contains("style")?1:2;
                if(p.Gun!=desired) { Press(Op.Switch,desired);return; }
            }
            Pilot();
            if(p.Role==1) pose.Held|=Held.Aim;
        }

        // Exercise the real draft buttons and verify the next authoritative
        // loadout. An early loss and an ignored choice must both fail the run.
        void TestDraft(State s)
        {
            var p=session.Me;
            if(p.Choice>=0 || expectedWave==s.Wave) return;
            int index=0;
            for(int j=0;j<3;j++) {
                int id=p.Offer[j];
                if(id==p.Offer[(j+1)%3] || id<Data.Cards.Length && (p.Cards&(1u<<id))!=0) {
                    Debug.LogError("[proof] invalid draft");Application.Quit(4);return;
                }
                if(preferTactic && id>=Data.Cards.Length) index=j;
            }
            int card=p.Offer[index];
            expectedWave=s.Wave;
            expectedTactic=card<Data.Cards.Length?-1:card-Data.Cards.Length;
            expectedCards=expectedTactic>=0?p.Cards:p.Cards|(1u<<card);
            if(!ui.ClickDraft(index)) { Debug.LogError("[proof] missing draft button"); Application.Quit(4); }
        }
        void CheckDraft(State s)
        {
            if(expectedWave==0 || s.Wave!=expectedWave) return;
            var p=session.Me;
            if(p.Cards!=expectedCards || p.Tactic!=expectedTactic) {
                Debug.LogError("[proof] draft not applied wave="+s.Wave);Application.Quit(4);return;
            }
            Debug.Log("[proof] draft verified wave="+s.Wave+" cards="+Career.Count((int)p.Cards)+" tactic="+p.Tactic);
            expectedWave=0;
        }
    }
}
