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
            "清剿羊群   /   三选一强化   /   挑战铁头领班",
            "三幕六战   /   每幕投票选一张地图",
            "限时消灭羊群",
            "守住据点，别让羊群占上风",
            "跟紧运载车，击退拦路的羊",
            "开启四箱补给，全队进入撤离圈",
            "每 3 波精英   /   每 5 波首领   /   多数票撤离"
        };
        static readonly string[] LocalTips={
            "引诱冲锋撞上草垛或电网","留意旋转木马与巡游列车","蓝色喷口能压住熔岩",
            "绕开购物车道和冰面","弹射柱与挡板可连击得分","低重力闪避，远离吸力气闸"
        };
        static readonly Icon[] TaskIcon={Icon.Sheep,Icon.Map,Icon.Crosshair,Icon.Shield,Icon.Truck,Icon.Crate,Icon.Bolt};
        static string[] Difficulties => Data.Difficulties;
        Button applySelection;
        readonly Button[] mapChoices=new Button[6];
        Mode pending;
        int chosenMap, level;
        public void BeginSelect(RemixGame game)
        {
            var room=game.InRoom ? game.Link.State : null;
            pending=room?.Mode ?? game.Mode;
            chosenMap=room?.Map ?? game.Map;
            level=room?.Difficulty ?? game.Difficulty;
        }
        void SelectMode(RemixGame g)
        {
            Panel(page,0,0,3800,2400,Alpha(Dark,.957f));
            Label(page,g.InRoom?"组队选关":"单人选关",-580,-360,48,Sun,338,TextAnchor.MiddleLeft,false,2,true);
            Label(page,ModeHelp[(int)pending],-27,-358,24,Paper,691,TextAnchor.MiddleLeft);
            for(int i=0;i<7;i++)
            {
                int n=i; bool on=(int)pending==i;
                PictButton(page,TaskIcon[i],ModeNames[i],-578,-251+i*82,319,64,on?Sun:Slate,
                    ()=>{pending=(Mode)n;g.Show(Page.Select);},on,24);
            }
            bool tour=pending==Mode.Tour;
            if (pending==Mode.Ranch)
            {
                Panel(page,179,-13,1104,563,Slate,22);
                Picture(page,g,0,179,-13,1094,553,22);
                Panel(page,-71,136,605,249,Alpha(Dark,.97f),10,0);
                Label(page,Data.Maps[0].Name,-112,98,52,Paper,422,TextAnchor.MiddleLeft,false,2,true);
                Mark(page,Icon.Crown,-304,183,44,Sun);
                Label(page,Data.Maps[0].Boss,-87,183,26,Sun,340,TextAnchor.MiddleLeft);
            } else {
                for(int i=0;i<6;i++) {
                    int id=i;
                    bool on=!tour && chosenMap==id;
                    float x=179+(i%3-1)*376, y=(i<3?-174:103)+(tour?36:0);
                    var tile=Rect(page,Data.Maps[id].Name,x,y,348,240);
                    Transform face=tile;
                    if(tour) {
                        if(i<3) {
                            Digits(page,"0"+(i+1),x-133,-295,27,Aqua);
                            Label(page,Goals[i*2]+"   /   "+Goals[i*2+1],x+34,-294,20,Paper);
                        }
                        Panel(tile,0,0,347,237,Slate,16);
                    } else {
                        var button=mapChoices[id]=ActionButton(tile,"",0,0,347,237,on?Sun:Slate,
                            ()=>{chosenMap=id;g.Show(Page.Select);});
                        face=button.transform;
                    }
                    Picture(face,g,id,2,-26,336,175,12);
                    Label(face,Data.Maps[id].Name,-4,88,23,on?Dark:Paper,307);
                    if(on) {
                        Panel(face,139,-85,48,41,Sun,9);
                        Mark(face,Icon.Tick,139,-85,30,Dark);
                    }
                }
                if(!tour) Label(page,LocalTips[chosenMap],179,266,21,Aqua);
            }
            Mark(page,Icon.Flag,-724,300,27,Aqua);
            Label(page,"难度",-670,300,20,Paper,70);
            for(int i=0;i<4;i++) {
                int d=i; bool on=level==d;
                ActionButton(page,Difficulties[i],-658+i*176,354,154,58,on?Aqua:Slate,
                    ()=>{level=d;g.Show(Page.Select);},on,22);
            }
            ActionButton(page,"返回",290,354,198,58,Slate,g.CancelSelection,false,22);
            applySelection=ActionButton(page,g.InRoom?"确认选关":"开始战斗",576,354,298,70,Sun,
                ()=>g.ConfirmSelection(pending,chosenMap,level),true);
        }
        void GoalHint(RemixGame game, Camera camera,ref string hint)
        {
            var s=game.Link.State;
            if (s.Map==5 && s.Elapsed%600>=310)
                tipLava.text=(s.Elapsed/600%2==0?"东侧":"西侧")+(s.Elapsed%600<410?"气闸即将开启":"气闸开启");
            else if (s.Map==3 && Mathf.Abs(Mathf.Abs(game.Feet.x)-13)<5 && Mathf.Abs(Mathf.Abs(game.Feet.z)-10)<3)
                tipLava.text="打滑";
            else if (s.Map==2 && s.Elapsed%850>=425 && s.Cooling==0)
            {
                var nodes=Data.Maps[s.Map].Nodes;
                bool near=Vector3.Distance(XZ(nodes[1]),game.Feet)<2.75f || Vector3.Distance(XZ(nodes[4]),game.Feet)<2.75f;
                tipLava.text=near?game.Key(Bind.Use)+"  冷却":s.Elapsed%850<575?"熔岩即将上涨！":"避开地面熔岩";
            } else tipLava.text="";
            if(s.Seals>0) {
                if(s.Escorts==0) Beacon(camera,s.Objective,"回收能量");
                else beacon.text="";
                return;
            }
            if(s.Goal==Goal.Captain || s.Goal==Goal.King) beacon.text="";
            if(s.Goal==Goal.Evac && !s.Transporting) { RecoveryHint(game,camera,ref hint); return; }
            if(s.Goal==Goal.Escort || s.Transporting)
            {
                float meters=Vector3.Distance(XZ(s.Objective),game.Feet);
                target.text=s.Integrity+"%";
                boss.text="";
                hint=s.Contested?"击退拦路的羊":"";
                if(s.Mode==Mode.Tour && meters>4.6f) hint=s.Transporting?"送出补给":s.Sector>0?"护送返程":"护送";
                if(meters>4.6f) Beacon(camera,s.Objective,Mathf.CeilToInt(meters)+"m"); else beacon.text="";
                return;
            }
            if(s.Goal!=Goal.Hold) return;
            float distance=Vector3.Distance(XZ(s.Objective),game.Feet);
            target.text=s.Integrity+"%";
            boss.text="";
            hint=s.Contested?"守住据点":"";
            if(distance>4.8f) Beacon(camera,s.Objective,Mathf.CeilToInt(distance)+"m"); else beacon.text="";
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
        Transform objective, cart, relay;
        void DrawGoal(State s)
        {
            scenery.Effects(s);
            DrawCaches(s);
            if(s.Seals>0 && !relay) {
                relay=Put(arenaRoot,Cached("Relay",a=>{
                    for(int j=0;j<8;++j) {
                        var p=Radius(j*45,1.05f);
                        a.Tube(p,p+V.up*.27f,.047f,.014f,Lit(Mint),5);
                    }
                    a.Ring(V.zero,2.75f,.126f,Lit(Mint));
                    a.Ring(V.up*.013f,2.57f,.044f,Lit(Cream),24,true);
                    a.Tube(V.up*.45f,V.up*1.21f,.04f,.62f,Lit(0x16c3b4),7);
                    a.Tube(V.up*1.21f,V.up*2.05f,.62f,.03f,Lit(Mint),7);
                    a.Ring(V.up*1.21f,.88f,.099f,Lit(Gold),18,true);
                    for(int j=0;j<4;++j) a.Star(V.up*1.12f+Radius(j*90,.7f),.145f,Lit(Cream));
                }),default,false);
            }
            if(relay) {
                relay.gameObject.SetActive(s.Seals>0 && s.Escorts==0);
                relay.position=XZ(s.Objective,.04f);
                relay.rotation=Quaternion.Euler(0,Clock*86,0);
            }
            bool escorting=s.Goal==Goal.Escort || s.Transporting;
            if(escorting)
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
                bool roundTrip=s.Mode==Mode.Tour && s.Goal==Goal.Escort;
                float k=(roundTrip?8f:4f)*s.Progress/Mathf.Max(1,s.Required);
                int segment=Mathf.Clamp((int)(k>=4?8-k:k),0,3);
                cart.rotation=Quaternion.LookRotation((XZ(path[segment+1])-XZ(path[segment]))*(roundTrip && s.Sector>0?-1:1));
            }
            if(cart) cart.gameObject.SetActive(escorting && (cart.position-feet).sqrMagnitude>1.75f);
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
