using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace Ac.Remix
{
    // Frames are measured at the start of consecutive Updates. The benchmark
    // requests no screenshots, so no artificial camera renders are subtracted.
    internal sealed class PlaybackReport
    {
        readonly string file;
        readonly Histogram all=new Histogram(), fighting=new Histogram();
        long previous,start;
        bool lastFight,finished;
        int checkpoint, peakEnemies, peakHeads, fullFrames;
        long peakRss;
        public readonly int Seconds;
        // In Windows Mono, Process.WorkingSet64 can report zero for a live player.
        [StructLayout(LayoutKind.Sequential)]
        struct Counters
        {
            public uint Size, Faults;
            public UIntPtr PeakRss, CurrentRss, PeakPaged, Paged, PeakNonpaged, Nonpaged, PageFile, PeakPageFile;
        }
        [DllImport("kernel32.dll")]
        static extern IntPtr GetCurrentProcess();
        [DllImport("psapi.dll")]
        static extern bool GetProcessMemoryInfo(IntPtr process, out Counters info, uint size);
        static long ResidentBytes()
        {
            if(Application.platform==RuntimePlatform.WindowsPlayer &&
                GetProcessMemoryInfo(GetCurrentProcess(),out var info,(uint)Marshal.SizeOf(typeof(Counters))))
                return (long)info.CurrentRss.ToUInt64();
            using(var p=Process.GetCurrentProcess()) return p.WorkingSet64;
        }
        static readonly CultureInfo Inv=CultureInfo.InvariantCulture;
        sealed class Histogram
        {
            readonly int[] bins=new int[100001];
            long ticks;
            int max;
            public int Count {get;private set;}
            public void Add(long dt)
            {
                int us=(int)Math.Round(dt*1000000.0/Stopwatch.Frequency);
                ticks+=dt; ++Count; max=Math.Max(max,us);
                ++bins[Math.Min(us,bins.Length-1)];
            }
            int Quantile(int percent)
            {
                int n=(Count*percent+99)/100;
                for(int i=0;i<bins.Length;i++) if((n-=bins[i])<=0) return i;
                return max;
            }
            public override string ToString() => string.Join(",",Count,
                (Count*(double)Stopwatch.Frequency/Math.Max(1,ticks)).ToString("F2",Inv),
                Quantile(50),Quantile(95),Quantile(99),max);
        }
        public PlaybackReport(string directory,int seconds)
        {
            Seconds=seconds;
            file=Path.Combine(directory,"playback.csv");
            File.WriteAllText(file,"utc,wallSeconds,playedTicks,wave,hp,shots,hits,kills,score,rssBytes,managedBytes,"+
                "packetsIn,bytesIn,packetsOut,bytesOut,peakPacket,reconnects,"+
                "frames,fps,p50us,p95us,p99us,maxus,fightFrames,fightFps,fightP50us,fightP95us,fightP99us,fightMaxus\n");
            Debug.Log("[metrics] screen="+Screen.width+"x"+Screen.height+" fpsCap="+Application.targetFrameRate+
                " engine="+Application.unityVersion+" gpu="+SystemInfo.graphicsDeviceName+
                " api="+SystemInfo.graphicsDeviceType+" cpu="+SystemInfo.processorType+
                " proofSeconds="+seconds+" screenshotRenders=0");
        }
        public void Frame(Session link)
        {
            if(finished || link==null || !link.Connected) return;
            var s=link.State;
            bool fight=s.Phase==Phase.Fight;
            if(start==0 && !fight) return;
            if(fight) {
                int heads=0;
                var h=link.Herd;
                for(int i=0;i<h.Count;i++) if(h.Rows[i].Worm) ++heads;
                peakEnemies=Math.Max(peakEnemies,h.Count);
                peakHeads=Math.Max(peakHeads,heads);
                if(heads==Data.MaxChains && h.Count==Data.MaxHerd) ++fullFrames;
            }
            long now=Stopwatch.GetTimestamp();
            if(start==0) start=now;
            if(previous!=0) {
                all.Add(now-previous);
                if(lastFight && fight) fighting.Add(now-previous);
            }
            previous=now;lastFight=fight;
            bool done=s.Phase==Phase.Result;
            if(!done && s.Played<checkpoint) return;
            checkpoint+=60*Data.Hz;
            long rss=ResidentBytes();
            peakRss=Math.Max(peakRss,rss);
            double wall=(now-start)/(double)Stopwatch.Frequency;
            string row=string.Join(",",DateTime.UtcNow.ToString("o",Inv),wall.ToString("F3",Inv),
                s.Played,s.Wave,link.Me.Hp,link.Me.Shots,link.Me.Hits,link.Me.Kills,s.Score,rss,GC.GetTotalMemory(false),
                link.Received,link.BytesIn,link.Sent,link.BytesOut,link.PeakPacket,link.Reconnections,all,fighting);
            File.AppendAllText(file,row+"\n");
            Debug.Log("[metrics] "+row);
            if(done) {
                finished=true;
                Debug.Log("[metrics] peakEnemies="+peakEnemies+" peakChains="+peakHeads+" fullFrames="+fullFrames);
                Debug.Log("[metrics] result="+s.Result+" seconds="+s.Played/(double)Data.Hz+" rssPeakSample="+peakRss);
            }
        }
    }
}
