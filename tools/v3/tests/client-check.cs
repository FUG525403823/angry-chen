using System;
using Ac.Remix;

internal static class Check
{
    static void Assert(bool ok, string message) { if (!ok) throw new Exception(message); }
    static void CheckStem(float[] audio,int frames,string label)
    {
        Assert(audio.Length==frames*2,"stereo length "+label);
        double energy=0,peak=0,stereo=0;
        for(int j=0;j<audio.Length;++j) {
            double x=audio[j];
            energy+=x*x;peak=Math.Max(peak,Math.Abs(x));
            if((j&1)!=0) stereo+=Math.Abs(x-audio[j-1]);
        }
        double rms=Math.Sqrt(energy/audio.Length);
        double seam=Math.Max(Math.Abs(audio[0]-audio[audio.Length-2]),Math.Abs(audio[1]-audio[audio.Length-1]));
        Console.WriteLine("{0} RMS {1:F4} peak {2:F4} seam {3:F4}",label,rms,peak,seam);
        Assert(rms>.01 && rms<.23 && peak<.76 && stereo/frames>.0005 && seam<.032,"invalid stem "+label);
    }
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
        for(int i=0;i<Data.Maps.Length;i++) {
            var score=new Score(i);
            Assert(score.Frames>Score.Rate*24 && score.Frames<Score.Rate*45,"loop length");
            CheckStem(score.Theme,score.Frames,"theme "+i);
            CheckStem(score.Pulse,score.Frames,"pulse "+i);
        }
        Console.WriteLine("REMIX CLIENT PASS • protocol, independent press resend, ack and resume");
    }
}
