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
            bool hammer=activeId==6;
            float shift=hammer?Hold(t,.098f,.32f,.692f,.878f):Hold(t,.084f,.256f,.767f,.918f);
            float lead=Hold(t,.24f,.382f,.663f,.827f);
            float release=4*shift*(1-shift);
            if(hammer) {
                // Start from the braced position and re-grip. Keep both
                // palms on the handle while the head indexes on its bearing.
                float rotate=quick?-69*Hold(t,.292f,.428f,.57f,.713f):98*Hold(t,.42f,.555f,.656f,.793f);
                mechanic[g].localRotation=Quaternion.AngleAxis(rotate,V.forward);
                mechanic[g].localPosition=V.forward*(.022f*(quick?Hold(t,.446f,.512f,.55f,.618f):Hold(t,.517f,.573f,.616f,.68f)));
                float travel=Mathf.Lerp(HammerGrip,quick?.244f:.398f,shift);
                support[g].localPosition=At(-.034f*release,-.018f*release,travel);
                grip[g].localPosition=V.back*(.059f*lead);
            } else {
                // Let go of the pommel first. The empty hand drops below the
                // frame rather than reaching through the edge during the turn.
                V rest=At(-.029f,-.008f,-.109f);
                var hand=support[g];
                V low=At(-.143f,-.36f,.318f);
                V target=Quaternion.Inverse(hands.localRotation)*(low-hands.localPosition);
                Quaternion relax=Quaternion.Inverse(hands.localRotation)*Quaternion.Euler(-17,19,-9);
                if(quick) {
                    target=At(-.057f,-.012f,-.132f);
                    relax=Quaternion.AngleAxis(-14,V.forward);
                }
                Reach(hand,rest,target,relax,shift,At(-.092f,-.076f,0));
                grip[g].localPosition=V.forward*((quick?.021f:.034f)*lead);
            }
            Pivot(fingers[g],At(-.026f,.02f,-.109f),Quaternion.AngleAxis(hammer?38*release:24*shift,V.forward));
            Pivot(index[g],At(.026f,.02f,.032f),Quaternion.AngleAxis(-lead*(1-lead)*39,V.forward));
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
            var under=At(-.093f,-.062f,0);
            var outside=At(-.123f,-.034f,0);
            if(quick) {
                switch(activeId) {
                    case 0: // Straighten the trigger finger and ease the slide back a few mm.
                        bolt.localPosition+=V.back*(.014f*Hold(t,.41f,.49f,.561f,.6f));
                        Touch(At(-.025f,-.037f,-.028f)+bolt.localPosition,Quaternion.Euler(2,17,-12),
                              Hold(t,.23f,.373f,.61f,.776f),under);
                        break;
                    case 1: // Check the sight hood with the support thumb.
                        Touch(At(-.063f,.044f,.047f),Quaternion.Euler(6,19,-10),
                              Hold(t,.19f,.37f,.54f,.708f),outside);
                        break;
                    case 2:
                        bolt.localPosition=V.back*(.074f*Hold(t,.327f,.492f,.61f,.702f));
                        support[g].localPosition=bolt.localPosition;
                        break;
                    case 3:
                        bolt.localPosition=V.back*(.034f*Hold(t,.48f,.552f,.606f,.675f));
                        Touch(At(-.085f,-.042f,.018f)+bolt.localPosition,Quaternion.Euler(-8,12,-14),
                              Hold(t,.25f,.445f,.684f,.805f),outside);
                        break;
                    case 4: // Inspect the spare shells on the left side.
                        Touch(At(-.074f,-.047f,.026f-.066f*Ease((t-.39f)/.21f)),Quaternion.Euler(-9,17,-11),
                              Hold(t,.18f,.36f,.6f,.76f),outside);
                        break;
                    case 7:
                        float adjust=Hold(t,.603f,.663f,.716f,.789f);
                        Pivot(part,At(0,.15f,.061f),Quaternion.Euler(0,-61*adjust,0));
                        Touch(At(-.036f,.144f,.055f),Quaternion.Euler(-3,20-16*adjust,-14),
                              Hold(t,.421f,.593f,.797f,.923f),outside);
                        break;
                    case 8:
                        bolt.localPosition=V.back*(.039f*Hold(t,.349f,.419f,.461f,.497f));
                        Touch(At(-.072f,-.038f,.016f)+bolt.localPosition,Quaternion.Euler(-14,13,-24),
                              Hold(t,.184f,.331f,.51f,.704f),outside);
                        break;
                }
            } else
            switch(activeId)
            {
                case 0: {
                    float pull=Hold(t,.26f,.34f,.38f,.431f);
                    bolt.localPosition+=V.back*(.032f*pull);
                    Touch(At(-.033f,-.032f,-.026f)+bolt.localPosition,Quaternion.Euler(9,18,-22),
                          Hold(t,.1f,.241f,.434f,.54f),outside);
                    float draw=Hold(t,.568f,.634f,.752f,.814f);
                    float show=Hold(t,.614f,.668f,.717f,.758f);
                    Pivot(mag,At(0,-.15f,-.055f),Quaternion.Euler(-28*show,-16*show,0));
                    mag.localPosition+=At(-.023f,-.122f,-.036f)*draw+At(-.116f,.036f,.086f)*show;
                    V bottom=mod==2?At(0,-.18f,-.068f):At(0,-.15f,-.055f);
                    Touch(mag.localRotation*(bottom+V.down*.019f)+mag.localPosition,
                          mag.localRotation*Quaternion.Euler(9,12,-7),Hold(t,.534f,.574f,.814f,.912f),under);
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
                    Pivot(part,At(0,-.033f,.124f),Quaternion.Euler(41*open,0,0));
                    // The wood and supporting glove are on the barrel side of the hinge.
                    bolt.localPosition=support[g].localPosition=part.localPosition;
                    bolt.localRotation=support[g].localRotation=part.localRotation;
                    break;
                }
                case 7: {
                    float turn=Hold(t,.3f,.404f,.44f,.506f);
                    Pivot(part,At(0,.15f,.061f),Quaternion.Euler(0,82*turn,0));
                    Touch(At(-.034f,.142f,.052f),Quaternion.Euler(-4,15+17*turn,-13),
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
