// Compiled only into the throwaway previous-version player in update-flow.py.
using UnityEngine;

namespace Ac.Remix
{
    internal sealed partial class RemixGame
    {
        bool requested, recordedDownload, recovered;
        bool DriveUpdate()
        {
            string scenario=Arg("-proofUpdate");
            if(scenario==null) {
                if(!recovered && Arg("-acRollback")=="1") {
                    recovered=true;
                    if(UpdateNote!="安装未完成，已恢复原版本") { Application.Quit(12); return true; }
                    Debug.Log("[update-proof] recovered "+Edition.Version);
                }
                return false;
            }
            if(Clock-proofStart>(scenario=="live"?900:180)) {
                Debug.LogError("update proof timeout"); Application.Quit(6);return true;
            }
            if(scenario=="offline") {
                if(!requested) {
                    if(page!=Page.Home || Patch!=PatchState.Checking) { Application.Quit(13); return true; }
                    requested=true;
                    Enter(true);
                }
                if(Clock-proofStart>25 || !string.IsNullOrEmpty(error)) { Application.Quit(14); return true; }
                // Let the standard proof driver make the opening choice on 3.2.
                // Solo waits indefinitely here until the player selects a card.
                if(page==Page.Cards) return false;
                if(page==Page.Battle && Solo && Patch==PatchState.Error && session.State.Elapsed>15) {
                    Debug.Log("[update-proof] offline fight "+UpdateStatus);
                    Application.Quit();
                }
                return true;
            }
            if(Patch==PatchState.Error) {
                Debug.Log("[update-proof] stopped "+UpdateStatus);
                Application.Quit(scenario=="corrupt" && recordedDownload?0:7);
                return true;
            }
            if(page==Page.Home) {
                if(Patch==PatchState.Checking) return true;
                if(Patch!=PatchState.Available) {Application.Quit(8);return true;}
                ViewUpdates();
                Capture("offer");
                return true;
            }
            if(page!=Page.Updates) {Application.Quit(9);return true;}
            if(!requested) {
                if(!Installed || session!=null || Patch!=PatchState.Available || PatchSize<=0 || PatchNotes.Length==0 ||
                   !ui.ClickForProof("下载并更新")) {Application.Quit(10);return true;}
                Debug.Log("[update-proof] confirmed "+PatchVersion);
                requested=true;
            }
            if(Patch==PatchState.Downloading && ReceivedBytes>0 && !recordedDownload) {
                Debug.Log("[update-proof] received "+ReceivedBytes+" of "+PatchSize);
                recordedDownload=true;
                if(scenario=="cancel") {
                    if(!ui.ClickForProof("取消更新") || Patch!=PatchState.Available || page!=Page.Home) {
                        Application.Quit(11);return true;
                    }
                    Debug.Log("[update-proof] cancelled");
                    Application.Quit();
                } else Capture("download");
            }
            return true;
        }
    }
}
