using UnityEngine;
using UnityEngine.UI;
using static Ac.Remix.Art;

namespace Ac.Remix
{
    internal sealed partial class Overlay
    {
        readonly Text[] tallies=new Text[2];
        void RouteVote(RemixGame g)
        {
            var session=g.Link;
            var s=session.State;
            int act=s.Stage/2;
            Panel(page,0,0,3600,2400,Alpha(Dark,.94f));
            Label(page,"第 "+(act+1)+" 幕    /    选择路线",0,-361,48,Paper,990,TextAnchor.MiddleCenter,false,2,true);
            Label(page,Goals[act*2]+"    →    "+Goals[act*2+1],0,-292,24,Sub);
            for (int i=0;i<2;++i) {
                int side=i,id=act+i*3;
                var map=Data.Maps[id];
                var fg=i==0?Sun:Aqua;
                var card=ActionButton(page,"",(2*i-1)*354,19,655,524,C(0x2b3651),()=>g.Press(Op.Vote,side)).transform;
                Picture(card,g,act==1?id:RemixGame.EncounterPhoto(id,s.RouteBoss[i]),3,-96,641,317,10);
                Panel(card,-129,1,395,121,Alpha(Dark,.92f),4,0);
                Label(card,map.Name,-76,13,36,Paper,442,TextAnchor.MiddleLeft,false,2,true);
                Label(card,LocalTips[id],-7,112,22,Sub,553,TextAnchor.MiddleLeft);
                Mark(card,act==1?Icon.Truck:Icon.Crown,-265,198,37,fg);
                Label(card,act==1?"据点防守与护送":Data.BossNames[s.RouteBoss[i]],-128,198,22,fg,202,TextAnchor.MiddleLeft);
                tallies[i]=Label(card,"",76,198,21,Paper);
                Panel(card,229,198,95,51,fg,12);
                Digits(card,(i+1).ToString(),229,195,32,Dark,80,TextAnchor.MiddleCenter,0);
            }
            countdown=Label(page,"",0,351,26,Sun);
        }
        void ShowVotes(RemixGame g)
        {
            var s=g.Link.State;
            for (int i=0;i<2;i++) {
                int count=0;
                foreach(var p in s.Players) if(p.Online && p.Vote==i) ++count;
                tallies[i].text=count+" 票"+(g.Link.Me.Vote==i?"   已选":"");
                if(!g.Testing && Input.GetKeyDown(KeyCode.Alpha1+i)) g.Press(Op.Vote,i);
            }
            countdown.text=TimeText(s.Time)+"     /     平票时走左侧";
        }
    }
}
