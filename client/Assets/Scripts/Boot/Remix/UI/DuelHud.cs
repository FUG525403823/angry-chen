using UnityEngine;
using UnityEngine.UI;
using static Ac.Remix.Art;
using V=UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class Overlay
    {
        DuelMap plan;
        Text redCount,blueCount,winLimit,duelLocation,duelHit,duelAmmo,duelTime,duelDeath,duelRespawn,duelTotals;
        Text boardTitle;
        Emblem teamPing,signalFlag;
        int signalLife;
        RectTransform deathCard;
        readonly Emblem[] mapIcons=new Emblem[8],brotherIcons=new Emblem[3],scanContact=new Emblem[8];
        readonly RectTransform[] badges=new RectTransform[8],newsStrips=new RectTransform[4],mates=new RectTransform[3];
        readonly Text[] ident=new Text[8],mateLabel=new Text[3],offender=new Text[4],loser=new Text[4];
        readonly Meter[] vitality=new Meter[8],mateHp=new Meter[3];
        readonly Emblem[] instrument=new Emblem[4];
        readonly Text[] cause=new Text[4];
        uint duelTick,feedSerial,feedSecond;
        int spokenTime;
        bool overtimeShown;
        void DuelHud(RemixGame game)
        {
            var link=game.Link;
            var s=link.State;var me=link.Me;
            duelTick=feedSerial=feedSecond=0;spokenTime=301;overtimeShown=false;
            Panel(page,0,-394,572,64,Alpha(Dark,.91f),14);
            for(int k=0;k<2;k++) {
                int x=k==0?-1:1;
                Panel(page,x*184,-394,196,62,Alpha(SideColor(k),.29f),13);
                Panel(page,x*281,-394,7,62,SideColor(k),13);
                Label(page,SideText(k),x*218,-395,23,SideColor(k),79);
                if(me.Side==k) Panel(page,x*218,-375,55,3,Sun,1);
            }
            redCount=Digits(page,"0",-133,-398,43,Paper,89);
            blueCount=Digits(page,"0",133,-398,43,Paper,89);
            duelTime=Digits(page,"05:00",0,-398,34,Paper,183);
            Panel(page,0,-340,246,36,Alpha(Dark,.84f),11);
            winLimit=Label(page,"目标击杀   "+s.Limit,0,-340,19,Paper,247);
            duelHit=Label(page,"",0,71,20,Sun,321,TextAnchor.MiddleCenter,false,2);
            var radar=Panel(page,-645,-302,224,238,Alpha(Dark,.88f),9).transform;
            plan=Rect(radar,"Plan",0,-10,201,201).gameObject.AddComponent<DuelMap>();
            plan.Show(s.Court,me.Height);
            for(int k=0;k<2;k++) {
                var site=s.Court.Zones[k];
                var pos=plan.Position(new Point(site.X,site.Z));
                Label(plan.transform,k==0?"A":"B",pos.x,-pos.y,16,
                    k==0?C(0xffad7c):C(0x7cefff),22,TextAnchor.MiddleCenter,true,1.45f);
            }
            duelLocation=Label(radar,"",0,102,18,Paper,217);
            teamPing=Mark(plan.transform,Icon.Flag,0,0,19,Sun);
            signalLife=0;
            signalFlag=Mark(page,Icon.Flag,0,0,32,Sun);
            signalFlag.gameObject.AddComponent<Shadow>().effectDistance=new Vector2(2,-2);
            for(int i=0;i<8;i++) {
                var marker=mapIcons[i]=Mark(plan.transform,Icon.Down,0,0,17,Paper);
                marker.gameObject.SetActive(false);
                var plate=badges[i]=Rect(page,"Calls",0,0,202,50);
                Panel(plate,0,0,154,30,Alpha(Dark,.79f),7);
                ident[i]=Nameplate(plate,0,-1,144,17);
                ident[i].alignment=TextAnchor.MiddleCenter;
                vitality[i]=Rail(plate,0,15,145,4,Paper);
                plate.gameObject.SetActive(false);
                scanContact[i]=Mark(page,Icon.Crosshair,0,0,34,Sun);
                scanContact[i].gameObject.SetActive(false);
            }
            for(int i=0;i<3;i++) {
                var card=mates[i]=Panel(page,-644,-147+i*49,225,42,Alpha(Dark,.8f),9).rectTransform;
                brotherIcons[i]=Mark(card,Icon.Team,-85,0,26,SideColor(me.Side));
                mateLabel[i]=Nameplate(card,23,-6,165,17);
                mateHp[i]=Rail(card,23,10,164,5,SideColor(me.Side));
            }
            for(int j=0;j<4;j++) {
                var strip=newsStrips[j]=Panel(page,556,-388+j*46,403,39,Alpha(Dark,.82f),9).rectTransform;
                offender[j]=Nameplate(strip,-108,0,149,18);
                offender[j].alignment=TextAnchor.MiddleRight;
                loser[j]=Nameplate(strip,108,0,149,18);
                instrument[j]=Mark(strip,Icon.Rifle,0,0,33,Paper);
                cause[j]=Label(strip,"",0,-13,12,Sun,100,TextAnchor.MiddleCenter,false,1);
                strip.gameObject.SetActive(false);
            }
            duelAmmo=Label(page,"",609,308,21,Paper,311,TextAnchor.MiddleCenter,false,2);
            Label(page,SideText(me.Side)+"  /  "+Data.Roles[me.Role][0]+"     "+Data.PvHealth[me.Role]+" HP",
                -606,307,21,SideColor(me.Side),341,TextAnchor.MiddleCenter,false,2);
            Label(page,game.Key(Bind.Dash)+"   闪避",-174,367,18,Paper,104,TextAnchor.MiddleCenter,false,2);
            Label(page,game.Key(Bind.Scores)+"   计分板      "+game.Key(Bind.Ping)+"   标点",203,367,18,Sub,321,TextAnchor.MiddleCenter,false,2);
            deathCard=Panel(page,0,16,776,217,Alpha(Dark,.945f),29).rectTransform;
            Mark(deathCard,Icon.Skull,-303,-27,66,Coral);
            duelDeath=Label(deathCard,"",39,-55,25,Paper,613);
            duelDeath.resizeTextForBestFit=true;duelDeath.resizeTextMinSize=14;duelDeath.resizeTextMaxSize=25;
            duelDeath.horizontalOverflow=HorizontalWrapMode.Wrap;
            duelTotals=Label(deathCard,"",34,-6,21,Sub,623);
            duelRespawn=Label(deathCard,"",0,56,28,Sun,723);
            deathCard.gameObject.SetActive(false);
            board=new DuelBoard(page,3,false);
            boardTitle=Label(board.Root,s.Court.Name,0,-306,24,Paper,800,TextAnchor.MiddleCenter,false,2);
            board.Root.gameObject.SetActive(false);
        }
        static string DuelWeapon(int weaponId)=>weaponId==9?"断空斩":Data.Weapons[weaponId].Name;
        void RefreshDuel(RemixGame game,Camera view,float since)
        {
            var link=game.Link;var s=link.State;var p=link.Me;
            bool alive=p.Hp>0;
            board.Root.gameObject.SetActive(game.ShowBoard);
            if(game.ShowBoard) {
                boardTitle.text=s.Court.Name+"   /   "+s.SideSize+"v"+s.SideSize+"   /   目标 "+s.Limit;
                board.Render(link);
            }
            deathCard.gameObject.SetActive(!alive && !game.ShowBoard);
            if(!alive) {
                if(p.Killer>=0) {
                    var killer=s.Players[p.Killer];
                    duelDeath.text=killer.Name+"   ·   "+DuelWeapon(p.Cause)+"   击败了你";
                } else duelDeath.text="已阵亡";
                duelTotals.text="本次存活    造成伤害   "+p.Dealt+"       承受伤害   "+p.Taken;
                duelRespawn.text=(p.Respawn/(float)Data.Hz).ToString("0.0")+" 秒后复活";
                tip.text="";
            }
            duelHit.text=since<.42f?(hitFlags&1)!=0?"爆头":(hitFlags&2)!=0?"击杀确认":"":"";
            plan.Show(s.Court,p.Height);
            var from=view.transform.position;
            Point eyeXZ=new Point(from.x,from.z);
            var canvas=(RectTransform)Root.parent;
            bool Project(RectTransform glyph,V at) {
                var q=view.WorldToViewportPoint(at);
                if(q.z<.32f || q.x<.025f || q.x>.975f || q.y<.06f || q.y>.94f) return false;
                glyph.anchoredPosition=new Vector2((q.x-.5f)*canvas.rect.width,(q.y-.5f)*canvas.rect.height);
                return true;
            }
            int count=0;
            for(int i=0;i<8;i++) {
                var other=s.Players[i];
                var plate=badges[i];
                bool self=i==link.Slot,ally=other.Side==p.Side;
                bool exists=other.Present && other.Hp>0;
                bool marked=exists && other.Marked>0 && !ally;
                bool blip=exists && (ally || marked);
                mapIcons[i].gameObject.SetActive(blip);
                if(blip) {
                    var icon=mapIcons[i];
                    icon.rectTransform.anchoredPosition=plan.Position(marked?other.Contact:other.At);
                    icon.Shape=marked?Icon.Crosshair:Icon.Down;
                    icon.rectTransform.localRotation=Quaternion.Euler(0,0,marked?0:180-(self?game.Pose.Yaw:other.Yaw));
                    icon.color=self?Sun:marked?C(0xf989ff):SideColor(other.Side);
                }
                V point=game.DuelPosition(i);
                V head=point+V.up*(other.Eye-other.Height);
                bool visible=!self && exists && (from-head).sqrMagnitude>1.6f &&
                    s.Court.Visible(eyeXZ,from.y,new Point(head.x,head.z),head.y) &&
                    Project(plate,head+V.up*.63f);
                plate.gameObject.SetActive(visible);
                if(visible) {
                    ident[i].text=other.Name;
                    ident[i].color=vitality[i].color=other.Immune>0?Sun:SideColor(other.Side);
                    vitality[i].Set((float)other.Hp/other.MaxHp,5);
                }
                bool contact=marked && !visible && Project(scanContact[i].rectTransform,XZ(other.Contact,other.ContactY));
                scanContact[i].gameObject.SetActive(contact);
                if(!self && other.Present && ally && count<mates.Length) {
                    var line=mates[count];
                    line.gameObject.SetActive(true);
                    mateLabel[count].text=other.Name;
                    brotherIcons[count].Shape=!other.Online?Icon.Clock:other.Hp<=0?Icon.Skull:WeaponMark(other.Weapon);
                    brotherIcons[count].color=other.Online?SideColor(p.Side):Sub;
                    mateHp[count].Set((float)other.Hp/other.MaxHp,5);
                    ++count;
                }
            }
            while(count<mates.Length) mates[count++].gameObject.SetActive(false);
            teamPing.gameObject.SetActive(s.PingTime>0);
            if(s.PingTime>0) {
                teamPing.rectTransform.anchoredPosition=plan.Position(s.Ping);
                if(signalLife<s.PingTime) game.DuelSignal(XZ(s.Ping,s.PingY));
            }
            signalLife=s.PingTime;
            V pingPoint=XZ(s.Ping,s.PingY);
            V before=V.MoveTowards(pingPoint,from,.076f);
            bool flag=s.PingTime>0 && s.Court.Visible(eyeXZ,from.y,new Point(before.x,before.z),before.y)
                && Project(signalFlag.rectTransform,pingPoint+V.up*.24f);
            signalFlag.gameObject.SetActive(flag);
            if(duelTick==s.Tick) return;
            duelTick=s.Tick;
            duelLocation.text=s.Court.Area(p.At,p.Height);
            redCount.text=s.Red.ToString();blueCount.text=s.Blue.ToString();
            duelTime.text=TimeText(s.Time);
            duelTime.color=s.Overtime?Sun:s.Time<=30*Data.Hz?RedInk:Paper;
            winLimit.text=s.Overtime?"加时    ·    领先即胜":"目标击杀    "+s.Limit;
            duelAmmo.text=DuelWeapon(p.Weapon);
            int seconds=(s.Time+Data.Hz-1)/Data.Hz;
            bool start=s.Overtime && !overtimeShown;
            if(seconds!=spokenTime || start) {
                if(start || seconds==60 || seconds==30 || seconds<=10) game.DuelTone(start?7:10,.42f);
                spokenTime=seconds;overtimeShown=s.Overtime;
            }
            tipLava.text=seconds<=10?"剩余 "+seconds+" 秒":seconds==60 || seconds==30?"剩余 "+seconds+" 秒":"";
            if(s.Overtime && seconds>=28) tipLava.text="加时开始";
            else if(p.Immune>0) tipLava.text="复活保护   "+(p.Immune/(float)Data.Hz).ToString("0.0")+" 秒";
            ShowFrags(game);
        }
        void ShowFrags(RemixGame game)
        {
            var link=game.Link;var s=link.State;
            uint serial=s.FeedCount>0?s.Feed[s.FeedCount-1].Serial:0;
            if(serial==feedSerial && s.Tick/5==feedSecond) return;
            feedSecond=s.Tick/5;
            heroNotice.text="";
            int count=0;
            for(int n=s.FeedCount-1;n>=0;--n) {
                var f=s.Feed[n];
                if(s.Tick-f.Tick>5*Data.Hz) break;
                var killer=s.Players[f.Attacker];var victim=s.Players[f.Victim];
                bool own=f.Attacker==link.Slot,assist=(f.Assists&(1<<link.Slot))!=0;
                if(count<4) {
                    newsStrips[count].gameObject.SetActive(true);
                    offender[count].text=killer.Name;offender[count].color=SideColor(killer.Side);
                    loser[count].text=victim.Name;loser[count].color=SideColor(victim.Side);
                    instrument[count].Shape=f.Weapon==9?Icon.Blade:WeaponMark(f.Weapon);
                    instrument[count].color=own?Sun:Paper;
                    cause[count].text=f.Head?"爆头":f.Weapon==9?"剑气":"";
                    ++count;
                }
                if(s.Tick-f.Tick>2*Data.Hz || heroNotice.text.Length!=0) continue;
                if(own || assist || f.Streak>=3) {
                    string streak=f.Streak>=3?"   "+f.Streak+" 连杀":"";
                    heroNotice.text=own?(f.Head?"爆头击杀   ":"击杀   ")+victim.Name+streak:
                        assist?"助攻   "+victim.Name:killer.Name+streak;
                    heroNotice.color=own?Sun:assist?Aqua:SideColor(killer.Side);
                    if(f.Serial>feedSerial) game.DuelTone(own?21:assist?4:7,own?.56f:.34f);
                }
            }
            feedSerial=serial;
            while(count<4) newsStrips[count++].gameObject.SetActive(false);
        }
    }
    internal sealed partial class RemixGame
    {
        public void DuelSignal(V at)=>audioRig.Play(7,at,false,.65f);
        public void DuelTone(int sound,float gain)=>audioRig.Play(sound,view.transform.position,true,gain);
    }
}
