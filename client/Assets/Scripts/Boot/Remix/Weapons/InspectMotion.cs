using UnityEngine;
using static Ac.Remix.Art;
using V=UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class Armory
    {
        // A pose locates the grip in camera space, in millimetres. Timings are
        // fractions of a whole inspection, including the return to the live stance.
        readonly struct PoseKey
        {
            public readonly float At;
            public readonly V Grip;
            public readonly Quaternion Turn;
            public PoseKey(float t,float x,float y,float z,float pitch,float yaw,float roll)
            {
                At=t;Grip=new V(x,y,z)*.001f;Turn=Quaternion.Euler(pitch,yaw,roll);
            }
        }
        static PoseKey K(float t,float x,float y,float z,float pitch,float yaw,float roll)
            => new PoseKey(t,x,y,z,pitch,yaw,roll);
        static readonly float[] Seconds={2.94f,3.26f,3.18f,3.78f,3.14f,3.58f,3.76f,3.86f,2.62f};
        static readonly PoseKey[][] Poses={
            // Lightning: bring the sights up, roll to the serrations, tip the magwell up.
            new[]{K(.16f,83,-39,338,-19,-37,23),K(.33f,49,-32,297,-8,-87,31),
                  K(.48f,59,-22,305,-5,-78,11),K(.67f,30,87,387,-8,-85,19),
                  K(.82f,70,22,374,-14,-60,2)},
            // Tempest: sight picture, broadside, charging handle.
            new[]{K(.17f,48,-99,425,-2,-18,7),K(.32f,25,-72,414,-3,-29,34),
                  K(.52f,151,-39,467,-6,-83,22),K(.72f,107,-5,456,-3,-75,23),
                  K(.85f,119,-61,486,-13,-69,2)},
            // Thunder: expose the loading gate underneath the receiver.
            new[]{K(.16f,151,-68,477,-17,-52,9),K(.33f,142,-27,461,-7,-80,-17),
                  K(.53f,113,-20,465,-3,-87,-86),K(.7f,114,-11,448,-2,-84,-103),
                  K(.84f,157,-49,494,-12,-68,-42)},
            // Belt gun: lift with both arms, dip the box, show the feed tray.
            new[]{K(.18f,198,-120,534,-15,-49,-11),K(.34f,166,-38,526,-6,-77,5),
                  K(.55f,144,0,512,-4,-83,14),K(.72f,151,-31,502,-6,-82,19),
                  K(.85f,147,-63,534,-8,-74,28)},
            // Twin barrels: raise, break open, look into both chambers, snap closed.
            new[]{K(.18f,117,-38,389,-21,-58,2),K(.32f,96,-21,395,-13,-81,21),
                  K(.49f,99,9,367,-22,-78,23),K(.66f,93,13,363,-19,-66,16),
                  K(.76f,99,-4,396,-17,-72,17),K(.83f,107,-43,405,-7,-69,9)},
            // Katana: full profile then rack the edge towards the eye.
            new[]{K(.17f,249,-127,540,-29,-47,13),K(.34f,360,-67,587,-5,-83,3),
                  K(.53f,336,-22,540,-1,-78,-33),K(.71f,240,-43,442,-8,-69,24),
                  K(.84f,279,-110,548,-18,-72,9)},
            // Sledge: transfer grip, turn the impact block and settle its weight.
            new[]{K(.19f,243,-163,583,-26,-55,2),K(.35f,335,-84,618,-7,-78,6),
                  K(.56f,243,-49,560,-4,-77,17),K(.71f,183,-78,538,-8,-66,-6),
                  K(.86f,295,-142,602,-20,-69,4)},
            // Long Night: bring the scope into focus, index the turret, check bolt.
            new[]{K(.16f,83,-107,505,-3,-26,12),K(.32f,139,-86,525,-6,-67,14),
                  K(.52f,164,-93,549,-3,-76,19),K(.67f,192,-55,547,-7,-85,5),
                  K(.83f,178,-63,560,-7,-79,-8)},
            // Glow: fast wrist roll, show the opposite cheek, pull and reseat.
            new[]{K(.14f,169,-43,411,-18,-64,44),K(.25f,129,-19,414,-4,-89,98),
                  K(.39f,108,-34,392,-8,-95,13),K(.54f,97,-4,369,-4,-86,-28),
                  K(.71f,122,15,409,-16,-68,-42),K(.83f,114,-52,413,-14,-79,-9)}
        };
        float viewAngle;
        readonly bool[] moved=new bool[3];
        public int InspectFrame => Inspecting?(int)((Seconds[activeId]-inspect)*24):-1;
        public void CancelInspect() => inspect=0;
        public void Inspect()
        {
            if(!Inspecting && activeId>=0 && lower<=.04f && slash<=0 && recoil<=0 && pump<=0)
                inspect=Seconds[activeId];
        }
        void RestoreParts(int g)
        {
            if(!moved[g]) return;
            moved[g]=false;
            ResetJoint(grip[g]);ResetJoint(index[g]);ResetJoint(fingers[g]);
            ResetJoint(support[g]);ResetJoint(mechanic[g]);ResetJoint(slide[g]);
        }
        static void ResetJoint(Transform joint)
        {
            joint.localRotation=Quaternion.identity;
            joint.localPosition=V.zero;
        }
        void Sleeves(int g,V left,V right,V leftElbow,V rightElbow)
        {
            var a=support[g];var b=grip[g];
            Forearm(leftSleeve[g],a.localPosition+a.localRotation*left,leftElbow,true);
            Forearm(rightSleeve[g],b.localPosition+b.localRotation*right,rightElbow,false);
        }
        void Present(int g,int rig,int mod,V palm,float dt)
        {
            if(inspect<=0) return;
            moved[g]=true;
            float t=1-inspect/Seconds[activeId];
            inspect=Mathf.Max(0,inspect-dt);
            PoseKey[] list=Poses[activeId];
            int i=0;
            while(i<list.Length && t>list[i].At) ++i;
            // Keep the hip pose live while strafing. Widen framing for a narrow FOV.
            float frame=Mathf.Clamp(.712f/Mathf.Tan(.5f*Mathf.Deg2Rad*viewAngle),.91f,1.3f);
            V Framed(PoseKey k) => At(k.Grip.x,k.Grip.y,k.Grip.z*frame);
            V from=i==0?hands.localPosition:Framed(list[i-1]);
            V to=i==list.Length?hands.localPosition:Framed(list[i]);
            Quaternion start=i==0?hands.localRotation:list[i-1].Turn;
            Quaternion end=i==list.Length?hands.localRotation:list[i].Turn;
            float a=i==0?0:list[i-1].At,b=i==list.Length?1:list[i].At;
            float u=Ease((t-a)/(b-a));
            float weight=Ease(t/.15f)*Ease((1-t)/.15f);
            hands.localPosition=V.Lerp(from,to,u)+V.up*(Mathf.Sin(t*11)*.004f*weight);
            hands.localRotation=Quaternion.Slerp(start,end,u);
            if(activeId==5 || activeId==6) InspectHandle(g,t);
            else InspectGun(g,rig,mod,palm,t,weight);
        }
    }
}
