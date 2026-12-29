using System;
using System.Diagnostics;
using System.Net;
using System.Threading;
using Ac.Remix;

// Production codec and simulation through real UDP. No engine or privileged game commands.
internal static class RoomTest
{
    static readonly Stopwatch Time = Stopwatch.StartNew();
    static double Now => Time.Elapsed.TotalSeconds;
    static Session[] team = new Session[4];
    static int shots, hits;
    static void Until(Func<bool> done, double seconds = 5, Func<Session,Sample> drive = null)
    {
        double end = Now + seconds;
        while (!done())
        {
            if (Now > end) throw new Exception("Timeout in " + team[0]?.State.Phase);
            foreach (var s in team)
            {
                if (s == null) continue;
                s.Poll(Now);
                if(s.State.Phase==Phase.Opening && s.Me.Choice<0 && !s.Pending) s.Press(Op.Pick,default,s.Slot);
                if (s.Error != null) throw new Exception(s.Error);
                s.Send(Now, drive==null?new Sample { Z = 0, Held = Held.Aim }:drive(s));
            }
            Thread.Sleep(3);
        }
    }
    static void VerifyGaze(IPEndPoint endpoint, OnlineServer online)
    {
        foreach(var s in team) s?.Dispose();
        team=new Session[4];
        var end=new int[4];
        var peak=new int[4];
        var frozen=new Point[4];
        var observed=new bool[4];
        var released=new bool[4];
        bool reset=false;
        for(int i=0;i<team.Length;i++) {
            var s=team[i]=new Session(endpoint,"Gaze "+i,i==0?0:team[0].Code,Mode.Challenge,0,1,Now,online,0);
            Until(()=>s.Connected);
            if(s.Slot!=i) throw new Exception("gaze slot");
        }
        foreach(var s in team) s.Press(Op.Ready,default,1);
        Until(()=>Array.TrueForAll(team,s=>s.State.Phase==Phase.Loading));
        foreach(var s in team) s.Press(Op.Loaded,default);
        Sample Drive(Session s) {
            var state=s.State;
            if(state.Phase!=Phase.Fight || s.Herd.Count==0) return default;
            int i=s.Slot;
            var a=state.Cast;
            var p=s.Me;
            var pose=new Sample { Held=i==2?Held.Aim:0 };
            if(a.Age==0 && end[i]==0 && state.Elapsed<6*Data.Hz) pose.Z=1;
            for(int j=0;j<s.Herd.Count;j++) {
                var b=s.Herd.Rows[j];
                if(b.Breed!=Breed.Boss) continue;
                pose.Yaw=(float)(Math.Atan2(b.At.X-p.At.X,b.At.Z-p.At.Z)*180/Math.PI);
                break;
            }
            if(i==3 || i==0 && a.Age>=62) pose.Yaw+=105;
            if(a.Age>0) {
                peak[i]=Math.Max(peak[i],a.Gauge);
                if(i==0 && a.Age>85 && a.Gauge==0 && peak[i]>15) reset=true;
            }
            if(state.Players[0].Bound!=0 || state.Players[3].Bound!=0)
                throw new Exception("bound after looking away");
            if(state.Players[1].Bound>0 && state.Players[2].Bound>0) observed[i]=true;
            if(p.Bound>0) {
                if(a.Age>0 && a.Age<=Data.GazeTicks) throw new Exception("early gaze lock");
                if(end[i]==0) {
                    end[i]=state.Elapsed+p.Bound;
                    frozen[i]=p.At;
                    s.Press(Op.Dash,new Sample{X=1});
                    s.Press(Op.Fire,pose);
                }
                pose.X=1;
                if(p.Dash!=0 || Math.Abs(frozen[i].X-p.At.X)>.01 || Math.Abs(frozen[i].Z-p.At.Z)>.01 ||
                   state.Elapsed+p.Bound!=end[i]) throw new Exception("bound position or expiry");
            } else if(end[i]>0) {
                if(state.Elapsed<end[i]) throw new Exception("premature release");
                pose.X=1;
                if(p.Shots==1 && Math.Abs(frozen[i].X-p.At.X)>.12f) released[i]=true;
            }
            return pose;
        }
        try {
            Until(()=>released[1] && released[2],19,Drive);
        } finally {
            Console.WriteLine("Gaze peaks="+string.Join(",",peak)+" expiry="+string.Join(",",end));
        }
        if(!reset || peak[3]!=0 || !Array.TrueForAll(observed,v=>v))
            throw new Exception("independent sights or remote bind replication");
        Console.WriteLine("REMIX gaze PASS four peers, independent break, hip/ADS, shared bind state, fire and release");
    }
    static void VerifySecondRoom(IPEndPoint endpoint, OnlineServer online)
    {
        // A real player may leave a long fight, then recreate or join a room in
        // the same process. A sample from the old room must never poison the first
        // loadout (and every retransmission with it) on the new room's timeline.
        foreach (var session in team) session?.Dispose();
        team = new Session[2];
        var sawOffline = new bool[2];
        bool recoil=false, pattern=false, forecast=false, followup=false;
        var oldPose = new Sample { Seen = 150 * Data.Hz, Yaw = 130, Pitch = -17, X = -1, Held = Held.Aim };
        for (int i = 0; i < team.Length; ++i) {
            var s = team[i] = new Session(endpoint, "陈sir", i == 0 ? 0 : team[0].Code, Mode.Endless, 0, 0, Now, online);
            s.Snapshot = state => {
                var mate = state.Players[1 - s.Slot];
                if(s.Slot==1 && state.Players[1].Weapon==2 && state.RecoilPitch>0 && state.Spread>0)
                    recoil=true;
                var me=state.Players[s.Slot];
                if(s.Slot==0 && me.Weapon==1 && me.Shots==1 && state.NextKick==1 &&
                   state.Spread>0 && state.NextSpread>state.Spread) {
                    var kick=Data.Patterns[1].Predict(Data.Weapons[1],0,me.Aiming,0,0,0);
                    // A received impulse can already be a couple of ticks into recovery.
                    forecast |= Math.Abs(state.RecoilYaw-kick.Side)<.025f &&
                                Math.Abs(state.RecoilPitch-kick.Rise)<.16f;
                }
                if (mate.Present && !mate.Online) sawOffline[s.Slot] = true;
            };
            Until(() => s.Connected);
            s.Press(Op.Loadout, oldPose, i + 1);
            s.Press(Op.Loadout, oldPose, 9 + i);
            s.Press(Op.Loadout, oldPose, 17 + i);
            s.Press(Op.Loadout, oldPose, 80);
            s.Press(Op.Loadout, oldPose, 88);
            if (i == 0) { double joining = Now + .65; Until(() => Now >= joining); }
        }
        double checkAt = Now + 4.5;
        Until(() => Now >= checkAt, 5);
        foreach (var s in team) {
            Console.WriteLine("Recreate seat=" + s.Slot + " peerOnline=" + s.State.Players[1 - s.Slot].Online +
                " ack=" + s.State.Ack + " reconnects=" + s.Reconnections + " sawPeerOffline=" + sawOffline[s.Slot]);
        }
        foreach (var s in team) {
            if (sawOffline[s.Slot] || s.Reconnections != 0 || s.State.Ack != 5 || s.Me.Tool != s.Slot + 1 ||
                !s.Me.Online || !s.State.Players[1 - s.Slot].Online)
                throw new Exception("a previous match blocked the new lobby");
            s.Press(Op.Ready, oldPose, 1);
        }
        Until(() => Array.TrueForAll(team, s => s.State.Phase == Phase.Loading));
        foreach (var s in team) s.Press(Op.Loaded, default);
        Until(() => Array.TrueForAll(team, s => s.State.Phase == Phase.Fight));
        team[0].Effect = e => {
            if(e.Kind==Fx.Shot && e.Slot==1 && e.Amount==2 && e.Count==8 &&
               e.Extra[0].At.X!=e.Extra[1].At.X) pattern=true;
        };
        team[1].Effect = e => {
            if(e.Kind==Fx.Shot && e.Slot==0 && e.Amount==1 && e.ShotStep==1 && e.Flags<=1) followup=true;
        };
        team[1].Press(Op.Switch,oldPose,2);
        Until(() => team[1].Me.Weapon==2 && team[1].Me.Cooldown==0);
        foreach (var s in team) s.Press(Op.Fire, oldPose);
        team[0].Press(Op.Fire,oldPose);
        Until(() => recoil && pattern && forecast && followup && team[0].Me.Shots==2 && team[1].Me.Shots==1);
        Console.WriteLine("REMIX pattern PASS nine remote shotgun rays, rifle forecast and second impulse");
        foreach (var s in team) s.Press(Op.Extract, oldPose, 1);
        Until(() => Array.TrueForAll(team, s => s.State.Result == Outcome.Evacuated));
        Console.WriteLine("REMIX recreate PASS both seats connected, loadout, fire and evacuation");
        int room = team[0].Code;
        for (uint run = 2; run <= 5; ++run) {
            bool reselect = run == 3 || run == 5;
            var owner = team[0];
            var guest = team[1];
            owner.Press(Op.Again, default, reselect ? 2 : 1);
            Until(() => guest.State.Players[0].Ready);
            if (guest.State.Players[0].BackToLobby != reselect || guest.State.Phase != Phase.Result)
                throw new Exception("result consent");
            guest.Press(Op.Again, default, 1);
            if (reselect) {
                Until(() => Array.TrueForAll(team, s => s.State.Phase == Phase.Lobby));
                if (owner.State.Run != run - 1 || guest.Me.Ready || guest.State.Played != 0)
                    throw new Exception("dirty lobby");
                int map = (int)run;
                uint previous = owner.State.Epoch;
                guest.Press(Op.Configure, default, RoomSelection.Pack(Mode.Tour, 0, 1));
                guest.Press(Op.Ready, default, 1);
                Until(() => owner.State.Players[1].Ready);
                if (owner.State.Epoch != previous || owner.State.Mode != Mode.Endless)
                    throw new Exception("guest changed room");
                owner.Press(Op.Configure, default, RoomSelection.Pack(Mode.Endless, map, map - 2));
                Until(() => Array.TrueForAll(team, s => s.State.Epoch > previous));
                foreach (var s in team) {
                    if (s.State.Mode != Mode.Endless || s.State.Map != map || s.State.Difficulty != map - 2 ||
                        s.State.Players[1].Ready || s.State.Phase != Phase.Lobby)
                        throw new Exception("room settings or stale ready");
                    s.Press(Op.Ready, default, 1);
                }
            }
            Until(() => Array.TrueForAll(team, s => s.State.Phase == Phase.Loading));
            foreach (var s in team) {
                if (s.State.Run != run || s.State.Instance != run || s.Code != room ||
                    s.Me.Tool != s.Slot + 1 || s.Me.Shots != 0 || s.State.Score != 0 ||
                    s.Reconnections != 0 || sawOffline[s.Slot]) throw new Exception("replay continuity");
                s.Press(Op.Loaded, default);
            }
            Until(() => Array.TrueForAll(team, s => s.State.Phase == Phase.Fight));
            foreach (var s in team) s.Press(Op.Extract, default, 1);
            Until(() => Array.TrueForAll(team, s => s.State.Result == Outcome.Evacuated));
        }
        Console.WriteLine("REMIX room PASS five matches, two map/difficulty changes, same room, zero reconnects");

        // Both connections can disappear during the result screen. The server
        // must wait for them and must not replay a pre-outage decision.
        team[0].Press(Op.Again, default, 2);
        Until(() => team[1].State.Players[0].BackToLobby);
        var tick = team[0].State.Tick;
        int[] ports = Array.ConvertAll(team, s => s.LocalPort);
        Thread.Sleep(2450);
        foreach (var s in team) s.Poll(Now);
        Until(() => Array.TrueForAll(team, s => s.State.Tick > tick && !s.Resuming &&
            s.Me.Online && s.State.Players[1 - s.Slot].Online), 9);
        for (int i = 0; i < team.Length; ++i) {
            var s = team[i];
            if (s.Slot != i || s.LocalPort == ports[i] || s.Code != room || s.Reconnections != 1 ||
                s.State.Run != 5 || s.State.Phase != Phase.Result || s.Me.Ready || s.Me.BackToLobby)
                throw new Exception("simultaneous reconnect lost identity or replayed a prior choice");
            s.Press(Op.Again, default, 2);
        }
        Until(() => Array.TrueForAll(team, s => s.State.Phase == Phase.Lobby));
        foreach (var s in team) s.Press(Op.Ready, default, 1);
        Until(() => Array.TrueForAll(team, s => s.State.Phase == Phase.Loading));
        foreach (var s in team) s.Press(Op.Loaded, default);
        Until(() => Array.TrueForAll(team, s => s.State.Phase == Phase.Fight && s.State.Run == 6));
        foreach (var s in team) s.Press(Op.Extract, default, 1);
        Until(() => Array.TrueForAll(team, s => s.State.Result == Outcome.Evacuated));
        Console.WriteLine("REMIX dual outage PASS both seats resumed, reconfirmed, fought and evacuated in match six");
    }
    static void VerifyHostTimeout(IPEndPoint endpoint, OnlineServer online)
    {
        // Withhold all traffic from the creator until the reservation has expired.
        // Disposing the session earlier would send a clean exit and skip this path.
        foreach (var session in team) session?.Dispose();
        team = new Session[2];
        using (var owner = team[0] = new Session(endpoint, "房主", 0, Mode.Endless, 0, 0, Now, online))
        {
            Until(() => owner.Connected);
            int room = owner.Code;
            var guest = team[1] = new Session(endpoint, "队友", room, Mode.Endless, 0, 0, Now, online);
            Until(() => guest.Connected && owner.State.Players[1].Online);
            if (guest.Slot != 1 || guest.State.Host != 0) throw new Exception("initial ownership");
            foreach (var session in team) session.Press(Op.Ready, default, 1);
            Until(() => Array.TrueForAll(team, s => s.State.Phase == Phase.Loading));
            foreach (var session in team) session.Press(Op.Loaded, default);
            Until(() => Array.TrueForAll(team, s => s.State.Phase == Phase.Fight && s.State.Played >= 10));
            int start = guest.State.Played;
            uint before = guest.State.Tick;
            team[0] = null;
            Until(() => !guest.State.Players[0].Online && guest.State.Played >= start + 100);
            if (!guest.State.Players[0].Present || guest.State.Host != 0 || guest.State.Phase != Phase.Fight)
                throw new Exception("no held host seat during fight");
            guest.Press(Op.Fire, default);
            Until(() => guest.Me.Shots == 1);
            guest.Press(Op.Extract, default, 1);
            Until(() => guest.State.Phase == Phase.Result);
            if (guest.State.Result != Outcome.Evacuated || guest.State.Run != 1)
                throw new Exception("guest cannot finish without host");
            guest.Press(Op.Again, default, 1);
            Until(() => guest.Me.Ready && guest.State.Phase == Phase.Result);
            Until(() => guest.State.Phase == Phase.Loading, 36);
            var fresh = guest.State;
            if (fresh.Tick - before < 29 * Data.Hz || fresh.Players[0].Present || fresh.Host != 1 ||
                fresh.Team != 1 || fresh.Run != 2 || guest.Me.Shots != 0 || guest.Code != room || guest.Slot != 1)
                throw new Exception("room or seat changed after expiry");
            uint elapsed = fresh.Tick - before;
            guest.Press(Op.Loaded, default);
            Until(() => guest.State.Phase == Phase.Fight && guest.State.Played > 10);
            guest.Press(Op.Extract, default, 1);
            Until(() => guest.State.Phase == Phase.Result);
            if (guest.State.Result != Outcome.Evacuated || guest.State.Run != 2 || guest.Reconnections != 0)
                throw new Exception("guest replay after expiry");
            Console.WriteLine("REMIX host timeout PASS kept fighting, evacuated, inherited room after " +
                elapsed + " ticks, replayed and evacuated without reconnecting");
        }
    }

