using System;
using Ac.Remix;

internal static class Check
{
    static void Assert(bool ok, string message) { if (!ok) throw new Exception(message); }
    static void Main()
    {
        var stream = new InputStream();
        var writer = new Output();
        var press = new Sample { Yaw = 15, Pitch = 5, Seen = 1, Phase = 12, Z = 1 };
        var move = new Sample { Yaw = 30, Pitch = -12.5f, Seen = 1, Phase = 12, X = -1, Z = 1, Held = Held.Sprint };
        Assert(stream.Press(Op.Fire, press), "first press");
        stream.Write(writer, 9, move);
        Assert(BitConverter.ToUInt32(writer.Bytes, 4) == Data.Content, "revision");
        var tail = BitConverter.ToString(writer.Bytes, 8, writer.Length - 8).Replace("-", "");
        Assert(tail == "090000000000000001000000010000000C000000B80B1EFBFF01010101000000010000000C0000000100DC05F4010001", tail);
        stream.Write(writer, 9, move);
        Assert(stream.Pending == 1 && stream.Frame == 2, "resend");
        stream.Acknowledge(2);
        Assert(stream.Pending == 1, "skip future ack");
        for (int i = 1; i < 32; ++i) Assert(stream.Press(Op.Dash, press), "queue");
        Assert(!stream.Press(Op.Rage, press), "bounded");
        stream.Write(writer, 9, move);
        Assert(writer.Length == 276, "burst size");
        stream.Acknowledge(12);
        stream.Acknowledge(1);
        Assert(stream.Pending == 20, "stale ack");
        stream.Reset(55, 52);
        Assert(stream.Frame == 55 && stream.Pending == 0, "resume");
        Console.WriteLine("REMIX CLIENT PASS • protocol, independent press resend, ack and resume");
    }
}
