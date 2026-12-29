using System;
using UnityEngine;
using V = UnityEngine.Vector3;
using UnityEngine.UI;
using static Ac.Remix.Art;

namespace Ac.Remix
{
    internal sealed partial class Overlay
    {
        static readonly string[] ModeNames={"牧场速战","三幕远征","自由清剿","据点防守","护送行动","收集撤离","无尽挑战","首领挑战"};
        static readonly string[] Goals={"清剿兽群","挑战首领","据点防守","护送行动","收集撤离","终局首领"};
        static readonly string[] ModeHelp={
            "清剿兽群   /   三选一强化   /   挑战羊春问界",
            "三幕六战   /   每幕投票选一张地图",
            "限时清剿混编兽群",
            "守住据点，击退来袭的猪群和羊群",
            "跟紧运载车，击退拦路的敌人",
            "开启四箱补给，全队进入撤离圈",
            "每 5 波首领   /   羊族、猪王、蚯蚯人轮换",
            "选择首领   /   150 秒决胜   /   只打首领和它的护卫"
        };
        static readonly string[] LocalTips={
            "引诱冲锋撞上草垛或电网","留意旋转木马与巡游列车","蓝色喷口能压住熔岩",
            "绕开购物车道和冰面","弹射柱与挡板可连击得分","低重力闪避，远离吸力气闸"
        };
        static readonly Icon[] TaskIcon={Icon.Sheep,Icon.Map,Icon.Crosshair,Icon.Shield,Icon.Truck,Icon.Crate,Icon.Bolt,Icon.Crown};
        static string[] Difficulties => Data.Difficulties;
        Button applySelection;
        readonly Button[] mapChoices=new Button[6];
        Mode pending;
        int chosenMap, chosenBoss, level;
        public void BeginSelect(RemixGame game)
        {
            var room=game.InRoom ? game.Link.State : null;
            pending=room?.Mode ?? game.Mode;
            chosenMap=room?.Map ?? game.Map;
            chosenBoss=room!=null && room.Mode==Mode.Challenge?room.BossId:game.ChallengeBoss;
            level=room?.Difficulty ?? game.Difficulty;
        }
        void SelectMode(RemixGame g)
        {
            Panel(page,0,0,3800,2400,Alpha(Dark,.957f));
            Label(page,g.InRoom?"组队选关":"单人选关",-580,-360,48,Sun,338,TextAnchor.MiddleLeft,false,2,true);
            Label(page,ModeHelp[(int)pending],-27,-358,24,Paper,691,TextAnchor.MiddleLeft);
            for(int i=0;i<ModeNames.Length;i++)
            {
                int n=i; bool on=(int)pending==i;
                PictButton(page,TaskIcon[i],ModeNames[i],-578,-257+i*72,319,57,on?Sun:Slate,
                    ()=>{pending=(Mode)n;g.Show(Page.Select);},on,24);
            }
            bool tour=pending==Mode.Tour;
            if(pending==Mode.Challenge) ChallengeSelect(g);
            else if (pending==Mode.Ranch)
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
                    Label(face,Data.Maps[id].Name,-46,88,22,on?Dark:Paper,237);
                    var side=(int)Data.Maps[id].Limit*2;
                    Label(face,side+" × "+side+" m",111,89,16,on?Dark:Aqua,108);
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
                ()=>g.ConfirmSelection(pending,chosenMap,level,chosenBoss),true);
        }
        static readonly string[] Families={"羊族首领","金属猪王","蚯蚯族"};
        void ChallengeSelect(RemixGame g)
        {
            int family=chosenBoss/6;
            for(int i=0;i<3;i++) {
                int group=i;
                ActionButton(page,Families[i],-194+i*370,-255,343,56,i==family?Aqua:Slate,
                    ()=>{chosenBoss=group*6;g.Show(Page.Select);},i==family,24);
            }
            Panel(page,-191,32,353,457,C(0x18243e),17);
            int size=Math.Min(6,Data.BossCount-family*6);
            for(int i=0;i<size;i++) {
                int id=family*6+i;
                bool on=id==chosenBoss;
                ActionButton(page,Data.BossNames[id],-191,-147+i*(size==3?91:71),299,55,
                    on?Sun:Slate,()=>{chosenBoss=id;g.Show(Page.Select);},on,23);
            }
            if(family==2) {
                Label(page,"瞄准头部打出暴击",-191,143,21,Paper,302);
                Label(page,"打断亮环，最多分成 4 截",-191,187,19,Aqua,320);
            }
            Panel(page,375,32,704,457,C(0x222f4b),21);
            var display=Rect(page,"Challenge model",375,20,560,344);
            var surface=display.gameObject.AddComponent<RawImage>();
            GuideViewer=display.gameObject.AddComponent<BossGuide>();
            GuideViewer.Spin=true;
            GuideViewer.Display(chosenBoss,surface);
            Mark(page,Icon.Crown,76,-156,35,Sun);
            Label(page,Data.BossNames[chosenBoss],257,-157,25,Paper,300,TextAnchor.MiddleLeft);
            Label(page,Data.Maps[Data.BossHome[chosenBoss]].Name,538,-156,21,Aqua,294,TextAnchor.MiddleRight);
            var cast=Data.Casts[chosenBoss];
            var tint=C(cast.Tint);
            Panel(page,375,216,644,57,Dark,13);
            Panel(page,89,216,53,46,tint,10);
            Mark(page,CastIcons[chosenBoss],89,216,33,Dark);
            Label(page,cast.Name,250,215,23,tint,231,TextAnchor.MiddleLeft);
            Label(page,chosenBoss==0?"瞄准超过 3 秒，禁锢 5 秒":cast.Cue,491,215,21,Paper,349,TextAnchor.MiddleRight);
        }
        void GoalHint(RemixGame game, Camera camera,ref string hint)
        {
            var s=game.Link.State;
            if (s.Map==5 && s.Elapsed%600>=310)
                tipLava.text=(s.Elapsed/600%2==0?"东侧":"西侧")+(s.Elapsed%600<410?"气闸即将开启":"气闸开启");
            else if (s.Map==2 && s.Elapsed%850>=425 && s.Cooling==0)
            {
                var nodes=Data.Maps[s.Map].Nodes;
                bool near=Vector3.Distance(XZ(nodes[1]),game.Feet)<2.75f || Vector3.Distance(XZ(nodes[4]),game.Feet)<2.75f;
                tipLava.text=near?game.Key(Bind.Use)+"  冷却":s.Elapsed%850<575?"熔岩即将上涨！":"避开地面熔岩";
            } else tipLava.text="";
            if(s.Goal==Goal.Captain || s.Goal==Goal.King) beacon.text="";
            if(s.Goal==Goal.Evac && !s.Transporting) { RecoveryHint(game,camera,ref hint); return; }
            if(s.Goal==Goal.Escort || s.Transporting)
            {
                float meters=Vector3.Distance(XZ(s.Objective),game.Feet);
                target.text=s.Integrity+"%";
                boss.text="";
                hint=s.Contested?"击退拦路的敌人":"";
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
        Transform objective, cart;
        void DrawGoal(State s)
        {
            scenery.Effects(s);
            DrawCaches(s);
            DrawBarrier(s);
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
            if(cart) cart.gameObject.SetActive(escorting);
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
