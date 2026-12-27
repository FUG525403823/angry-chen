using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using Microsoft.Win32;
using Ac.Remix;

namespace Ac.Distribution
{
    internal sealed class Installer
    {
        static readonly string[] Trees={Release.Game,Release.Guide};
        readonly string target, work, candidate, backup;
        readonly Release release;
        public bool Restored {get;private set;}
        public Installer(string target,string work,Release release)
        {
            this.target=Path.GetFullPath(target);
            this.work=Path.GetFullPath(work);
            this.release=release;
            candidate=Path.Combine(this.work,"next");
            backup=Path.Combine(this.work,"original");
            if(!string.Equals(Path.GetDirectoryName(this.work),this.target,StringComparison.OrdinalIgnoreCase) ||
               !Path.GetFileName(this.work).StartsWith(".ac-update-",StringComparison.Ordinal))
                throw new InvalidDataException("invalid staging directory");
        }
        static void CheckPath(string path)
        {
            if((File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)
                throw new InvalidDataException("junction in update tree");
        }
        static IEnumerable<string> Walk(string root)
        {
            CheckPath(root);
            foreach(var file in Directory.EnumerateFiles(root)) {
                CheckPath(file);
                yield return file;
            }
            foreach(var directory in Directory.EnumerateDirectories(root))
                foreach(var file in Walk(directory)) yield return file;
        }
        public void Extract(string installer)
        {
            // Keep the verified installer read-locked until its child exits.
            using(var input=File.Open(installer,FileMode.Open,FileAccess.Read,FileShare.Read)) {
                release.VerifyInstaller(input);
                if(Directory.Exists(candidate)) throw new IOException("staging in use");
                string args="/ACSTAGE=1 /SP- /VERYSILENT /SUPPRESSMSGBOXES /NORESTART /DIR=\""+candidate+"\"";
                using(var setup=Process.Start(new ProcessStartInfo(installer,args) {
                    WorkingDirectory=work,UseShellExecute=false,CreateNoWindow=true
                })) {
                    if(!setup.WaitForExit(300000)) {
                        setup.Kill();
                        setup.WaitForExit(5000);
                        throw new IOException("installer timed out");
                    }
                    if(setup.ExitCode!=0) throw new IOException("installer exit "+setup.ExitCode);
                }
            }
            CheckCandidate();
        }
        internal void CheckCandidate()
        {
            var expected=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach(var item in release.Files) expected.Add(item.Path);
            foreach(var path in Walk(candidate)) {
                string relative=path.Substring(candidate.Length+1).Replace('\\','/');
                if(!expected.Remove(relative)) throw new InvalidDataException("unexpected installer file");
            }
            if(expected.Count!=0) throw new InvalidDataException("missing installer file");
            release.VerifyFiles(candidate);
        }

        void PreserveExtras()
        {
            // The old package index is only consulted to decide whether an
            // existing file was managed. It is never used as a filesystem path.
            var retired=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            string index=Path.Combine(target,Release.Game,"managed-files.txt");
            if(File.Exists(index)) {
                CheckPath(index);
                foreach(var item in File.ReadLines(index)) retired.Add(item);
            }
            foreach(var tree in Trees)
                foreach(var file in Walk(Path.Combine(target,tree))) {
                    var relative=file.Substring(target.Length+1);
                    var dest=Path.Combine(candidate,relative);
                    if(File.Exists(dest) || retired.Contains(relative.Replace('\\','/'))) continue;
                    Directory.CreateDirectory(Path.GetDirectoryName(dest));
                    File.Copy(file,dest);
                }
        }

        public void Apply(Func<bool> boot)
        {
            CheckPath(target);
            CheckPath(work);
            CheckCandidate();
            if(Directory.Exists(backup)) throw new IOException("backup already exists");
            Directory.CreateDirectory(backup);
            var moved=new Stack<string>();
            try {
                PreserveExtras();
                // Sibling directories keep each rename on the same volume.
                foreach(var tree in Trees) {
                    var live=Path.Combine(target,tree);
                    Directory.Move(live,Path.Combine(backup,tree));
                    moved.Push(tree);
                    Directory.Move(Path.Combine(candidate,tree),live);
                }
                release.VerifyFiles(target);
                if(!boot()) throw new IOException("new player did not start");
            } catch {
                // Roll back the second tree first, including a partially finished swap.
                while(moved.Count!=0) {
                    var tree=moved.Pop();
                    var live=Path.Combine(target,tree);
                    if(Directory.Exists(live)) Directory.Move(live,Path.Combine(candidate,tree));
                    Directory.Move(Path.Combine(backup,tree),live);
                }
                Restored=true;
                throw;
            }
            TryUpdateRegistration();
        }
        void TryUpdateRegistration()
        {
            try {
                using(var key=Registry.CurrentUser.OpenSubKey(
                    @"Software\Microsoft\Windows\CurrentVersion\Uninstall\{196ED0C8-E9BF-4DC4-ADEC-5A67304375B2}_is1",true)) {
                    if(key!=null && string.Equals((key.GetValue("InstallLocation") as string)?.TrimEnd('\\'),
                            target,StringComparison.OrdinalIgnoreCase))
                        key.SetValue("DisplayVersion",release.Number+"-"+release.Commit.Substring(0,8));
                }
            } catch(System.Security.SecurityException) {}
            catch(UnauthorizedAccessException) {}
            catch(IOException) {}
        }
        public void Cleanup(bool committed)
        {
            // Never discard the backup after an unsuccessful rollback.
            if(committed && Directory.Exists(backup)) RemoveTree(backup);
            else if(Restored && Directory.Exists(backup)) Directory.Delete(backup,false);
            if(Directory.Exists(candidate)) RemoveTree(candidate);
        }
        static void RemoveTree(string path)
        {
            CheckPath(path);
            foreach(var dir in Directory.EnumerateDirectories(path)) RemoveTree(dir);
            foreach(var file in Directory.EnumerateFiles(path)) {CheckPath(file);File.Delete(file);}
            Directory.Delete(path);
        }
    }
}
