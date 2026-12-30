using System;
using V=UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class AudioRig
    {
        const int ImpactClipCount=77;
        static float ContactLength(int id) =>
            id>=69?(id==71?.287f:.201f):id>=65?(id==67?.506f:.44f):
            id>=56?(id==56?.119f:id==60?.51f:id==64?.24f:.407f):id==48?.35f:id<=47?.219f:id==54?.42f:id==55?.12f:.279f;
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
                case 56: // Hunt, twin jaws close on a mark.
                    return (.66*air+.84*Wave(1811*t))*snap+
                        .47*Wave(2716*t)*Math.Exp(-Math.Abs(t-.031)*71);
                case 57: // Compression front with a short, grainy return.
                    return (1.67*bass+Wave(51*t+1.82*(1-Math.Exp(-t*42))))*Math.Exp(-t*11)
                        +.37*air*Math.Exp(-Math.Abs(t-.087)*22);
                case 58: // A brittle ice bloom. Stagger the tiny fractures.
                    double chill=.74*Wave(2410*t-810*t*t)+.41*Wave(3299*t);
                    return (chill+.38*air)*Math.Exp(-t*15)+.78*bass*Math.Exp(-t*8)
                        +air*(.53*Math.Exp(-Math.Abs(t-.077)*77)+.32*Math.Exp(-Math.Abs(t-.146)*89));
                case 59: // Expanding ward.
                    return (.58*Wave(233*t+381*t*t)+.27*Wave(705*t+442*t*t)+.46*bass)*Math.Exp(-t*8);
                case 60: // Shield pane separates and falls.
                    double splinters=Wave(2152*t-1536*t*t)+Wave(3677*t-960*t*t);
                    return (slam+air*snap)*.94+(.46*air+.33*splinters)*Math.Exp(-t*8)
                        +(.56*bass+.21*air)*Math.Exp(-Math.Abs(t-.149)*21);
                case 61: // Coolant valve and pressure hiss.
                    return .9*slam+.34*Wave(963*t)*snap+(air-bass)*.91*Math.Exp(-Math.Abs(t-.063)*11);
                case 62: // Energy cell ignition.
                    return (1.57*bass+.84*Wave(71*t+165*t*t)+.22*air)*Math.Exp(-Math.Abs(t-.064)*9);
                case 63: // Supply clamp locks in two steps.
                    return (.83*air+.55*Wave(861*t))*snap+.55*slam+
                        (.48*air+.66*Wave(1276*t))*Math.Exp(-Math.Abs(t-.139)*51);
                case 64: // Armour takes all the incoming damage.
                    return .49*slam+(.71*Wave(538*t-346*t*t)+.41*Wave(881*t)+.58*air)*Math.Exp(-t*21);
                case 65: // The two magazines seat at different instants.
                    return (.82*air+.59*Wave(1282*t))*snap+.71*slam+
                        (.89*air+.54*Wave(787*t)+.97*bass)*Math.Exp(-Math.Abs(t-.091)*79)+
                        (.44*Wave(307*t+927*t*t)+.32*air)*Math.Exp(-Math.Abs(t-.159)*13);
                case 66: // A low actuator followed by a ringing armoured stop.
                    return 1.13*slam+(.53*bass+.27*air)*Math.Exp(-Math.Abs(t-.077)*26)+
                        (.58*Wave(181*t)+.23*Wave(826*t)+.38*air)*Math.Exp(-Math.Abs(t-.127)*13);
                case 67: // Sword unsheathing, displacement, then a pressure crack.
                    double edge=Math.Exp(-Math.Abs(t-.095)*29);
                    return (.59*air+.54*Wave(2441*t))*snap+
                        (2.37*bass+.47*Wave(t*(1220-849*q))+.45*air)*edge+
                        (.65*Wave(92*t-54*t*t)+.28*air)*Math.Exp(-Math.Abs(t-.165)*13);
                case 68: // Optical aperture opens, scans and clicks shut.
                    return (.37*air+.29*Wave(2217*t))*snap+
                        (.49*Wave(617*t+1713*t*t)+.19*air)*Math.Exp(-Math.Abs(t-.089)*14)+
                        (.42*Wave(2110*t)+.31*air)*Math.Exp(-Math.Abs(t-.226)*61);
                case 69: return (air+.77*Wave(1252*t))*snap+.56*slam;
                case 70: return (bass+.82*Wave(167*t-215*t*t)+air*.41)*Math.Exp(-t*17);
                case 71: return (1.77*bass+.47*air+.39*Wave(1350*t-1725*t*t))*Math.Exp(-Math.Abs(t-.058)*23);
                case 73: return (Wave(87*t)*.53+bass+air*.21)*Math.Exp(-t*46)+.4*air*Math.Exp(-Math.Abs(t-.052)*92);
                case 74: return .74*air*Math.Exp(-Math.Abs(t-.043)*33)+.62*bass*Math.Exp(-t*25);
                case 75: return (.96*Wave(82*t-92*t*t)+1.57*bass)*Math.Exp(-18*t)+.67*air*Math.Exp(-Math.Abs(t-.045)*52);
                case 76: return (Wave(136*t)*.43+.96*bass+.25*air)*Math.Exp(-t*37)+.6*air*Math.Exp(-Math.Abs(t-.043)*66);
                case 72: return (.39*air+.67*Wave(1985*t-2641*t*t))*Math.Exp(-t*24);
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
