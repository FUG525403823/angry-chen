using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using static Ac.Remix.Art;
using V = UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class RemixGame
    {
        // A release-player probe only uses player inputs and replicated state. It
        // cannot modify the server, freeze enemies or substitute a render scene.
        string proof;
        readonly HashSet<string> captured=new HashSet<string>();
        float proofStart, nextAction;
        void StartCapture()
        {
            proof=Arg("-remixProof");
            if (proof==null) return;
            if (int.TryParse(Arg("-proofMode"),out int mode) && mode>=0 && mode<=6) Mode=(Mode)mode;
            if (int.TryParse(Arg("-proofDifficulty"),out int diff) && diff>=0 && diff<4) Difficulty=diff;
            if (int.TryParse(Arg("-proofMap"),out int map) && map>=0 && map<Data.Maps.Length) Map=map;
            Directory.CreateDirectory(proof);
            proofStart=Clock;
            if(AudioListener.volume>.010001f) { Debug.LogError("[proof] volume cap"); Application.Quit(2); return; }
            Debug.Log("[proof] started "+proof);
        }
        void Capture(string name)
        {
            if(!captured.Add(name)) return;
            captureName=name;
        }
        string captureName;
        void LateUpdate()
        {
            if (captureName==null) return;
            var canvas=ui.Root.GetComponentInParent<Canvas>();
            var old=RenderTexture.active;
            var tex=RenderTexture.GetTemporary(Screen.width,Screen.height,24,RenderTextureFormat.ARGB32);
            var image=new Texture2D(tex.width,tex.height,TextureFormat.RGB24,false);
            try
            {
                canvas.renderMode=RenderMode.ScreenSpaceCamera;
                canvas.worldCamera=view;
                canvas.planeDistance=.049f;
                view.targetTexture=tex;
                Canvas.ForceUpdateCanvases();
                view.Render();
                RenderTexture.active=tex;
                image.ReadPixels(new Rect(0,0,tex.width,tex.height),0,0,false);
                image.Apply();
                File.WriteAllBytes(Path.Combine(proof,captureName+".png"),image.EncodeToPNG());
                Debug.Log("[proof] screenshot "+captureName);
            }
            finally
            {
                view.targetTexture=null;
                RenderTexture.active=old;
                canvas.renderMode=RenderMode.ScreenSpaceOverlay;
                RenderTexture.ReleaseTemporary(tex);
                Destroy(image);
                captureName=null;
            }
        }
        readonly PracticePath autoPath=new PracticePath();
        void DriveCapture()
        {
            if(proof==null) return;
            float elapsed=Clock-proofStart;
            if(elapsed>(Mode==Mode.Endless?7600:900) || !string.IsNullOrEmpty(error)) { Debug.LogError("[proof] failed "+error); Application.Quit(2); return; }
            if (page==Page.Home)
            {
                if(!captured.Contains("home")) { Capture("home"); return; }
                if(!captured.Contains("settings")) { Settings(); Capture("settings"); return; }
                if(elapsed>2) Enter(true);
                return;
            }
            if(page==Page.Settings) { ExitSettings(); return; }
            if(session==null || !session.Connected) return;
            var s=session.State;
            if (page==Page.Vote)
            {
                Capture("vote-"+s.Stage/2);
                int.TryParse(Arg("-proofRoute"),out int mask);
                if(s.Elapsed>60) Press(Op.Vote,(mask>>(s.Stage/2))&1);
                return;
            }
            if (page==Page.Cards)
            {
                Capture("draft-"+s.Stage);
                if(s.Elapsed>82) Press(Op.Pick,0);
                return;
            }
            if (page==Page.End)
            {
                Capture("result");
                if (s.Elapsed>85)
                {
                    Debug.Log("[proof] "+s.Result+" shots="+session.Me.Shots+" hits="+session.Me.Hits+" kills="+session.Me.Kills);
                    Application.Quit(s.Result==Outcome.Victory || s.Result==Outcome.Evacuated?0:3);
                }
                return;
            }
            if (page!=Page.Battle) return;
            if(s.Mode==Mode.Endless)
            {
                if(!int.TryParse(Arg("-proofWaves"),out int limit)) limit=3;
                if(s.Wave>limit) Press(Op.Extract,1);
                if(s.Elapsed>180 && (s.Wave==3 || s.Wave==5 || s.Wave%10==0)) Capture("wave-"+s.Wave);
            }
            if (s.Elapsed>55) Capture("battle-"+s.Stage);
            if (s.Escorts>0) Capture("guards-"+s.Stage);
            if (s.Elapsed>450) Capture("close-"+s.Stage);
            if (s.Elapsed>940) Capture("combat-"+s.Stage);
            if(Arg("-proofShort")=="1" && s.Elapsed>553) { Debug.Log("[proof] short complete"); Application.Quit(); return; }
            Pilot();
            if (s.Goal==Goal.Evac)
            {
                int index=ClosestCache();
                V dest=index<0?XZ(s.Objective):XZ(Data.Maps[s.Map].Nodes[index+1]);
                float distance=(dest-feet).magnitude;
                V step=autoPath.Waypoint(s.Map,feet,dest)-feet;
                V local=Quaternion.Euler(0,-pose.Yaw,0)*step.normalized;
                if(distance<1.85f) { pose.Held|=Held.Use; pose.X=pose.Z=0; }
                else { pose.X=Math.Sign(Mathf.Round(local.x)); pose.Z=Math.Sign(Mathf.Round(local.z)); pose.Held|=Held.Sprint; }
            }
            if (s.Goal==Goal.Hold || s.Goal==Goal.Escort)
            {
                V to=XZ(s.Objective)-feet;
                if(s.Goal==Goal.Escort) to.z-=2.6f;
                V dir=Quaternion.Euler(0,-pose.Yaw,0)*to.normalized;
                pose.X=to.magnitude<1.25f ? 0:Math.Sign(Mathf.Round(dir.x));
                pose.Z=to.magnitude<1.25f ? 0:Math.Sign(Mathf.Round(dir.z));
            }
        }
        void Pilot()
        {
            var p=session.Me;
            pose.Seen=session.Seen;
            if(p.Hp<=0) { pose.Held=Held.Use; return; }
            float best=float.MaxValue;
            Sheep victim=default;
            V diff=V.zero;
            for(int i=0;i<session.Herd.Count;i++)
            {
                var row=session.Herd.Rows[i];
                V d=XZ(row.At)-XZ(p.At);
                if ((row.Flags&16)!=0) continue;
                float cost=d.magnitude;
                if ((row.Flags&32)!=0) cost*=.35f;
                if (row.Breed==Breed.Boss && cost>6) cost+=7;
                if (cost>=best) continue;
                best=cost; diff=d; victim=row;
            }
            if(best>999) return;
            var steer=Mathf.Atan2(diff.x,diff.z)*Mathf.Rad2Deg;
            pose.Yaw=Mathf.MoveTowardsAngle(pose.Yaw,steer,Time.unscaledDeltaTime*390);
            pose.Yaw=Mathf.DeltaAngle(0,pose.Yaw);
            pose.Pitch=Mathf.Atan2(victim.Radius*1.54f-1.55f,Mathf.Max(.01f,diff.magnitude))*Mathf.Rad2Deg;
            pose.Pitch=Mathf.Clamp(pose.Pitch,-81,81);
            pose.X=Mathf.Sin(Clock*.91f)>0?1:-1;
            pose.Z=diff.magnitude<6?-1:diff.magnitude>10?1:0;
            bool aim=Mathf.Abs(Mathf.DeltaAngle(pose.Yaw,steer))<3;
            if(p.Gun==1 && aim) pose.Held=Held.Automatic;
            if (Clock<nextAction) return;
            nextAction=Clock+.12f;
            if(p.Hp<72 && p.ToolLock==0) Press(Op.Tool);
            if(p.Rage==100) Press(Op.Rage);
            if(p.DashLock==0 && victim.Intent==Intent.Windup && victim.Timer<13) Press(Op.Dash);
            if(p.Gun==0 && p.Reserve[1]>30) Press(Op.Switch,1);
            if(p.Gun==1 && p.Reserve[1]==0 && p.Ammo[1]==0) Press(Op.Switch,0);
            if(p.Gun==0 && aim && p.Cooldown<=4) Press(Op.Fire);
            if(p.Ammo[p.Gun]==0 && p.Reload==0) Press(Op.Reload);
        }
    }
}
