using System;

namespace Ac.Remix
{
    internal sealed partial class AudioRig
    {
        // Short, unpitched envelopes and inharmonic resonances. Generated
        // once with the other effects and mixed on the existing FX bus.
        static double CastNoise(int id,double t,double u,double air,double bass)
        {
            double body=1-u;
            double snap=Math.Exp(-42*t);
            double roll=Math.Exp(-8*t);
            switch(id) {
                case 31: // eyelid opening
                    return (Wave(195*t+380*t*t)+.23*Wave(1.79*t*471)+bass*.7)*Math.Sin(Math.PI*u)*.7;
                case 32: // clock escapement
                    return (.8*air+Wave(1957*t)+.47*Wave(973*t))*Math.Exp(-62*t);
                case 33: // chain and bolt
                    double second=Math.Max(t-.092,0);
                    return (bass*1.4+Wave(148*t))*snap+(t<.092?0:
                        (Wave(98*second)+air)*Math.Exp(-27*second)+
                        (.52*Wave(1263*second)+.26*Wave(1891*second))*Math.Exp(-10*second));
                case 34: // floor drum
                    return Wave(54*t+2.1*(1-Math.Exp(-65*t)))*roll+(.47*air+bass)*snap;
                case 35: // furnace
                    return (2.25*bass+.43*Wave(61*t+1.8*Wave(3*t)))*body+.23*air*snap;
                case 36: // ticket bell
                    return (Wave(914*t)+.45*Wave(1433*t)+.28*Wave(1925*t))*roll+air*.52*snap;
                case 37: // rubber rail
                    return (Wave(487*t-689*t*t+.26*Wave(19*t))+.34*bass)*Math.Exp(-13*t);
                case 38: // blade cutting air
                    return (bass*2+.23*Wave(1090*t-781*t*t)+.18*air)*Math.Sin(Math.PI*u);
                case 39: // crown struck with a hammer
                    return (Wave(204*t)+.39*Wave(437*t)+.31*Wave(738*t))*body*body+air*snap;
                case 40: // static discharge
                    return (.83*air+.36*Wave(102*t+.76*Wave(51*t)))*(.67+.33*Wave(32*t))*body*body;
                case 41: // glass fracture
                    return (.34*Wave(1771*t)+.29*Wave(2391*t)+air*.69)*roll+
                        bass*Math.Exp(-38*Math.Abs(t-.078));
                case 42: // collapsing mass
                    return (Wave((193-151*u)*t)+1.54*bass)*Math.Sin(Math.PI*u)*.8;
                case 43: // traffic buzzer
                    return (.69*Wave(242*t)+.31*Wave(487*t)+.19*air)*Math.Min(1,body*4)*Math.Exp(-6*t);
                case 44: // jaws
                    return (Wave(64*t+1.23*(1-Math.Exp(-47*t)))+bass*1.69)*Math.Exp(-6*t)+
                        (.58*air+Wave(174*t))*Math.Exp(-63*Math.Abs(t-.081));
                default: return 0;
            }
        }
    }
}
