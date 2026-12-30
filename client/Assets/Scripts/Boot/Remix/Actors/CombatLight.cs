using UnityEngine;
using static Ac.Remix.Art;
using V=UnityEngine.Vector3;

namespace Ac.Remix
{
    // One transparent mesh for the whole field. Store launches, not particles:
    // the same impulse at the same age is identical at 30, 60 or 144 Hz.
    internal sealed partial class CombatLight
    {
        enum Kind { Hit, Slam, Parry, Break, Smoke, Chip, Wave, Fracture, Dash, Skill }
        struct Burst
        {
            public V At,Axis;
            public Kind Type;
            public float Age,Life,Power,Scale;
            public int Tint,Hot,Step,Count;
        }
        const int White=0xfffee9, Frost=0x6aefff, Tangerine=0xff772e;
        // A four-player pellet volley must not evict a parry or a breaking
        // shield. Upload only live vertices, all in the same draw call.
        readonly Burst[] actions=new Burst[16], strikes=new Burst[32], debris=new Burst[64];
        readonly FlareBatch batch;
        int nextAction,nextStrike,nextDebris;
        V eye,x,y;
        public CombatLight(Transform parent) => batch=new FlareBatch(parent,"Contact light",3328,-12);
        public void Dispose() => batch.Dispose();
        public void Clear() {
            System.Array.Clear(actions,0,actions.Length);
            System.Array.Clear(strikes,0,strikes.Length);
            System.Array.Clear(debris,0,debris.Length);
            System.Array.Clear(rays,0,rays.Length);
            nextRay=nextAction=nextStrike=nextDebris=0;
            batch.Hide();
        }
        static void Queue(Burst[] pool,ref int next,Burst b) {
            pool[next]=b;
            next=(next+1)%pool.Length;
        }
        void Add(Burst b) {
            if(b.Type==Kind.Chip || b.Type==Kind.Smoke || b.Type==Kind.Break)
                Queue(debris,ref nextDebris,b);
            else if(b.Type==Kind.Hit) Queue(strikes,ref nextStrike,b);
            else Queue(actions,ref nextAction,b);
        }

        public void Hit(V at,V direction,Surface surface,int step,bool weak,bool kill,bool own)
        {
            bool shield=surface==Surface.Shield,steel=surface==Surface.Metal;
            int tone=shield?0x157bff:steel?Tangerine:surface==Surface.Shell?0x996aff:
                     step==1?0x169dff:step==2?0x8361ff:0xff6831;
            int hot=shield?Frost:steel?0xffde64:surface==Surface.Shell?0xf2b5ff:
                    (step==1 || step==2)?0xbffff9:0xffea7b;
            Add(new Burst {Type=Kind.Hit,At=at,Axis=direction,Tint=tone,Hot=hot,
                Step=step,Life=step>=0?.234f:.163f,Power=own?1:.56f,
                Scale=(step>=0?.48f:.247f)*(weak?1.24f:1)*(kill?1.13f:1),
                Count=(own?7:4)+(steel || weak?4:0) });
        }
        public void Parry(V at,bool own) => Add(new Burst {
            Type=Kind.Parry,At=at,Life=.36f,Tint=0xff7f16,Hot=0xffe651,
            Count=21,Scale=.79f,Power=own?1:.7f,Axis=V.up });
        public void Slam(V at,float radius,bool own,V forward=default) => Add(new Burst {
            Type=Kind.Slam,At=at+V.up*.045f,Life=.41f,Tint=own?0xff5725:0xffaa41,Hot=0xffe48b,
            Count=own?18:10,Axis=forward,Scale=radius,Power=own?1:.57f });
        public void Break(V at,Surface surface,bool big)
        {
            bool shield=surface==Surface.Shield,soft=surface==Surface.Wool;
            Add(new Burst {Type=Kind.Break,At=at,Life=big?.54f:.376f,
                Tint=shield?0x00a9ff:soft?0xffab69:surface==Surface.Shell?0xbd44ff:0xff6739,
                Hot=shield?0x56ffff:soft?Cream:surface==Surface.Shell?0xe7ff83:0xffcd64,Axis=V.up,
                Count=big?33:soft?6:13,Scale=big?1.63f:.77f,Power=big?1:.8f});
        }
        public void Draw(Transform camera,float dt)
        {
            batch.Begin();
            eye=camera.position;x=camera.right;y=camera.up;
            V forward=camera.forward;
            Illuminate(actions,nextAction,dt,forward);
            DrawSurvey(forward);
            Tracers(dt,forward);
            Illuminate(strikes,nextStrike,dt,forward);
            Illuminate(debris,nextDebris,dt,forward);
            batch.End();
        }
        void Illuminate(Burst[] bursts,int next,float dt,V forward)
        {
            for(int i=0;i<bursts.Length;i++) {
                int index=next-1-i;
                ref var b=ref bursts[index<0?index+bursts.Length:index];
                if(b.Life<=0) continue;
                float t=b.Age/b.Life;
                b.Age+=dt;
                if(t>=1) {b.Life=0;continue;}
                V gap=b.At-eye;
                if(V.Dot(forward,gap)<-b.Scale || gap.sqrMagnitude>82*82) continue;
                if(b.Type==Kind.Skill) { RenderSkill(b,t);continue; }
                if(b.Type==Kind.Wave) { Radiate(b,t);continue; }
                if(b.Type==Kind.Fracture) { Rupture(b,t);continue; }
                if(b.Type==Kind.Dash) { Gust(b,t);continue; }
                if(b.Type==Kind.Slam) { Fault(b,t);continue; }
                if(b.Type==Kind.Smoke) { Smoke(b,t);continue; }
                float scale=b.Scale*Mathf.Clamp(gap.magnitude*.31f,.44f,b.Type==Kind.Hit?1.68f:1);
                float strength=b.Power*Mathf.SmoothStep(.13f,1,(gap.magnitude-.15f)/.91f);
                if(b.Type==Kind.Break) Fragments(b,t,scale,strength);
                else if(b.Type==Kind.Chip) Chips(b,t,scale,strength);
                else StrikeLight(b,t,scale,strength);
            }
        }
        void StrikeLight(Burst b,float t,float scale,float strength)
        {
            float fast=1-Mathf.SmoothStep(0,1,t*1.84f);
            bool parry=b.Type==Kind.Parry;
            V p=b.At;
            V right=scale*x,up=scale*y;
            if(fast>0) {
                batch.Spot(p,right,up,b.Tint,fast*.75f*strength,.32f);
                V d=b.Step>0?BladeStroke.Direction(b.Step):At(.88f,.47f,0);
                V u=right*d.x+up*d.y,v=up*d.x-right*d.y;
                float span=parry?1.57f:b.Step>0?1.49f:1;
                batch.Star(p,u*span,v*(parry?1.23f:.52f),b.Hot,fast*strength);
                batch.Slash(p-u*span,p+u*span,v*(.105f*fast),White,fast*strength);
            }
            float radius=(.18f+1.03f*(1-(1-t)*(1-t)))*(parry?1.34f:.72f);
            batch.Spot(p,right*radius,up*radius,b.Hot,(1-t)*strength*(parry?.86f:.46f),.25f,FlareBatch.Shape.Ring);
            for(int k=0;k<b.Count;k++) {
                float f=k*.618034f%1;
                float a=k*2.39996f+b.At.z*.71f;
                float u=Mathf.Min(1,t*(1+.63f*f));
                float dist=.09f+u*(1.96f-.73f*u)*(.58f+.93f*f);
                V along=right*Mathf.Sin(a)+up*Mathf.Cos(a);
                V across=up*Mathf.Sin(a)-right*Mathf.Cos(a);
                V head=p+along*dist-b.Axis*(u*.36f*scale)-V.up*(u*u*.24f*scale);
                float w=(.051f-.026f*f)*(1-u);
                batch.Slash(head-along*(.26f+.29f*f)*(1-u),head,across*w,b.Hot,strength*(1-u*u));
            }
        }
        void Fragments(Burst b,float t,float r,float strength)
        {
            float fade=strength*(1-t);
            for(int k=0;k<b.Count;k++) {
                float f=(k*.618034f)%1;
                V d=Radius(k*137.51f,1+f)+V.up*(.4f+2.21f*(k*.41f%1));
                V p=b.At+d*(r*t)-V.up*(t*t*r*2.28f);
                if(p.y<.04f) continue;
                float a=k*1.7f+t*(7+f*9);
                V along=(Mathf.Sin(a)*x+Mathf.Cos(a)*y)*(r*(.166f-.076f*f)*fade);
                V side=(Mathf.Cos(a)*x-Mathf.Sin(a)*y)*(r*.061f*fade);
                batch.Slash(p-along,p+along,side,k%3==0?White:b.Hot,fade);
                batch.Slash(p-d*.154f*r,p,side*.77f,b.Tint,fade,FlareBatch.Shape.Glow,.31f);
            }
        }

