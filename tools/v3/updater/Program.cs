using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Ac.Remix;

namespace Ac.Distribution
{
    internal static class Program
    {
        static long Download(string url, Stream output, long limit, Action<long> changed)
        {
            var request=WebRequest.CreateHttp(url);
            request.UserAgent="AngryChen/"+Edition.Version;
            request.Timeout=15000; request.ReadWriteTimeout=20000;
            request.MaximumAutomaticRedirections=5;
            request.CachePolicy=new System.Net.Cache.RequestCachePolicy(System.Net.Cache.RequestCacheLevel.NoCacheNoStore);
            using(var response=(HttpWebResponse)request.GetResponse()) {
                if(response.StatusCode!=HttpStatusCode.OK || response.ResponseUri.Scheme!="https" ||
                   response.ContentLength>limit) throw new InvalidDataException("download size");
                using(var stream=response.GetResponseStream()) {
                    byte[] chunk=new byte[65536];
                    int n;
                    long total=0;
                    while((n=stream.Read(chunk,0,chunk.Length))!=0) {
                        total+=n;
                        if(total>limit) throw new InvalidDataException("download too large");
                        output.Write(chunk,0,n);
                        changed?.Invoke(total);
                    }
                    return total;
                }
            }
        }
        static Release Latest()
        {
            using(var buffer=new MemoryStream()) {
                Download(Edition.Repository+"/releases/latest/download/"+Edition.Manifest,buffer,Release.MaximumManifest,null);
                return Release.Read(buffer.ToArray(),Release.PublicKey());
            }
        }
        static void Reply(string message) { Console.WriteLine(message); Console.Out.Flush(); }
        static Process Start(string folder,string args)
        {
            var game=Path.Combine(folder,Release.Game);
            return Process.Start(new ProcessStartInfo(Path.Combine(game,Release.Exe),args) {
                WorkingDirectory=game,UseShellExecute=false
            });
        }
        internal static bool Launch(string folder,string work,string expected,
                                    Func<string,string,Process> start=null)
        {
            string token=Path.GetFileName(work).Substring(".ac-update-".Length);
            var ack=Path.Combine(work,"booted");
            bool ready=false;
            using(var child=(start??Start)(folder,"-acUpdated "+token)) {
                try {
                    for(int i=0;i<900;++i) {
                        if(child.WaitForExit(100)) return false;
                        if(!File.Exists(ack)) continue;
                        ready=File.ReadAllText(ack)==expected && !child.WaitForExit(1500);
                        return ready;
                    }
                    return false;
                } finally {
                    // A wrong version, timed out boot or unreadable receipt must
                    // release its live files before we can restore the backup.
                    if(!ready && !child.HasExited) {
                        child.CloseMainWindow();
                        if(!child.WaitForExit(5000)) {child.Kill();child.WaitForExit();}
                    }
                }
            }
        }
        static int Install(int pid,string identity)
        {
            using(var game=Process.GetProcessById(pid)) {
                string work=Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
                string root=Path.GetDirectoryName(work);
                string current=Path.Combine(root,Release.Game,Release.Exe);
                string name=Path.GetFileName(work);
                if(!name.StartsWith(".ac-update-",StringComparison.Ordinal) ||
                   !Guid.TryParseExact(name.Substring(".ac-update-".Length),"N",out _) ||
                   !string.Equals(game.MainModule.FileName,current,StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException("installation root");
                var path=Path.Combine(work,Edition.Installer);
                bool committed=false, closed=false;
                Installer installer=null;
                // A closed pipe cancels work before any changes to the live game.
                Task<string> decision=Task.Run(()=>Console.ReadLine());
                try {
                    var release=Latest();
                    if(!release.IsNewer || release.Identity!=identity)
                        throw new InvalidDataException("release changed");
                    installer=new Installer(root,work,release);
                    long previous=0;
                    using(var file=new FileStream(path,FileMode.CreateNew,FileAccess.Write,FileShare.None)) {
                        Download(release.Asset,file,release.Size,count=>{
                            if(game.HasExited || decision.IsCompleted) throw new OperationCanceledException();
                            if(count-previous>=262144 || count==release.Size) {
                                Reply("PROGRESS "+count.ToString(CultureInfo.InvariantCulture));
                                previous=count;
                            }
                        });
                    }
                    Reply("VERIFY");
                    installer.Extract(path);
                    if(game.HasExited || decision.IsCompleted) return 4;
                    Reply("READY");
                    if(!decision.Wait(30000) || decision.Result!="INSTALL" || !game.WaitForExit(60000)) return 4;
                    closed=true;
                    installer.Apply(()=>Launch(root,work,release.Number));
                    committed=true;
                    return 0;
                } catch {
                    if(!closed) throw;
                    try {
                        if(!installer.Restored && Directory.Exists(Path.Combine(work,"original")))
                            throw new IOException("rollback incomplete");
                        using(Start(root,"-acRollback 1")) {}
                    } catch {
                        MessageBox.Show("更新未完成。请保留此目录中的备份并重新安装游戏。\n"+work,
                            Edition.Title,MessageBoxButtons.OK,MessageBoxIcon.Warning);
                    }
                    return 5;
                } finally {
                    try {
                        installer?.Cleanup(committed);
                        File.Delete(path);
                        if(!Directory.Exists(Path.Combine(work,"original"))) File.WriteAllText(Path.Combine(work,"done"),"");
                    } catch(IOException) {} catch(UnauthorizedAccessException) {}
                }
            }
        }
        public static int Main(string[] args)
        {
            try {
                ServicePointManager.SecurityProtocol=SecurityProtocolType.Tls12;
                if(args.Length==1 && args[0]=="check") {
                    var release=Latest();
                    Reply("RELEASE "+release.Number+" "+release.Size+" "+release.Identity+" "+
                        Convert.ToBase64String(Encoding.UTF8.GetBytes(release.Notes)));
                    return 0;
                }
                if(args.Length==3 && args[0]=="install") return Install(int.Parse(args[1]),args[2]);
                if(args.Length==3 && args[0]=="verify") {
                    var release=Release.Read(File.ReadAllBytes(args[1]),Release.PublicKey());
                    using(var stream=File.OpenRead(args[2])) release.VerifyInstaller(stream);
                    Console.WriteLine("Verified v"+release.Number+" "+release.Commit+" "+release.Files.Length+" files");
                    return 0;
                }
                return 1;
            } catch(WebException) {return 2;}
            catch(Exception) {return 3;}
        }
    }
}
