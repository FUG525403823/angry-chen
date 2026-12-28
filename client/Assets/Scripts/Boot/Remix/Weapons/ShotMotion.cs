using UnityEngine;
using V=UnityEngine.Vector3;
using static Ac.Remix.Art;

namespace Ac.Remix
{
    // Cosmetic travel only. The separate aim offset is shared with the
    // simulation and never reads the transform of a moving gun or sight.
    internal readonly struct ShotMotion
    {
        public readonly V Grip, Angles;
        public readonly float Slide, Unlock, Flash;
        ShotMotion(V grip,V angles,float slide,float unlock,float flash)
        {
            Grip=grip;Angles=angles;Slide=slide;Unlock=unlock;Flash=flash;
        }
        public static float EjectAt(int id) => id==7?.238f:id==2?.163f:id==4?.102f:id==8?.016f:.025f;
        public void Cycle(Transform action,float lockBack=0)
        {
            var axis=V.up*.007f;
            var rot=Quaternion.AngleAxis(-Unlock,V.forward);
            action.localRotation=rot;
            action.localPosition=axis-rot*axis-V.forward*Mathf.Max(Slide,lockBack);
        }
        public static ShotMotion Sample(int id,int step,float age,int sustained=0)
        {
            if(age>=.48f || id==5 || id==6) return default;
            var path=Data.Patterns[id].Kicks;
            var impulse=path[step%path.Length];
            float up=impulse.Rise, side=impulse.Side;
            float Smooth(float a,float b) => Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,age));
            float Pulse(float start,float peak,float end) => Smooth(start,peak)*(1-Smooth(peak,end));
            // Shoulder translation leads muzzle lift. A delayed counter-motion
            // follows the support hand rather than mirroring the camera.
            float Lift(float peak,float end) => up*(.34f+.66f*Smooth(0,peak))*(1-Smooth(peak,end));
            float Back(float end) => 1-Smooth(0,end);
            V grip,angles;
            float slide, unlock=0, flash;
            switch(id) {
                case 0: { // Sharp wrist hinge, quick dip as the slide closes.
                    float flip=Lift(.035f,.154f)-.19f*Pulse(.115f,.158f,.217f);
                    grip=At(6*side*flip,12*flip,-51*Back(.101f));
                    angles=At(-14*flip,side*1.9f*flip,-side*5*flip);
                    slide=46*Back(.091f); flash=Back(.054f);
                    break;
                }
                case 1: { // Short, shouldered impulse following the burst path.
                    float lift=Lift(.026f,.123f)-.1f*Pulse(.081f,.116f,.168f);
                    grip=At(5*side*lift,9*lift,-62*Back(.092f));
                    angles=At(-6.2f*lift,side*2.4f*lift,-side*3.8f*lift);
                    slide=43*Back(.082f); flash=Back(.06f);
                    break;
                }
                case 2: { // Straight up, then pull the fore-end beneath the barrels.
                    float lift=Lift(.064f,.215f)-.31f*Pulse(.163f,.253f,.403f);
                    slide=85*Pulse(.104f,.214f,.391f);
                    grip=At(-4*lift,25*lift,-89*Back(.16f)-slide*.26f);
                    angles=At(-15*lift,-1.3f*lift,2.2f*lift+slide*.029f);
                    flash=1.28f*Back(.086f);
                    break;
                }
                case 3: { // A heavy first stroke, then the stock finds the shoulder.
                    float brace=1-.047f*sustained;
                    float lift=Lift(.041f,.172f)*brace;
                    float clack=Pulse(.056f,.093f,.154f)*brace;
                    grip=At(10*side*lift,11*lift-6*clack,-81*brace*Back(.109f)-18*clack);
                    angles=At(-7.2f*lift+1.9f*clack,side*3.7f*lift,-side*5.3f*lift);
                    slide=48*Back(.092f); flash=1.17f*Back(.068f);
                    break;
                }
                case 4: { // The firing tube torques the pair. No sliding fore-end.
                    float flip=Lift(.052f,.216f)-.24f*Pulse(.169f,.254f,.345f);
                    float roll=side*(Lift(.083f,.268f)-.19f*Pulse(.19f,.29f,.374f));
                    grip=At(26*roll,26*flip,-101*Back(.151f));
                    angles=At(-19*flip,5.9f*roll,-10.4f*roll);
                    slide=0; flash=1.53f*Back(.091f);
                    break;
                }
                case 7: { // Long axial shove, delayed manual bolt cycle.
                    float lift=Lift(.076f,.319f)-.1f*Pulse(.28f,.36f,.465f);
                    unlock=51*Smooth(.079f,.156f)*(1-Smooth(.339f,.413f));
                    slide=104*Pulse(.15f,.244f,.345f);
                    grip=At(2*lift,16*lift,-112*Back(.232f));
                    angles=At(-9.1f*lift,.42f*lift,-1.6f*lift+unlock*.043f);
                    flash=1.26f*Back(.076f);
                    break;
                }
                default: { // Compact SMG: short lateral snap in a moving burst.
                    float tap=Lift(.017f,.078f)-.15f*Pulse(.049f,.076f,.102f);
                    grip=At(13*side*tap,5*tap,-35*Back(.061f));
                    angles=At(-3.9f*tap,side*3*tap,side*5.6f*tap);
                    slide=31*Back(.053f); flash=.82f*Back(.048f);
                    break;
                }
            }
            return new ShotMotion(grip*.001f,angles,slide*.001f,unlock,flash);
        }
    }
}
