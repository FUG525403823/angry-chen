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
            Label(page,"第 "+(act+1)+" 幕    /    选择路线",0,-348,51,Paper,1000,TextAnchor.MiddleCenter,false,2,true);
            Label(page,Goals[act*2]+"     →     "+Goals[act*2+1],0,-271,25,Sub);
            for (int i=0;i<2;++i) {
                int side=i;
                var map=Data.Maps[act+i*3];
                var fg=i==0?Sun:Aqua;
                var card=Rect(page,map.Name,(2*i-1)*352,11,660,448);
                Panel(card,0,8,666,464,Dark,26);
                Panel(card,0,0,653,448,C(0x2d3552),26);
                Panel(card,12,-216,653,14,fg,3);
                Label(card,map.Name,0,-133,43,fg,640,TextAnchor.MiddleCenter,false,1,true);
                var desc=Label(card,map.Tip,0,-43,21,Paper,553);
                desc.horizontalOverflow=HorizontalWrapMode.Wrap;
                desc.rectTransform.sizeDelta=new Vector2(553,87);
                Label(card,"首领   /   "+map.Boss,0,30,21,Sub);
                tallies[i]=Label(card,"",0,82,21,fg);
                ActionButton(card,"选择   "+(i+1),0,154,302,61,fg,()=>g.Press(Op.Vote,side),true);
            }
            countdown=Label(page,"",0,314,26,Paper);
            Label(page,"每人一票   ·   全员投票后出发   ·   平票或无人投票时走左侧路线",0,375,20,Sub);
        }
        void ShowVotes(RemixGame g)
        {
            var s=g.Link.State;
            for (int i=0;i<2;i++) {
                int count=0;
                foreach(var p in s.Players) if(p.Online && p.Vote==i) ++count;
                tallies[i].text=count+" 票"+(g.Link.Me.Vote==i?"    /    我的选择":"");
                if(Input.GetKeyDown(KeyCode.Alpha1+i)) g.Press(Op.Vote,i);
            }
            countdown.text="投票倒计时    "+TimeText(s.Time);
        }
    }
}
