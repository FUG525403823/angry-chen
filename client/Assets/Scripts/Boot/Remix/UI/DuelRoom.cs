using UnityEngine;
using UnityEngine.UI;
using static Ac.Remix.Art;

namespace Ac.Remix
{
    internal sealed partial class Overlay
    {
        static readonly Color RedInk=C(0xff6559),BlueInk=C(0x59baff);
        static Color SideColor(int side)=>side==0?RedInk:BlueInk;
        static string SideText(int side)=>side==0?"红队":"蓝队";
        static readonly string[] DuelSkills={"交叉火力","移动壁垒","断空斩","鹰眼点名"};
        static readonly string[] DuelTips={
            "补满弹匣，加快射速。交替切枪，首发增伤。",
            "稳定枪口，给附近队友和自己补充护盾，最多 30 点。",
            "打出直线剑气，强化连斩和重锤。正面弹反可反击近战。",
            "标出视野内敌人的最后位置。开镜移动更快。"
        };
        static readonly Icon[] DuelIcons={Icon.Rifle,Icon.Shield,Icon.Blade,Icon.Crosshair};
        readonly Text[] duelSeat=new Text[8],duelRole=new Text[8],duelFlag=new Text[8],dealLabel=new Text[8];
        readonly PanelInk[] duelLane=new PanelInk[8];
        readonly Emblem[] duelLeader=new Emblem[8];
        readonly Button[] offers=new Button[8],picks=new Button[4],courtPick=new Button[2];
        readonly Text[] pickName=new Text[4],teamNumbers=new Text[2];
        readonly int[] order=new int[8];
        Button switchSide;
        Text switchText,duelTip,duelRule,duelMap;
        void DuelLobby(RemixGame game)
        {
            Panel(page,0,0,3600,2200,Alpha(Dark,.95f));
            Mark(page,Icon.Crosshair,-677,-370,59,Coral);
            Label(page,"团队击杀赛",-452,-374,45,Paper,350,TextAnchor.MiddleLeft,false,1,true);
            Label(page,"房码",-112,-370,22,Sub,100);
            Digits(page,game.Link.Code.ToString(),23,-373,42,Sun,200);
            Text copyText=null;
            var copy=ActionButton(page,"复制",188,-369,116,44,Slate,()=>{
                GUIUtility.systemCopyBuffer=game.Link.Code.ToString();
                copyText.text="已复制";
            },false,19);
            copyText=copy.GetComponentInChildren<Text>();
            duelRule=Label(page,"",499,-372,22,Paper,431,TextAnchor.MiddleRight);
            for(int side=0;side<2;++side) {
                int x=side==0?-361:361;
                Color accent=SideColor(side);
                Panel(page,x,-277,698,59,Alpha(accent,.18f),14);
                Panel(page,x-342,-277,8,59,accent,14);
                Label(page,SideText(side),x-226,-279,29,accent,164,TextAnchor.MiddleLeft,false,0,true);
                teamNumbers[side]=Label(page,"",x+125,-277,20,Paper,384,TextAnchor.MiddleRight);
                for(int j=0;j<4;j++) {
                    int k=side*4+j;
                    var row=duelLane[k]=Panel(page,x,-207+j*62,690,55,Slate,10);
                    var r=row.transform;
                    duelLeader[k]=Mark(r,Icon.Team,-309,0,28,Sub);
                    duelSeat[k]=Nameplate(r,-175,0,218,21);
                    duelRole[k]=Label(r,"",8,0,19,Sub,130);
                    duelFlag[k]=Label(r,"",139,0,18,Aqua,124);
                    offers[k]=ActionButton(r,"互换",265,-1,120,36,Slate,()=>{
                        if(order[k]>=0) game.Press(Op.Side,order[k]);
                    },false,17);
                    dealLabel[k]=offers[k].GetComponentInChildren<Text>();
                }
            }
            for(int i=0;i<2;i++) {
                int id=i;
                courtPick[i]=ActionButton(page,Data.Courts[i*2].Name,-585+i*256,66,240,56,Slate,
                    ()=>game.Press(Op.PickCourt,id),false,23);
            }
            duelMap=Label(page,"",93,66,19,Sub,533);
            switchSide=ActionButton(page,"换队",558,65,290,55,Slate,()=>{
                var link=game.Link;
                game.Press(Op.Side,link.Me.Swap>=0?link.Slot:8);
            },false,21);
            switchText=switchSide.GetComponentInChildren<Text>();
            for(int i=0;i<4;i++) {
                int id=i;
                var btn=picks[i]=ActionButton(page,"",-534+i*356,176,335,98,Slate,()=>game.ChooseHero(id));
                Mark(btn.transform,DuelIcons[i],-116,0,54,Paper);
                pickName[i]=Label(btn.transform,"",32,-18,25,Paper,216,TextAnchor.MiddleLeft);
                Label(btn.transform,DuelSkills[i]+"   /   "+Data.PvHealth[i]+" HP",32,19,18,Paper,216,TextAnchor.MiddleLeft);
            }
            duelTip=Label(page,"",0,267,21,Paper,1450);
            ActionButton(page,"离开房间",-588,358,227,61,Slate,()=>game.Leave(),false,22);
            lobbyHint=Label(page,"",0,358,21,Sub,701);
            readyButton=ActionButton(page,"准备",551,358,302,69,Sun,()=>game.Press(Op.Ready,game.Link.Me.Ready?0:1),true,26);
            readyText=readyButton.GetComponentInChildren<Text>();
        }
        void RefreshDuelLobby(RemixGame game,bool busy)
        {
            var g=game.Link;var s=g.State;var me=g.Me;
            bool locked=me.Ready || busy;
            int offline=0,ready=0,opposite=1-me.Side;
            int red=s.CountSide(0),blue=s.CountSide(1);
            bool small=Mathf.Max(red,blue)<=2;
            for(int side=0;side<2;++side) {
                int idx=4*side;
                for(int i=0;i<8;i++) {
                    var p=s.Players[i];
                    if(!p.Present || side!=p.Side) continue;
                    order[idx++]=i;
                    if(!p.Online) ++offline;
                    if(p.Ready) ++ready;
                }
                while(idx<4*side+4) order[idx++]=-1;
                teamNumbers[side].text=(side==me.Side?"我的队伍      ":"")+s.CountSide(side)+" / 4";
            }
            for(int i=0;i<8;i++) {
                int slot=order[i];
                var player=slot<0?null:s.Players[slot];
                bool self=slot==g.Slot,owner=slot==s.Host;
                duelLane[i].color=self?C(me.Side==0?0x733c49:0x264e76):slot<0?C(0x20243d):C(0x2e3652);
                duelLeader[i].Shape=owner?Icon.Crown:self?Icon.Star:Icon.Team;
                duelLeader[i].color=owner?Sun:slot<0?Slate:SideColor(i/4);
                duelSeat[i].text=slot<0?"等待加入":player.Name;
                duelSeat[i].color=slot<0?Sub:self?Sun:Paper;
                duelRole[i].text=slot<0?"":Data.Roles[player.Role][0];
                duelFlag[i].text=slot<0?"":!player.Online?"重连中":player.Ready?"已准备":self?"我":"选择中";
                duelFlag[i].color=slot<0?Sub:player.Ready?Aqua:player.Online?Sub:Coral;
                bool offer=slot>=0 && player.Side!=me.Side && player.Online;
                offers[i].transform.parent.gameObject.SetActive(offer);
                if(!offer) continue;
                bool can=player.Role==me.Role ||
                    s.CountSide(player.Side,me.Role)<2 && s.CountSide(me.Side,player.Role)<2;
                bool accept=player.Swap==g.Slot;
                offers[i].interactable=!locked && can && me.Swap!=slot;
                dealLabel[i].text=!can?"职业已满":accept?"同意互换":me.Swap==slot?"已邀请":"互换";
                dealLabel[i].color=accept?Sun:Paper;
            }
            for(int id=0;id<2;id++) {
                courtPick[id].interactable=game.CanEditRoom && id!=s.Map;
                courtPick[id].targetGraphic.color=id==s.Map?C(0x197764):Slate;
            }
            var field=Data.Courts[s.Map*2+(small?1:0)];
            duelMap.text=(field.Small?"小图  ":"全图  ")+(field.Width*2)+"×"+(field.Depth*2)+" 米   /   "+field.Hint;
            bool full=s.CountSide(opposite)>=4,saturated=s.CountSide(opposite,me.Role)>=2;
            switchSide.interactable=!locked && (me.Swap>=0 || (!full && !saturated));
            switchText.text=me.Swap>=0?"撤销互换邀请":full?"满队可邀请互换":saturated?"对面同职业已满":"加入"+SideText(opposite);
            for(int i=0;i<4;i++) {
                bool chosen=i==me.Role,limit=s.CountSide(me.Side,i)>=2;
                picks[i].interactable=!locked && !chosen && !limit;
                picks[i].targetGraphic.color=chosen?C(0x168272):limit?C(0x27273e):Slate;
                pickName[i].text=Data.Roles[i][0]+(chosen?"  ·  已选":limit?"  ·  已满":"");
            }
            duelTip.text=Data.Weapons[Data.Loadouts[me.Role,1]].Name+"  /  "+Data.Weapons[Data.Loadouts[me.Role,2]].Name+
                "      "+game.Key(Bind.Rage)+"   "+DuelSkills[me.Role]+"    "+DuelTips[me.Role];
            duelRule.text=red+"v"+blue+"     5 分钟"+(s.Balanced?"     目标 "+red*Data.PvKillsPerPlayer+" 分":"     人数需相等");
            readyButton.interactable=!busy && (me.Ready || (s.Balanced && offline==0));
            readyText.text=me.Ready?"取消准备":!s.Balanced?"等待分队":"准备开战";
            lobbyHint.text=offline!=0?"等待玩家重新连接":red+blue<2?"把四位房码发给好友":
                !s.Balanced?((red+blue)%2==1?"人数为单数，等待好友加入":"调整分队，保持双方人数相等"):
                "已准备  "+ready+" / "+(red+blue)+"     ·     每队同职业最多 2 人";
        }
    }
}
