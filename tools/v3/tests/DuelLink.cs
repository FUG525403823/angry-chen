using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Threading;

// Loopback-only impairment for both the Session fixture and actual Windows
// players. Use one endpoint per seat so a port change exercises Resume.
namespace Ac.Tests
{
    internal sealed class DuelLink : IDisposable
    {
        struct Item
        {
            public double Due;
            public byte[] Data;
            public int Port, Serial;
        }
        readonly UdpClient relay;
        readonly IPEndPoint server;
        readonly Random rng;
        readonly List<Item> queue=new List<Item>();
        readonly int[] last=new int[2];
        int client;
        public int Drops,Packets,Reordered,Peak;
        public IPEndPoint Local {get{return (IPEndPoint)relay.Client.LocalEndPoint;}}
        public DuelLink(IPEndPoint target,int seat)
        {
            if(!IPAddress.IsLoopback(target.Address)) throw new ArgumentException("Expected a local test server");
            server=target;
            relay=new UdpClient(new IPEndPoint(IPAddress.Loopback,0));
            rng=new Random(317+seat*83);
        }
        // A negative port learns the local player endpoint. Zero flushes
        // the Session's final leave message before closing the old socket.
        public void Pump(int port,bool cut)
        {
            if(port>=0) client=port;
            double now=(double)Stopwatch.GetTimestamp()/Stopwatch.Frequency;
            while(relay.Available>0) {
                IPEndPoint address=null;
                var bytes=relay.Receive(ref address);
                if(cut || !IPAddress.IsLoopback(address.Address)) continue;
                bool outgoing=address.Port!=server.Port;
                if(port==0) {
                    if(outgoing) relay.Send(bytes,bytes.Length,server);
                    continue;
                }
                if(outgoing && port<0) client=address.Port;
                Peak=Math.Max(Peak,bytes.Length+40);
                if(Peak>1200) throw new InvalidOperationException("Oversize UDP datagram");
                ++Packets;
                if(rng.Next(100)<10) {++Drops;continue;}
                queue.Add(new Item{Due=now+.018+rng.NextDouble()*.053,Data=bytes,
                                   Port=outgoing?server.Port:client,Serial=Packets});
            }
            for(int j=queue.Count-1;j>=0;--j) {
                var msg=queue[j];
                if(msg.Due>now) continue;
                queue.RemoveAt(j);
                if(cut || client==0 || (msg.Port!=server.Port && msg.Port!=client)) continue;
                int side=msg.Port==server.Port?0:1;
                if(msg.Serial<last[side]) ++Reordered;
                last[side]=msg.Serial;
                relay.Send(msg.Data,msg.Data.Length,new IPEndPoint(IPAddress.Loopback,msg.Port));
            }
        }
        public void Dispose() {relay.Close();}
    }

    // Uses only framework APIs and C# 5 syntax for Windows PowerShell Add-Type.
    public sealed class DuelLinks : IDisposable
    {
        readonly DuelLink[] links;
        readonly Thread worker;
        volatile bool stop;
        int closed;
        Exception failure;
        public DuelLinks(int port,int seats)
        {
            var endpoint=new IPEndPoint(IPAddress.Loopback,port);
            links=new DuelLink[seats];
            try {
                for(int i=0;i<links.Length;i++) links[i]=new DuelLink(endpoint,i);
                worker=new Thread(Run){IsBackground=true};
                worker.Start();
            } catch {
                foreach(var link in links) if(link!=null) link.Dispose();
                throw;
            }
        }
        void Run()
        {
            try {
                while(!stop) {
                    foreach(var link in links) {
                        try {link.Pump(-1,false);}
                        catch(SocketException e) {
                            // Windows reports ICMP port unreachable if a queued
                            // snapshot reaches a just-closed or replaced player.
                            if(e.SocketErrorCode!=SocketError.ConnectionReset &&
                               e.SocketErrorCode!=SocketError.ConnectionRefused) throw;
                            ++closed;
                        }
                    }
                    Thread.Sleep(1);
                }
            } catch(Exception e) {failure=e;}
        }
        public int Port(int seat) {return links[seat].Local.Port;}
        public void Check()
        {
            if(!worker.IsAlive) throw new InvalidOperationException("Loopback links stopped. "+failure,failure);
        }
        public string Report()
        {
            stop=true;
            worker.Join();
            if(failure!=null) throw new InvalidOperationException("Network fixture",failure);
            int packets=0,lost=0,reordered=0,peak=0;
            foreach(var link in links) {
                if(link.Drops==0 || link.Reordered==0) throw new InvalidOperationException("Insufficient traffic");
                packets+=link.Packets;lost+=link.Drops;reordered+=link.Reordered;peak=Math.Max(peak,link.Peak);
            }
            return "links packets="+packets+" dropped="+lost+" reordered="+reordered+" peakWithEnvelope="+peak+" closedPorts="+closed;
        }
        public void Dispose()
        {
            stop=true;
            worker.Join();
            foreach(var link in links) link.Dispose();
        }
    }
}
