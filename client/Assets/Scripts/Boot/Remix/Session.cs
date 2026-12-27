using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Ac.Remix
{
    internal sealed class Session : IDisposable
    {
        readonly Socket socket;
        readonly Output output = new Output();
        readonly Reader reader = new Reader();
        readonly Effect[] effects = new Effect[46];
        readonly string name;
        readonly Mode mode;
        readonly int map, difficulty, request;
        readonly ulong nonce;
        readonly InputStream input = new InputStream();
        ulong token;
        double nextHello, nextSend, started, lastState;
        bool attached, received, disposed;
        uint lastEffect;
        State pending = new State();
        Herd otherHerd = new Herd();
        public State State { get; private set; } = new State();
        public Herd Herd { get; private set; } = new Herd();
        public Player Me => State.Players[Slot];
        public int Slot { get; private set; }
        public int Code { get; private set; }
        public uint Frame => input.Frame;
        public bool Connected => received;
        public bool Resuming { get; private set; }
        public string Error { get; private set; }
        public Action<Effect> Effect { get; set; }
        public Action<State> Snapshot { get; set; }
        public double StateAge(double now) => Math.Max(0, now - lastState);

        public Session(IPEndPoint target, string nickname, int code, Mode mode, int map, int difficulty, double now)
        {
            this.mode = mode; this.map = map; this.difficulty = difficulty; request = code;
            name = nickname.Trim().Replace("<", "").Replace(">", "");
            if (string.IsNullOrEmpty(name)) name = "陈sir";
            while (Encoding.UTF8.GetByteCount(name) > 24) name = name.Substring(0, name.Length - 1);
            nonce = BitConverter.ToUInt64(Guid.NewGuid().ToByteArray(), 0) | 1;
            socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            try { socket.Connect(target); socket.Blocking = false; }
            catch { socket.Dispose(); throw; }
            started = lastState = now;
        }
        public bool Press(Op kind, Sample pose, int value = 0)
        {
            if (!received || Resuming || disposed) return false;
            pose.Phase = State.Epoch;
            if (pose.Seen == 0) pose.Seen = Seen;
            nextSend = 0;
            return input.Press(kind, pose, value);
        }
        public uint Seen => Herd.Tick != 0 && State.Phase == Phase.Fight ? Herd.Tick : State.Tick;
        public void Send(double now, Sample pose)
        {
            if (disposed || Error != null) return;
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
            pose.Seen = Seen; pose.Phase = State.Epoch;
            input.Write(output, token, pose);
            Flush();
        }
        void Flush()
        {
            try { socket.Send(output.Bytes, output.Length, SocketFlags.None); }
            catch (SocketException) { /* UDP connection reset and would-block are retried by Poll. */ }
        }
        public void Poll(double now)
        {
            if (disposed || Error != null) return;
            for (int i = 0; i < 128; ++i)
            {
                try
                {
                    if (!socket.Poll(0, SelectMode.SelectRead)) break;
                    int n = socket.Receive(reader.Bytes);
                    Consume(reader, n, now);
                }
                catch (SocketException) { break; }
                catch (InvalidDataException) { /* Discard the entire datagram, retain the previous full state. */ }
            }
            if (attached && now - lastState > 1.25) Resuming = true;
            if (!attached && now - started > 9) Error = "连接超时，请检查服务器地址和 UDP 端口";
            if (attached && now - lastState > 30) Error = "已超过 30 秒重连保留时间";
        }
        void Consume(Reader r, int n, double now)
        {
            var kind = r.Begin(n);
            if (kind == 0) return;
            ulong key = r.Token();
            if (kind == Packet.Reject && key == nonce && (!attached || Resuming))
            {
                int code = r.Byte();
                string[] reasons = { "无法连接", "版本不同，请更新客户端和随包服务端", "昵称或配置无效",
                    "房间不存在，请检查房码与地址", "这桌已经开战", "房间已满", "重连保留时间已过", "服务器房间已满" };
                Error = reasons[code < reasons.Length ? code : 0];
                return;
            }
            if (kind == Packet.Welcome && key == nonce && (!attached || Resuming))
            {
                ulong next = r.Token();
                int code = r.U16(), slot = r.Byte();
                uint ack = r.U32(), frame = r.U32();
                if (!r.Done || slot > 3 || next == 0 || code < 1000 || code > 9999 || (attached && next != token)) return;
                token = next; Slot = slot; Code = code;
                if (!attached) input.Reset(frame, ack);
                else input.Acknowledge(ack);
                attached = true;
                return;
            }
            if (!attached || key != token) return;
            uint tick = r.U32(), epoch = r.U32(), instance = r.U32();
            if (kind == Packet.State)
            {
                if ((received && tick <= State.Tick) || epoch < State.Epoch || instance < State.Instance) return;
                if (!pending.Read(r, tick, epoch, instance) || !pending.Players[Slot].Present) return;
                if (State.Instance != instance || epoch != State.Epoch) { Herd.Count = 0; Herd.Tick = 0; }
                var temp = State; State = pending; pending = temp;
                lastState = now; received = true; Resuming = false;
                input.Acknowledge(State.Ack);
                Snapshot?.Invoke(State);
                return;
            }
            if (!received || epoch != State.Epoch || instance != State.Instance || State.Phase != Phase.Fight) return;
            if (kind == Packet.Herd && tick > Herd.Tick && otherHerd.Read(r, tick))
            {
                var temp = Herd; Herd = otherHerd; otherHerd = temp;
            }
            if (kind == Packet.Effects)
            {
                int count = r.Byte();
                if (count > effects.Length) return;
                for (int i = 0; i < count; i++)
                    effects[i] = new Effect { Id = r.U32(), Kind = (Fx)r.Byte(), Slot = r.Byte(), Amount = (int)r.U32(),
                        Flags = r.Byte(), At = r.Pos(), Dest = r.Pos() };
                if (!r.Done) return;
                for (int i = 0; i < count; i++)
                {
                    var e = effects[i];
                    if (e.Id <= lastEffect || e.Slot >= 4 || e.Kind > Fx.Pulse) continue;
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
        }
    }
}
