using UnityEngine;

namespace Ac.Remix
{
    internal sealed partial class RemixGame
    {
        int proofSchool=-1;
        float abilityAt=-1, toolAt=-1, receivedAt=-1, fractureAt=-1;
        void ObserveAbility(Effect e)
        {
            if(!Testing || e.Slot!=session.Slot) return;
            if((e.Kind==Fx.Shatter || e.Kind==Fx.Split) && report==null && session.State.Mode==Mode.Challenge) {
                fractureAt=Clock;
                Debug.Log("[proof] fracture="+e.Kind+" tick="+session.State.Elapsed);
            }
            if(proofSchool<0) return;
            if(e.Kind==Fx.Ability && e.Amount==proofSchool && abilityAt<0) abilityAt=Clock;
            if(e.Kind==Fx.Tool && e.Amount==Record.tool && toolAt<0) toolAt=Clock;
            if(e.Kind==Fx.Damage && receivedAt<0) receivedAt=Clock;
            Debug.Log("[proof] cue="+e.Kind+" amount="+e.Amount+" flags="+e.Flags+" tick="+session.State.Elapsed);
        }
        void ReviewAbilities(State s)
        {
            if(abilityAt>=0 && Clock-abilityAt>.128f) Capture("core");
            if(toolAt>=0 && Clock-toolAt>.177f) Capture("utility");
            if(receivedAt>=0 && Clock-receivedAt>.064f) Capture("incoming");
            if(s.Elapsed>1140 || session.Me.Hp==0) {
                Debug.LogError("[proof] missing cue school="+proofSchool+" core="+abilityAt+" tool="+toolAt+" damage="+receivedAt);
                Application.Quit(4);return;
            }
            if(captured.Contains("core") && captured.Contains("utility") && captured.Contains("incoming")
                && captureName==null && session.Me.Hits>0) {
                Debug.Log("[proof] field cues passed school="+proofSchool+" tool="+Record.tool+" hits="+session.Me.Hits);
                Application.Quit();return;
            }
            // First receive an actual enemy blow. Use a tool and ordinary input
            // to trigger the selected opening school, without injecting events.
            if(receivedAt<0 || Clock-receivedAt<.32f) {pose.Pitch=-7;return;}
            if(toolAt<0) { if(session.Me.ToolLock==0 && captured.Add("press-tool")) Press(Op.Tool);return; }
            if(Clock-toolAt<.43f) { pose.Pitch=-16;return; }
            if(proofSchool==1 && abilityAt<0 && session.Me.DashLock==0 && session.Me.Dash==0) {
                pose.X=1;Press(Op.Dash);return;
            }
            Pilot();
        }
    }

    internal sealed partial class AudioRig
    {
        public bool CheckImpactClips()
        {
            for(int id=45;id<clips.Length;id++) {
                var sample=new float[clips[id].samples];
                if(!clips[id].GetData(sample,0)) return false;
                double sum=0;
                float peak=0;
                foreach(float v in sample) {
                    peak=Mathf.Max(peak,Mathf.Abs(v));
                    sum+=v*v;
                }
                double rms=System.Math.Sqrt(sum/sample.Length);
                Debug.Log("[proof] cue-pcm id="+id+" samples="+sample.Length+" peak="+peak+" rms="+rms);
                if(!(rms>.008 && rms<.61 && peak<.75f && sample[0]==0 && Mathf.Abs(sample[sample.Length-1])<.01f))
                    return false;
            }
            return true;
        }
    }
}
