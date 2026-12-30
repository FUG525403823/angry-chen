using Ac.Remix;
using System;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Collections.Generic;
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
    static bool muted;
    static int effects,maxSeat;
    static void Check(bool condition,string reason) {
        if(!condition) throw new Exception(reason);
    }
    sealed class Link : IDisposable
    {
        readonly UdpClient relay=new UdpClient(new IPEndPoint(IPAddress.Loopback,0));
        readonly IPEndPoint server;
        readonly Random rng;
        readonly List<(double due,byte[] data,int dest,int serial)> queue=new List<(double,byte[],int,int)>();
        public int Drops,Packets,Reordered;
        readonly int[] last=new int[2];
        public IPEndPoint Local=>(IPEndPoint)relay.Client.LocalEndPoint;
        public Link(IPEndPoint target,int seat) {server=target;rng=new Random(317+seat*83);}
        public void Pump(Session game,bool cut) {
            var now=Now;
            while(relay.Available>0) {
                IPEndPoint address=null;
                var bytes=relay.Receive(ref address);
                if(cut) continue;
                if(game==null) {
                    if(address.Port!=server.Port) relay.Send(bytes,bytes.Length,server);
                    continue;
                }
                int dest=address.Port==server.Port?game.LocalPort:server.Port;
                Check(bytes.Length+40<=1200,"envelope");
                ++Packets;
                if(rng.Next(100)<10) {++Drops;continue;}
                queue.Add((now+.018+rng.NextDouble()*.053,bytes,dest,Packets));
            }
            for(int j=queue.Count-1;j>=0;--j) {
                var msg=queue[j];
                if(msg.due>now) continue;
                queue.RemoveAt(j);
                if(cut || game==null || (msg.dest!=server.Port && msg.dest!=game.LocalPort)) continue;
                int side=msg.dest==server.Port?0:1;
                if(msg.serial<last[side]) ++Reordered;
                last[side]=msg.serial;
                relay.Send(msg.data,msg.data.Length,new IPEndPoint(IPAddress.Loopback,msg.dest));
            }
        }
        public void Dispose()=>relay.Close();
    }
    static void Wait(string name,Func<bool> done,double timeout=12,Action step=null) {
        double end=Now+timeout;
        while(!done()) {
            if(Now>end) throw new Exception("timeout "+name);
            for(int i=0;i<team.Length;i++) {
                var g=team[i];
                if(g==null) continue;
                bool cut=muted && i==team.Length-1;
                links[i]?.Pump(g,cut);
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
        muted=true;double resume=Now+2.55;
        Wait("silent seat",()=>!team[0].State.Players[team.Length-1].Online && Now>=resume);
        muted=false;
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
    static void Main(string[] args) {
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
            Check(team.Take(n-1).All(g=>g.Reconnections==0),"unplanned reconnect");
            int defeated=team[0].Me.Side;
            for(int i=0;i<n;i++) if(team[i].Me.Side==defeated) {
                team[i].Dispose();team[i]=null;
                links[i]?.Pump(null,false);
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
                " shots="+g.Me.Shots+" hp="+g.Me.Hp+" life="+g.Me.Life+" axis="+g.Me.At.X+","+g.Me.At.Z);
            Environment.ExitCode=1;
        } finally {
            foreach(var g in team) g?.Dispose();
            foreach(var l in links) l?.Dispose();
            if(server!=null && !server.HasExited) { server.Kill();server.WaitForExit(); }
        }
    }
    // The test harness walks a one metre grid on the ground floor using
    // only normal movement and aim samples. No bot or test op ships in-game.
    static float Gap(Point a,Point b) => (float)Math.Sqrt((a.X-b.X)*(a.X-b.X)+(a.Z-b.Z)*(a.Z-b.Z));
    static Point Route(Court field, Point a,Point target) {
        int X(int key)=>key%80-40;
        int Z(int key)=>key/80-40;
        Point At(int key)=>new Point(X(key),Z(key));
        bool Free(Point p) => field.Support(p,0,1.8f,0,out _,out _);
        var path=new int[6400];
        var todo=new Queue<int>();
        int start=40+(int)Math.Round(a.X)+80*(40+(int)Math.Round(a.Z)),best=start;
        path[start]=-1;todo.Enqueue(start);
        float dist=Gap(a,target);
        while(todo.Count>0) {
            int at=todo.Dequeue();var p=At(at);
            float gap=Gap(p,target);
            if(gap<dist) {best=at;dist=gap;}
            if(dist<1.1f) break;
            foreach(int offset in new[]{1,-1,80,-80}) {
                int k=at+offset;
                if(path[k]!=0 || !Free(At(k))) continue;
                if(!Free(new Point((X(k)+p.X)*.5f,(Z(k)+p.Z)*.5f))) continue;
                path[k]=at;
                todo.Enqueue(k);
            }
        }
        if(best==start) return target;
        // Skip only corners which are clear for a standing character.
        while(best!=start) {
            Point b=At(best);
            float h=0;
            if(Gap(a,b)<4 && Gap(field.Move(a,b.X-a.X,b.Z-a.Z,false,true,ref h),b)<.06f)
                return b;
            if(path[best]==start) return b;
            best=path[best];
        }
        return target;
    }
    static void FinishByFire() {
        var last=new uint[team.Length];var nextPath=new uint[team.Length];var way=new Point[team.Length];
        var tap=new uint[team.Length];var lastScore=-1;
        Wait("complete scored match",()=>team.All(g=>g.State.Phase==Phase.Result),350,()=>{
            for(int i=0;i<team.Length;++i) {
                var g=team[i];var s=g.State;var me=g.Me;
                if(s.Tick==last[i] || s.Phase!=Phase.Fight) continue;
                last[i]=s.Tick; poses[i]=default;
                if(i==0 && lastScore!=s.Red+s.Blue) {
                    lastScore=s.Red+s.Blue;
                    Console.WriteLine("score "+s.Red+"-"+s.Blue+" t="+s.Elapsed/Data.Hz);
                }
                if(me.Hp==0) {nextPath[i]=0;continue;}
                var court=s.Court;
                Player foe=null;
                float best=float.MaxValue;
                foreach(var p in s.Players) if(p.Present && p.Side!=me.Side && p.Hp>0) {
                    float range=Gap(me.At,p.At);
                    float rank=range+(court.Visible(me.At,me.Eye,p.At,p.Eye)?0:100)+(p.Immune>0?30:0);
                    if(rank<best) {best=rank;foe=p;}
                }
                if(foe==null) continue;
                float d=Gap(me.At,foe.At);
                bool shoot=best<100 && d<(me.Role==2?2.95f:24);
                Point aim=foe.At;
                if(!shoot) {
                    if(nextPath[i]<=s.Tick || Gap(me.At,way[i])<.6f) {
                        nextPath[i]=s.Tick+13;way[i]=Route(court,me.At,foe.At);
                    }
                    aim=way[i];
                }
                var pose=new Sample {Yaw=(float)(Math.Atan2(aim.X-me.At.X,aim.Z-me.At.Z)*180/Math.PI),
                    Pitch=shoot?(float)(Math.Atan2(foe.Eye-me.Eye,Math.Max(.01f,d))*180/Math.PI):0,
                    Held=shoot?Held.Aim:Held.Sprint,Z=shoot?0:1};
                if(shoot) {
                    pose.Yaw-=s.RecoilYaw;
                    pose.Pitch-=s.RecoilPitch;
                    if(pose.Yaw<-180) pose.Yaw+=360;
                    if(pose.Yaw>180) pose.Yaw-=360;
                    if(me.Automatic) pose.Held|=Held.Automatic;
                    else if(me.Cooldown<=1 && tap[i]<=s.Tick) {
                        tap[i]=s.Tick+5;g.Press(Op.Fire,pose);
                    }
                    if(me.Rage>=100 && !g.Pending) g.Press(Op.Rage,pose);
                    if(me.Reserve[me.Gun]==0 && me.Ammo[me.Gun]==0 && !g.Pending)
                        g.Press(Op.Switch,pose,0);
                }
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
