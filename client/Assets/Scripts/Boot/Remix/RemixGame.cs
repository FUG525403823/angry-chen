using System;
using System.IO;
using UnityEngine;
using static Ac.Remix.Art;
using V = UnityEngine.Vector3;

namespace Ac.Remix
{
    internal enum Page { Home, Network, Connect, Lobby, Load, Battle, Cards, Vote, End, Pause, Settings, Library, Select, Gear }
    internal sealed partial class RemixGame : MonoBehaviour
    {
        public static string Arg(string name)
        {
            var args=Environment.GetCommandLineArgs();
            int i=Array.IndexOf(args,name);
            return i>=0 && i+1<args.Length ? args[i+1] : null;
        }
        public static bool Install(string address)
        {
            var args = Environment.GetCommandLineArgs();
            if (Application.isBatchMode || Array.Exists(args,a => a=="-classic" ||
                a.StartsWith("-frameBench", StringComparison.OrdinalIgnoreCase) ||
                a.StartsWith("-selftest", StringComparison.OrdinalIgnoreCase) ||
                a.StartsWith("-expeditionAcceptance", StringComparison.OrdinalIgnoreCase))) return false;
            if (GameObject.Find("Ac.Remix")) return true;
            var root = new GameObject("Ac.Remix");
            DontDestroyOnLoad(root);
            var game = root.AddComponent<RemixGame>();
            game.Address=address;
            return true;
        }

        Camera view;
        AudioRig audioRig;
        Scenery scenery;
        Flock hero;
        Overlay ui;
        Launcher launcher;
        Session session;
        int request;
        uint shownEpoch;
        string error;
        Page page;
        public string Address, Nick;
        public Mode Mode = Mode.Ranch;
        public int Map = 0, Difficulty = 1;
        public string Error => error;
        public Session Link => session;
        public bool Solo => launcher != null && launcher.Solo;
        double Now => Time.realtimeSinceStartupAsDouble;
        float Clock => Time.unscaledTime;

