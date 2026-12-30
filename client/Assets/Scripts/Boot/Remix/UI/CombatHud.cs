using System;
using UnityEngine;
using UnityEngine.UI;
using static Ac.Remix.Art;
using V = UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class Overlay
    {
        Text location, health, reserve, ammo, target, clock, tip, damage, boss, score, exitVotes, shields, combo;
        static readonly string[] News={"","流星雨","兽群突袭","狂欢补给"};
        Meter hpBar, clipBar, progressBar, barrierBar;
        Text barrierHelp, heroNotice;
        Ability rage, dash, tool, gadget;
        Text gadgetCount;
        DamageCompass flash;
        GameObject shieldRoot, scope;
        Emblem weapon, targetIcon, reloadIcon;
        readonly Text[] tags=new Text[4];
        readonly Transform[] tagRoots=new Transform[4];
        readonly Meter[] tagBars=new Meter[4];
        readonly Meter[] heads=new Meter[Data.MaxChains];
        readonly Emblem[] tagIcons=new Emblem[4];
        readonly RectTransform[] reticle=new RectTransform[4];
        GameObject centerDot;
        RectTransform bossContact;
        Emblem contactCrown, contactArrow;
        Text contactMeters;
        int contactTenths;
        readonly RectTransform[] marker=new RectTransform[4];
        readonly Text[] threats=new Text[8];
        readonly Emblem[] arrows=new Emblem[8];
        float hitAt=-10;
        int hitValue,hitFlags;
        uint hitGroup;
        Color hitInk;
        int reloadTotal;
        void CoopHeader(RemixGame g,State s,bool bossFight)
        {
            Panel(page,-667,-387,171,52,Alpha(Dark,.88f),12);
            if(bossFight) BossPlate(s);
            else {
                location=Label(page,"",-337,-389,19,Aqua,216,TextAnchor.MiddleCenter,false,2);
                targetIcon=Mark(page,Icon.Sheep,-720,-388,41,Sun);
                target=Digits(page,"",-640,-390,28,Paper,142);
                Panel(page,0,-397,145,48,Alpha(Dark,.85f),10);
                clock=Digits(page,"",0,-401,32,Paper);
                boss=Label(page,"",0,-320,25,Sun,440,TextAnchor.MiddleCenter,false,2);
                progressBar=Rail(page,0,-357,222,7,Aqua);
            }
            if(s.Mode==Mode.Endless) {
                Panel(page,-515,-387,116,52,Alpha(Dark,.85f),12);
                Mark(page,Icon.Wave,-549,-388,30,Aqua);
                Digits(page,s.Wave.ToString("00"),-502,-390,26,Aqua,72);
                string key=g.Key(Bind.Extract);
                float cap=Mathf.Clamp(16+key.Length*11,33,99);
                Panel(page,681-cap*.5f,-330,151+cap,41,Alpha(Dark,.86f),9);
                Panel(page,619-cap*.5f,-329,cap,25,Paper,5);
                Digits(page,key,619-cap*.5f,-330,key.Length>7?12:17,Dark);
                Mark(page,Icon.Exit,650,-329,30,Aqua);
            }
            exitVotes=Digits(page,"",713,-331,21,Paper);
            if(bossFight && s.BossId>=12) for(int i=0;i<heads.Length;i++) {
                heads[i]=Rail(page,0,0,98,7,Aqua);
                heads[i].gameObject.SetActive(false);
            }
            Panel(page,683,-387,153,52,Alpha(Dark,.85f),12);
            Mark(page,Icon.Star,638,-387,31,Sun);
            score=Digits(page,"",704,-389,25,Paper,100);
            combo=Digits(page,"",544,-389,26,Sun);
        }
        void RefreshCoopHeader(RemixGame game,State s,Player p,bool isBoss)
        {
            boss.text=isBoss?Data.BossNames[s.BossId]:"";
            float ratio=s.Progress/(float)Math.Max(1,s.Required);
            int parts=s.Goal==Goal.King?4:isBoss?3:
                s.Mode==Mode.Tour && s.Goal==Goal.Escort?2:
                s.Mode==Mode.Tour && s.Goal==Goal.Hold || s.Mode<=Mode.Tour && s.Goal==Goal.Cull?3:1;
            progressBar.Set(isBoss?1-ratio:ratio,parts);
            RefreshBuild(s,p);
            if(!isBoss) location.text=Data.Maps[s.Map].Region(game.Feet.x,game.Feet.z);
            clock.text=TimeText(s.Time);
            clock.color=s.Time<500?Coral:Paper;
            targetIcon.Shape=s.Barrier>0?Icon.ShieldBreak:isBoss?Icon.Crown:
                s.Goal==Goal.Escort||s.Transporting?Icon.Truck:s.Goal==Goal.Hold?Icon.Shield:
                s.Goal==Goal.Evac?(s.Picked==15?Icon.Exit:Icon.Crate):Icon.Sheep;
            target.text=isBoss?Mathf.CeilToInt((1-ratio)*100)+"%":s.Slain+" / "+s.Quota;
        }
        void RefreshTools(State s,Player p)
        {
            float maxTool=Data.Hz*(p.Contract==5?27:18)*((p.Relics&32)!=0?.75f:1f);
            if(p.Tactic==2) maxTool*=.5f;
            if(p.Primary==3 && (p.Halfway || p.Count(3)>=1)) maxTool*=1-Data.ToolDiscount*.01f;
            tool.Set(1-p.ToolLock/maxTool,p.ToolLock);
            if(gadget!=null) {
                gadget.Set(s.GadgetUses==0?0:1-s.GadgetLock/(float)Data.GadgetCooldown,s.GadgetLock);
                gadgetCount.text=s.GadgetUses.ToString();
                gadgetCount.color=s.GadgetUses>0?Aqua:Sub;
            }
        }
        void HeadsUp(RemixGame g)
        {
            var link=g.Link;
            var s=link.State;
            var p=link.Me;
            var shadow=Panel(page,0,446,364,4200,Alpha(Dark,.94f),0,0);
            shadow.rectTransform.localRotation=Quaternion.Euler(0,0,90);
            var top=Panel(page,0,-458,294,4200,Alpha(Dark,.75f),0,0);
            top.rectTransform.localRotation=Quaternion.Euler(0,0,-90);
            scope=Mark(page,Icon.Scope,0,0,807,Alpha(C(0x0a1229),.86f)).gameObject;
            scope.SetActive(false);
            flash=Rect(page,"Incoming",0,0,1600,900).gameObject.AddComponent<DamageCompass>();
            flash.raycastTarget=false;
            tipLava=Label(page,"",0,-226,21,Sun,640,TextAnchor.MiddleCenter,false,2);
            beacon=Label(page,"",0,0,23,Aqua,240,TextAnchor.MiddleCenter,false,2);
            bool bossFight=s.Goal==Goal.King || s.Goal==Goal.Captain;
            if(!s.PvP) CoopHeader(g,s,bossFight);
            for(int i=0;i<4;++i)
            {
                if(!s.PvP && s.Team>1 && link.Slot!=i) {
                    int line=i<link.Slot?i:i-1;
                    var card=tagRoots[i]=Panel(page,-636,-309+line*55,226,45,Alpha(Dark,.77f),9).transform;
                    tagIcons[i]=Mark(card,Icon.Team,-87,-2,27,Aqua);
                    tags[i]=Nameplate(card,22,-7,165,18);
                    tagBars[i]=Rail(card,22,10,160,5,Aqua);
                } else tagRoots[i]=null;
                var pivot=Rect(page,"Aim",0,0,1,1);
                pivot.localRotation=Quaternion.Euler(0,0,90*i);
                reticle[i]=Panel(pivot,0,-17,5,15,Dark).rectTransform;
                Panel(reticle[i],0,0,2.6f,12,Color.white);
                var feedback=Rect(page,"Hit",0,0,1,1);
                feedback.localRotation=Quaternion.Euler(0,0,45+90*i);
                marker[i]=Panel(feedback,0,-19,4,14,Sun).rectTransform;
            }
            centerDot=Panel(page,0,0,7,7,Dark).gameObject;
            Panel(centerDot.transform,0,0,4,4,Paper);
            bossContact=null;
            if(bossFight) {
                bossContact=Panel(page,0,-108,92,33,Alpha(Dark,.87f),8).rectTransform;
                contactCrown=Mark(bossContact,Icon.Crown,-28,0,25,Sun);
                contactMeters=Digits(bossContact,"",13,-1,18,Paper,57);
                contactArrow=Mark(bossContact,Icon.Down,0,0,23,Sun);
                contactTenths=-1;
                bossContact.gameObject.SetActive(false);
            }
            damage=Digits(page,"",68,-47,30,Sun,340,TextAnchor.MiddleCenter,3);
            heroNotice=Label(page,"",0,155,26,Sun,940,TextAnchor.MiddleCenter,false,3);
            tip=Label(page,"",0,202,21,Paper,650,TextAnchor.MiddleCenter,false,2);

            if(!s.PvP) BuildHud(p);
            // Health reads from the outside in. No panel covers the weapon.
            Panel(page,-612,368,282,79,Alpha(Dark,.89f),17,.75f);
            Panel(page,-713,361,47,42,Coral,9);
            Mark(page,Icon.Med,-713,361,32,Paper);
            health=Digits(page,"",-618,355,53,Paper,119,TextAnchor.MiddleLeft,2);
            hpBar=Rail(page,-615,397,264,11,Aqua);
            shieldRoot=Rect(page,"Armor",-529,362,104,36).gameObject;
            Mark(shieldRoot.transform,Icon.Shield,-26,0,26,C(0x6acce9));
            shields=Digits(shieldRoot.transform,"",23,-2,25,C(0xa6efff),61,TextAnchor.MiddleLeft,2);

            Panel(page,612,368,282,79,Alpha(Dark,.89f),17,.75f);
            weapon=Mark(page,Icon.Rifle,525,359,67,Paper);
            ammo=Digits(page,"",609,355,53,Paper,97,TextAnchor.MiddleRight,2);
            Panel(page,676,362,4,31,Sun,8);
            reserve=Digits(page,"",724,361,25,Paper,65,TextAnchor.MiddleLeft,2);
            clipBar=Rail(page,609,397,264,11,Sun);
            reloadIcon=Mark(page,Icon.Reload,525,359,39,Sun);
            float shift=p.Kit.Gadget==0?0:-41;
            dash=new Ability(page,Icon.Dash,shift-87,Aqua,55);
            SkillHud(g,p,shift);
            if(!s.PvP) tool=new Ability(page,p.Tool==0?Icon.Med:p.Tool==1?Icon.Snow:Icon.Crate,shift+87,Aqua,55);
            gadget=null;
            if(p.Kit.Gadget!=0) {
                int index=p.Kit.Gadget-1;
                gadget=new Ability(page,GadgetIcon(index),123,GadgetTint(index),55);
                Panel(page,147,391,28,21,Dark,5);
                gadgetCount=Digits(page,"",147,390,16,Aqua,31);
            }
            if(s.PvP) DuelHud(g);
            else for(int i=0;i<threats.Length;++i) {
                threats[i]=Label(page,"",0,0,18,Coral,200,TextAnchor.MiddleCenter,false,2);
                arrows[i]=Mark(page,Icon.Down,0,0,23,Coral);
                var shade=arrows[i].gameObject.AddComponent<Shadow>();
                shade.effectColor=Dark;shade.effectDistance=new Vector2(1,-2);
            }
            reloadTotal=0;hitAt=-10;hitGroup=0;
        }
        public void Hurt(Effect e)
        {
            if(flash) flash.Notice(e);
        }
        public void Confirm(Effect e,uint group,Surface surface)
        {
            if(!damage) return;
            if(group!=hitGroup) { hitGroup=group;hitValue=hitFlags=0; }
            hitValue+=e.Amount;
            hitFlags|=e.Flags;
            hitAt=Time.unscaledTime;
            damage.text=hitValue.ToString();
            hitInk=(hitFlags&1)!=0?Sun:surface==Surface.Shield?Aqua:Paper;
            for(int i=0;i<marker.Length;++i)
                marker[i].GetComponent<PanelInk>().color=(hitFlags&2)!=0?Coral:surface==Surface.Shield?Aqua:Sun;
        }
        // If the camera overlaps a fading boss, even its overhead marker can
        // be off screen. Show the bearing relative to the player's current yaw.
        bool ContactBearing(RemixGame game,Sheep row,bool charging)
        {
            if(!bossContact || game.Link.Me.Hp<=0) return false;
            V gap=XZ(row.At)-game.Feet;
            float range=bossContact.gameObject.activeSelf?4.1f:3.65f;
            if(gap.sqrMagnitude>range*range) return false;
            float angle=Mathf.Atan2(gap.x,gap.z)-game.Pose.Yaw*Mathf.Deg2Rad;
            float x=Mathf.Sin(angle),y=Mathf.Cos(angle);
            bossContact.anchoredPosition=new Vector2(193*x,107*y);
            contactArrow.rectTransform.anchoredPosition=new Vector2(55*x,26*y);
            contactArrow.rectTransform.localRotation=Quaternion.Euler(0,0,180-angle*Mathf.Rad2Deg);
            int tenths=Mathf.RoundToInt(gap.magnitude*10);
            if(contactTenths!=tenths) {
                contactTenths=tenths;
                contactMeters.text=(tenths*.1f).ToString("0.0")+"m";
            }
            contactCrown.color=contactArrow.color=charging || row.Intent==Intent.Rush?Coral:
                game.Link.State.Barrier>0?C(0x6acce9):row.Intent==Intent.Dizzy?Aqua:Sun;
            return true;
        }
        // The ground stripe can be below the field of view in a sword fight.
        // Use only replicated windups, and only if the charge lane meets us.
        static string CloseRush(RemixGame game)
        {
            var link=game.Link;
            var herd=link.Herd;
            int nearest=-1;
            float closest=8f;
            for(int i=0;i<herd.Count;i++) {
                var row=herd.Rows[i];
                if((row.Breed!=Breed.Boss && row.Breed!=Breed.Ram && row.Breed!=Breed.Copper) || (row.Flags&64)!=0 ||
                   (row.Intent!=Intent.Windup && row.Intent!=Intent.Rush)) continue;
                V gap=game.Feet-XZ(row.At);
                V local=Quaternion.Euler(0,-row.Yaw,0)*gap;
                if(local.z<=0 || Mathf.Abs(local.x)>=row.Radius+.73f || gap.sqrMagnitude>=closest*closest) continue;
                nearest=i;
                closest=gap.magnitude;
            }
            if(nearest<0) return "";
            var danger=herd.Rows[nearest];
            var toward=XZ(danger.At)-game.Feet;
            if(V.Dot(Quaternion.Euler(0,game.Pose.Yaw,0)*V.forward,toward)<closest*.5f)
                return "冲撞来袭   ·   转身面向目标";
            if(danger.Intent==Intent.Windup)
                return "冲撞蓄力   "+(danger.Timer/(float)Data.Hz).ToString("0.0")+" 秒";
            return link.Me.ParryLock>0 || link.Me.Dash>0 ? "冲撞来袭" : "冲撞来袭   ·   "+game.Key(Bind.Aim)+" 弹反";
        }
        void WormBars(Session link,Camera view)
        {
            int active=0,visible=0;
            for(int i=0;i<link.Herd.Count;i++) {
                var row=link.Herd.Rows[i];
                if(!row.Worm || row.Hp<=0) continue;
                ++active;
                if(row.Intent==Intent.Burrow) continue;
                float lift=row.Intent==Intent.Leap?Mathf.Sin(row.Timer*6*Mathf.Deg2Rad)*2.15f:0;
                var p=view.WorldToViewportPoint(XZ(row.At,2.58f+lift));
                if(visible==heads.Length || p.z<1 || p.x<.04f || p.x>.96f || p.y<.1f || p.y>.83f) continue;
                var bar=heads[visible++];
                bar.gameObject.SetActive(true);
                bar.rectTransform.anchoredPosition=new Vector2((p.x-.5f)*Screen.width/Root.lossyScale.x,
                    (p.y-.5f)*Screen.height/Root.lossyScale.y);
                bar.color=row.Intent==Intent.Dizzy?Sun:row.Intent==Intent.Rush?Coral:Aqua;
                bar.Set(row.Hp/(float)row.MaxHp);
            }
            while(visible<heads.Length) heads[visible++].gameObject.SetActive(false);
            if(active==0) return;
            if(active>1) barrierHelp.text=active+" 截";
        }
        void RefreshBattle(RemixGame game, Camera view)
        {
            var link=game.Link;
            var s=link.State;
            var p=link.Me;
            float since=Time.unscaledTime-hitAt;
            bool isBoss=s.Goal==Goal.Captain || s.Goal==Goal.King;
            if(!s.PvP) RefreshCoopHeader(game,s,p,isBoss);
            bool low=p.Hp<=p.MaxHp*.3f;
            health.text=p.Hp.ToString();
            health.color=low?Coral:Paper;
            hpBar.color=low?Coral:Aqua;
            hpBar.Set((float)p.Hp/p.MaxHp,Mathf.Clamp(Mathf.RoundToInt(p.MaxHp/10f),5,16));
            shieldRoot.SetActive(p.Shield>0);
            if(p.Shield>0) shields.text=p.Shield.ToString();
            RefreshSkill(s,p);
            int moveLock=Math.Max(p.Bound,p.DashLock);
            dash.Set(p.Bound>0?0:1-moveLock/(float)Math.Max(1,p.DashCooldown),moveLock);
            if(!s.PvP) RefreshTools(s,p);
            int loaded=p.Ammo[p.Gun], max=p.Capacity[p.Gun];
            weapon.Shape=WeaponMark(p.Weapon);
            weapon.color=p.Kit.Upgraded(p.Gun)?Sun:Paper;
            weapon.gameObject.SetActive(p.Reload==0);
            reloadIcon.gameObject.SetActive(p.Reload>0);
            if(p.Reload>0) {
                reloadIcon.rectTransform.localRotation=Quaternion.Euler(0,0,-Time.unscaledTime*265);
                reloadTotal=Mathf.Max(p.Reload,reloadTotal);
            } else reloadTotal=0;
            ammo.text=loaded.ToString();
            ammo.color=loaded*5<=max?Coral:Paper;
            reserve.text=p.Gun==0?"∞":p.Reserve[p.Gun].ToString();
            clipBar.color=p.Reload>0?Aqua:loaded*5<=max?Coral:Sun;
            if(p.Reload>0) clipBar.Set(1-p.Reload/(float)reloadTotal);
            else clipBar.Set(loaded/(float)Math.Max(1,max),Mathf.Max(max<=32?max:10,1));
            if(p.Melee) {
                float remaining=p.Gun==1?p.ParryLock:p.Cooldown;
                ammo.text=remaining>0?(remaining/Data.Hz).ToString("0.0"):"✓";
                ammo.color=p.Stagger>0?Coral:p.Parry>0?Sun:Aqua;
                reserve.text=p.Combo>0?"×"+p.Combo:"";
                clipBar.color=ammo.color;
                clipBar.Set(1-remaining/(p.Gun==1?Data.ParryCooldown:Data.Weapons[p.Weapon].Interval));
            }
            string hint="";
            if(!s.PvP) {
                score.text=s.Score.ToString();
                combo.text=s.Combo>1?"×"+s.Combo:"";
                GoalHint(game,view,ref hint);
            }
            if (!p.Melee && p.Ammo[p.Gun]==0 && p.Reload==0) hint=p.Reserve[p.Gun]==0?game.Key(Bind.Pistol)+"   切换手枪":game.Key(Bind.Reload)+"   装填";
            string ammoHint=s.PvP?"":game.SupplyHint();
            if(ammoHint.Length!=0) hint=ammoHint;
            if(isBoss) {
                ShieldHint(game,view,ref hint);
                RefreshSignature(game);
            }
            if(isBoss && s.BossId>=12) WormBars(link,view);
            if(!s.PvP && p.Hp==0) hint=p.SelfSave && s.Team==1?"长按 "+game.Key(Bind.Use)+" 自救":"等待救援";
            flash.UpdateView((RectTransform)Root.parent,view,p);
            bool sight=p.Hp>0 && !game.Inspecting;
            bool aiming=(game.Pose.Held&Held.Aim)!=0 && p.Reload==0 && !s.Carrying;
            bool scoped=p.Weapon==7 && aiming;
            scope.SetActive(sight && scoped);
            centerDot.SetActive(sight);
            // Project the authoritative half-angle into this canvas. Keep a
            // small open gap even when a rested first shot is perfectly true.
            float halfHeight=Root.parent is RectTransform canvas?canvas.rect.height*.5f:450;
            float radius=halfHeight*Mathf.Tan(game.AimSpread*Mathf.Deg2Rad)/
                Mathf.Tan(.5f*view.fieldOfView*Mathf.Deg2Rad);
            var pattern=Data.Patterns[p.Weapon];
            for(int i=0;i<4;++i)
            {
                var ally=s.Players[i];
                if(tagRoots[i]) {
                    tagRoots[i].gameObject.SetActive(ally.Present);
                    if(ally.Present) {
                        Color accent=!ally.Online?Sub:ally.Hp*3<=ally.MaxHp?Coral:Aqua;
                        tags[i].text=ally.Name;
                        tags[i].color=ally.Online?Paper:Sub;
                        tagIcons[i].Shape=!ally.Online?Icon.Clock:ally.Hp<=0?Icon.Med:ally.Bound>0?Icon.Lock:
                            WeaponMark(ally.Weapon);
                        tagBars[i].color=accent;
                        tagIcons[i].color=ally.Bound>0?Sun:accent;
                        tagBars[i].Set(ally.Hp/(float)ally.MaxHp,5);
                        if(ally.Online && ally.Hp==0 && V.Distance(XZ(ally.At),game.Feet)<3 && p.Hp>0)
                            hint="长按 "+game.Key(Bind.Use)+" 救援";
                    }
                }
                marker[i].gameObject.SetActive(since<.174f);
                if(since<.174f) {
                    float pulse=Mathf.Clamp01(1-since/.174f);
                    marker[i].anchoredPosition=new Vector2(0,16+13*pulse*pulse);
                    marker[i].localScale=V.one*((hitFlags==0?.86f:1.1f)*(.62f+.71f*pulse));
                }
                reticle[i].gameObject.SetActive(!scoped && sight);
                // The arms are 90 degrees apart. Project the same two axes
                // used for ray tests, including the short gun's flat fan.
                float extent=radius*((i&1)==0?pattern.SpreadY:pattern.SpreadX);
                float gap=p.Melee || s.Carrying?16:Mathf.Max(aiming?11:13,extent+7.5f);
                reticle[i].anchoredPosition=new Vector2(0,gap);
            }
            if(p.Revive>0) hint="救援   "+(p.Revive*100/p.RescueTicks)+"%";
            if(s.Mode==Mode.Endless) {
                int votes=0, online=0;
                foreach(var mate in s.Players) if(mate.Online) { ++online; if(mate.WantsOut) ++votes; }
                exitVotes.text=votes+" / "+(online/2+1);
                exitVotes.color=p.WantsOut?Aqua:Paper;
                if(s.Incident>0 && s.Incident<News.Length && s.Elapsed<190) tipLava.text=News[s.Incident];
            }
            if(!s.PvP) heroNotice.text=game.HeroToast;
            tip.color=Paper;
            if(p.Stagger>0) {
                hint="僵直  "+(p.Stagger/(float)Data.Hz).ToString("0.0"); tip.color=Coral;
            } else if(p.Riposte>0 && p.Weapon==5) { hint="反击";tip.color=Aqua; }
            else if(!s.PvP && p.Weapon==5 && p.Hp>0 && !s.Carrying && p.Revive==0) {
                string incoming=CloseRush(game);
                if(incoming.Length>0) { hint=incoming;tip.color=Coral; }
            }
            tip.text=hint;
            damage.gameObject.SetActive(since<.44f);
            if(since<.44f) {
                float fade=Mathf.Clamp01((.44f-since)*7.7f);
                float pop=1-Mathf.SmoothStep(0,1,since/.117f);
                damage.color=Alpha(hitInk,fade);
                damage.rectTransform.localScale=V.one*(1+.32f*pop+((hitFlags&1)!=0?.16f:0));
                damage.rectTransform.anchoredPosition=new Vector2(75+since*23,39+since*114);
            }
            if(s.PvP) {RefreshDuel(game,view,since);return;}
            int n=0;
            bool touching=false;
            for(int i=0;i<link.Herd.Count;++i)
            {
                var row=link.Herd.Rows[i];
                bool charging=row.Intent==Intent.Windup && (row.Flags&64)==0;
                if(row.Intent==Intent.Burrow) continue;
                if(row.Breed==Breed.Boss && !touching && ContactBearing(game,row,charging)) {
                    touching=true;
                    continue;
                }
                if(n==threats.Length) continue;
                var point=XZ(row.At,row.Radius*2+.32f);
                var projected=view.WorldToViewportPoint(point);
                bool guard=(row.Flags&32)!=0;
                if (projected.z>0 && projected.x>.03f && projected.x<.97f && projected.y>.08f && projected.y<.94f)
                {
                    if(!charging && row.Intent!=Intent.Dizzy && !guard && row.Elite==0 && (row.Flags&8)==0) continue;
                    var label=threats[n];var glyph=arrows[n++];
                    label.rectTransform.anchoredPosition=new Vector2((projected.x-.5f)*Screen.width/Root.lossyScale.x,
                        (projected.y-.5f)*Screen.height/Root.lossyScale.y);
                    label.text=guard&&!charging?(s.BossId==1?"鼓手":s.BossId==7?"黄金护卫":"能源护卫"):
                        row.Elite>0&&!charging?Data.Elites[row.Elite-1][0]:"";
                    glyph.rectTransform.anchoredPosition=label.rectTransform.anchoredPosition;
                    glyph.rectTransform.localRotation=Quaternion.identity;
                    glyph.gameObject.SetActive(label.text.Length==0);
                    glyph.Shape=charging?Icon.Warning:guard?Icon.ShieldBreak:(row.Flags&8)!=0?Icon.Target:Icon.Star;
                    label.color=glyph.color=charging?Coral:(row.Flags&8)!=0?Aqua:Sun;
                } else {
                    V diff=point-game.Feet;
                    if(!guard && diff.sqrMagnitude>155 && link.Herd.Count>3 && row.Breed!=Breed.Boss) continue;
                    float angle=Mathf.Atan2(diff.x,diff.z)-game.Pose.Yaw*Mathf.Deg2Rad;
                    threats[n].text="";
                    var glyph=arrows[n++];
                    glyph.gameObject.SetActive(true);glyph.Shape=Icon.Down;
                    glyph.rectTransform.anchoredPosition=new Vector2(Mathf.Sin(angle)*410,Mathf.Cos(angle)*221);
                    glyph.rectTransform.localRotation=Quaternion.Euler(0,0,180-angle*Mathf.Rad2Deg);
                    glyph.color=guard||row.Breed==Breed.Boss?Sun:Coral;
                }
            }
            if(bossContact && bossContact.gameObject.activeSelf!=touching) bossContact.gameObject.SetActive(touching);
            while(n<threats.Length) {threats[n].text="";arrows[n++].gameObject.SetActive(false);}
        }
    }
}
