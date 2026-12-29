using UnityEngine;
using static Ac.Remix.Art;
using V=UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class RemixGame
    {
        int observedChains;
        void ObserveChallenge(State s)
        {
            if(s.BossId!=ChallengeBoss || s.Map!=Data.BossHome[ChallengeBoss] || s.Quota!=0) {
                Debug.LogError("[proof] wrong challenge room");Application.Quit(4);return;
            }
            int heads=0,body=0,hp=0;
            var h=session.Herd;
            for(int i=0;i<h.Count;i++) {
                var row=h.Rows[i];
                if(row.Breed!=Breed.Boss && (row.Flags&32)==0 && s.Barrier>0) {
                    Debug.LogError("[proof] unexpected wave in challenge"); Application.Quit(4);return;
                }
                if(!row.Worm) continue;
                ++heads; body+=row.Length; hp+=row.Hp;
                if(row.Intent==Intent.Burrow) Capture("burrow");
                if(row.Intent==Intent.Leap) Capture("leap");
                if(row.Intent==Intent.Rush) Capture("drill");
                if(row.Intent==Intent.Cast) Capture("cast-"+row.Skill);
            }
            if(heads>0) {
                if(heads!=observedChains) {
                    Debug.Log("[proof] chains="+heads+" links="+body+" hp="+hp+" tick="+h.Tick+" run="+s.Run);
                    observedChains=heads;
                }
                if(heads>1) Capture("split-"+heads);
                if(s.Elapsed>85 && heads==1) Capture("worm");
            }
            for(int i=0;i<s.Count;i++) if(s.Threats[i].Kind>=15) Capture("warning-"+s.Threats[i].Kind);
        }

        // Use the replicated joint positions to line up actual rifle shots.
        // Aiming and trigger inputs travel through the normal sender and UDP.
        bool TryJoint(Player p,ref Sheep victim,ref V diff,ref bool clear)
        {
            var h=session.Herd;
            float best=float.MaxValue;
            int heads=0;
            for(int i=0;i<h.Count;i++) if(h.Rows[i].Worm) ++heads;
            if(heads>=Data.MaxChains) return false;
            for(int i=0;i<h.Count;i++) {
                var row=h.Rows[i];
                if(!row.Worm || row.Intent==Intent.Burrow) continue;
                for(int j=Data.MinLinks;j+Data.MinLinks<=row.Length;j++) {
                    var joint=h.Links[row.First+j];
                    if(joint.Wear==255) continue;
                    var offset=XZ(joint.At)-XZ(p.At);
                    float cost=Mathf.Abs(row.Length*.5f-j)*1.4f+offset.magnitude*.09f-joint.Wear;
                    if(cost>=best || offset.sqrMagnitude<1 || !PracticePath.Sight(session.State.Map,
                        XZ(p.At,1.55f+p.Height),XZ(joint.At,Data.WormRadius))) continue;
                    best=cost;victim=row;diff=offset;clear=true;
                }
            }
            return best<float.MaxValue;
        }
    }
}
