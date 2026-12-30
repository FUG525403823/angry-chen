using UnityEngine;
using static Ac.Remix.Art;
using V=UnityEngine.Vector3;

namespace Ac.Remix
{
    // The grip follows the arms. The released edge has its own world-space frame.
    internal static class Strike
    {
        public readonly struct Pose
        {
            public readonly V Position;
            public readonly Quaternion Rotation;
            public Pose(V point,Quaternion turn) { Position=point;Rotation=turn; }
            public Pose(V point,V angles) : this(point,Quaternion.Euler(angles)) {}
            public static Pose Blend(Pose a,Pose b,float weight) =>
                new Pose(V.Lerp(a.Position,b.Position,weight),Quaternion.Slerp(a.Rotation,b.Rotation,weight));
        }
        public static float Duration(int step,bool fast) =>
            (step==0?.62f:step==3?.43f:step==2?.337f:.316f)*(fast?.71f:1);
        public static float Duration(int step,Player p)
        {
            float seconds=Duration(step,p.Fury>0);
            int mod=(p.Mods>>(p.Gun*2))&3;
            if(step>0 && mod==1 || step==0 && mod==3) seconds*=.8f;
            if(step==0 && mod==2) seconds*=1.2f;
            return p.Contract==6?seconds*1.15f:seconds;
        }
        public static float Windup(int step) => step==0?.168f:step==3?.148f:.108f;
        public static float Finish(int step) => step==0?.413f:step==3?.426f:.432f;
        public static float Contact(int step) => Mathf.Lerp(Windup(step),Finish(step),step==0?.77f:step==3?.642f:.49f);
        public static float Reach(Player p) {
            int mod=(p.Mods>>(p.Gun*2))&3;
            float extra=p.Gun==1 && mod==2?.8f:p.Gun==2 && mod==1?.9f:0;
            return p.Equipped.Range+extra;
        }
        static float Smooth(float t) => Mathf.SmoothStep(0,1,t);
        static readonly V[] Start={
            At(.19f,-.091f,.369f),At(.244f,-.129f,.351f),At(-.151f,-.075f,.398f),At(.081f,-.052f,.352f)
        };
        static readonly V[] End={
            At(.027f,-.248f,.484f),At(-.176f,-.214f,.439f),At(.277f,-.244f,.445f),At(-.025f,-.249f,.451f)
        };
        static readonly V[] Raise={At(-59,13,-42),At(-27,43,-49),At(-29,-47,53),At(-54,14,-8)};
        static readonly V[] Follow={At(45,-7,-85),At(27,-57,-61),At(26,55,65),At(37,2,-15)};
        static readonly V[] Low={At(6,4,-25),At(28,-23,-24),At(18,22,30),At(23,-22,8)};
        public static Pose Cut(int step,float u)
        {
            float arc=4*u*(1-u);
            var point=V.Lerp(Start[step],End[step],u);
            point.z+=arc*(step==0?.113f:.146f);
            point.y+=arc*(step==1?.063f:step==2?-.026f:.033f);
            var angle=V.Lerp(Raise[step],Follow[step],u);
            if(step==1 || step==2) angle.x-=arc*4;
            if(step==3) angle.y-=arc*7;
            return new Pose(point,angle);
        }
        public static Pose Sample(int step,float t,Pose origin,Pose rest,bool remote=false,float pitch=0)
        {
            float start=Windup(step),end=Finish(step);
            Pose Map(Pose value) => remote?Remote(value,pitch):value;
            if(t<start) return Pose.Blend(origin,Map(Cut(step,0)),Smooth(t/start));
            if(t<=end) return Map(Cut(step,Smooth((t-start)/(end-start))));
            var from=Map(Cut(step,1));
            float u=(t-end)/(1-end);
            float reach=step==2?.204f:.151f;
            var low=Map(new Pose(At(reach,step==2?-.172f:-.303f,.374f),Low[step]));
            // A quadratic arc keeps the guard from retracing the hit on return.
            u=Smooth(u);
            return Pose.Blend(Pose.Blend(from,low,u),Pose.Blend(low,rest,u),u);
        }
        public static Pose Remote(Pose value,float pitch)
        {
            return new Pose(At(value.Position.x*.87f,.047f+(value.Position.y+.191f)*1.32f,
                .38f+(value.Position.z-.397f)*1.16f),Quaternion.Euler(-pitch*.38f,0,0)*value.Rotation);
        }
    }

