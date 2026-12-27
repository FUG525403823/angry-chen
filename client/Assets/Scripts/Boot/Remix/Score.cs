using System;

namespace Ac.Remix
{
    // Original score. Each map has its own harmonic rhythm, mode, two answering
    // phrases and percussion. Playback blends a second, phase-locked rhythm part.
    // Pure sample generation also runs in the offline client checks.
    internal sealed class Score
    {
        public const int Rate=24000;
        public readonly float[] Theme, Pulse;
        public readonly int Map;
        public readonly int Frames;
        internal static readonly string[] Names={
            "草垛快递","最后一圈","滚烫的脚印","打烊前五分","满倍率","月影偏航"
        };
        sealed class Chart
        {
            public readonly int Bpm, Tonic;
            public readonly int[] Scale;
            public readonly string Chords, Lead, Answer, Beat;
            public Chart(int bpm,int tonic,int[] scale,string chords,string lead,string answer,string beat)
            { Bpm=bpm;Tonic=tonic;Scale=scale;Chords=chords;Lead=lead;Answer=answer;Beat=beat; }
            public int Pitch(int degree)
            {
                int n=degree+28;
                return Tonic+Scale[n%7]+12*(n/7-4);
            }
        }
        // Degrees start at zero. Lowercase a..d continue above 9, '-' holds, '.' rests.
        static readonly Chart[] Charts={
            new Chart(112,38,new[]{0,2,4,5,7,9,11},"0034415033504140",
                "2-4.5--42.1.0--.4.5.7-82.4-.1-..","7.4-5.8-74..5-2.3--.1.42.5-4.0--","K.h.S.hk.Kh.S.h."),
            new Chart(126,41,new[]{0,2,3,5,7,9,10},"0234514232051430",
                "0-23.5..7-5.4..22.4.6---.51.2--.","7-86.34.5--.6.4-9.7-52.36.4.1-..","K..hS.h.K.h.S..h"),
            new Chart(104,35,new[]{0,1,3,5,7,8,10},"0010461106301410",
                "0--...4.71..0..00-15..4-..6.54..","4..7.8-.73..1-..0.41-.6.5-4.1-..","K.k.S..kK..hS.k."),
            new Chart(118,40,new[]{0,2,4,5,7,9,10},"0513063303214530",
                ".2.4-..1.35-..4..0.2-4.6.5.31...","..7.4-62..5-7..9.7..52..3.04-2..","K.hsS.H.Kkh.S.hK"),
            new Chart(142,36,new[]{0,2,3,5,7,8,10},"0653114503526410",
                "047.6.45.7a.8..42.53.0.47-8.42..","7..a.8.5.9-.642.054.7.8-.51.4-..","K.h.Skh.K.HkS.hh"),
            new Chart(94,37,new[]{0,2,4,6,7,9,11},"0514025134201540",
                "7---.4..3--.5-..2.1--..4.7---...","8-.9.5--.3..1...4---.6.8..7--...","K...s..h..k.S..h")
        };
        static readonly double[] Sine=Table();
        static double[] Table()
        {
            var wave=new double[4096];
            for(int i=0;i<wave.Length;i++) wave[i]=Math.Sin(2*Math.PI*i/wave.Length);
            return wave;
        }
        static double Sin(double cycles) => Sine[(int)(cycles*4096+4096)&4095];
        readonly double step;
        readonly Random rng;
        enum Voice { Bass, Chord, Lead, Echo, Strike }
        public Score(int map)
        {
            Map=map;
            var c=Charts[map];
            rng=new Random(3571+map);
            // 16 bars divided into sixteenth notes. Indexing always wraps at
            // the full duration, so notes and echoes carry through the seam.
            Frames=(int)Math.Round(16*4*60.0*Rate/c.Bpm);
            step=Frames/256.0;
            Theme=new float[Frames*2];Pulse=new float[Frames*2];
            for(int bar=0;bar<16;bar++) {
                int start=bar*16, root=c.Chords[bar]-'0';
                if(root>4) root-=7;
                bool bridge=bar>=8 && bar<=11;
                int inversion=bar%4==3?2:0;
                for(int j=0;j<3;++j) {
                    int tone=c.Pitch(root+j*2)+12+(j<inversion?12:0);
                    Note(Voice.Chord,start+j*.07, map==5?17.5:11.5,tone,.072,-.64+j*.63);
                    if(map==1 || map==3 || map==0)
                        Note(Voice.Chord,start+(map==1?6:10)+j*.065,2.4,tone+12,.048,.42-j*.36);
                }
                Note(Voice.Bass,start,map==5?8:4,c.Pitch(root),.197,0);
                Note(Voice.Bass,start+(map==3?7:8),map==2?5:3.5,c.Pitch(root+(map==1 || map==0?4:0)),.164,0);
                if(bar%2==0 || map==4) Note(Voice.Bass,start+13,1.7,c.Pitch(root)+12,.12,-.18);
                string part=(bar/2)%2==0?c.Lead:c.Answer;
                if(bridge) part=c.Answer;
                for(int j=0;j<16;j++) {
                    double t=start+j+((j%2!=0 && (map==3 || map==0))?.17:0);
                    int index=(bar%2)*16+j;
                    char ch=part[index];
                    if(ch!='-' && ch!='.' && !(bar==15 && j>10) && (!bridge || j%2==0)) {
                        int duration=1;
                        while(index+duration<part.Length && part[index+duration]=='-') duration++;
                        int n=ch>='a'?ch-'a'+10:ch-'0';
                        int pitch=c.Pitch(n+(bridge?-2:bar>=12 && j%4==0?2:0))+24;
                        Note(Voice.Lead,t,duration+.9,pitch,.129,Math.Sin(bar*2)*.27);
                        Note(Voice.Echo,t+3,duration+1,pitch,map==5?.052:.026,j%3==0?-.69:.63);
                    }
                    char drum=c.Beat[j];
                    if(drum!='.' && (!bridge || j%4==0)) Drum(t,drum);
                    if((j%4==2 || j==13) && (bar%4!=3 || j<12))
                        Note(Voice.Strike,t,1.56,c.Pitch(root+(j/4%3)*2)+24,.066,(j%8==2?-.57:.57));
                    if(bar%4==3 && j>=12 && j%2==0) Drum(t,j==14?'s':'k');
                }
            }
            Compress(Theme);Compress(Pulse);
        }
        static void Compress(float[] samples)
        {
            for(int i=0;i<samples.Length;i++) {
                float x=samples[i];samples[i]=x/(1+Math.Abs(x));
            }
        }
        void Mix(float[] dst,int frame,double value,double pan)
        {
            int i=2*(frame%Frames);
            dst[i]+=(float)(value*(1-.55*pan)); dst[i+1]+=(float)(value*(1+.55*pan));
        }
        void Note(Voice voice,double at,double duration,int pitch,double gain,double pan)
        {
            double hz=440*Math.Pow(2,(pitch-69)/12.0);
            int first=(int)(at*step),count=(int)(duration*step);
            bool pad=voice==Voice.Chord && duration>5;
            double rise=(pad?.12:Map==5?.033:.004)*Rate;
            double drop=Math.Exp(-(pad?1.25:voice==Voice.Bass?1.4:Map==5?1.8:3.1)/count);
            double level=gain;
            var track=voice==Voice.Strike?Pulse:Theme;
            for(int i=0;i<count;i++) {
                double u=i*hz/Rate, env=Math.Min(1,i/rise)*Math.Min(1,(count-i)/(count*.18));
                double a=Sin(u),v;
                if(voice==Voice.Chord) v=.53*a+.38*Sin(u*1.004)+.12*Sin(u*2.001);
                else if(voice==Voice.Bass) v=a+.31*Sin(2*u)+.13*Sin(3*u);
                else if(voice==Voice.Strike) v=Sin(u+.22*Sin(3*u))+.16*Sin(2*u);
                else if(voice==Voice.Echo) v=.84*a;
                else switch(Map) {
                    case 0: v=.85*a+.41*Sin(2*u)+.22*Sin(3.001*u)+.17*Sin(4*u);break;
                    case 1: v=a+.28*Sin(3*u)+.24*Sin(2.002*u);break;
                    case 2: v=.72*a+.43*Sin(2*u)+.35*Sin(3*u)+.16*Sin(u*.5);break;
                    case 3: v=Sin(u+.16*Sin(2.002*u))+.35*Sin(u*2);break;
                    case 4: v=a+.31*Sin(3*u)+.16*Sin(5*u)+.12*Sin(7*u);break;
                    default:v=.72*a+.36*Sin(u*1.003)+.26*Sin(u*2.01);break;
                }
                Mix(track,first+i,v*env*level,pan);
                level*=drop;
            }
        }
        void Drum(double at,char kind)
        {
            bool kick=kind=='k'||kind=='K',snare=kind=='s'||kind=='S';
            double length=kick?.29:snare?.18:kind=='h'?.061:.154;
            int first=(int)(step*at), count=(int)(Rate*length);
            double last=0,low=0,amp=char.IsLower(kind)?.69:1;
            for(int i=0;i<count;i++) {
                double t=(double)i/Rate, noise=rng.NextDouble()*2-1;
                low+=.26*(noise-low);
                double v=kick?.37*Sin(51*t+1.58*(1-Math.Exp(-t*62))):
                    snare?.23*low+.08*noise+.105*Sin(189*t):.052*(noise-last);
                Mix(Pulse,first+i,amp*Math.Min(1,t*510)*Math.Min(1,(length-t)*120)*v,kick?0:snare?-.23:.38);
                last=noise;amp*=.99915;
            }
        }
    }
}
