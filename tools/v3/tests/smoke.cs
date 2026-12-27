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
    static void Until(Func<bool> done, double seconds = 5)
    {
        double end = Now + seconds;
        while (!done())
        {
            if (Now > end) throw new Exception("Timeout in " + team[0]?.State.Phase);
            foreach (var s in team)
            {
                if (s == null) continue;
                s.Poll(Now);
                if (s.Error != null) throw new Exception(s.Error);
                s.Send(Now, new Sample { Z = 0, Held = Held.Aim });
            }
            Thread.Sleep(3);
        }
    }
    static void Main(string[] args)
    {
        if (Session.DisplayName("<> \n")!="陈sir" || Session.DisplayName("陈陈陈陈陈陈陈陈🐏")!="陈陈陈陈陈陈陈陈" ||
            Session.DisplayName("陈陈陈陈陈陈🐏A羊")!="陈陈陈陈陈陈🐏A") throw new Exception("name boundary");
        var start = new ProcessStartInfo(args[0], "--v3 --loopback --udp-port=0")
            { CreateNoWindow = true, UseShellExecute = false, RedirectStandardOutput = true };
        var online=args.Length>1 && !string.IsNullOrEmpty(args[1]) ? OnlineServer.Read(args[1]) : null;
        using (var server = online==null ? Process.Start(start) : null)
        try
        {
            var endpoint=online?.Target;
            if(server!=null) {
                var hello = server.StandardOutput.ReadLine().Split(' ');
                if (hello[2] != Data.Content.ToString("x8")) throw new Exception("content mismatch");
                Console.WriteLine(string.Join(" ", hello));
                endpoint = new IPEndPoint(IPAddress.Loopback, int.Parse(hello[1]));
            } else Console.WriteLine("Online server authenticated via TLS + encrypted UDP");
            for (int i = 0; i < 4; ++i)
            {
                team[i] = new Session(endpoint, "陈sir " + i, i == 0 ? 0 : team[0].Code, Mode.Ranch, 0, 1, Now, online);
                Until(() => team[i].Connected);
                if (team[i].Slot != i || team[0].Code != team[i].Code) throw new Exception("slot");
            }
            team[0].Effect = e => { if (e.Kind == Fx.Shot) ++shots; if (e.Kind == Fx.Hit) ++hits; };
            foreach (var p in team) {
                p.Press(Op.Loadout, default, p.Slot % 3);
                p.Press(Op.Loadout, default, 8 + p.Slot);
                p.Press(Op.Loadout, default, 16 + p.Slot * 21);
                p.Press(Op.Loadout, default, 80 + p.Slot);
                p.Press(Op.Loadout, default, 88 + p.Slot);
                p.Press(Op.Ready, default, 1);
            }
            Until(() => Array.TrueForAll(team, p => p.State.Phase == Phase.Loading));
            foreach (var p in team) {
                for (int i = 0; i < team.Length; ++i) {
                    var seat = p.State.Players[i];
                    if (seat.Tool != i % 3 || seat.Mods != i * 21 || seat.Contract != i ||
                        seat.Skin != i || seat.Title != i) throw new Exception("loadout");
                }
                p.Press(Op.Loaded, default);
            }
            Until(() => Array.TrueForAll(team, p => p.State.Phase == Phase.Fight && p.Herd.Count >= 2));
            foreach (var p in team)
            {
                var t = p.Herd.Rows[1]; // The left lane starts behind a hay bale.
                var x = t.At.X - p.Me.At.X;
                var z = t.At.Z - p.Me.At.Z;
                p.Press(Op.Fire, new Sample { Yaw = (float)(Math.Atan2(x,z)*180/Math.PI), Pitch = -2.3f });
                p.Press(Op.Dash, new Sample { X = 1 });
            }
            Until(() => hits > 0 && shots == 4 && Array.TrueForAll(team, p => p.Me.Shots == 1 && p.Me.DashLock > 0));
            double resumeAt = Now + 2.3;
            var fourth = team[3]; team[3] = null;
            int originalPort=fourth.LocalPort;
            Until(() => Now > resumeAt && !team[0].State.Players[3].Online);
            team[3] = fourth;
            fourth.Poll(Now);
            Until(() => !fourth.Resuming && team[0].State.Players[3].Online);
            if(fourth.LocalPort==originalPort || fourth.Reconnections!=1) throw new Exception("stale endpoint");
            if (fourth.Me.Shots != 1 || fourth.Slot != 3) throw new Exception("resume identity");
            team[0].Dispose(); team[0] = null;
            Until(() => team[1].State.Host == 1);
            Console.WriteLine("REMIX UDP PASS 4 players, loadouts, map ack, " + shots + " shots, " + hits + " hits, dash, reconnect and host migration");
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
