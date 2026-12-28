using UnityEngine;
using static Ac.Remix.Art;
using V=UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class Armory
    {
        // Camera-local grip datum (mm). The muzzle is +Z, pitch up is negative.
        readonly struct PoseKey
        {
            public readonly float At;
            public readonly V Grip, Angles;
            public PoseKey(float time,V grip,V angles) { At=time; Grip=grip; Angles=angles; }
        }
        static PoseKey K(float t,float x,float y,float z,float pitch,float yaw,float roll)
            => new PoseKey(t,new V(x,y,z)*.001f,new V(pitch,yaw,roll));
        static readonly float[] Seconds={3.14f,3.47f,3.12f,3.96f,3.34f,3.68f,3.72f,3.9f,2.76f};
        static readonly float[] QuickSeconds={2.52f,2.73f,2.57f,2.93f,2.58f,2.84f,3.05f,2.85f,2.5f};
        static readonly PoseKey[][] Poses={
            // Pistol: raise one-handed, check the slide, then bring the magazine to eye level.
            new[]{K(.118f,117,-96,362,-48,-9,-12), K(.206f,80,-60,347,-27,-24,17),
                  K(.32f,55,-54,333,-5,-55,44), K(.397f,45,-39,348,1,-64,51),
                  K(.451f,73,-54,322,-11,-39,25), K(.568f,116,29,397,-38,-16,1),
                  K(.665f,109,74,401,-26,-26,6), K(.735f,92,62,384,-22,-27,4),
                  K(.82f,88,18,374,-29,-18,0), K(.864f,88,37,374,-35,-18,0)},
            // Rifle: look through the sight first, then roll out to reach the charging handle.
            new[]{K(.136f,4,-98,401,-1,-2,1), K(.222f,1,-96,362,0,0,0),
                  K(.33f,62,-88,413,2,-12,6), K(.427f,83,-67,403,-3,-16,12),
                  K(.506f,44,-85,419,2,-23,16), K(.616f,133,-50,455,5,-73,9),
                  K(.719f,155,-38,427,2,-78,3), K(.79f,120,-58,465,-2,-69,10),
                  K(.884f,157,-118,494,-7,-31,7)},
            // Pump: pull the fore-end down and back. Angle the underside toward the eye.
            new[]{K(.17f,149,-174,450,-46,-12,9), K(.286f,88,-126,353,-33,-19,-4),
                  K(.402f,146,-37,467,-12,-57,-35), K(.51f,139,-18,432,-3,-69,-62),
                  K(.636f,95,-11,406,6,-72,-71), K(.715f,118,-67,429,-11,-47,-35),
                  K(.791f,146,-118,516,-28,-20,0), K(.846f,151,-126,463,-22,-18,5)},
            // Belt gun: start low and level, lift the belt instead of flipping the receiver.
            new[]{K(.108f,225,-228,535,-4,-28,-4), K(.208f,176,-117,530,10,-45,13),
                  K(.327f,131,-122,547,15,-50,24), K(.45f,123,-105,543,9,-55,26),
                  K(.575f,145,-59,502,-3,-62,14), K(.652f,161,-70,524,-1,-63,10),
                  K(.77f,190,-108,536,4,-51,17), K(.815f,189,-141,529,8,-51,15),
                  K(.898f,215,-183,502,-8,-32,1)},
            // Break action: the support hand carries the barrels, the breech lifts toward us.
            new[]{K(.146f,90,-66,415,-28,-8,-11), K(.263f,81,-31,430,-18,-32,5),
                  K(.369f,138,-25,484,-14,-65,8), K(.474f,109,-71,438,-34,-54,21),
                  K(.565f,58,-123,383,-59,-22,14), K(.657f,7,-137,341,-66,-2,4),
                  K(.731f,22,-134,388,-62,-6,9), K(.785f,95,-112,448,-31,-21,1),
                  K(.839f,92,-94,427,-21,-21,0)},
            // Katana: free the lower hand, sight down the spine, turn the cutting edge into the light.
            new[]{K(.15f,193,-212,439,-48,-6,15), K(.30f,24,-151,373,-11,-5,7),
                  K(.4f,16,-132,362,-5,-8,-7), K(.57f,320,-58,533,-6,-67,-15),
                  K(.68f,330,-32,506,-3,-73,27), K(.764f,294,-65,496,-7,-65,34),
                  K(.88f,258,-143,499,-26,-29,11)},
            // Sledge: brace the shaft upright, swing the block into a side-on view and catch its weight.
            new[]{K(.13f,163,-226,488,-27,-23,-9), K(.32f,107,-254,494,-48,-16,4),
                  K(.419f,96,-247,523,-45,-14,7), K(.564f,245,-128,538,-18,-50,12),
                  K(.69f,256,-86,524,-7,-56,3), K(.76f,203,-161,501,-11,-38,-4),
                  K(.85f,236,-181,498,-15,-33,0)},
            // Long rifle: peer over the optic and turn the turret, then draw the bolt downstage.
            new[]{K(.15f,74,-156,527,10,-19,16), K(.271f,105,-101,468,11,-47,46),
                  K(.414f,108,-83,475,15,-58,52), K(.513f,121,-139,516,7,-34,24),
                  K(.612f,163,-65,562,-7,-67,6), K(.705f,196,-41,591,-11,-72,1),
                  K(.765f,199,-35,585,-9,-72,1), K(.829f,155,-67,593,-7,-63,6),
                  K(.877f,138,-117,531,-10,-45,3)},
            // SMG: brief outward cant, quick change of side, tug the magazine and seat it.
            new[]{K(.09f,38,-119,394,-19,21,27), K(.185f,9,-59,378,-23,24,47),
                  K(.305f,169,-97,450,-3,-63,-9), K(.406f,111,-39,435,4,-76,-14),
                  K(.539f,168,37,452,-12,-59,-7), K(.661f,167,65,430,-16,-46,8),
                  K(.748f,155,21,421,-11,-52,5), K(.807f,157,49,419,-22,-54,4),
                  K(.892f,76,-86,418,-14,-2,22)}
        };
        // Alternate, shorter checks have their own paths and specific hand actions.
        static readonly PoseKey[][] QuickPoses={
            new[]{K(.17f,2,-84,352,0,0,0),K(.31f,0,-84,303,0,0,0),K(.448f,47,-73,320,14,-8,42),
                  K(.583f,63,-51,347,16,-14,55),K(.676f,73,-71,311,3,-8,37),K(.787f,109,-103,372,-30,-18,4)},
            new[]{K(.182f,113,-149,467,-27,-28,-5),K(.31f,97,-115,462,-9,-32,18),
                  K(.457f,25,-81,401,3,-6,4),K(.575f,6,-70,394,0,0,0),K(.695f,7,-89,368,1,-1,1),K(.793f,65,-118,441,-3,-21,7)},
            new[]{K(.178f,158,-187,441,-41,-11,9),K(.296f,67,-169,398,-56,-16,18),
                  K(.421f,97,-54,402,-24,-55,22),K(.549f,126,-28,380,-12,-63,21),
                  K(.637f,91,-147,521,-41,-19,9),K(.71f,87,-115,432,-31,-18,6),K(.827f,103,-156,448,-12,-38,3)},
            new[]{K(.177f,183,-141,522,-18,-48,3),K(.302f,167,-47,523,-4,-68,3),
                  K(.44f,138,5,461,-3,-73,-6),K(.566f,120,12,435,-6,-71,-5),
                  K(.7f,142,-69,464,-13,-64,5),K(.814f,196,-96,478,-21,-42,9)},
            new[]{K(.164f,122,-62,392,-12,-51,11),K(.29f,105,-23,375,-6,-73,8),
                  K(.45f,72,-9,408,-1,-79,0),K(.532f,76,-52,430,-25,-73,5),
                  K(.677f,91,-97,409,-48,-57,22),K(.748f,125,-85,469,-33,-61,12),K(.809f,116,-76,447,-23,-52,6)},
            new[]{K(.19f,131,-222,433,-53,-31,-7),K(.39f,174,-199,359,-44,-25,-16),K(.54f,149,-158,368,-47,-10,24),K(.74f,183,-148,463,-41,-13,32)},
            new[]{K(.18f,265,-212,522,-13,-42,-9),K(.33f,257,-91,558,-8,-68,-3),K(.57f,235,-31,494,-2,-65,7),K(.72f,206,-99,514,-14,-53,1)},
            new[]{K(.19f,14,-124,518,1,-3,2),K(.32f,0,-106,431,0,0,0),K(.465f,7,-106,416,0,2,2),
                  K(.585f,97,-120,478,8,-24,19),K(.725f,144,-124,538,13,-46,18),K(.801f,151,-152,529,8,-42,7)},
            new[]{K(.119f,169,-89,462,-14,-61,5),K(.249f,116,-43,406,-11,-78,11),K(.358f,70,-42,369,1,-81,3),
                  K(.477f,42,-28,393,6,-68,2),K(.618f,90,-178,437,-41,-21,16),K(.714f,17,-89,362,-4,9,23),
                  K(.79f,15,-104,411,-7,12,16)}
        };
        float viewAngle;
        readonly bool[] moved=new bool[3];
        readonly bool[] quickNext=new bool[9];
        bool quick;
        float duration;
        public int InspectFrame => Inspecting?(int)((duration-inspect)*24):-1;
        public float InspectProgress => Inspecting?1-inspect/duration:0;
        public void CancelInspect() => inspect=0;
        public void Inspect()
        {
            if(!Inspecting && activeId>=0 && lower<=.04f && slash<=0 && shotAge>=(activeId==7?.42f:activeId==2?.4f:.18f))
            {
                quick=quickNext[activeId];
                inspect=duration=(quick?QuickSeconds:Seconds)[activeId];
            }
        }
        void RestoreParts(int g)
        {
            if(!moved[g]) return;
            moved[g]=false;
            ResetJoint(grip[g]);ResetJoint(index[g]);ResetJoint(fingers[g]);
            ResetJoint(support[g]);ResetJoint(mechanic[g]);ResetJoint(slide[g]);
            ResetJoint(accessory[g]);ResetJoint(feed[g]);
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
        // Bounded, time-weighted tangents. Only the component that reverses
        // direction should stop at a key, not the entire arm.
        static V Slope(V prev,V next)
        {
            float Tangent(float x,float y) => x*y<=0?0:2*x*y/(x+y);
            return At(Tangent(prev.x,next.x),Tangent(prev.y,next.y),Tangent(prev.z,next.z));
        }
        static V Curve(V a,V b,V c,V d,float prev,float span,float next,float u)
        {
            V baseSlope=(c-b)/span;
            V left=prev<=0?V.zero:Slope((b-a)/prev,baseSlope);
            V right=next<=0?V.zero:Slope(baseSlope,(d-c)/next);
            return V.LerpUnclamped(b,c,u*u*(3-2*u))+(left*(1-u)-right*u)*(span*u*(1-u));
        }
        void Present(int g,int rig,int mod,V palm,float dt)
        {
            if(inspect<=0) return;
            moved[g]=true;
            float t=1-inspect/duration;
            inspect=Mathf.Max(0,inspect-dt);
            if(inspect<=0) quickNext[activeId]=!quick;
            var list=(quick?QuickPoses:Poses)[activeId];
            int i=0;
            while(i<list.Length && t>list[i].At) ++i;
            float frame=Mathf.Clamp(.72f/Mathf.Tan(.5f*Mathf.Deg2Rad*viewAngle),.93f,1.32f);
            var e=hands.localEulerAngles;
            var rest=new PoseKey(0,hands.localPosition,At(Mathf.DeltaAngle(0,e.x),Mathf.DeltaAngle(0,e.y),Mathf.DeltaAngle(0,e.z)));
            PoseKey Key(int k) {
                if(k<0 || k>=list.Length) return new PoseKey(k<0?0:1,rest.Grip,rest.Angles);
                var key=list[k];
                return new PoseKey(key.At,At(key.Grip.x,key.Grip.y,key.Grip.z*frame),key.Angles);
            }
            var a=Key(i-2);var b=Key(i-1);var c=Key(i);var d=Key(i+1);
            float span=c.At-b.At,prev=b.At-a.At,next=d.At-c.At;
            float u=Mathf.Clamp01((t-b.At)/span);
            float weight=Ease(t/.14f)*Ease((1-t)/.14f);
            hands.localPosition=Curve(a.Grip,b.Grip,c.Grip,d.Grip,prev,span,next,u)
                +At(lean*.003f,Mathf.Sin(t*11)*.002f+Mathf.Sin(Time.unscaledTime*10)*bob*.003f,0)*weight;
            hands.localRotation=Quaternion.Euler(Curve(a.Angles,b.Angles,c.Angles,d.Angles,prev,span,next,u));
            if(activeId==5 || activeId==6) InspectHandle(g,t);
            else InspectGun(g,rig,mod,palm,t,weight);
        }
    }
}
