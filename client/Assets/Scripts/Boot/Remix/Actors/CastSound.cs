using UnityEngine;

namespace Ac.Remix
{
    internal sealed partial class SignatureView
    {
        static readonly int[] Announce={31,34,35,36,37,38,38,39,35,40,41,42,32,40,44};
        static readonly int[] Impact={33,34,35,36,37,38,38,39,35,40,41,42,43,40,44};
        void Sound() {
            // Edge-triggered on accepted snapshots, including ones that skip
            // the exact strike frame. A pause or duplicate frame stays quiet.
            if(party[slot].Bound>0 && !wasBound) audio.Play(33,camera,true,.92f);
            if(cast.Age<=0 || cast.Age==lastAge) return;
            if(cast.Broken) {
                if(!lastBroken) audio.Play(41,camera,true,.79f);
                return;
            }
            bool next=lastAge==0 || lastBeat!=beat;
            if(next) audio.Play(Announce[boss],camera,true,lastAge==0?.62f:.45f);
            if(boss==0) {
                if(cast.Gauge/Data.Hz>lastGauge/Data.Hz || (cast.Gauge>=125 && lastGauge<125))
                    audio.Play(32,camera,true,.74f);
                return;
            }
            if((boss==3 || boss==8) && cast.Marked(slot) && !wasMarked)
                audio.Play(Impact[boss],camera,true,.72f);
            if(boss==8 && cast.Gauge>=74 && lastGauge<74)
                audio.Play(43,camera,true,.47f);
            if(boss==3 && cast.Marked(slot)) return;
            int edge=hit>=0?hit:0;
            if(!next && lastTime<edge && tick>=edge)
                audio.Play(boss==3?44:Impact[boss],camera,true,.72f);
            if(boss==4 && tick>0 && lastTime/29!=tick/29)
                audio.Play(37,center,false,.37f);
        }
    }
}
