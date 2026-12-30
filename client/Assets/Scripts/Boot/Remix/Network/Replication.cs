using System;
using System.IO;
using System.Text;

namespace Ac.Remix
{
    internal enum Mode { Ranch, Tour, Cull, Hold, Escort, Evac, Endless, Challenge, Versus }
    internal enum Goal { Cull, Captain, Hold, Escort, Evac, King }
    internal enum Phase { Lobby, Loading, Fight, Draft, Vote, Result, Opening }
    internal enum Outcome { None, Victory, Defeat, Time, Lost, Evacuated }
    internal enum Fx { Shot, Damage, Dodge, Roar, Hit, Heal, Ping, Charge, Crash, Tool, Hazard, Pickup, Pulse, Shatter, Canister, Swing, Deflect, Stagger, Ability, Snort, Split }
    internal enum Breed { Wool, Ram, Runner, Tank, Spitter, Boss, Copper, Silver, Gold, Platinum, Palladium, Iridium }
    internal enum Intent { Chase, Windup, Rush, Dizzy, Cast, Leap, Burrow }

    internal sealed class Reader
    {
        public readonly byte[] Bytes = new byte[1201];
        int index, length;
        public bool Done => index == length;
        public int Byte()
        {
            if (index >= length) throw new InvalidDataException("Truncated packet");
            return Bytes[index++];
        }
        public int U16() => Byte() | Byte() << 8;
        public uint U32() => (uint)(U16() | U16() << 16);
        public ulong Token() => U32() | (ulong)U32() << 32;
        public float Fixed() => unchecked((short)U16()) * .01f;
        public Point Pos() => new Point(Fixed(), Fixed());
        public string Text()
        {
            int count = Byte();
            if (count > 24 || index + count > length) throw new InvalidDataException("Invalid text");
            string text = Encoding.UTF8.GetString(Bytes, index, count);
            index += count;
            return text;
        }
        public Packet Begin(int size)
        {
            length = size; index = 0;
            if (size < 16 || size > 1200 || U16() != 0x4341 || Byte() != Data.Protocol) return 0;
            var kind = (Packet)Byte();
            return U32() == Data.Content || kind == Packet.Reject ? kind : 0;
        }
    }
    internal sealed partial class Player
    {
        public bool Present, Online, Ready, Loaded, SelfSave, Aiming, WantsOut, BackToLobby;
        public string Name;
        public Point At;
        public float Yaw, Pitch, Speed, Height, Vertical;
        public bool Grounded=true, Crouched, Tucked;
        public int Landing;
        public float Eye => Height+(Crouched?Data.LowEye:Data.StandEye);
        public void ReadMotion(Reader r) {
            int motion=r.Byte();
            Grounded=(motion&1)!=0; Crouched=(motion&2)!=0; Tucked=(motion&4)!=0;
            Landing=motion>>3;
            Vertical=r.Fixed();
            if(Landing>Data.LandingTicks || Math.Abs(Vertical)>50) throw new InvalidDataException("Invalid motion");
        }
        public int Role, Parry, ParryLock, Stagger, Riposte, Combo, Sustained, Bound;
        public int Weapon => Data.Loadouts[Role,Gun];
        public FieldKit Kit;
        public Gun Equipped => Kit.Weapon(Role,Gun);
        public bool Melee => Role==2 && Gun!=0;
        public bool Automatic => Weapon==1 || Weapon==3 || Weapon==8;
        public bool ShellLoad => Data.Weapons[Weapon].Pellets>1;
        public int Hp, MaxHp, Shield, Gun, Rage, Fury, Dash, DashLock, Immune, Reload, Cooldown;
        public int Shots, Hits, Kills, Damage, Rescues, Revive, Target, Tool, ToolLock, LastHit, Choice, Vote;
        public int DashTicks, DashCooldown, Loot, Channel;
        public int Mods, Contract, Relics, LastRelic, Bonus, Skin, Title;
        public uint Cards;
        public int Primary=-1, Secondary=-1;
        public bool Halfway;
        public int Tactic=-1;
        public int Count(int school)
        {
            int n=0;
            for(int i=0;i<Data.CardSchool.Length;i++)
                if(Data.CardSchool[i]==school && (Cards&(1u<<i))!=0) n++;
            return n;
        }
        public int RescueTicks => ((Cards & (1u<<13)) != 0 ? 2 : 3) * Data.Hz;
        public readonly int[] Ammo = new int[3], Capacity = new int[3], Reserve = new int[3], Offer = new int[3];
        public void Read(Reader r)
        {
            Bound=0;
            int f = r.Byte();
            Present = (f & 1) != 0; Online = (f & 2) != 0; Ready = (f & 4) != 0;
            Loaded = (f & 8) != 0; SelfSave = (f & 16) != 0; Aiming = (f & 64) != 0; WantsOut = (f & 128) != 0;
            BackToLobby = (f & 32) != 0;
            if (!Present) { Name = null; return; }
            Name = r.Text(); At = r.Pos(); Height = r.Fixed(); Yaw = r.Fixed(); Pitch = r.Fixed(); ReadMotion(r);
            Hp = r.U16(); MaxHp = r.U16(); Shield = r.U16();
            Role=r.Byte(); Parry=r.Byte(); ParryLock=r.Byte(); Stagger=r.Byte();
            Riposte=r.Byte(); Combo=r.Byte(); Sustained=r.Byte();
            if(Role>=4 || Parry>Data.ParryTicks || ParryLock>Data.ParryCooldown ||
               Stagger>Data.StaggerTicks || Combo>3 || Sustained>12) throw new InvalidDataException("Invalid hero");
            Gun = r.Byte(); Rage = r.Byte(); Fury = r.U16();
            Dash = r.Byte(); DashLock = r.U16(); Immune = r.U16(); Reload = r.U16(); Cooldown = r.Byte();
            for (int i = 0; i < 3; i++) { Ammo[i] = r.Byte(); Capacity[i] = r.Byte(); Reserve[i] = (short)r.U16(); }
            Shots = (int)r.U32(); Hits = (int)r.U32(); Kills = (int)r.U32(); Damage = (int)r.U32();
            Loot = r.Byte()-1; Channel = r.Byte();
            Rescues = r.U16(); Revive = r.Byte(); Target = r.Byte() - 1;
            Tool = r.Byte(); ToolLock = r.U16(); LastHit = r.Byte();
            uint loadout = r.U32();
            Tactic=(int)(loadout>>24)-1;
            Cards=loadout&0x00ffffffu;
            if(Tactic>=Data.Tactics.Length) throw new InvalidDataException("Invalid tactic");
            int build=r.Byte();
            Primary=(build&7)-1; Secondary=((build>>3)&7)-1; Halfway=(build&64)!=0;
            if(Primary>3 || Secondary>3 || (Secondary>=0 && (Secondary==Primary || Primary<0)))
                throw new InvalidDataException("Invalid build");
            Mods = r.Byte(); Contract = r.Byte(); Relics = r.Byte(); LastRelic = r.Byte() - 1;
            Bonus = (int)r.U32(); Skin = r.Byte(); Title = r.Byte(); Kit = new FieldKit(r.U16());
            Choice = r.Byte() - 1; Vote = r.Byte() - 1;
            for (int i = 0; i < 3; ++i) {
                Offer[i] = r.Byte();
                if(Offer[i]>=Data.Cards.Length+Data.Tactics.Length)
                    throw new InvalidDataException("Invalid offer");
            }
            Speed = r.Fixed(); DashTicks = r.Byte(); DashCooldown = r.U16();
            if (!Kit.Valid || Mods >= 64 || Contract >= Data.Contracts.Length || Tool >= Data.Tools.Length ||
                LastRelic >= Data.Relics.Length || Skin >= 6 || Title >= 6 || Gun >= 3 || MaxHp <= 0 || Choice >= 4 || Target >= 4 || Vote >= 2)
                throw new InvalidDataException("Invalid player");
        }
    }
    internal struct AmmoPack
    {
        public Point At;
        public bool Large;
    }
    internal struct Threat
    {
        public int Kind, Life, Delay;
        public float Heading;
        public Point At;
        public float Radius;
    }
    internal sealed class Signature
    {
        public int Age, Mask, Gauge;
        public bool Fierce, Broken;
        public Point Center;
        public float Yaw, Span, Reverse;
        public readonly Point[] Points=new Point[4];
        public int Beat(int id) => Math.Max(0,Age-1-Data.Casts[id].Lead)/Data.Casts[id].Beat;
        public int Time(int id) => Age-1-Data.Casts[id].Lead-Beat(id)*Data.Casts[id].Beat;
        // Discrete attacks land before the end of the beat so their impact
        // remains visible. Keep the world flash, cue and timer on that edge.
        public static int Strike(int id) {
            int end=Data.Casts[id].Beat;
            switch(id) {
                case 1: return end-9;
                case 3: case 11: return end-10;
                case 7: return end-1;
                case 9: case 14: return end-14;
                case 10: return end-11;
                case 12: return end-38;
                case 13: return end-12;
                default: return -1;
            }
        }
        public bool Marked(int slot) => (Mask&(1<<slot))!=0;
        public bool Read(Reader r,int id,Player[] players)
        {
            Age=r.U16();
            if(Age>Data.Casts[id].Length) return false;
            if(id==0) foreach(var p in players) {
                p.Bound=r.Byte();
                if(p.Bound>Data.BindTicks) return false;
            }
            if(Age==0) return true;
            int flags=r.Byte();
            Mask=flags&15; Fierce=(flags&16)!=0; Broken=(flags&32)!=0;
            Gauge=r.Byte(); Center=r.Pos(); Yaw=r.Fixed();
            if(flags>=64 || Gauge>(id==0?Data.GazeTicks:100) ||
               Math.Abs(Yaw)>180.01f || (Broken && id!=7 && id!=13)) return false;
            Span=Reverse=0;
            if(id==3 || id==4) for(int i=0;i<4;++i) Points[i]=r.Pos();
            else {
                Span=r.Fixed();
                if(id==5) Reverse=r.Fixed();
            }
            return true;
        }
    }
    internal sealed partial class State
    {
        public readonly Signature Cast=new Signature();
        public uint Tick, Epoch, Instance, Run, Ack, Frame;
        public Phase Phase;
        public Mode Mode;
        public Goal Goal;
        public Outcome Result;
        public readonly int[] RouteBoss=new int[2];
        public int BossId, Map, Difficulty, Host, Team, Route, Stage, Wave, Time, Elapsed, Played;
        public bool Paused, Contested;
        public int Sector, Barrier, BarrierMax, Exposed, Breaks;
        public bool Carrying;
        public readonly int[] Defeated=new int[Data.BossCount], Parts=new int[4], CanLocks=new int[2], Flights=new int[4];
        public readonly Point[] Nodes=new Point[4], Cans=new Point[4];
        public readonly float[] NodeY=new float[4], CanY=new float[4];
        public bool Transporting => Mode==Mode.Tour && Goal==Goal.Evac && Picked==15 && Sector==0;
        public int Cooling, Combo, Incident;
        public int Quota, Slain, Progress, Required, Integrity, Score, Carried, Picked, Escorts, PingTime, PingOwner;
        public Point Objective, Ping, Force;
        public float RecoilYaw, RecoilPitch, Spread, NextSpread;
        public int NextKick;
        public int Hunt,Surge,Frost,Emergency;
        public int StyleLock, GadgetUses,GadgetLock;
        public readonly Player[] Players;
        public State(bool versus=false) {
            Players=new Player[versus?8:4];
            for(int i=0;i<Players.Length;i++) Players[i]=new Player();
            if(versus) Mode=Mode.Versus;
        }
        public readonly int[] StationLock = new int[2];
        public readonly AmmoPack[] Packs = new AmmoPack[24];
        public int PackCount;
        public readonly Threat[] Threats = new Threat[28];
        public int Count;
        public bool Read(Reader r, uint tick, uint epoch, uint instance)
        {
            Tick = tick; Epoch = epoch; Instance = instance;
            Run = r.U32(); Ack = r.U32(); Frame = r.U32();
            Phase = (Phase)r.Byte(); Mode = (Mode)r.Byte(); Goal = (Goal)r.Byte(); Result = (Outcome)r.Byte();
            Map = r.Byte(); Difficulty = r.Byte(); Host = r.Byte(); Team = r.Byte(); Paused = r.Byte() != 0;
            Route = r.Byte(); Stage = r.Byte(); Wave = r.U16(); Time = (int)r.U32(); Elapsed = (int)r.U32(); Played = (int)r.U32();
            Quota = r.U16(); Slain = r.U16(); Progress = (int)r.U32(); Required = (int)r.U32();
            Incident = r.Byte(); Combo = r.Byte(); Cooling = r.U16(); Contested = r.Byte()!=0;
            Integrity = r.U16(); Score = (int)r.U32(); Objective = r.Pos();
            Sector=r.Byte();
            if(Sector>3) return false;
            BossId=r.Byte();
            if(BossId>=Data.BossCount) return false;
            if(Phase==Phase.Vote) for(int i=0;i<2;i++) {
                RouteBoss[i]=r.Byte();
                if(RouteBoss[i]>=Data.BossCount) return false;
            }
            for(int i=0;i<Defeated.Length;i++) Defeated[i]=r.U16();
            Breaks=r.U16(); Carrying=r.Byte()!=0; Exposed=r.U16(); Barrier=r.U16();
            BarrierMax=0;
            Array.Clear(Parts,0,4);
            Array.Clear(Flights,0,4);
            Array.Clear(CanLocks,0,2);
            if(Barrier>0) {
                BarrierMax=r.U16();
                if(Barrier>BarrierMax) return false;
                for(int i=0;i<4;i++) {
                    Parts[i]=r.Byte();
                    if(Parts[i]>100) return false;
                    if(Parts[i]>0) { Nodes[i]=r.Pos(); NodeY[i]=r.Fixed(); }
                }
                CanLocks[0]=r.Byte(); CanLocks[1]=r.Byte();
                for(int i=0;i<4;i++) {
                    Flights[i]=r.Byte();
                    if(Flights[i]>0) { Cans[i]=r.Pos(); CanY[i]=r.Fixed(); }
                }
            }
            Carried = r.Byte(); Picked = r.Byte(); Escorts = r.Byte(); PingTime = r.U16(); PingOwner = r.Byte(); Ping = r.Pos();
            foreach (var p in Players) {
                p.Read(r);
                if(p.Present && p.Choice>=3 && Phase!=Phase.Opening) return false;
            }
            Force = r.Pos();
            RecoilYaw=r.Fixed(); RecoilPitch=r.Fixed(); Spread=r.Fixed();
            NextKick=r.Byte(); NextSpread=r.Fixed();
            if(Math.Abs(RecoilYaw)>Data.DriftLimit+.01f || RecoilPitch<0 || RecoilPitch>Data.PitchLimit+.01f ||
               Spread<0 || Spread>30 || NextSpread<0 || NextSpread>30) return false;
            Hunt=r.Byte(); Surge=r.Byte(); Frost=r.Byte(); Emergency=r.U16();
            StyleLock=r.Byte();
            if(StyleLock>Data.StyleTicks) return false;
            GadgetUses=r.Byte(); GadgetLock=r.U16();
            if(GadgetUses>Data.GadgetUses || GadgetLock>Data.GadgetCooldown) return false;
            StationLock[0] = r.U16(); StationLock[1] = r.U16();
            PackCount = r.Byte();
            if (PackCount > Packs.Length) return false;
            int large=0;
            for(int bit=0;bit<PackCount;bit+=8) large|=r.Byte()<<bit;
            for (int i = 0; i < PackCount; ++i)
                Packs[i] = new AmmoPack { At = r.Pos(), Large = (large&(1<<i))!=0 };
            Count = r.Byte();
            if (Count > Threats.Length) return false;
            for (int i = 0; i < Count; i++)
                Threats[i] = new Threat { Kind = r.Byte(), At = r.Pos(), Radius = r.Fixed(), Life = r.Byte(), Delay = r.Byte(), Heading = r.Byte()*(360f/256) };
            Cast.Age=0;
            if(Phase==Phase.Fight && (Goal==Goal.King || Goal==Goal.Captain) && !Cast.Read(r,BossId,Players))
                return false;
            return r.Done && Map < Data.Maps.Length && Host < 4 && Team <= 4 && Difficulty < Data.Difficulties.Length &&
                   Phase <= Phase.Opening && Mode <= Mode.Challenge && (Mode!=Mode.Challenge || Map==Data.BossHome[BossId]) && Goal <= Goal.King && Result <= Outcome.Evacuated;
        }
    }
    internal struct Link
    {
        public Point At;
        public int Wear; // 0..100, or 255 for a non-severable segment
    }
    internal struct Sheep
    {
        public int Id, Hp, MaxHp, Elite, Timer, Flags, Skill, BossId, First, Length;
        public Point At;
        public float Yaw, Radius;
        public Breed Breed;
        public Intent Intent;
        public bool Worm => Breed==Breed.Boss && BossId>=12;
    }
    internal sealed class Herd
    {
        public uint Tick;
        public int Count;
        int pages,occupied;
        public readonly Sheep[] Rows = new Sheep[Data.MaxHerd];
        public readonly Link[] Links = new Link[Data.WormLinks];
        public void Clear() { Tick=0; Count=pages=occupied=0; }

