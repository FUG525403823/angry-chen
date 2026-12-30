using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using WatchTime=System.Diagnostics.Stopwatch;
using V=UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class Overlay
    {
        public bool PickForProof(int id)
        {
            if(!picks[id].interactable) return false;
            picks[id].onClick.Invoke();
            return true;
        }
        public bool BoardShown=>board!=null && board.Root && board.Root.gameObject.activeInHierarchy;
    }
    internal sealed partial class RemixGame
    {
        bool duelProof,duelTiming,duelImages,duelDone;
        int requestSeat,firstTotal,desiredRole,observedLife,nextReport;
        bool drawFirst,sawExtra;
        long matchStart;
        uint runStart,lastSample;
        string expectedCareer;
        DuelPath duelPath;
        Sample trialPose;
        bool jumped,knelt,exercised,replayed;
        int views,allSeen;
        List<long> costs;
        long perfStart,perfLast;
        void SetupDuelProof()
        {
            if(Arg("-proofOnline")=="1") {
                if(!Online || onlineServer==null || Arg("-acserver")!=null) {
                    DuelFail("public server configuration required");return;
                }
            } else {
                if(!int.TryParse(Arg("-proofParty"),out int port) || port<1 || port>65535) {
                    DuelFail("loopback port required");return;
                }
                string endpoint="127.0.0.1:"+port;
                if(Arg("-acserver")!=null && (Online || Address!=endpoint)) {DuelFail("direct endpoint");return;}
                Online=false;Address=endpoint;
            }
            duelProof=true;
            Debug.Log("[duel] online server="+Online);
            int.TryParse(Arg("-proofRoom"),out partyRoom);
            int.TryParse(Arg("-proofSeat"),out requestSeat);
            int.TryParse(Arg("-proofSize"),out partySize);
            dropPlanned=Arg("-proofDrop")=="1";
            duelTiming=Arg("-proofTiming")=="1";
            drawFirst=Arg("-proofDraw")=="1";
            travelProof=Arg("-proofTravel")=="1";
            duelImages=Arg("-proofImages")=="1" && !duelTiming;
            if(partySize<2 || partySize>8 || requestSeat<0 || requestSeat>=partySize || Map>1) {
                DuelFail("invalid duel");return;
            }
            if(duelTiming) costs=new List<long>(12000);
            desiredRole=requestSeat/2;
            if(int.TryParse(Arg("-proofHero"),out int pick) && pick>=0 && pick<4) desiredRole=pick;
            Nick=new[]{"陈sir","柠檬汽水","棉花糖","羊毛经销商","银铃","夜班巡逻队员","海盐","蓝莓派"}[requestSeat];
            if(requestSeat%2==1) {
                // Simulate a rich save only in the isolated proof directory.
                Record.kills=998;Record.wins=Record.runs=56;Record.breaks=77;Record.coins=5678;
                Record.Select(desiredRole);
                Record.suits=63;Record.weapons=262143;Record.gadgets=63;
                Record.kits[Record.role]=new FieldKit(6,7,6,7).Packed;
                Record.skin=1;Record.mods=63;Record.tool=2;Record.contract=3;SaveCareer();
            }
            expectedCareer=JsonUtility.ToJson(Record);
            firstTotal=Duels.total.played;
            FrameLimit=duelTiming?144:60;
            if(requestSeat!=0) Quality=0;
            ApplyVideo();
            Debug.Log("[duel] start seat="+requestSeat+" size="+partySize+" map="+Map+" timing="+duelTiming);
        }
        void DuelFail(string why)
        {
            Debug.LogError("[duel] "+why);
            duelDone=true;Application.Quit(4);
        }
        bool DuelOutage()
        {
            if(!dropPlanned || session==null || !session.Connected) return false;
            if(!dropStarted && session.State.Phase==Phase.Fight && session.State.Elapsed>=385) {
                dropStarted=true;wakeAt=Clock+2.74f;
                oldPort=session.LocalPort;heldSeat=session.Slot;heldCode=session.Code;
            }
            return dropStarted && Clock<wakeAt;
        }
        void DuelFrame(string file) {if(duelImages) Capture(file);}
        void DriveDuelProof()
        {
            if(duelDone || Clock-proofStart<.44f) return;
            if(page==Page.Home) {
                if(!captured.Contains("home") && duelImages) {DuelFrame("home");return;}
                if(!ui.ClickForProof("多人对战")) DuelFail("home button");
                return;
            }
            if(page==Page.Versus) {
                if(!captured.Contains("entry") && duelImages) {DuelFrame("entry");return;}
                ui.SubmitPartyProof(partyRoom);return;
            }
            if(page==Page.Connect || page==Page.Load) return;
            if(session==null || !session.Connected || !session.State.PvP) { DuelFail("no link");return; }
            var s=session.State;var me=session.Me;
            if(session.Resuming) return;
            if(dropStarted && Clock>=wakeAt && oldPort!=session.LocalPort) {
                dropVerified=session.Slot==heldSeat && session.Code==heldCode;
            }
            if(page==Page.Lobby) {
                if(replayed) {
                    if(Duels.total.played!=firstTotal+2) {DuelFail("career rematch");return;}
                    Leave();LibraryTab=9;Show(Page.Library);
                    DuelFrame("library");
                    bool valid=JsonUtility.ToJson(Record)==expectedCareer && !DuelSaveWarning &&
                        VersusCareer.Open(duelFile).total.played==firstTotal+2;
                    if(!valid) {DuelFail("career isolation");return;}
                    Debug.Log("[duel] PASS played=2 role="+desiredRole+" reconnect="+dropVerified+" life="+observedLife);
                    duelDone=true;Application.Quit(0);return;
                }
                if(session.Pending || me.Ready) return;
                if(session.Slot==s.Host && s.Map!=Map) {
                    if(CanEditRoom) ui.ClickForProof(Data.Courts[Map*2].Name);
                    return;
                }
                if(me.Role!=desiredRole) {ui.PickForProof(desiredRole);return;}
                if(gearDirty || me.Kit.Suit!=Record.KitFor(desiredRole).Suit || me.Skin!=Record.PreviewSkin(desiredRole)) return;
                if(captured.Add("announced")) {
                    File.WriteAllText(Path.Combine(proof,"room.txt"),session.Code.ToString());
                    Debug.Log("[duel] lobby seat="+session.Slot+" skin="+me.Skin+" suit="+me.Kit.Suit);
                }
                if(s.CountSide(0)+s.CountSide(1)!=partySize || s.Map!=Map || !s.Balanced) return;
                if(lobbyStart==0) lobbyStart=Clock;
                if(Clock-lobbyStart<.7f) return;
                if(session.Slot==s.Host && duelImages && !captured.Contains("room")) {DuelFrame("room");return;}
                ui.ReadyForProof();return;
            }
            if(travelProof) {Traverse(s);return;}
            if(page==Page.End) {
                proofBoard=false;
                if(captured.Add("end"+s.Instance)) {
                    bool nilDraw=drawFirst && !replayed;
                    if(nilDraw) {
                        double seconds=(WatchTime.GetTimestamp()-matchStart)/(double)WatchTime.Frequency;
                        if(!sawExtra || !s.Overtime || s.Winner!=2 || s.Red+s.Blue!=0 || Duels.total.tied!=1 ||
                           s.MVP!=-1 || Duels.total.mvps!=0 ||
                           Math.Abs(seconds-Data.PvMatchSeconds-Data.PvExtraSeconds)>2) {
                            DuelFail("draw clock or record "+seconds);return;
                        }
                        Debug.Log("[duel] full draw seconds="+seconds.ToString("F2"));
                    }
                    if(s.Forfeit || (!nilDraw && s.Red+s.Blue==0) || DuelSaveWarning || Duels.total.played!=firstTotal+s.Instance ||
                       Duels.Record(s,session.Slot,session.Code) || JsonUtility.ToJson(Record)!=expectedCareer ||
                       VersusCareer.Open(duelFile).total.played!=Duels.total.played) {
                        DuelFail("score or career");return;
                    }
                    if(!jumped || !knelt || !exercised || dropPlanned && !dropVerified) {
                        DuelFail("missing actions "+jumped+" "+knelt+" "+exercised+" "+dropVerified);return;
                    }
                    Debug.Log("[duel] result "+s.Red+"-"+s.Blue+" mvp="+s.MVP+" run="+s.Run+
                        " kills="+me.Kills+" deaths="+me.Deaths+" shots="+me.Shots+" max="+session.PeakPacket+
                        " assists="+me.Assists+" damage="+me.Damage+" best="+me.Best+" overtime="+s.Overtime);
                    if(!replayed) DuelFrame("result");
                    resumeAt=Clock+.93f;
                }
                if(Clock>resumeAt && !me.Ready && !session.Pending) ui.ReadyForProof(replayed);
                return;
            }
            if(page!=Page.Battle) return;
            if(runStart!=s.Run) {
                replayed=runStart!=0;
                runStart=s.Run;duelPath=new DuelPath();lastSample=0;trialPose=default;
                matchStart=WatchTime.GetTimestamp();nextReport=15*Data.Hz;
                if(me.Hp!=Data.PvHealth[desiredRole] || me.Kit.Upgrades!=0 || me.Kit.Gadget!=0 ||
                   me.Mods!=0 || me.Tool!=0 || me.Contract!=0 || me.Cards!=0 || me.Role!=desiredRole ||
                   me.Kit.Suit!=Record.KitFor(desiredRole).Suit || me.Skin!=Record.PreviewSkin(desiredRole)) {
                    DuelFail("loadout");return;
                }
                string details=Feedback.Details(s.Map,me.Role,0,s.SideSize);
                if(!details.Contains(s.Court.Name) || details.Contains("难度")) {DuelFail("feedback topic");return;}
                Debug.Log("[duel] fight run="+runStart+" size="+s.SideSize+" hp="+me.Hp+" area="+s.Court.Name);
            }
            if(duelTiming) {DuelFrames(s);return;}
            if(s.Tick!=lastSample) {
                lastSample=s.Tick;
                if(s.Elapsed<64) {
                    trialPose=new Sample {Yaw=me.Yaw,Z=0};
                    if(s.Elapsed>10 && s.Elapsed<49) trialPose.Held=Held.Crouch;
                    if(s.Elapsed>4 && captured.Add("jump"+s.Instance)) {
                        if(session.Press(Op.Jump,trialPose)) BeginJump();
                    }
                    if(s.Elapsed>49 && captured.Add("ping"+s.Instance)) session.Press(Op.Ping,trialPose);
                } else if(drawFirst && !replayed) {
                    trialPose=new Sample {Yaw=me.Yaw};
                    if(s.Overtime && !sawExtra) {
                        sawExtra=true;DuelFrame("overtime");
                        Debug.Log("[duel] overtime elapsed="+s.Elapsed+" left="+s.Time);
                    }
                } else trialPose=duelPath.Input(session);
                if(s.Elapsed>=nextReport) {
                    nextReport+=15*Data.Hz;
                    Debug.Log("[duel] elapsed="+s.Elapsed+" score="+s.Red+"-"+s.Blue+" shots="+me.Shots+
                              " at="+me.At.X+","+me.At.Z+" life="+me.Life+" hp="+me.Hp);
                }
            }
            pose=trialPose;
            jumped|=!me.Grounded && me.Height>.33f;knelt|=me.Crouched;
            if(s.Elapsed>74 && s.Elapsed<119) proofBoard=true;
            else proofBoard=false;
            if(s.Elapsed>80 && proofBoard && ui.BoardShown) {exercised=true;DuelFrame("board");}
            observedLife=Math.Max(observedLife,me.Life);
            if(s.Elapsed>13 && s.Elapsed<36) DuelFrame("jump");
            if(s.Elapsed>60 && s.Elapsed<75) DuelFrame("spawn");
            if(s.Elapsed>132 && s.Elapsed<170) DuelFrame("route");
            if(me.Hp<=0 && me.Respawn>30 && me.Respawn<125) DuelFrame("death");
            if(me.Life>1 && me.Immune>65) DuelFrame("return");
            if(me.Fury>0 && me.Hp>0 && me.Shots>1) DuelFrame("skill");
            if(me.Hp>0 && me.Shots>2 && me.LastHit>0) DuelFrame("action");
        }
        void DuelFrames(State s)
        {
            if(lastSample!=s.Tick) {trialPose=duelPath.Lineup(session);lastSample=s.Tick;}
            pose=trialPose;
            int seen=0;
            for(int i=0;i<8;i++) {
                if(i==session.Slot) continue;
                var p=s.Players[i];
                if(!p.Present || !p.Online || p.Hp<=0) continue;
                V pos=DuelPosition(i)+V.up*(p.Eye-p.Height);
                var image=view.WorldToViewportPoint(pos);
                if(image.z>.4f && image.x>.035f && image.x<.965f && image.y>.05f && image.y<.95f &&
                    allies[i].Root.gameObject.activeSelf && s.Court.Visible(session.Me.At,session.Me.Eye,p.At,p.Eye)) ++seen;
            }
            long now=WatchTime.GetTimestamp();
            if(perfStart==0) {
                if(seen==7 && s.Elapsed>550 && DuelPath.InPosition(s)) {
                    perfStart=perfLast=now;
                    Debug.Log("[duel] timing start "+Screen.width+"x"+Screen.height+" quality="+Quality);
                } else if(s.Elapsed>3200) {
                    foreach(var p in s.Players) Debug.Log("[duel] at "+p.At.X+" "+p.At.Z+" hp="+p.Hp);
                    DuelFail("lineup only "+seen);
                }
                return;
            }
            ++views;if(seen==7) ++allSeen;
            costs.Add(now-perfLast);perfLast=now;
            if(now-perfStart<30L*WatchTime.Frequency) return;
            costs.Sort();
            double Percentile(int n)=>costs[(costs.Count*n+99)/100-1]*1000.0/WatchTime.Frequency;
            double p95=Percentile(95),p99=Percentile(99);
            string metrics="frames="+views+" allSeen="+allSeen+" p95="+p95.ToString("F3")+" p99="+p99.ToString("F3")+
                " median="+Percentile(50).ToString("F3")+" max="+Percentile(100).ToString("F3");
            Debug.Log("[duel] "+metrics);
            File.WriteAllText(Path.Combine(proof,"timing.txt"),metrics);
            if(views<900 || allSeen<views*.95f || Screen.width!=1920 || Screen.height!=1080 ||
               p95>20 || p99>33 || session.Reconnections>0) {DuelFail("timing failed");return;}
            Debug.Log("[duel] PASS 1080p");duelDone=true;Application.Quit(0);
        }
    }
}
