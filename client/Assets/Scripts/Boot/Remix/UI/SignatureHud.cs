using UnityEngine;
using UnityEngine.UI;
using static Ac.Remix.Art;

namespace Ac.Remix
{
    // A hollow, three-part sight. Leave the scope, pellet spread and hit
    // marker visible even when the last fraction of a second is filled.
    internal sealed class GazeRing : MaskableGraphic
    {
        int ticks;
        public void Set(int n) { if(ticks==n) return; ticks=n; SetVerticesDirty(); }
        protected override void OnPopulateMesh(VertexHelper h)
        {
            h.Clear();
            void Arc(float start,float length,float inner,float outer,Color c)
            {
                Vector3 Dir(float t) => new Vector3(Mathf.Sin(t*Mathf.Deg2Rad),Mathf.Cos(t*Mathf.Deg2Rad));
                var u=Dir(start);
                for(int j=1;j<=24;j++) {
                    var v=Dir(start+length*j/24);
                    int i=h.currentVertCount;
                    h.AddVert(u*outer,c,Vector2.zero);h.AddVert(u*inner,c,Vector2.zero);
                    h.AddVert(v*inner,c,Vector2.zero);h.AddVert(v*outer,c,Vector2.zero);
                    h.AddTriangle(i,i+1,i+2);h.AddTriangle(i,i+2,i+3);u=v;
                }
            }
            for(int j=0;j<3;j++) {
                float t=Mathf.Clamp01(ticks/(float)Data.Hz-j);
                Arc(120*j+4,112,41,48,Overlay.Alpha(Overlay.Dark,.78f));
                if(t>0) Arc(120*j+4,112*t,42,47,color);
            }
        }
    }

    internal sealed partial class Overlay
    {
        static readonly Icon[] CastIcons={Icon.Eye,Icon.Dance,Icon.Wave,Icon.Shop,Icon.Star,Icon.Prism,
            Icon.Blade,Icon.Crown,Icon.Rage,Icon.Magnet,Icon.Prism,Icon.Spark,Icon.Clock,Icon.Bolt,Icon.Skull};
        RectTransform castRibbon;
        PanelInk castProgress,castCap;
        GazeRing sightRing;
        Text castTitle,castAdvice,castTime;
        Emblem castSign;
        Emblem safeDirection;
        void BossPlate(State s)
        {
            var style=Data.Casts[s.BossId];
            Color theme=C(style.Tint);
            Mark(page,Icon.Clock,-719,-388,31,theme);
            clock=Digits(page,"",-642,-390,29,Paper,114);
            // Keep the health bar anchored when a barrier appears. The
            // larger number always describes remaining life, never armour.
            Panel(page,0,-383,588,77,Alpha(Dark,.93f),18);
            Panel(page,-286,-383,6,77,theme,18);
            Panel(page,286,-383,6,77,theme,18);
            targetIcon=Mark(page,Icon.Crown,-245,-400,33,theme);
            boss=Label(page,"",-88,-400,24,Paper,254,TextAnchor.MiddleLeft);
            barrierHelp=Label(page,"",101,-400,19,C(0x74daff),112,TextAnchor.MiddleRight);
            target=Digits(page,"",218,-401,26,theme,100,TextAnchor.MiddleRight);
            progressBar=Rail(page,0,-372,529,13,Coral);
            barrierBar=Rail(page,-4,-354,529,6,C(0x45cfff));
            castRibbon=Rect(page,"Cast",0,-319,354,42);
            Panel(castRibbon,0,0,358,42,Alpha(Dark,.95f),10);
            castCap=Panel(castRibbon,-153,0,48,42,theme,10);
            castSign=Mark(castRibbon,CastIcons[s.BossId],-153,0,32,Dark);
            castTitle=Label(castRibbon,style.Name,-61,-2,20,Paper,110,TextAnchor.MiddleLeft);
            castAdvice=Label(castRibbon,"",47,-2,17,theme,113);
            castTime=Digits(castRibbon,"",138,-3,19,Paper,66);
            var track=Rect(castRibbon,"Remaining",-3,19,347,3);
            castProgress=Panel(track,0,0,347,3,theme,1);
            castProgress.rectTransform.pivot=new Vector2(0,.5f);
            castProgress.rectTransform.anchoredPosition=new Vector2(-173.5f,0);
            castRibbon.gameObject.SetActive(false);
            sightRing=Rect(page,"Gaze",0,0,99,99).gameObject.AddComponent<GazeRing>();
            sightRing.raycastTarget=false;
            sightRing.gameObject.SetActive(false);
            safeDirection=Mark(page,Icon.Down,0,0,34,Aqua);
            var shade=safeDirection.gameObject.AddComponent<Shadow>();
            shade.effectColor=Dark; shade.effectDistance=new Vector2(1,-2);
            safeDirection.gameObject.SetActive(false);
        }

