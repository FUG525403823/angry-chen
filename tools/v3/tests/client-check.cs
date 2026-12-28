using System;
using Ac.Remix;

internal static class Check
{
    static void Assert(bool ok, string message) { if (!ok) throw new Exception(message); }
    static void CheckStem(float[] audio,int frames,string label)
    {
        Assert(audio.Length==frames*2,"stereo length "+label);
        double energy=0,peak=0,stereo=0;
        for(int j=0;j<audio.Length;++j) {
            double x=audio[j];
            energy+=x*x;peak=Math.Max(peak,Math.Abs(x));
            if((j&1)!=0) stereo+=Math.Abs(x-audio[j-1]);
        }
        double rms=Math.Sqrt(energy/audio.Length);
        double seam=Math.Max(Math.Abs(audio[0]-audio[audio.Length-2]),Math.Abs(audio[1]-audio[audio.Length-1]));
        Console.WriteLine("{0} RMS {1:F4} peak {2:F4} seam {3:F4}",label,rms,peak,seam);
        Assert(rms>.01 && rms<.23 && peak<.76 && stereo/frames>.0005 && seam<.032,"invalid stem "+label);
    }
    static void Main()
    {
        var scene=new State();
        var herd=new Herd{Count=1};
        herd.Rows[0]=new Sheep{At=new Point(0,0),Radius=1.55f,Hp=100,Breed=Breed.Boss};
        var body=new Contacts();
        var start=new Point(0,-3);
        body.Read(scene,herd,0,start);
        var stopped=body.Move(start,0,11);
        Assert(stopped.Z<=-1.929f && stopped.Z>=-1.951f,"no tunnelling through boss");
        Assert(body.Move(stopped,2,0).X>1.9f,"slide along contact");
        foreach(var level in Data.Maps) foreach(var locker in level.Stations)
            Assert(!level.Free(locker.X,locker.Z,Data.PlayerRadius),"locker is solid");
        Console.WriteLine("REMIX CONTACTS PASS");
        var modes=new[]{(800,450),(1920,1080),(1920,1080),(2560,1440),(3840,2160)};
        var desktop=new DisplayModes(2560,1440,true,modes);
        Assert(desktop.Count==4 && desktop.Selected==(2560,1440),"native and deduplicated");
        desktop.Cycle(-1);
        Assert(desktop.Selected==(1920,1080),"1440p to 1080p");
        desktop.Select(800,450);
        Assert(desktop.Selected==desktop.Recommended,"ignore proof dimensions");
        desktop.Cycle(1);
        Assert(desktop.Selected==(1280,720),"wrap");
        desktop.Select(1600,900);
        Assert(desktop.Selected==(1600,900),"remembered choice");
        var window=new DisplayModes(2560,1400,false,modes);
        Assert(window.Selected==(1920,1080),"room for taskbar and borders");
        var laptop=new DisplayModes(1366,728,false,modes);
        Assert(laptop.Selected==(1152,648),"compact window");
        var wide=new DisplayModes(3440,1440,true,modes);
        Assert(wide.Selected==(3440,1440),"ultrawide native");
        var smaller=new DisplayModes(1920,1080,true,modes);
        smaller.Select(2560,1440);
        Assert(smaller.Selected==(1920,1080),"changed display");
        // Reopening at 1080p borderless and switching to a 1080p window can
        // deliver a transient success followed by a desktop-sized window.
        var change=new DisplayTransition(1920,1080,false,0);
        Assert(!change.ShouldRetry(.01,1920,1080,false) && !change.Ready,"ignore transient match");
        Assert(!change.ShouldRetry(.04,2560,1440,false) && !change.Ready,"wait for window creation");
        Assert(change.ShouldRetry(.26,2560,1440,false),"correct desktop-sized window");
        Assert(!change.ShouldRetry(.27,1920,1080,false) && !change.Ready,"restart stability check");
        Assert(!change.ShouldRetry(.45,1920,1080,false) && change.Ready,"stable window can be kept");
        Assert(!change.ShouldRetry(.5,1920,1080,true) && !change.Ready,"reject wrong mode");
        Assert(change.ShouldRetry(.8,1920,1080,true),"retry mode");
        Assert(!change.ShouldRetry(1.4,1920,1080,true) && change.Failed,"bounded retries");
        Assert(!change.ShouldRetry(4,1920,1080,false) && !change.Ready,"late resize");
        Assert(!change.ShouldRetry(4.2,1920,1080,false) && change.Ready && !change.Failed,"late recovery");
        Console.WriteLine("REMIX DISPLAY PASS");
        var stream = new InputStream();
        var writer = new Output();
        var press = new Sample { Yaw = 15, Pitch = 5, Seen = 1, Phase = 12, Z = 1 };
        var move = new Sample { Yaw = 30, Pitch = -12.5f, Seen = 1, Phase = 12, X = -1, Z = 1, Held = Held.Sprint };
        Assert(stream.Press(Op.Fire, press), "first press");
        stream.Write(writer, 9, move);
        Assert(BitConverter.ToUInt32(writer.Bytes, 4) == Data.Content, "revision");
        var tail = BitConverter.ToString(writer.Bytes, 8, writer.Length - 8).Replace("-", "");
        Assert(tail == "090000000000000001000000010000000C000000B80B1EFBFF01010101000000010000000C0000000100DC05F4010001", tail);
        stream.Write(writer, 9, move);
        Assert(stream.Pending == 1 && stream.Frame == 2, "resend");
        stream.Acknowledge(2);
        Assert(stream.Pending == 1, "skip future ack");
        for (int i = 1; i < 32; ++i) Assert(stream.Press(Op.Dash, press), "queue");
        Assert(!stream.Press(Op.Rage, press), "bounded");
        stream.Write(writer, 9, move);
        Assert(writer.Length == 276, "burst size");
        stream.Acknowledge(12);
        stream.Acknowledge(1);
        Assert(stream.Pending == 20, "stale ack");
        stream.Reset(55, 52);
        Assert(stream.Frame == 55 && stream.Pending == 0, "resume");
        for(int i=0;i<Data.Maps.Length;i++) {
            var score=new Score(i);
            Assert(score.Frames>Score.Rate*24 && score.Frames<Score.Rate*45,"loop length");
            CheckStem(score.Theme,score.Frames,"theme "+i);
            CheckStem(score.Pulse,score.Frames,"pulse "+i);
        }
        Console.WriteLine("REMIX CLIENT PASS • protocol, independent press resend, ack and resume");
    }
}
