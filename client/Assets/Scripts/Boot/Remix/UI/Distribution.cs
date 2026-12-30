using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Ac.Remix
{
    // Only fixed game data enters the public form. The browser handles all
    // login, editing and submission. No profile, transport or log is serialized.
    internal static class Feedback
    {
        public static readonly string[] Topics={"游戏错误","武器平衡","角色建议","Boss 难度","联机问题","其他建议"};
        public static string Details(int map,int role,int difficulty,int sideSize=0) =>
            sideSize>0 ? "游戏版本  "+Edition.Version+"    ·    对战  "+sideSize+"v"+sideSize+
                "    ·    地图  "+Data.Courts[map*2].Name+"    ·    角色  "+Data.Roles[role][0] :
            "游戏版本  "+Edition.Version+"    ·    地图  "+Data.Maps[map].Name+
            "    ·    角色  "+Data.Roles[role][0]+"    ·    难度  "+Data.Difficulties[difficulty];
        public static string Draft(int topic,int map,int role,int difficulty,int sideSize=0)
        {
            var category=Topics[topic];
            var body=Details(map,role,difficulty,sideSize)+"\n\n### "+category+"\n请描述遇到的情况或建议。\n\n"+
                "### 复现步骤或期望体验\n\n\n提交前请移除昵称、房码、IP、个人路径及完整日志。";
            return Edition.Repository+"/issues/new?title="+Uri.EscapeDataString("["+category+"] ")+
                "&body="+Uri.EscapeDataString(body);
        }
    }

    internal enum PatchState { Idle, Checking, Current, Available, Downloading, Verifying, Restarting, Error }

    internal sealed partial class RemixGame
    {
        Page feedbackFrom;
        public int Topic;
        int feedbackMap,feedbackRole,feedbackDifficulty,feedbackSize;
        public string IssueDetails => Feedback.Details(feedbackMap,feedbackRole,feedbackDifficulty,feedbackSize);
        public string IssueDraft => Feedback.Draft(Topic,feedbackMap,feedbackRole,feedbackDifficulty,feedbackSize);
        public void OpenFeedback()
        {
            feedbackFrom=page;
            var state=session?.State;
            feedbackMap=state?.Map??HomeMap;
            feedbackRole=session?.Me.Role??Record.role;
            feedbackDifficulty=state?.Difficulty??Difficulty;
            feedbackSize=state!=null && state.PvP?state.SideSize:0;
            Topic=0;
            Show(Page.Feedback);
        }
        public void BackFromFeedback() => Show(feedbackFrom);
        public void GoToIssue()
        {
            if(!Testing) Application.OpenURL(IssueDraft);
        }

        Process helper;
        Task<string> message;
        string identity;
        bool authorized, transferring;
        double checkStarted;
        public PatchState Patch {get;private set;}
        public string UpdateNote {get;private set;}="";
        string checkError;
        public string PatchVersion {get;private set;}="";
        public string PatchNotes {get;private set;}="";
        public long PatchSize {get;private set;}
        public long ReceivedBytes {get;private set;}
        static DirectoryInfo PlayerFolder => Directory.GetParent(Application.dataPath);
        public bool Installed => PlayerFolder.Name=="游戏文件";
        [Serializable] sealed class BuildChannel { public string channel=""; }
        bool localPreview;
        public bool StandalonePreview => localPreview && !Installed;
        public string VersionCaption => "v"+Edition.Version+(localPreview?"  预览":"");
        public string UpdateStatus {
            get {
                switch(Patch) {
                    case PatchState.Checking:return "正在检查 GitHub Releases…";
                    case PatchState.Current:
                        if(localPreview && PatchVersion==Edition.Version) return "预览版与正式版同号，请用正式安装包覆盖安装";
                        if(PatchVersion!=Edition.Version) return "当前版本高于 GitHub 正式版 v"+PatchVersion;
                        return "已是最新正式版";
                    case PatchState.Available:return "发现新版本   v"+PatchVersion;
                    case PatchState.Downloading:return "正在下载完整安装包";
                    case PatchState.Verifying:return "校验文件并准备安装，请稍候";
                    case PatchState.Restarting:return "正在退出游戏，即将安装并重启";
                    case PatchState.Error:return checkError;
                    default:return "可检查最新正式版";
                }
            }
        }
        void ReadBuildChannel()
        {
            if(Application.isEditor) return;
            // The signed manifest and compiled version alone decide update eligibility.
            try {
                string path=Path.Combine(PlayerFolder.FullName,"version.json");
                if(File.Exists(path)) {
                    string channel=JsonUtility.FromJson<BuildChannel>(File.ReadAllText(path))?.channel;
                    localPreview=channel=="preview" || channel=="preview-local" || channel=="dev" || channel=="dev-local";
                }
            } catch(Exception ex) when(ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException) {
                UnityEngine.Debug.LogWarning("[remix] build channel unavailable");
            }
        }
        void DistributionStart()
        {
            if(Application.isEditor) return;
            if(Guid.TryParseExact(Arg("-acUpdated"),"N",out var id) && Installed) {
                var dir=Path.Combine(PlayerFolder.Parent.FullName,".ac-update-"+id.ToString("N"));
                try {
                    if(Directory.Exists(dir) && (File.GetAttributes(dir)&FileAttributes.ReparsePoint)==0) {
                        string receipt=Path.Combine(dir,"booted");
                        File.WriteAllText(receipt+".tmp",Edition.Version);
                        File.Move(receipt+".tmp",receipt);
                        UpdateNote="已成功更新到 v"+Edition.Version;
                    }
                } catch(IOException) { Application.Quit(5);return; }
                  catch(UnauthorizedAccessException) { Application.Quit(5);return; }
            } else if(Arg("-acRollback")=="1") UpdateNote="安装未完成，已恢复原版本";
            if(Testing && Arg("-proofCheck")!="1") return;
            // Completed maintenance folders contain only the inactive helper
            // and two handshaking files. Never recursively delete a backup.
            if(Installed) try {
                foreach(var dir in PlayerFolder.Parent.EnumerateDirectories(".ac-update-*")) {
                    if((dir.Attributes&FileAttributes.ReparsePoint)!=0 ||
                        !Guid.TryParseExact(dir.Name.Substring(".ac-update-".Length),"N",out _) ||
                        !File.Exists(Path.Combine(dir.FullName,"done"))) continue;
                    foreach(var file in new[]{"ac_update.exe","booted","booted.tmp","done"})
                        File.Delete(Path.Combine(dir.FullName,file));
                    Directory.Delete(dir.FullName);
                }
            } catch(IOException) {} catch(UnauthorizedAccessException) {}
            RunHelper(false);
        }
        public void ViewUpdates()
        {
            if(Patch==PatchState.Idle || Patch==PatchState.Error || Patch==PatchState.Current ||
                (Patch==PatchState.Available && page==Page.Updates)) RunHelper(false);
            Show(Page.Updates);
        }
        public void ConfirmUpdate()
        {
            if(!Testing && Installed && session==null && page==Page.Updates && Patch==PatchState.Available)
                RunHelper(true);
        }
        void RunHelper(bool install)
        {
            if(helper!=null || Application.isEditor || Testing && Arg("-proofCheck")!="1") return;
            try {
                string file=Path.Combine(PlayerFolder.FullName,"ac_update.exe"),command="check";
                if(install) {
                    string dir=Path.Combine(PlayerFolder.Parent.FullName,".ac-update-"+Guid.NewGuid().ToString("N"));
                    Directory.CreateDirectory(dir);
                    string copy=Path.Combine(dir,"ac_update.exe");
                    File.Copy(file,copy);
                    file=copy;
                    using(var proc=Process.GetCurrentProcess()) command="install "+proc.Id+" "+identity;
                }
                transferring=install;
                authorized=false;
                ReceivedBytes=0;
                checkStarted=Now;
                helper=Process.Start(new ProcessStartInfo(file,command) {
                    UseShellExecute=false,WorkingDirectory=Path.GetDirectoryName(file),
                    RedirectStandardOutput=true,RedirectStandardInput=true,CreateNoWindow=true
                });
                message=helper.StandardOutput.ReadLineAsync();
                SetPatch(install?PatchState.Downloading:PatchState.Checking);
            } catch(Exception) { UpdateFailed("无法启动更新程序，请检查安装目录"); }
        }
        void SetPatch(PatchState next) {
            Patch=next;
            if(page==Page.Updates) Show(Page.Updates);
        }
        void UpdateFailed(string note)
        {
            StopHelper();
            checkError=note;
            SetPatch(PatchState.Error);
        }
        void ReceiveRelease(string[] parts)
        {
            if(parts.Length!=5 || !Version.TryParse(parts[1],out var version) ||
               !long.TryParse(parts[2],out long size) || size<=0 || parts[3].Length!=64)
                throw new InvalidDataException();
            identity=parts[3]; PatchSize=size;
            PatchVersion=parts[1];
            PatchNotes=Encoding.UTF8.GetString(Convert.FromBase64String(parts[4]));
            SetPatch(version>new Version(Edition.Version)?PatchState.Available:PatchState.Current);
        }
        void CheckHelper()
        {
            if(helper==null || authorized) return;
            try {
                if(!transferring && Now-checkStarted>45) { UpdateFailed("连接超时，仍可离线游玩");return; }
                while(message!=null && message.IsCompleted) {
                    string line=message.Result;
                    if(line==null) {
                        if(!helper.HasExited) return;
                        bool offline=helper.ExitCode==2;
                        UpdateFailed(offline?"暂时无法连接 GitHub，仍可离线游玩":"更新校验未通过，已保留当前版本");
                        return;
                    }
                    string[] parts=line.Split(' ');
                    if(parts[0]=="RELEASE" && !transferring) {
                        ReceiveRelease(parts);
                        StopHelper();
                        if(Testing) UnityEngine.Debug.Log("[proof] verified release "+PatchVersion);
                        return;
                    }
                    if(parts[0]=="PROGRESS" && transferring) ReceivedBytes=long.Parse(parts[1]);
                    else if(line=="VERIFY" && transferring) SetPatch(PatchState.Verifying);
                    else if(line=="READY" && transferring && page==Page.Updates && session==null) {
                        SetPatch(PatchState.Restarting);
                        helper.StandardInput.WriteLine("INSTALL"); helper.StandardInput.Flush();
                        authorized=true;
                        Application.Quit();
                        return;
                    } else throw new InvalidDataException();
                    message=helper.StandardOutput.ReadLineAsync();
                }
            } catch(Exception) { UpdateFailed("未能完成更新，当前版本可继续使用"); }
        }
        public void LeaveUpdates()
        {
            if(authorized) return;
            if(transferring) {
                StopHelper();
                Patch=PatchState.Available;
            }
            Show(Page.Home);
        }
        void StopHelper()
        {
            if(helper!=null) {
                try {
                    if(!authorized && transferring && !helper.HasExited) helper.StandardInput.Close();
                    if(!transferring && !helper.HasExited && Patch==PatchState.Checking) helper.Kill();
                } catch(InvalidOperationException) {} catch(IOException) {} catch(System.ComponentModel.Win32Exception) {}
                helper.Dispose(); helper=null;
            }
            transferring=false; message=null;
        }
    }
}
