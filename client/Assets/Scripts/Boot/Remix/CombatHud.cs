using System;
using UnityEngine;
using UnityEngine.UI;
using static Ac.Remix.Art;
using V = UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class Overlay
    {
        Text health, gun, ammo, rage, dash, tool, target, clock, tip, damage, boss, score, exitVotes;
        static readonly string[] News={"","流星雨  ·  远离落点","突袭  ·  羊群加速","狂欢  ·  周期补弹和怒气"};
        Bar hpBar, rageBar, progressBar;
        PanelInk flash;
        readonly Text[] tags=new Text[4];
        readonly RectTransform[] reticle=new RectTransform[4];
        readonly RectTransform[] marker=new RectTransform[4];
        readonly Text[] threats=new Text[8];
        float hitAt=-10;
        void HeadsUp(RemixGame g)
        {
            var link=g.Link;
            var s=link.State;
            var level=Data.Maps[s.Map];
            tipLava=Label(page,"",0,-249,23,Sun,640,TextAnchor.MiddleCenter,false,2);
            beacon=Label(page,"",0,0,27,Aqua,240,TextAnchor.MiddleCenter,false,2);
            flash=Panel(page,0,0,3200,2100,Color.clear);
            Panel(page,-559,-366,400,101,Alpha(Dark,.9f),19);
            Panel(page,-754,-366,9,101,Aqua,19);
            string meta=s.Mode==Mode.Endless?"   /   第 "+s.Wave+" 波"+(s.Wave%3==0?"  精英":""):
                s.Mode==Mode.Tour?"   /   第 "+(s.Stage/2+1)+" 幕":"";
            Label(page,level.Name+meta,-538,-391,20,Aqua,364,TextAnchor.MiddleLeft);
            exitVotes=Label(page,"",567,-301,20,Paper,440,TextAnchor.MiddleCenter,false,2);
            target=Label(page,"",-539,-351,25,Paper,364,TextAnchor.MiddleLeft);
            Panel(page,0,-392,185,63,Dark,19);
            clock=Label(page,"",0,-393,35,Paper,200,TextAnchor.MiddleCenter,true);
            boss=Label(page,"",0,-324,27,Sun,640,TextAnchor.MiddleCenter,false,2);
            progressBar=new Bar(page,0,-292,450,10,Coral);
            Panel(page,615,-384,289,64,Alpha(Dark,.89f),19);
            score=Label(page,"",615,-385,22,Sun);
            for(int i=0;i<4;++i)
            {
                tags[i]=Label(page,"",-581,-275+i*42,21,Paper,339,TextAnchor.MiddleLeft,false,2);
                var pivot=Rect(page,"Aim",0,0,1,1);
                pivot.localRotation=Quaternion.Euler(0,0,90*i);
                Panel(pivot,0,-17,6,16,Dark);
                reticle[i]=Panel(pivot,0,-17,3,13,Color.white).rectTransform;
                var feedback=Rect(page,"Hit",0,0,1,1);
                feedback.localRotation=Quaternion.Euler(0,0,45+90*i);
                marker[i]=Panel(feedback,0,-17,4,15,Sun).rectTransform;
            }
            Panel(page,0,0,7,7,Dark); Panel(page,0,0,4,4,Paper);
            damage=Label(page,"",72,-60,34,Sun,460,TextAnchor.MiddleCenter,false,2,true);
            tip=Label(page,"",0,201,27,Paper,1400,TextAnchor.MiddleCenter,false,2);
            Panel(page,-539,359,431,116,Alpha(Dark,.93f),23);
            Panel(page,-724,354,48,48,Coral,10);
            Label(page,"+",-724,350,38,Paper,100,TextAnchor.MiddleCenter,true);
            health=Label(page,"",-516,335,25,Paper,318,TextAnchor.MiddleLeft);
            hpBar=new Bar(page,-518,366,323,18,Aqua);
            rageBar=new Bar(page,-518,391,323,9,Sun);
            Panel(page,596,353,334,127,Alpha(Dark,.93f),22);
            gun=Label(page,"",602,316,23,Aqua);
            ammo=Label(page,"",599,369,42,Paper,320,TextAnchor.MiddleCenter,true);
            Panel(page,49,381,679,71,Alpha(Dark,.89f),21);
            dash=Label(page,"",-161,379,21,Paper);
            rage=Label(page,"",56,379,21,Sun);
            tool=Label(page,"",260,379,21,Aqua);
            for(int i=0;i<threats.Length;++i) threats[i]=Label(page,"",0,0,23,Coral,240,TextAnchor.MiddleCenter,false,2);
        }
        public void Confirm(Effect e)
        {
            if (!damage) return;
            hitAt=Time.unscaledTime;
            damage.text= ((e.Flags&2)!=0?"砰！  ":"") + e.Amount;
            damage.color=(e.Flags&1)!=0?Sun:Color.white;
        }
        static string Cool(int ticks) => ticks<=0?"就绪": (ticks/(float)Data.Hz).ToString("0.0")+"s";
        void RefreshBattle(RemixGame game, Camera view)
        {
            var link=game.Link;
            var s=link.State;
            var p=link.Me;
            float since=Time.unscaledTime-hitAt;
            bool isBoss=s.Goal==Goal.Captain || s.Goal==Goal.King;
            boss.text=isBoss?Data.Maps[s.Map].Boss:"";
            float ratio=s.Progress/(float)Math.Max(1,s.Required);
            progressBar.Set(isBoss ? 1-ratio:ratio);
            clock.text=TimeText(s.Time);
            clock.color=s.Time<500?Coral:Paper;
            target.text=isBoss?"击倒首领    "+Mathf.Max(0,s.Required-s.Progress)+" HP":"清剿羊群     "+s.Slain+" / "+s.Quota;
            if (s.Escorts>0) target.text="破盾   /   剩余护卫 "+s.Escorts;
            health.text="陈 SIR    "+p.Hp+" / "+p.MaxHp+(p.Shield>0?"   +"+p.Shield:"");
            hpBar.Set((float)p.Hp/p.MaxHp); rageBar.Set(p.Rage*.01f);
            rage.text="F  狂暴  "+(p.Fury>0?Cool(p.Fury):p.Rage>=100?"就绪":p.Rage+"%");
            gun.text=p.Reload>0?"正在装填  "+Cool(p.Reload):Data.Weapons[p.Gun].Name;
            ammo.text=p.Ammo[p.Gun].ToString("00")+" / "+(p.Gun==0?"∞":p.Reserve[p.Gun].ToString("00"));
            ammo.color=p.Ammo[p.Gun]==0?Coral:Paper;
            dash.text="空格  闪避  "+Cool(p.DashLock);
            tool.text="G  急救  "+Cool(p.ToolLock);
            score.text=(s.Combo>0?"弹射 ×"+s.Combo:"击杀 "+p.Kills)+"     得分 "+s.Score;
            string hint=s.Elapsed<350?Data.Maps[s.Map].Tip:"";
            GoalHint(game,view,ref hint);
            if (s.Escorts>0) hint="击倒标记护卫解除护盾，获得弹药与治疗";
            if (p.Ammo[p.Gun]==0 && p.Reload==0) hint=p.Reserve[p.Gun]==0?"弹药耗尽   按 1 切手枪":"按 R 装填";
            if(p.Hp==0) hint=p.SelfSave && s.Team==1?"长按 E 自救   ·   本局仅一次":"已倒下，等待队友救援";
            flash.color=Alpha(Coral,Mathf.Clamp01(p.LastHit/18f)*.22f);
            for(int i=0;i<4;++i)
            {
                var ally=s.Players[i];
                bool show=ally.Present && i!=link.Slot;
                tags[i].text=show?ally.Name+"    "+(!ally.Online?"重连中":ally.Hp==0?"倒下":ally.Hp+" HP"):"";
                tags[i].color=ally.Hp>0?Paper:Coral;
                if(show && ally.Hp==0 && V.Distance(XZ(ally.At),game.Feet)<3 && p.Hp>0) hint="长按 E 救援  "+ally.Name;
                marker[i].gameObject.SetActive(since<.14f);
                reticle[i].anchoredPosition=new Vector2(0,(game.Pose.Held&Held.Aim)!=0?11:17);
            }
            if(p.Revive>0) hint="救援中   "+(p.Revive*100/150)+"%";
            if(s.Mode==Mode.Endless) {
                int votes=0, online=0;
                foreach(var mate in s.Players) if(mate.Online) { ++online; if(mate.WantsOut) ++votes; }
                exitVotes.text=(p.WantsOut?"X  取消撤离":"X  投票撤离")+"    "+votes+" / "+(online/2+1);
                if(s.Incident>0 && s.Incident<News.Length) tipLava.text=News[s.Incident];
            }
            tip.text=hint;
            damage.gameObject.SetActive(since<.38f);
            damage.rectTransform.anchoredPosition=new Vector2(83,45+Mathf.Min(.4f,since)*126);
            // Show off-screen threats around the reticle, including the last stranded straggler.
            int n=0;
            for(int i=0;i<link.Herd.Count && n<threats.Length;++i)
            {
                var row=link.Herd.Rows[i];
                var point=XZ(row.At,row.Radius*2+.32f);
                var projected=view.WorldToViewportPoint(point);
                if (projected.z>0 && projected.x>.03f && projected.x<.97f && projected.y>.08f && projected.y<.94f)
                {
                    if(row.Intent!=Intent.Windup && row.Intent!=Intent.Dizzy && (row.Flags&32)==0 && row.Elite==0) continue;
                    var label=threats[n++];
                    label.rectTransform.anchoredPosition=new Vector2((projected.x-.5f)*Screen.width/Root.lossyScale.x,
                        (projected.y-.5f)*Screen.height/Root.lossyScale.y);
                    label.text=row.Intent==Intent.Windup?"冲锋！":(row.Flags&32)!=0?"护卫":row.Elite>0?"精英":"破绽";
                    label.color=row.Intent==Intent.Windup?Coral:Sun;
                }
                else {
                    V diff=point-game.Feet;
                    if((row.Flags&32)==0 && diff.sqrMagnitude>155 && link.Herd.Count>3 && row.Breed!=Breed.Boss) continue;
                    float angle=Mathf.Atan2(diff.x,diff.z)-game.Pose.Yaw*Mathf.Deg2Rad;
                    var label=threats[n++];
                    label.rectTransform.anchoredPosition=new Vector2(Mathf.Sin(angle)*427,Mathf.Cos(angle)*236);
                    label.text=((row.Flags&32)!=0?"护卫 ":"")+(Mathf.Sin(angle)<0?"◀ ":"▶ ")+Mathf.RoundToInt(diff.magnitude)+"m";
                    label.color=row.Breed==Breed.Boss?Sun:Coral;
                }
            }
            while(n<threats.Length) threats[n++].text="";
        }
    }
}
