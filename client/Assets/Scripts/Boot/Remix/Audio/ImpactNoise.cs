using System;
using V=UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class AudioRig
    {
        const int ImpactClipCount=56;
        static float ContactLength(int id) => id==48?.35f:id<=47?.219f:id==54?.42f:id==55?.12f:.279f;
        static double ImpactNoise(int id,double t,double q,double air,double bass)
        {
            // Decouple air displacement from contact. The first transient is
            // short enough to leave space for the next cut in a fast combo.
            if(id<=48) {
                double focus=id==48?.178:id==47?.108:.069;
                double env=Math.Exp(-Math.Abs(t-focus)*(id==48?21:39));
                double slide=id==45?810:id==46?1160:id==47?675:242;
                double whistle=Wave(slide*t*(1-.36*q));
                return env*((air-bass)*(id==48?.22:.47)+bass*(id==48?2.74:1.94)+
                       .21*whistle+.14*Wave(slide*.43*t));
            }
            double snap=Math.Exp(-t*74);
            double crush=Math.Exp(-t*19);
            double slam=Wave(72*t+1.52*(1-Math.Exp(-t*94)))*crush;
            switch(id) {
                case 49: // Fibre and a short, rounded thump.
                    return .88*slam+(air+2*bass)*snap+bass*.9*crush;
                case 50: // A strike on a riveted plate.
                    return (.8*air+1.4*bass)*snap+.79*slam+
                        (.45*Wave(911*t)+.24*Wave(2364*t)+.18*Wave(3422*t))*Math.Exp(-16*t);
                case 51: // Bright, rapidly dispersing shield contact.
                    return (.61*Wave(1092*t-1162*t*t)+.41*Wave(1598*t+317*t*t)+.19*Wave(3185*t))*
                        Math.Exp(-13*t)+.96*air*snap;
                case 52: // Brittle carapace, two small fractures.
                    return slam+(air+.6*Wave(330*t))*snap+
                        (air-bass)*(.78*Math.Exp(-Math.Abs(t-.019)*138)+.53*Math.Exp(-Math.Abs(t-.046)*112));
                case 53: // Blade bite followed by a short ring from the flat.
                    return (air+Wave(325*t))*snap+1.1*slam+
                        (.39*Wave(1734*t)+.23*Wave(3142*t))*Math.Exp(-17*t);
                case 54: // Head, compression and ground return.
                    double echo=Math.Max(0,t-.039);
                    return .94*air*snap+(1.95*bass+Wave(45*t+1.83*(1-Math.Exp(-t*85))))*Math.Exp(-10*t)
                        +.37*Wave(118*echo)*Math.Exp(-31*echo);
                default: // Weak-point latch.
                    return (Wave(1949*t)*.66+Wave(2987*t)*.38+air*.54)*Math.Exp(-39*t);
            }
        }
        public void Contact(Surface surface,int step,bool weak,bool kill,V point)
        {
            Play(49+(int)surface,point,true,step==0?.67f:step>0?.48f:.36f);
            if(step>0) Play(53,point,true,step==3?.64f:.46f);
            if(kill || weak) Play(kill?11:55,point,true,kill?.32f:.28f);
        }
    }
}
