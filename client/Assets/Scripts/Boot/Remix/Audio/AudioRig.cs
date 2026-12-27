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
        readonly AudioClip[] clips=new AudioClip[15];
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
            float length=id==8?.71f:id==4?.10f:id==5?.31f:id==10?.07f:.44f;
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
                    case 13: case 14:
                        double contact=id==13?.089:.048;
                        double tail=Math.Max(0,t-contact);
                        v=(low+Wave((id==13?290:196)*t)*.48+hiss*.28)*Math.Exp(-44*t);
                        if(t>contact) v+=(Wave(1670*tail)*.22+hiss*.59+low)*Math.Exp(-68*tail);
                        break;
                    default: v=(Wave(345*t+600*t*t)+low*.46)*Math.Exp(-6*t); break;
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
        public void Emit(Effect e,int slot)
        {
            bool own=e.Slot==slot;
            V at=XZ(e.At,1);
            switch(e.Kind)
            {
                case Fx.Shot: Play(Mathf.Clamp(e.Amount,0,2),at,own,own?.76f:.47f); break;
                case Fx.Hit: if(own) Play((e.Flags&2)!=0?11:4,at,true,.32f); break;
                case Fx.Damage: if(own) Play(3,at,true,.9f); break;
                case Fx.Dodge: Play(5,at,own,.58f); break;
                case Fx.Ping: Play(7,at,false,.75f); break;
                case Fx.Charge: Play(8,at,false,.85f); break;
                case Fx.Crash: Play(9,at,false,.85f); break;
                case Fx.Pickup: case Fx.Heal: case Fx.Tool: case Fx.Roar: Play(6,at,own,.62f); break;
                case Fx.Hazard: Play(12,at,false,.35f); break;
            }
        }
        public void Dispose() { foreach(var deck in decks) deck.Stop(); foreach(var clip in clips) if(clip) UnityEngine.Object.Destroy(clip); }
    }
}
