using System;
using UnityEngine;
using UnityEngine.UI;
using static Ac.Remix.Art;

namespace Ac.Remix
{
    internal sealed partial class Overlay
    {
        RectTransform page;
        Text room, readyText, countdown, network;
        readonly Text[] seats = new Text[4];
        public void Show(RemixGame game, Page kind)
        {
            if (page) { page.gameObject.SetActive(false); UnityEngine.Object.Destroy(page.gameObject); }
            page=Rect(Root,kind.ToString(),0,0,1600,900);
            switch(kind)
            {
                case Page.Home: Home(game); break;
                case Page.Select: SelectMode(game); break;
                case Page.Network: Join(game); break;
                case Page.Connect:
                    Curtain("建立连接", game.Solo ? "正在启动本机专用服" : "正在联系房间服务器");
                    ActionButton(page,"取消",0,110,240,56,Coral,()=>game.Leave()); break;
                case Page.Lobby: Lobby(game); break;
                case Page.Load:
                    var map = Data.Maps[game.Link.State.Map];
                    Curtain(map.Name, map.Tip); break;
                case Page.Battle: HeadsUp(game); break;
                case Page.Cards: Draft(game); break;
                case Page.Vote: RouteVote(game); break;
                case Page.End: Results(game); break;
                case Page.Settings: Settings(game); break;
                case Page.Pause:
                    Curtain(game.Solo ? "暂停中" : "队友仍在战斗","ESC   返回战场");
                    ActionButton(page,"继续战斗",0,98,320,68,Sun,game.Resume,true);
                    ActionButton(page,"设置",0,191,320,58,C(0x343b5a),game.Settings);
                    ActionButton(page,"退出本局",0,275,320,58,Coral,()=>game.Leave()); break;
            }
            network=Label(page,"",0,-250,24,Sun,800,TextAnchor.MiddleCenter,false,2);
        }
        void Curtain(string title, string caption)
        {
            Panel(page,0,0,3600,2200,Alpha(Dark,.81f));
            Label(page,title,0,-125,64,Sun,1000,TextAnchor.MiddleCenter,false,3,true);
            Label(page,caption,0,-34,26,Paper);
        }
        void Home(RemixGame game)
        {
            Panel(page,-934,0,1390,2300,Alpha(Dark,.97f),330,.84f);
            Panel(page,-202,0,9,2300,Sun,330);
            Panel(page,-175,0,18,2300,Alpha(Dark,.86f),330);
            var brand=Rect(page,"Brand",-488,-200,560,280);
            brand.localRotation=Quaternion.Euler(0,0,6);
            Panel(brand,-86,-122,250,36,Coral,14);
            Label(brand,"A N G R Y   C H E N",-86,-123,17,Paper,360,TextAnchor.MiddleCenter,true);
            Label(brand,"陈 SIR",-35,-45,100,Coral,650,TextAnchor.MiddleCenter,false,7,true);
            Label(brand,"陈 SIR",-38,-55,100,Paper,650,TextAnchor.MiddleCenter,false,4,true);
            Label(brand,"疯羊大作战",-7,57,84,Coral,700,TextAnchor.MiddleCenter,false,6,true);
            Label(brand,"疯羊大作战",-10,48,84,Sun,700,TextAnchor.MiddleCenter,false,3,true);
            Panel(brand,16,116,397,8,Aqua,28);
            Panel(brand,192,129,63,6,Coral,24);
            Label(page,Summary(game),-509,0,21,Sub);
            ActionButton(page,"单人开战      ▶",-505,87,391,82,Sun,()=>game.Enter(true),true,35);
            ActionButton(page,"联机组队",-519,187,391,72,C(0x31476d),()=>game.Show(Page.Network),false,28);
            ActionButton(page,"选择行动",-486,273,275,57,C(0x303758),()=>game.Show(Page.Select),false,22);
            ActionButton(page,"退出",-703,273,104,57,C(0x242941),()=>Application.Quit(),false,22);
            ActionButton(page,"设置",-558,345,267,53,C(0x313b5f),game.Settings,false,21);
            Label(page,"V3    /    PROTOCOL  04",-587,398,16,Sub,450,TextAnchor.MiddleCenter,true);
            Panel(page,504,340,460,75,Dark,20);
            Panel(page,289,340,12,75,Coral,20);
            Label(page,"01   铁头领班",495,321,27,Sun,450,TextAnchor.MiddleCenter,false,0,true);
            Label(page,"闪避冲锋，骗它撞墙！",501,355,19,Paper);
            if (!string.IsNullOrEmpty(game.Error))
            {
                Panel(page,204,-377,997,66,Dark,20);
                Label(page,game.Error,204,-377,23,Sun);
            }
        }
        void Join(RemixGame game)
        {
            Panel(page,0,0,3400,2000,Alpha(Dark,.88f));
            Label(page,"联机组队",0,-339,56,Sun,800,TextAnchor.MiddleCenter,false,2,true);
            Label(page,"两边填入同一台专用服地址，再分享四位房码",0,-257,22,Sub);
            Label(page,"昵称",-290,-158,24,Paper);
            var nick=Field(page,game.Nick,85,-158,502,12);
            Label(page,"服务器",-290,-70,24,Paper);
            var server=Field(page,game.Address,85,-70,502,120);
            Label(page,"房码",-290,18,24,Paper);
            var code=Field(page,"",85,18,502,4); code.contentType=InputField.ContentType.IntegerNumber;
            var error=Label(page,"创建房间时房码留空",0,91,19,Sub);
            void Start(bool create) {
                int n=0;
                if (!create && (code.text.Length!=4 || !int.TryParse(code.text,out n) || n<1000))
                { error.text="请输入四位房码"; error.color=Sun; return; }
                game.Nick=nick.text; game.Address=server.text;
                game.Enter(false,n);
            }
            ActionButton(page,"创建房间",-180,180,315,75,Sun,()=>Start(true),true);
            ActionButton(page,"加入房间",180,180,315,75,Aqua,()=>Start(false),true);
            ActionButton(page,"返回",0,307,207,54,C(0x343b5a),()=>game.Show(Page.Home),false,22);
        }
        void Lobby(RemixGame game)
        {
            Panel(page,-503,0,827,2000,Alpha(Dark,.94f),180);
            Label(page,ModeNames[(int)game.Link.State.Mode],-440,-332,39,Paper);
            room=Label(page,"房码    "+game.Link.Code,-440,-254,45,Sun,800,TextAnchor.MiddleCenter,false,2,true);
            for (int i=0;i<4;i++)
            {
                Panel(page,-444,-139+i*73,505,59,C(0x303555),13);
                seats[i]=Label(page,"",-444,-139+i*73,22,Paper);
            }
            var button=ActionButton(page,"准备",-452,206,434,75,Aqua,()=>game.Press(Op.Ready,game.Link.Me.Ready ? 0:1),true);
            readyText=button.GetComponentInChildren<Text>();
            Label(page,"全员准备后自动出发",-458,276,21,Sub);
            ActionButton(page,"离开房间",-468,363,255,56,C(0x333953),()=>game.Leave(),false,22);
        }
        void Draft(RemixGame game)
        {
            Panel(page,0,0,3600,2000,Alpha(Dark,.91f));
            Label(page,"选一个强化",-5,-328,54,Paper,800,TextAnchor.MiddleCenter,false,2,true);
            countdown=Label(page,"",0,-250,22,Aqua);
            for (int i=0;i<3;i++)
            {
                int pick=i;
                var data=Data.Cards[game.Link.Me.Offer[i]];
                Color accent=i==0?Sun:i==1?Aqua:Coral;
                var card=Rect(page,"Card "+i,(i-1)*474,13,430,420);
                Panel(card,0,8,443,438,Dark,24);
                Panel(card,0,0,430,424,C(0x303958),24);
                Panel(card,10,-203,430,15,accent,1);
                Label(card,"0"+(i+1),-118,-127,60,accent,200,TextAnchor.MiddleCenter,true);
                Label(card,data[2],68,-119,23,Sub);
                Label(card,data[0],0,-39,37,Paper);
                Label(card,data[1],-1,37,18,Paper);
                ActionButton(card,"选择   "+(i+1),-6,129,288,62,accent,()=>game.Press(Op.Pick,pick),true);
            }
            Label(page,"每人独立选择  /  超时取第一张  /  下一战保留强化",0,331,23,Sub);
        }
        void Results(RemixGame game)
        {
            var s=game.Link.State;
            bool won=s.Result==Outcome.Victory || s.Result==Outcome.Evacuated;
            var reason=s.Result==Outcome.Evacuated?"成功撤离！":won?"行动成功！":s.Result==Outcome.Time?"时间耗尽":s.Result==Outcome.Lost?"未能完成目标":"全员倒下";
            Panel(page,0,0,3400,2300,Alpha(Dark,.9f));
            Label(page,reason,0,-326,65,won?Sun:Coral,1100,TextAnchor.MiddleCenter,false,3,true);
            Label(page,Data.Maps[s.Map].Name+(s.Mode==Mode.Endless?"   第 "+s.Wave+" 波":"")+"    /    "+TimeText(s.Played)+"    /    总分 "+s.Score,0,-236,23,Sub);
            string[] titles={"队员","击杀","伤害","命中率","救援"};
            for (int k=0;k<5;k++) Label(page,titles[k],(k-2)*216,-160,22,Sub);
            for (int i=0;i<4;i++)
            {
                var p=s.Players[i]; if (!p.Present) continue;
                Panel(page,0,-94+i*66,1115,57,i==game.Link.Slot?C(0x244f56):C(0x292e49),12);
                string[] values={p.Name,p.Kills.ToString(),p.Damage.ToString(),(100*p.Hits/Math.Max(1,p.Shots))+"%",p.Rescues.ToString()};
                for (int k=0;k<5;k++) Label(page,values[k],(k-2)*216,-94+i*66,23,Paper);
            }
            var button=ActionButton(page,"再来一局",-190,264,335,78,Sun,()=>game.Press(Op.Again,game.Link.Me.Ready?0:1),true);
            readyText=button.GetComponentInChildren<Text>();
            ActionButton(page,"返回主界面",190,264,335,78,C(0x343b5a),()=>game.Leave());
        }
        static string TimeText(int ticks)
        {
            int s=(ticks+Data.Hz-1)/Data.Hz;
            return (s/60).ToString("00")+":"+(s%60).ToString("00");
        }
        public void Refresh(RemixGame game, Page type, Camera view)
        {
            var link=game.Link;
            if(link==null || !link.Connected) return;
            var s=link.State;
            network.text=link.Resuming ? "连接中断，尝试恢复队伍…" : "";
            if (type==Page.Lobby)
            {
                for(int i=0;i<4;++i)
                {
                    var p=s.Players[i];
                    seats[i].text=!p.Present?"等待加入":(s.Host==i?"房主   ":"队员   ")+p.Name+"     "+
                        (!p.Online?"掉线":p.Ready?"已准备":"未准备");
                    seats[i].color=p.Present?(p.Ready?Aqua:Paper):Sub;
                }
                readyText.text=link.Me.Ready?"取消准备":"准备出发";
            }
            if (type==Page.Vote) ShowVotes(game);
            if (type==Page.Cards) {
                countdown.text=(link.Me.Choice>=0?"已选择，等待队友     ":"下一场战斗     ")+TimeText(s.Time);
                for(int i=0;i<3;++i) if(Input.GetKeyDown(KeyCode.Alpha1+i)) game.Press(Op.Pick,i);
            }
            if (type==Page.End) readyText.text=link.Me.Ready?"等待队友  ·  取消":"再来一局";
            if (type==Page.Battle) RefreshBattle(game,view);
        }
    }
}
