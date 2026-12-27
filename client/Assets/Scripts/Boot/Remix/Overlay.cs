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
        readonly PanelInk[] chosen=new PanelInk[3];
        public void Show(RemixGame game, Page kind)
        {
            if (page) { page.gameObject.SetActive(false); UnityEngine.Object.Destroy(page.gameObject); }
            page=Rect(Root,kind.ToString(),0,0,1600,900);
            switch(kind)
            {
                case Page.Home: Home(game); break;
                case Page.Gear: Gear(game); break;
                case Page.Library: Library(game); break;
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
            Mark(brand,Icon.Spark,-236,-103,47,Sun);
            Mark(brand,Icon.Spark,-200,-137,23,Aqua);
            Mark(brand,Icon.Spark,177,9,37,Coral);
            Label(brand,"陈sir",-82,-55,119,Coral,544,TextAnchor.MiddleCenter,false,8,true);
            Label(brand,"陈sir",-86,-64,119,Paper,544,TextAnchor.MiddleCenter,false,4,true);
            var vs=Rect(brand,"Vs",124,-49,110,90);
            vs.localRotation=Quaternion.Euler(0,0,-13);
            Panel(vs,0,5,118,84,Dark,22);
            Panel(vs,0,0,106,76,Coral,22);
            Digits(vs,"Vs",0,-7,62,Paper,171,TextAnchor.MiddleCenter,4);
            Label(brand,"羊问界",-31,64,119,Coral,561,TextAnchor.MiddleCenter,false,9,true);
            Label(brand,"羊问界",-34,54,119,Sun,561,TextAnchor.MiddleCenter,false,4,true);
            Panel(brand,-22,148,341,8,Aqua,28);
            Panel(brand,115,159,63,6,Coral,24);
            Label(page,Summary(game),-499,-3,20,Paper,551,TextAnchor.MiddleCenter,false,1);
            PictButton(page,Icon.Play,"单人开战",-493,80,430,78,Sun,()=>game.Enter(true),true,33);
            PictButton(page,Icon.Team,"联机组队",-509,176,430,70,C(0x31476d),()=>game.Show(Page.Network),false,28);
            PictButton(page,Icon.Map,"行动",-639,263,199,58,Slate,()=>game.Show(Page.Select));
            PictButton(page,Icon.Rifle,"整备",-409,263,199,58,Slate,()=>game.Show(Page.Gear));
            PictButton(page,Icon.Book,"档案",-655,343,167,55,Slate,()=>game.Show(Page.Library));
            PictButton(page,Icon.Gear,"设置",-465,343,167,55,Slate,game.Settings);
            var exit=ActionButton(page,"",-335,343,59,55,Slate,()=>Application.Quit());
            Mark(exit.transform,Icon.Exit,0,0,28,Paper);
            if(game.SaveWarning) Label(page,"档案保存失败",-507,407,19,Coral);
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
            ActionButton(page,"整备",-581,363,203,56,Slate,()=>{if(!game.Link.Me.Ready)game.Show(Page.Gear);},false,22);
            ActionButton(page,"离开房间",-354,363,203,56,Slate,()=>game.Leave(),false,22);
        }
        void Draft(RemixGame game)
        {
            Panel(page,0,0,3600,2000,Alpha(Dark,.91f));
            Label(page,"选择强化",-5,-345,54,Paper,800,TextAnchor.MiddleCenter,false,2,true);
            countdown=Label(page,"",0,-250,22,Aqua);
            for (int i=0;i<3;i++)
            {
                int pick=i;
                int id=game.Link.Me.Offer[i];
                var data=Data.Cards[id];
                Color accent=GroupColor(id);
                var card=Rect(page,"Card "+i,(i-1)*477,19,434,470);
                var face=ActionButton(card,"",0,0,434,467,C(0x293653),()=>game.Press(Op.Pick,pick));
                var front=face.transform;
                Panel(front,4,-118,431,222,Alpha(accent,.20f),8,.19f);
                Panel(front,8,-232,434,8,accent,2);
                Mark(front,Icon.Spark,0,-108,245,Alpha(accent,.10f));
                Mark(front,CardMarks[id],0,-102,122,accent);
                Mark(front,Icon.Spark,-101,-67,32,accent);
                Mark(front,Icon.Spark,89,-142,22,Paper);
                Label(front,data[2],117,-193,18,accent);
                Label(front,data[0],0,32,35,Paper);
                Label(front,data[1],-1,91,19,Paper);
                Panel(front,-4,171,148,50,accent,14);
                Digits(front,(i+1).ToString(),-4,168,29,Dark,113,TextAnchor.MiddleCenter,0);
                chosen[i]=Panel(front,0,216,406,6,accent,7);
            }
            int relic=game.Link.Me.LastRelic;
            if(relic>=0) Label(page,Data.Relics[relic][0]+"   ·   "+Data.Relics[relic][1],0,331,24,Sun);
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
            var me=game.Link.Me;
            if(game.NewUnlocks!=0) {
                string names="";
                for(int j=1;j<6;j++) if((game.NewUnlocks&(1<<j))!=0) names+="   "+Career.Coats[j];
                Label(page,"解锁涂装"+names,0,169,23,Aqua);
            } else if(me.Bonus>0) Label(page,"契约奖励  +"+me.Bonus,0,169,22,Sun);
            if (game.SaveWarning) Label(page,"档案保存失败",0,372,20,Coral);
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
                    seats[i].text=!p.Present?"等待加入":(s.Host==i?"房主   ":"")+Career.Titles[p.Title]+"  "+p.Name+"     "+
                        (!p.Online?"掉线":p.Ready?"已准备":"未准备");
                    seats[i].color=p.Present?(p.Ready?Aqua:Paper):Sub;
                }
                readyText.text=link.Me.Ready?"取消准备":"准备出发";
            }
            if (type==Page.Vote) ShowVotes(game);
            if (type==Page.Cards) {
                countdown.text=(link.Me.Choice>=0?"等待队友    ":"")+TimeText(s.Time);
                for(int i=0;i<3;++i) {
                    chosen[i].gameObject.SetActive(link.Me.Choice==i);
                    if(Input.GetKeyDown(KeyCode.Alpha1+i)) game.Press(Op.Pick,i);
                }
            }
            if (type==Page.End) readyText.text=link.Me.Ready?"等待队友  ·  取消":"再来一局";
            if (type==Page.Battle) RefreshBattle(game,view);
        }
    }
}
