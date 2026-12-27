using System;
using System.IO;
using System.Net;
using System.Net.Security;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Security.Authentication;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Ac.Remix
{
    // The single client ships only a public endpoint and a certificate pin.
    // Each connection, including a reconnect, receives independent traffic keys.
    internal sealed class OnlineServer
    {
        public readonly IPEndPoint Target;
        readonly byte[] fingerprint;
        OnlineServer(IPAddress ip,int port,byte[] fingerprint)
        {
            Target=new IPEndPoint(ip,port);
            this.fingerprint=fingerprint;
        }
        public static OnlineServer Read(string file)
        {
            if(!File.Exists(file) || new FileInfo(file).Length>256) throw new InvalidDataException();
            var rows=File.ReadAllLines(file);
            if(rows.Length!=2) throw new InvalidDataException();
            var pair=rows[0].Split(':');
            if(pair.Length!=2 || !IPAddress.TryParse(pair[0],out var ip) ||
                ip.AddressFamily!=AddressFamily.InterNetwork || !int.TryParse(pair[1],out int port) ||
                port<1 || port>65535) throw new InvalidDataException();
            var pin=Convert.FromBase64String(rows[1]);
            if(pin.Length!=32) throw new InvalidDataException();
            return new OnlineServer(ip,port,pin);
        }
        bool Pinned(object sender,X509Certificate certificate,X509Chain chain,SslPolicyErrors errors)
        {
            if(certificate==null || (errors & (SslPolicyErrors.RemoteCertificateNotAvailable |
                SslPolicyErrors.RemoteCertificateNameMismatch))!=0) return false;
            // Pin the exact self-signed certificate. Never trust a machine-wide
            // root as a substitute, and don't change the global TLS validator.
            using(var cert=new X509Certificate2(certificate))
            using(var sha=SHA256.Create()) {
                var now=DateTime.UtcNow;
                if(now<cert.NotBefore.ToUniversalTime() || now>cert.NotAfter.ToUniversalTime()) return false;
                var digest=sha.ComputeHash(cert.RawData);
                int diff=0;
                for(int i=0;i<digest.Length;i++) diff|=digest[i]^fingerprint[i];
                return diff==0;
            }
        }
        internal byte[] Request(TcpClient client)
        {
            client.ReceiveTimeout=client.SendTimeout=3600;
            if(!client.ConnectAsync(Target.Address,Target.Port).Wait(3600)) throw new TimeoutException();
            using(var stream=new SslStream(client.GetStream(),false,Pinned)) {
                stream.ReadTimeout=stream.WriteTimeout=3600;
                stream.AuthenticateAsClient("play.angry-chen.invalid",null,SslProtocols.Tls12,false);
                var ticket=new byte[84];
                for(int at=0;at<ticket.Length;) {
                    int n=stream.Read(ticket,at,ticket.Length-at);
                    if(n==0) throw new EndOfStreamException();
                    at+=n;
                }
                if(Encoding.ASCII.GetString(ticket,0,4)!="ACG1") throw new InvalidDataException();
                return ticket;
            }
        }
    }

    internal sealed class OnlineChannel : IDisposable
    {
        const int Header=24, Tag=16;
        readonly byte[] id=new byte[16], block=new byte[1200];
        readonly byte[] wire=new byte[Header+1200+Tag+1];
        readonly TcpClient client=new TcpClient(AddressFamily.InterNetwork);
        readonly Task<byte[]> exchange;
        Cipher up,down;
        ulong sent,highest,window;
        public bool Ready => down!=null;
        public OnlineChannel(OnlineServer server)
        {
            // Never block Unity's main thread while connecting or checking TLS.
            exchange=Task.Run(() => {
                try { return server.Request(client); }
                catch(Exception e) when(e is IOException || e is SocketException || e is AuthenticationException ||
                    e is TimeoutException || e is AggregateException || e is ObjectDisposedException ||
                    e is CryptographicException || e is InvalidDataException) { return null; }
                finally { client.Close(); }
            });
        }
        public bool Poll()
        {
            if(Ready) return true;
            if(!exchange.IsCompleted) return false;
            if(exchange.IsFaulted || exchange.Result==null) throw new IOException("联机服务连接失败，请检查网络和系统时间");
            var ticket=exchange.Result;
            try {
                Buffer.BlockCopy(ticket,4,id,0,16);
                var key=new byte[32];
                Buffer.BlockCopy(ticket,20,key,0,32);
                up=new Cipher(key,id);
                Buffer.BlockCopy(ticket,52,key,0,32);
                down=new Cipher(key,id);
            } finally { Array.Clear(ticket,0,ticket.Length); }
            return true;
        }
        static bool Match(byte[] data,int at,byte[] expected)
        {
            int diff=0;
            for(int i=0;i<expected.Length;i++) diff|=data[at+i]^expected[i];
            return diff==0;
        }
        public int Send(Socket socket,byte[] data,int length)
        {
            if(!Ready) return 0;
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
            if(!Ready) return 0;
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
        public void Dispose()
        {
            client.Close();
            up?.Dispose();
            down?.Dispose();
            exchange.ContinueWith(t=>{
                if(t.Status==TaskStatus.RanToCompletion && t.Result!=null)
                    Array.Clear(t.Result,0,t.Result.Length);
            },TaskScheduler.Default);
        }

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
