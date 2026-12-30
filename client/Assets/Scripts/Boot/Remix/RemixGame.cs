using System;
using System.IO;
using UnityEngine;
using static Ac.Remix.Art;
using V = UnityEngine.Vector3;

namespace Ac.Remix
{
    internal enum Page { Home, Network, Connect, Lobby, Load, Battle, Cards, Vote, End, Pause, Settings, Library, Select, Gear, Heroes, Updates, Feedback, Shop, Versus }
    internal sealed partial class RemixGame : MonoBehaviour
    {
        static readonly string[] args=Environment.GetCommandLineArgs();
        public static string Arg(string name)
        {
            int i=Array.IndexOf(args,name);
            return i>=0 && i+1<args.Length ? args[i+1] : null;
        }
        static bool useRemix;
        static string requestedAddress;
        public static bool Install(string address)
        {
            // Only an explicit developer launch may select a local direct endpoint.
            // A legacy environment variable or server.txt must never change public play.
            requestedAddress=Arg("-acserver")==null ? null : address;
            if(Arg("-remixProof")!=null) AudioListener.volume=0;
            useRemix=!Application.isBatchMode && !Array.Exists(args,a => a=="-classic" ||
                a.StartsWith("-frameBench", StringComparison.OrdinalIgnoreCase) ||
                a.StartsWith("-selftest", StringComparison.OrdinalIgnoreCase) ||
                a.StartsWith("-expeditionAcceptance", StringComparison.OrdinalIgnoreCase));
            return useRemix;
        }
        // The scene owns an inactive camera rig. Classic and batch entry points
        // never activate its camera, input or audio listener.
        public static bool ActivateScene()
        {
            if(!useRemix) return false;
            var game=FindObjectOfType<RemixGame>(true);
            if(!game) {
                // Allows Play from a designer's scene without a second bootstrap.
                var prefab=Resources.Load<GameObject>("RemixPlayer");
                game=Instantiate(prefab).GetComponent<RemixGame>();
            }
            game.Address=requestedAddress;
            DontDestroyOnLoad(game.gameObject);
            game.gameObject.SetActive(true);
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
        bool competitive;
        uint shownEpoch, prepared;
        int offlineSeats;
        bool recovering;
        string error;
        Page page;
        public string Address, Nick;
        OnlineServer onlineServer;
        public bool Online {get; private set;}
        public Mode Mode = Mode.Ranch;
        public int Map = 0, Difficulty = 1;
        public int ChallengeBoss { get; private set; } = 12;
        public string Error => error;
        public Session Link => session;
        public bool InRoom => session!=null && session.Connected && session.State.Phase==Phase.Lobby && !Solo;
        public bool CanEditRoom => InRoom && session.State.Host==session.Slot && !session.Me.Ready &&
            !session.Resuming && !session.Pending;
        public bool Solo => launcher != null && launcher.Solo;
        double Now => Time.realtimeSinceStartupAsDouble;
        float Clock => Time.unscaledTime;

        void Start()
        {
            ReadBuildChannel();
            LoadSound();
            ReadCareer();
            ReadDuels();
            Application.runInBackground = true;
            LoadControls();
            view=GetComponentInChildren<Camera>();
            if(Testing) Debug.Log("[proof] engine version="+Application.version+" edition="+Edition.Version);
            Debug.Log("[remix] rig="+gameObject.name+" scene="+UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
            Nick=PlayerPrefs.GetString(SettingKey("ac4.nick"),PlayerPrefs.GetString("ac4.nick","陈sir"));
            Online=string.IsNullOrEmpty(requestedAddress);
            if(Online) {
                try {
                    string root=Directory.GetParent(Application.dataPath).FullName;
                    onlineServer=OnlineServer.Read(Path.Combine(root,"online.cfg"));
                } catch(Exception ex) when(ex is IOException || ex is UnauthorizedAccessException ||
                                           ex is InvalidDataException || ex is FormatException) {
                    // Offline play remains available. Never downgrade to an unencrypted endpoint.
                    onlineServer=null;
                }
            }
            audioRig=new AudioRig(transform);
            Mix(false);
            Debug.Log("[remix] audio gain="+AudioListener.volume+" effects="+Effects+"% proof="+Testing);
            ui = new Overlay(transform,Testing);
            scenery = new Scenery(transform,0);
            hero = new Flock(transform,Breed.Boss,0);
            SetupView();
            StartCapture();
            Show(Page.Home);
            DistributionStart();
        }
        public void Show(Page next)
        {
            if(next==Page.Home || next==Page.Network) competitive=false;
            if(next==Page.Versus) competitive=true;
            if(next!=Page.Shop) ShopConfirm=false;
            if(page==Page.Settings && next!=Page.Settings) DiscardDisplay();
            if(next!=Page.Settings) Binding=-1;
            if(next==Page.Select && page!=Page.Select) {
                if(session!=null && !CanEditRoom) return;
                ui.BeginSelect(this);
            }
            page=next;
            bool play=page==Page.Battle;
            if(!Testing) {
                Cursor.lockState=play?CursorLockMode.Locked:CursorLockMode.None;
                Cursor.visible=!play;
            }
            if(!play) weapon?.Stow();
            bool home = session==null || !session.Connected || session.State.Phase==Phase.Lobby;
            if(home) DecorateHome(session!=null && session.Connected?session.State.Map:HomeMap);
            hero.Root.gameObject.SetActive(home);
            if(home) Compose(view,hero,heroMap,Clock,false,heroBoss);
            ui.Show(this,next);
        }
        public void CancelSelection() => Show(InRoom ? Page.Lobby : Page.Home);
        public void ConfirmSelection(Mode mode,int map,int difficulty,int boss=0)
        {
            if(mode<=Mode.Tour) map=0;
            if(mode==Mode.Challenge) {
                ChallengeBoss=boss;
                map=Data.BossHome[boss];
            }
            if(session==null) {
                Mode=mode; Map=map; Difficulty=difficulty;
                Enter(true);
                return;
            }
            if(!CanEditRoom) return;
            var s=session.State;
            if(s.Mode!=mode || s.Map!=map || s.Difficulty!=difficulty || mode==Mode.Challenge && s.BossId!=boss) {
                if(!session.Press(Op.Configure,default,RoomSelection.Pack(mode,map,difficulty,boss))) return;
            }
            Show(Page.Lobby);
        }
        public void Enter(bool local,int code=0)
        {
            if(session!=null || launcher!=null) return;
            error=null;
            if (!local && !Testing) {
                PlayerPrefs.SetString(SettingKey("ac4.nick"),Nick);
                PlayerPrefs.Save();
            }
            try
            {
                if(!local && Online && onlineServer==null) {
                    Leave("未找到有效的联机配置，请重新安装游戏");return;
                }
                request=code;
                launcher = new Launcher();
                launcher.Start(!local && Online ? onlineServer.Target.ToString() : Address,local,Now);
                Show(Page.Connect);
            }
            catch(Exception ex) { Leave(ex.Message); }
        }
        void Close()
        {
            if(session!=null && trackedRun!=0 && (recordedRun!=trackedRun || SaveWarning)) SaveCareer();
            if(DuelSaveWarning) DuelSaveWarning=!Duels.Save(duelFile);
            session?.Dispose(); session=null;
            launcher?.Dispose(); launcher=null;
            pose=default;
            offlineSeats=0; recovering=gearDirty=false;
            prepared=shownEpoch=trackedRun=recordedRun=0;
        }
        public void Leave(string reason=null)
        {
            Close();
            error=reason;
            ResetView();
            Show(Page.Home);
        }
        public void Press(Op op,int value=0)
        {
            if(op==Op.Fire || op==Op.Reload || op==Op.Switch || op==Op.Parry || op==Op.Dash)
                weapon?.CancelInspect();
            session?.Press(op,pose,value);
        }
        void Update()
        {
            double now=Now;
            ObserveDisplay();
            CheckHelper();
            if (session==null && launcher!=null)
            {
                try
                {
                    var target=launcher.Poll(now);
                    if (target!=null)
                    {
                        session=new Session(target,Nick,request,Solo?Mode:competitive?Mode.Versus:Mode.Ranch,Solo?Map:0,Solo?Difficulty:1,now,
                            !Solo && Online ? onlineServer : null,ChallengeBoss);
                        session.Effect=OnEffect;
                        session.Snapshot=OnState;
                    }
                }
                catch(Exception ex) { Leave(ex.Message); }
            }
            bool offline=Testing && SimulateOutage();
            if(!offline) session?.Poll(now);
            if(session!=null && session.Error!=null) { Leave(session.Error); return; }
            if (session!=null && session.Connected) {
                if(session.State.Epoch!=shownEpoch) Transition(session.State);
                if(!Solo) ObserveLink();
            }
            if (session==null || !session.Connected || session.State.Phase==Phase.Lobby)
            {
                Compose(view,hero,heroMap,Clock,false,heroBoss);
                scenery.Animate(Clock);
            }
            pose.Held=0; pose.X=pose.Z=0;
            if (PreviewingDisplay) UpdateDisplayPreview();
            else if (page==Page.Battle) InputStep();
            else if(page==Page.Settings && Binding>=0) CaptureBinding();
            else if (!Testing && Input.GetKeyDown(KeyCode.Escape))
            {
                if (page==Page.Pause) Resume();
                else if (page==Page.Settings) ExitSettings();
                else if (page==Page.Gear || page==Page.Heroes) CloseGear();
                else if (page==Page.Shop) CloseShop();
                else if (page==Page.Library) CloseLibrary();
                else if (page==Page.Updates) LeaveUpdates();
                else if (page==Page.Feedback) BackFromFeedback();
                else if (page==Page.Select) CancelSelection();
                else if (page==Page.Network || page==Page.Versus) Show(Page.Home);
                else if (page==Page.Connect || page==Page.Lobby || page==Page.End) Leave();
            }
            DriveCapture();
            if(!offline) {
                if(InRoom && gearDirty && !session.Resuming && !session.Pending) SubmitGear();
                session?.Send(now,pose);
            }
            if (session!=null && session.Connected && session.State.Phase==Phase.Fight)
                Draw(Time.unscaledDeltaTime);
            float activity=page==Page.Battle?
                (session.State.Goal==Goal.King || session.State.Goal==Goal.Captain || session.Me.Fury>0?1f:.63f):
                page==Page.Pause || page==Page.Settings ? 0:.16f;
            audioRig.UpdateMusic(scenery.Map,activity,Mathf.Min(Time.unscaledDeltaTime,.08f));
            ui.Refresh(this,page,view);
        }
        // Record changes only. No nicknames, room codes, addresses or credentials.
        void ObserveLink()
        {
            var s=session.State;
            int missing=0;
            for(int i=0;i<s.Players.Length;++i)
                if(s.Players[i].Present && !s.Players[i].Online) missing|=1<<i;
            if(offlineSeats==missing && recovering==session.Resuming) return;
            offlineSeats=missing; recovering=session.Resuming;
            Debug.Log("[remix] link phase="+s.Phase+" run="+s.Run+" tick="+s.Tick+
                " ack="+s.Ack+" recovering="+recovering+" offlineMask="+missing);
        }
        // A reconnect can jump from a vote to the next fight. Always assemble
        // that map even if the loading snapshot belonged to the missing interval.
        void Prepare(State s)
        {
            if(prepared==s.Instance) return;
            prepared=s.Instance;
            ResetView();
            var field=s.PvP?s.Court:null;
            if(scenery.Map!=s.Map || scenery.Field!=field) {
                scenery.Dispose();
                scenery=new Scenery(transform,s.Map,field);
            }
            if(!s.PvP) PrimeActors(s);
            pose=new Sample();
            weapon.Ready(session.Me);
        }
        void Transition(State s)
        {
            shownEpoch=s.Epoch;
            Track(s);
            Debug.Log("[remix] phase="+s.Phase+" instance="+s.Instance+" stage="+s.Stage+" map="+s.Map+" goal="+s.Goal+
                " run="+s.Run+" mode="+s.Mode+" difficulty="+s.Difficulty+" epoch="+s.Epoch+" boss="+s.BossId);
            switch(s.Phase)
            {
                case Phase.Lobby:
                    // An edited lobby has a new epoch but the same transport.
                    // Let teammates finish changing their gear before submitting it.
                    if(page==Page.Gear || page==Page.Heroes || page==Page.Shop) break;
                    if(prepared!=0) { ResetView(); prepared=0; pose=default; }
                    SubmitGear();
                    Show(Page.Lobby);
                    if(Solo) Press(Op.Ready,1);
                    break;
                case Phase.Loading:
                    Prepare(s);
                    Show(Page.Load);
                    Press(Op.Loaded);
                    break;
                case Phase.Fight:
                    if(Testing && !s.PvP) {
                        var self=session.Me;
                        bool same=self.Role==Record.role && self.Mods==Record.mods && self.Tool==Record.tool && self.Contract==Record.contract &&
                            self.Skin==Record.skin && self.Title==Record.title && self.Kit.Packed==Record.Kit.Packed;
                        Debug.Log("[proof] loadout="+same+" role="+self.Role+" cards="+self.Cards+" relics="+self.Relics+" contract="+self.Contract);
                        if(!same) { Debug.LogError("[proof] loadout drift"); Application.Quit(4); }
                    }
                    Show(Page.Battle);
                    break;
                case Phase.Opening:
                case Phase.Draft: Show(Page.Cards); break;
                case Phase.Vote: Show(Page.Vote); break;
                case Phase.Result: Show(Page.End); break;
            }
        }
        public void Resume()
        {
            if(Solo && !session.Press(Op.Pause,default,0)) return;
            Show(Page.Battle);
        }
        void OnApplicationQuit() { Close(); }
        void OnDestroy() {
            StopHelper(); Close(); audioRig?.Dispose(); scenery?.Dispose(); DropPhotos();
            weapon?.Dispose();
            signature?.Dispose();
            combatLight?.Dispose();
            foreach(var ally in allies) ally?.Dispose();
            FlareBatch.Release(); Art.ClearCache();
        }
    }
}
