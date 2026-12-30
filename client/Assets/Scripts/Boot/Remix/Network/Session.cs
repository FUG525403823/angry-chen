using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Ac.Remix
{
    internal sealed partial class Session : IDisposable
    {
        Socket socket;
        readonly OnlineServer server;
        OnlineChannel channel;
        readonly IPEndPoint endpoint;
        public int LocalPort => ((IPEndPoint)socket.LocalEndPoint).Port;
        public long BytesIn {get;private set;}
        public long BytesOut {get;private set;}
        public long Received {get;private set;}
        public long Sent {get;private set;}
        public int PeakPacket {get;private set;}
        public int Reconnections {get;private set;}
        readonly Output output = new Output();
        readonly Reader reader = new Reader();
        readonly Effect[] effects = new Effect[46];
        readonly string name;
        readonly Mode mode;
        readonly int map, difficulty, request;
        readonly ulong nonce;
        readonly InputStream input = new InputStream();
        ulong token;
        double nextHello, nextSend, started, lastState, renewAfter;
        bool attached, received, disposed, needsSocket;
        uint lastEffect;
        State pending;
        Herd otherHerd = new Herd();
        public State State { get; private set; }
        public Herd Herd { get; private set; } = new Herd();
        public Player Me => State.Players[Slot];
        public int Slot { get; private set; }
        public int Code { get; private set; }
        public uint Frame => input.Frame;
        public bool Pending => input.Pending != 0;
        public int SelectedGun => input.SelectedGun(Me.Gun,State.InputEpoch(Slot));
        public bool Connected => received;
        public bool Resuming { get; private set; }
        public string Error { get; private set; }
        public Action<Effect> Effect { get; set; }
        public Action<State> Snapshot { get; set; }
        public double StateAge(double now) => Math.Max(0, now - lastState);

        public Session(IPEndPoint target, string nickname, int code, Mode mode, int map, int difficulty, double now,
            OnlineServer server=null,int boss=0)
        {
            State=new State(mode==Mode.Versus);
            pending=new State(mode==Mode.Versus);
            this.server=server;
            this.mode = mode; this.map = mode==Mode.Challenge?boss:map; this.difficulty = difficulty; request = code;
            name = DisplayName(nickname);
            nonce = BitConverter.ToUInt64(Guid.NewGuid().ToByteArray(), 0) | 1;
            endpoint=server?.Target ?? target;
            socket=Open();
            started = lastState = now;
        }
        internal static string DisplayName(string value)
        {
            var clean=new StringBuilder(24);
            int bytes=0;
            string source=(value??"").Trim();
            for(int i=0;i<source.Length;i++) {
                char ch=source[i];
                if(ch=='<' || ch=='>' || char.IsControl(ch) || ch=='\u2028' || ch=='\u2029') continue;
                bool pair=char.IsSurrogatePair(source,i);
                if(!pair && char.IsSurrogate(ch)) continue;
                int size=pair?4:ch<128?1:ch<2048?2:3;
                if(bytes+size>24) break;
                clean.Append(ch); bytes+=size;
                if(pair) clean.Append(source[++i]);
            }
            string result=clean.ToString().Trim();
            return result.Length==0?"陈sir":result;
        }
        Socket Open()
        {
            var udp=new Socket(AddressFamily.InterNetwork,SocketType.Dgram,ProtocolType.Udp);
            try {
                udp.Connect(endpoint);udp.Blocking=false;
                if(server!=null) {
                    var next=new OnlineChannel(server);
                    channel?.Dispose();
                    channel=next;
                }
                return udp;
            }
            catch {udp.Dispose();throw;}
        }
        // Bind the replacement before closing the old endpoint. A backlog of old
        // state packets can no longer masquerade as a successful reconnect.
        void ResumeConnection(double now)
        {
            if(!Resuming) {
                Resuming=needsSocket=true;
                nextHello=0;
                ++Reconnections;
            }
            // A TLS ticket cannot outlive an extended UDP outage. Get a fresh
            // one while the original room still holds our seat.
            if(server!=null && !needsSocket && now>=renewAfter) needsSocket=true;
            if(!needsSocket || now<nextHello) return;
            try {
                var fresh=Open();
                socket.Dispose();
                socket=fresh;
                needsSocket=false;
                renewAfter=now+7;
            } catch(SocketException) {
                // The adapter may still be offline. Do not poll the stale socket.
                nextHello=now+.4;
            }
        }
        public bool Press(Op kind, Sample pose, int value = 0)
        {
            if (!received || Resuming || disposed) return false;
            // Only this session owns its clock. A recycled camera sample can
            // point thousands of ticks into the future of a newly created room.
            // Stamp once at capture, then retransmit that immutable edge.
            if (State.Phase != Phase.Fight) pose = default;
            pose.Phase = State.InputEpoch(Slot);
            pose.Seen = Seen;
            nextSend = 0;
            return input.Press(kind, pose, value);
        }
        public uint Seen => State.PvP && State.Phase==Phase.Fight ? RenderedTick : Herd.Tick != 0 && State.Phase == Phase.Fight ? Herd.Tick : State.Tick;
        public void Send(double now, Sample pose)
        {
            if (disposed || needsSocket || Error != null || (channel!=null && !channel.Ready)) return;
            if (!attached || Resuming)
            {
                if (now < nextHello) return;
                nextHello = now + .4;
                if (Resuming)
                {
                    output.Begin(Packet.Resume); output.Token(token); output.Token(nonce);
                }
                else
                {
                    output.Begin(Packet.Hello); output.Token(nonce);
                    output.U16(request); output.Byte((int)mode); output.Byte(map);
                    output.Byte(difficulty); output.Text(name);
                }
                Flush();
                return;
            }
            if (!received || now < nextSend) return;
            nextSend = now + (State.Phase == Phase.Fight ? .019 : .09);
            if (State.Phase != Phase.Fight) pose = default;
            pose.Seen = Seen; pose.Phase = State.InputEpoch(Slot);
            input.Write(output, token, pose);
            Flush();
        }
        void Flush()
        {
            try {
                int n=channel==null ? socket.Send(output.Bytes,output.Length,SocketFlags.None)
                    : channel.Send(socket,output.Bytes,output.Length);
                BytesOut+=n;
                Sent++;PeakPacket=Math.Max(PeakPacket,n);
            }
            catch (System.Security.Cryptography.CryptographicException) { Error="联机加密不可用，请重新启动游戏"; }
            catch (SocketException) { /* UDP connection reset and would-block are retried by Poll. */ }
        }
        public void Poll(double now)
        {
            drawTime=now;
            if (disposed || Error != null) return;
            if(attached && now-lastState>30) {Error="已超过 30 秒重连保留时间";return;}
            if(attached && now-lastState>1.25) ResumeConnection(now);
            if(needsSocket) return;
            if(channel!=null && !channel.Ready) {
                try {
                    if(!channel.Poll()) {
                        if(!attached && now-started>9) Error="连接超时，请检查网络后重试";
                        return;
                    }
                    nextHello=0;
                } catch(IOException ex) {
                    if(!Resuming) Error=ex.Message;
                    else { needsSocket=true; nextHello=now+.5; }
                    return;
                } catch(Exception ex) when(ex is System.Security.Cryptography.CryptographicException ||
                    ex is DllNotFoundException || ex is EntryPointNotFoundException) {
                    Error="联机加密不可用，请使用 Windows 64 位客户端";return;
                }
            }
            for (int i = 0; i < 128; ++i)
            {
                try
                {
                    if (!socket.Poll(0, SelectMode.SelectRead)) break;
                    int n,size;
                    if(channel==null) n=size=socket.Receive(reader.Bytes);
                    else n=channel.Receive(socket,reader.Bytes,out size);
                    Received++;BytesIn+=size;PeakPacket=Math.Max(PeakPacket,size);
                    if(n>0) Consume(reader,n,now);
                }
                catch (SocketException) { break; }
                catch (Exception ex) when(ex is System.Security.Cryptography.CryptographicException ||
                    ex is DllNotFoundException || ex is EntryPointNotFoundException) {
                    Error="联机加密不可用，请使用 Windows 64 位客户端";return;
                }
                catch (InvalidDataException) { /* Discard the entire datagram, retain the previous full state. */ }
            }
            if (!attached && now - started > 9) Error = server==null ?
                "连接超时，请检查服务器地址和 UDP 端口" : "服务器未响应，请检查网络后重试";
        }
        void Consume(Reader r, int n, double now)
        {
            var kind = r.Begin(n);
            if (kind == 0) return;
            ulong key = r.Token();
            if (kind == Packet.Reject && key == nonce && (!attached || Resuming))
            {
                int code = r.Byte();
                if(!r.Done) return;
                string[] reasons = { "无法连接", "版本不同，请更新游戏", "昵称或配置无效",
                    "房间不存在，请核对房码", "这桌已经开战", "房间已满", "重连保留时间已过", "服务器房间已满", "房间类型不符，请切换合作或对战入口" };
                Error = reasons[code < reasons.Length ? code : 0];
                return;
            }
            if (kind == Packet.Welcome && key == nonce && (!attached || Resuming))
            {
                ulong next = r.Token();
                int code = r.U16(), slot = r.Byte();
                uint ack = r.U32(), frame = r.U32();
                if (!r.Done || slot >= State.Players.Length || next == 0 || code < 1000 || code > 9999 || (attached && next != token)) return;
                if(attached && (slot!=Slot || code!=Code) || request!=0 && code!=request) return;
                if(!attached) lastState=now;
                token = next; Slot = slot; Code = code;
                if (!attached) input.Reset(frame, ack);
                else input.Acknowledge(ack);
                attached = true;
                return;
            }
            if (!attached || key != token) return;
            uint tick = r.U32(), epoch = r.U32(), instance = r.U32();
            if(mode==Mode.Versus && kind==Packet.Roster) {
                if(readRoster.Read(r) && readRoster.Revision>roster.Revision) {
                    var swap=roster;roster=readRoster;readRoster=swap;
                }
                return;
            }
            if (kind == (mode==Mode.Versus?Packet.Versus:Packet.State))
            {
                if ((received && tick <= State.Tick) || epoch < State.Epoch || instance < State.Instance) return;
                bool valid=mode==Mode.Versus?pending.ReadVersus(r,tick,epoch,instance,roster,Slot):pending.Read(r,tick,epoch,instance);
                if(!valid || !pending.Players[Slot].Present) return;
                if(mode==Mode.Versus) CapturePrevious(pending);
                var pattern=Data.Patterns[pending.Players[Slot].Weapon];
                if(pending.NextKick>=(pattern.Kicks?.Length??1)) return;
                if (State.Instance != instance || epoch != State.Epoch) { Herd.Clear(); otherHerd.Clear(); }
                var temp = State; State = pending; pending = temp;
                lastState = now; received = true; Resuming = false;
                input.Acknowledge(State.Ack);
                Snapshot?.Invoke(State);
                return;
            }
            if (!received || epoch != State.Epoch || instance != State.Instance || State.Phase != Phase.Fight) return;
            if (mode!=Mode.Versus && kind == Packet.Herd && tick > Herd.Tick && otherHerd.Read(r, tick, State.BossId))
            {
                var temp = Herd; Herd = otherHerd; otherHerd = temp;
            }
            if (kind == Packet.Effects)
            {
                int count = r.Byte();
                if (count > effects.Length) return;
                for (int i = 0; i < count; i++)
                {
                    ref var e = ref effects[i];
                    e.Id=r.U32(); e.Kind=(Fx)r.Byte(); e.Slot=r.Byte(); e.Amount=(int)r.U32();
                    e.Flags=r.Byte(); e.At=r.Pos(); e.Dest=r.Pos(); e.Count=0;
                    e.Height=mode==Mode.Versus && e.Kind==Fx.Hit?r.Fixed():0;
                    if(e.Kind!=Fx.Shot) continue;
                    e.Height=r.U16()/32f;
                    e.Count=r.Byte();
                    if((uint)e.Amount>=Data.Weapons.Length || e.Count>8 || e.Count+1!=Data.Weapons[e.Amount].Pellets) return;
                    e.ShotStep=e.Flags>>1; e.Flags&=1;
                    if(e.ShotStep>=(Data.Patterns[e.Amount].Kicks?.Length??0)) return;
                    if(e.Count>0 && e.Extra==null) e.Extra=new Pellet[8];
                    for(int j=0;j<e.Count;++j)
                        e.Extra[j]=new Pellet { At=r.Pos(), Height=r.U16()/32f, Solid=r.Byte()!=0 };
                }
                if (!r.Done) return;
                for (int i = 0; i < count; i++)
                {
                    var e = effects[i];
                    if (e.Id <= lastEffect || e.Slot >= State.Players.Length || e.Kind > Fx.Split) continue;
                    lastEffect = e.Id;
                    Effect?.Invoke(e);
                }
            }
        }
        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            if (attached)
            {
                output.Begin(Packet.Bye); output.Token(token);
                for (int i = 0; i < 3; ++i) Flush();
            }
            socket.Dispose();
            channel?.Dispose();
        }
    }
}
