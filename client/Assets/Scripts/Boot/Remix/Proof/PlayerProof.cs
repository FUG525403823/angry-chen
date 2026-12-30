using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.EventSystems;
using static Ac.Remix.Art;
using V = UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class RemixGame
    {
        // A release-player probe only uses player inputs and replicated state. It
        // cannot modify the server, freeze enemies or substitute a render scene.
        string proof;
        PlaybackReport report;
        // Optional, silent gameplay capture. Never used in the timing probe.
        bool recordClip,reviewGear;
        float clipStart;
        int recordedFrame=-1;
        readonly HashSet<string> captured=new HashSet<string>();
        float proofStart, nextAction;
        uint pausedAt;
        int freezeTime;
        float resumeAt;
        void StartCapture()
        {
            proof=Arg("-remixProof");
            if (proof==null) return;
            if (int.TryParse(Arg("-proofMode"),out int mode) && mode>=0 && mode<=(int)Mode.Challenge) Mode=(Mode)mode;
            if (int.TryParse(Arg("-proofDifficulty"),out int diff) && diff>=0 && diff<4) Difficulty=diff;
            if (int.TryParse(Arg("-proofMap"),out int map) && map>=0 && map<Data.Maps.Length) Map=map;
            if(Mode==Mode.Challenge) {
                if(int.TryParse(Arg("-proofBoss"),out int id) && id>=0 && id<Data.BossCount) ChallengeBoss=id;
                Map=Data.BossHome[ChallengeBoss];
            }
            Directory.CreateDirectory(proof);
            proofStart=Clock;
            if(Arg("-proofDuel")=="1") {SetupDuelProof();return;}
            SetupPartyProof();
            reviewStrikes=Arg("-proofStrikes")=="1";
            reviewSkill=Arg("-proofSkill")=="1";
            preferTactic=Arg("-proofTactic")=="1";
            if(reviewSkill && !audioRig.CheckImpactClips()) { Debug.LogError("[proof] skill clips"); Application.Quit(4); }
            if(int.TryParse(Arg("-proofSchool"),out int school) && school>=0 && school<4) {
                proofSchool=school;
                if(!audioRig.CheckImpactClips()) { Debug.LogError("[proof] impact clips"); Application.Quit(4); }
            }
            if(Arg("-proofMenus")=="1") VerifyCareer();
            if(Arg("-proofShop")=="1") {
                VerifyShop();
                shopWalk=ShopWalk();
            }
            reviewGear=Arg("-proofArsenal")=="1";
            reviewVolley=Arg("-proofVolley")=="1";
            recordClip=Arg("-proofClip")=="1" && reviewGear && !partyProof && Arg("-proofDuration")==null;
            if(int.TryParse(Arg("-proofDuration"),out int seconds) && seconds>=1 && seconds<=120) {
                Mode=Mode.Endless; report=new PlaybackReport(proof,seconds);
            }
            if(AudioListener.volume>.010001f) { Debug.LogError("[proof] volume cap"); Application.Quit(2); return; }
            Debug.Log("[proof] started "+proof);
        }
        void Capture(string name)
        {
            if(captureName!=null || !captured.Add(name)) return;
            if(report==null && !recordClip) captureName=name;
        }
        // Two full-size PNG compressions can outlast a shell insertion. Read
        // these poses on the target frames and encode later in the same cycle.
        readonly Queue<(Texture2D Image,string Name)> delayedPng=new Queue<(Texture2D,string)>();
        void SavePose() {
            var frame=delayedPng.Dequeue();
            File.WriteAllBytes(Path.Combine(proof,frame.Name+".png"),frame.Image.EncodeToPNG());
            Destroy(frame.Image);
            Debug.Log("[proof] screenshot "+frame.Name);
        }
        void GearFrame() {
            int t=session.State.Elapsed-gearStart;
            int g=session.Me.Gun;
            if(session.Me.Melee) return;
            if(t>=81 && t<101 && weapon.Firing) Capture("fire-"+g);
            if(t>=(g==2?94:87) && t<114 && weapon.ShellCount>(Record.role==2?0:lastCycle)) Capture("case-"+g);
            if(t>=101 && weapon.LoadFraction>0) {
                if(weapon.LoadFraction>=.12f) Capture("load-"+g);
                if(weapon.LoadFraction>=.43f) Capture("out-"+g);
                if(weapon.LoadFraction>=.68f) Capture("in-"+g);
            }
            if(t>=150 && delayedPng.Count>0 && captureName==null) SavePose();
        }
        string captureName;
        void LateUpdate()
        {
            if(reviewStrikes && page==Page.Battle) CaptureStrike();
            if(reviewGear && page==Page.Battle) GearFrame();
            if(reviewVolley && page==Page.Battle) CaptureMagazine();
            if(recordClip && page==Page.Battle) {
                if(recordedFrame<0) clipStart=Clock;
                int frame=Mathf.FloorToInt((Clock-clipStart)*30);
                if(frame<=recordedFrame || frame>=600) return;
                recordedFrame=frame;
            } else if(captureName==null) return;
            var canvas=ui.Root.GetComponentInParent<Canvas>();
            var old=RenderTexture.active;
            var tex=RenderTexture.GetTemporary(Screen.width,Screen.height,24,RenderTextureFormat.ARGB32);
            var image=new Texture2D(tex.width,tex.height,TextureFormat.RGB24,false);
            try
            {
                canvas.renderMode=RenderMode.ScreenSpaceCamera;
                canvas.worldCamera=view;
                canvas.planeDistance=view.nearClipPlane+.00065f;
                view.targetTexture=tex;
                Canvas.ForceUpdateCanvases();
                view.Render();
                RenderTexture.active=tex;
                image.ReadPixels(new Rect(0,0,tex.width,tex.height),0,0,false);
                if(captureName!=null && captureName.StartsWith("inspect-")) {
                    File.WriteAllBytes(Path.Combine(proof,captureName+".jpg"),image.EncodeToJPG(91));
                } else if(recordClip) {
                    File.WriteAllBytes(Path.Combine(proof,"frame-"+recordedFrame.ToString("0000")+".jpg"),image.EncodeToJPG(94));
                } else if(reviewGear && (captureName.StartsWith("load-") || captureName.StartsWith("out-"))) {
                    delayedPng.Enqueue((image,captureName));
                    image=null;
                } else {
                    File.WriteAllBytes(Path.Combine(proof,captureName+".png"),image.EncodeToPNG());
                    Debug.Log("[proof] screenshot "+captureName);
                }
            }
            finally
            {
                view.targetTexture=null;
                RenderTexture.active=old;
                canvas.renderMode=RenderMode.ScreenSpaceOverlay;
                RenderTexture.ReleaseTemporary(tex);
                if(image) Destroy(image);
                captureName=null;
            }
        }
        readonly PracticePath autoPath=new PracticePath();
        void PreviewLocation(Mode mode,int map,int difficulty)
        {
            Mode=mode; Map=mode<=Mode.Tour?0:map; Difficulty=difficulty;
            Show(Page.Home);
        }
        void DriveCapture()
        {
            if(proof==null) return;
            report?.Frame(session);
            float elapsed=Clock-proofStart;
            if(AudioListener.volume>.010001f) {Debug.LogError("[proof] gain exceeded");Application.Quit(3);return;}
            if(elapsed>(Mode==Mode.Endless?7600:1300) || !string.IsNullOrEmpty(error)) { Debug.LogError("[proof] failed "+error); Application.Quit(2); return; }
            if(duelProof) {DriveDuelProof();return;}
            if(partyProof && DriveParty()) return;
            if(shopWalk!=null && ReviewShop()) return;
            if(Arg("-proofBosses")=="1") {
                for(int i=0;i<Data.BossCount;i++) {
                    if(i<6 && !captured.Contains("scene-"+i)) {
                        PreviewLocation(Mode.Cull,i,Difficulty); Capture("scene-"+i); return;
                    }
                    if(!captured.Contains("boss-guide-"+i)) {
                        GuideMap=i;LibraryTab=7;Show(Page.Library);
                        for(int j=0;j<3;j++)
                            ui.GuideViewer.CaptureModel(Path.Combine(proof,"boss-"+i+"-"+j+".png"),j==0?180:j==1?251:32);
                        Capture("boss-guide-"+i); return;
                    }
                }
                Debug.Log("[proof] all boss views saved");Application.Quit();return;
            }
            if(Arg("-proofDisplay")=="1") { DriveDisplayProof(elapsed);return; }
            if(Arg("-proofMusic")=="1") {
                if(elapsed>52) { Debug.LogError("[proof] score timeout");Application.Quit(4);return; }
                if(elapsed<.25f) { Music=41;Muted=false;Master=1;Mix();return; }
                if(audioRig.Playing==HomeMap) {
                    int music=HomeMap;
                    Music=0; Mix();
                    if(!audioRig.MusicOff || AudioListener.volume>.010001f) {
                        Debug.LogError("[proof] music gain");Application.Quit(4);return;
                    }
                    Music=41;Mix();
                    Debug.Log("[proof] two stems started + gain zero verified "+music);
                    if(music==5) {Application.Quit();return;}
                    PreviewLocation(Mode.Cull,music+1,Difficulty);
                }
                return;
            }
            if(page==Page.Feedback) {
                string publicBody=Uri.UnescapeDataString(IssueDraft);
                if(!publicBody.StartsWith(Edition.Repository+"/issues/new?title=[",StringComparison.Ordinal) ||
                   !publicBody.Contains(IssueDetails) || !publicBody.Contains(Feedback.Topics[Topic])) {
                    Debug.LogError("[proof] public feedback fields");Application.Quit(4);return;
                }
                if(feedbackFrom==Page.Home && Topic+1<Feedback.Topics.Length) {
                    ++Topic; Show(Page.Feedback);Capture("feedback-"+Topic);return;
                }
                Debug.Log("[proof] feedback draft checked from "+feedbackFrom);
                BackFromFeedback();return;
            }
            if(page==Page.Updates && Arg("-proofMenus")=="1") {
                if(Arg("-proofCheck")=="1") {
                    if(Patch==PatchState.Checking) return;
                    if(Patch!=PatchState.Current && Patch!=PatchState.Available) {
                        Debug.LogError("[proof] online release verification failed");Application.Quit(4);return;
                    }
                    if(!captured.Contains("live-release")) {Capture("live-release");return;}
                } else if(!captured.Contains("progress")) {
                    ReceivedBytes=PatchSize/2;
                    SetPatch(PatchState.Downloading);
                    Capture("progress");return;
                } else {
                    Patch=PatchState.Idle;
                    PatchVersion=PatchNotes="";
                }
                LeaveUpdates();return;
            }
            if (page==Page.Home)
            {
                if(report!=null || Arg("-proofShort")=="1") { Enter(true); return; }
                if(!captured.Contains("home")) { Capture("home"); return; }
                if(Arg("-proofMenus")=="1") {
                    if(!captured.Contains("feedback-0")) {
                        if(!ui.ClickForProof("意见反馈")) {Application.Quit(4);return;}
                        Capture("feedback-0");return;
                    }
                    if(!captured.Contains("updates")) {
                        if(Arg("-proofCheck")!="1") {
                            Patch=PatchState.Available; PatchVersion="3.1.1";PatchSize=28678512;
                            PatchNotes="测试预览  ·  武器平衡与联机体验改进。";
                        }
                        if(!ui.ClickForProof("检查更新")) {Application.Quit(4);return;}
                        Capture("updates");return;
                    }
                    for(int t=0;t<6;t++) if(!captured.Contains("scene-"+t)) {
                        PreviewLocation(Mode.Cull,t,Difficulty);
                        Capture("scene-"+t); return;
                    }
                    for(int t=0;t<3;t++) if(!captured.Contains("action-"+t)) {
                        PreviewLocation((Mode)t,0,Difficulty);
                        Show(Page.Select);Capture("action-"+t);return;
                    }
                    for(int t=0;t<4;t++) if(!captured.Contains("hero-"+t)) {
                        PreviewRole=t;Show(Page.Heroes);Capture("hero-"+t);return;
                    }
                    for(int t=0;t<6;t++) if(!captured.Contains("gear-"+t)) {
                        GearTab=t;Show(Page.Gear);Capture("gear-"+t);return;
                    }
                    for(int t=0;t<9;t++) if(!captured.Contains("book-"+t)) {
                        LibraryTab=t;Show(Page.Library);Capture("book-"+t);return;
                    }
                    for(int i=0;i<Data.BossCount;i++) if(!captured.Contains("boss-guide-"+i)) {
                        GuideMap=i;LibraryTab=7;Show(Page.Library);Capture("boss-guide-"+i);return;
                    }
                    GearTab=1;LibraryTab=0;
                }
                if(Arg("-proofShowroom")=="1") {
                    for(int g=0;g<3;g++) for(int m=0;m<4;m++) {
                        string name="mod-"+g+"-"+m;
                        if(captured.Contains(name)) continue;
                        GearTab=g;
                        Record.SetMod(g,m);
                        Show(Page.Gear); Capture(name); return;
                    }
                    foreach(int id in new[]{1,2,6}) {
                        string name="contract-"+id;
                        if(captured.Contains(name)) continue;
                        GearTab=4;Record.contract=id;
                        Show(Page.Gear);Capture(name);return;
                    }
                    Debug.Log("[proof] showroom complete");
                    Application.Quit(); return;
                }
                if(!captured.Contains("gear")) { Show(Page.Gear);Capture("gear");return; }
                if(!captured.Contains("library")) { Show(Page.Library);Capture("library");return; }
                if(!captured.Contains("settings")) { Settings(); Capture("settings"); return; }
                if(Arg("-proofMenus")=="1") {
                    for(int t=1;t<=3;t++) if(!captured.Contains("config-"+t)) {
                        Settings(); ConfigTab=t; Show(Page.Settings);Capture("config-"+t);return;
                    }
                    if(!captured.Contains("binding")) {
                        Settings(); ConfigTab=3;Listen((int)Bind.Dash);Capture("binding");return;
                    }
                    if(!captured.Contains("swapped")) {
                        Settings();ConfigTab=3;
                        bool swap=Key(Bind.Dash)=="F" && Key(Bind.Rage)=="C";
                        Listen((int)Bind.Use);Assign(KeyCode.Escape);
                        bool cancel=Key(Bind.Use)=="E";
                        Muted=true;Mix();
                        bool quiet=AudioListener.volume==0;
                        Master=98;Muted=false;Mix();
                        float expectedGain=Arg("-proofMute")=="1"?0:.01f;
                        if(!swap || !cancel || !quiet || Mathf.Abs(AudioListener.volume-expectedGain)>.000001f) {
                            Debug.LogError("[proof] configuration mismatch");Application.Quit(4);return;
                        }
                        Debug.Log("[proof] rebind swap + cancel + mute + test gain cap verified");
                        Capture("swapped");return;
                    }
                }
                if(Arg("-proofMenus")=="1" && elapsed>2) { Debug.Log("[proof] menus complete"); Application.Quit(); return; }
                if(elapsed>2 && !ui.ClickForProof("单人开战")) {
                    Debug.LogError("[proof] single-player entry missing");Application.Quit(4);
                }
                return;
            }
            if(page==Page.Pause && Arg("-proofPause")=="1") {
                if(!session.State.Paused) return;
                if(!captured.Contains("paused")) {
                    pausedAt=session.State.Tick;freezeTime=session.State.Played; resumeAt=Clock+.7f;
                    Capture("paused"); return;
                }
                if(!captured.Contains("paused-guide")) {
                    if(!ui.ClickForProof("本图首领攻略") || page!=Page.Library ||
                       LibraryTab!=7 || GuideMap!=session.State.BossId) {Application.Quit(4);return;}
                    Capture("paused-guide");return;
                }
                if(!captured.Contains("paused-feedback")) {
                    if(!ui.ClickForProof("意见反馈")) {Application.Quit(4);return;}
                    Capture("paused-feedback");return;
                }
                if(!captured.Contains("paused-sound")) {
                    Settings(); Capture("paused-sound"); return;
                }
                if(Clock<resumeAt) return;
                if(session.State.Tick<pausedAt+15 || session.State.Played!=freezeTime) {
                    Debug.LogError("[proof] pause clock drift");Application.Quit(4);return;
                }
                Debug.Log("[proof] settings return + pause freeze ticks="+(session.State.Tick-pausedAt));
                Resume(); return;
            }
            if(page==Page.Heroes) { Show(Page.Home);return; }
            if(page==Page.Gear) {
                if(Arg("-proofShowroom")=="1" && ReviewBench()) return;
                CloseGear();return;
            }
            if(page==Page.Select) {
                if(Arg("-proofMenus")=="1") { CancelSelection();return; }
                if(Mode==Mode.Challenge && !captured.Contains("challenge")) {
                    if(!ui.ChooseForProof(Mode,Map,Difficulty,ChallengeBoss)) {
                        Debug.LogError("[proof] challenge selection failed");Application.Quit(4);return;
                    }
                    Capture("challenge");resumeAt=Clock+.48f;return;
                }
                if(Mode==Mode.Challenge && Clock<resumeAt) return;
                if((Mode!=Mode.Challenge && !ui.ChooseForProof(Mode,Map,Difficulty,ChallengeBoss)) || !ui.ClickForProof("开始战斗")) {
                    Debug.LogError("[proof] single-player selection failed");Application.Quit(4);
                }
                return;
            }
            if(page==Page.Library) {
                if(session!=null && Arg("-proofPause")=="1") {
                    if(!session.State.Paused || !ui.ClickForProof("返回") || page!=Page.Pause) {
                        Application.Quit(4);return;
                    }
                    Debug.Log("[proof] current boss guide returned to pause map="+GuideMap);
                } else CloseLibrary();
                return;
            }
            if(page==Page.Settings) {
                if(Binding>=0 && captured.Contains("binding")) {
                    Assign(KeyCode.F);
                    if(Key(Bind.Dash)!="F" || Key(Bind.Rage)!="C") {
                        Debug.LogError("[proof] binding failed"); Application.Quit(4);
                    }
                    return;
                }
                ExitSettings(); return;
            }
            if(session==null || !session.Connected) return;
            var s=session.State;
            if (page==Page.Vote)
            {
                Capture("vote-"+s.Stage/2);
                int.TryParse(Arg("-proofRoute"),out int mask);
                if(s.Elapsed>60 && session.Me.Vote<0) Press(Op.Vote,(mask>>(s.Stage/2))&1);
                return;
            }
            if (page==Page.Cards)
            {
                bool opening=s.Phase==Phase.Opening;
                Capture(opening?"opening":"draft-"+s.Stage);
                if(s.Elapsed>56 && session.Me.Choice<0) {
                    if(!opening && s.Mode==Mode.Endless && !partyProof) TestDraft(s);
                    else Press(Op.Pick,opening?(partyProof?session.Slot:proofSchool>=0?proofSchool:Data.Recommended[session.Me.Role]):0);
                }
                return;
            }
            if (page==Page.End)
            {
                Capture(s.Run==1?"result":"result-"+s.Run);
                if(Arg("-proofPause")=="1" && !captured.Contains("result-feedback") && s.Elapsed>14) {
                    if(!ui.ClickForProof("意见反馈")) {Application.Quit(4);return;}
                    Capture("result-feedback");return;
                }
                if (s.Elapsed>85)
                {
                    Debug.Log("[proof] "+s.Result+" shots="+session.Me.Shots+" hits="+session.Me.Hits+" kills="+session.Me.Kills);
                    bool success=s.Result==Outcome.Victory || s.Result==Outcome.Evacuated;
                    if(report!=null) success=success && s.Played>=Data.Hz*report.Seconds;
                    if(success && partyProof) success=PartyResult(s);
                    Application.Quit(success?0:3);
                }
                return;
            }
            if (page!=Page.Battle) return;
            if(Arg("-proofMotion")=="1") {CheckMovement(s);return;}
            if(reviewSkill) { ReviewSkill(s);return; }
            if(s.Mode==Mode.Endless && !partyProof) CheckDraft(s);
            if(s.Mode==Mode.Challenge) ObserveChallenge(s);
            if(s.Mode==Mode.Challenge && Arg("-proofSignature")=="1") { StudyCast(s);return; }
            if(Arg("-proofPause")=="1" && s.Elapsed>134 && captured.Add("freeze")) {
                if(!Solo) {Application.Quit(4);return;}
                Press(Op.Pause,1);Show(Page.Pause);return;
            }
            if(fractureAt>=0 && Clock-fractureAt>.102f) Capture("fracture");
            if(proofSchool>=0) { ReviewAbilities(s);return; }
            if(reviewStrikes) { ReviewStrikes(s);return; }
            if (Arg("-proofInspect")=="1") { ReviewInspection(s);return; }
            if(reviewGear) { ReviewGear(s); return; }
            if(reviewVolley) { ReviewVolley(s);return; }
            if(s.Mode==Mode.Endless)
            {
                if(!int.TryParse(Arg("-proofWaves"),out int limit)) limit=3;
                if(!session.Me.WantsOut && (report!=null ? s.Played>=Data.Hz*report.Seconds : s.Wave>limit)) Press(Op.Extract,1);
                if(s.Elapsed>180 && (s.Wave==3 || s.Wave%5==0)) Capture("wave-"+s.Wave);
            }
            if(s.Elapsed>0 && s.Elapsed%1000<5 && captured.Add("at-"+s.Wave+"-"+s.Stage+"-"+s.Elapsed/1000))
                Debug.Log("[proof] elapsed="+s.Elapsed+" seconds="+s.Played/Data.Hz+" stage="+s.Stage+" wave="+s.Wave+
                    " hp="+session.Me.Hp+" goal="+s.Progress+"/"+s.Required+" remaining="+s.Barrier+" guards="+s.Escorts+
                    " shots="+session.Me.Shots+" kills="+session.Me.Kills+" at="+feet);
            if(session.Me.Role==2 && session.Me.Gun==0) {
                Debug.LogError("[proof] unexpected pistol in melee run");Application.Quit(4);return;
            }
            if(session.Me.Riposte>0) Capture("deflect");
            if (s.Elapsed>55) Capture("battle-"+s.Stage);
            if (s.Escorts>0) Capture("guards-"+s.Stage);
            if (s.Elapsed>450) Capture("close-"+s.Stage);
            if (s.Elapsed>940) Capture("combat-"+s.Stage);
            if(Arg("-proofShort")=="1") {
                if(s.Elapsed>=152) Capture("field-"+s.Map);
                if(s.Elapsed>=220) {
                    Debug.Log("[proof] field map="+s.Map+" shots="+session.Me.Shots+" hp="+session.Me.Hp);
                    Application.Quit(session.Me.Hp>0 && session.Me.Shots>0?0:4);return;
                }
            }
            Pilot();
            if (session.Me.Hp<=0 || (partyProof && HelpSquad(s))) return;
            if(s.Barrier>0) Capture("shield-"+s.Stage);
            if(s.Exposed>0) Capture("exposed-"+s.Stage);
            if (s.Goal==Goal.Evac && !s.Transporting)
            {
                int index=ClosestCache();
                V dest=index<0?XZ(s.Objective):XZ(Data.Maps[s.Map].Nodes[index+1]);
                float distance=(dest-feet).magnitude;
                V step=autoPath.Waypoint(s.Map,feet,dest)-feet;
                V local=Quaternion.Euler(0,-pose.Yaw,0)*step.normalized;
                if(distance<1.85f) { pose.Held|=Held.Use; pose.X=pose.Z=0; }
                else { pose.X=Math.Sign(Mathf.Round(local.x)); pose.Z=Math.Sign(Mathf.Round(local.z)); pose.Held|=Held.Sprint; }
            }
            if (s.Goal==Goal.Hold || s.Goal==Goal.Escort || s.Transporting)
            {
                if(s.Transporting) Capture("delivery");
                if(s.Sector>0) Capture("sector-"+s.Stage+"-"+s.Sector);
                V target=XZ(s.Objective);
                if(s.Goal==Goal.Escort || s.Transporting) target.z+=s.Sector>0?2.2f:-2.2f;
                V to=target-feet;
                if(to.magnitude>4) to=autoPath.Waypoint(s.Map,feet,target)-feet;
                V dir=Quaternion.Euler(0,-pose.Yaw,0)*to.normalized;
                pose.X=(target-feet).magnitude<1.25f ? 0:Math.Sign(Mathf.Round(dir.x));
                pose.Z=(target-feet).magnitude<1.25f ? 0:Math.Sign(Mathf.Round(dir.z));
            }
        }
        float benchStarted;
        bool ReviewBench()
        {
            var bench=ui.Bench;
            int g=GearTab;
            if(g>=3 || Record.Mod(g)!=(g==0?1:g==1?3:2)) return false;
            var pointer=new PointerEventData(EventSystem.current);
            if(!captured.Contains("bench-shot-"+g)) {
                benchStarted=Clock;
                ExecuteEvents.Execute(bench.gameObject,pointer,ExecuteEvents.pointerClickHandler);
                Capture("bench-shot-"+g); return true;
            }
            float elapsed=Clock-benchStarted;
            if(elapsed>3) {
                Debug.LogError("[proof] bench timeout gun="+g);
                Application.Quit(4);return true;
            }
            if(!captured.Contains("bench-eject-"+g)) {
                if(bench.Ejecting || Record.role==2 && g!=0 && elapsed>.16f) Capture("bench-eject-"+g);
                return true;
            }
            if(elapsed<.62f) return true;
            if(captured.Add("drag-"+g)) {
                pointer.delta=new Vector2(-43,-225);
                ExecuteEvents.Execute(bench.gameObject,pointer,ExecuteEvents.dragHandler);
                return true;
            }
            if(!captured.Contains("bench-tilt-"+g)) {Capture("bench-tilt-"+g);return true;}
            if(captured.Add("zoom-"+g)) {
                pointer.delta=new Vector2(158,165);
                ExecuteEvents.Execute(bench.gameObject,pointer,ExecuteEvents.dragHandler);
                pointer.scrollDelta=new Vector2(0,3);
                ExecuteEvents.Execute(bench.gameObject,pointer,ExecuteEvents.scrollHandler);
                return true;
            }
            if(!captured.Contains("bench-zoom-"+g)) {
                if(bench.Zoom>1.5f) Capture("bench-zoom-"+g);
                return true;
            }
            if(captured.Add("pan-"+g)) {
                pointer.button=PointerEventData.InputButton.Right;
                pointer.delta=new Vector2(-107,-41);
                ExecuteEvents.Execute(bench.gameObject,pointer,ExecuteEvents.dragHandler);
                return true;
            }
            if(!captured.Contains("bench-pan-"+g)) {
                if(bench.Framing.sqrMagnitude>.01f) Capture("bench-pan-"+g);
                return true;
            }
            if(captured.Add("compare-"+g)) {
                Show(Page.Gear);
                if(ui.Bench.Zoom<1.5f || ui.Bench.Framing.sqrMagnitude<=.01f) {
                    Debug.LogError("[proof] lost comparison angle");Application.Quit(4);
                }
                return true;
            }
            if(captured.Add("reset-"+g)) {
                pointer.button=PointerEventData.InputButton.Right;
                ExecuteEvents.Execute(bench.gameObject,pointer,ExecuteEvents.pointerClickHandler);
                return true;
            }
            if(Mathf.Abs(bench.Zoom-1)>.01f || bench.Framing.sqrMagnitude>.00001f) return true;
            Debug.Log("[proof] bench action, drag, zoom and reset gun="+g);
            return false;
        }
        int inspected,startingAmmo,lastFrame=-1;
        float nextSwitch;
        bool checkedRest,checkCancel,checkedFull;
        void ReviewInspection(State s)
        {
            var p=session.Me;
            if(inspected>=(p.Role==0?3:2)) { Application.Quit();return; }
            int slot=(inspected+1)%3;
            if(checkCancel) {
                if(weapon.Inspecting) {
                    Debug.LogError("[proof] inspection survived input");Application.Quit(4);return;
                }
                // The next snapshot may already contain the replacement gun.
                Debug.Log("[proof] interrupted weapon="+Data.Loadouts[p.Role,slot]);
                ++inspected;lastFrame=-1;nextSwitch=Clock+.13f;
                checkedRest=checkCancel=checkedFull=false;
                return;
            }
            if(p.Reload>0 || p.Dash>0 || p.Parry>0 || p.Stagger>0 || p.Cooldown>0 || s.Elapsed<31) return;
            if(p.Gun!=slot) {
                if(Clock>=nextSwitch) { Press(Op.Switch,slot);nextSwitch=Clock+.25f; }
                return;
            }
            pose.Yaw=-feet.x*1.5f;
            pose.X=s.Elapsed/86%2==0?1:-1;
            if(checkedRest) {
                if(!weapon.Inspecting) {weapon.Inspect();return;}
                if(weapon.InspectProgress<.49f) return;
                // One representative of each interruption, using ordinary battle inputs.
                if(p.Weapon==7) pose.Held|=Held.Aim;
                else if(p.Weapon==5) Press(Op.Parry);
                else if(p.Weapon==3) Press(Op.Dash);
                else if(p.Weapon==0) Press(Op.Fire);
                else if(p.Weapon==1) Press(Op.Reload);
                else Press(Op.Switch,(slot+1)%3);
                checkCancel=true;
                return;
            }
            if(lastFrame<0) {
                weapon.Inspect();
                if(!weapon.Inspecting) return;
                startingAmmo=p.Ammo[slot];
            }
            if(p.Shots!=0 || p.Ammo[slot]!=startingAmmo || p.Hp<=0) {
                Debug.LogError("[proof] unexpected state during inspection");Application.Quit(4);return;
            }
            int frame=weapon.InspectFrame;
            if(frame<0) {
                Debug.Log("[proof] inspected weapon="+p.Weapon+" quick="+checkedFull+" ammo="+p.Ammo[slot]+" endFrame="+lastFrame);
                if(!checkedFull) {
                    checkedFull=true; lastFrame=-1;return;
                }
                Capture("rest-"+p.Weapon);
                checkedRest=true;
                return;
            }
            if(frame==lastFrame) return;
            lastFrame=frame;
            int sample=Mathf.FloorToInt(weapon.InspectProgress*12);
            Capture("inspect-"+p.Weapon+"-"+(checkedFull?"quick":"full")+"-"+sample.ToString("00"));
        }

        int lastCycle=-1,gearStart;
        void ReviewGear(State s)
        {
            int t=s.Elapsed-gearStart;
            int cycle=Mathf.Max(0,lastCycle);
            // An extended belt can still be reloading when a pistol has already
            // been inspected. Finish the actual pose before switching weapons.
            int current=(cycle+1)%3;
            if(recordClip?t>=312:t>=232 && captured.Contains("view-"+current) || t>=408) {
                Debug.Log("[proof] reviewed gun="+current+" ticks="+t+" hp="+session.Me.Hp);
                gearStart=s.Elapsed;t=0;++cycle;
            }
            if(cycle>=3) {
                while(delayedPng.Count>0) SavePose();
                int shells=weapon.ShellCount;
                bool match=Record.role==2 ? shells==1 && session.Me.Shots==3 :
                    shells==session.Me.Shots && (recordClip?shells>=5:shells==3);
                Debug.Log("[proof] arsenal complete shells="+shells+" shots="+session.Me.Shots);
                Application.Quit(match?0:4);return;
            }
            int gun=(cycle+1)%3;
            pose.Pitch=-2;if(s.Elapsed<=104) pose.Yaw=0;
            // Strafe across the open lane while examining the weapons. Aim back
            // into the arena if a charging enemy knocks us towards a fence.
            int span=(s.Elapsed-104)/118;
            int direction=s.Elapsed<104?0:(span%2==0?1:-1);
            if(feet.x*direction<7.7f) pose.X=direction;
            float baseline=Data.Maps[s.Map].Start.Z;
            pose.Z=feet.z<baseline-1?1:feet.z>baseline+2?-1:0;
            if(s.Elapsed>104)
                pose.Yaw=Mathf.MoveTowardsAngle(pose.Yaw,-feet.x*2.9f,Time.unscaledDeltaTime*97);
            if(lastCycle!=cycle) {
                lastCycle=cycle;Press(Op.Switch,gun);
                if(!recordClip && cycle>0 && session.Me.DashLock==0) {
                    pose.X=feet.x>0?-1:1;
                    pose.Z=feet.z>baseline-2?-1:0;
                    Press(Op.Dash);
                }
            }
            if(!recordClip && cycle>0 && t>12 && t<70 && feet.z>baseline-4) pose.Z=-1;
            if(!recordClip && session.Me.Hp<session.Me.MaxHp*.76f && session.Me.ToolLock==0 && t>120 &&
                captured.Add("tool"+cycle)) Press(Op.Tool);
            if(t>=22) Capture("hip-"+gun);
            if(Record.role==2 && gun!=0) {
                if(gun==1 && t>=33 && captured.Add("guardInput")) Press(Op.Parry);
                if(session.Me.Parry>0 && session.Me.Parry<=7) Capture("guard");
                if(session.Me.Stagger>0 && session.Me.Stagger<=15) Capture("stagger");
                if(t>=81 && captured.Add("swing"+gun)) Press(Op.Fire);
                if(t>=85 && session.Me.Shots>cycle) Capture("fire-"+gun);
                if(t>=(recordClip?210:155) && session.Me.Reload==0 && !weapon.Inspecting) weapon.Inspect();
                if(weapon.InspectFrame>=30) Capture("view-"+gun);
                return;
            }
            if(t>=37 && t<71) pose.Held|=Held.Aim;
            if(t>=59) Capture("aim-"+gun);
            if(t>=81 && captured.Add("shoot"+gun)) Press(Op.Fire);
            if(recordClip && gun==1 && t>=81 && t<98) pose.Held|=Held.Automatic;
            if(t>=101 && captured.Add("load"+gun)) Press(Op.Reload);
            if(t>=(recordClip?210:155) && session.Me.Reload==0 && !weapon.Inspecting) weapon.Inspect();
            if(weapon.InspectFrame>=30) Capture("view-"+gun);
        }
        void Pilot()
        {
            var p=session.Me;
            if(p.Hp<=0) { pose.Held=Held.Use; return; }
            float best=float.MaxValue;
            Sheep victim=default;
            bool clear=false;
            V diff=V.zero;
            for(int i=0;i<session.Herd.Count;i++)
            {
                var row=session.Herd.Rows[i];
                V d=XZ(row.At)-XZ(p.At);
                float cost=d.magnitude;
                bool visible=PracticePath.Sight(session.State.Map,XZ(p.At,1.55f+p.Height),XZ(row.At,row.Radius*1.54f));
                if ((row.Flags&32)!=0) cost*=.35f;
                if (row.Breed==Breed.Boss && cost>6) cost+=7;
                if(!visible) cost+=64;
                if((session.State.Goal==Goal.Escort || session.State.Transporting) &&
                    (XZ(session.State.Objective)-XZ(row.At)).sqrMagnitude<6.25f) cost*=.35f;
                if (cost>=best) continue;
                best=cost; diff=d; victim=row;clear=visible;
            }
            if(best>999) return;
            bool cutting=false;
            if(session.State.Mode==Mode.Challenge && victim.Worm && !p.Melee && session.State.Elapsed<850)
                cutting=TryJoint(p,ref victim,ref diff,ref clear);
            var steer=Mathf.Atan2(diff.x,diff.z)*Mathf.Rad2Deg;
            pose.Yaw=Mathf.MoveTowardsAngle(pose.Yaw,steer,Time.unscaledDeltaTime*390);
            pose.Yaw=Mathf.DeltaAngle(0,pose.Yaw);
            float height=cutting?Data.WormRadius:victim.Radius*1.54f;
            pose.Pitch=Mathf.Atan2(height-1.55f-p.Height,Mathf.Max(.01f,diff.magnitude))*Mathf.Rad2Deg;
            if(cutting) {
                pose.Pitch-=session.State.RecoilPitch;
                pose.Held|=Held.Aim;
            }
            pose.Pitch=Mathf.Clamp(pose.Pitch,-81,81);
            pose.X=Mathf.Sin(Clock*.91f)>0?1:-1;
            pose.Z=diff.magnitude<6?-1:diff.magnitude>10?1:0;
            if(!clear) {
                V dir=autoPath.Waypoint(session.State.Map,feet,XZ(victim.At))-feet;
                V local=Quaternion.Euler(0,-pose.Yaw,0)*dir.normalized;
                pose.X=Math.Sign(Mathf.Round(local.x)); pose.Z=Math.Sign(Mathf.Round(local.z));
                pose.Held|=Held.Sprint;
            }
            bool aim=clear && Mathf.Abs(Mathf.DeltaAngle(pose.Yaw,steer))<3;
            if(p.Melee) {
                float gap=diff.magnitude-victim.Radius;
                if(clear) {
                    pose.X=0;pose.Z=gap>1.55f?1:0;
                    if(gap>3) pose.Held|=Held.Sprint;
                }
                if(p.Stagger>0 || p.Parry>0) {pose.Held=0;pose.X=pose.Z=0;return;}
                if(p.Weapon==5 && p.ParryLock==0 && aim &&
                    (victim.Breed==Breed.Ram || victim.Breed==Breed.Boss) &&
                    (victim.Intent==Intent.Rush && gap<3.1f || victim.Intent==Intent.Windup && victim.Timer<4 && gap<1.6f)) {
                    Press(Op.Parry);return;
                }
                if(Clock<nextAction) return;
                nextAction=Clock+.065f;
                if(p.Hp<70 && p.ToolLock==0) Press(Op.Tool);
                if(CanUseSkill(p)) Press(Op.Rage);
                float reach=reviewSkill && p.Gun==2?1.5f:reviewSkill && p.Fury>0?Data.SlashMeters:p.Equipped.Range;
                if(aim && gap<=reach && p.Cooldown<=2) Press(Op.Fire);
                return;
            }
            if(aim && p.Automatic) pose.Held|=Held.Automatic;
            if(aim && p.Role==3) pose.Held|=Held.Aim;
            if (Clock<nextAction) return;
            nextAction=Clock+.12f;
            if(p.Hp<72 && p.ToolLock==0) Press(Op.Tool);
            if(CanUseSkill(p)) Press(Op.Rage);
            if(p.DashLock==0 && victim.Intent==Intent.Windup && victim.Timer<13) Press(Op.Dash);
            int preferred=p.Ammo[1]+p.Reserve[1]>0?1:p.Ammo[2]+p.Reserve[2]>0?2:0;
            if(reviewSkill && p.Role==0 && p.Hits>0) {
                if(p.Gun==1 && (session.State.StyleLock==0 || p.Fury>0) && p.Shots!=relayShot) {
                    relayShot=p.Shots;preferred=2;
                } else if(p.Gun==2 && p.Shots==relayShot && p.Ammo[2]>0) preferred=2;
                else if(p.Gun==2) relayShot=p.Shots;
            }
            if(p.Gun!=preferred) {Press(Op.Switch,preferred);return;}
            if(!p.Automatic && aim && p.Cooldown<=4 && p.Ammo[p.Gun]>0) Press(Op.Fire);
            if(p.Ammo[p.Gun]==0 && p.Reload==0) Press(Op.Reload);
        }
    }
}
