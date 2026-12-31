using System;
using Ac.Remix;

internal static class Check
{
    static void Assert(bool ok, string message) { if (!ok) throw new Exception(message); }
    static Reader Page(int total,int page,int first=0,int length=0,int id=12)
    {
        var r=new Reader();
        var w=new System.IO.BinaryWriter(new System.IO.MemoryStream(r.Bytes));
        void B(int n) => w.Write((byte)n);
        void U(int n) => w.Write((ushort)n);
        U(0x4341); B(Data.Protocol); B((int)Packet.Herd); w.Write((uint)Data.Content);
        w.Write((ulong)11); B(total); B(page);
        for(int i=page*Data.PackRows;i<Math.Min(total,(page+1)*Data.PackRows);++i) {
            bool boss=length>0 && i==page*Data.PackRows;
            w.Write(i+1); B(boss?5:0); B(0);
            U(0); U(0); U(0); U(80); w.Write(100); w.Write(100); B(0); U(0); B(0); B(0);
            if(!boss) continue;
            B(id); B(first); B(length);
            for(int j=1;j<length;j++) { U(100*j); U(0); B(j); }
        }
        Assert(r.Begin((int)w.BaseStream.Position)==Packet.Herd && r.Token()==11,"sample packet");
        return r;
    }
    static void Pages()
    {
        var h=new Herd();
        Assert(!h.Read(Page(52,1,12,12),20,12),"tail must wait");
        Assert(!h.Read(Page(52,1),20,12),"duplicate page");
        Assert(!h.Read(Page(27,0),20,12),"count mismatch");
        Assert(!h.Read(Page(52,0,8,12),20,12),"overlapping chains");
        Assert(h.Read(Page(52,0,0,12),20,12) && h.Rows[51].Id==52 &&
               h.Rows[26].First==12 && h.Links[23].Wear==11,"reverse order");
        Assert(!h.Read(Page(52,0),21,12) && !h.Read(Page(52,1),22,12) &&
               !h.Read(Page(52,1),21,12),"mixed ticks");
        Assert(h.Read(Page(52,0),22,12),"recovered");
        Assert(!h.Read(Page(53,0),23,12) && !h.Read(Page(1,0,0,25),23,12),"bad lengths");
        Assert(!h.Read(Page(1,0,0,24,13),24,12),"wrong boss");
        Assert(h.Read(Page(1,0,0,24),25,12) && h.Links[23].At.X==23,"one full chain");
        h.Clear();
        Assert(h.Read(Page(0,0),1,12) && h.Count==0,"reset");
        Console.WriteLine("REMIX HERD PAGES PASS");
    }
    // Exercise the same pursuit used by the scripted matches. Run regular
    // movement with centimetre snapshots and different command cadences.
    static int ReachSightLine(Court field,int red,int blue,int offset)
    {
        var spawn=field.Starts[0];
        var at=new[]{spawn,new Point(-spawn.X,-spawn.Z)};
        var view=new Point[2];var goal=new Point[2];var move=new Point[2];
        int[] next={0,0};
        // Allow a full spawn-to-spawn sprint plus detours through the streets.
        int limit=(int)Math.Ceiling((DuelPath.Gap(at[0],at[1])/Data.Sprint+4)*Data.Hz);
        for(int tick=0;tick<limit;tick++) {
            if(tick%2==0) {
                for(int i=0;i<2;i++) view[i]=new Point((float)Math.Round(at[i].X,2),(float)Math.Round(at[i].Z,2));
                if(DuelPath.Gap(view[0],view[1])<24 &&
                   field.Visible(view[0],Data.StandEye,view[1],Data.StandEye)) return tick;
                for(int i=0;i<2;i++) if(tick>=next[i] || DuelPath.Gap(view[i],goal[i])<.6f) {
                    goal[i]=DuelPath.Route(field,view[i],view[1-i]);
                    next[i]=tick+13;
                }
            }
            for(int i=0;i<2;i++) {
                if(i==1 && tick<offset) continue;
                if(tick%(i==0?red:blue)==0 || tick==offset) {
                    double yaw=Math.Atan2(goal[i].X-view[i].X,goal[i].Z-view[i].Z);
                    move[i]=new Point((float)Math.Sin(yaw)*Data.Sprint/Data.Hz,(float)Math.Cos(yaw)*Data.Sprint/Data.Hz);
                }
                float floor=0;
                at[i]=field.Move(at[i],move[i].X,move[i].Z,false,true,ref floor);
            }
        }
        return -1;
    }
    static void Courts()
    {
        foreach(var field in Data.Courts) {
            float edge=field.Width-Data.PlayerRadius, end=field.Depth-Data.PlayerRadius;
            foreach(int sign in new[]{-1,1}) {
                Assert(!field.Support(new Point(sign*(edge+.00005f),0),0,Data.StandHeight,0,out _,out _),"X limit drift");
                Assert(!field.Support(new Point(0,sign*(end+.00005f)),0,Data.StandHeight,0,out _,out _),"Z limit drift");
                float floor=0;
                Point here=new Point(sign*edge,0);
                if(field.Support(here,0,Data.StandHeight,0,out _,out _)) {
                    Point slide=field.Move(here,sign*.00005f,.1f,false,true,ref floor);
                    Assert(slide.X==here.X && slide.Z>.099f,"tangent slide at boundary");
                }
            }
            foreach(var spawn in field.Starts) {
                Assert(field.Support(spawn,0,Data.StandHeight,0,out _,out _),"blocked start");
                Assert(!field.Visible(spawn,1.55f,new Point(-spawn.X,-spawn.Z),1.55f),"spawn fire");
            }
            bool town=field.Id==1;
            Point at=field.World(town?10.1f:5.5f,-12.75f);
            float distance=field.World(0,-3.87f).Z-at.Z;
            float h=0;
            for(int i=0;i<(int)Math.Ceiling(distance/.12f);i++)
                at=field.Move(at,0,.12f,false,true,ref h);
            Assert(Math.Abs(h-3)<.01f,"slope arrival "+field.Name);
            Assert(!field.Visible(at,1.55f,at,4.55f),"through floor");
            Point crossing=town?field.World(11,1):field.World(5.5f,0);
            Assert(field.Area(crossing,0)==(town?"公寓一层":"吊桥下") &&
                   field.Area(crossing,3)==(town?"公寓二层":"拱廊近道"),"level callout");
            Point low=town?field.World(15.68f,2.5f):field.World(-11.25f,-3.72f);
            Assert(!field.Support(low,0,Data.StandHeight,0,out _,out _) &&
                   field.Support(low,0,Data.LowHeight,0,out _,out _),"low passage");
            if(town) {
                Assert(field.Visible(field.World(-5.5f,2.8f),2.95f,field.World(-5.5f,5.8f),2.95f) &&
                    !field.Visible(field.World(-3.91f,2.8f),2.95f,field.World(-3.91f,5.8f),2.95f),"arch clearance");
                Assert(!field.Visible(field.World(-2,-8.5f),7,field.World(-7,-8.5f),7) &&
                    field.Visible(field.World(-2,-8.5f),8,field.World(-7,-8.5f),8),"pitched roof");
            } else {
                Assert(field.Visible(field.World(0,1),1.55f,field.World(0,5),1.55f) &&
                    !field.Visible(field.World(1.85f,1),1.55f,field.World(1.85f,5),1.55f),"double doors");
            }
        }
        int passes=0;
        foreach(var field in Data.Courts) {
            var times=new float[4*4*6];
            int count=0;
            for(int a=1;a<=4;a++) for(int b=1;b<=4;b++) for(int start=0;start<6;start++) {
                int tick=ReachSightLine(field,a,b,start);
                Assert(tick>=0,"approach "+field.Name+" "+field.Depth+" "+a+"/"+b+"/"+start);
                times[count++]=(float)tick/Data.Hz;
            }
            Array.Sort(times);
            var first=field.Starts[0];
            Console.WriteLine("COURT map={0} size={1}x{2}m spawnGap={3:F2}m approaches={4} "+
                "visibleWithin24m min={5:F2}s median={6:F2}s p95={7:F2}s max={8:F2}s",
                field.Id,field.Width*2,field.Depth*2,DuelPath.Gap(first,new Point(-first.X,-first.Z)),count,
                times[0],(times[count/2-1]+times[count/2])/2,times[(count*95+99)/100-1],times[count-1]);
            passes+=count;
        }
        Console.WriteLine("REMIX COURTS PASS approaches="+passes);
    }
    static void Main()
    {
        Courts();
        Pages();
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
        Console.WriteLine("REMIX CLIENT PASS • protocol, independent press resend, ack and resume");
    }
}
