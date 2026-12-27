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
        readonly Text[] seats = new Text[4], ranks = new Text[4];
        readonly Emblem[] leaders = new Emblem[4], checks = new Emblem[4];
        Button lobbyGear,readyButton;
        Text lobbyHint;
        InputField joinCode;
        Button joinCreate,joinExisting;
        static Text Nameplate(Transform parent,float x,float y,float width,int size) {
            var line=Label(parent,"",x,y,size,Paper,width,TextAnchor.MiddleLeft);
            line.horizontalOverflow=HorizontalWrapMode.Wrap;
            line.verticalOverflow=VerticalWrapMode.Truncate;
            line.resizeTextForBestFit=true;
            line.resizeTextMinSize=12;
            line.resizeTextMaxSize=size;
            return line;
        }
        readonly PanelInk[] chosen=new PanelInk[3];
        public void Show(RemixGame game, Page kind)
        {
            if (page) { page.gameObject.SetActive(false); UnityEngine.Object.Destroy(page.gameObject); }
            if(kind!=Page.Gear || (game.GearTab==3 || game.GearTab==4)) Bench=null;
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
                    Curtain(map.Name, map.Tip.Replace("按 E","按 "+game.Key(Bind.Use))); break;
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
            var nick=Field(page,game.Nick,85,-158,502,12);
            Label(page,"昵称",-290,-158,24,Paper);
            if(game.Invitation!=null) {
                void Select(bool friends) {
                    if(game.Friends==friends) return;
                    game.Nick=Session.DisplayName(nick.text);
                    game.Friends=friends;
                    game.Show(Page.Network);
                }
                ActionButton(page,"好友服",-170,-252,293,56,game.Friends?Sun:Slate,()=>Select(true),game.Friends,23);
                ActionButton(page,"局域网",170,-252,293,56,game.Friends?Slate:Sun,()=>Select(false),!game.Friends,23);
            } else Label(page,"使用同一个局域网服务器",0,-257,22,Sub);
            InputField server=null;
            if(!game.Friends) {
                Label(page,"服务器",-290,-70,24,Paper);
                server=Field(page,game.Address,85,-70,502,120);
            }
            float row=game.Friends?-70:18;
            Label(page,"房码",-290,row,24,Paper);
            var code=joinCode=Field(page,"",game.Friends?9:85,row,game.Friends?350:502,4);
            code.contentType=InputField.ContentType.IntegerNumber;
            if(game.Friends) ActionButton(page,"粘贴",270,row,127,55,Slate,()=>{
                var value=(GUIUtility.systemCopyBuffer??"").Trim();
                if(value.Length==4 && int.TryParse(value,out int digits) && digits>=1000) code.text=value;
            },false,21);
            var error=Label(page,"创建房间时房码留空",0,row+76,20,Sub);
            void Start(bool create) {
                int n=0;
                if (!create && (code.text.Length!=4 || !int.TryParse(code.text,out n) || n<1000))
                { error.text="请输入四位房码"; error.color=Sun; return; }
                game.Nick=Session.DisplayName(nick.text);
                if(server) game.Address=server.text.Trim();
                game.Enter(false,n);
            }
            joinCreate=ActionButton(page,"创建房间",-180,row+166,315,75,Sun,()=>Start(true),true);
            joinExisting=ActionButton(page,"加入房间",180,row+166,315,75,Aqua,()=>Start(false),true);
            ActionButton(page,"返回",0,row+290,207,54,C(0x343b5a),()=>game.Show(Page.Home),false,22);
        }
        public void SubmitPartyProof(int code)
        {
            if(code>0) joinCode.text=code.ToString();
            (code==0?joinCreate:joinExisting).onClick.Invoke();
        }
        void Lobby(RemixGame game)
        {
            Panel(page,-503,0,827,2000,Alpha(Dark,.94f),180);
            var state=game.Link.State;
            Label(page,ModeNames[(int)state.Mode],-440,-358,39,Paper);
            string place=state.Mode==Mode.Tour?"路线投票":Data.Maps[state.Map].Name;
            Label(page,place+"    /    "+Difficulties[state.Difficulty],-440,-307,21,Sub);
            room=Label(page,"房码  "+game.Link.Code,-523,-238,44,Sun,330,TextAnchor.MiddleCenter,false,2,true);
            Text copied=null;
            var copy=ActionButton(page,"复制",-293,-237,152,50,Slate,()=>{
                GUIUtility.systemCopyBuffer=game.Link.Code.ToString();
                copied.text="已复制";
            },false,21);
            copied=copy.GetComponentInChildren<Text>();
            for (int i=0;i<4;i++)
            {
                var row=Panel(page,-444,-139+i*73,505,59,i==game.Link.Slot?C(0x215369):Slate,13).transform;
                leaders[i]=Mark(row,Icon.Team,-207,0,32,Sun);
                seats[i]=Nameplate(row,-57,0,226,23);
                ranks[i]=Label(row,"",113,0,18,Sub,132);
                checks[i]=Mark(row,Icon.Clock,209,0,30,Sub);
            }
            readyButton=ActionButton(page,"准备",-452,206,434,75,Aqua,()=>game.Press(Op.Ready,game.Link.Me.Ready ? 0:1),true);
            readyText=readyButton.GetComponentInChildren<Text>();
            lobbyHint=Label(page,"全员准备后自动出发",-458,276,21,Sub);
            lobbyGear=ActionButton(page,"整备",-581,363,203,56,Slate,()=>{if(!game.Link.Me.Ready)game.Show(Page.Gear);},false,22);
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
            var me=game.Link.Me;
            bool won=s.Result==Outcome.Victory || s.Result==Outcome.Evacuated;
            var reason=s.Result==Outcome.Evacuated?"成功撤离":won?"行动成功":s.Result==Outcome.Time?"时间耗尽":
                s.Result==Outcome.Lost?"目标丢失":"全员倒下";
            var ink=won?Sun:Coral;
            Panel(page,0,0,3400,2300,Alpha(Dark,.955f));
            Mark(page,won?Icon.Crown:Icon.ShieldBreak,-663,-355,78,ink);
            Label(page,reason,-374,-358,59,ink,451,TextAnchor.MiddleLeft,false,3,true);
            Mark(page,Icon.Clock,140,-348,41,Sub);
            Digits(page,TimeText(s.Played),269,-354,37,Paper,211);
            Mark(page,Icon.Star,492,-355,53,Sun);
            Digits(page,s.Score.ToString(),627,-360,46,Sun,233);
            Picture(page,game,s.Map,-421,-114,598,303,19);
            Panel(page,-423,62,601,82,Slate,9);
            string name=Data.Maps[s.Map].Name;
            if(s.Mode==Mode.Tour) {
                name="";
                for(int i=0;i<=s.Stage/2 && i<3;i++) {
                    if(i>0) name+="  /  ";
                    name+=Data.Maps[i+3*((s.Route>>i)&1)].Name;
                }
            }
            Label(page,name,-425,62,21,Paper,558);
            Panel(page,-581,-228,244,47,Alpha(Dark,.9f),9);
            Label(page,s.Mode==Mode.Endless?"已完成  "+Math.Max(0,s.Wave-1)+" 波":ModeNames[(int)s.Mode]+
                "  ·  "+Difficulties[s.Difficulty],-581,-228,20,Paper,227);
            Icon[] marks={Icon.Skull,Icon.Bolt,Icon.Crosshair,Icon.Med};
            string[] titles={"击杀","伤害","命中率","救援"};
            string[] Numbers(Player p) => new[] {p.Kills.ToString(),p.Damage.ToString(),
                100L*p.Hits/Math.Max(1,p.Shots)+"%",p.Rescues.ToString()};
            if(s.Team==1) {
                var values=Numbers(me);
                for(int i=0;i<4;i++) {
                    int x=141+i%2*394, y=-185+i/2*198;
                    Panel(page,x,y,368,171,C(0x283553),14);
                    Mark(page,marks[i],x-124,y-39,37,Aqua);
                    Label(page,titles[i],x+23,y-37,21,Sub);
                    Digits(page,values[i],x,y+23,54,Paper,313);
                }
            } else {
                for(int k=0;k<4;++k) {
                    Mark(page,marks[k],211+k*139,-239,28,Aqua);
                    Label(page,titles[k],272+k*139,-239,18,Paper);
                }
                for(int i=0;i<4;i++) {
                    var p=s.Players[i];if(!p.Present) continue;
                    int y=-160+i*75;
                    Panel(page,332,y,775,64,i==game.Link.Slot?C(0x245568):Slate,11);
                    var nickname=Label(page,p.Name,64,y,20,Paper,204);
                    nickname.horizontalOverflow=HorizontalWrapMode.Wrap;
                    nickname.resizeTextForBestFit=true;nickname.resizeTextMinSize=13;nickname.resizeTextMaxSize=20;
                    var values=Numbers(p);
                    for(int k=0;k<4;k++) Digits(page,values[k],243+k*139,y-3,24,Paper,134);
                }
            }
            Panel(page,0,197,1442,102,C(0x232d47),10);
            int n=0,total=1+Career.Count((int)me.Cards)+Career.Count(me.Relics);
            float itemWidth=Mathf.Min(154,1400f/total);
            void Item(string title,Icon shape,Color accent) {
                float x=(n++-(total-1)*.5f)*itemWidth;
                Mark(page,shape,x,174,38,accent);
                Label(page,title,x,221,17,Paper,itemWidth);
            }
            Item(Data.Tools[me.Tool][0],me.Tool==0?Icon.Med:me.Tool==1?Icon.Snow:Icon.Crate,Aqua);
            for(int i=0;i<Data.Cards.Length;++i)
                if((me.Cards&(1u<<i))!=0) Item(Data.Cards[i][0],CardMarks[i],GroupColor(i));
            for(int i=0;i<Data.Relics.Length;++i)
                if((me.Relics&(1<<i))!=0) Item(Data.Relics[i][0],RelicMarks[i],Sun);
            string reward=me.Bonus>0?Data.Contracts[me.Contract][0]+"   +"+me.Bonus:"";
            if(game.NewUnlocks!=0) {
                string names="";
                for(int j=1;j<6;j++) if((game.NewUnlocks&(1<<j))!=0) names+="   "+Career.Coats[j];
                Label(page,"解锁涂装"+names,-397,329,21,Aqua,616,TextAnchor.MiddleLeft);
            }
            if(game.SaveWarning) reward="档案保存失败";
            Label(page,reward,-395,game.NewUnlocks!=0?366:349,22,game.SaveWarning?Coral:Sun,620,TextAnchor.MiddleLeft);
            var button=ActionButton(page,"再来一局",537,349,366,78,Sun,()=>game.Press(Op.Again,game.Link.Me.Ready?0:1),true);
            readyText=button.GetComponentInChildren<Text>();
            ActionButton(page,"返回",165,349,279,62,Slate,()=>game.Leave(),false,23);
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
                int online=0;
                for(int i=0;i<4;++i)
                {
                    var p=s.Players[i];
                    if(p.Present && p.Online) ++online;
                    leaders[i].Shape=s.Host==i?Icon.Crown:Icon.Team;
                    leaders[i].color=s.Host==i?Sun:p.Online?Aqua:Sub;
                    seats[i].text=p.Present?p.Name:"等待加入";
                    seats[i].color=p.Online?Paper:Sub;
                    ranks[i].text=!p.Present?"":p.Online?Career.Titles[p.Title]:"重连中";
                    checks[i].gameObject.SetActive(p.Present);
                    checks[i].Shape=p.Online && p.Ready?Icon.Tick:Icon.Clock;
                    checks[i].color=p.Online && p.Ready?Aqua:Sub;
                }
                lobbyGear.interactable=!link.Me.Ready;
                bool waiting=game.Friends && !game.Solo && !link.Me.Ready && online<2;
                readyButton.interactable=!waiting;
                readyText.text=waiting?"等待队友":link.Me.Ready?"取消准备":"准备出发";
                lobbyHint.text=waiting?"把房码发给队友":"全员准备后自动出发";
            }
            if (type==Page.Vote) ShowVotes(game);
            if (type==Page.Cards) {
                countdown.text=(link.Me.Choice>=0?"等待队友    ":"")+TimeText(s.Time);
                for(int i=0;i<3;++i) {
                    chosen[i].gameObject.SetActive(link.Me.Choice==i);
                    if(!game.Testing && Input.GetKeyDown(KeyCode.Alpha1+i)) game.Press(Op.Pick,i);
                }
            }
            if (type==Page.End) readyText.text=link.Me.Ready?"等待队友  ·  取消":"再来一局";
            if (type==Page.Battle) RefreshBattle(game,view);
        }
    }
}
