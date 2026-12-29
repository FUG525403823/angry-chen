using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Reflection;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Ac.Remix;

namespace Ac.Distribution
{
    internal static class Program
    {
        [DataContract]
        sealed class Listing
        {
            [DataMember(Name="tag_name",IsRequired=true)] public string Tag {get;set;}
            [DataMember(Name="draft",IsRequired=true)] public bool Draft {get;set;}
            [DataMember(Name="prerelease",IsRequired=true)] public bool Preview {get;set;}
            [DataMember(Name="assets",IsRequired=true)] public Asset[] Assets {get;set;}
        }
        [DataContract]
        sealed class Asset
        {
            [DataMember(Name="id",IsRequired=true)] public long Id {get;set;}
            [DataMember(Name="name",IsRequired=true)] public string Name {get;set;}
            [DataMember(Name="size",IsRequired=true)] public long Size {get;set;}
            [DataMember(Name="state",IsRequired=true)] public string State {get;set;}
        }
        internal static long PublicAsset(Stream stream,Release release)
        {
            var row=(Listing)new DataContractJsonSerializer(typeof(Listing)).ReadObject(stream);
            if(row==null || row.Draft || row.Preview || row.Assets==null || string.IsNullOrEmpty(row.Tag) ||
               release!=null && row.Tag!="v"+release.Number) throw new InvalidDataException("release listing");
            string name=release==null?Edition.Manifest:Edition.Installer;
            long id=0;
            foreach(var asset in row.Assets) {
                if(asset==null || asset.Name!=name) continue;
                if(id!=0 || asset.Id<=0 || asset.State!="uploaded" || asset.Size<=0 ||
                    (release==null?asset.Size>Release.MaximumManifest:asset.Size!=release.Size))
                    throw new InvalidDataException("release asset");
                id=asset.Id;
            }
            return id!=0?id:throw new InvalidDataException("missing release asset");
        }
        // If the normal release URL is unreachable, try GitHub's public asset API.
        // Resolve only a numeric asset ID. A response cannot supply a new repository
        // or download URL. Both transports feed the very same signature checks.
        static string AssetApi(Release release)
        {
            string api="https://api.github.com/repos"+new Uri(Edition.Repository).AbsolutePath+"/releases/";
            using(var listing=new MemoryStream()) {
                Download(api+(release==null?"latest":"tags/v"+release.Number),listing,Release.MaximumManifest,null);
                listing.Position=0;
                long id=PublicAsset(listing,release);
                return api+"assets/"+id.ToString(CultureInfo.InvariantCulture);
            }
        }
        static void Fetch(Release release, Stream output, Action<long> changed)
        {
            string api=null;
            string direct=release?.Asset??(Edition.Repository+"/releases/latest/download/"+Edition.Manifest);
            Transfer(release,output,changed,useApi=>{
                if(useApi && api==null) api=AssetApi(release);
                Download(useApi?api:direct,output,release?.Size??Release.MaximumManifest,changed,useApi);
            });
        }
        // Retry interrupted reads within this one confirmed update. Only the
        // signed installer has an exact length. Never splice manifest versions.
        internal static void Transfer(Release release,Stream output,Action<long> changed,Action<bool> request)
        {
            int attempts=release==null?2:5;
            for(int attempt=0;attempt<attempts;attempt++) {
                try {
                    if(attempt!=0) {
                        if(release==null) output.SetLength(0);
                        changed?.Invoke(output.Position);
                    }
                    request(attempt%2!=0);
                    if(release==null || output.Position==release.Size) return;
                    throw new WebException("incomplete installer",WebExceptionStatus.ReceiveFailure);
                } catch(WebException ex) {
                    ex.Response?.Dispose();
                    if(attempt+1==attempts || release!=null && output.Position>=release.Size) throw;
                }
            }
        }
        internal static long CopyResponse(Stream stream,Stream output,long limit,Action<long> changed,
                                          HttpStatusCode code,long length,string range)
        {
            long start=output.Position;
            if(code==HttpStatusCode.PartialContent) {
                string expected=string.Format(CultureInfo.InvariantCulture,"bytes {0}-{1}/{2}",start,limit-1,limit);
                if(start==0 || start>=limit || !string.Equals(range,expected,StringComparison.OrdinalIgnoreCase) ||
                   length>=0 && length!=limit-start) throw new InvalidDataException("unexpected resume range");
            } else if(code==HttpStatusCode.OK && length<=limit && string.IsNullOrEmpty(range)) {
                // A redirect can lose Range. An OK response starts at byte zero.
                if(start!=0) { output.SetLength(0); changed?.Invoke(0); }
            } else throw new InvalidDataException("download size");
            var chunk=new byte[65536];
            long received=0;
            for(;;) {
                int n;
                try { n=stream.Read(chunk,0,chunk.Length); }
                catch(IOException ex) {
                    throw new WebException("interrupted download",ex,WebExceptionStatus.ReceiveFailure,null);
                }
                if(n==0) {
                    if(length>=0 && received!=length)
                        throw new WebException("incomplete response",WebExceptionStatus.ReceiveFailure);
                    return output.Position;
                }
                received+=n;
                if(n>limit-output.Position || length>=0 && received>length)
                    throw new InvalidDataException("download too large");
                output.Write(chunk,0,n);
                changed?.Invoke(output.Position);
            }
        }
        static long Download(string url, Stream output, long limit, Action<long> changed, bool binary=false)
        {
            var request=WebRequest.CreateHttp(url);
            if(output.Position>0) request.AddRange(output.Position);
            request.UserAgent="AngryChen/"+Edition.Version;
            if(binary) request.Accept="application/octet-stream";
            request.Timeout=request.RequestUri.Host=="github.com"?8000:15000;
            request.ReadWriteTimeout=changed==null?20000:60000;
            request.MaximumAutomaticRedirections=5;
            request.CachePolicy=new System.Net.Cache.RequestCachePolicy(System.Net.Cache.RequestCacheLevel.NoCacheNoStore);
            using(var response=(HttpWebResponse)request.GetResponse()) {
                if(response.ResponseUri.Scheme!="https") throw new InvalidDataException("download URL");
                using(var stream=response.GetResponseStream()) {
                    return CopyResponse(stream,output,limit,changed,response.StatusCode,response.ContentLength,
                        response.Headers[HttpResponseHeader.ContentRange]);
                }
            }
        }
        static Release Latest()
        {
            using(var buffer=new MemoryStream()) {
                Fetch(null,buffer,null);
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
                        Fetch(release,file,count=>{
                            if(game.HasExited || decision.IsCompleted) throw new OperationCanceledException();
                            if(count<previous || count-previous>=262144 || count==release.Size) {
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