        // A gap can swap to the far side of the camera. A short-lived
        // chevron points along the actual movement axis, even when scoped.
        void Direction(RemixGame game,Signature a,int id) {
            Vector3 dir=default;
            var link=game.Link;
            if(a.Age>0 && !a.Broken && link.Me.Hp>0) {
                if(id==6) {
                    var axis=Radius(a.Yaw,1);
                    float gate=a.Beat(id)==0?2.4f:-2.4f;
                    float offset=gate-Vector3.Dot(game.Feet-XZ(a.Center),axis);
                    if(Mathf.Abs(offset)>(a.Fierce?1.28f:1.72f)) dir=axis*offset;
                } else if(id==3 && !a.Marked(link.Slot) && a.Time(id)<Signature.Strike(id))
                    dir=XZ(a.Points[link.Slot])-game.Feet;
                else if(id==14 && a.Marked(link.Slot) && a.Time(id)<Signature.Strike(id)) {
                    dir=game.Feet-XZ(a.Center);
                    if(dir.sqrMagnitude<.12f) dir=Radius(game.Pose.Yaw+180,1);
                }
            }
            bool show=dir.sqrMagnitude>.0025f;
            if(show!=safeDirection.gameObject.activeSelf) safeDirection.gameObject.SetActive(show);
            if(!show) return;
            float angle=Mathf.Atan2(dir.x,dir.z)-game.Pose.Yaw*Mathf.Deg2Rad;
            var rt=safeDirection.rectTransform;
            rt.anchoredPosition=new Vector2(Mathf.Sin(angle)*148,Mathf.Cos(angle)*123);
            rt.localRotation=Quaternion.Euler(0,0,180-angle*Mathf.Rad2Deg);
        }

        void RefreshSignature(RemixGame game)
        {
            var link=game.Link;
            var s=link.State;
            var a=s.Cast;
            var p=link.Me;
            int id=s.BossId;
            Direction(game,a,id);
            bool bound=p.Bound>0;
            bool tracking=a.Age>0 && id==0 && a.Gauge>0 && !bound && p.Hp>0;
            if(sightRing.gameObject.activeSelf!=tracking) sightRing.gameObject.SetActive(tracking);
            if(tracking) {
                sightRing.Set(a.Gauge);
                sightRing.color=a.Gauge>2*Data.Hz?Coral:Sun;
            }
            bool visible=bound || a.Age>0;
            if(castRibbon.gameObject.activeSelf!=visible) castRibbon.gameObject.SetActive(visible);
            if(!visible) return;
            var spec=Data.Casts[id];
            bool marked=a.Marked(link.Slot);
            bool success=a.Broken || id==3 && marked;
            int hit=Signature.Strike(id);
            bool redLight=id==12 && a.Time(id)>=hit;
            bool danger=id==0?a.Gauge>Data.Hz*2:id==12?redLight:
                id==8?a.Gauge>=72:id==7 || id==3?a.Age>spec.Length-60:marked;
            Color accent=bound?C(0xfe9b48):success?Aqua:danger?Coral:id==12?Aqua:C(spec.Tint);
            int left=bound?p.Bound:spec.Length-a.Age+1;
            float ratio=left/(float)(bound?Data.BindTicks:spec.Length);
            if(hit>=0 && !success) {
                left=Mathf.Max(0,hit-a.Time(id));
                ratio=left/(float)(hit+(a.Beat(id)==0?spec.Lead:0));
            }
            string cue=spec.Cue;
            if(bound) cue="禁锢";
            else if(a.Broken) cue=id==7?"已破冠":"已断路";
            else if(id==0) {
                if(tracking) {
                    left=Data.GazeTicks-a.Gauge;
                    ratio=left/(float)Data.GazeTicks;
                } else cue="";
            } else if(id==1) cue=marked?spec.Cue:"安全";
            else if(id==3 && marked) cue="已领取";
            else if(id==7) { ratio=a.Gauge*.01f; cue="集火 "+a.Gauge+"%"; }
            else if(id==8) { ratio=a.Gauge*.01f; cue=marked?"过热":a.Gauge>25?spec.Cue:""; }
            else if(id==12) {
                cue=redLight?"停步":"可移动";
                if(redLight) {
                    left=spec.Beat-a.Time(id);
                    ratio=left/(float)(spec.Beat-hit);
                }
            }
            castTitle.text=spec.Name;
            castSign.Shape=bound?Icon.Lock:success?Icon.Tick:CastIcons[id];
            castAdvice.text=cue;
            castAdvice.color=castProgress.color=castCap.color=accent;
            castTime.text=success || left<=0?"":(Mathf.CeilToInt(left*10f/Data.Hz)*.1f).ToString("0.0")+"s";
            castProgress.rectTransform.localScale=new Vector3(Mathf.Clamp01(ratio),1,1);
        }
    }
}
