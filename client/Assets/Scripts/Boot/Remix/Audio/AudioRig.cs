using System;
using UnityEngine;
using static Ac.Remix.Art;
using V = UnityEngine.Vector3;

namespace Ac.Remix
{
    // Create short original one-shots once. Pooled voices never create objects or
    // call the random number generator in the mixer's audio callback.
    internal sealed partial class AudioRig : IDisposable
    {
        const int Rate=24000;
        readonly AudioSource[] voices=new AudioSource[28];
        readonly AudioClip[] clips=new AudioClip[ImpactClipCount];
        readonly System.Random noise=new System.Random(47421);
        int voice;
        readonly float[] levels=new float[28];
        float effects;
        public void SetEffects(float gain)
        {
            effects=gain;
            for(int i=0;i<voices.Length;++i) voices[i].volume=levels[i]*effects;
        }
        public AudioRig(Transform root)
        {
            for(int i=0;i<voices.Length;++i)
            {
                var source=Child(root,"Voice "+i).gameObject.AddComponent<AudioSource>();
                source.playOnAwake=false; source.minDistance=4; source.maxDistance=35;
                source.rolloffMode=AudioRolloffMode.Linear; source.dopplerLevel=0;
                voices[i]=source;
            }
            for(int i=0;i<clips.Length;++i) clips[i]=Make(i);
            for(int i=0;i<decks.Length;++i) decks[i]=new Deck(root);
        }
        static double Wave(double phase) => Math.Sin(Math.PI*2*phase);
        AudioClip Make(int id)
        {
            float length=id>=45?ContactLength(id):id>=27?.5f:id==8?.71f:id==4?.10f:id==5?.31f:id==10?.07f:
                         id==24?.047f:id>=23?.17f:.44f;
            float[] samples=new float[(int)(length*Rate)];
            double low=0;
            for(int i=0;i<samples.Length;i++)
            {
                double t=(double)i/Rate, q=t/length, hiss=noise.NextDouble()*2-1;
                low+=.24*(hiss-low);
                double v;
                switch(id)
                {
                    case 0: case 1: case 2:
                        double force=id==0?119:id==1?59:42;
                        double ring=Wave(t*force+1.1*(1-Math.Exp(-t*63)));
                        v=(hiss*.5+ring)*Math.Exp(-t*(id==2?14:id==1?22:38))+low*(id==0?.95:1.6)*Math.Exp(-t*10);
                        if (t>.045) v+=.23*Wave(1420*t)*Math.Exp(-(t-.045)*110);
                        break;
                    case 3: v=(low+Wave(57*t)+.4*Wave(125*t))*Math.Exp(-10*t); break;
                    case 4: v=(Wave(1070*t)+.52*Wave(1690*t))*Math.Exp(-42*t); break;
                    case 5: v=low*Math.Sin(q*Math.PI)*1.9+Wave(t*(610-580*q))*.11; break;
                    case 6: v=(.64*Wave(450*t+1260*t*t)+.38*Wave(885*t))*Math.Exp(-8*t); break;
                    case 7: v=(.46*Wave(800*t)+.39*Wave(1260*t))*Math.Exp(-7*t); break;
                    case 8:
                        double phase=t*168+12*Wave(.59*t)+.21*Wave(7*t);
                        v=(Wave(phase)+.49*Wave(phase*2)+.34*Wave(phase*3))*Math.Pow(1-q,.6)*.55;
                        break;
                    case 9: v=(low*1.63+Wave(79*t))*Math.Exp(-8*t); break;
                    case 10: v=(hiss+Wave(1970*t))*.54*Math.Exp(-52*t); break;
                    case 11: v=(Wave(1030*t-800*t*t)+.36*Wave(611*t))*Math.Exp(-9*t); break;
                    case 15: // machine gun: heavy bolt and a fast pressure transient
                        v=(Wave(51*t+1.4*(1-Math.Exp(-t*90)))+low*2.1)*Math.Exp(-t*18);
                        if(t>.038) v+=hiss*.61*Math.Exp(-(t-.038)*65);
                        break;
                    case 16: v=(hiss*.86+low*1.8+Wave(67*t))*Math.Exp(-t*17); break;
                    case 17: v=low*3*Math.Sin(Math.PI*Math.Min(1,t*4.6))+.28*Wave(870*t-1120*t*t)*Math.Exp(-11*t);break;
                    case 18: v=(low*2.1+Wave(96*t-99*t*t))*Math.Exp(-t*9)+hiss*.33*Math.Exp(-t*33);break;
                    case 19: v=(hiss*.8+Wave(68*t+1.83*(1-Math.Exp(-t*113))))*Math.Exp(-t*13)+low*2.4*Math.Exp(-t*6);break;
                    case 20: v=(hiss+.72*Wave(t*118))*Math.Exp(-t*34)+low*1.1*Math.Exp(-t*19);break;
                    case 21: v=(.85*Wave(1321*t)+.42*Wave(2047*t)+.35*Wave(3401*t))*Math.Exp(-9*t)+hiss*Math.Exp(-46*t);break;
                    case 22: v=(.45*Wave((390-371*q)*t)+low*1.51)*Math.Exp(-5*t);break;
                    case 23: // Sliding steel, short rough travel followed by a stop.
                        v=(hiss-low)*Math.Exp(-q*3)*(.47+.26*Wave(t*138))+
                          (low+Wave(587*t)*.35)*Math.Exp(-Math.Abs(t-.065)*79);
                        break;
                    case 24: // Small spring detent.
                        v=(hiss*.61+Wave(t*2060)*.47+Wave(t*829)*.35)*Math.Exp(-126*t);
                        break;
                    case 25: // Latch closing against the receiver.
                        v=(low*1.8+Wave(t*118)*.71)*Math.Exp(-36*t)+
                          (hiss+Wave(t*1123)*.38)*Math.Exp(-Math.Abs(t-.014)*155);
                        break;
                    case 26: // Loose brass links settling at staggered intervals.
                        v=0;
                        for(int j=0;j<4;j++) {
                            double age=t-j*(.021+j*.002);
                            if(age>=0) v+=(Wave(age*(1550+j*189))*.51+hiss*.65)*Math.Exp(-age*61)/(1+.29*j);
                        }
                        break;
                    case 27: // Snout rasp, with two short inhalations.
                        double bark=107*t+38*t*t+.065*Wave(t*31);
                        v=(Wave(bark)+.58*Wave(bark*2)+1.8*low)*Math.Exp(-q*2)*(.64-.36*Wave(q*2.15));
                        break;
                    case 28:
                        v=(Wave(t*266+14*t*t)+.5*Wave(t*532)+low)*Math.Sin(q*Math.PI)*.71;
                        break;
                    case 29:
                        v=(Wave(t*236-182*t*t)+hiss+low)*Math.Exp(-q*4);
                        break;
                    case 30:
                        v=(Wave(t*57+4*Wave(3*t))+low*2)*Math.Sin(q*Math.PI);
                        break;
                    case 13: case 14:
                        double contact=id==13?.089:.048;
                        double tail=Math.Max(0,t-contact);
                        v=(low+Wave((id==13?290:196)*t)*.48+hiss*.28)*Math.Exp(-44*t);
                        if(t>contact) v+=(Wave(1670*tail)*.22+hiss*.59+low)*Math.Exp(-68*tail);
                        break;
                    default: v=id>=45?ImpactNoise(id,t,q,hiss,low):id>=31?CastNoise(id,t,q,hiss,low):(Wave(345*t+600*t*t)+low*.46)*Math.Exp(-6*t); break;
                }
                samples[i]=(float)(Math.Tanh(v)*.71*Math.Min(1,t*1300)*Math.Min(1,(length-t)*100));
            }
            var clip=AudioClip.Create("ChenFx-"+id,samples.Length,1,Rate,false);
            clip.SetData(samples,0); return clip;
        }
        public void Play(int id,V at,bool local,float volume)
        {
            int i=voice++%voices.Length;
            var source=voices[i];
            source.Stop();
            source.transform.position=at;
            source.spatialBlend=local?0:1;
            source.pitch=.96f+(float)noise.NextDouble()*.08f;
            levels[i]=volume; source.clip=clips[id]; source.volume=volume*effects;
            source.Play();
        }
        public static int WeaponSound(int id) => id>=3 && id<=8?id+12:Mathf.Clamp(id,0,2);
        public void Emit(Effect e,int slot,float height=0)
        {
            bool own=e.Slot==slot;
            V at=XZ(e.At,height+1);
            switch(e.Kind)
            {
                case Fx.Snort: Play(e.Amount==2?28:e.Amount>=6?30:27,at,false,.57f); break;
                case Fx.Deflect: Play(21,at,own,.8f); break;
                case Fx.Stagger: if(own) Play(22,at,true,.77f); break;
                case Fx.Swing:
                    Play(e.Amount==6?48:44+Mathf.Clamp(e.Flags,1,3),at,own,own?.66f:.39f);
                    break;
                case Fx.Shot: Play(WeaponSound(e.Amount),at,own,own?.76f:.47f); break;
                case Fx.Damage: if(own) Play(e.Amount==0?64:3,at,true,e.Amount==0?.69f:.83f); break;
                case Fx.Dodge: Play(5,at,own,.58f); break;
                case Fx.Ping: Play(7,at,false,.75f); break;
                case Fx.Charge: Play(8,at,false,.85f); break;
                case Fx.Crash: Play(9,at,false,.85f); break;
                case Fx.Pickup:
                    if(e.Flags==10) { if(e.Amount>0) Play(57,at,own,.66f); break; }
                    Play(e.Flags==5 || e.Flags==8?59:e.Flags==7?62:e.Flags==9?63:6,at,own,.55f); break;
                case Fx.Heal: Play(6,at,own,.61f);break;
                case Fx.Tool: Play(e.Amount==1?58:e.Amount==2?63:6,at,own,.58f);break;
                case Fx.Roar:
                    if((uint)e.Amount<4)
                        Play(65+e.Amount+(e.Flags==0?0:4),at,own,
                            e.Flags==0?(own?.65f:.43f):e.Amount==2?.48f:.29f);
                    break;
                case Fx.Hazard: Play(12,at,false,.35f); break;
            }
        }
        public void Dispose() { foreach(var deck in decks) deck.Stop(); foreach(var clip in clips) if(clip) UnityEngine.Object.Destroy(clip); }
    }
}
