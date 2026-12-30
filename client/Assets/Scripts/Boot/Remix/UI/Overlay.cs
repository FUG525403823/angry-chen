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
        readonly Text[] seats = new Text[4], ranks = new Text[4], gearLines = new Text[4];
        readonly Emblem[] leaders = new Emblem[4], checks = new Emblem[4];
        Button lobbyGear,lobbyShop,readyButton,chooseRoom,backButton;
        Text lobbyHint,choiceHint,backText,resultHint;
        bool returning;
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
        readonly PanelInk[] chosen=new PanelInk[4];
        public void Show(RemixGame game, Page kind)
        {
            if (page) { page.gameObject.SetActive(false); UnityEngine.Object.Destroy(page.gameObject); }
            if(kind!=Page.Shop && (kind!=Page.Gear || game.GearTab==3 || game.GearTab==4)) Bench=null;
            page=Rect(Root,kind.ToString(),0,0,1600,900);
            switch(kind)
            {
                case Page.Home: Home(game); break;
                case Page.Shop: Shop(game); break;
                case Page.Gear: Gear(game); break;
                case Page.Heroes: Heroes(game); break;
                case Page.Feedback: FeedbackForm(game); break;
                case Page.Updates: UpdatePage(game); break;
                case Page.Library: Library(game); break;
                case Page.Select: SelectMode(game); break;
                case Page.Network: Join(game,false); break;
                case Page.Versus: Join(game,true); break;
                case Page.Connect:
                    Curtain("建立连接", game.Solo ? "正在启动本机专用服" : "正在联系房间服务器");
                    ActionButton(page,"取消",0,110,240,56,Coral,()=>game.Leave()); break;
                case Page.Lobby: if(game.Link.State.PvP) DuelLobby(game); else Lobby(game); break;
                case Page.Load:
                    if(game.Link.State.PvP) {
                        var s=game.Link.State;
                        Curtain(s.Court.Name,(game.Link.Me.Side==0?"红队":"蓝队")+"   /   "+s.SideSize+"v"+s.SideSize+
                            "   /   先拿 "+s.Limit+" 分获胜    ·    "+s.Court.Hint);
                        break;
                    }
                    var map = Data.Maps[game.Link.State.Map];
                    bool bossStage=game.Link.State.Goal==Goal.King || game.Link.State.Goal==Goal.Captain;
                    int bossIndex=game.Link.State.BossId;
                    var guide=Data.BossGuides[bossIndex];
                    Curtain(bossStage?Data.BossNames[bossIndex]:map.Name, bossStage?guide[0]+"   /   "+guide[1]:
                        map.Tip.Replace("按 E","按 "+game.Key(Bind.Use))); break;
                case Page.Battle: HeadsUp(game); break;
                case Page.Cards: Draft(game); break;
                case Page.Vote: RouteVote(game); break;
                case Page.End: if(game.Link.State.PvP) DuelResult(game); else Results(game); break;
                case Page.Settings: Settings(game); break;
                case Page.Pause:
                    Curtain(game.Solo ? "暂停中" : "队友仍在战斗","ESC   返回战场");
                    if(!game.Link.State.PvP) PictButton(page,Icon.Book,"本图首领攻略",0,24,320,53,Slate,game.CurrentGuide);
                    ActionButton(page,"继续战斗",0,98,320,68,Sun,game.Resume,true);
                    ActionButton(page,"设置",0,191,320,58,C(0x343b5a),game.Settings);
                    PictButton(page,Icon.Flag,"意见反馈",0,269,320,56,Slate,game.OpenFeedback,false,22);
                    ActionButton(page,"退出本局",0,349,320,57,Coral,()=>game.Leave()); break;
            }
            network=Label(page,"",0,-423,22,Sun,800,TextAnchor.MiddleCenter,false,2);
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
            PictButton(page,Icon.Play,"单人开战",-484,44,430,78,Sun,()=>game.Show(Page.Select),true,33);
            PictButton(page,Icon.Team,"联机组队",-612,142,207,72,C(0x31476d),()=>game.Show(Page.Network),false,25);
            PictButton(page,Icon.Crosshair,"多人对战",-389,142,207,72,Coral,()=>game.Show(Page.Versus),false,25);
            PictButton(page,Icon.Team,"角色",-669,234,132,64,Slate,game.OpenHeroes,false,23);
            PictButton(page,Icon.Rifle,"整备",-520,234,132,64,Slate,()=>game.Show(Page.Gear),false,23);
            PictButton(page,Icon.Shop,"商城",-371,234,132,64,Aqua,game.OpenShop,true,23);
            PictButton(page,Icon.Book,"档案",-662,324,167,55,Slate,()=>game.Show(Page.Library));
            PictButton(page,Icon.Gear,"设置",-472,324,167,55,Slate,game.Settings);
            var exit=ActionButton(page,"",-342,324,59,55,Slate,()=>Application.Quit());
            Mark(exit.transform,Icon.Exit,0,0,28,Paper);
            ServiceButtons(game);
            if(game.SaveWarning) Label(page,"档案保存失败",-507,407,19,Coral);
            else if(game.StandalonePreview) Label(page,"独立预览存档   ·   与正式版进度分开保存",-507,391,18,Sub);
            if (!string.IsNullOrEmpty(game.Error))
            {
                Panel(page,204,-377,997,66,Dark,20);
                Label(page,game.Error,204,-377,23,Sun);
            }
        }
        void Join(RemixGame game,bool versus)
        {
            Panel(page,0,0,3400,2000,Alpha(Dark,.88f));
            Panel(page,0,-46,846,604,Alpha(Dark,.94f),24);
            Panel(page,0,-349,645,8,Sun,4);
            Mark(page,versus?Icon.Crosshair:Icon.Team,-123,-264,60,versus?Coral:Aqua);
            Label(page,versus?"多人对战":"联机组队",44,-264,53,Paper,420,TextAnchor.MiddleCenter,false,2,true);
            if(versus) Label(page,"团队击杀赛    /    1v1 至 4v4    /    全职业开放",0,-206,20,Sub);
            var nick=Field(page,game.Nick,85,-141,502,12);
            Label(page,"昵称",-290,-141,24,Paper);
            const float row=-51;
            Label(page,"房码",-290,row,24,Paper);
            var code=joinCode=Field(page,"",9,row,350,4);
            code.contentType=InputField.ContentType.IntegerNumber;
            string hint=!game.Online?"局域网直连":game.StandalonePreview?
                "预览版需要同版本服务器，无法加入旧版房间":"加入房间时填写四位房码";
            var error=Label(page,hint,0,row+75,20,Sub);
            ActionButton(page,"粘贴",270,row,127,55,Slate,()=>{
                var value=(GUIUtility.systemCopyBuffer??"").Trim();
                if(value.Length==4 && int.TryParse(value,out int digits) && digits>=1000) {
                    code.text=value;
                    error.text="";
                } else {
                    error.text="剪贴板中没有四位房码";error.color=Sun;
                }
            },false,21);
            void Start(bool create) {
                int n=0;
                if (!create && (code.text.Length!=4 || !int.TryParse(code.text,out n) || n<1000))
                { error.text="请输入四位房码"; error.color=Sun; return; }
                game.Nick=Session.DisplayName(nick.text);
                game.Enter(false,n);
            }
            joinCreate=ActionButton(page,"创建房间",-180,row+166,315,75,Sun,()=>Start(true),true);
            joinExisting=ActionButton(page,"加入房间",180,row+166,315,75,Aqua,()=>Start(false),true);
            if(versus) Label(page,"对战不计入合作进度，仅保留角色外观",0,207,19,Sub);
            ActionButton(page,"返回",0,row+380,207,54,C(0x343b5a),()=>game.Show(Page.Home),false,22);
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
            string place=state.Mode==Mode.Tour?"路线投票":Data.Maps[state.Map].Name;
            if(state.Mode==Mode.Challenge) place=Data.BossNames[state.BossId]+"  ·  "+place;
            Mark(page,TaskIcon[(int)state.Mode],-674,-361,49,Aqua);
            Label(page,ModeNames[(int)state.Mode],-498,-363,39,Paper,268,TextAnchor.MiddleLeft,false,1,true);
            chooseRoom=ActionButton(page,"关卡与难度",-295,-358,199,55,Sun,()=>game.Show(Page.Select),true,21);
            choiceHint=Label(page,"房主选关",-295,-357,20,Sub,209);
            Label(page,place+"    /    "+Difficulties[state.Difficulty],-440,-301,22,Sub,499,TextAnchor.MiddleLeft);
            room=Label(page,"房码  "+game.Link.Code,-535,-225,42,Sun,330,TextAnchor.MiddleCenter,false,2,true);
            Text copied=null;
            var copy=ActionButton(page,"复制",-293,-225,152,50,Slate,()=>{
                GUIUtility.systemCopyBuffer=game.Link.Code.ToString();
                copied.text="已复制";
            },false,21);
            copied=copy.GetComponentInChildren<Text>();
            for (int i=0;i<4;i++)
            {
                var row=Panel(page,-444,-139+i*73,505,59,i==game.Link.Slot?C(0x215369):Slate,13).transform;
                leaders[i]=Mark(row,Icon.Team,-207,0,32,Sun);
                seats[i]=Nameplate(row,-62,-11,225,20);
                ranks[i]=Label(row,"",116,-11,16,Sub,154);
                gearLines[i]=Nameplate(row,8,14,367,15);
                checks[i]=Mark(row,Icon.Clock,209,0,30,Sub);
            }
            readyButton=ActionButton(page,"准备",-452,206,434,75,Aqua,()=>game.Press(Op.Ready,game.Link.Me.Ready ? 0:1),true);
            readyText=readyButton.GetComponentInChildren<Text>();
            lobbyHint=Label(page,"全员准备后自动出发",-458,276,21,Sub);
            lobbyGear=ActionButton(page,"角色与整备",-621,363,165,56,Slate,()=>{if(!game.Link.Me.Ready)game.Show(Page.Gear);},false,21);
            lobbyShop=ActionButton(page,"商城",-468,363,106,56,Aqua,game.OpenShop,true,21);
            ActionButton(page,"离开房间",-324,363,143,56,Slate,()=>game.Leave(),false,21);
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
            PictButton(page,Icon.Flag,"意见反馈",-71,-349,182,52,Slate,game.OpenFeedback,false,21);
            Mark(page,Icon.Clock,140,-348,41,Sub);
            Digits(page,TimeText(s.Played),269,-354,37,Paper,211);
            Mark(page,Icon.Star,492,-355,53,Sun);
            Digits(page,s.Score.ToString(),627,-360,46,Sun,233);
            bool bossFight=s.Goal==Goal.Captain || s.Goal==Goal.King;
            Picture(page,game,bossFight?RemixGame.EncounterPhoto(s.Map,s.BossId):s.Map,-421,-114,598,303,19);
            Panel(page,-422,-6,574,47,Alpha(Dark,.94f),9);
            Mark(page,Icon.Coin,-671,-7,32,Sun);
            Label(page,"牧场币   +"+game.EarnedCoins,-541,-8,23,Sun,207,TextAnchor.MiddleLeft);
            Label(page,"余额   "+game.Record.coins,-292,-7,20,Paper,258,TextAnchor.MiddleRight);
            Panel(page,-423,62,601,82,Slate,9);
            Label(page,BuildName(me),-425,79,18,SchoolColor(me.Primary),558);
            string name=Data.Maps[s.Map].Name;
            if(s.Mode==Mode.Challenge) name=Data.BossNames[s.BossId]+"    /    "+name;
            if(s.Mode==Mode.Tour) {
                name="";
                for(int i=0;i<=s.Stage/2 && i<3;i++) {
                    if(i>0) name+="  /  ";
                    name+=Data.Maps[i+3*((s.Route>>i)&1)].Name;
                }
            }
            Label(page,name,-425,44,21,Paper,558);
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
            int cards=Career.Count((int)me.Cards);
            bool compact=cards+Career.Count(me.Relics)>11;
            int n=0,total=1+(compact?4:cards)+Career.Count(me.Relics);
            float itemWidth=Mathf.Min(154,1400f/total);
            void Item(string title,Icon shape,Color accent) {
                float x=(n++-(total-1)*.5f)*itemWidth;
                Mark(page,shape,x,174,38,accent);
                Label(page,title,x,221,17,Paper,itemWidth);
            }
            Item(Data.Tools[me.Tool][0],me.Tool==0?Icon.Med:me.Tool==1?Icon.Snow:Icon.Crate,Aqua);
            if(compact) {
                for(int i=0;i<4;++i) Item(Data.Schools[i][0]+" "+me.Count(i),schoolIcons[i],SchoolColor(i));
            } else for(int i=0;i<Data.Cards.Length;++i)
                if((me.Cards&(1u<<i))!=0) Item(Data.Cards[i][0],CardMarks[i],GroupColor(i));
            for(int i=0;i<Data.Relics.Length;++i)
                if((me.Relics&(1<<i))!=0) Item(Data.Relics[i][0],RelicMarks[i],Sun);
            string reward=me.Bonus>0?ContractText(me.Role,me.Contract)+"   +"+me.Bonus:"";
            if(game.NewUnlocks!=0) {
                string names="";
                for(int j=1;j<6;j++) if((game.NewUnlocks&(1<<j))!=0) names+="   "+Career.Coats[j];
                Label(page,"解锁涂装"+names,-397,329,21,Aqua,616,TextAnchor.MiddleLeft);
            }
            if(game.HeroRewards.Length>0)
                Label(page,"已解锁  "+game.HeroRewards+"   ·   下一局可用",-415,281,22,Sun,616,TextAnchor.MiddleLeft);
            if(game.SaveWarning) reward="档案保存失败";
            Label(page,reward,-395,game.NewUnlocks!=0?366:349,22,game.SaveWarning?Coral:Sun,620,TextAnchor.MiddleLeft);
            returning=false;
            readyButton=ActionButton(page,"再来一局",578,349,279,70,Sun,
                ()=>game.Press(Op.Again,game.Link.Me.Ready?0:returning?2:1),true);
            readyText=readyButton.GetComponentInChildren<Text>();
            resultHint=Label(page,"",352,278,20,Sub,729);
            if(!game.Solo) {
                backButton=ActionButton(page,"返回房间",278,349,247,62,Slate,
                    ()=>game.Press(Op.Again,2),false,23);
                backText=backButton.GetComponentInChildren<Text>();
            }
            ActionButton(page,game.Solo?"主菜单":"离开队伍",game.Solo?233:22,349,game.Solo?277:200,62,
                Slate,()=>game.Leave(),false,22);
        }
        static string TimeText(int ticks)
        {
            int s=(ticks+Data.Hz-1)/Data.Hz;
            return (s/60).ToString("00")+":"+(s%60).ToString("00");
        }
        public void Refresh(RemixGame game, Page type, Camera view)
        {
            RefreshService(game,type);
            var link=game.Link;
            if(link==null || !link.Connected) return;
            var s=link.State;
            network.text=link.Resuming ? "连接中断，尝试恢复队伍…" : "";
            bool busy=link.Resuming || link.Pending;
            if(s.PvP && type==Page.Lobby) {RefreshDuelLobby(game,busy);return;}
            if(type==Page.Select) applySelection.interactable=game.CanEditRoom;
            if (type==Page.Lobby)
            {
                int online=0,present=0;
                for(int i=0;i<4;++i)
                {
                    var p=s.Players[i];
                    if(p.Present) ++present;
                    if(p.Present && p.Online) ++online;
                    leaders[i].Shape=s.Host==i?Icon.Crown:Icon.Team;
                    leaders[i].color=s.Host==i?Sun:p.Online?Aqua:Sub;
                    seats[i].text=p.Present?p.Name:"等待加入";
                    seats[i].color=p.Online?Paper:Sub;
                    ranks[i].text=!p.Present?"":p.Online?Career.Titles[p.Title]:"重连中";
                    var role=Data.Roles[p.Role];
                    gearLines[i].text=!p.Present?"":role[0]+"  ·  "+p.Kit.Weapon(p.Role,1).Name+
                        "  /  "+p.Kit.Weapon(p.Role,2).Name+"  /  "+Data.Tools[p.Tool][0];
                    gearLines[i].color=p.Online?Aqua:Sub;
                    checks[i].gameObject.SetActive(p.Present);
                    checks[i].Shape=p.Online && p.Ready?Icon.Tick:Icon.Clock;
                    checks[i].color=p.Online && p.Ready?Aqua:Sub;
                }
                bool owner=s.Host==link.Slot;
                chooseRoom.transform.parent.gameObject.SetActive(owner);
                choiceHint.gameObject.SetActive(!owner);
                chooseRoom.interactable=game.CanEditRoom;
                lobbyGear.interactable=lobbyShop.interactable=!link.Me.Ready && !busy;
                bool waiting=!game.Solo && !link.Me.Ready && online<2;
                readyButton.interactable=!waiting && !busy;
                readyText.text=waiting?"等待队友":link.Me.Ready?"取消准备":"准备出发";
                lobbyHint.text=online<present?"等待队友重新连接":waiting?"把房码发给队友":
                    owner && link.Me.Ready?"取消准备后可重新选关":"全员准备后自动出发";
            }
            if (type==Page.Vote) ShowVotes(game);
            if (type==Page.Cards) {
                bool opening=s.Phase==Phase.Opening;
                countdown.text=link.Me.Choice>=0?"已锁定   ·   等待队友 "+(s.Time>0?TimeText(s.Time):""):
                    s.Time==0?(opening?"不限时   ·   按 1–4 或点击选择":"不限时   ·   按 1–3 或点击选择"):
                    opening?"超时自动选择角色推荐   "+TimeText(s.Time):"按 1–3 或点击选择   ·   超时自动选第一张   "+TimeText(s.Time);
                for(int i=0;i<(opening?4:3);++i) {
                    chosen[i].gameObject.SetActive(link.Me.Choice==i);
                    if(!game.Testing && link.Me.Choice<0 && Input.GetKeyDown(KeyCode.Alpha1+i)) game.Press(Op.Pick,i);
                }
            }
            if (type==Page.End) {
                if(s.PvP) board.Render(link);
                readyButton.interactable=!busy;
                readyText.text=link.Me.Ready?"取消确认":"再来一局";
                if(!game.Solo) {
                    int count=0,confirmed=0;
                    bool back=s.PvP && !s.Balanced,missing=false;
                    foreach(var p in s.Players) if(p.Present) {
                        count++;
                        missing|=!p.Online;
                        back|=p.BackToLobby;
                        if(p.Online && p.Ready) ++confirmed;
                    }
                    backButton.interactable=!busy && !link.Me.BackToLobby;
                    backText.text=link.Me.BackToLobby?"已选回房":"返回房间";
                    returning=back;
                    if(back && !link.Me.Ready) readyText.text="确认回房";
                    resultHint.text=missing?"等待队友重新连接":confirmed==0?"":confirmed+" / "+count+"   "+
                        (back?"全员确认后返回房间":"全员确认后再来一局");
                }
            }
            if (type==Page.Battle) RefreshBattle(game,view);
        }
    }
}
