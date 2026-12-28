using UnityEngine;
using static Ac.Remix.Art;
using V=UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class Armory
    {
        static float Hold(float t,float reach,float gripAt,float loose,float home)
            => Ease((t-reach)/(gripAt-reach))*Ease((home-t)/(home-loose));
        static void Pivot(Transform part,V center,Quaternion rotation)
        {
            part.localRotation=rotation;
            part.localPosition=center-rotation*center;
        }
        static void Reach(Transform hand,V rest,V contact,Quaternion wrist,float blend,V arc)
        {
            hand.localRotation=Quaternion.Slerp(Quaternion.identity,wrist,blend);
            hand.localPosition=V.Lerp(rest,contact,blend)-hand.localRotation*rest+arc*(4*blend*(1-blend));
        }
        void InspectHandle(int g,float t)
        {
            float left=Hold(t,.12f,.33f,.73f,.89f);
            float right=Hold(t,.25f,.42f,.67f,.79f);
            bool hammer=activeId==6;
            if(hammer) {
                float rotate=Hold(t,.34f,.6f,.69f,.85f);
                mechanic[g].localRotation=Quaternion.AngleAxis(rotate*108,V.forward);
                mechanic[g].localPosition=V.forward*(.026f*Hold(t,.53f,.61f,.66f,.71f));
            }
            // Slide the lead glove clear of the rear hand before regripping.
            float relax=4*left*(1-left);
            if(hammer) {
                float pass=Hold(t,.14f,.21f,.81f,.88f);
                support[g].localPosition=At(-.088f*pass*(1-left),-.018f*relax,.407f*left);
                grip[g].localPosition=At(.008f*right,0,-.095f*right);
            } else {
                support[g].localPosition=At(-.008f*relax,0,-.023f*left);
                grip[g].localPosition=V.forward*(.018f*right);
            }
            Pivot(fingers[g],At(-.026f,.02f,-.109f),Quaternion.AngleAxis(relax*(hammer?47:17),V.forward));
            Pivot(index[g],At(.026f,.02f,.032f),Quaternion.AngleAxis(-right*(1-right)*61,V.forward));
        }
        void InspectGun(int g,int rig,int mod,V palm,float t,float weight)
        {
            var bolt=slide[g];var part=mechanic[g];var mag=feed[g];
            float loose=0;
            // The trigger finger rides alongside the guard throughout the check.
            Pivot(index[g],At(.032f,rig==0?-.055f:-.067f,-.031f),Quaternion.Euler(-9*weight,21*weight,0));
            void Touch(V point,Quaternion wrist,float at,V clearance)
            {
                if(at<=0) return;
                Reach(support[g],palm,point,wrist,at,clearance);
                loose=Mathf.Max(loose,4*at*(1-at));
            }
            var under=At(-.068f,-.056f,0);
            var outside=At(-.126f,0,0);
            switch(activeId)
            {
                case 0: {
                    float pull=Hold(t,.26f,.34f,.38f,.431f);
                    bolt.localPosition+=V.back*(.032f*pull);
                    Touch(At(-.024f,.014f,-.052f)+bolt.localPosition,Quaternion.Euler(7,0,158),
                          Hold(t,.1f,.241f,.434f,.54f),outside);
                    float draw=Hold(t,.568f,.634f,.752f,.814f);
                    float show=Hold(t,.614f,.668f,.717f,.758f);
                    Pivot(mag,At(0,-.15f,-.055f),Quaternion.Euler(-28*show,-16*show,0));
                    mag.localPosition+=At(-.009f,-.129f,-.038f)*draw+At(-.041f,.031f,.155f)*show;
                    V bottom=mod==2?At(0,-.18f,-.068f):At(0,-.15f,-.055f);
                    Touch(mag.localRotation*(bottom+V.down*.019f)+mag.localPosition,
                          mag.localRotation*Quaternion.Euler(17,-13,6),Hold(t,.534f,.574f,.814f,.912f),under);
                    break;
                }
                case 1: {
                    float pull=Hold(t,.59f,.66f,.699f,.75f);
                    bolt.localPosition=V.back*(.041f*pull);
                    Touch(At(-.073f,-.038f,.021f)+bolt.localPosition,Quaternion.Euler(-14,14,-24),
                          Hold(t,.42f,.57f,.75f,.88f),outside);
                    break;
                }
                case 2: {
                    float pumpBack=Hold(t,.21f,.32f,.6f,.73f);
                    bolt.localPosition=V.back*(.075f*pumpBack);
                    support[g].localPosition=bolt.localPosition;
                    Pivot(part,At(0,-.052f,.119f),Quaternion.Euler(-51*Hold(t,.42f,.52f,.664f,.728f),0,0));
                    break;
                }
                case 3: {
                    float lift=Hold(t,.398f,.517f,.61f,.721f);
                    Pivot(part,At(-.05f,0,.085f),Quaternion.Euler(0,0,-22*lift));
                    V link=part.localPosition+part.localRotation*At(-.093f,-.147f,.107f);
                    Touch(link,Quaternion.Euler(-8,0,4),Hold(t,.23f,.39f,.72f,.865f),under);
                    bolt.localPosition=V.back*(.027f*Hold(t,.67f,.73f,.744f,.781f));
                    break;
                }
                case 4: {
                    float open=Hold(t,.32f,.459f,.683f,.752f);
                    Pivot(part,At(0,-.033f,.124f),Quaternion.Euler(57*open,0,0));
                    // The wood and supporting glove are on the barrel side of the hinge.
                    bolt.localPosition=support[g].localPosition=part.localPosition;
                    bolt.localRotation=support[g].localRotation=part.localRotation;
                    break;
                }
                case 7: {
                    float turn=Hold(t,.3f,.404f,.44f,.506f);
                    Pivot(part,At(0,.15f,.061f),Quaternion.Euler(0,82*turn,0));
                    Touch(At(-.032f,.144f,.126f),Quaternion.Euler(6,51+26*turn,9),
                          Hold(t,.173f,.297f,.513f,.599f),outside);
                    float pull=Hold(t,.675f,.742f,.765f,.825f);
                    bolt.localPosition=V.back*(.09f*pull);
                    Touch(At(-.073f,-.036f,.018f)+bolt.localPosition,Quaternion.Euler(-14,14,-23),
                          Hold(t,.599f,.664f,.831f,.921f),outside);
                    break;
                }
                case 8: {
                    float draw=Hold(t,.549f,.631f,.703f,.778f);
                    Pivot(mag,At(0,-.121f,.121f),Quaternion.Euler(-5*draw,13*draw,-11*draw));
                    mag.localPosition+=At(-.019f,-.082f,.021f)*draw;
                    V anchor=mod==3?At(-.046f,-.172f,.117f):At(0,-.132f,.119f);
                    Touch(mag.localPosition+mag.localRotation*anchor,mag.localRotation*Quaternion.Euler(-11,0,-12),
                          Hold(t,.41f,.544f,.788f,.893f),under);
                    break;
                }
            }
            float x=rig==0?-.015f:rig==1?-.046f:-.059f;
            V knuckles=At(x,palm.y,palm.z-.015f);
            Pivot(fingers[g],knuckles,Quaternion.AngleAxis(-32*loose-4*weight,V.forward));
        }
    }
}
