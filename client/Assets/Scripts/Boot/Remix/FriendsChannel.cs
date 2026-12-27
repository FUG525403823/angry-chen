using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;

namespace Ac.Remix
{
    // Only the private distribution contains this file. A room code has
    // meaning inside a server, it is never used as an admission credential.
    internal sealed class FriendsInvite
    {
        public readonly IPEndPoint Target;
        readonly byte[] key;
        FriendsInvite(IPAddress ip,int port,byte[] secret)
        {
            Target=new IPEndPoint(ip,port);
            key=secret;
        }
        public static FriendsInvite Read(string file)
        {
            if(!File.Exists(file)) return null;
            if(new FileInfo(file).Length>256) throw new InvalidDataException();
            var rows=File.ReadAllLines(file);
            if(rows.Length!=2) throw new InvalidDataException();
            var pair=rows[0].Split(':');
            if(pair.Length!=2 || !IPAddress.TryParse(pair[0],out var ip) ||
                ip.AddressFamily!=AddressFamily.InterNetwork || !int.TryParse(pair[1],out int port) ||
                port<1 || port>65535) throw new InvalidDataException();
            byte[] secret=Convert.FromBase64String(rows[1]);
            if(secret.Length!=32) throw new InvalidDataException();
            return new FriendsInvite(ip,port,secret);
        }
        internal byte[] Mac(byte[] data,int count)
        {
            using(var h=new HMACSHA256(key)) return h.ComputeHash(data,0,count);
        }
    }

    // Each new UDP socket has an independent challenge and separate send /
    // receive keys. No plaintext fallback on timeout or a failed frame.
    internal sealed class FriendsChannel : IDisposable
    {
        const int Header=24, Tag=16;
        readonly FriendsInvite invite;
        readonly byte[] id=new byte[16], hello=new byte[52], block=new byte[1200];
        readonly byte[] wire=new byte[Header+1200+Tag+1];
        Cipher up,down;
        ulong sent,highest,window;
        public bool Ready => down!=null;
        public FriendsChannel(FriendsInvite invite)
        {
            this.invite=invite;
            using(var random=RandomNumberGenerator.Create()) random.GetBytes(id);
            Encoding.ASCII.GetBytes("ACF1").CopyTo(hello,0);
            id.CopyTo(hello,4);
            invite.Mac(hello,20).CopyTo(hello,20);
        }
        static bool Match(byte[] data,int at,byte[] expected)
        {
            int diff=0;
            for(int i=0;i<expected.Length;i++) diff|=data[at+i]^expected[i];
            return diff==0;
        }
        void AcceptReply(int n)
        {
            if(n!=68 || !Match(wire,0,Encoding.ASCII.GetBytes("ACR1")) ||
                !Match(wire,4,id) || !Match(wire,36,invite.Mac(wire,36))) return;
            Encoding.ASCII.GetBytes("ACUP").CopyTo(wire,0);
            up=new Cipher(invite.Mac(wire,36),id);
            Encoding.ASCII.GetBytes("ACDN").CopyTo(wire,0);
            down=new Cipher(invite.Mac(wire,36),id);
        }
        public int Send(Socket socket,byte[] data,int length)
        {
            if(!Ready) return socket.Send(hello);
            if(length<16 || length>1200 || sent==ulong.MaxValue) throw new InvalidDataException();
            id.CopyTo(wire,0);
            ulong seq=++sent;
            for(int i=23;i>=16;--i){wire[i]=(byte)seq;seq>>=8;}
            if(!up.Transform(true,data,block,wire,length)) throw new CryptographicException();
            Buffer.BlockCopy(block,0,wire,Header,length);
            return socket.Send(wire,Header+length+Tag,SocketFlags.None);
        }
        public int Receive(Socket socket,byte[] output,out int size)
        {
            size=socket.Receive(wire);
            if(!Ready){AcceptReply(size);return 0;}
            int length=size-Header-Tag;
            if(length<16 || length>1200 || !Match(wire,0,id)) return 0;
            ulong seq=0;
            for(int i=16;i<24;i++) seq=(seq<<8)|wire[i];
            if(seq==0 || (seq<=highest && (highest-seq>=64 ||
                (window&(1UL<<(int)(highest-seq)))!=0))) return 0;
            Buffer.BlockCopy(wire,Header,block,0,length);
            if(!down.Transform(false,block,output,wire,length)) return 0;
            if(seq>highest) {
                window=seq-highest>=64 ? 0 : window<<(int)(seq-highest);
                highest=seq;
            }
            window|=1UL<<(int)(highest-seq);
            return length;
        }
        public void Dispose() { up?.Dispose(); down?.Dispose(); }

