using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using Ac.Remix;

// This fixture only talks to the game server it starts on 127.0.0.1.
// Both directions of each link independently delay and lose whole datagrams.
internal static class NetworkTrial
{
    static readonly Stopwatch Clock = Stopwatch.StartNew();
    static double Now => Clock.Elapsed.TotalSeconds;
    static void Require(bool ok, string message)
    {
        if (!ok) throw new InvalidOperationException(message);
    }

    sealed class Lane
    {
        readonly Random random;
        readonly int loss;
        readonly double delay;
        readonly Queue<(double due, byte[] packet)> queue = new Queue<(double,byte[])>();
        public int Drops { get; private set; }
        public int Packets { get; private set; }
        public Lane(int ms, int percent, int seed)
        {
            delay = ms / 2000.0;
            loss = percent;
            random = new Random(seed);
        }
        public bool Enqueue(byte[] packet, double now)
        {
            ++Packets;
            if (random.Next(100) < loss) { ++Drops; return false; }
            queue.Enqueue((now+delay, packet));
            return true;
        }
        public void Forward(UdpClient socket, IPEndPoint endpoint, double now)
        {
            while (queue.Count > 0 && queue.Peek().due <= now) {
                var data = queue.Dequeue().packet;
                socket.Send(data, data.Length, endpoint);
            }
        }
    }

