using System;
using System.IO;

namespace Ac.Remix
{
    internal struct RosterSeat
    {
        public string Name;
        public int Role,Side,Skin;
        public FieldKit Kit;
    }
    internal sealed class Roster
    {
        public uint Revision;
        public readonly RosterSeat[] Seats=new RosterSeat[8];
        public bool Read(Reader r) {
            Revision=r.U32();
            for(int i=0;i<Seats.Length;i++) {
                ref var entry=ref Seats[i];
                entry.Name=r.Text();entry.Role=r.Byte();entry.Side=r.Byte();entry.Skin=r.Byte();entry.Kit=new FieldKit(r.Byte());
                if(entry.Role>=4 || entry.Side>=2 || entry.Skin>=6 || !entry.Kit.Valid ||
                   entry.Kit.Upgrades!=0 || entry.Kit.Gadget!=0) return false;
            }
            return r.Done && Revision!=0;
        }
    }
    internal struct Frag
    {
        public uint Serial,Tick;
        public int Attacker,Victim,Weapon,Assists,Streak;
        public bool Head;
    }
    internal sealed partial class Player
    {
        public bool Departed;
        public int Side,Swap,Latency,Life,Respawn,Assists,Deaths,Streak,Best,Killer,Cause,Taken,Dealt,Marked,Guard;
        public Point Contact;
        public float ContactY;
        public void ReadDuelist(Reader r,RosterSeat seat)
        {
            int flags=r.Byte();
            Present=(flags&1)!=0;Online=(flags&2)!=0;Ready=(flags&4)!=0;Loaded=(flags&8)!=0;
            Departed=(flags&16)!=0;BackToLobby=(flags&32)!=0;Aiming=(flags&64)!=0;
            Role=seat.Role;Side=seat.Side;Skin=seat.Skin;Kit=seat.Kit;Name=seat.Name;
            if(!Present && !Departed) {Name=null;Life=0;Hp=0;Marked=0;return;}
            Swap=r.Byte()-1;Latency=r.U16();Life=r.Byte();Respawn=r.Byte();
            At=r.Pos();Height=r.Fixed();Yaw=r.Fixed();Pitch=r.Fixed();ReadMotion(r);
            Hp=r.Byte();MaxHp=r.Byte();Shield=r.Byte();Immune=r.Byte();
            Gun=r.Byte();Rage=r.Byte();Fury=r.U16();Reload=r.Byte();Cooldown=r.Byte();
            Dash=r.Byte();DashLock=r.Byte();Parry=r.Byte();ParryLock=r.Byte();Stagger=r.Byte();
            Riposte=r.Byte();Combo=r.Byte();Sustained=r.Byte();LastHit=r.Byte();
            Shots=r.U16();Hits=r.U16();Kills=r.Byte();Assists=r.Byte();Deaths=r.Byte();Damage=(int)r.U32();
            Best=r.Byte();Streak=r.Byte();Marked=r.Byte();
            if(Marked>0) {Contact=r.Pos();ContactY=r.Fixed();}
            if(string.IsNullOrEmpty(Name) || Swap>=8 || MaxHp<=0 || Hp>MaxHp || Shield>Data.PvGuardLimit ||
               Gun>=3 || Combo>3 || Rage>100 || Fury>Data.PvSkillDuration || Marked>Data.PvMarkTicks ||
               Sustained>12 || Respawn>Data.Hz*Data.PvRespawnSeconds) throw new InvalidDataException("Invalid duelist");
            Speed=Role==1?.9f:1;
            DashTicks=Data.DashTicks;DashCooldown=Data.DashCooldown;
            for(int i=0;i<3;i++) Capacity[i]=Data.Weapons[Data.Loadouts[Role,i]].Clip;
        }
    }
    internal sealed partial class State
    {
        public bool PvP=>Mode==Mode.Versus;
        public uint InputEpoch(int slot)=>PvP?(Epoch<<8)|(uint)Players[slot].Life:Epoch;
        public int SideSize,Red,Blue,Winner=-1,FeedCount;
        public int Limit=>SideSize*Data.PvKillsPerPlayer;
        public Court Court=>Data.Courts[Map*2+(SideSize<=2?1:0)];
        public float PingY;
        public bool Overtime,Forfeit;
        public readonly Frag[] Feed=new Frag[8];
        public int CountSide(int side,int role=-1) {
            int n=0;
            foreach(var p in Players) if(p.Present && p.Side==side && (role<0 || p.Role==role)) ++n;
            return n;
        }
        public bool Balanced=>CountSide(0)>0 && CountSide(0)==CountSide(1);
        public int MVP {
            get {
                int best=-1;
                for(int i=0;i<Players.Length;i++) {
                    var p=Players[i];
                    if(!p.Present && !p.Departed) continue;
                    // An idle draw or pre-combat forfeit has no contribution
                    // to reward. Never give the host a free career MVP.
                    if(p.Kills==0 && p.Assists==0 && p.Damage==0) continue;
                    if(best<0) {best=i;continue;}
                    var q=Players[best];
                    if(p.Kills!=q.Kills?p.Kills>q.Kills:p.Assists!=q.Assists?p.Assists>q.Assists:p.Damage>q.Damage) best=i;
                }
                return best;
            }
        }
        public bool ReadVersus(Reader r,uint tick,uint epoch,uint instance,Roster roster,int slot)
        {
            if(r.U32()!=roster.Revision || roster.Revision==0) return false;
            Tick=tick;Epoch=epoch;Instance=instance;Mode=Mode.Versus;
            Run=r.U32();Ack=r.U32();Frame=r.U32();
            Phase=(Phase)r.Byte();Map=r.Byte();Host=r.Byte();SideSize=r.Byte();Team=SideSize*2;
            Time=(int)r.U32();Elapsed=Played=(int)r.U32();
            Red=r.Byte();Blue=r.Byte();Winner=r.Byte()-1;
            int flags=r.Byte();Overtime=(flags&1)!=0;Forfeit=(flags&2)!=0;
            PingTime=r.Byte();PingOwner=r.Byte();Ping=r.Pos();PingY=r.Fixed();
            if(Map>=2 || Host>=8 || SideSize>4 || PingOwner>=8 || Winner>2 || Time<0 ||
               (Phase!=Phase.Lobby && Phase!=Phase.Loading && Phase!=Phase.Fight && Phase!=Phase.Result)) return false;
            for(int i=0;i<Players.Length;i++) Players[i].ReadDuelist(r,roster.Seats[i]);
            var self=Players[slot];
            self.Killer=r.Byte()-1;self.Cause=r.Byte();self.Taken=r.U16();self.Dealt=r.U16();
            StyleLock=r.Byte();self.Guard=r.Byte();
            for(int i=0;i<3;i++) {self.Ammo[i]=r.Byte();self.Reserve[i]=(short)r.U16();}
            RecoilYaw=r.Fixed();RecoilPitch=r.Fixed();Spread=r.Fixed();NextKick=r.Byte();NextSpread=r.Fixed();
            FeedCount=r.Byte();
            if(FeedCount>Feed.Length || self.Killer>=8 || self.Cause>9 || !Players[Host].Present) return false;
            for(int i=0;i<FeedCount;i++) {
                ref var f=ref Feed[i];
                f.Serial=r.U32();f.Tick=r.U32();f.Attacker=r.Byte();f.Victim=r.Byte();
                f.Weapon=r.Byte();f.Assists=r.Byte();f.Streak=r.Byte();f.Head=r.Byte()!=0;
                if(f.Attacker>=8 || f.Victim>=8 || f.Weapon>9 || f.Tick>Tick) return false;
            }
            return r.Done;
        }
    }
    internal readonly struct RemotePose
    {
        public readonly Point At;
        public readonly float Y,Heading;
        public readonly int Life;
        public RemotePose(Player player) {
            At=player.At;Y=player.Height;Heading=player.Yaw;Life=player.Life;
        }
    }
    internal sealed partial class Session
    {
        Roster roster=new Roster(),readRoster=new Roster();
        readonly RemotePose[] previous=new RemotePose[8];
        uint previousTick;
        double drawTime;
        public float Blend => previousTick==0?1:Math.Min(1f,(float)((drawTime-lastState)*Data.Hz/(State.Tick-previousTick)));
        public RemotePose Previous(int slot)=>previous[slot];
        void CapturePrevious(State next) {
            previousTick=State.Epoch==next.Epoch && next.Tick>State.Tick && next.Tick-State.Tick<=6?State.Tick:0;
            for(int i=0;i<previous.Length;i++) previous[i]=new RemotePose(State.Players[i]);
        }
        uint shownTick,shownPhase;
        public void Presented() {shownPhase=State.Epoch;shownTick=InterpolatedTick;}
        uint RenderedTick=>shownPhase==State.Epoch && shownTick>0?shownTick:InterpolatedTick;
        uint InterpolatedTick=>previousTick==0?State.Tick:previousTick+(uint)Math.Round(Blend*(State.Tick-previousTick));
    }
}