        // Windows Mono has no managed AesGcm provider. Use the Windows CNG
        // provider directly. Pin only the fixed 44-byte nonce, AAD and tag area.
        sealed class Cipher : IDisposable
        {
            [StructLayout(LayoutKind.Sequential)]
            struct AuthInfo
            {
                public int Size,Version;
                public IntPtr Nonce;
                public int NonceLength;
                public IntPtr Aad;
                public int AadLength;
                public IntPtr TagPtr;
                public int TagLength;
                public IntPtr Context;
                public int ContextLength,ProcessedAad;
                public ulong ProcessedData;
                public int Flags;
            }
            const string Native="bcrypt.dll";
            [DllImport(Native,CharSet=CharSet.Unicode,ExactSpelling=true)]
            static extern int BCryptOpenAlgorithmProvider(out IntPtr alg,string name,string provider,int flags);
            [DllImport(Native,CharSet=CharSet.Unicode,ExactSpelling=true)]
            static extern int BCryptSetProperty(IntPtr obj,string name,byte[] data,int size,int flags);
            [DllImport(Native)] static extern int BCryptGenerateSymmetricKey(IntPtr alg,out IntPtr key,
                IntPtr buffer,int bytes,byte[] secret,int size,int flags);
            [DllImport(Native)] static extern int BCryptEncrypt(IntPtr key,byte[] input,int size,
                ref AuthInfo info,IntPtr iv,int ivSize,[Out] byte[] output,int limit,out int count,int flags);
            [DllImport(Native)] static extern int BCryptDecrypt(IntPtr key,byte[] input,int size,
                ref AuthInfo info,IntPtr iv,int ivSize,[Out] byte[] output,int limit,out int count,int flags);
            [DllImport(Native)] static extern int BCryptDestroyKey(IntPtr key);
            [DllImport(Native)] static extern int BCryptCloseAlgorithmProvider(IntPtr alg,int flags);
            readonly byte[] area=new byte[44];
            static readonly int Size=Marshal.SizeOf(typeof(AuthInfo));
            IntPtr alg,key;
            GCHandle pin;
            public Cipher(byte[] secret,byte[] client)
            {
                try {
                    var mode=Encoding.Unicode.GetBytes("ChainingModeGCM\0");
                    if(BCryptOpenAlgorithmProvider(out alg,"AES",null,0)!=0 ||
                       BCryptSetProperty(alg,"ChainingMode",mode,mode.Length,0)!=0 ||
                       BCryptGenerateSymmetricKey(alg,out key,IntPtr.Zero,0,secret,secret.Length,0)!=0)
                        throw new CryptographicException();
                    client.CopyTo(area,12);
                    pin=GCHandle.Alloc(area,GCHandleType.Pinned);
                } catch { Dispose(); throw; }
                finally { Array.Clear(secret,0,secret.Length); }
            }
            public bool Transform(bool encrypt,byte[] input,byte[] output,byte[] frame,int bytes)
            {
                Buffer.BlockCopy(frame,16,area,4,8);
                if(!encrypt) Buffer.BlockCopy(frame,Header+bytes,area,28,Tag);
                IntPtr p=pin.AddrOfPinnedObject();
                var info=new AuthInfo {Size=Size,Version=1,Nonce=p,NonceLength=12,
                    Aad=p+12,AadLength=16,TagPtr=p+28,TagLength=Tag};
                int count;
                int status=encrypt
                    ? BCryptEncrypt(key,input,bytes,ref info,IntPtr.Zero,0,output,bytes,out count,0)
                    : BCryptDecrypt(key,input,bytes,ref info,IntPtr.Zero,0,output,bytes,out count,0);
                if(status!=0 || count!=bytes) return false;
                if(encrypt) Buffer.BlockCopy(area,28,frame,Header+bytes,Tag);
                return true;
            }
            public void Dispose()
            {
                if(pin.IsAllocated) pin.Free();
                if(key!=IntPtr.Zero) {BCryptDestroyKey(key);key=IntPtr.Zero;}
                if(alg!=IntPtr.Zero) {BCryptCloseAlgorithmProvider(alg,0);alg=IntPtr.Zero;}
            }
        }
    }
}
