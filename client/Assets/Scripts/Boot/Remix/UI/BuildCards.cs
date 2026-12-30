using System;
using UnityEngine;
using UnityEngine.UI;
using static Ac.Remix.Art;

namespace Ac.Remix
{
    internal sealed partial class Overlay
    {
        static readonly Icon[] schoolIcons={Icon.Crosshair,Icon.Dash,Icon.Snow,Icon.Shield};
        static readonly Icon[] tacticIcons={Icon.Bolt,Icon.Pulse,Icon.Gear,Icon.Spark,Icon.Shield,Icon.Wings};
        static Color SchoolColor(int id) => id==0?Sun:id==1?C(0xff805f):id==2?C(0xb6b4ff):Aqua;
        static string BuildName(Player p)
        {
            if(p.Primary<0) return "";
            int n=p.Count(p.Primary);
            string level=p.Halfway?"半程强化":n==0?"核心":n+" 张";
            return Data.Schools[p.Primary][0]+"  ·  "+level+
                (p.Secondary>=0?"   +   "+Data.Schools[p.Secondary][0]:"");
        }
        static void Wrap(Transform parent,string words,float y,int size,float w,float height,Color color)
        {
            var line=Label(parent,words,0,y,size,color,w);
            line.rectTransform.sizeDelta=new Vector2(w,height);
            line.horizontalOverflow=HorizontalWrapMode.Wrap;
            line.verticalOverflow=VerticalWrapMode.Truncate;
            line.resizeTextForBestFit=true;line.resizeTextMinSize=14;line.resizeTextMaxSize=size;
        }
        readonly Button[] draftButtons=new Button[4];
        public bool ClickDraft(int index)
        {
            if(index<0 || index>=draftButtons.Length) return false;
            var button=draftButtons[index];
            if(!button || !button.isActiveAndEnabled || !button.interactable) return false;
            button.onClick.Invoke();
            return true;
        }
        void Draft(RemixGame game)
        {
            var s=game.Link.State;
            var me=game.Link.Me;
            bool opening=s.Phase==Phase.Opening;
            int count=opening?4:3;
            Panel(page,0,0,3600,2000,Alpha(Dark,.945f));
            bool endless=s.Mode==Mode.Endless;
            string title=opening?"选择核心能力":endless?"第 "+s.Wave+" 波   ·   选择强化":"选择强化";
            Label(page,title,0,-371,48,Paper,1000,TextAnchor.MiddleCenter,false,2,true);
            Label(page,opening?"每局选择一次，跨地图和波次保留":BuildName(me),0,-311,23,opening?Sub:SchoolColor(me.Primary));
            countdown=Label(page,"",0,-265,20,Aqua,1150);
            for(int i=0;i<count;i++) {
                int pick=i;
                int id=opening?-1:me.Offer[i];
                int tactic=id-Data.Cards.Length;
                bool temporary=tactic>=0;
                int school=opening?i:temporary?-1:Data.CardSchool[id];
                int n=temporary?0:me.Count(school);
                var group=temporary?null:Data.Schools[school];
                var data=opening?group:temporary?Data.Tactics[tactic]:AbilityCard(me.Role,id);
                var accent=temporary?(Color)C(0x82ef92):SchoolColor(school);
                float w=opening?350:438;
                float x=(i-(count-1)*.5f)*(w+26);
                var card=Rect(page,"Build "+i,x,20,w,480);
                draftButtons[i]=ActionButton(card,"",0,0,w,480,C(0x263353),()=>{
                    if(game.Link.Me.Choice<0) game.Press(Op.Pick,pick);
                });
                var face=draftButtons[i].transform;
                Panel(face,3,-158,w-3,159,Alpha(accent,.19f),9,.23f);
                Panel(face,6,-236,w,7,accent,3);
                Mark(face,Icon.Spark,0,-152,173,Alpha(accent,.12f));
                Mark(face,opening?schoolIcons[i]:temporary?tacticIcons[tactic]:CardMarks[id],0,-149,91,accent);
                Mark(face,Icon.Spark,-72,-121,21,accent);
                Mark(face,Icon.Spark,69,-177,17,Paper);
                Panel(face,-w/2+33,-202,40,34,accent,6);
                Digits(face,(i+1).ToString(),-w/2+33,-203,22,Dark,40);
                bool recommended=opening && i==Data.Recommended[me.Role];
                string tag=opening?(recommended?"角色推荐":""):temporary?"单波":school==me.Primary?"主系":school==me.Secondary?"副系":"";
                if(tag!="") Label(face,tag,w/2-61,-201,17,accent,93);
                Label(face,temporary?"波次战术":group[0]+(opening?"":"   "+n+" → "+(n+1)),0,-53,19,accent,w-22);
                Label(face,opening?group[1]:data[0],0,-12,31,Paper,w-18);
                string desc=opening?group[2]:data[1];
                Wrap(face,desc,55,20,w-34,91,Paper);
                Panel(face,0,113,w-43,2,Alpha(accent,.4f));
                if(opening) {
                    Label(face,"首张同系卡",0,142,17,accent,w-26);
                    Wrap(face,group[3],187,17,w-37,62,Sub);
                } else if(temporary) {
                    Label(face,"仅第 "+s.Wave+" 波生效",0,143,18,accent,w-24);
                    Wrap(face,"下波结束后重新选择\n已获得的永久强化全部保留",190,17,w-37,64,Sub);
                } else if(school==me.Primary) {
                    int next=0;
                    for(int j=0;j<3;j++) {
                        int mark=Data.Thresholds[j];
                        if(n>=mark) next++;
                        float cx=(j-1)*105;
                        Panel(face,cx,148,95,29,n>=mark?accent:C(0x16233e),6);
                        Label(face,mark+" 张",cx,148,16,n>=mark?Dark:accent,91);
                    }
                    Wrap(face,next==3 && endless?"主系集满 6 张后，每轮可选单波战术":group[3+Math.Min(2,next)],193,17,w-32,64,Paper);
                } else {
                    string msg=me.Secondary>=0?(school==me.Secondary?"副系能力已激活":"副系已锁定，仍可获得卡牌效果"):
                        n+1==Data.MinorCards?"选取后激活副系":"两张同系卡激活副系";
                    Label(face,msg,0,143,17,accent,w-24);
                    Wrap(face,group[1]+"   ·   "+group[2].Replace("\n",""),190,16,w-37,64,Sub);
                }
                chosen[i]=Panel(face,0,229,w-14,8,accent,5);
            }
            if(opening) {
                bool brief=s.Mode>Mode.Tour && s.Mode!=Mode.Endless;
                string rules=brief?"本场目标完成一半时，主系自动进阶一次。":
                    "主系集齐 1 / 3 / 5 张卡可进阶，首个集齐 2 张卡的其他流派解锁副系能力。";
                Label(page,rules,0,303,20,Paper,1470);
                var skill=Data.Skills[me.Role];
                string bonus=skill[2]+"  +"+Data.StyleBonus+" 能量  ·  每 "+Data.StyleTicks/Data.Hz+" 秒一次";
                Color color=C(Accents[me.Role]);
                Panel(page,0,365,1250,61,Alpha(color,.11f),11);
                Mark(page,SkillMarks[me.Role],-572,365,40,color);
                Label(page,game.Key(Bind.Rage)+"   "+skill[0],-407,365,22,color,264,TextAnchor.MiddleLeft);
                Label(page,"每秒回复 "+Data.EnergyPerSecond+" 能量    /    "+bonus,117,365,19,Paper,950);
            } else {
                int owned=Career.Count((int)me.Cards);
                string held="";
                if(owned>9) {
                    for(int i=0;i<Data.Schools.Length;i++)
                        held+=(i==0?"":"     ")+Data.Schools[i][0]+" "+me.Count(i)+"/6";
                    held="永久强化 "+owned+"/24      "+held;
                } else if(owned>0) {
                    for(int i=0;i<Data.Cards.Length;i++) if((me.Cards&(1u<<i))!=0)
                        held+=(held==""?"":"   /   ")+AbilityCard(me.Role,i)[0];
                    held="已获得    "+held;
                } else held=endless?"每波结算都能选一次，集齐 6 张主系卡后解锁单波战术":"选择一张强化，带入下一场战斗";
                Label(page,held,0,306,20,Sub,1470);
                int relic=me.LastRelic;
                if(relic>=0) Label(page,Data.Relics[relic][0]+"   ·   "+Data.Relics[relic][1],0,361,22,Sun);
            }
        }
        readonly Text[] coreHud=new Text[2];
        readonly float[] coreFlash=new float[4];
        float tierAt;
        public void PulseCore(int school,bool upgraded)
        {
            if(school<0 || school>=4) return;
            if(upgraded) tierAt=Time.unscaledTime+2.3f;
            else coreFlash[school]=Time.unscaledTime+.58f;
        }
        void BuildHud(Player p)
        {
            tierAt=0; Array.Clear(coreFlash,0,4);
            if(p.Tactic>=0) {
                float x=p.Secondary>=0?-424:-556;
                var tint=C(0x82ef92);
                Panel(page,x,304,122,32,Alpha(Dark,.82f),7);
                Mark(page,tacticIcons[p.Tactic],x-40,304,23,tint);
                Label(page,Data.Tactics[p.Tactic][0],x+15,304,16,tint,83);
            }
            for(int j=0;j<2;++j) {
                int school=j==0?p.Primary:p.Secondary;
                coreHud[j]=null;
                if(school<0) continue;
                float x=-688+j*132;
                Panel(page,x,304,122,32,Alpha(Dark,.82f),7);
                Mark(page,schoolIcons[school],x-40,304,23,SchoolColor(school));
                coreHud[j]=Label(page,"",x+15,304,16,Paper,83);
            }
        }
        void RefreshBuild(State s,Player p)
        {
            for(int j=0;j<2;j++) {
                if(!coreHud[j]) continue;
                int school=j==0?p.Primary:p.Secondary;
                if(school<0) continue;
                bool active=coreFlash[school]>Time.unscaledTime;
                int ticks=school==0?s.Hunt:school==1?s.Surge:school==2?s.Frost:s.Emergency>0?s.Emergency:p.ToolLock;
                string status=Data.Schools[school][1];
                if(ticks>0) status=(ticks/(float)Data.Hz).ToString("0.0")+"s";
                if(active && school>=2) status="已触发";
                if(j==0 && tierAt>Time.unscaledTime) status="一阶激活";
                var text=coreHud[j];
                text.color=active?Paper:SchoolColor(school);
                text.text=status;
            }
        }
    }
}