    sealed class Trial : IDisposable
    {
        readonly UdpClient relay = new UdpClient(new IPEndPoint(IPAddress.Loopback,0));
        readonly IPEndPoint server, client;
        readonly Lane up, down;
        readonly Session game;
        readonly HashSet<uint> attempts = new HashSet<uint>(), delivered = new HashSet<uint>();
        readonly int rtt, loss;
        readonly bool sword;
        int failures;
        bool blocked, guarding, staggered, cooldown, second;
        uint began;
        int pressed, clips, firstDropped, transmissions, shotEffects;
        double next, settle, start = Now;
        bool ready, loaded, switched, reloading;
        public bool Done { get; private set; }
        public string Row { get; private set; }
        public Trial(IPEndPoint server, int rtt, int loss, bool sword=false)
        {
            this.sword = sword;
            this.rtt = rtt;
            this.loss = loss;
            this.server = server;
            int seed = 13579 + 100*rtt + loss;
            up = new Lane(rtt, loss, seed);
            down = new Lane(rtt, loss, seed+90001);
            game = new Session((IPEndPoint)relay.Client.LocalEndPoint, "百发", 0, Mode.Ranch, 0, 0, Now);
            client = new IPEndPoint(IPAddress.Loopback, game.LocalPort);
            game.Effect = fx => {
                if(fx.Slot!=game.Slot) return;
                if(fx.Kind==Fx.Shot) ++shotEffects;
                if(fx.Kind==Fx.Stagger) ++failures;
            };
            if(sword) game.Snapshot=InspectParry;
        }
        void Pump(double now)
        {
            while (relay.Available > 0) {
                IPEndPoint src = null;
                var body = relay.Receive(ref src);
                Require(body.Length <= 1200, "oversized datagram");
                if (src.Equals(server)) down.Enqueue(body, now);
                else {
                    Require(src.Equals(client), "unexpected endpoint");
                    bool sent = up.Enqueue(body, now);
                    // The ordered kit edge has a two-byte value. All others have one byte.
                    if (body[3] != (int)Packet.Input) continue;
                    Require(body.Length >= 36 && body[35] <= 12, "input header");
                    int cursor=36;
                    for (int n=0; n<body[35]; n++) {
                        int i=cursor;
                        Require(i+20<=body.Length, "input edge");
                        var op=(Op)body[i+12];
                        cursor+=op==Op.Kit || op==Op.Configure?21:20;
                        if (op != (sword?Op.Parry:Op.Fire)) continue;
                        ++transmissions;
                        uint seq = BitConverter.ToUInt32(body,i);
                        if (attempts.Add(seq) && !sent) ++firstDropped;
                        if (sent) delivered.Add(seq);
                    }
                    Require(cursor==body.Length, "input size");
                }
            }
            up.Forward(relay, server, now);
            down.Forward(relay, client, now);
        }
        static Sample Aim(Session game)
        {
            var me = game.Me;
            var sample = new Sample { X=0, Z=0, Held=Held.Aim };
            double distance = double.MaxValue;
            for (int i = 0; i < game.Herd.Count; ++i) {
                var s = game.Herd.Rows[i];
                double x = s.At.X - me.At.X, z = s.At.Z - me.At.Z;
                double d = Math.Sqrt(x*x+z*z);
                if (d >= distance) continue;
                distance = d;
                sample.Yaw = (float)(Math.Atan2(x,z)*180/Math.PI);
                double pitch = Math.Atan2(s.Radius*1.47-1.55, Math.Max(.1,d))*180/Math.PI;
                sample.Pitch = (float)Math.Max(-79, Math.Min(79, pitch));
            }
            return sample;
        }
        void InspectParry(State state)
        {
            if(state.Phase!=Phase.Fight) return;
            var me=game.Me;
            string key=$"parry RTT={rtt} loss={loss} tick={state.Tick}";
            Require(me.Role==2 && me.Gun==1 && me.Shots==0 && me.DashLock==0 && me.ToolLock==0 &&
                me.At.X==Data.Maps[state.Map].Start.X && me.At.Z==Data.Maps[state.Map].Start.Z, "stagger cancelled "+key);
            if(me.ParryLock==0) return;
            int age=Data.ParryCooldown-me.ParryLock;
            uint activation=state.Tick-(uint)age;
            if(began!=activation) {
                Require(began==0 || second && activation>=began+Data.ParryCooldown,"duplicate activation "+key);
                began=activation;
            }
            Require(me.Parry==Math.Max(0,Data.ParryTicks-age) &&
                me.Stagger==(age<Data.ParryTicks?0:Math.Max(0,Data.ParryTicks+Data.StaggerTicks-age)),
                "server timer mismatch "+key);
            guarding|=me.Parry>0;
            staggered|=me.Stagger>0;
            cooldown|=age>=Data.ParryTicks+Data.StaggerTicks;
        }
        void Parry(double now)
        {
            var me=game.Me;
            if(!switched) {
                switched=game.Press(Op.Parry,default);
                // A second edge in the same packet must not start a second window.
                Require(switched && game.Press(Op.Parry,default),"guard input");
            }
            if(!blocked && me.Stagger>0) {
                // Keep enough time for the round trip even at 200 ms RTT.
                Require(me.Stagger>=12,"missing early stagger snapshot");
                foreach(var op in new[]{Op.Switch,Op.Fire,Op.Dash,Op.Tool,Op.Parry})
                    Require(game.Press(op,default),"blocked edge");
                blocked=true;
            }
            if(me.ParryLock!=0 || !blocked || game.Pending) return;
            if(!second) {
                Require(failures==1 && guarding && staggered && cooldown,"first stagger observation");
                second=game.Press(Op.Parry,default);
                return;
            }
            Require(failures==2 && attempts.Count==4 && delivered.Count==4 && game.Reconnections==0 &&
                game.PeakPacket<=1200, "parry deduplication");
            Done=true;
            Row=string.Join(",",rtt,loss,attempts.Count,failures,transmissions,firstDropped,up.Packets,up.Drops,
                down.Packets,down.Drops,game.PeakPacket,(now-start).ToString("F3",CultureInfo.InvariantCulture));
            Console.WriteLine(Row);
        }
        public void Step()
        {
            if (Done) return;
            var now = Now;
            Pump(now);
            game.Poll(now);
            var state = game.State;
            var me = game.Me;
            Require(game.Error == null && now-start < 55 && !game.Resuming && state.Phase != Phase.Result,
                $"RTT {rtt} loss {loss} {game.Error} phase {state.Phase} resuming {game.Resuming} duration {now-start:F2} tick {state.Tick} hp {me.Hp} pressed {pressed} shots {me.Shots} fx {shotEffects} ammo {me.Ammo[0]}");
            var sample = new Sample();
            if (game.Connected) {
                switch (state.Phase) {
                case Phase.Lobby:
                    if (!ready) {
                        Require(game.Press(Op.Loadout,sample,sword?98:18), "loadout");
                        Require(game.Press(Op.Kit,sample,new FieldKit(5,4,6,4).Packed), "kit");
                        ready = game.Press(Op.Ready,sample,1);
                    }
                    break;
                case Phase.Loading:
                    if (!loaded) loaded = game.Press(Op.Loaded,sample);
                    break;
                case Phase.Opening:
                    if(game.Me.Choice<0 && !game.Pending) game.Press(Op.Pick,sample,0);
                    break;
                case Phase.Fight:
                    Require(me.Kit.Packed==new FieldKit(5,4,6,4).Packed,"kit lost before fight");
                    if(sword) { Parry(now); break; }
                    Require(me.Capacity[0]==20 && me.Shots<=pressed && shotEffects<=pressed && me.Hp>0,
                        $"duplicate or down RTT={rtt} loss={loss} shot={me.Shots}/{pressed} hp={me.Hp}");
                    if (!switched) switched = game.Press(Op.Switch,sample,0);
                    if (me.Gun!=0) break;
                    sample = Aim(game);
                    if (me.Hp<68 && me.ToolLock==0 && state.Elapsed%25==0) game.Press(Op.Tool,sample);
                    if (pressed == 100) {
                        if (me.Shots!=100 || shotEffects!=100) break;
                        if (settle==0) settle=now+.5;
                        if (now<settle) break;
                        Require(attempts.Count==100 && delivered.Count==100 && me.Ammo[0]==0 &&
                                game.PeakPacket<=1200 && game.Reconnections==0, "input or packet count");
                        Row = string.Join(",",rtt,loss,pressed,me.Shots,shotEffects,transmissions,firstDropped,
                            up.Packets,up.Drops,down.Packets,down.Drops,game.BytesOut,game.BytesIn,game.PeakPacket,
                            (now-start).ToString("F3",CultureInfo.InvariantCulture));
                        Done=true;
                        Console.WriteLine(Row);
                        return;
                    }
                    if (reloading) {
                        if (me.Reload>0 || me.Ammo[0]!=20) break;
                        reloading=false;
                        ++clips;
                    }
                    if (pressed == (clips+1)*20) {
                        if (me.Shots==pressed) reloading=game.Press(Op.Reload,sample);
                        break;
                    }
                    if (now>=next) {
                        Require(game.Press(Op.Fire,sample), "full input window");
                        ++pressed;
                        next=now+.235;
                    }
                    break;
                }
            }
            game.Send(now,sample);
            Pump(Now);
        }
        public void Dispose()
        {
            game.Dispose();
            // The client sends Bye to this relay, not directly to the server.
            // Drain the teardown packet before retiring the port, otherwise the
            // previous matrix keeps 20 now-unreachable peers until timeout.
            try {
                while(relay.Available>0) {
                    IPEndPoint src=null;
                    var bytes=relay.Receive(ref src);
                    if(src.Equals(client) && bytes.Length>=4 && bytes[3]==(byte)Packet.Bye)
                        relay.Send(bytes,bytes.Length,server);
                }
            } finally { relay.Dispose(); }
        }
    }

