using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Ac.Remix
{
    internal sealed partial class RemixGame
    {
        DisplayModes desktop,window;
        (int width,int height) savedDesktop,savedWindow;
        bool savedFullscreen;
        DisplayTransition displayTransition;
        double confirmBy;
        (int seconds,bool ready,bool failed) lastCountdown;
        bool CanKeepDisplay => displayTransition!=null && displayTransition.Ready && DisplayMatches;
        public bool Fullscreen {get;private set;}
        public DisplayModes Sizes => Fullscreen?desktop:window;
        public bool DisplayChanged => Fullscreen!=savedFullscreen ||
            Sizes.Selected!=(Fullscreen?savedDesktop:savedWindow);
        public bool PreviewingDisplay => confirmBy>0;
        public string DisplayLabel => Sizes.Selected.width+" × "+Sizes.Selected.height;
        public bool DisplayMatches => Screen.width==Sizes.Selected.width && Screen.height==Sizes.Selected.height &&
            Screen.fullScreen==Fullscreen;

        void LoadDisplay()
        {
            var monitor=Screen.mainWindowDisplayInfo;
            int w=monitor.width,h=monitor.height;
            if(w<=0 || h<=0) { w=Screen.currentResolution.width; h=Screen.currentResolution.height; }
            if(w<=0 || h<=0) { w=Screen.width; h=Screen.height; }
            var area=monitor.workArea;
            var available=new List<(int,int)>();
            foreach(var r in Screen.resolutions) available.Add((r.width,r.height));
            desktop=new DisplayModes(w,h,true,available);
            window=new DisplayModes(area.width>0?area.width:w,area.height>0?area.height:h,false,available);

            // The engine remembers even a developer's -screen-width. Only
            // accept sizes explicitly confirmed in this game's display menu.
            bool launchOverride=Testing ? Arg("-proofDisplay")!="1" : Application.isEditor ||
                Arg("-screen-fullscreen")!=null || Arg("-screen-width")!=null || Arg("-screen-height")!=null;
            Fullscreen=launchOverride ? Screen.fullScreen : Testing || PlayerPrefs.GetInt("ac4.fullscreen",1)!=0;
            if(launchOverride) Sizes.Select(Screen.width,Screen.height);
            else {
                if(!Testing) {
                    desktop.Select(PlayerPrefs.GetInt("ac4.display.width"),PlayerPrefs.GetInt("ac4.display.height"));
                    window.Select(PlayerPrefs.GetInt("ac4.window.width"),PlayerPrefs.GetInt("ac4.window.height"));
                }
                ApplyDisplaySize();
            }
            RememberDisplay();
            Debug.Log("[remix] display startup="+Screen.width+"x"+Screen.height+" desktop="+w+"x"+h);
        }

        int lastWidth,lastHeight;
        bool lastFull;
        void ObserveDisplay()
        {
            if(displayTransition!=null) {
                if(displayTransition.ShouldRetry(Now,Screen.width,Screen.height,Screen.fullScreen))
                    RequestDisplaySize();
                if(!PreviewingDisplay && (displayTransition.Ready || displayTransition.Failed))
                    displayTransition=null;
            }
            if(lastWidth==Screen.width && lastHeight==Screen.height && lastFull==Screen.fullScreen) return;
            lastWidth=Screen.width;
            lastHeight=Screen.height;
            lastFull=Screen.fullScreen;
            Debug.Log("[remix] display actual="+lastWidth+"x"+lastHeight+" fullscreen="+lastFull);
        }

        void RememberDisplay()
        {
            savedFullscreen=Fullscreen;
            savedDesktop=desktop.Selected;
            savedWindow=window.Selected;
        }
        void ApplyDisplaySize()
        {
            var size=Sizes.Selected;
            displayTransition=new DisplayTransition(size.width,size.height,Fullscreen,Now);
            if(!DisplayMatches) RequestDisplaySize();
        }
        void RequestDisplaySize()
        {
            if(Application.isEditor) return;
            var size=displayTransition.Target;
            var mode=size.full?FullScreenMode.FullScreenWindow:FullScreenMode.Windowed;
            Screen.SetResolution(size.width,size.height,mode);
            Debug.Log("[remix] display requested="+size.width+"x"+size.height+" mode="+mode);
        }
        public void SetFullscreen(bool full)
        {
            Fullscreen=full;
            Show(Page.Settings);
        }
        public void PreviewDisplay()
        {
            if(!DisplayChanged || PreviewingDisplay) return;
            ApplyDisplaySize();
            confirmBy=Now+15;
            lastCountdown=default;
            Show(Page.Settings);
        }
        void DiscardDisplay()
        {
            bool restore=PreviewingDisplay;
            confirmBy=0;
            Fullscreen=savedFullscreen;
            desktop.Select(savedDesktop.width,savedDesktop.height);
            window.Select(savedWindow.width,savedWindow.height);
            if(restore) ApplyDisplaySize();
        }
        public void ConfirmDisplay(bool keep)
        {
            if(!PreviewingDisplay) return;
            if(keep && Now<confirmBy) {
                if(!CanKeepDisplay) return;
                confirmBy=0;
                // Only the active size was previewed. Discard any edits to
                // the other mode, so it cannot acquire an unconfirmed size.
                if(Fullscreen) window.Select(savedWindow.width,savedWindow.height);
                else desktop.Select(savedDesktop.width,savedDesktop.height);
                RememberDisplay();
                if(!Testing) {
                    string key=Fullscreen?"ac4.display.":"ac4.window.";
                    bool automatic=Sizes.Selected==Sizes.Recommended;
                    PlayerPrefs.SetInt(key+"width",automatic?0:Sizes.Selected.width);
                    PlayerPrefs.SetInt(key+"height",automatic?0:Sizes.Selected.height);
                    PlayerPrefs.SetInt("ac4.fullscreen",Fullscreen?1:0);
                    PlayerPrefs.Save();
                }
            } else DiscardDisplay();
            Show(Page.Settings);
        }
        void UpdateDisplayPreview()
        {
            int seconds=Mathf.CeilToInt((float)(confirmBy-Now));
            if(seconds<=0 || (!Testing && Input.GetKeyDown(KeyCode.Escape))) {
                ConfirmDisplay(false);
                return;
            }
            bool ready=CanKeepDisplay;
            if(ready && !Testing && (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))) {
                ConfirmDisplay(true);
                return;
            }
            bool failed=displayTransition.Failed;
            if(lastCountdown==(seconds,ready,failed)) return;
            lastCountdown=(seconds,ready,failed);
            ui.KeepDisplay.interactable=ready;
            ui.DisplayCountdown.text=(ready?"Enter 保留":failed?"未能切换":"正在切换")+
                "    /    "+seconds+" 秒后还原";
        }
    }

    internal sealed partial class Overlay
    {
        public Text DisplayCountdown {get;private set;}
        public Button KeepDisplay {get;private set;}
        void DisplayControls(RemixGame game)
        {
            void Step(int direction) { game.Sizes.Cycle(direction);game.Show(Page.Settings); }
            bool full=game.Fullscreen;
            Label(page,"显示模式",-311,-215,24,Paper,216,TextAnchor.MiddleLeft);
            ActionButton(page,"全屏",-50,-215,287,54,full?Aqua:Slate,()=>game.SetFullscreen(true),full,22);
            ActionButton(page,"窗口",268,-215,287,54,full?Slate:Aqua,()=>game.SetFullscreen(false),!full,22);
            Label(page,"分辨率",-311,-115,24,Paper,216,TextAnchor.MiddleLeft);
            var sizes=game.Sizes;
            bool automatic=sizes.Selected==sizes.Recommended;
            ActionButton(page,"‹",-159,-115,68,54,Slate,()=>Step(-1),false,37).interactable=sizes.Count>1;
            Label(page,game.DisplayLabel,12,-115,28,Paper,256);
            ActionButton(page,"›",183,-115,68,54,Slate,()=>Step(1),false,37).interactable=sizes.Count>1;
            ActionButton(page,full?"原生":"推荐",330,-115,159,54,automatic?Aqua:Slate,()=>{
                sizes.Select(0,0);game.Show(Page.Settings);
            },automatic,21);
        }
        void ConfirmDisplay(RemixGame game)
        {
            Panel(page,0,0,808,408,Slate,28);
            Label(page,"保留画面设置？",0,-127,37,Sun);
            Label(page,(game.Fullscreen?"全屏":"窗口")+"    "+game.DisplayLabel,0,-40,31,Paper);
            DisplayCountdown=Label(page,"正在切换",0,25,23,Sub);
            ActionButton(page,"还原",-158,119,271,62,Dark,()=>game.ConfirmDisplay(false));
            KeepDisplay=ActionButton(page,"保留更改",158,119,271,62,Sun,()=>game.ConfirmDisplay(true),true);
            KeepDisplay.interactable=false;
        }
    }
}