        // Decode into the spare snapshot only. The visible herd stays intact
        // if a page is late, repeated, dropped or from a different tick.
        public bool Read(Reader r, uint tick, int boss)
        {
            int count=r.Byte(),page=r.Byte();
            if(tick<Tick || count>Rows.Length || page>(count>Data.PackRows?1:0)) return false;
            if(tick!=Tick) { Clear(); Tick=tick; Count=count; }
            if(count!=Count || (pages&(1<<page))!=0) return false;
            int used=occupied;
            int end=Math.Min(Count,(page+1)*Data.PackRows);
            for(int i=page*Data.PackRows;i<end;++i) {
                var unit=new Sheep {
                    Id=(int)r.U32(), Breed=(Breed)r.Byte(), Intent=(Intent)r.Byte(), At=r.Pos(),
                    Yaw=r.Fixed(), Radius=r.Fixed(), Hp=(int)r.U32(), MaxHp=(int)r.U32(),
                    Elite=r.Byte(), Timer=r.U16(), Flags=r.Byte(), Skill=r.Byte()
                };
                if(unit.Elite>Data.Elites.Length || unit.Breed>Breed.Iridium || unit.Intent>Intent.Burrow ||
                   unit.MaxHp<=0 || unit.Hp<0 || unit.Hp>unit.MaxHp || unit.Radius<=0 || unit.Radius>5) return false;
                if(unit.Breed==Breed.Boss) {
                    unit.BossId=r.Byte();
                    if(unit.BossId!=boss || boss>=Data.BossCount) return false;
                    if(unit.Worm) {
                        unit.First=r.Byte(); unit.Length=r.Byte();
                        if(unit.Length<Data.MinLinks || unit.First+unit.Length>Links.Length) return false;
                        int mask=((1<<unit.Length)-1)<<unit.First;
                        if((used&mask)!=0) return false;
                        used|=mask;
                        Links[unit.First]=new Link{ At=unit.At, Wear=255 };
                        for(int j=1;j<unit.Length;++j) {
                            var at=r.Pos(); int wear=r.Byte();
                            if(wear>100 && wear!=255) return false;
                            Links[unit.First+j]=new Link{ At=at, Wear=wear };
                        }
                    }
                }
                Rows[i]=unit;
            }
            if(!r.Done) return false;
            occupied=used; pages|=1<<page;
            return pages==(count>Data.PackRows?3:1);
        }
    }
    internal struct Pellet
    {
        public Point At;
        public float Height;
        public bool Solid;
    }
    internal struct Effect
    {
        public uint Id;
        public Fx Kind;
        public int Slot, Amount, Flags, ShotStep;
        public Point At, Dest;
        public float Height;
        public int Count;
        public Pellet[] Extra;
    }
}
