using UnityEngine;
using static Ac.Remix.Art;
using V=UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class CombatLight
    {
        struct Ray
        {
            public V From,Line;
            public float Age,Life,Width,Power;
            public int Tint;
        }
        // Keep a volley of pellets from evicting contact, guard and break cues.
        readonly Ray[] rays=new Ray[72];
        int nextRay;
        public void Round(V start,V end,int id,bool own,bool primary)
        {
            bool buck=id==2 || id==4;
            var delta=end-start;
            bool rifle=id==7,heavy=id==3;
            float life=rifle?.092f:buck?.055f:id==8?.041f:.064f;
            float width=rifle?.017f:heavy?.012f:buck?.0061f:.0084f;
            int tint=rifle?0x72e5ff:id==8?0xffcc54:heavy?0xff7331:0xff9a36;
            rays[nextRay]=new Ray {From=start,Line=delta,Life=life,Width=width,
                Power=(own?.86f:.52f)*(primary?1:.56f),Tint=tint};
            nextRay=(nextRay+1)%rays.Length;
            if(!primary) return;
            Add(new Burst {At=start,Axis=delta.normalized,Type=Kind.Smoke,
                Life=buck?.32f:rifle?.37f:id==8?.146f:.204f,
                Scale=buck?.19f:rifle?.135f:id==8?.084f:.112f,Count=buck?5:3,
                Tint=0x9ba3b8,Hot=0xffcf93,Power=own?1:.7f});
        }
        void Tracers(float dt,V forward)
        {
            for(int n=0;n<rays.Length;n++) {
                ref var r=ref rays[n];
                if(r.Life==0) continue;
                float t=r.Age/r.Life;
                r.Age+=dt;
                if(t>=1) {r.Life=0;continue;}
                V to=r.From+r.Line;
                if(V.Dot(forward,r.From-eye)<0 && V.Dot(forward,to-eye)<0) continue;
                V cross=V.Cross(r.Line,eye-r.From);
                if(cross.sqrMagnitude<.00001f) continue;
                V side=cross.normalized*r.Width;
                float alpha=(1-t)*r.Power;
                // A thin, immediate path for the server's hitscan, then a
                // retreating afterimage and a single advancing bright segment.
                V back=r.From+r.Line*(t*t*.97f);
                V far=side*Mathf.Clamp((eye-to).magnitude*.17f,1.13f,4.1f);
                batch.Quad(back-side,to-far,to+far,back+side,r.Tint,.55f*alpha,FlareBatch.Shape.Strip,.32f);
                float head=1-.68f*Mathf.Pow(1-t,4);
                float tail=Mathf.Max(Mathf.Max(t*t,.013f),head-.47f*(1-t));
                V a=r.From+r.Line*tail,b=r.From+r.Line*head;
                V width=V.Lerp(side,far,head);
                batch.Slash(a,b,width*2.41f,r.Tint,alpha,FlareBatch.Shape.Glow,.54f);
                batch.Slash(a,b,width*.58f,White,alpha);
            }
        }

        public void Chip(V point,V outward,int map,bool primary,bool own) {
            bool fabric=map==0 || map==1;
            Add(new Burst {Type=Kind.Chip,At=point+outward*.027f,Axis=outward,
                Tint=map==0?0xffbc74:map==2?0xaa8677:map==5?0x85c2ec:0xd6dded,
                Hot=fabric?0xffdb8c:0xffad44,Power=(own?1:.59f)*(primary?1:.68f),
                Count=primary?7:2,Life=primary?.262f:.149f,Scale=primary?.315f:.186f});
        }
        void Smoke(Burst b,float t)
        {
            if(t<.076f) return;
            float u=(t-.076f)/.924f;
            float opacity=b.Power*(1-u)*(1-u);
            float w=b.Scale;
            for(int j=0;j<b.Count;j++) {
                float f=j/(float)b.Count;
                V drift=x*(Mathf.Sin(4.1f*j+1.6f*u+b.At.z)*(.41f+u*.72f));
                V p=b.At+b.Axis*(w*(.49f+f*1.52f+u*1.61f))+drift*w+
                    V.up*(w*(u*2.35f+.23f*f));
                float s=w*(.57f+.54f*f+u);
                batch.Spot(p,x*s,y*s*(1.31f-.25f*f),b.Tint,opacity*.24f,.04f);
                if(u<.35f) batch.Spot(p,x*s,y*s,b.Hot,opacity*(.35f-u)*.63f,.12f);
            }
        }
        void Chips(Burst b,float t,float scale,float strength) {
            V axis=b.Axis;
            V p=b.At+axis*t*scale;
            float fade=strength*(1-t);
            float r=scale*(.42f+t);
            batch.Spot(p,x*r,y*r,b.Tint,fade*.63f,.04f);
            if(t<.32f) batch.Star(p,x*scale,y*scale*.68f,b.Hot,fade*(1-t/.32f));
            for(int i=0;i<b.Count;i++) {
                float a=i*2.4f+b.At.x,f=(i*.618034f)%1;
                V dir=axis*(.7f+f)+x*Mathf.Sin(a)+y*Mathf.Cos(a);
                V chip=p+dir*(scale*t*(2.24f-.74f*t))-V.up*(scale*t*t*1.28f);
                if(chip.y<.01f) continue;
                var width=(x*Mathf.Cos(a)-y*Mathf.Sin(a))*scale*.073f;
                batch.Slash(chip-dir*scale*.41f*(1-t),chip,width, i%2==0?b.Hot:b.Tint,fade);
            }
        }
    }
}
