using UnityEngine;
using static Ac.Remix.Art;
using V=UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class SignatureView
    {
        readonly AudioRig audio;
        int boss,slot,beat,tick,period,hit,theme;
        int lastAge,lastBeat,lastTime,lastGauge;
        int brokenAt;
        bool lastBroken,wasBound,wasMarked;
        float time,phase,charge;
        V center,facing,right,source;
        Signature cast;
        Player[] party;
        bool visible;
        public void Reset() {
            drawn=0; HideUnused();
            renderer.enabled=false;
            lastAge=lastGauge=brokenAt=0;
            lastBeat=lastTime=-1;
            visible=wasBound=lastBroken=wasMarked=false;
        }
        public void Draw(Session link,Transform eye,V origin,float dt) {
            State s=link.State;
            cast=s.Cast;
            party=s.Players;
            slot=link.Slot;
            boss=s.BossId;
            bool anyBound=false;
            if(boss==0) foreach(var p in party) anyBound|=p.Online && p.Bound>0;
            if(cast.Age==0 && !anyBound) {
                if(visible) Reset();
                return;
            }
            visible=true;
            camera=eye.position;
            across=eye.right;
            vertical=eye.up;
            drawn=0;
            points.Clear();colors.Clear();cells.Clear();
            var spec=Data.Casts[boss];
            if(lastAge>cast.Age || lastAge==0) {
                lastBeat=lastTime=-1;
                lastBurst=lastGauge=brokenAt=0;
                lastBroken=wasMarked=false;
            }
            time=Mathf.Clamp(time+dt,s.Elapsed/(float)Data.Hz,(s.Elapsed+3f)/Data.Hz);
            source=origin;
            center=XZ(cast.Center,.075f);
            facing=Ray(cast.Yaw);
            right=Right(facing);
            beat=cast.Beat(boss);
            tick=cast.Time(boss);
            period=spec.Beat;
            phase=Mathf.Clamp01(tick/(period-1f));
            hit=Signature.Strike(boss);
            charge=hit<1?phase:Mathf.Clamp01(tick/(float)hit);
            theme=spec.Tint;
            if(cast.Age>0) {
                if(!lastBroken && cast.Broken) brokenAt=cast.Age;
                if(cast.Broken) BreakApart();
                else {
                    switch(boss) {
                        case 0: Watch(); break;
                        case 1: Dance(); break;
                        case 2: Tide(); break;
                        case 3: Coupons(); break;
                        case 4: Pinball(); break;
                        case 5: Eclipse(); break;
                        case 6: Shears(); break;
                        case 7: Crown(); break;
                        case 8: Furnace(); break;
                        case 9: Poles(); break;
                        case 10: Mirrors(); break;
                        case 11: Orbit(); break;
                        case 12: Traffic(); break;
                        case 13: ShortCircuit(); break;
                        case 14: Abyss(); break;
                    }
                }
            }
            if(anyBound) for(int i=0;i<party.Length;i++) {
                var p=party[i];
                if(p.Online && p.Bound>0 && p.Hp>0) Chains(XZ(p.At,.08f),p.Bound,i==slot);
            }
            Sound();
            wasBound=party[slot].Bound>0;
            lastAge=cast.Age; lastBeat=beat; lastTime=tick;
            lastBroken=cast.Broken; wasMarked=cast.Marked(slot);lastGauge=cast.Gauge;
            Upload();
        }

        void BreakApart() {
            float u=Mathf.Clamp01((cast.Age-brokenAt)/30f);
            if(u>=1) return;
            V p=boss==7?source+Up*5.15f:center+Up*.7f;
            float d=boss==7?1.7f:8.3f;
            Ring(p,(1+u)*d,.28f*(1-u),Cool,1-u);
            for(int i=0;i<32;i++) {
                var dir=Ray(137*i);
                V at=p+dir*(d*(.6f+u*(1+i%4*.24f)))+Up*(u*(i%7-4*u));
                Line(at,at-dir*.42f-Up*(.39f-u),.22f,i%3==0?White:theme,1-u,.05f);
                Shine(at,.12f,Cool,1-u);
            }
        }
    }
}
