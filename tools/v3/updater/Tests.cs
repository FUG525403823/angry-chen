using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.Serialization.Json;
using System.Security.Cryptography;
using System.Text;
using Ac.Remix;

namespace Ac.Distribution
{
    internal static class UpdaterTests
    {
        const string Save="游戏文件/settings/user.json", Shortcut="游戏说明/卸载游戏.lnk",
                     Uninstaller="游戏文件/维护/unins000.exe", Retired="游戏文件/obsolete.dll";
        static readonly string Player=Release.Game+"/"+Release.Exe;
        static string Hash(string value) => Release.Sha(new MemoryStream(Encoding.UTF8.GetBytes(value)));
        static void Require(bool ok,string test)
        {
            if(!ok) throw new Exception("failed: "+test);
        }
        static void Reject<T>(Action action,string test) where T:Exception
        {
            try {action();} catch(T) {return;}
            throw new Exception("accepted: "+test);
        }
        static byte[] Sign(Release release,RSACryptoServiceProvider key)
        {
            using(var bytes=new MemoryStream()) {
                new DataContractJsonSerializer(typeof(Release)).WriteObject(bytes,release);
                var payload=bytes.ToArray();
                var sig=Convert.ToBase64String(key.SignData(payload,"SHA256"));
                return Encoding.ASCII.GetBytes(sig+"\n").Concat(payload).ToArray();
            }
        }
        static Release Fixture()
        {
            var paths=new[]{Player,"游戏文件/ac_server.exe","游戏文件/ac_update.exe","游戏文件/version.json",
                "游戏文件/online.cfg","游戏文件/"+Edition.Title+"_Data/Managed/Ac.Boot.dll",
                "游戏说明/操作与联机说明.txt","游戏文件/managed-files.txt","游戏文件/extra.dat"};
            return new Release {
                Format=1,Number="55.1.0",Commit=new string('1',40),Notes="测试版本\n第二行",
                Size=5,Hash=Hash("setup"),
                Files=paths.Select(path=>new Item{Path=path,Hash=Hash("new")}).ToArray()
            };
        }
        static Release TestManifest()
        {
            const string listing=@"{""tag_name"":""v55.1.0"",""draft"":false,""prerelease"":false,""assets"":[
                {""id"":81,""name"":""angry-chen.manifest"",""size"":1340,""state"":""uploaded""},
                {""id"":92,""name"":""AngryChen-Setup.exe"",""size"":5,""state"":""uploaded""}]}";
            long Resolve(string text,Release candidate) =>
                Program.PublicAsset(new MemoryStream(Encoding.UTF8.GetBytes(text)),candidate);
            Require(Resolve(listing,null)==81 && Resolve(listing,Fixture())==92,"GitHub release assets");
            foreach(var bad in new[]{listing.Replace("v55.1.0","v55.1.1"),listing.Replace("false","true"),
                listing.Replace("uploaded","starter"),listing.Replace(":5,",":6,"),listing.Replace(":92",":0"),
                listing.Replace("angry-chen.manifest","AngryChen-Setup.exe"),listing.Replace(".exe",".tmp")})
                Reject<InvalidDataException>(()=>Resolve(bad,Fixture()),"wrong GitHub release");
            Console.WriteLine("PASS GitHub public asset fallback and version checks");
            using(var key=new RSACryptoServiceProvider(3072,new CspParameters(24) {
                Flags=CspProviderFlags.CreateEphemeralKey
            })) {
                string pub=key.ToXmlString(false);
                var example=Fixture();
                var signed=Sign(example,key);
                var release=Release.Read(signed,pub);
                Require(release.IsNewer && release.Identity==Release.Sha(new MemoryStream(signed,513,signed.Length-513)) &&
                    release.Asset==Edition.Repository+"/releases/download/v55.1.0/AngryChen-Setup.exe" &&
                    release.Notes==example.Notes,"signed manifest and version");
                Reject<CryptographicException>(()=>Release.Read(signed,Release.PublicKey()),"wrong publisher");
                signed[0]=signed[0]==65?(byte)66:(byte)65;
                Reject<CryptographicException>(()=>Release.Read(signed,pub),"modified signature");
                signed=Sign(example,key); signed[signed.Length-1]^=1;
                Reject<CryptographicException>(()=>Release.Read(signed,pub),"modified payload");
                Reject<InvalidDataException>(()=>Release.Read(new byte[Release.MaximumManifest+1],pub),"oversized");
                Reject<InvalidDataException>(()=>Release.Read(new byte[8],pub),"truncated");
                foreach(var path in new[]{"../escape","游戏文件/../escape","游戏文件//name","游戏文件/坏名.",
                    @"游戏文件\file","游戏文件/a:stream","游戏文件/CON.txt","游戏文件/维护/unins001.exe",
                    "游戏文件/evil.lnk","游戏文件/AC_SERVER.EXE","游戏说明/C:/bad","游戏文件/ space"}) {
                    example.Files.Last().Path=path;
                    Reject<InvalidDataException>(()=>Release.Read(Sign(example,key),pub),"path "+path);
                }
                example=Fixture();
                example.Files[0].Path="游戏文件/wrong.exe";
                Reject<InvalidDataException>(()=>Release.Read(Sign(example,key),pub),"missing player");
                example=Fixture();
                example.Number="3.1.1/../../assets";
                Reject<InvalidDataException>(()=>Release.Read(Sign(example,key),pub),"asset redirect");
                example.Number=Edition.Version;
                Require(!Release.Read(Sign(example,key),pub).IsNewer,"same version");
                example.Number="3.0.3";
                Require(!Release.Read(Sign(example,key),pub).IsNewer,"downgrade");
                release.VerifyInstaller(new MemoryStream(Encoding.UTF8.GetBytes("setup")));
                foreach(var bad in new[]{"wrong","set","setup!"})
                    Reject<InvalidDataException>(()=>release.VerifyInstaller(new MemoryStream(Encoding.UTF8.GetBytes(bad))),"installer bytes");
                Console.WriteLine("PASS publisher, signature, payload, paths, versions, size and file digest");
                return release;
            }
        }
        sealed class Interrupted : MemoryStream
        {
            public Interrupted():base(Encoding.ASCII.GetBytes("se")) {}
            public override int Read(byte[] buffer,int offset,int count)
            {
                if(Position==Length) throw new IOException("connection reset");
                return base.Read(buffer,offset,count);
            }
        }
        sealed class DiskFull : MemoryStream
        {
            public override void Write(byte[] buffer,int offset,int count) { throw new IOException("disk full"); }
        }
        static void TestTransfer()
        {
            var release=Fixture();
            using(var output=new MemoryStream()) {
                long Read(string text,string range=null) => Program.CopyResponse(
                    new MemoryStream(Encoding.ASCII.GetBytes(text)),output,release.Size,null,
                    range==null?HttpStatusCode.OK:HttpStatusCode.PartialContent,text.Length,range);
                int requests=0;
                Program.Transfer(release,output,null,api=>{
                    ++requests;
                    if(!api) { Read("se"); throw new WebException("lost connection"); }
                    Require(output.Position==2,"resume offset");
                    Read("tup","bytes 2-4/5");
                });
                Require(requests==2 && Encoding.ASCII.GetString(output.ToArray())=="setup","resumed installer");
                output.Position=0;
                release.VerifyInstaller(output);
                output.SetLength(0);
                var progress=new List<long>();
                Program.Transfer(release,output,progress.Add,api=>{
                    if(!api) Program.CopyResponse(new Interrupted(),output,5,progress.Add,HttpStatusCode.OK,5,null);
                    else Program.CopyResponse(new MemoryStream(Encoding.ASCII.GetBytes("setup")),output,5,
                        progress.Add,HttpStatusCode.OK,5,null);
                });
                Require(Encoding.ASCII.GetString(output.ToArray())=="setup" &&
                    progress.SequenceEqual(new long[]{2,2,0,5}),"range ignored, progress restarts at zero");
                using(var disk=new DiskFull()) {
                    requests=0;
                    Reject<IOException>(()=>Program.Transfer(release,disk,null,api=>{
                        ++requests;
                        Program.CopyResponse(new MemoryStream(new byte[5]),disk,5,null,HttpStatusCode.OK,5,null);
                    }),"disk fault");
                    Require(requests==1,"do not retry local write errors");
                }
                output.SetLength(0);
                Read("se");
                foreach(string range in new[]{"bytes 1-4/5","bytes 2-3/5","bytes 2-4/6","bytes 2-4/*"})
                    Reject<InvalidDataException>(()=>Read("tup",range),"mismatched range");
                Reject<InvalidDataException>(()=>Read("tu","bytes 2-4/5"),"range length");
                Reject<InvalidDataException>(()=>Read("setup!"),"oversized body");
                Require(output.Position==2,"invalid responses not written");
                Reject<OperationCanceledException>(()=>Program.Transfer(release,output,
                    n=>throw new OperationCanceledException(),api=>throw new WebException("offline")),"cancel retry");
                requests=0;
                Reject<WebException>(()=>Program.Transfer(release,output,null,api=>++requests),"retry limit");
                Require(requests==5,"bounded installer retries");
                output.SetLength(0);
                Program.Transfer(null,output,null,api=>{
                    Require(output.Position==0,"manifest restarts from zero");
                    if(api) Read("setup");
                    else Program.CopyResponse(new MemoryStream(new byte[2]),output,5,null,HttpStatusCode.OK,5,null);
                });
                Require(Encoding.ASCII.GetString(output.ToArray())=="setup","fresh manifest");
            }
            Console.WriteLine("PASS interrupted reads, range checks, safe restart, cancellation and retry limits");
        }
        static void Put(string root,string relative,string text)
        {
            var file=Path.Combine(root,relative);
            Directory.CreateDirectory(Path.GetDirectoryName(file));
            File.WriteAllText(file,text);
        }
        static void Original(string root)
        {
            foreach(var file in new[]{Player,Save,Uninstaller,Shortcut,Retired,"game.lnk","游戏说明/操作与联机说明.txt"})
                Put(root,file,"old");
            Put(root,"游戏文件/managed-files.txt",Retired+"\n");
        }
        static void VerifyOld(string root,bool upgraded)
        {
            foreach(var file in new[]{Save,Shortcut,Uninstaller,"game.lnk"})
                Require(File.ReadAllText(Path.Combine(root,file))=="old","preserved "+file);
            Require(File.Exists(Path.Combine(root,Retired))!=upgraded,"retired file");
            if(!upgraded) {
                Require(File.ReadAllText(Path.Combine(root,Player))=="old","previous player");
                Require(File.ReadAllText(Path.Combine(root,"游戏说明/操作与联机说明.txt"))=="old","previous guide");
            }
        }
        static string Work(string root) => Directory.CreateDirectory(Path.Combine(root,".ac-update-"+Guid.NewGuid().ToString("N"))).FullName;
        static void TestSwap(Release release,string root)
        {
            Original(root);
            Reject<InvalidDataException>(()=>new Installer(root,Path.Combine(root,"unexpected"),release),"staging location");
            foreach(string step in new[]{"extra","incomplete","changed","crash","launch","success"}) {
                var work=Work(root);
                var candidate=Path.Combine(work,"next");
                var installer=new Installer(root,work,release);
                foreach(var item in release.Files) Put(candidate,item.Path,"new");
                if(step=="extra") Put(candidate,"游戏文件/unknown.dll","bad");
                if(step=="incomplete") File.Delete(Path.Combine(candidate,Player));
                if(step=="changed") Put(candidate,Player,"tampered");
                bool started=false;
                Func<bool> start=()=>{
                    started=true;
                    release.VerifyFiles(root);
                    VerifyOld(root,true);
                    if(step=="crash") throw new IOException("simulated launch failure");
                    return step=="success";
                };
                bool success=step=="success";
                bool rollback=step=="crash" || step=="launch";
                if(success) installer.Apply(start);
                else if(rollback) Reject<IOException>(()=>installer.Apply(start),step);
                else Reject<InvalidDataException>(()=>installer.Apply(start),step);
                Require(installer.Restored==rollback && started==(success||rollback),"transaction "+step);
                installer.Cleanup(success);
                VerifyOld(root,success);
                Require(!Directory.EnumerateFileSystemEntries(work).Any(),"residual files "+step);
            }
            var backup=Work(root);
            Put(backup,"original/keep","backup");
            new Installer(root,backup,release).Cleanup(false);
            Require(File.Exists(Path.Combine(backup,"original/keep")),"unresolved backup");
            Console.WriteLine("PASS staging exclusions, failed boot rollback, successful swap, retained settings and shortcuts");
        }

        // Optional Windows end-to-end check. Only the test executable accepts
        // these paths. It still requires a real signature from the release key.
        static void Package(string manifest,string setup,string root)
        {
            var release=Release.Read(File.ReadAllBytes(manifest),Release.PublicKey());
            Require(release.Number==Edition.Version && !Directory.Exists(root),"new installation test directory");
            Original(root);
            foreach(bool success in new[]{false,true}) {
                var work=Work(root);
                var installer=new Installer(root,work,release);
                installer.Extract(Path.GetFullPath(setup));
                if(!success) {
                    Reject<IOException>(()=>installer.Apply(()=>false),"rollback real package");
                    Require(installer.Restored,"real installation restored");
                } else {
                    var log=Path.Combine(root,"proof");
                    Directory.CreateDirectory(log);
                    Process child=null;
                    try {
                        installer.Apply(()=>Program.Launch(root,work,release.Number,(dir,args)=>{
                            var folder=Path.Combine(dir,Release.Game);
                            child=Process.Start(new ProcessStartInfo(Path.Combine(folder,Release.Exe),
                                args+" -remixProof \""+log+"\" -proofMenus 1 -proofMute 1 -screen-fullscreen 0 "+
                                "-screen-width 1280 -screen-height 720 -logFile \""+Path.Combine(log,"player.log")+"\"") {
                                    UseShellExecute=false,WorkingDirectory=folder,WindowStyle=ProcessWindowStyle.Hidden
                                });
                            return Process.GetProcessById(child.Id);
                        }));
                        Require(child.WaitForExit(110000) && child.ExitCode==0,"player proof");
                        Require(File.ReadAllText(Path.Combine(log,"player.log")).Contains("[proof] menus complete"),"menus after restart");
                    } finally {
                        if(child!=null) {
                            if(!child.HasExited) child.Kill();
                            child.Dispose();
                        }
                    }
                    release.VerifyFiles(root);
                }
                installer.Cleanup(success);
                VerifyOld(root,success);
                Require(!Directory.Exists(Path.Combine(work,"original")),"cleaned backup");
                Console.WriteLine("PASS signed installer "+(success?"booted and verified":"rolled back"));
            }
        }
        public static int Main(string[] args)
        {
            if(args.Length==3) {
                Package(args[0],args[1],Path.GetFullPath(args[2]));
                return 0;
            }
            if(args.Length!=0) return 1;
            string root=Path.Combine(Path.GetTempPath(),"ac-update-tests-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
            try {TestTransfer();TestSwap(TestManifest(),root);}
            finally {Directory.Delete(root,true);}
            return 0;
        }
    }
}
