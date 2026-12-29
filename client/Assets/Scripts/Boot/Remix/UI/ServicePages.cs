using UnityEngine;
using UnityEngine.UI;
using static Ac.Remix.Art;

namespace Ac.Remix
{
    internal sealed partial class Overlay
    {
        Text serviceLabel,transferLabel;
        Bar transferBar;
        void ServiceButtons(RemixGame game)
        {
            var check=ActionButton(page,"检查更新",400,374,320,56,C(0x243857),game.ViewUpdates,false,20);
            serviceLabel=check.GetComponentInChildren<Text>();
            serviceLabel.text=game.VersionCaption+"   /   检查更新";
            PictButton(page,Icon.Flag,"意见反馈",669,374,187,56,Slate,game.OpenFeedback,false,21);
            if(game.UpdateNote.Length!=0)
                Label(page,game.UpdateNote,503,303,22,Paper,519,TextAnchor.MiddleCenter,false,2);
        }
        void FeedbackForm(RemixGame game)
        {
            Panel(page,0,0,4000,2300,Alpha(Dark,.95f));
            Panel(page,0,-7,1214,678,C(0x202b46),22);
            Panel(page,0,-345,1218,7,Aqua);
            Mark(page,Icon.Flag,-497,-253,66,Aqua);
            Label(page,"意见反馈",-301,-255,47,Paper,293,TextAnchor.MiddleLeft,false,1,true);
            Label(page,"GitHub Issues",390,-251,29,Sub,281,TextAnchor.MiddleRight);
            Label(page,"选择反馈类型",-337,-159,23,Paper,386,TextAnchor.MiddleLeft);
            for(int i=0;i<Feedback.Topics.Length;++i) {
                int id=i;
                bool selected=game.Topic==i;
                ActionButton(page,Feedback.Topics[i],(i%3-1)*359,-88+i/3*78,333,55,selected?Aqua:Slate,
                    ()=>{ game.Topic=id;game.Show(Page.Feedback); },selected,24);
            }
            Panel(page,0,88,1057,71,C(0x172137),12);
            Label(page,game.IssueDetails,0,86,22,Aqua,1036);
            Mark(page,Icon.Warning,-507,172,31,Sun);
            Label(page,"反馈公开可见。请勿填写昵称、房码、IP、完整日志或个人文件路径。",13,171,21,Sun,974,TextAnchor.MiddleLeft);
            Label(page,"将在浏览器打开草稿。请登录 GitHub，核对内容后自行提交。",11,220,21,Paper,967,TextAnchor.MiddleLeft);
            ActionButton(page,"返回",-404,339,228,65,Slate,game.BackFromFeedback,false,23);
            ActionButton(page,"打开 GitHub 草稿",334,339,348,71,Sun,game.GoToIssue,true,25);
        }
        static string SizeText(long n) => (n/1048576.0).ToString("0.0")+" MB";
        void UpdatePage(RemixGame game)
        {
            var state=game.Patch;
            bool fetching=state==PatchState.Downloading || state==PatchState.Verifying;
            bool busy=fetching || state==PatchState.Restarting;
            bool found=state==PatchState.Available;
            bool listing=(found || busy || state==PatchState.Current && game.PatchVersion==Edition.Version);
            Panel(page,0,0,4000,2300,Alpha(Dark,.96f));
            Panel(page,0,-7,1220,689,C(0x202b46),27);
            Panel(page,0,-350,1226,7,Sun);
            Mark(page,Icon.Reload,-493,-266,66,Aqua);
            Label(page,"版本更新",-254,-268,46,Paper,388,TextAnchor.MiddleLeft,false,1,true);
            Label(page,"当前版本   "+game.VersionCaption,353,-264,25,Sub,338,TextAnchor.MiddleRight);
            Panel(page,0,-161,1047,72,C(0x172137),16);
            Label(page,game.UpdateStatus,-99,-164,25,state==PatchState.Error?Coral:Aqua,780,TextAnchor.MiddleLeft);
            if(listing) {
                Label(page,SizeText(game.PatchSize),379,-164,24,Sun,218,TextAnchor.MiddleRight);
                Label(page,"v"+game.PatchVersion+"   /   更新内容",-261,-68,24,Paper,488,TextAnchor.MiddleLeft);
                var copy=Label(page,game.PatchNotes,0,65,23,Sub,1002,TextAnchor.UpperLeft);
                copy.horizontalOverflow=HorizontalWrapMode.Wrap;
                copy.resizeTextForBestFit=true;
                copy.resizeTextMinSize=15;copy.resizeTextMaxSize=23;
                copy.rectTransform.sizeDelta=new Vector2(1002,202);
            } else {
                Mark(page,Icon.Spark,0,-5,109,state==PatchState.Error?Coral:Aqua);
                Label(page,"离线时仍可单人游玩。",0,107,28,Paper,970);
                Label(page,"正式版本由 GitHub Releases 提供。",0,163,23,Sub,970);
            }
            if(fetching) {
                transferBar=new Bar(page,-94,215,797,12,Aqua);
                transferLabel=Label(page,"",415,212,21,Paper,183);
            } else if(found) {
                string note=game.Installed?"确认后下载完整安装包。校验通过后游戏会关闭、备份、安装并重新启动。":
                    "当前为独立测试目录。请先安装正式版再使用游戏内更新。";
                Label(page,note,0,210,21,Sun,1040);
            }
            if(state==PatchState.Restarting) return;
            ActionButton(page,fetching?"取消更新":"返回",-382,333,248,64,Slate,game.LeaveUpdates,false,23);
            if(found && game.Installed)
                ActionButton(page,"下载并更新",341,333,331,71,Sun,game.ConfirmUpdate,true,26);
            else if(!busy && state!=PatchState.Checking)
                ActionButton(page,"重新检查",341,333,331,71,Sun,game.ViewUpdates,true,26);
        }
        void RefreshService(RemixGame game,Page type)
        {
            if(type==Page.Home && serviceLabel) {
                var next=game.Patch==PatchState.Available;
                string text=game.VersionCaption+(next?"   /   更新至 v"+game.PatchVersion:"   /   检查更新");
                if(serviceLabel.text!=text) { serviceLabel.text=text;serviceLabel.color=next?Sun:Paper; }
            }
            if(type==Page.Updates && transferLabel && game.PatchSize>0) {
                float ratio=(float)game.ReceivedBytes/game.PatchSize;
                transferBar.Set(ratio);
                transferLabel.text=SizeText(game.ReceivedBytes)+"   "+Mathf.FloorToInt(ratio*100)+"%";
            }
        }
    }
}
