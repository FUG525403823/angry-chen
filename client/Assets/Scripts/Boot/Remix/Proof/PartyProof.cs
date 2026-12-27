using System.IO;
using UnityEngine;
using static Ac.Remix.Art;

namespace Ac.Remix
{
    // Explicit online runs use the installed endpoint. Other tests stay on loopback.
    internal sealed partial class RemixGame
    {
        bool partyProof, dropPlanned, dropStarted, dropVerified, leaveHost, migrated;
        int partyRoom, repeats, partySize=4;
        float wakeAt;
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
            dropPlanned=Mode==Mode.Tour && Arg("-proofDrop")=="1";
            FrameLimit=60;
            ApplyVideo();
        }
        bool SimulateOutage()
        {
            if(!partyProof || !dropPlanned || session==null || !session.Connected) return false;
            var s=session.State;
            if(!dropStarted && s.Phase==Phase.Vote && s.Stage==2) {
                // Do not poll or send until the other three have changed maps.
                dropStarted=true;
                beforeDrop=s.Instance;
                heldSeat=session.Slot; heldCode=session.Code; oldPort=session.LocalPort;
                wakeAt=Clock+4.25f;
                Debug.Log("[proof] offline on vote instance="+beforeDrop+" slot="+heldSeat);
            }
            return dropStarted && Clock<wakeAt;
        }
        bool DriveParty()
        {
            if(page==Page.Home) {Show(Page.Network);Capture("network");return true;}
            if(page==Page.Network) {ui.SubmitPartyProof(partyRoom);return true;}
            if(session==null || !session.Connected || session.Resuming) return true;
            var s=session.State;
            if(page==Page.Lobby) {
                if(captured.Add("room-code")) {
                    File.WriteAllText(Path.Combine(proof,"room.txt"),session.Code.ToString());
                    Debug.Log("[proof] joined slot="+session.Slot+" room="+session.Code);
                }
                if(Clock-proofStart>55) { Debug.LogError("[proof] lobby timeout");Application.Quit(4);return true; }
                int online=0;
                foreach(var mate in s.Players) if(mate.Present && mate.Online) ++online;
                if(online!=partySize) return true;
                if(captured.Add("complete-lobby")) { resumeAt=Clock+.65f; Capture("lobby"); }
                if(Clock>=resumeAt && readyEpoch!=s.Epoch) {
                    Press(Op.Ready,1); readyEpoch=s.Epoch;
                }
                return true;
            }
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
                    s.Instance!=beforeDrop+1 || s.Map!=scenery.Map || prepared!=s.Instance ||
                    resetOn!=s.Instance || session.Reconnections!=1) {
                    Debug.LogError("[proof] did not rejoin new scene"); Application.Quit(4);return true;
                }
                dropVerified=true;
                Debug.Log("[proof] caught up instance="+s.Instance+" map="+s.Map+" slot="+session.Slot);
                Capture("returned");
            }
            if(page==Page.Battle && s.Stage==0 && s.Wave==1 && s.Run==1 && s.Elapsed<60) {
                // Pan towards the adjacent spawn before the first engagement.
                pose.Yaw=session.Slot>=2?-80:80;
                pose.Pitch=-11;
                if(s.Elapsed>=32) Capture("squad");
                return true;
            }
            if(page==Page.End && s.Run<=repeats && (s.Result==Outcome.Victory || s.Result==Outcome.Evacuated)) {
                Capture(s.Run==1?"result":"result-"+s.Run);
                if(s.Elapsed>85 && readyEpoch!=s.Epoch) {
                    Debug.Log("[proof] unanimous replay requested run="+s.Run);
                    Press(Op.Again,1); readyEpoch=s.Epoch;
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
                s.Team==expected && s.Run==repeats+1;
            Debug.Log("[proof] party="+ok+" slot="+session.Slot+" team="+s.Team+" run="+s.Run+
                " joins="+session.Reconnections+" played="+s.Played+" peakBytes="+session.PeakPacket+
                " bytesIn="+session.BytesIn+" bytesOut="+session.BytesOut);
            return ok;
        }
    }
}
