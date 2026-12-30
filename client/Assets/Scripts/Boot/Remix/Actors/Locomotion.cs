using System;
using UnityEngine;
using static Ac.Remix.Art;
using V = UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class RemixGame
    {
        struct Stride
        {
            public bool Active, Grounded;
            public int Reload;
            public Point Last;
            public float Travel;
        }
        readonly Stride[] strides=new Stride[8];
        float eyeLevel, predictedFeet, jumpVelocity, jumpGrace, landingDip;
        bool rising, tuckedFeet;
        void ResetMotion(Player p)
        {
            eyeLevel=p.Eye;
            predictedFeet=p.Height;
            jumpVelocity=p.Vertical;
            landingDip=jumpGrace=0;
            rising=!p.Grounded;
            tuckedFeet=p.Tucked;
        }
        void BeginJump()
        {
            if(rising) return;
            jumpVelocity=Data.JumpSpeed;
            rising=true; tuckedFeet=false;
            jumpGrace=.22f;
        }
        void SyncMotion(Player p)
        {
            if(p.Hp<=0) {ResetMotion(p);return;}
            if(!p.Grounded) {
                rising=true; jumpGrace=0;
                jumpVelocity=p.Vertical;
                tuckedFeet=p.Tucked;
                predictedFeet=p.Height;
            } else if(jumpGrace<=0) {
                if(rising && p.Landing>0) landingDip=1;
                rising=false; jumpVelocity=0;
                predictedFeet=p.Height;
            }
        }
        void StepMotion(Player p,float dt)
        {
            jumpGrace=Mathf.Max(0,jumpGrace-dt);
            bool low=(pose.Held&Held.Crouch)!=0 || p.Crouched;
            if(rising) {
                if(low && !tuckedFeet && jumpVelocity>0) {
                    predictedFeet+=Data.Tuck;
                    tuckedFeet=true;
                }
                predictedFeet=Mathf.Max(0,predictedFeet+(jumpVelocity-Data.Gravity*dt*.5f)*dt);
                jumpVelocity-=Data.Gravity*dt;
            }
            float target=predictedFeet+(low?Data.LowEye:Data.StandEye)-.085f*landingDip;
            eyeLevel=Mathf.Lerp(eyeLevel,target,1-Mathf.Exp(-dt*34));
            landingDip=Mathf.MoveTowards(landingDip,0,dt*6);
            var s=session.State;
            for(int i=0;i<s.Players.Length;i++) {
                var hero=s.Players[i];
                ref Stride stride=ref strides[i];
                if(!hero.Present || !hero.Online || hero.Hp<=0) {stride=default;continue;}
                bool own=i==session.Slot;
                V at=XZ(hero.At,hero.Height+.24f);
                if(stride.Active) {
                    if(stride.Grounded!=hero.Grounded)
                        audioRig.Play(hero.Grounded?75:74,at,own,hero.Grounded?.46f:.31f);
                    if(!own && hero.Reload>0 && stride.Reload==0)
                        audioRig.Play(13,at+V.up,false,.35f);
                    float travel=(XZ(hero.At)-XZ(stride.Last)).magnitude;
                    if(hero.Grounded && travel<2) stride.Travel+=travel;
                    else stride.Travel=0;
                    if(stride.Travel>(hero.Crouched?1.8f:2.18f)) {
                        stride.Travel=0;
                        audioRig.Play(own?73:76,at,own,hero.Crouched?.075f:own?.15f:.33f);
                    }
                }
                stride.Active=true;
                stride.Reload=hero.Reload;
                stride.Grounded=hero.Grounded;
                stride.Last=hero.At;
            }
        }
    }

    internal sealed partial class Armory
    {
        public void StepImpact(float dip)
        {
            if(dip<=0 || !hands) return;
            hands.localPosition+=V.down*(dip*.037f);
            hands.localRotation*=Quaternion.Euler(3.2f*dip,0,1.8f*dip);
        }
    }
}
