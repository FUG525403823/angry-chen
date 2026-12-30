using System.IO;
using UnityEngine;
using UnityEngine.UI;
using static Ac.Remix.Art;

namespace Ac.Remix
{
    internal sealed partial class Overlay
    {
        // Use the actual buttons, including their visibility and enable state.
        public bool ClickForProof(string title)
        {
            foreach(var b in page.GetComponentsInChildren<Button>())
                if(b.interactable && b.transform.parent.name=="Button • "+title) {
                    b.onClick.Invoke();
                    return true;
                }
            return false;
        }
        public bool ChooseForProof(Mode mode,int map,int difficulty,int boss=0)
        {
            if(!ClickForProof(ModeNames[(int)mode])) return false;
            if(mode==Mode.Challenge) {
                if(!ClickForProof(Families[boss/6]) || !ClickForProof(Data.BossNames[boss]) || chosenBoss!=boss) return false;
            } else if(mode>=Mode.Cull) mapChoices[map].onClick.Invoke();
            return ClickForProof(Difficulties[difficulty]) && pending==mode && level==difficulty &&
                (mode<=Mode.Tour || (mode==Mode.Challenge?Data.BossHome[chosenBoss]:chosenMap)==map);
        }
        public bool ReadyForProof(bool back=false)
        {
            var b=back ? backButton : readyButton;
            if(!b || !b.interactable || !b.gameObject.activeInHierarchy) return false;
            b.onClick.Invoke();
            return true;
        }
    }

