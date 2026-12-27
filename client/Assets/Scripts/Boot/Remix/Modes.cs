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
            "三幕六战、五次强化，每一幕全队投票选择地图。",
            "限时清空羊群，利用地图机关能节省弹药。",
            "守在光圈内累计 68 秒，圈内羊多于守军会损失耐久。",
            "靠近运载车推进，赶走拦路的羊。",
            "收集四份补给，再返回撤离光圈。",
            "每 3 波精英，每 5 波首领，每 10 波事件。按 X 投票撤离，半数以上同意即离场。"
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
            for(int i=0;i<7;i++)
            {
                int mode=i; bool on=(int)g.Mode==i;
                ActionButton(page,ModeNames[i],(i-3)*213,-242,188,64,on?Sun:C(0x303858),
                    ()=>{g.Mode=(Mode)mode; g.Show(Page.Select);},on,24);
            }
            Label(page,ModeHelp[(int)g.Mode],0,-138,24,Sub);
            if (g.Mode>=Mode.Cull)
            {
                for(int i=0;i<Data.Maps.Length;++i)
                {
                    int map=i; bool on=g.Map==i;
                    ActionButton(page,Data.Maps[i].Name,(i-(Data.Maps.Length-1)*.5f)*Mathf.Min(310,1392f/Data.Maps.Length),-32,Mathf.Min(286,1320f/Data.Maps.Length),65,on?Aqua:C(0x303858),
                        ()=>{g.Map=map;g.Show(Page.Select);},on,24);
                }
                Label(page,Data.Maps[g.Map].Tip,0,75,21,Sub);
            }
            else Label(page,g.Mode==Mode.Tour?"牧场 / 卖场    →    乐园 / 弹珠台    →    火山 / 空间站":"疯狂牧场     /     清剿羊群   →   铁头领班",0,0,29,Aqua);
            for(int i=0;i<4;i++)
            {
                int level=i; bool on=g.Difficulty==level;
                ActionButton(page,Difficulties[i],(i-1.5f)*238,173,211,57,on?Sun:C(0x303858),
                    ()=>{g.Difficulty=level;g.Show(Page.Select);},on,22);
            }
            ActionButton(page,"返回", -188,300,280,69,C(0x313754),()=>g.Show(Page.Home));
            ActionButton(page,"确认选择",188,300,280,69,Sun,()=>g.Show(Page.Home),true);
        }
        void GoalHint(RemixGame game, Camera camera,ref string hint)
        {
            var s=game.Link.State;
            if (s.Map==5 && s.Elapsed%600>=310)
                tipLava.text=(s.Elapsed/600%2==0?"东侧":"西侧")+(s.Elapsed%600<410?"气闸即将开启":"气闸开启   /   远离红色通道");
            else if (s.Map==3 && Mathf.Abs(Mathf.Abs(game.Feet.x)-13)<5 && Mathf.Abs(Mathf.Abs(game.Feet.z)-10)<3)
                tipLava.text="冷冻区   /   小心打滑";
            else if (s.Map==2 && s.Elapsed%850>=425 && s.Cooling==0)
            {
                var nodes=Data.Maps[s.Map].Nodes;
                bool near=Vector3.Distance(XZ(nodes[1]),game.Feet)<2.75f || Vector3.Distance(XZ(nodes[4]),game.Feet)<2.75f;
                tipLava.text=near?"按 E 喷气冷却":s.Elapsed%850<575?"熔岩即将上涨！":"避开地面熔岩";
            } else tipLava.text="";
            if(s.Goal==Goal.Evac) { RecoveryHint(game,camera,ref hint); return; }
            if(s.Goal==Goal.Escort)
            {
                float meters=Vector3.Distance(XZ(s.Objective),game.Feet);
                target.text="载具耐久   "+s.Integrity+"%";
                boss.text="护送进度   "+100*s.Progress/Math.Max(1,s.Required)+"%";
                hint=s.Contested?"清除车旁的羊，恢复行驶":meters>4.6f?"靠近运载车   "+Mathf.CeilToInt(meters)+" 米":"运载车行驶中   /   保护载具";
                if(meters>4.6f) Beacon(camera,s.Objective,"车"); else beacon.text="";
                return;
            }
            if(s.Goal!=Goal.Hold) return;
            float distance=Vector3.Distance(XZ(s.Objective),game.Feet);
            target.text="据点耐久   "+s.Integrity+"%";
            boss.text="坚守据点   "+Mathf.Min(100,100*s.Progress/Math.Max(1,s.Required))+"%";
            hint=distance<=4.8f?"占领中    /    击退进入光圈的羊":"进入防守圈   "+Mathf.CeilToInt(distance)+" 米";
            if(distance>4.8f) Beacon(camera,s.Objective,"守"); else beacon.text="";
        }
        Text beacon, tipLava;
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
        Transform objective, cart;
        void DrawGoal(State s)
        {
            scenery.Effects(s);
            DrawCaches(s);
            if(s.Goal==Goal.Escort)
            {
                if(!cart) cart=Put(arenaRoot,Cached("Rescue cart",a=>{
                    a.Box(V.up*.51f,At(1.7f,.51f,2.5f),0xff973a,.12f);
                    a.Box(V.up*.88f,At(1.53f,.27f,2.1f),0x385579,.08f);
                    a.Box(At(0,1.34f,.5f),At(1.44f,.84f,.94f),0xfb5e35,.1f);
                    a.Box(At(0,1.44f,.5f),At(1.49f,.44f,.98f),0x283564,.06f);
                    a.Box(At(0,1.88f,.5f),At(1.68f,.16f,1.07f),Cream,.04f);
                    a.Round(At(0,2.024f,.5f),.18f,Lit(Mint));
                    a.Box(At(0,1.175f,-.57f),At(1.23f,.61f,.89f),Ink,.09f);
                    a.Box(At(0,1.181f,-1.025f),At(.46f,.14f,.02f),Lit(Mint));
                    a.Box(At(0,1.181f,-1.025f),At(.14f,.46f,.02f),Lit(Mint));
                    for(int j=-1;j<=1;j+=2) for(int k=-1;k<=1;k+=2) {
                        V p=At(j*.74f,.392f,.79f*k);
                        a.Tube(p,p+V.right*j*.28f,.391f,.391f,Ink);
                        a.Tube(p,p+V.right*j*.3f,.19f,.19f,Gold);
                        a.Round(At(.59f*j,.61f,k*1.24f),.104f,Lit(k>0?Cream:Red));
                    }
                }));
                cart.position=XZ(s.Objective);
                var path=Data.Maps[s.Map].Route;
                int segment=Mathf.Min(3,4*s.Progress/Mathf.Max(1,s.Required));
                cart.rotation=Quaternion.LookRotation(XZ(path[segment+1])-XZ(path[segment]));
            }
            if(cart) cart.gameObject.SetActive(s.Goal==Goal.Escort && (cart.position-feet).sqrMagnitude>1.75f);
            bool visible=s.Goal==Goal.Hold || s.Goal==Goal.Escort || (s.Goal==Goal.Evac && s.Picked==15);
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
            if(visible) { objective.position=XZ(s.Objective,.055f); objective.localScale=Vector3.one*(s.Goal==Goal.Hold?1f:4.6f/4.8f); }
        }
    }
}
