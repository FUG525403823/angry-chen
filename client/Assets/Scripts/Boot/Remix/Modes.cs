using System;
using UnityEngine;
using V = UnityEngine.Vector3;
using UnityEngine.UI;
using static Ac.Remix.Art;

namespace Ac.Remix
{
    internal sealed partial class Overlay
    {
        static readonly string[] ModeNames={"牧场速战","三幕远征","自由清剿","据点防守","护送行动","收集撤离","无尽挑战"};
        static readonly string[] Goals={"清剿羊群","击倒领班","据点防守","护送行动","收集撤离","击败羊王"};
        static readonly string[] ModeHelp={
            "疯狂牧场两战，一轮三选一，迎战铁头领班。",
            "三场接力，最后前往游乐园防守据点。",
            "限时清空羊群，利用地图机关能节省弹药。",
            "守在光圈内累计 68 秒，圈内羊多于守军会损失耐久。",
            "靠近运载车推进，赶走拦路的羊。",
            "收集四份补给，再返回撤离光圈。",
            "守住一波又一波的羊群，可主动撤离。"
        };
        static readonly string[] Difficulties={"休闲","普通","疯狂","地狱"};
        static string Summary(RemixGame g)
        {
            string place=g.Mode==Mode.Tour ? "远征路线":Data.Maps[g.Mode==Mode.Ranch?0:g.Map].Name;
            return place+"   /   "+ModeNames[(int)g.Mode]+"   ·   "+Difficulties[g.Difficulty];
        }
        void SelectMode(RemixGame g)
        {
            Panel(page,0,0,3800,2400,Alpha(Dark,.94f));
            Label(page,"选择行动",0,-360,50,Paper,860,TextAnchor.MiddleCenter,false,2,true);
            for(int i=0;i<4;i++)
            {
                int mode=i; bool on=(int)g.Mode==i;
                ActionButton(page,ModeNames[i],(i-1.5f)*296,-242,267,64,on?Sun:C(0x303858),
                    ()=>{g.Mode=(Mode)mode; g.Show(Page.Select);},on,24);
            }
            Label(page,ModeHelp[(int)g.Mode],0,-138,24,Sub);
            if (g.Mode>=Mode.Cull)
            {
                for(int i=0;i<Data.Maps.Length;++i)
                {
                    int map=i; bool on=g.Map==i;
                    ActionButton(page,Data.Maps[i].Name,(i-(Data.Maps.Length-1)*.5f)*322,-32,294,65,on?Aqua:C(0x303858),
                        ()=>{g.Map=map;g.Show(Page.Select);},on,24);
                }
                Label(page,Data.Maps[g.Map].Tip,0,75,21,Sub);
            }
            else Label(page,g.Mode==Mode.Tour?"第一幕   疯狂牧场     →     第二幕   咩叫游乐园":"疯狂牧场     /     清剿羊群   →   铁头领班",0,0,29,Aqua);
            ActionButton(page,"返回", -188,300,280,69,C(0x313754),()=>g.Show(Page.Home));
            ActionButton(page,"确认选择",188,300,280,69,Sun,()=>g.Show(Page.Home),true);
        }
        void GoalHint(RemixGame game, Camera camera,ref string hint)
        {
            var s=game.Link.State;
            if(s.Goal!=Goal.Hold) return;
            float distance=Vector3.Distance(XZ(s.Objective),game.Feet);
            target.text="据点耐久   "+s.Integrity+"%";
            boss.text="坚守据点   "+Mathf.Min(100,100*s.Progress/Math.Max(1,s.Required))+"%";
            hint=distance<=4.8f?"占领中    /    击退进入光圈的羊":"进入防守圈   "+Mathf.CeilToInt(distance)+" 米";
            if(distance>4.8f) Beacon(camera,s.Objective,"守"); else beacon.text="";
        }
        Text beacon;
        void Beacon(Camera camera,Point where,string title)
        {
            Vector3 v=camera.WorldToViewportPoint(XZ(where,2.3f));
            if(v.z<=0) v.x=v.x>.5f?0:1;
            float x=Mathf.Clamp((v.x-.5f)*Screen.width/Root.lossyScale.x,-585,585);
            float y=Mathf.Clamp((v.y-.5f)*Screen.height/Root.lossyScale.y,-229,226);
            beacon.rectTransform.anchoredPosition=new Vector2(x,y);
            beacon.text=x<=-580?"◀ "+title:x>=580?title+" ▶":"◆ "+title;
        }
    }
    internal sealed partial class RemixGame
    {
        Transform objective;
        void DrawGoal(State s)
        {
            bool visible=s.Goal==Goal.Hold;
            if(visible && !objective) {
                objective=Put(arenaRoot,Cached("Capture zone",a=>{
                    a.Ring(V.zero,4.8f,.19f,Lit(Mint));
                    a.Ring(V.up*.015f,4.48f,.077f,Lit(Cream),40,true);
                    for(int i=0;i<16;++i) {
                        var p=Radius(i*22.5f,4.8f);
                        a.Tube(p,p+V.up*.42f,.055f,.027f,Lit(Mint),6);
                    }
                }),default,false);
            }
            if(!objective) return;
            objective.gameObject.SetActive(visible);
            if(visible) objective.position=XZ(s.Objective,.055f);
        }
    }
}