    static void Main(string[] args)
    {
        if (Session.DisplayName("<> \n")!="陈sir" || Session.DisplayName("陈陈陈陈陈陈陈陈🐏")!="陈陈陈陈陈陈陈陈" ||
            Session.DisplayName("陈陈陈陈陈陈🐏A羊")!="陈陈陈陈陈陈🐏A") throw new Exception("name boundary");
        var start = new ProcessStartInfo(args[0], "--v3 --loopback --udp-port=0")
            { CreateNoWindow = true, UseShellExecute = false, RedirectStandardOutput = true };
        bool timeoutTest = args[args.Length - 1] == "--host-timeout";
        var online = args.Length > (timeoutTest ? 2 : 1) && !string.IsNullOrEmpty(args[1])
            ? OnlineServer.Read(args[1]) : null;
        using (var server = online==null ? Process.Start(start) : null)
        try
        {
            var endpoint=online?.Target;
            if(server!=null) {
                var hello = server.StandardOutput.ReadLine().Split(' ');
                if (hello[2] != Data.Content.ToString("x8")) throw new Exception("content mismatch");
                Console.WriteLine(string.Join(" ", hello));
                endpoint = new IPEndPoint(IPAddress.Loopback, int.Parse(hello[1]));
            } else Console.WriteLine("Testing TLS + encrypted UDP");
            for (int i = 0; i < 4; ++i)
            {
                team[i] = new Session(endpoint, "陈sir " + i, i == 0 ? 0 : team[0].Code, Mode.Ranch, 0, 1, Now, online);
                Until(() => team[i].Connected);
                if (team[i].Slot != i || team[0].Code != team[i].Code) throw new Exception("slot");
            }
            team[0].Effect = e => { if (e.Kind == Fx.Shot) ++shots; if (e.Kind == Fx.Hit) ++hits; };
            FieldKit Kit(int slot) => slot==0?new FieldKit(0,1,1):
                new FieldKit(slot+3,slot+1,slot==3?4:1,slot==2?2:slot+1);
            foreach (var p in team) {
                p.Press(Op.Loadout, default, p.Slot % 3);
                p.Press(Op.Loadout, default, 8 + p.Slot);
                p.Press(Op.Loadout, default, 16 + p.Slot * 21);
                p.Press(Op.Loadout, default, 80 + p.Slot);
                p.Press(Op.Loadout, default, 88 + p.Slot);
                p.Press(Op.Kit, default, Kit(p.Slot).Packed);
                p.Press(Op.Ready, default, 1);
            }
            Until(() => Array.TrueForAll(team, p => p.State.Phase == Phase.Loading));
            foreach (var p in team) {
                for (int i = 0; i < team.Length; ++i) {
                    var seat = p.State.Players[i];
                    if (seat.Tool != i % 3 || seat.Mods != i * 21 || seat.Contract != i ||
                        seat.Skin != i || seat.Title != i || seat.Kit.Packed!=Kit(i).Packed ||
                        seat.Capacity[1]!=Kit(i).Weapon(0,1).Clip+(i==2?-5:i==3?20:0))
                        throw new Exception("loadout");
                }
                p.Press(Op.Loaded, default);
            }
            Until(() => Array.TrueForAll(team, p => p.State.Phase == Phase.Fight && p.Herd.Count >= 2));
            foreach (var p in team)
            {
                for(int i=0;i<4;i++) if(p.State.Players[i].Primary!=i || p.State.Players[i].Secondary!=-1)
                    throw new Exception("opening choices did not replicate");
                var t = p.Herd.Rows[1]; // The left lane starts behind a hay bale.
                var x = t.At.X - p.Me.At.X;
                var z = t.At.Z - p.Me.At.Z;
                p.Press(Op.Fire, new Sample { Yaw = (float)(Math.Atan2(x,z)*180/Math.PI), Pitch = -2.3f });
                p.Press(Op.Dash, new Sample { X = 1 });
                p.Press(Op.Gadget, default);
                p.Press(Op.Gadget, default);
            }
            Until(() => hits > 0 && shots == 4 && Array.TrueForAll(team, p => p.Me.Shots == 1 && p.Me.DashLock > 0 &&
                p.State.GadgetUses==Data.GadgetUses-1 && p.State.GadgetLock>0 &&
                (p.Slot==3?p.Me.Immune>2*Data.Hz:p.Me.Shield>=Data.GadgetAmounts[0])));
            double resumeAt = Now + 2.3;
            var fourth = team[3]; team[3] = null;
            int originalPort=fourth.LocalPort;
            Until(() => Now > resumeAt && !team[0].State.Players[3].Online);
            team[3] = fourth;
            fourth.Poll(Now);
            Until(() => !fourth.Resuming && team[0].State.Players[3].Online);
            if(fourth.LocalPort==originalPort || fourth.Reconnections!=1) throw new Exception("stale endpoint");
            if (fourth.Me.Shots != 1 || fourth.Slot != 3) throw new Exception("resume identity");
            if (fourth.Me.Kit.Packed!=Kit(3).Packed || fourth.State.GadgetUses!=Data.GadgetUses-1 ||
                fourth.State.GadgetLock<=0) throw new Exception("lost kit or gadget use on resume");
            team[0].Dispose(); team[0] = null;
            Until(() => team[1].State.Host == 1);
            if(fourth.Me.Primary!=3) throw new Exception("lost core on resume");
            Console.WriteLine("REMIX UDP PASS 4 players, loadouts, map ack, " + shots + " shots, " + hits + " hits, dash, reconnect and host migration");
            VerifySecondRoom(endpoint, online);
            if (timeoutTest) VerifyHostTimeout(endpoint, online);
            VerifyGaze(endpoint, online);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("UDP ERROR " + ex.GetType().Name + " " + ex.Message);
            foreach (var s in team) if (s != null) Console.Error.WriteLine("seat=" + s.Slot + " phase=" + s.State.Phase +
                " connected=" + s.Connected + " online=" + s.Me.Online + " tick=" + s.State.Tick + " ack=" + s.State.Ack +
                " herd=" + s.Herd.Count + " shots=" + shots + " hits=" + hits + " resume=" + s.Resuming);
            Environment.ExitCode = 1;
        }
        finally
        {
            foreach (var p in team) p?.Dispose();
            if(server!=null) {
                if (!server.HasExited) server.Kill();
                server.WaitForExit();
            }
        }
    }
}
