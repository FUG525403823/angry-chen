using System;
using System.Collections.Generic;

namespace Ac.Remix
{
    // The first frame after leaving borderless mode can report the requested
    // size, then be replaced by the desktop size when the window is created.
    internal sealed class DisplayTransition
    {
        public readonly (int width,int height,bool full) Target;
        double nextRetry, matchedSince=-1;
        int retries;
        public bool Ready {get;private set;}
        public bool Failed {get;private set;}

        public DisplayTransition(int width,int height,bool full,double now)
        {
            Target=(width,height,full);
            nextRetry=now+.25;
        }

        public bool ShouldRetry(double now,int width,int height,bool full)
        {
            if(Target==(width,height,full)) {
                if(matchedSince<0) matchedSince=now;
                Ready=now-matchedSince>=.15;
                Failed=false;
                return false;
            }
            matchedSince=-1;
            Ready=false;
            if(now<nextRetry) return false;
            if(retries>=2) { Failed=true;return false; }
            ++retries;
            nextRetry=now+.5;
            return true;
        }
    }

    // Borderless and windowed modes can use intermediate render sizes. Never
    // treat a previous test window or a refresh-rate variant as a new default.
    internal sealed class DisplayModes
    {
        readonly List<(int width,int height)> sizes=new List<(int,int)>();
        public (int width,int height) Selected => sizes[index];
        public (int width,int height) Recommended => sizes[sizes.Count-1];
        public int Count => sizes.Count;
        int index;

        public DisplayModes(int width,int height,bool fullscreen,IEnumerable<(int width,int height)> supported)
        {
            int maxW=fullscreen?width:Math.Max(1,width-32);
            int maxH=fullscreen?height:Math.Max(1,height-64);
            void Include(int w,int h)
            {
                if(w<=0 || h<=0 || w>maxW || h>maxH || sizes.Contains((w,h))) return;
                sizes.Add((w,h));
            }
            if(fullscreen) Include(width,height);
            foreach(int h in new[]{720,900,1080,1440,1800,2160})
                Include(h*16/9,h);
            foreach(var size in supported) {
                if(size.width<1280 || size.height<720) continue;
                double ratio=(double)size.width/size.height;
                if(Math.Abs(ratio-(double)width/height)<.025) Include(size.width,size.height);
            }
            if(sizes.Count<2) {
                Include(1152,648);
                Include(960,540);
            }
            if(sizes.Count==0) Include(maxW,maxH);
            sizes.Sort((a,b)=>(a.width*a.height).CompareTo(b.width*b.height));
            index=sizes.Count-1;
        }

        public void Select(int width,int height)
        {
            int found=sizes.IndexOf((width,height));
            index=found>=0?found:sizes.Count-1;
        }
        public void Cycle(int direction) => index=(index+direction+sizes.Count)%sizes.Count;
    }
}
