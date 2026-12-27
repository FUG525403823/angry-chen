using UnityEngine;

namespace Ac.Remix
{
    internal sealed partial class RemixGame
    {
        // Start in the old 800x450 test window and use the same controls as a
        // player. Wait for real frame sizes, including rollback after 15 seconds.
        int displayStep;
        float previewStarted;
        void DriveDisplayProof(float elapsed)
        {
            void Fail() {
                Debug.LogError("[proof] display check failed at step "+displayStep);
                Application.Quit(4);
            }
            bool Click(string title) {
                if(ui.ClickForProof(title)) return true;
                Fail();return false;
            }
            if(elapsed>48) { Fail();return; }
            if(elapsed<.5f) return;
            switch(displayStep) {
                case 0:
                    if(!DisplayMatches) return;
                    if(!Fullscreen || Sizes.Selected!=Sizes.Recommended || Sizes.Count<2) { Fail();return; }
                    if(!Click("设置") || !Click("画面")) return;
                    Capture("native");
                    break;
                case 1:
                    if(!Click("‹") || !Click("应用画面")) return;
                    break;
                case 2:
                    if(!DisplayMatches || !ui.KeepDisplay.interactable) return;
                    Capture("confirm");
                    break;
                case 3:
                    if(!Click("保留更改")) return;
                    if(PreviewingDisplay || DisplayChanged || Sizes.Selected==Sizes.Recommended) { Fail();return; }
                    Capture("lower");
                    break;
                case 4:
                    if(!Click("窗口") || !Click("应用画面")) return;
                    break;
                case 5:
                    if(!DisplayMatches || !ui.KeepDisplay.interactable) return;
                    if(!Click("保留更改") || !Click("完成") || !Click("设置") || !Click("画面")) return;
                    if(Fullscreen || DisplayChanged || !DisplayMatches) { Fail();return; }
                    Capture("window");
                    break;
                case 6:
                    if(!Click("全屏")) return;
                    if(Sizes.Selected==Sizes.Recommended) { Fail();return; }
                    if(!Click("原生") || !Click("应用画面")) return;
                    break;
                case 7:
                    if(!DisplayMatches || !ui.KeepDisplay.interactable) return;
                    if(!Click("还原")) return;
                    break;
                case 8:
                    if(!DisplayMatches) return;
                    if(Fullscreen || DisplayChanged) { Fail();return; }
                    if(!Click("全屏") || !Click("原生") || !Click("应用画面")) return;
                    previewStarted=elapsed;
                    break;
                case 9:
                    if(PreviewingDisplay || !DisplayMatches) return;
                    if(Fullscreen || DisplayChanged || elapsed-previewStarted<14.9f) { Fail();return; }
                    Debug.Log("[proof] automatic display rollback seconds="+(elapsed-previewStarted));
                    if(!Click("全屏") || !Click("原生") || !Click("应用画面")) return;
                    break;
                case 10:
                    if(!DisplayMatches || !ui.KeepDisplay.interactable) return;
                    if(!Click("保留更改")) return;
                    if(!Fullscreen || Sizes.Selected!=Sizes.Recommended || DisplayChanged) { Fail();return; }
                    Capture("restored");
                    break;
                case 11:
                    if(!Click("完成")) return;
                    Capture("home-native");
                    Debug.Log("[proof] display confirmed, window, cancel, timeout, native "+Screen.width+"x"+Screen.height);
                    break;
                default: Application.Quit();return;
            }
            ++displayStep;
        }
    }
}
