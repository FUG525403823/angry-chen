using System;
using System.Text;

namespace Ac.Remix
{
    internal enum Packet : byte { Hello = 1, Welcome, Input, State, Reject, Resume, Herd, Bye, Effects, Roster, Versus }
    internal enum Op : byte { Fire = 1, Reload, Dash, Rage, Switch, Tool, Ping, Ready, Loaded, Pick,
                              Vote, Again, Extract, Leave, Loadout, Pause, Configure, Parry, Kit, Gadget, Jump, Side, Hero, Style, PickCourt }
    internal static class RoomSelection
    {
        public static int Pack(Mode mode, int map, int difficulty,int boss=0)
        {
            // Story maps are fixed or decided by a later team vote.
            int high=mode==Mode.Challenge?(boss+1)<<8:0;
            return high | ((int)mode << 5) | ((mode <= Mode.Tour ? 0 : map) << 2) | difficulty;
        }
    }
    [Flags] internal enum Held { Sprint = 1, Aim = 2, Automatic = 4, Use = 8, Crouch = 16 }
    internal struct Sample
    {
        public uint Seen, Phase;
        public float Yaw, Pitch;
        public int X, Z;
        public Held Held;
    }
    internal sealed class Output
    {
        public readonly byte[] Bytes = new byte[1200];
        public int Length { get; private set; }
        public void Begin(Packet packet)
        {
            Length = 0;
            U16(0x4341); Byte(Data.Protocol); Byte((int)packet); U32(Data.Content);
        }
        public void Byte(int x) { Bytes[Length++] = unchecked((byte)x); }
        public void U16(int x) { Byte(x); Byte(x >> 8); }
        public void U32(uint x) { U16((int)x); U16((int)(x >> 16)); }
        public void Token(ulong token) { U32((uint)token); U32((uint)(token >> 32)); }
        public void Text(string text)
        {
            var data = Encoding.UTF8.GetBytes(text);
            Byte(data.Length);
            Array.Copy(data, 0, Bytes, Length, data.Length);
            Length += data.Length;
        }
        public void Pose(Sample s)
        {
            U16((int)Math.Round(s.Yaw * 100)); U16((int)Math.Round(s.Pitch * 100));
            Byte(s.X); Byte(s.Z);
        }
    }

    // Capture every discrete press with its original pose. Movement can be replaced at
    // render frequency. Unacknowledged edges are resent in order on the next datagram.
    internal sealed class InputStream
    {
        struct Edge { public Op Kind; public int Value; public Sample Sample; }
        readonly Edge[] pending = new Edge[32];
        uint ack, next;
        public uint Frame { get; private set; }
        public int Pending => (int)(next - ack);
        public int SelectedGun(int current,uint epoch)
        {
            for(uint i=next;i>ack;--i) {
                var e=pending[i%pending.Length];
                if(e.Sample.Phase==epoch && e.Kind==Op.Switch) return e.Value;
            }
            return current;
        }
        public void Reset(uint frame, uint confirmed) { Frame = frame; next = ack = confirmed; }
        public bool Press(Op kind, Sample sample, int value = 0)
        {
            if (Pending >= pending.Length) return false;
            pending[++next % pending.Length] = new Edge { Kind = kind, Value = value, Sample = sample };
            return true;
        }
        public void Acknowledge(uint seq)
        {
            if (seq > ack && seq <= next) ack = seq;
        }
        public void Write(Output w, ulong token, Sample sample)
        {
            w.Begin(Packet.Input); w.Token(token);
            w.U32(++Frame); w.U32(sample.Seen); w.U32(sample.Phase);
            w.Pose(sample); w.Byte((int)sample.Held);
            int count = Math.Min(12, Pending);
            w.Byte(count);
            for (uint i = 1; i <= count; ++i)
            {
                var edge = pending[(ack + i) % pending.Length];
                w.U32(ack + i); w.U32(edge.Sample.Seen); w.U32(edge.Sample.Phase);
                w.Byte((int)edge.Kind);
                if(edge.Kind==Op.Kit || edge.Kind==Op.Configure) w.U16(edge.Value); else w.Byte(edge.Value);
                w.Pose(edge.Sample);
            }
        }
    }
}