    // Explicit online runs use the installed endpoint. Other tests stay on loopback.
    internal sealed partial class RemixGame
    {
        bool partyProof, dropPlanned, dropStarted, dropVerified, leaveHost, migrated;
        int partyRoom, repeats, partySize=4;
        float wakeAt, lobbyStart;
        bool circuit, recreated, selected;
        int firstCode, firstSlot;
        uint beforeDrop, readyEpoch;
        int oldPort, heldSeat, heldCode;
        void SetupPartyProof()
        {
            bool online=Arg("-proofOnline")=="1";
            int.TryParse(Arg("-proofParty"),out int port);
            if(!online && (port<=0 || port>65535)) return;
            if(online && (!Online || onlineServer==null)) {
                Debug.LogError("[proof] missing public server configuration");Application.Quit(4);return;
            }
            partyProof=true;
            partyShop=Arg("-proofPartyShop")=="1";
            circuit=Arg("-proofCircuit")=="1";
            if(int.TryParse(Arg("-proofSize"),out int size)) partySize=Mathf.Clamp(size,2,4);
            Online=online;
            if(!online) Address="127.0.0.1:"+port;
            Debug.Log("[proof] online server="+Online);
            int.TryParse(Arg("-proofRoom"),out partyRoom);
            int.TryParse(Arg("-proofAgain"),out repeats);
            repeats=Mathf.Clamp(repeats,0,3);
            int.TryParse(Arg("-proofSeat"),out int seat);
            Nick=new[]{"陈sir","雪团","棉花糖","月背牧场巡逻队员"}[Mathf.Clamp(seat,0,3)];
            leaveHost=Arg("-proofLeaveHost")=="1";
            dropPlanned=Arg("-proofDrop")=="1";
            FrameLimit=60;
            ApplyVideo();
        }
        bool SimulateOutage()
        {
            if(duelProof) return DuelOutage();
            if(!partyProof || !dropPlanned || session==null || !session.Connected) return false;
            var s=session.State;
            bool breakHere=Mode==Mode.Tour ? s.Phase==Phase.Vote && s.Stage==2 :
                s.Phase==Phase.Fight && s.Run==1 && s.Played>=140;
            if(Mode==Mode.Challenge && ChallengeBoss>=12 && observedChains<2 && s.Played<600) breakHere=false;
            if(!dropStarted && breakHere) {
                // Force a socket change after the server marks this seat offline.
                dropStarted=true;
                beforeDrop=s.Instance;
                heldSeat=session.Slot; heldCode=session.Code; oldPort=session.LocalPort;
                wakeAt=Clock+(Mode==Mode.Tour?4.25f:2.64f);
                Debug.Log("[proof] offline on "+s.Phase+" instance="+beforeDrop+" slot="+heldSeat);
            }
            return dropStarted && Clock<wakeAt;
        }
        bool SelectForParty(State s)
        {
            bool changed=circuit && s.Run==2;
            string suffix=recreated?"-new":changed?"-changed":"";
            var mode=changed?Mode.Endless:Mode;
            int map=changed?(Map+1)%6:mode<=Mode.Tour?0:Map;
            int level=changed?(Difficulty+1)%2:Difficulty;
            if(page==Page.Select) {
                if(!selected) {
                    if(!ui.ChooseForProof(mode,map,level,ChallengeBoss)) {
                        Debug.LogError("[proof] menu selection failed");Application.Quit(4);return true;
                    }
                    Capture("select"+suffix);
                    selected=true;
                    resumeAt=Clock+.45f;
                } else if(Clock>=resumeAt && CanEditRoom) ui.ClickForProof("确认选关");
                return true;
            }
            if(captured.Add("room-code"+suffix)) {
                lobbyStart=Clock;
                selected=false;
                if(!changed) {
                    File.WriteAllText(Path.Combine(proof,"room"+suffix+".txt"),session.Code.ToString());
                    firstCode=session.Code; firstSlot=session.Slot;
                } else if(firstCode!=session.Code || firstSlot!=session.Slot || session.Me.Ready ||
                        s.Played!=0 || s.Score!=0 || session.Me.Cards!=0 || session.Me.Shots!=0) {
                    Debug.LogError("[proof] returning to lobby lost identity or kept match state");
                    Application.Quit(4);return true;
                }
                Debug.Log("[proof] joined slot="+session.Slot+" lobby="+suffix);
            }
            if(Clock-lobbyStart>55) {Debug.LogError("[proof] lobby timeout");Application.Quit(4);return true;}
            int online=0;
            foreach(var mate in s.Players) if(mate.Present && mate.Online) ++online;
            if(online!=partySize || session.Pending) return true;
            bool matches=s.Mode==mode && s.Map==map && s.Difficulty==level && (mode!=Mode.Challenge || s.BossId==ChallengeBoss);
            if(session.Slot==s.Host && !selected) {
                // A guest readies under the old settings before the host changes them.
                if(!matches && !s.Players[1].Ready) return true;
                if(CanEditRoom) ui.ClickForProof("关卡与难度");
                return true;
            }
            if(!matches) {
                if(session.Slot!=s.Host && !session.Me.Ready && readyEpoch!=s.Epoch &&
                    ui.ReadyForProof()) readyEpoch=s.Epoch;
                return true;
            }
            if(captured.Add("complete-lobby"+suffix)) {
                if(session.Me.Ready || session.Slot!=s.Host && ui.ClickForProof("关卡与难度")) {
                    Debug.LogError("[proof] stale ready or guest authority");Application.Quit(4);return true;
                }
                resumeAt=Clock+.82f;
                Debug.Log("[proof] settings synced mode="+mode+" map="+map+" difficulty="+level+" epoch="+s.Epoch);
            }
            if(Clock>=resumeAt-.45f) Capture("lobby"+suffix);
            if(Clock>=resumeAt && readyEpoch!=s.Epoch && ui.ReadyForProof()) readyEpoch=s.Epoch;
            return true;
        }
        bool DriveParty()
        {
            if(page==Page.Home) {ui.ClickForProof("联机组队");Capture("network");return true;}
            if(page==Page.Network) {
                if(recreated && firstSlot!=0) {
                    var path=Path.Combine(proof,"..","seat-0","room-new.txt");
                    if(!File.Exists(path) || !int.TryParse(File.ReadAllText(path),out partyRoom)) return true;
                }
                ui.SubmitPartyProof(partyRoom);return true;
            }
            if(session==null || !session.Connected || session.Resuming) return true;
            var s=session.State;
            if(partyShop && ReviewPartyShop(s)) return true;
            if(page==Page.Lobby || page==Page.Select) return SelectForParty(s);
            if(leaveHost && s.Phase==Phase.Fight && s.Run==1 && s.Played>=200) {
                if(session.Slot==0) {
                    Debug.Log("[proof] host leaving fight played="+s.Played);
                    Leave(); Application.Quit(); return true;
                }
                if(!migrated && !s.Players[0].Present && s.Host==1) {
                    migrated=true;
                    Debug.Log("[proof] host handed over in fight to slot="+s.Host+" played="+s.Played);
                    Capture("handover");
                }
            }
            if(dropStarted && !dropVerified) {
                if(Clock<wakeAt || s.Phase!=Phase.Fight) return true;
                if(session.Slot!=heldSeat || session.Code!=heldCode || session.LocalPort==oldPort ||
                    s.Instance!=beforeDrop+(Mode==Mode.Tour?1:0) || s.Map!=scenery.Map || prepared!=s.Instance ||
                    session.Me.Primary!=heldSeat ||
                    resetOn!=s.Instance || session.Reconnections!=1 ||
                    partyShop && (session.Me.Kit.Packed!=Record.Kit.Packed || s.GadgetUses!=Data.GadgetUses-1)) {
                    Debug.LogError("[proof] did not rejoin new scene"); Application.Quit(4);return true;
                }
                dropVerified=true;
                Debug.Log("[proof] caught up instance="+s.Instance+" map="+s.Map+" slot="+session.Slot);
                Capture("returned");
            }
            if(page==Page.Battle && s.Stage==0 && s.Wave==1 && s.Elapsed<60 && captured.Add("builds-"+s.Run)) {
                for(int i=0;i<s.Players.Length;++i) {
                    var player=s.Players[i];
                    if(player.Present && (player.Primary!=i || player.Secondary>=0 || player.Cards!=0)) {
                        Debug.LogError("[proof] opening mismatch on seat "+i);Application.Quit(4);return true;
                    }
                }
                Debug.Log("[proof] independent opening picks run="+s.Run+" team="+s.Team);
            }
            if(page==Page.Battle && s.Stage==0 && s.Wave==1 && s.Run==1 && s.Elapsed<60) {
                // Pan towards the adjacent spawn before the first engagement.
                pose.Yaw=session.Slot>=2?-80:80;
                pose.Pitch=-11;
                if(s.Elapsed>=32) Capture("squad");
                return true;
            }
            if(page==Page.End && circuit && !recreated && s.Run>=2 &&
                    (s.Result==Outcome.Victory || s.Result==Outcome.Evacuated)) {
                Capture("result-"+s.Run);
                if(s.Run==2) {
                    if(s.Elapsed>85 && readyEpoch!=s.Epoch && ui.ReadyForProof(session.Slot==s.Host)) readyEpoch=s.Epoch;
                } else if(s.Elapsed>85) {
                    if(session.Reconnections!=0 || Record.runs!=3 || !ui.ClickForProof("离开队伍")) {
                        Debug.LogError("[proof] failed cycle before rejoin");Application.Quit(4);return true;
                    }
                    Debug.Log("[proof] left after three matches, rejoining without restarting");
                    recreated=true; partyRoom=0; readyEpoch=0; repeats=0;
                }
                return true;
            }
            if(page==Page.End && s.Run<=repeats && (s.Result==Outcome.Victory || s.Result==Outcome.Evacuated)) {
                Capture(s.Run==1?"result":"result-"+s.Run);
                if(s.Elapsed>85 && readyEpoch!=s.Epoch) {
                    Debug.Log("[proof] unanimous replay requested run="+s.Run);
                    if(ui.ReadyForProof()) readyEpoch=s.Epoch;
                }
                return true;
            }
            return false;
        }
        // The closest active player can break off to help. All other seats keep
        // working on the objective. No server-side rescue or position overrides.
        bool HelpSquad(State state)
        {
            for(int i=0;i<state.Players.Length;++i) {
                var patient=state.Players[i];
                if(!patient.Online || !patient.Present || patient.Hp>0) continue;
                int rescuer=-1;
                float nearest=float.PositiveInfinity;
                var dest=XZ(patient.At);
                for(int j=0;j<state.Players.Length;++j) {
                    var mate=state.Players[j];
                    if(!mate.Online || !mate.Present || mate.Hp<=0) continue;
                    if(mate.Target==i && mate.Revive>0) { rescuer=j;break; }
                    float distance=(XZ(mate.At)-dest).sqrMagnitude;
                    if(distance<nearest) { nearest=distance; rescuer=j; }
                }
                if(rescuer!=session.Slot) continue;
                if((XZ(session.Me.At)-dest).sqrMagnitude<6.25f) {
                    pose.X=pose.Z=0;
                    pose.Held|=Held.Use;
                    if(session.Me.Revive>8) Capture("rescue");
                } else {
                    var step=autoPath.Waypoint(state.Map,feet,dest)-feet;
                    var local=Quaternion.Euler(0,-pose.Yaw,0)*step.normalized;
                    pose.X=System.Math.Sign(Mathf.Round(local.x)); pose.Z=System.Math.Sign(Mathf.Round(local.z));
                    pose.Held|=Held.Sprint;
                }
                return true;
            }
            return false;
        }
        bool PartyResult(State s)
        {
            int expected=leaveHost && repeats>0 ? partySize-1 : partySize;
            bool ok=(!leaveHost || migrated) && (!dropPlanned || dropVerified) &&
                s.Team==expected && s.Run==repeats+1 && (!circuit ||
                (recreated && Record.runs==4 && session.Reconnections==0));
            Debug.Log("[proof] party="+ok+" slot="+session.Slot+" team="+s.Team+" run="+s.Run+
                " joins="+session.Reconnections+" played="+s.Played+" peakBytes="+session.PeakPacket+
                " bytesIn="+session.BytesIn+" bytesOut="+session.BytesOut);
            return ok;
        }
    }
}
