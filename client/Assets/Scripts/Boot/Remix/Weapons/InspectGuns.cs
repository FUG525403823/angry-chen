using UnityEngine;
using static Ac.Remix.Art;
using V=UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class Armory
    {
        static V Contact(Transform piece,V local) => piece.localPosition+piece.localRotation*local;
        void InspectGun(int g,int rig,int mod,V palm,float t,float weight)
        {
            var bolt=slide[g]; var part=mechanic[g]; var aux=accessory[g]; var mag=feed[g];
            float loose=0;
            Pivot(index[g],At(.032f,rig==0?-.055f:-.067f,-.031f),Quaternion.Euler(-9*weight,21*weight,0));
            void Touch(V point,Quaternion wrist,float at,V clearance)
            {
                if(at<=0) return;
                Reach(support[g],palm,point,wrist,at,clearance);
                loose=Mathf.Max(loose,4*at*(1-at));
            }
            // Intervals are half-open so one detent sounds once even if the
            // render frame skips over it. No callbacks survive an interruption.
            void Click(float at,int sound,float volume=.27f)
            {
                if(t<=at && 1-inspect/duration>at) audio.Play(sound,hands.position,true,volume);
            }
            V under=At(-.081f,-.066f,0), outside=At(-.121f,-.033f,0);
            // Change contact on the same side of the receiver without a
            // detour back to the fore-end between two adjacent checks.
            void Transfer(V from,Quaternion a,V to,Quaternion b,float u,float reach,V arc)
            {
                float travel=4*u*(1-u);
                Touch(V.Lerp(from,to,u)+arc*travel,Quaternion.Slerp(a,b,u),reach,outside);
                loose=Mathf.Max(loose,travel);
            }
            switch(activeId) {
                case 0: {
                    // Pinch the slide from the rear; on an empty gun it is already locked.
                    float pull=quick?Hold(t,.4f,.491f,.56f,.632f):Hold(t,.235f,.317f,.397f,.446f);
                    bolt.localPosition=V.back*Mathf.Max(-bolt.localPosition.z,pull*(quick?.031f:.045f));
                    float check=quick?Hold(t,.241f,.39f,.641f,.781f):Hold(t,.102f,.223f,.444f,.535f);
                    Touch(At(-.024f,.001f,-.057f)+bolt.localPosition,Quaternion.Euler(12,18,-23),check,outside);
                    Click(quick?.49f:.313f,23);Click(quick?.628f:.442f,14);
                    if(quick) break;
                    float draw=Hold(t,.561f,.627f,.756f,.818f);
                    float show=Hold(t,.609f,.665f,.721f,.769f);
                    V bottom=mod==2?At(0,-.19f,-.07f):At(0,-.15f,-.055f);
                    Pivot(mag,bottom,Quaternion.Euler(-34*show,-18*show,19*show));
                    mag.localPosition+=At(-.007f,-.136f,-.041f)*draw+At(-.171f,.095f,.04f)*show;
                    Touch(Contact(mag,bottom+V.down*.013f),mag.localRotation*Quaternion.Euler(9,12,-7),
                          Hold(t,.522f,.565f,.822f,.917f),under);
                    Click(.571f,24,.18f);Click(.816f,14,.32f);
                    break;
                }
                case 1: {
                    // Flip the optic out of the line of sight around the rail,
                    // look over the irons and fold back before pulling the handle.
                    float flip=quick?Hold(t,.303f,.395f,.573f,.656f):Hold(t,.299f,.363f,.435f,.505f);
                    V hinge=At(-.031f,.06f,.044f);
                    Pivot(part,hinge,Quaternion.AngleAxis(89*flip,V.forward));
                    V pad=Contact(part,At(-.04f,.082f,.05f));
                    float reach=quick?Hold(t,.134f,.293f,.664f,.795f):Hold(t,.162f,.294f,.787f,.889f);
                    if(!quick) bolt.localPosition=V.back*(.059f*Hold(t,.624f,.701f,.749f,.784f));
                    Transfer(pad+At(-.028f,-.053f,-.021f),Quaternion.Euler(-7,19,-19+18*flip),
                             At(-.071f,-.047f,.004f)+bolt.localPosition,Quaternion.Euler(-14,14,-24),
                             quick?0:Ease((t-.51f)/.109f),reach,V.left*.033f);
                    Click(quick?.39f:.36f,24);Click(quick?.65f:.5f,24);
                    if(quick) break;
                    Click(.699f,23);Click(.779f,14,.35f);
                    break;
                }
                case 2: {
                    // Fore-end, support palm and elevator move on different axes.
                    float pull=quick?Hold(t,.273f,.42f,.551f,.632f):Hold(t,.166f,.279f,.699f,.787f);
                    support[g].localPosition=bolt.localPosition=V.back*(.092f*pull);
                    float gate=quick?Hold(t,.353f,.437f,.518f,.58f):Hold(t,.395f,.482f,.654f,.708f);
                    Pivot(part,At(0,-.052f,.119f),Quaternion.Euler(-61*gate,0,0));
                    float raise=quick?.46f*gate:Hold(t,.46f,.535f,.61f,.679f);
                    Pivot(aux,At(0,-.049f,.109f),Quaternion.Euler(-29*raise,0,0));
                    aux.localPosition+=At(0,-.016f,-.025f)*raise;
                    Click(quick?.33f:.217f,23,.38f);Click(quick?.427f:.284f,25,.28f);
                    if(!quick) Click(.545f,24,.2f);
                    Click(quick?.624f:.778f,25,.44f);
                    break;
                }
                case 3: {
                    // Lift the lid by its rear catch, then cradle the hanging
                    // links. The quick check only rocks the belt and drum.
                    float up=quick?0:Hold(t,.208f,.342f,.688f,.796f);
                    Pivot(aux,At(0,.051f,.131f),Quaternion.Euler(73*up,0,0));
                    float lift=quick?Hold(t,.255f,.407f,.546f,.693f):Hold(t,.453f,.538f,.583f,.64f);
                    float settle=quick?Hold(t,.487f,.549f,.588f,.667f):Hold(t,.562f,.587f,.62f,.656f);
                    Pivot(part,At(-.05f,0,.085f),Quaternion.Euler(6*lift,0,-52*lift+10*settle));
                    V link=Contact(part,At(-.115f,-.145f,.093f));
                    var beltGrip=Quaternion.Euler(-9,7,-11*lift);
                    Click(quick?.29f:.475f,26);Click(quick?.594f:.611f,26,.21f);
                    if(quick) {
                        bolt.localPosition=V.back*(.044f*Hold(t,.689f,.743f,.765f,.804f));
                        Transfer(link,beltGrip,At(-.095f,-.041f,.012f)+bolt.localPosition,Quaternion.Euler(-10,14,-17),
                                 Ease((t-.611f)/.097f),Hold(t,.124f,.252f,.796f,.905f),V.left*.035f);
                        Click(.8f,25);
                    } else {
                        Transfer(Contact(aux,At(-.058f,.015f,-.064f)),Quaternion.Euler(-7+29*up,16,-15),
                                 link,beltGrip,Hold(t,.326f,.464f,.603f,.699f),Hold(t,.077f,.205f,.804f,.927f),
                                 At(-.092f,-.013f,.03f));
                        Click(.207f,24);Click(.335f,25);Click(.794f,25,.47f);
                    }
                    break;
                }
                case 4: {
                    float open=quick?Hold(t,.432f,.546f,.664f,.744f):Hold(t,.272f,.407f,.715f,.784f);
                    float extract=quick?Hold(t,.55f,.592f,.631f,.68f):Hold(t,.427f,.503f,.666f,.721f);
                    Pivot(part,At(0,-.033f,.124f),Quaternion.Euler((quick?36:54)*open,0,0));
                    bolt.localPosition=support[g].localPosition=part.localPosition;
                    bolt.localRotation=support[g].localRotation=aux.localRotation=part.localRotation;
                    aux.localPosition=part.localPosition+part.localRotation*V.back*(.024f*extract);
                    if(quick) {
                        Touch(At(-.079f,-.042f,.042f-.081f*Ease((t-.23f)/.105f)),Quaternion.Euler(-7,16,-17),
                              Hold(t,.107f,.218f,.331f,.428f),outside);
                        Click(.31f,26,.18f);
                    }
                    Click(quick?.43f:.267f,24);Click(quick?.581f:.494f,26);
                    Click(quick?.736f:.778f,25,.45f);
                    break;
                }
                case 7: {
                    // Focus ring turns about the lens. The turret indexes about
                    // its own vertical axis. Lift the bolt before drawing it.
                    if(quick) {
                        float focus=Hold(t,.288f,.415f,.532f,.706f);
                        Pivot(aux,At(0,.106f,-.09f),Quaternion.AngleAxis(-118*focus,V.forward));
                        Touch(At(-.046f,.059f,-.086f),Quaternion.Euler(-3,11,-17-31*focus),
                              Hold(t,.118f,.283f,.716f,.843f),outside);
                        Click(.32f,24,.13f);Click(.38f,24,.16f);Click(.64f,24,.14f);
                        break;
                    }
                    float dial=Hold(t,.26f,.372f,.431f,.49f);
                    Pivot(part,At(0,.15f,.061f),Quaternion.Euler(0,112*dial,0));
                    float lift=Hold(t,.597f,.649f,.807f,.851f);
                    float pull=Hold(t,.657f,.715f,.763f,.807f);
                    Pivot(bolt,At(0,.007f,0),Quaternion.AngleAxis(-53*lift,V.forward));
                    bolt.localPosition+=V.back*(.104f*pull);
                    V knob=Contact(bolt,At(-.092f,-.012f,-.047f));
                    Transfer(At(-.048f,.13f,.055f),Quaternion.Euler(-5,9+26*dial,-18),
                             knob+At(-.016f,-.046f,0),Quaternion.Euler(-9+14*lift,11,-14-21*lift),
                             Ease((t-.49f)/.103f),Hold(t,.121f,.251f,.856f,.935f),V.left*.043f);
                    Click(.287f,24,.14f);Click(.329f,24,.16f);Click(.365f,24,.14f);
                    Click(.642f,24);Click(.701f,23,.36f);Click(.798f,23);Click(.846f,25);
                    break;
                }
                case 8: {
                    // Extend the little wire stock and run the illuminated rail
                    // from breech to muzzle. Keep a drum clear of the foregrip.
                    float stock=quick?Hold(t,.186f,.293f,.481f,.587f):Hold(t,.247f,.344f,.457f,.529f);
                    part.localPosition=V.back*(.084f*stock);
                    float scan=quick?Hold(t,.233f,.425f,.484f,.61f):Hold(t,.271f,.499f,.705f,.815f);
                    aux.localPosition=V.forward*(.089f*scan);
                    Click(quick?.283f:.336f,24);Click(quick?.583f:.524f,24);
                    if(quick) {
                        bolt.localPosition=V.back*(.054f*Hold(t,.379f,.464f,.503f,.556f));
                        Touch(At(-.072f,-.038f,.016f)+bolt.localPosition,Quaternion.Euler(-14,13,-24),
                              Hold(t,.211f,.372f,.563f,.68f),outside);
                        Click(.468f,23);
                        break;
                    }
                    float draw=Hold(t,.526f,.596f,.704f,.774f);
                    float show=Hold(t,.574f,.647f,.68f,.731f);
                    V anchor=mod==3?At(-.044f,-.177f,.114f):At(0,-.148f,.12f);
                    Pivot(mag,anchor,Quaternion.Euler(-12*draw,31*show,-23*show));
                    mag.localPosition+=At(-.018f,-.092f,.021f)*draw+At(-.094f,.038f,.073f)*show;
                    Touch(Contact(mag,anchor),mag.localRotation*Quaternion.Euler(-11,0,-12),
                          Hold(t,.381f,.513f,.782f,.897f),under);
                    Click(.588f,23,.18f);Click(.774f,14,.34f);
                    break;
                }
            }
            V knuckles=At(rig==0?-.015f:rig==1?-.046f:-.059f,palm.y,palm.z-.015f);
            Pivot(fingers[g],knuckles,Quaternion.AngleAxis(-32*loose-4*weight,V.forward));
        }
    }
}
