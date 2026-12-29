using UnityEngine;
using static Ac.Remix.Art;
using V=UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class RemixGame
    {
        int observedChains;
        int lastCast,bindEnd;
        V boundAt;
        // Exercise the real input stream and projection. Never edit the
        // replicated cast, player coordinates, immunity or time scale.
        void StudyCast(State s)
        {
            var a=s.Cast;
            var spec=Data.Casts[s.BossId];
            var p=session.Me;
            pose.X=pose.Z=0;pose.Held=0;
            if(s.BossId==0) {
                if(a.Age==0 && lastCast==0) pose.Z=1;
                for(int i=0;i<session.Herd.Count;i++) {
                    var b=session.Herd.Rows[i];
                    if(b.Breed!=Breed.Boss) continue;
                    V dir=XZ(b.At)-XZ(p.At);
                    pose.Yaw=Mathf.Atan2(dir.x,dir.z)*Mathf.Rad2Deg;
                    pose.Pitch=Mathf.Atan2(.32f,dir.magnitude)*Mathf.Rad2Deg;
                    break;
                }
                if(a.Gauge>0) pose.Held=Held.Aim;
                if(a.Gauge>=114) Capture("gaze");
                if(p.Bound>0) {
                    if(bindEnd==0) {
                        boundAt=XZ(p.At);
                        bindEnd=s.Elapsed+p.Bound;
                        Press(Op.Dash);
                        Press(Op.Fire);
                    }
                    pose.X=1;
                    if(p.Dash!=0 || (XZ(p.At)-boundAt).sqrMagnitude>.0004f ||
                        s.Elapsed+p.Bound!=bindEnd) {
                        Debug.LogError("[proof] invalid bind");Application.Quit(4);return;
                    }
                    if(p.Bound<207) Capture("bound");
                }
            } else {
                pose.Pitch=s.BossId==5 || s.BossId==7 || s.BossId==12?-2:
                    s.BossId==4 || s.BossId==3 || s.BossId==9 || s.BossId==10?-13:s.BossId==8?-28:-22;
                if(s.BossId==12 && a.Age>0 && a.Beat(12)==0 && a.Time(12)>Signature.Strike(12)+3) {
                    pose.X=1;
                    pose.Pitch=-18;
                }
                if(s.BossId==7) {
                    for(int i=0;i<session.Herd.Count;i++) {
                        var b=session.Herd.Rows[i];
                        if(b.Breed!=Breed.Boss) continue;
                        V dir=XZ(b.At)-XZ(p.At);
                        pose.Yaw=Mathf.Atan2(dir.x,dir.z)*Mathf.Rad2Deg-s.RecoilYaw;
                        pose.Pitch=Mathf.Atan2(.36f,dir.magnitude)*Mathf.Rad2Deg-s.RecoilPitch;
                        break;
                    }
                    if(a.Age>40 && !a.Broken) pose.Held=Held.Automatic|Held.Aim;
                }
            }
            if(a.Age>0) {
                if(lastCast==0) Debug.Log("[proof] cast="+s.BossId+" age="+a.Age+" length="+spec.Length);
                lastCast=a.Age;
                if(a.Age>16) Capture("tell");
                if(a.Age>spec.Lead+spec.Beat*.4f) Capture("signature");
                if(a.Age>spec.Lead+spec.Beat*.86f) Capture("impact");
                int impact=Signature.Strike(s.BossId);
                if(impact>=0 && a.Time(s.BossId)>=impact) Capture("strike");
                if(a.Marked(session.Slot)) Capture("marked");
                if(s.BossId==12 && a.Beat(12)==1 && a.Time(12)>=Signature.Strike(12)) Capture("still");
                if(s.BossId==13 && a.Beat(13)==2 && a.Time(13)>=Signature.Strike(13)) Capture("grid");
                if(s.BossId==5 && a.Time(5)>=27) Capture("sweep");
                if(a.Broken) Capture("broken");
                if(a.Beat(s.BossId)>0 && a.Time(s.BossId)>spec.Beat*.35f) Capture("return");
            }
            if(s.Elapsed>30*Data.Hz) { Debug.LogError("[proof] missing cast");Application.Quit(4); }
            if(a.Age>0 || lastCast==0 || p.Bound>0) return;
            bool ok=lastCast>=spec.Length-10 && p.Hp>0 &&
                (s.BossId!=0 || bindEnd>0 && s.Elapsed>=bindEnd && p.Shots==1);
            Debug.Log("[proof] signature complete id="+s.BossId+" age="+lastCast+" shots="+p.Shots+" bindEnd="+bindEnd);
            Application.Quit(ok?0:4);
        }
        void ObserveChallenge(State s)
        {
            if(s.BossId!=ChallengeBoss || s.Map!=Data.BossHome[ChallengeBoss] || s.Quota!=0) {
                Debug.LogError("[proof] wrong challenge room");Application.Quit(4);return;
            }
            int heads=0,body=0,hp=0;
            var h=session.Herd;
            for(int i=0;i<h.Count;i++) {
                var row=h.Rows[i];
                if(row.Breed!=Breed.Boss && (row.Flags&32)==0) {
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
