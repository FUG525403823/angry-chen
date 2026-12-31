using System;
using UnityEngine;

namespace Ac.Remix
{
    internal sealed partial class RemixGame
    {
        // Run the real client prediction and normal input stream. Every arrival
        // is measured from a server snapshot, including the floor and headroom.
        bool travelProof;
        int waypoint,arrived=-1,entered;
        float peakFeet,peakEye,minEye=10,peakDrift,stationPeak;
        bool touchedGround,blockedCeiling,shotInAir,ducked,evaded;
        enum Step { Walk, JumpBox, EnterLow, LeaveLow }
        readonly struct Stop
        {
            public readonly Point At;
            public readonly float Y;
            public readonly Step Move;
            public readonly string Name;
            public readonly float Look;
            public Stop(float x,float z,float y=0,Step move=Step.Walk,string name=null,float look=0) {
                At=new Point(x,z);Y=y;Move=move;Name=name;Look=look;
            }
        }
        static readonly Stop[][] courses={
            new[] {
                new Stop(-6.41f,-21),new Stop(-6.41f,-14.2f),
                new Stop(-1.92f,-14.2f),new Stop(-1.92f,-10),
                new Stop(-1.92f,-7.93f,1.30f,Step.JumpBox,"crate"),
                new Stop(-1.92f,-3.72f),new Stop(0,-.36f,0,Step.Walk,"mid"),
                new Stop(0,4.92f),new Stop(0,-3.72f),new Stop(-9.71f,-3.72f),
                new Stop(-11.3f,-3.72f,0,Step.EnterLow,"crawl",-90),
                new Stop(-15.82f,-3.72f,0,Step.LeaveLow),new Stop(-16.19f,0,0,Step.Walk,"tunnel"),
                new Stop(-16.19f,7.27f),new Stop(-15.32f,11,0,Step.Walk,"spices",154),
                new Stop(-16.19f,7.27f),new Stop(-16.19f,-3.72f),
                new Stop(-11.3f,-3.72f,0,Step.EnterLow),new Stop(-9.53f,-3.72f,0,Step.LeaveLow),
                new Stop(1.68f,-3.72f),new Stop(1.68f,-12.84f),new Stop(5.19f,-12.84f),
                new Stop(5.02f,0,3,Step.Walk,"gallery",-47),new Stop(5.02f,6.55f,3),
                new Stop(13.87f,6.55f,3,Step.Walk,"bridge",-90),
                new Stop(14.01f,12,3,Step.Walk,"terrace",143),new Stop(14.04f,10,3),
                new Stop(17.62f,10,3),new Stop(17.62f,-.18f,0,Step.Walk,"ramp",180),
                new Stop(5.51f,-.18f,0,Step.Walk,"underpass",90),
                new Stop(18.38f,-.18f),new Stop(18.38f,-16.21f,0,Step.Walk,"long")
            },
            new[] {
                new Stop(7.04f,-21),new Stop(7.04f,-14.32f),
                new Stop(10.09f,-14.32f),new Stop(10.09f,-12.6f,0,Step.Walk,"stairs",0),
                new Stop(10.09f,-3.52f,3),new Stop(7.57f,-3.52f,3),new Stop(7.57f,0,3),
                new Stop(5.21f,0,3,Step.Walk,"balcony",-70),
                new Stop(7.57f,0,3),new Stop(7.57f,3.26f,3),new Stop(11.45f,3.26f,3),
                new Stop(11.45f,5.06f,3,Step.Walk,"apartment",0),
                new Stop(11.45f,13.62f),new Stop(15.97f,13.62f),
                new Stop(15.97f,8.16f),new Stop(17.72f,8.16f),new Stop(17.72f,5.61f),
                new Stop(15.68f,5.61f),new Stop(15.68f,3.94f),
                new Stop(15.68f,2.5f,0,Step.EnterLow,"crawl",180),new Stop(15.68f,.63f,0,Step.LeaveLow),
                new Stop(15.68f,-3.97f),new Stop(15.68f,-5.96f,1.30f,Step.JumpBox,"planter",180),
                new Stop(15.68f,-8.45f),new Stop(12.48f,-8.45f),new Stop(12.48f,-4.44f),
                new Stop(12.1f,2.74f,0,Step.Walk,"ground-floor",-90),
                new Stop(12.46f,-13.79f),new Stop(-.18f,-13.79f,0,Step.Walk,"street"),
                new Stop(-16.25f,-13.79f),new Stop(-16.25f,-4.97f),new Stop(-17.62f,-4.97f),
                new Stop(-17.62f,-.87f,0,Step.Walk,"bend",39),new Stop(-15.86f,-.87f),
                new Stop(-15.86f,7.51f,0,Step.Walk,"fountain",29),new Stop(-11.61f,7.96f),
                new Stop(-11.61f,11.9f),new Stop(-6.65f,11.9f,0,Step.Walk,"winery",180),
                new Stop(-6.65f,7.68f),new Stop(-5.54f,7.68f),new Stop(-5.54f,4.2f,0,Step.Walk,"arch",180)
            }
        };
        void Traverse(State s)
        {
            if(requestSeat!=0) {
                if(s.Phase==Phase.Result && s.Forfeit) {
                    Debug.Log("[duel] PASS traversal observer");duelDone=true;Application.Quit(0);
                }
                return;
            }
            if(page!=Page.Battle || s.Elapsed<12) return;
            var me=session.Me;var path=courses[s.Map];
            if(waypoint==path.Length) {
                if(!blockedCeiling || Duels.total.played!=firstTotal || session.Reconnections>0 || peakDrift>1.5f) {
                    DuelFail("unexpected motion or career");return;
                }
                Debug.Log("[duel] PASS traversal map="+s.Map+" stops="+waypoint+" maxDrift="+peakDrift.ToString("F3"));
                duelDone=true;Leave();Application.Quit(0);return;
            }
            var goal=path[waypoint];
            Point target=s.Court.World(goal.At.X,goal.At.Z);
            // Approach the box at the same take-off distance on every layout.
            // Sprint and jump physics stay in metres when the streets grow.
            if(waypoint+1<path.Length && path[waypoint+1].Move==Step.JumpBox) {
                Point landing=path[waypoint+1].At;
                Point top=s.Court.World(landing.X,landing.Z);
                target=new Point(top.X+goal.At.X-landing.X,top.Z+goal.At.Z-landing.Z);
            }
            float gap=DuelPath.Gap(me.At,target);
            float drift=DuelPath.Gap(me.At,new Point(feet.x,feet.z));
            peakDrift=Math.Max(peakDrift,drift);
            if(s.Elapsed-entered>320 || !me.Online || me.Hp==0) {
                DuelFail("stuck at "+waypoint+" pos="+me.At.X+","+me.At.Z+" feet="+me.Height+" low="+me.Crouched);
                return;
            }
            if(arrived<0 && gap<.21f) arrived=s.Elapsed;
            if(arrived<0) {
                pose=new Sample {Yaw=(float)(Math.Atan2(target.X-me.At.X,target.Z-me.At.Z)*180/Math.PI),Z=1};
                if(goal.Move==Step.EnterLow || goal.Move==Step.JumpBox) pose.Held=Held.Crouch;
                if(goal.Move==Step.JumpBox && captured.Add("leap"+waypoint)) {
                    if(session.Press(Op.Jump,pose)) BeginJump();
                }
                return;
            }
            pose=new Sample {Yaw=goal.Look,Pitch=goal.Y>0?-12:0};
            if(s.Elapsed-arrived<16 || !me.Grounded || drift>.18f) return;
            if(Math.Abs(me.Height-goal.Y)>.025f || gap>.45f || Math.Abs(predictedFeet-me.Height)>.1f ||
               me.Crouched!=(goal.Move==Step.EnterLow) || Math.Abs(view.transform.position.y-me.Eye)>.20f) {
                DuelFail("pose at "+waypoint+" d="+gap+" feet="+me.Height+" low="+me.Crouched+
                    " predicted="+predictedFeet+" view="+view.transform.position.y+" target="+me.Eye);return;
            }
            blockedCeiling|=me.Crouched;
            if(goal.Name!=null) {
                Debug.Log("[motion] "+goal.Name+" floor="+me.Height+" low="+me.Crouched+
                    " location="+s.Court.Area(me.At,me.Height));
                DuelFrame(goal.Name);
            }
            entered=s.Elapsed;arrived=-1;waypoint++;
        }
        void CheckMovement(State s)
        {
            var p=session.Me;int tick=s.Elapsed;
            pose=new Sample {Yaw=p.Yaw};
            if(tick<9) return;
            if(captured.Add("first-jump") && session.Press(Op.Jump,pose)) BeginJump();
            if(tick<47) {
                peakFeet=Math.Max(peakFeet,p.Height);
                peakEye=Math.Max(peakEye,view.transform.position.y);
                if(tick>=17 && captured.Add("midair")) {Press(Op.Fire);Press(Op.Jump);Press(Op.Dash);}
                shotInAir|=p.Shots>0 && !p.Grounded;
                if(p.Dash>0) {DuelFail("air dash");return;}
                touchedGround|=p.Grounded && p.Landing>0;
            } else if(tick<76) {
                pose.Held=Held.Crouch;pose.X=1;
                minEye=Math.Min(minEye,view.transform.position.y);
                ducked|=p.Crouched && p.Grounded;
            } else if(tick<(s.Map==5?140:100)) {
                if(p.Grounded && !p.Crouched && captured.Add("ground-dash")) Press(Op.Dash);
                evaded|=p.Dash>0;
                if(s.Map==5 && evaded) {
                    // The space station launches a grounded dodge for 48
                    // ticks. A jump during the boost must not stack on it.
                    stationPeak=Math.Max(stationPeak,p.Height);
                    if(tick>=90 && captured.Add("boost-jump")) Press(Op.Jump);
                }
            } else {
                if(peakFeet<1.02f || peakFeet>1.08f || peakEye<2.45f || minEye>1.09f ||
                    !shotInAir || !ducked || !evaded || !touchedGround || p.Crouched || !p.Grounded ||
                    (s.Map==5 && Math.Abs(stationPeak-1.36f)>.02f)) {
                    DuelFail("movement "+peakFeet+" eye="+peakEye+"/"+minEye+" shot="+shotInAir+
                        " low="+ducked+" dash="+evaded+" landing="+touchedGround+" boost="+stationPeak);
                    return;
                }
                Debug.Log("[motion] PASS map="+s.Map+" height="+peakFeet+" eye="+peakEye+"/"+minEye+
                    " air shot, landing, crouch walk and ground dodge, boost="+stationPeak);
                Application.Quit(0);
            }
        }
    }
}