    static void Matrix(IPEndPoint endpoint, string output, bool sword=false)
    {
        var runs = new List<Trial>();
        string header = sword?"rttMs,lossPct,parryEdges,staggerFx,parryCopies,firstDrops,packetsUp,lostUp,packetsDown,lostDown,maxBytes,seconds":"rttMs,lossPct,presses,shots,shotFx,fireCopies,firstFireDrops,packetsUp,lostUp,packetsDown,lostDown,bytesUp,bytesDown,maxBytes,seconds";
        Console.WriteLine(header);
        try {
            foreach (int delay in new[]{0,80,100,150,200})
                foreach (int loss in new[]{0,3,5,10}) runs.Add(new Trial(endpoint,delay,loss,sword));
            while (runs.Exists(t=>!t.Done)) {
                foreach (var trial in runs) trial.Step();
                Thread.Sleep(1);
            }
            using (var w = new StreamWriter(output)) {
                w.WriteLine(header);
                foreach (var trial in runs) w.WriteLine(trial.Row);
            }
            Console.WriteLine(sword?"REMIX parry PASS 20 links, 40 windows, 40 staggers, 20 cancellation attempts":"REMIX network PASS 20 links, 2000 short taps");
        } finally {
            foreach (var trial in runs) trial.Dispose();
        }
    }
    // Keep a second party in the lobby while the first plays. Silence is
    // created by withholding Poll/Send, never by changing a server timestamp.
    static void Lifecycle(IPEndPoint endpoint)
    {
        var match=new Session[4];
        var lobby=new Session[4];
        var sleeping=new HashSet<Session>();
        double lostAt=0;
        bool resumed=false, expired=false;
        int sleepingPort=0;
        void Pump(Session s)
        {
            if(s==null || sleeping.Contains(s)) return;
            s.Poll(Now);
            Require(s.Error==null,"connection: "+s.Error);
            if(s.State.Phase==Phase.Opening && s.Me.Choice<0 && !s.Pending) s.Press(Op.Pick,default,s.Slot);
            s.Send(Now,default);
        }
        void Wait(Func<bool> done,string name,double timeout=6)
        {
            double end=Now+timeout;
            while(!done()) {
                if(Now>=end) {
                    string Describe(Session s) => s==null ? "-" :
                        $"{s.Slot}/{s.State.Phase}/tick{s.State.Tick}/run{s.State.Run}/host{s.State.Host}/reconnects{s.Reconnections}";
                    throw new TimeoutException(name+" match="+string.Join(", ",Array.ConvertAll(match,Describe))+
                        " lobby="+string.Join(", ",Array.ConvertAll(lobby,Describe)));
                }
                if(lostAt>0 && !resumed && Now-lostAt>=28.5) {
                    sleeping.Remove(lobby[2]);
                    lobby[2].Poll(Now);
                    Require(lobby[2].Resuming && lobby[2].LocalPort!=sleepingPort,"late resume must replace socket");
                    resumed=true;
                }
                if(lostAt>0 && !expired && Now-lostAt>=31.5) {
                    lobby[0].Poll(Now);
                    Require(lobby[0].Error!=null && lobby[0].Error.Contains("30"),"offline deadline");
                    expired=true;
                }
                foreach(var s in match) Pump(s);
                foreach(var s in lobby) Pump(s);
                Thread.Sleep(2);
            }
        }
        bool Together(Phase p) => Array.TrueForAll(match,s=>s.State.Phase==p);
        void Join(Session[] group)
        {
            for(int i=0;i<4;i++) {
                var seat=group[i]=new Session(endpoint,"陈sir"+i,i==0?0:group[0].Code,Mode.Endless,0,3,Now);
                Wait(()=>seat.Connected,"join");
                Require(seat.Slot==i,"new seat");
            }
            Wait(()=>Array.TrueForAll(group,s=>s.State.Players[3].Online),"all present");
        }
        try {
            Join(lobby); Join(match);
            Require(lobby[0].Code!=match[0].Code,"room isolation");
            sleepingPort=lobby[2].LocalPort;
            sleeping.Add(lobby[0]);
            sleeping.Add(lobby[2]);
            lostAt=Now;
            foreach(var s in match) s.Press(Op.Ready,default,1);
            Wait(()=>Together(Phase.Loading),"first load");
            var fourth=match[3];
            sleeping.Add(fourth);
            for(int i=0;i<3;i++) match[i].Press(Op.Loaded,default);
            Wait(()=>match[0].State.Phase==Phase.Opening && !match[0].State.Players[3].Online &&
                     !lobby[1].State.Players[0].Online && !lobby[1].State.Players[2].Online,"loading with disconnect");
            Require(lobby[1].State.Host==0 && lobby[1].State.Players[2].Present,"held seats");
            sleeping.Remove(fourth);
            Wait(()=>Together(Phase.Fight) && match[0].State.Players[3].Online,"catch up without loading ack");
            Require(fourth.Reconnections==1 && fourth.State.Team==4 && fourth.Slot==3,"catch up identity");
            Wait(()=>Together(Phase.Result),"all down",70);
            Require(Array.TrueForAll(match,s=>s.State.Result==Outcome.Defeat && s.State.Run==1),"party defeat");
            Console.WriteLine("REMIX lifecycle PASS missed load, rejoined during fight, four down");
            for(uint run=2;run<=4;++run) {
                for(int i=0;i<3;i++) match[i].Press(Op.Again,default,1);
                Wait(()=>match[3].State.Players[2].Ready,"three again");
                Require(Together(Phase.Result),"again must wait for all");
                fourth.Press(Op.Again,default,1);
                Wait(()=>Together(Phase.Loading),"next load");
                Require(Array.TrueForAll(match,s=>s.State.Run==run && s.State.Instance==run &&
                    s.Me.Shots==0 && s.Me.Hp==s.Me.MaxHp && s.State.Played==0 && s.State.Score==0),"fresh state");
                foreach(var s in match) s.Press(Op.Loaded,default);
                Wait(()=>Together(Phase.Fight),"restart");
                match[0].Press(Op.Extract,default,1);
                match[1].Press(Op.Extract,default,1);
                Wait(()=>fourth.State.Players[0].WantsOut && fourth.State.Players[1].WantsOut,"two votes");
                Require(Together(Phase.Fight),"no majority");
                match[2].Press(Op.Extract,default,1);
                Wait(()=>Together(Phase.Result),"majority vote");
                Require(Array.TrueForAll(match,s=>s.State.Result==Outcome.Evacuated),"extraction");
            }
            Wait(()=>expired && resumed && !lobby[2].Resuming && lobby[1].State.Players[2].Online &&
                !lobby[1].State.Players[0].Present && lobby[1].State.Host==1,"expiry and migration",35);
            Require(lobby[2].Reconnections==1 && lobby[2].Slot==2 && lobby[2].Code==lobby[1].Code,
                "28.5s reservation");
            using (var replacement=new Session(endpoint,"归队",lobby[1].Code,Mode.Cull,1,0,Now)) {
                Wait(()=>{ Pump(replacement); return replacement.Connected; },"released seat");
                Require(replacement.Slot==0 && replacement.State.Host==1,"replacement seat");
                lobby[1].Press(Op.Configure,default,RoomSelection.Pack(Mode.Hold,4,2));
                Wait(()=>{
                    Pump(replacement);
                    return replacement.State.Map==4 && replacement.State.Difficulty==2 &&
                        replacement.State.Mode==Mode.Hold && lobby[2].State.Map==4 && lobby[3].State.Map==4;
                },"new host selects map");
                Require(replacement.State.Host==1 && replacement.State.Phase==Phase.Lobby,
                    "replacement cannot take ownership");
            }
            Console.WriteLine("REMIX lifecycle PASS 3 unanimous restarts and exits, 28.5s resume, 31.5s expiry, migration, replacement");
        } finally {
            foreach(var s in match) s?.Dispose();
            foreach(var s in lobby) s?.Dispose();
        }
    }
    static void Main(string[] args)
    {
        var start = new ProcessStartInfo(args[0],"--v3 --loopback --udp-port=0") {
            CreateNoWindow=true,UseShellExecute=false,RedirectStandardOutput=true
        };
        using (var server = Process.Start(start))
        try {
            string[] hello = (server.StandardOutput.ReadLine() ?? "").Split(' ');
            Require(hello.Length==3 && hello[0]=="AC4" && hello[2]==Data.Content.ToString("x8"), "AC4 server mismatch");
            var endpoint = new IPEndPoint(IPAddress.Loopback,int.Parse(hello[1]));
            Matrix(endpoint,Path.ChangeExtension(args[1],".parry.csv"),true);
            Matrix(endpoint,args[1]);
            Lifecycle(endpoint);
        } catch(Exception e) {
            if(Environment.GetEnvironmentVariable("GITHUB_ACTIONS")=="true") {
                string message=e.Message.Replace("%","%25").Replace("\r","%0D").Replace("\n","%0A");
                Console.WriteLine("::error title=Network playback::"+message);
            }
            Console.Error.WriteLine(e);
            Environment.ExitCode=1;
        } finally {
            if (!server.HasExited) server.Kill();
            server.WaitForExit();
        }
    }
}
