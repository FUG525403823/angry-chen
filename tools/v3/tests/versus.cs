using Ac.Remix;
using System;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using Link=Ac.Tests.DuelLink;
using System.Linq;
using System.Threading;

// All clients use the production Session and normal controls.
internal static class VersusTrial
{
    static readonly Stopwatch clock=Stopwatch.StartNew();
    static double Now=>clock.Elapsed.TotalSeconds;
    static Session[] team;
    static Sample[] poses;
    static Link[] links;
    static int interrupted=-1;
    static int effects,maxSeat;
    static void Check(bool condition,string reason) {
        if(!condition) throw new Exception(reason);
    }
    static void Wait(string name,Func<bool> done,double timeout=12,Action step=null) {
        double end=Now+timeout;
        while(!done()) {
            if(Now>end) throw new Exception("timeout "+name);
            for(int i=0;i<team.Length;i++) {
                var g=team[i];
                if(g==null) continue;
                bool cut=i==interrupted;
                if(links[i]!=null) links[i].Pump(g.LocalPort,cut);
                if(cut) continue;
                g.Poll(Now);
                if(g.Error!=null) throw new Exception(g.Error);
                g.Send(Now,poses[i]);
            }
            step?.Invoke();
            Thread.Sleep(2);
        }
    }
    static void All(string why,Func<Session,bool> done) => Wait(why,()=>team.All(g=>done(g)));
    static void Press(Op op,int value=0) {
        foreach(var g in team) Check(g.Press(op,default,value),"could not send "+op);
    }
    static void Match() {
        Press(Op.Ready,1);
        All("loading",g=>g.State.Phase==Phase.Loading);
        Press(Op.Loaded);
        All("fight",g=>g.State.Phase==Phase.Fight);
        foreach(var g in team) Check(g.State.Limit==team.Length*4 && g.Me.Life==1 &&
            g.Me.Hp==Data.PvHealth[g.Me.Role] && g.State.Team==team.Length,"rules");
    }
    static void Stress() {
        var tail=team[team.Length-1];
        int port=tail.LocalPort;
        uint start=team[0].State.Tick;
        bool[] jumped=new bool[team.Length],low=new bool[team.Length],cast=new bool[team.Length];
        for(int i=0;i<team.Length;++i) {
            var g=team[i];
            poses[i]=new Sample { X=0,Z=0,Yaw=g.Me.Yaw,Pitch=-7 };
            g.Press(Op.Jump,poses[i]);
        }
        Wait("jumps",()=>jumped.All(x=>x),4,()=>{
            for(int i=0;i<team.Length;++i) jumped[i]|=!team[i].Me.Grounded;
        });
        for(int i=0;i<team.Length;++i) {
            var g=team[i];
            poses[i].Held=Held.Crouch|Held.Automatic;
            g.Press(Op.Switch,poses[i],2);
            g.Press(Op.Fire,poses[i]);
        }
        Wait("shots",()=>low.All(x=>x),6,()=>{
            for(int i=0;i<team.Length;++i) {
                var me=team[i].Me;
                low[i]|=me.Shots>0 && me.Crouched;
            }
        });
        interrupted=team.Length-1;double resume=Now+2.55;
        Wait("silent seat",()=>!team[0].State.Players[team.Length-1].Online && Now>=resume);
        interrupted=-1;
        Wait("resume",()=>tail.Connected && !tail.Resuming && tail.LocalPort!=port &&
              team[0].State.Players[tail.Slot].Online && tail.State.Tick>start+100);
        Check(tail.Slot==team.Length-1 && tail.Me.Life==1 && tail.Reconnections==1,"resume identity");
        for(int i=0;i<team.Length;++i) {
            poses[i].Held=Held.Aim;
            team[i].Press(Op.Switch,poses[i],1);
        }
        Wait("skills ready",()=>team.All(g=>g.Me.Rage==100),22);
        Press(Op.Rage);
        Wait("all skills active",()=>cast.All(x=>x),4,()=>{
            for(int i=0;i<team.Length;++i) cast[i]|=team[i].Me.Fury>0;
        });
        Check(effects>0 && maxSeat==team.Length-1,"remote events");
        Console.WriteLine("PVP actions PASS all seats jumped, crouched, shot, switched, cast and reconnected");
    }
    // Real-time seat retention and host hand-off, with a simultaneous co-op
    // room using the same UDP service and the same four-digit code space.
    static void Expiry(IPEndPoint endpoint) {
        var friends=new Session[4];
        var lead=team[0];var witness=team[1];
        void Pump() {
            foreach(var f in friends) if(f!=null) {
                f.Poll(Now);
                Check(f.Error==null,"co-op disconnected");
                f.Send(Now,default);
            }
        }
        void Until(string name,Func<bool> done,double timeout=6)=>Wait(name,done,timeout,Pump);
        try {
            for(int i=0;i<friends.Length;i++) {
                var f=friends[i]=new Session(endpoint,"合作"+i,i==0?0:friends[0].Code,Mode.Endless,0,1,Now);
                Until("co-op seat",()=>f.Connected);
                Check(f.Slot==i && f.Code!=lead.Code && f.State.Players.Length==4,"room isolation");
            }
            int code=friends[0].Code;
            Until("co-op roster",()=>friends.All(f=>f.State.Players.All(p=>p.Present && p.Online)));
            int port=lead.LocalPort,life=lead.Me.Life,side=lead.Me.Side,role=lead.Me.Role;
            uint run=lead.State.Run,tick=witness.State.Tick;
            interrupted=0;
            double start=Now;
            Until("absent host",()=>witness.State.Host!=0 && !witness.State.Players[0].Online);
            int host=witness.State.Host;
            Until("29s hold",()=>Now-start>=29,31);
            Check(witness.State.Players[0].Present && witness.State.Phase==Phase.Fight,"seat released early");
            double hz=(witness.State.Tick-tick)/(Now-start);
            Check(Math.Abs(hz-Data.Hz)<.5,"server tick rate");
            interrupted=-1;
            Until("late resume",()=>!lead.Resuming && lead.LocalPort!=port && lead.State.Tick>tick+1400 &&
                  witness.State.Players[0].Online);
            Check(lead.State.Run==run && lead.Slot==0 && lead.Me.Role==role && lead.Me.Side==side &&
                  lead.Me.Life==life && lead.State.Host==host && lead.Reconnections==1,"seat changed");
            Console.WriteLine("PVP late return PASS seconds="+(Now-start).ToString("F2")+
                              " Hz="+hz.ToString("F2")+" host="+host+" life="+life);
            for(int i=1;i<team.Length;i++) if(team[i].Me.Side==side) {
                team[i].Dispose();team[i]=null;
            }
            Until("last seat",()=>witness.State.CountSide(side)==1);
            friends[0].Dispose();friends[0]=null;
            Until("co-op migration",()=>friends.Skip(1).All(f=>f.State.Host==1 && !f.State.Players[0].Present));
            interrupted=0;
            start=Now;
            Until("expiry",()=>witness.State.Phase==Phase.Result,32);
            double elapsed=Now-start;
            Check(elapsed>=29.85 && elapsed<=30.45 && witness.State.Forfeit &&
                witness.State.Winner==1-side && !witness.State.Players[0].Present,"timeout forfeit");
            Until("late socket",()=>Now-start>30.3);
            lead.Poll(Now);
            Check(lead.Error!=null && lead.Error.Contains("30"),"late socket accepted");
            Check(friends.Skip(1).All(f=>f.Code==code && f.State.Phase==Phase.Lobby &&
                  f.State.Players.Count(p=>p.Present)==3 && !f.State.PvP && f.Reconnections==0),"co-op affected");
            Console.WriteLine("PVP expiry PASS seconds="+elapsed.ToString("F2")+" forfeit, rejected resume, independent co-op");
        } finally {
            interrupted=-1;
            foreach(var f in friends) f?.Dispose();
        }
    }
    static void Lineup(int port,int code) {
        team=new Session[7];links=new Link[7];poses=new Sample[7];
        var paths=team.Select(_=>new DuelPath()).ToArray();
        uint[] last=new uint[7];int nextReport=0;
        try {
            for(int i=0;i<7;i++) {
                var g=team[i]=new Session(new IPEndPoint(IPAddress.Loopback,port),"压力席"+(i+1),code,Mode.Versus,0,1,Now);
                Wait("join "+i,()=>g.Connected);
                Check(g.Slot==i+1,"lineup slot");
                g.Press(Op.Hero,default,(i+1)/2);
                Wait("pick",()=>g.Me.Role==g.Slot/2 && !g.Pending);
            }
            All("full lobby",g=>g.State.CountSide(0)==4 && g.State.CountSide(1)==4);
            MatchWithHost();
            Wait("observer left",()=>team.All(g=>!g.State.Players[0].Present),140,()=>{
                for(int i=0;i<team.Length;i++) {
                    var g=team[i];
                    if(g.State.Tick==last[i] || g.State.Phase!=Phase.Fight) continue;
                    last[i]=g.State.Tick;
                    poses[i]=paths[i].Lineup(g);
                    if(i==0 && g.State.Elapsed>=nextReport) {
                        nextReport=g.State.Elapsed+150;
                        Console.WriteLine("Formation "+g.State.Elapsed+" "+string.Join(" ",g.State.Players.Select(
                            p=>p.At.X.ToString("F2")+","+p.At.Z.ToString("F2")+"/"+p.Hp)));
                    }
                }
            });
            Console.WriteLine("Lineup shots "+string.Join(",",team.Select(g=>g.Me.Shots)));
        } finally {foreach(var g in team) g?.Dispose();}
    }
    static void MatchWithHost() {
        Press(Op.Ready,1);
        All("loading",g=>g.State.Phase==Phase.Loading);
        Press(Op.Loaded);
        All("fight",g=>g.State.Phase==Phase.Fight);
    }
    static void Denied(IPEndPoint endpoint,Mode mode,int code,string reason,bool oldContent=false) {
        using(var relay=oldContent?new UdpClient(new IPEndPoint(IPAddress.Loopback,0)):null)
        using(var other=new Session(oldContent?(IPEndPoint)relay.Client.LocalEndPoint:endpoint,"验证",code,mode,0,1,Now)) {
            Wait(reason,()=>other.Error!=null,3,()=>{
                other.Poll(Now);
                Check(!other.Connected,"unexpected admission");
                other.Send(Now,default);
                while(relay!=null && relay.Available>0) {
                    IPEndPoint via=null;
                    var bytes=relay.Receive(ref via);
                    // Mutate only the content ID both ways. A rejection must
                    // reach the correct handshake even across content versions.
                    Array.Copy(BitConverter.GetBytes(0x90509500u),0,bytes,4,4);
                    relay.Send(bytes,bytes.Length,via.Port==endpoint.Port?
                        new IPEndPoint(IPAddress.Loopback,other.LocalPort):endpoint);
                }
            });
            Check(other.Error.Contains(reason),"expected "+reason+", got "+other.Error);
            Console.WriteLine("PVP denied PASS "+other.Error);
        }
    }
    static void Main(string[] args) {
        if(args[0]=="--lineup") {
            try {Lineup(int.Parse(args[1]),int.Parse(args[2]));}
            catch(Exception ex) {Console.Error.WriteLine(ex);Environment.ExitCode=1;}
            return;
        }
        int n=int.Parse(args[1]),map=int.Parse(args[2]);
        bool lossy=args.Contains("--loss"),full=args.Contains("--full");
        var secure=args[3]=="-"?null:OnlineServer.Read(args[3]);
        var spawn=new ProcessStartInfo(args[0],"--v3 --loopback --udp-port=0") {
            UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true
        };
        team=new Session[n];links=new Link[n];poses=new Sample[n];
        using(var server=secure==null?Process.Start(spawn):null)
        try {
            IPEndPoint endpoint=secure?.Target;
            if(server!=null) {
                var status=server.StandardOutput.ReadLine().Split(' ');
                Check(status[2]==Data.Content.ToString("x8"),"content");
                endpoint=new IPEndPoint(IPAddress.Loopback,int.Parse(status[1]));
            }
            for(int i=0;i<n;++i) {
                if(lossy) links[i]=new Link(endpoint,i);
                var g=team[i]=new Session(links[i]?.Local??endpoint,"对战联机八席长名",i==0?0:team[0].Code,
                        Mode.Versus,1-map,1,Now,secure);
                g.Effect=e=>{++effects;maxSeat=Math.Max(maxSeat,e.Slot);};
                Wait("join "+i,()=>g.Connected);
                Check(g.Slot==i,"seat");
            }
            All("roster",g=>g.State.CountSide(1)==n/2 && g.State.CountSide(0)==n/2);
            if(secure==null) {
                Denied(endpoint,Mode.Versus,0,"请更新游戏",true);
                Denied(endpoint,Mode.Endless,team[0].Code,"房间类型不符");
                if(n==8) Denied(endpoint,Mode.Versus,team[0].Code,"房间已满");
            }
            team[0].Press(Op.PickCourt,default,map);
            All("map",g=>g.State.Map==map && !g.Me.Ready);
            team[0].Press(Op.Side,default,1);
            All("swap offer",g=>g.State.Players[0].Swap==1);
            team[1].Press(Op.Side,default,0);
            All("swap",g=>g.State.Players[0].Side==1 && g.State.Players[1].Side==0);
            for(int i=n-1;i>=0;--i) {
                var g=team[i];
                int role=i/2;
                g.Press(Op.Hero,default,role);g.Press(Op.Style,default,53);
                g.Press(Op.Kit,default,28);
                Wait("role "+i,()=>!g.Pending && g.Me.Role==role);
            }
            All("loadouts",g=>!g.Pending && g.Me.Role==g.Slot/2 && g.Me.Kit.Suit==6 && g.Me.Kit.Upgrades==0);
            Match();
            if(secure==null) Denied(endpoint,Mode.Versus,team[0].Code,"已经开战");
            if(args.Contains("--expiry")) {Expiry(endpoint);return;}
            if(full) FinishByFire();
            else Stress();
            if(full) {
                uint run=team[0].State.Run;
                Press(Op.Again,1);
                All("replay",g=>g.State.Phase==Phase.Loading && g.State.Run!=run && g.State.Red+g.State.Blue==0);
                Press(Op.Loaded);
                All("rematch",g=>g.State.Phase==Phase.Fight && g.Me.Life==1);
            }
            int peak=team.Max(g=>g.PeakPacket);
            Check(peak+(secure==null?40:0)<=1200,"maximum packet");
            Check(team.Take(full?n:n-1).All(g=>g.Reconnections==0),"unplanned reconnect");
            int defeated=team[0].Me.Side;
            for(int i=0;i<n;i++) if(team[i].Me.Side==defeated) {
                team[i].Dispose();team[i]=null;
                links[i]?.Pump(0,false);
            }
            Wait("forfeit",()=>team.All(g=>g==null || g.State.Phase==Phase.Result &&
                 g.State.Forfeit && g.State.Winner==1-defeated && g.State.Host!=0),36);
            foreach(var g in team) g?.Press(Op.Again,default,2);
            Wait("lobby",()=>team.All(g=>g==null || g.State.Phase==Phase.Lobby));
            if(lossy) {
                Check(links.All(x=>x.Reordered>0 && x.Drops>0),"loss profile");
                Console.WriteLine("links packets="+links.Sum(x=>x.Packets)+" dropped="+links.Sum(x=>x.Drops)+" reordered="+links.Sum(x=>x.Reordered));
            }
            Console.WriteLine("PVP UDP PASS seats="+n+" map="+map+" max="+peak+" effects="+effects+
                " secure="+(secure!=null)+" elapsed="+Now.ToString("F1"));
        } catch(Exception ex) {
            Console.Error.WriteLine(ex);
            foreach(var g in team) if(g!=null) Console.Error.WriteLine("seat="+g.Slot+" "+g.State.Phase+
                " tick="+g.State.Tick+" side="+g.Me.Side+" role="+g.Me.Role+" loaded="+g.Me.Loaded+
                " reconnects="+g.Reconnections+" shots="+g.Me.Shots+" hp="+g.Me.Hp+" life="+g.Me.Life+" axis="+g.Me.At.X+","+g.Me.At.Z);
            Environment.ExitCode=1;
        } finally {
            foreach(var g in team) g?.Dispose();
            foreach(var l in links) l?.Dispose();
            if(server!=null && !server.HasExited) { server.Kill();server.WaitForExit(); }
        }
    }
    // The test harness walks a one metre grid on the ground floor using
    // only normal movement and aim samples. No bot or test op ships in-game.
    static void FinishByFire() {
        var last=new uint[team.Length];
        var paths=team.Select(_=>new DuelPath()).ToArray();
        var lastScore=-1;
        Wait("complete scored match",()=>team.All(g=>g.State.Phase==Phase.Result),350,()=>{
            for(int i=0;i<team.Length;++i) {
                var g=team[i];var s=g.State;var me=g.Me;
                if(s.Tick==last[i] || s.Phase!=Phase.Fight) continue;
                last[i]=s.Tick; poses[i]=default;
                if(i==0 && lastScore!=s.Red+s.Blue) {
                    lastScore=s.Red+s.Blue;
                    Console.WriteLine("score "+s.Red+"-"+s.Blue+" t="+s.Elapsed/Data.Hz);
                }
                var pose=paths[i].Input(g);
                poses[i]=pose;
            }
        });
        var result=team[0].State;
        Check(!result.Forfeit && result.Red+result.Blue>0,"empty match");
        string Score(State s)=>s.Winner+" "+s.Red+" "+s.Blue+" "+string.Join(",",s.Players.Select(
            p=>p.Kills+"/"+p.Deaths+"/"+p.Assists+"/"+p.Damage));
        Check(team.All(g=>Score(g.State)==Score(result)),"inconsistent scoreboard");
        Check(result.Players.Sum(p=>p.Kills)==result.Red+result.Blue && result.Players.Sum(p=>p.Deaths)==result.Red+result.Blue,"lost frag");
        Console.WriteLine("PVP full match PASS "+Score(result));
        Array.Clear(poses,0,poses.Length);
    }
}
