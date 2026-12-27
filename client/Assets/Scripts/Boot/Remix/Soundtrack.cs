using System.Threading.Tasks;
using UnityEngine;
using static Ac.Remix.Art;

namespace Ac.Remix
{
    internal sealed partial class AudioRig
    {
        // Two stereo pairs crossfade without restarting when entering a vote or
        // drafting. The worker only computes PCM, never calls the engine.
        sealed class Deck
        {
            readonly AudioSource theme, pulse;
            float level;
            double starts;
            public int Map { get; private set; }=-1;
            public bool Running => Map>=0 && AudioSettings.dspTime>starts+.08 && theme.isPlaying && pulse.isPlaying;
            public bool Quiet => theme.volume==0 && pulse.volume==0;
            public Deck(Transform root)
            {
                AudioSource Track(string name) {
                    var source=Child(root,name).gameObject.AddComponent<AudioSource>();
                    source.playOnAwake=false;source.loop=true;
                    source.spatialBlend=0;source.volume=0;source.priority=36;
                    return source;
                }
                theme=Track("Music");pulse=Track("Rhythm");
            }
            public void Load(Score score)
            {
                Stop();
                Map=score.Map;
                void Upload(AudioSource channel,float[] samples) {
                    var clip=AudioClip.Create(Score.Names[Map]+" · "+channel.name,score.Frames,2,Score.Rate,false);
                    clip.SetData(samples,0);channel.clip=clip;channel.volume=0;
                }
                Upload(theme,score.Theme); Upload(pulse,score.Pulse);
                starts=AudioSettings.dspTime+.09;
                theme.PlayScheduled(starts); pulse.PlayScheduled(starts);
                Debug.Log("[remix] score="+Map+" frames="+score.Frames+" rate="+Score.Rate);
            }
            public void Fade(bool current,float mix,float intensity,float dt)
            {
                if(Map<0) return;
                level=Mathf.MoveTowards(level,current?1:0,dt*1.42f);
                if(!current && level<=0) {Stop();return;}
                theme.volume=level*mix*(.85f-intensity*.2f);
                pulse.volume=level*mix*intensity;
            }
            public void Stop()
            {
                level=0;Map=-1;
                void Free(AudioSource channel) {
                    if(!channel || !channel.clip) return;
                    channel.Stop();
                    Object.Destroy(channel.clip);
                    channel.clip=null;
                }
                Free(theme);Free(pulse);
            }
        }
        readonly Deck[] decks=new Deck[2];
        Task<Score> next;
        int current, failed=-1;
        float intensity, gain;
        public int Playing => decks[current].Running ? decks[current].Map:-1;
        public bool MusicOff => decks[0].Quiet && decks[1].Quiet;
        public void SetMusic(float amount)
        {
            gain=amount;
            for(int i=0;i<decks.Length;i++) decks[i].Fade(i==current,gain,intensity,0);
        }
        static Task<Score> Produce(int map) => Task.Run(()=>new Score(map));
        public void UpdateMusic(int map,float activity,float dt)
        {
            if(next!=null && next.IsCompleted) {
                if(next.IsFaulted) {
                    Debug.LogException(next.Exception); failed=map;
                } else if(next.Result.Map==map && decks[current].Map!=map) {
                    current=1-current;
                    decks[current].Load(next.Result);
                }
                next=null;
            }
            if(map!=decks[current].Map && failed!=map) {
                if(decks[1-current].Map==map) current=1-current;
                else if(next==null && gain>0 && AudioListener.volume>0) next=Produce(map);
            }
            intensity=Mathf.MoveTowards(intensity,activity,dt*1.25f);
            for(int i=0;i<decks.Length;i++) decks[i].Fade(i==current,gain,intensity,dt);
        }
    }
}