        void Start()
        {
            LoadSound();
            ReadCareer();
            Application.runInBackground = true;
            QualitySettings.vSyncCount = 0;
            var pipeline = UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline as
                UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset;
            if (pipeline && !Application.isEditor) pipeline.msaaSampleCount = 4;
            Application.targetFrameRate = 144;
            view = Child(transform,"First Person").gameObject.AddComponent<Camera>();
            view.tag = "MainCamera";
            view.nearClipPlane = .035f;
            view.farClipPlane = 150;
            view.clearFlags = CameraClearFlags.Skybox;
            view.gameObject.AddComponent<AudioListener>();
            Nick=PlayerPrefs.GetString("ac4.nick","陈sir");
            if (string.IsNullOrEmpty(Address)) Address="127.0.0.1:8788";
            if (Address=="127.0.0.1:8788") Address=PlayerPrefs.GetString("ac4.addr",Address);
            audioRig=new AudioRig(transform);
            Mix(false);
            Debug.Log("[remix] audio gain="+AudioListener.volume+" effects="+Effects+"% proof="+Testing);
            ui = new Overlay(transform);
            scenery = new Scenery(transform,0);
            hero = new Flock(transform,Breed.Boss,0);
            SetupView();
            Show(Page.Home);
            StartCapture();
        }
        public void Show(Page next)
        {
            page=next;
            bool play=page==Page.Battle;
            Cursor.lockState=play?CursorLockMode.Locked:CursorLockMode.None;
            Cursor.visible=!play;
            bool home = session==null || !session.Connected || session.State.Phase==Phase.Lobby;
            hero.Root.gameObject.SetActive(home);
            ui.Show(this,next);
        }
        public void Enter(bool local,int code=0)
        {
            error=null;
            if (!local) {
                PlayerPrefs.SetString("ac4.addr",Address); PlayerPrefs.SetString("ac4.nick",Nick);
                PlayerPrefs.Save();
            }
            try
            {
                request=code;
                launcher = new Launcher();
                launcher.Start(Address,local,Now);
                Show(Page.Connect);
            }
            catch(Exception ex) { Leave(ex.Message); }
        }
        void Close()
        {
            session?.Dispose(); session=null;
            launcher?.Dispose(); launcher=null;
            shownEpoch=trackedRun=recordedRun=0;
        }
        public void Leave(string reason=null)
        {
            Close();
            error=reason;
            ResetView();
            if (scenery.Map!=0) { scenery.Dispose(); scenery=new Scenery(transform,0); }
            Show(Page.Home);
        }
        public void Press(Op op,int value=0) => session?.Press(op,pose,value);
        void Update()
        {
            double now=Now;
            if (session==null && launcher!=null)
            {
                try
                {
                    var target=launcher.Poll(now);
                    if (target!=null)
                    {
                        session=new Session(target,Nick,request,Mode,Map,Difficulty,now);
                        session.Effect=OnEffect;
                        session.Snapshot=OnState;
                    }
                }
                catch(Exception ex) { Leave(ex.Message); }
            }
            session?.Poll(now);
            if(session!=null && session.Error!=null) { Leave(session.Error); return; }
            if (session!=null && session.Connected && session.State.Epoch!=shownEpoch)
                Transition(session.State);
            if (session==null || !session.Connected || session.State.Phase==Phase.Lobby)
            {
                view.fieldOfView=46;
                view.transform.position=At(0,1.14f,-7.3f);
                view.transform.rotation=Quaternion.Euler(-4,0,0);
                hero.Place(new Sheep { Id=301, Radius=1.01f, At=new Point(1.59f,-2.42f),
                    Yaw=206+Mathf.Sin(Clock*.7f)*6 },Time.unscaledDeltaTime,Clock,true);
                scenery.Animate(Clock);
            }
            pose.Held=0; pose.X=pose.Z=0;
            if (page==Page.Battle) InputStep();
            else if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (page==Page.Pause) Resume();
                else if (page==Page.Settings) ExitSettings();
                else if (page==Page.Gear) CloseGear();
                else if (page==Page.Library) Show(Page.Home);
                else if (page==Page.Network || page==Page.Select) Show(Page.Home);
                else if (page==Page.Connect || page==Page.Lobby || page==Page.End) Leave();
            }
            DriveCapture();
            session?.Send(now,pose);
            if (session!=null && session.Connected && session.State.Phase==Phase.Fight)
                Draw(Time.unscaledDeltaTime);
            ui.Refresh(this,page,view);
        }
        void Transition(State s)
        {
            shownEpoch=s.Epoch;
            Track(s);
            Debug.Log("[remix] phase="+s.Phase+" instance="+s.Instance+" stage="+s.Stage+" map="+s.Map+" goal="+s.Goal);
            switch(s.Phase)
            {
                case Phase.Lobby:
                    SubmitGear();
                    Show(Page.Lobby);
                    if(Solo) Press(Op.Ready,1);
                    break;
                case Phase.Loading:
                    ResetView();
                    if (scenery.Map!=s.Map) { scenery.Dispose(); scenery=new Scenery(transform,s.Map); }
                    pose=new Sample();
                    Show(Page.Load);
                    weapon.Ready(session.Me);
                    Press(Op.Loaded);
                    break;
                case Phase.Fight:
                    if(Testing) {
                        var self=session.Me;
                        bool same=self.Mods==Record.mods && self.Tool==Record.tool && self.Contract==Record.contract &&
                            self.Skin==Record.skin && self.Title==Record.title;
                        Debug.Log("[proof] loadout="+same+" cards="+self.Cards+" relics="+self.Relics+" contract="+self.Contract);
                        if(!same) { Debug.LogError("[proof] loadout drift"); Application.Quit(4); }
                    }
                    Show(Page.Battle);
                    break;
                case Phase.Draft: Show(Page.Cards); break;
                case Phase.Vote: Show(Page.Vote); break;
                case Phase.Result: Show(Page.End); break;
            }
        }
        public void Resume() { if (Solo) Press(Op.Pause,0); Show(Page.Battle); }
        void OnApplicationQuit() { Close(); }
        void OnDestroy() { Close(); audioRig?.Dispose(); scenery?.Dispose(); Art.ClearCache(); }
    }
}
