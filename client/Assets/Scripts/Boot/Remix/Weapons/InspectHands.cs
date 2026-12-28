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
    }
}
