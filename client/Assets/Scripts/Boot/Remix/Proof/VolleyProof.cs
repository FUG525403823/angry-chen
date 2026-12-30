using UnityEngine;

namespace Ac.Remix
{
    internal sealed partial class RemixGame
    {
        bool reviewVolley,emptyMagazine;
        uint refilledAt;
        int volleyStart=-1;
        void ReviewVolley(State s)
        {
            var p=session.Me;
            int slot=p.Role==3?2:1;
            if(p.Role==2 || s.Elapsed>1050 || p.Hp<=0) {
                Debug.LogError("[proof] automatic volley interrupted at tick "+s.Elapsed);
                Application.Quit(4);return;
            }
            if(p.Gun!=slot) {
                if(session.SelectedGun!=slot) Press(Op.Switch,slot);
                return;
            }
            if(volleyStart<0) volleyStart=s.Elapsed;
            int elapsed=s.Elapsed-volleyStart;
            int count=p.Ammo[slot],capacity=p.Capacity[slot];
            pose.Pitch=elapsed<54?-14:-2;
            if(elapsed<26) return;
            if(!emptyMagazine) {
                if(count>0) { pose.Held=Held.Automatic;return; }
                emptyMagazine=true;
            }
            if(p.Reload==0 && count==0 && captured.Add("reload-start")) Press(Op.Reload);
            if(count<capacity) return;
            if(refilledAt==0) refilledAt=s.Tick;
            if(s.Tick<refilledAt+30) return;
            bool valid=p.Shots==capacity && weapon.ShellCount==capacity;
            Debug.Log("[proof] volley complete gun="+p.Weapon+" shots="+p.Shots+" cases="+weapon.ShellCount+
                " capacity="+capacity+" refill="+p.Ammo[slot]);
            Application.Quit(valid?0:4);
        }
        void CaptureMagazine()
        {
            var p=session.Me;
            if(volleyStart<0 || !p.Automatic) return;
            float fraction=p.Ammo[p.Gun]/(float)Mathf.Max(1,p.Capacity[p.Gun]);
            if(!Mathf.Approximately(Shader.GetGlobalFloat("_RemixMagazine"),fraction)) {
                Debug.LogError("[proof] readout out of sync");Application.Quit(4);return;
            }
            int t=session.State.Elapsed-volleyStart;
            if(t<20) return;
            if(refilledAt>0 && session.State.Tick>=refilledAt+18) Capture("refilled");
            else if(fraction==0) Capture("empty");
            else if(fraction<=.25f) Capture("low");
            else if(fraction<=.51f) Capture("half");
            else if(fraction==1) Capture("loaded");
            else if(weapon.Firing) Capture("volley");
            else if(p.Shots>=2 && p.Cooldown==1) Capture("smoke");
        }
    }
}