        void Fault(Burst b,float t)
        {
            // A broad pressure front, short fissures and debris that fall
            // back to the ground. Depth testing hides all three behind cover.
            float radius=b.Scale*(1-.77f*Mathf.Pow(1-t,3));
            float fade=b.Power*(1-t);
            V at=b.At;
            if(b.Axis.sqrMagnitude>.1f && t<.48f) {
                float u=t/.48f;
                var side=V.Cross(V.up,b.Axis);
                var foot=at+b.Axis*1.49f;
                float heat=b.Power*(1-u)*(1-u);
                batch.Spot(foot,side*1.42f,V.up*1.23f,b.Tint,heat,.43f);
                batch.Star(foot+V.up*.074f,side*1.37f,V.up*1.24f,b.Hot,heat);
                for(int j=-3;j<=3;j++) {
                    float height=1.04f-.19f*Mathf.Abs(j);
                    var end=foot+V.up*(height*(.78f+u))+side*j*(.355f+.24f*u);
                    batch.Slash(V.Lerp(foot,end,u*u),end,side*(.075f*(1-u)),j%2==0?White:b.Hot,fade*(1-u));
                }
            }
            batch.Spot(at,V.right*radius,V.forward*radius,b.Tint,fade*.65f,.21f,FlareBatch.Shape.Ring);
            batch.Spot(at,V.right*radius*.91f,V.forward*radius*.91f,b.Hot,fade*.65f,.43f,FlareBatch.Shape.Ring);
            for(int k=0;k<b.Count;k++) {
                float f=k*.618034f%1;
                var d=Radius(360f*k/b.Count,1);
                var side=V.Cross(d,V.up);
                float reach=b.Scale*(.45f+.48f*f);
                var start=at+d*.28f;
                var mid=at+d*reach*.61f+side*(f-.5f)*.4f;
                var end=at+d*reach;
                if(radius>reach*.58f) {
                    batch.Slash(start,mid,side*.068f,b.Tint,fade*.73f);
                    batch.Slash(mid,end,side*.038f,b.Hot,fade);
                }
                V p=at+d*(reach*(.46f+.63f*t))+V.up*(.08f+4*t*(1-t)*(.29f+.52f*f));
                batch.Slash(p-(d+V.up*(1-2*t))*.23f,p,side*.046f,b.Hot,fade);
                batch.Spot(at+d*(radius*.84f)+V.up*(t*.4f),x*.41f,y*.28f,0xffd795,.34f*fade,.03f);
            }
        }
    }
}
