using UnityEngine;
using V=UnityEngine.Vector3;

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

        bool measuredCombo;
        MeshFilter renderedEdge;
        V releaseOrigin,releaseAxis,releaseForward;
        readonly int[] sampleCount=new int[4];
        float maxDrift;
        // Inspect the submitted mesh while the real camera is moving. The
        // surround, bright core and glints all use the same release axis.
        void MeasureSteel(int step,float t)
        {
            if(t==0) {
                var cam=view.transform;
                releaseAxis=arenaRoot.InverseTransformDirection(cam.rotation*BladeStroke.Direction(step)).normalized;
                releaseForward=arenaRoot.InverseTransformDirection(cam.forward);
                releaseOrigin=arenaRoot.InverseTransformPoint(cam.position-cam.up*.066f);
                return;
            }
            if(t<Strike.Contact(step) || t>.73f) return;
            if(!renderedEdge) renderedEdge=arenaRoot.Find("Drawn steel").GetComponent<MeshFilter>();
            var points=renderedEdge.sharedMesh.vertices;
            if(!renderedEdge.GetComponent<MeshRenderer>().enabled || points.Length<14*4) {
                Debug.LogError("[proof] missing steel during release");
                Application.Quit(4);return;
            }
            var edge=new BladeStroke.Edge(step,t,Strike.Reach(session.Me));
            var center=releaseOrigin+releaseForward*edge.Distance;
            for(int i=0;i<14;i++) {
                int j=4*i;
                V a=(points[j]+points[j+3])*.5f,b=(points[j+1]+points[j+2])*.5f;
                maxDrift=Mathf.Max(maxDrift,V.Cross(b-a,releaseAxis).magnitude);
                if(i>=4) continue;
                maxDrift=Mathf.Max(maxDrift,V.Distance(a,center+releaseAxis*edge.Start));
                maxDrift=Mathf.Max(maxDrift,V.Distance(b,center+releaseAxis*edge.End));
            }
            sampleCount[step]++;
        }

        // Sample after the actual grip and blade poses have been computed.
        void CaptureStrike()
        {
            int step=weapon.StrikeStep;
            if(step<0) return;
            float t=weapon.StrikePhase;
            if(step==0) measuredCombo=true;
            else if(!measuredCombo) MeasureSteel(step,t);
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
                Debug.Log("[proof] straight mesh frames="+sampleCount[1]+","+sampleCount[2]+","+sampleCount[3]+
                    " maxDriftMeters="+maxDrift);
                if(!(maxDrift<.0001f) || sampleCount[1]<2 || sampleCount[2]<2 || sampleCount[3]<2) {
                    Debug.LogError("[proof] released edge moved off its fixed line");
                    Application.Quit(4);return;
                }
                Debug.Log("[proof] three straight cuts and hammer complete hits="+p.Hits+" damage="+p.Damage);
                Application.Quit(); return;
            }
            Pilot();
        }
    }
}
