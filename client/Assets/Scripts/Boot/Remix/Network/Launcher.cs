using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using UnityEngine;

namespace Ac.Remix
{
    internal sealed class Launcher : IDisposable
    {
        Process local;
        Task<string> greeting;
        Task<IPAddress[]> lookup;
        int port;
        double deadline;
        public bool Solo => local != null;
        public void Start(string address, bool solo, double now)
        {
            deadline = now + 15;
            if (!solo)
            {
                var parts = address.Trim().Split(':');
                if (parts.Length != 2 || string.IsNullOrWhiteSpace(parts[0]) ||
                    !int.TryParse(parts[1],out port) || port <= 0 || port > 65535)
                    throw new ArgumentException("请填写服务器地址和端口，例如 127.0.0.1:8788");
                lookup = Dns.GetHostAddressesAsync(parts[0]);
                return;
            }
            string root = Directory.GetParent(Application.dataPath).FullName;
            string file = Path.Combine(root,"ac_server.exe");
            if (Application.isEditor)
            {
                string path = Environment.GetEnvironmentVariable("AC_REMIX_SERVER");
                file = string.IsNullOrEmpty(path)
                    ? Path.GetFullPath(Path.Combine(root,"../build/v3/server/Release/ac_server.exe")) : path;
            }
            if (!File.Exists(file)) throw new FileNotFoundException("缺少单人服务端 ac_server.exe，请重新安装游戏");
            var start = new ProcessStartInfo(file,"--v3 --solo")
            {
                WorkingDirectory=Path.GetDirectoryName(file), CreateNoWindow=true,
                UseShellExecute=false, RedirectStandardOutput=true
            };
            local = Process.Start(start);
            greeting = local.StandardOutput.ReadLineAsync();
        }
        public IPEndPoint Poll(double now)
        {
            if (now > deadline) throw new TimeoutException("连接准备超时，请检查服务端");
            if (local != null)
            {
                if (local.HasExited) throw new IOException("本机服务端启动失败");
                if (!greeting.IsCompleted) return null;
                string[] parts = (greeting.Result ?? "").Split(' ');
                if (parts.Length != 3 || parts[0]!="AC4" || !int.TryParse(parts[1],out port) ||
                    parts[2] != Data.Content.ToString("x8"))
                    throw new IOException("单人服务端与客户端版本不一致");
                return new IPEndPoint(IPAddress.Loopback,port);
            }
            if (!lookup.IsCompleted) return null;
            if (!lookup.IsFaulted)
                foreach (var ip in lookup.Result)
                    if (ip.AddressFamily == AddressFamily.InterNetwork) return new IPEndPoint(ip,port);
            throw new IOException("解析不到服务器 IPv4 地址");
        }
        public void Dispose()
        {
            if (local == null) return;
            try { if (!local.WaitForExit(350)) { local.Kill(); local.WaitForExit(1000); } }
            catch (InvalidOperationException) { }
            finally { local.Dispose(); local=null; }
        }
    }
}
