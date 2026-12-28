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
        static readonly float[] Seconds={3.04f,3.25f,3.12f,3.82f,3.34f,3.68f,3.72f,3.9f,2.68f};
        static readonly float[] QuickSeconds={2.52f,2.73f,2.57f,2.93f,2.58f,2.84f,3.05f,2.85f,2.5f};
        static readonly PoseKey[][] Poses={
            // Pistol: raise one-handed, check the slide, then bring the magazine to eye level.
            new[]{K(.13f,121,-82,381,-29,-11,-11), K(.24f,71,-31,346,-19,-43,6),
                  K(.37f,76,-23,359,-16,-55,11), K(.45f,74,-34,337,-13,-48,8),
                  K(.59f,102,42,397,-33,-25,2), K(.69f,86,58,392,-26,-28,6),
                  K(.77f,76,39,388,-31,-27,4), K(.82f,81,16,373,-25,-22,0)},
            // Rifle: look through the sight first, then roll out to reach the charging handle.
            new[]{K(.164f,5,-98,389,-1,-2,1), K(.26f,2,-96,362,0,0,0),
                  K(.405f,41,-93,391,7,-23,21), K(.55f,149,-45,466,4,-62,12),
                  K(.682f,185,-27,438,7,-68,8), K(.76f,150,-44,466,3,-63,10),
                  K(.883f,198,-117,446,-4,-28,5)},
            // Pump: pull the fore-end down and back. Angle the underside toward the eye.
            new[]{K(.18f,154,-105,437,-36,-20,4), K(.31f,130,-51,413,-23,-26,-13),
                  K(.47f,143,4,438,4,-54,-39), K(.584f,126,-4,437,10,-65,-47),
                  K(.66f,132,-29,448,8,-64,-44), K(.758f,158,-73,492,-15,-41,-12)},
            // Belt gun: start low and level, lift the belt instead of flipping the receiver.
            new[]{K(.136f,239,-222,498,-3,-22,-9), K(.23f,262,-151,536,4,-45,-4),
                  K(.386f,218,-57,529,5,-62,12), K(.531f,158,-29,467,2,-56,22),
                  K(.61f,172,-26,479,4,-55,20), K(.754f,226,-107,522,-8,-35,1),
                  K(.88f,219,-196,487,-2,-19,-7)},
            // Break action: the support hand carries the barrels, the breech lifts toward us.
            new[]{K(.148f,70,-74,401,-33,-6,-9), K(.31f,85,-43,393,-22,-24,-6),
                  K(.448f,96,-51,446,10,-55,16), K(.57f,64,-68,413,19,-46,21),
                  K(.675f,70,-70,424,15,-52,20), K(.754f,63,-91,428,-28,-18,1),
                  K(.813f,83,-115,449,-17,-9,-4)},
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
            new[]{K(.154f,68,-174,552,8,-17,8), K(.286f,126,-135,504,18,-54,23),
                  K(.42f,151,-129,528,20,-63,25), K(.533f,112,-144,539,8,-37,24),
                  K(.671f,221,-93,597,-7,-62,8), K(.751f,244,-51,576,-13,-63,3),
                  K(.856f,157,-101,575,-8,-48,1)},
            // SMG: brief outward cant, quick change of side, tug the magazine and seat it.
            new[]{K(.11f,54,-119,414,-13,17,22), K(.214f,12,-53,376,-21,14,36),
                  K(.33f,111,-116,412,-15,-25,-7), K(.45f,146,-73,412,-3,-54,-28),
                  K(.614f,121,20,408,-10,-45,-18), K(.715f,115,17,397,-15,-47,-16),
                  K(.796f,109,-59,422,-8,-28,-7), K(.848f,142,-51,411,-15,-25,6)}
        };
        // Alternate, shorter checks have their own paths and specific hand actions.
        static readonly PoseKey[][] QuickPoses={
            new[]{K(.18f,34,-91,363,-5,6,11),K(.37f,16,-75,302,2,2,32),K(.58f,50,-54,325,6,-18,26),K(.77f,120,-77,374,-19,-31,6)},
            new[]{K(.21f,121,-118,483,-21,-41,-7),K(.42f,75,-139,458,-19,-39,14),K(.61f,78,-89,426,-6,-51,26),K(.79f,132,-134,473,8,-24,11)},
            new[]{K(.18f,155,-166,442,-29,-21,-6),K(.36f,98,-75,457,-16,-52,14),K(.49f,103,-36,408,-11,-61,20),K(.64f,110,-37,417,-9,-55,15),K(.724f,129,-83,479,-17,-42,6)},
            new[]{K(.2f,124,-127,517,-28,-22,13),K(.36f,88,-99,499,-11,-31,28),K(.59f,77,-74,522,6,-35,29),K(.74f,131,-123,531,-2,-27,21)},
            new[]{K(.17f,147,-31,416,-14,-37,7),K(.378f,127,-37,392,-9,-66,24),K(.57f,135,-22,419,-3,-55,26),K(.69f,130,-73,362,-5,-47,17),K(.773f,138,-72,413,-15,-38,5)},
            new[]{K(.19f,131,-222,433,-53,-31,-7),K(.39f,174,-199,359,-44,-25,-16),K(.54f,149,-158,368,-47,-10,24),K(.74f,183,-148,463,-41,-13,32)},
            new[]{K(.18f,265,-212,522,-13,-42,-9),K(.33f,257,-91,558,-8,-68,-3),K(.57f,235,-31,494,-2,-65,7),K(.72f,206,-99,514,-14,-53,1)},
            new[]{K(.23f,24,-137,519,-3,-1,0),K(.375f,8,-123,455,-1,0,0),K(.53f,25,-172,503,8,-27,12),K(.688f,111,-171,536,19,-54,24),K(.779f,132,-136,541,17,-48,19)},
            new[]{K(.15f,128,-139,412,-32,-38,12),K(.29f,122,-47,355,-13,-64,22),K(.46f,106,-29,354,-4,-62,10),K(.57f,121,-54,366,-8,-52,16),K(.716f,84,-91,382,-10,-21,7)}
        };
        float viewAngle;
        readonly bool[] moved=new bool[3];
        readonly bool[] quickNext=new bool[9];
        bool quick;
        float duration;
        public int InspectFrame => Inspecting?(int)((duration-inspect)*24):-1;
        public void CancelInspect() => inspect=0;
        public void Inspect()
        {
            if(!Inspecting && activeId>=0 && lower<=.04f && slash<=0 && recoil<=0 && pump<=0)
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