    // The wave is a rigid straight line, not a history of the tip. Its origin
    // and basis are captured once, even when the wielder turns or strafes.
    internal sealed class BladeStroke
    {
        readonly FlareBatch batch;
        readonly Transform world;
        V origin,forward,across,normal;
        float reach;
        int step;
        bool remote;

        public BladeStroke(Transform world) {
            this.world=world;
            batch=new FlareBatch(world,"Drawn steel",28);
        }
        public void Hide() => batch.Hide();
        public void Dispose() => batch.Dispose();

        public static V Direction(int step) =>
            step==1?At(-.8575f,-.5145f,0):step==2?At(.8944f,-.4472f,0):V.down;
        public void Begin(int stroke,V eye,Quaternion aim,float distance,bool teammate=false)
        {
            step=stroke;
            remote=teammate;
            reach=distance;
            origin=world.InverseTransformPoint(eye);
            forward=world.InverseTransformDirection(aim*V.forward);
            across=world.InverseTransformDirection(aim*Direction(step)).normalized;
            normal=V.Cross(forward,across);
            origin-=world.InverseTransformDirection(aim*V.up)*(teammate?.15f:.066f);
            Hide();
        }

        // The lateral coordinate never feeds into height or depth. In a
        // perspective view all points on a cut project onto one straight line.
        internal readonly struct Edge
        {
            public readonly float Distance,Start,End,Fade;
            public Edge(int step,float phase,float reach) {
                float u=Mathf.InverseLerp(Strike.Windup(step),Strike.Finish(step),phase);
                float travel=Mathf.InverseLerp(Strike.Contact(step)-.016f,.83f,phase);
                Distance=Mathf.Lerp(1.29f,reach,travel);
                float span=(step==3?1.33f:1.58f)+.27f*travel;
                Start=span*Mathf.Lerp(-1,.3f,Mathf.SmoothStep(0,1,(phase-.47f)/.44f));
                End=span*Mathf.Lerp(-1,1,Mathf.SmoothStep(0,1,u));
                Fade=Mathf.Clamp01(5*u)*(1-Mathf.SmoothStep(0,1,(phase-.49f)/.35f));
            }
        }
        public void Draw(float t)
        {
            var edge=new Edge(step,t,reach);
            if(edge.Fade<.003f || edge.End-edge.Start<.008f) { Hide();return; }
            var center=origin+forward*edge.Distance;
            V from=center+across*edge.Start,to=center+across*edge.End;
            float alpha=edge.Fade*(remote?.68f:1);
            bool finisher=step==3;
            int tone=finisher?0xff4915:step==1?0x007bff:0x6432fe;
            int hot=finisher?0xffcf44:step==1?0x1cfffc:0x52deff;
            float w=(finisher?.127f:.104f)*(1+.32f*(edge.Distance-1));
            var width=normal*w;
            batch.Begin();
            if(remote) batch.Slash(from,to,forward*w*.42f,hot,.85f*alpha);
            batch.Slash(from,to,width*1.38f,tone,.54f*alpha,FlareBatch.Shape.Glow,.21f);
            batch.Slash(from,to,width*.41f,tone,.91f*alpha);
            batch.Slash(from,to,width*.26f,hot,alpha);
            batch.Slash(from,to,width*.098f,0xfffefa,alpha,FlareBatch.Shape.Edge,.23f);
            // Sheared fragments are parallel strips, separated only by normal
            // displacement. Even the release frame cannot curl back on itself.
            for(int k=0;k<10;k++) {
                float f=(k*.618034f)%1;
                float v=(k*.38197f+.07f)%1;
                float travel=Mathf.Clamp01((t-Strike.Windup(step))/.65f);
                float start=Mathf.Clamp01(f*.72f+travel*.31f-.1f);
                float end=Mathf.Min(1,start+.068f+v*.215f);
                var offset=width*((k%2==0?1:-1)*(.33f+v*.75f+travel*.62f));
                batch.Slash(V.Lerp(from,to,start)+offset,V.Lerp(from,to,end)+offset,width*(.016f+.026f*v),
                    k%3==0?0xfffce6:hot,alpha*.81f);
            }
            batch.Star(V.Lerp(from,to,.975f),normal*w*1.23f,across*w*2.27f,hot,alpha);
            batch.End();
        }
    }
}
