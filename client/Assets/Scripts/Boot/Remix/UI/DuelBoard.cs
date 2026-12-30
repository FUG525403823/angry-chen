using UnityEngine;
using UnityEngine.UI;
using static Ac.Remix.Art;

namespace Ac.Remix
{
    internal sealed partial class Overlay
    {
        sealed class DuelBoard
        {
            public readonly RectTransform Root;
            readonly Text[,] cells=new Text[8,7];
            readonly Text[] badges=new Text[8],totals=new Text[2];
            readonly PanelInk[] stripes=new PanelInk[8];
            readonly int[] ordered=new int[8];
            readonly bool results;
            uint tick;
            public DuelBoard(Transform parent,float y,bool end)
            {
                results=end;
                Root=Rect(parent,"Teams",0,y,1390,510);
                if(!end) Panel(Root,0,0,1456,564,Alpha(Dark,.965f),25);
                string[] headers={"玩家","职业","击杀","死亡","助攻","伤害","延迟"};
                int[] xs={-426,-146,42,172,302,436,585};
                for(int side=0;side<2;side++) {
                    var accent=SideColor(side);
                    int top=side*264-231;
                    Panel(Root,0,top,1370,45,Alpha(accent,.2f),10);
                    totals[side]=Label(Root,"",-602,top,21,accent,135,TextAnchor.MiddleLeft);
                    for(int j=0;j<7;j++) Label(Root,headers[j],xs[j],top,18,Paper,141);
                    for(int i=0;i<4;i++) {
                        int id=side*4+i;
                        var row=stripes[id]=Panel(Root,0,top+49+i*48,1370,43,Slate,8);
                        badges[id]=Label(row.transform,"",-593,0,17,Sun,158);
                        for(int j=0;j<7;j++) {
                            cells[id,j]=j==0?Nameplate(row.transform,xs[j]+51,0,282,20):
                                Label(row.transform,"",xs[j],0,20,j==1?Sub:j==2?accent:Paper,143);
                        }
                    }
                }
            }
            static bool Before(Player a,Player b)=>a.Kills!=b.Kills?a.Kills>b.Kills:
                a.Assists!=b.Assists?a.Assists>b.Assists:a.Damage>b.Damage;
            public void Render(Session link)
            {
                var s=link.State;
                if(tick==s.Tick) return;
                tick=s.Tick;
                for(int i=0;i<8;i++) ordered[i]=-1;
                int mvp=s.MVP;
                for(int side=0;side<2;side++) {
                    totals[side].text=SideText(side)+"    "+(side==0?s.Red:s.Blue);
                    int start=side*4,count=0;
                    for(int i=0;i<s.Players.Length;i++) {
                        var p=s.Players[i];
                        if((!p.Present && !p.Departed) || p.Side!=side) continue;
                        int k=start+count++;
                        while(k>start && Before(p,s.Players[ordered[k-1]])) {
                            ordered[k]=ordered[k-1];--k;
                        }
                        ordered[k]=i;
                    }
                }
                for(int i=0;i<8;i++) {
                    int id=ordered[i];
                    stripes[i].gameObject.SetActive(id>=0);
                    if(id<0) continue;
                    bool me=id==link.Slot;
                    var p=s.Players[id];
                    stripes[i].color=me?(p.Side==0?C(0x6a3549):C(0x25496b)):C(0x272d48);
                    badges[i].text=(results && id==mvp?"MVP   ":"")+(me?"我":p.Departed?"离开":!p.Online?"断线":
                        !results && p.Hp<=0?"阵亡":"");
                    cells[i,0].text=p.Name;
                    cells[i,0].color=me?Sun:p.Online?Paper:Sub;
                    cells[i,1].text=Data.Roles[p.Role][0];
                    cells[i,2].text=p.Kills.ToString();
                    cells[i,3].text=p.Deaths.ToString();
                    cells[i,4].text=p.Assists.ToString();
                    cells[i,5].text=p.Damage.ToString();
                    cells[i,6].text=p.Online?p.Latency+" ms":"—";
                }
            }
        }
        DuelBoard board;
        void DuelResult(RemixGame game)
        {
            var link=game.Link;
            var s=link.State;var me=link.Me;
            bool draw=s.Winner==2,won=me.Side==s.Winner;
            var ink=draw?Paper:won?Sun:RedInk;
            Panel(page,0,0,3600,2400,Alpha(Dark,.96f));
            Mark(page,won?Icon.Crown:Icon.Flag,-640,-361,66,ink);
            Label(page,draw?"平局":won?"胜利":"落败",-456,-367,54,ink,252,TextAnchor.MiddleLeft,false,2,true);
            Digits(page,s.Red.ToString(),-139,-367,66,RedInk,177);
            Label(page,"VS",0,-361,32,Sub,115,TextAnchor.MiddleCenter,true);
            Digits(page,s.Blue.ToString(),139,-367,66,BlueInk,177);
            Label(page,s.Court.Name+"    /    "+(s.Forfeit?"一方离场":s.Overtime?"加时决胜":"团队击杀赛"),459,-383,21,Paper,441,TextAnchor.MiddleRight);
            Label(page,(s.MVP<0?"本局无 MVP     ":"")+"个人最高连杀  "+me.Best+"      造成伤害  "+me.Damage,
                427,-340,19,Sub,505,TextAnchor.MiddleRight);
            board=new DuelBoard(page,-33,true);
            board.Render(link);
            resultHint=Label(page,"",0,252,21,Aqua,1190);
            returning=false;
            readyButton=ActionButton(page,"再来一局",395,337,331,68,Sun,
                ()=>game.Press(Op.Again,game.Link.Me.Ready?0:returning?2:1),true);
            readyText=readyButton.GetComponentInChildren<Text>();
            backButton=ActionButton(page,"返回房间",0,337,315,64,Slate,()=>game.Press(Op.Again,2),false,24);
            backText=backButton.GetComponentInChildren<Text>();
            ActionButton(page,"退出对战",-395,337,308,63,Slate,()=>game.Leave(),false,23);
            Label(page,game.DuelSaveWarning?"对战生涯保存失败":"已计入对战生涯    ·    牧场币和合作档案保持不变",
                0,410,18,game.DuelSaveWarning?Coral:Sub);
        }
        void DuelLibrary(RemixGame game)
        {
            var d=game.Duels;var t=d.total;
            Label(page,"对战生涯",-560,-254,39,Paper,315,TextAnchor.MiddleLeft,false,2,true);
            Label(page,"胜率   "+t.Rate+"      最高连杀   "+t.best+"      全场 MVP   "+t.mvps,288,-253,24,Sun,825,TextAnchor.MiddleRight);
            int[] x={-565,-355,-221,-93,34,167,303,447,597};
            string[] heads={"职业","场次","胜","负","平","击杀","死亡","助攻","最高连杀"};
            for(int i=0;i<x.Length;i++) Label(page,heads[i],x[i],-159,20,Sub,133);
            for(int n=0;n<5;n++) {
                int y=-91+76*n;
                var line=n==4?t:d.roles[n];
                Panel(page,0,y,1410,66,n==4?C(0x244d61):C(0x28304b),14);
                Mark(page,n==4?Icon.Crown:DuelIcons[n],-654,y,35,n==4?Sun:Aqua);
                Label(page,n==4?"全部":Data.Roles[n][0],x[0],y,23,n==4?Sun:Paper,135);
                int[] nums={line.played,line.won,line.lost,line.tied,line.kills,line.deaths,line.assists,line.best};
                for(int i=0;i<nums.Length;i++) Digits(page,nums[i].ToString(),x[i+1],y,24,i==1?Aqua:Paper,127);
            }
            Label(page,"仅统计本机完成的对战    /    累计伤害   "+t.damage,-304,350,21,Sub,785,TextAnchor.MiddleLeft);
            ActionButton(page,"返回",574,352,272,68,Sun,game.CloseLibrary,true);
        }
    }
}
