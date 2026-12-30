using UnityEngine;
using static Ac.Remix.Art;
using V=UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class CombatLight
    {
        const float BladeSpeed=93f;
        // Track only replicated, currently live marks. Drawing in the world
        // keeps terrain occlusion, even when a tagged target changes course.
        readonly V[] locks=new V[8];
        readonly float[] lockRadii=new float[8];
        int tracked;
        bool surveying;
        public void BeginSurvey(Player[] players) {
            tracked=0;
            surveying=false;
            foreach(var p in players)
                if(p.Present && p.Online && p.Hp>0 && p.Role==3 && p.Fury>0) surveying=true;
        }
        public void Track(V at,float radius) {
            if(!surveying || tracked==locks.Length) return;
            locks[tracked]=at;
            lockRadii[tracked++]=radius;
        }
        void DrawSurvey(V forward) {
            for(int i=0;i<tracked;i++) {
                V offset=locks[i]-eye;
                float depth=V.Dot(forward,offset);
                if(depth<1.25f || depth>Data.ScanMeters+7) continue;
                float radius=Mathf.Clamp(lockRadii[i]+.12f,depth*.025f,depth*.17f);
                float w=depth*.0028f;
                V center=locks[i]-forward*Mathf.Min(lockRadii[i]*.75f,depth*.24f);
                for(int j=-1;j<=1;j+=2) {
                    V left=center+x*(radius*j);
                    for(int k=-1;k<=1;k+=2) {
                        V a=left+y*(radius*k*.76f);
                        V b=a-x*(radius*j*.29f);
                        V c=a-y*(radius*k*.29f);
                        batch.Slash(b,a,y*w*1.43f,0x301662,.91f,FlareBatch.Shape.Strip);
                        batch.Slash(c,a,x*w*1.43f,0x301662,.91f,FlareBatch.Shape.Strip);
                        batch.Slash(b,a,y*w*.65f,0xfacaff,.98f,FlareBatch.Shape.Strip,.2f);
                        batch.Slash(c,a,x*w*.65f,0xfacaff,.98f,FlareBatch.Shape.Strip,.2f);
                    }
                }
            }
        }
        public static float CutDelay(V a,V b,V hit) =>
            Mathf.Clamp(V.Dot(hit-a,(b-a).normalized),0,(b-a).magnitude)/BladeSpeed;

        void SkillBurst(Effect e,V at,bool own)
        {
            if((uint)e.Amount>=4) return;
            V line=XZ(e.Dest,at.y)-at;
            if(e.Amount==2 && line.sqrMagnitude<.02f) return;
            bool first=e.Flags==0;
            Add(new Burst {
                At=at,Axis=line.sqrMagnitude>.001f?line.normalized:V.forward,
                Type=Kind.Skill,Step=e.Amount,Count=first?1:0,Scale=e.Amount==1?Data.GuardMeters:line.magnitude,
                Life=e.Amount==0?(first?.51f:.22f):e.Amount==1?.72f:e.Amount==2?.392f:.592f,
                Power=(own?1:.62f)*(first?1:.73f)
            });
        }
        void RenderSkill(Burst b,float t)
        {
            V side=V.Cross(V.up,b.Axis);
            if(b.Step==0) Crossfire(b,side,t);
            else if(b.Step==1) Bastion(b,t);
            else if(b.Step==2) Cut(b,side,t);
            else Survey(b,side,t);
        }

        // Pairs of breech-like chevrons rush out along the firing axis.
        // These sit outside the sights. ShotLight owns the actual hitscan.
        void Crossfire(Burst b,V side,float t)
        {
            const int blue=0x119aff,ice=0x8cfbff;
            bool first=b.Count==1;
            float power=b.Power*(1-Mathf.SmoothStep(0,1,t));
            float travel=1-(1-t)*(1-t);
            for(int s=-1;s<=1;s+=2) {
                V outward=side*s;
                for(int i=0;i<(first?4:2);i++) {
                    float along=.83f+.78f*i+travel*(first?5.4f:3.1f);
                    V mid=b.At+b.Axis*along+V.up*(.87f+i*.17f)+outward*(.39f+along*.31f);
                    V back=mid-b.Axis*.43f-outward*.17f;
                    V tip=mid+b.Axis*.15f;
                    float span=.11f+i*.035f;
                    for(int n=-1;n<=1;n+=2) {
                        V p=back+V.up*(n*span);
                        V wide=V.up*(.037f+i*.009f);
                        batch.Slash(p,tip,wide*2.1f,blue,.73f*power,FlareBatch.Shape.Glow,.4f);
                        batch.Slash(p,tip,wide,ice,power,FlareBatch.Shape.Strip,.21f);
                        batch.Slash(p,tip,wide*.31f,White,power);
                    }
                    V tail=back-b.Axis*(.5f+travel)-outward*travel*.25f;
                    batch.Slash(tail,mid,V.up*.031f,blue,.8f*power);
                    batch.Star(tip,x*.17f,y*.22f,ice,power);
                }
            }
        }
        void Bastion(Burst b,float t)
        {
            const int amber=0xff9426,light=0xffec91;
            float reach=Data.GuardMeters;
            float fade=b.Power*(1-Mathf.SmoothStep(0,1,(t-.27f)*1.37f));
            V at=b.At+V.up*.059f;
            float shock=reach*Mathf.SmoothStep(.18f,1,t*2.71f)/.87f;
            batch.Spot(at,V.right*shock,V.forward*shock,amber,fade*.67f,.23f,FlareBatch.Shape.Ring);
            float height=Mathf.Sin(Mathf.Sqrt(t)*Mathf.PI);
            for(int i=0;i<18;i++) {
                float heading=i*20;
                V edge=Radius(heading,reach), tangent=V.Cross(edge.normalized,V.up);
                V center=at+edge;
                V a=at+Radius(heading-8,reach),d=at+Radius(heading+8,reach);
                V lift=V.up*(.185f+.73f*height);
                V crest=center+lift*1.4f;
                batch.Quad(a,d,d+lift,a+lift,amber,.24f*fade,FlareBatch.Shape.Strip,.12f);
                batch.Slash(a,d,V.up*.04f,amber,fade);
                for(int j=-1;j<=1;j+=2) {
                    V foot=j<0?a:d;
                    batch.Slash(foot,foot+lift,tangent*.029f,light,fade);
                    batch.Slash(foot+lift,crest,V.up*.062f,amber,fade);
                    batch.Slash(foot+lift,crest,V.up*.025f,White,fade);
                }
                if(i%2==0) {
                    V rise=lift*.34f;
                    batch.Slash(center+rise,center+rise*2.7f,tangent*.056f,light,fade);
                    batch.Slash(center+rise*1.85f-tangent*.24f,center+rise*1.85f+tangent*.24f,V.up*.064f,light,fade);
                }
            }
        }

        // The moving edge and both rails are line segments. Every part uses
        // the server's two endpoints, including casts stopped by a nearby wall.
        void Cut(Burst b,V side,float t)
        {
            bool first=b.Count==1;
            const int deep=0xbe2856,hot=0xff5035,core=0xffed9b;
            float fade=b.Power*(1-Mathf.SmoothStep(0,1,(t-.24f)/.76f));
            float distance=Mathf.Min(b.Scale,t*b.Life*BladeSpeed);
            if(distance<.05f) return;
            float span=(first?1.21f:.99f)*Mathf.Min(1,distance/.84f);
            V axis=b.Axis,up=V.up;
            V center=b.At+up*1.1f;
            V front=center+axis*distance;
            V line=side*.93f+up*.368f;
            V across=up*.93f-side*.368f;
            float tail=Mathf.Min(distance,5.6f);
            float end=Mathf.Max(0,distance-tail);
            for(int s=-1;s<=1;s+=2) {
                V tip=front+line*(s*span);
                V edge=front+line*(s*.85f*span);
                V from=center+line*(s*.72f*span)+axis*end;
                batch.Quad(from,edge,front,center+axis*end,hot,.31f*fade,FlareBatch.Shape.Strip,.12f);
                batch.Slash(from,edge,across*.067f,core,fade*.83f);
                batch.Slash(front,tip,across*.22f,deep,fade,FlareBatch.Shape.Glow,.13f);
                batch.Slash(front,tip,across*.128f,hot,fade,FlareBatch.Shape.Strip,.34f);
                batch.Slash(front,tip,across*.067f,core,fade,FlareBatch.Shape.Strip,.51f);
                batch.Slash(front,tip,across*.025f,White,fade);
                if(distance>1.43f) batch.Star(edge,x*.22f,y*.22f,core,fade);
            }
            V foot=b.At+up*.052f;
            batch.Slash(foot,foot+axis*distance,side*.193f,deep,fade*.79f,FlareBatch.Shape.Strip);
            batch.Slash(foot,foot+axis*distance,side*.062f,core,fade,FlareBatch.Shape.Strip,.39f);
            for(int i=1;i<=18;i++) {
                float along=i*b.Scale/19;
                if(along>distance) break;
                float age=t*b.Life-along/BladeSpeed;
                float f=(i*.618034f)%1;
                V launch=side*((i%2==0?1:-1)*(1+f*4))+up*(1.1f+f*2);
                V p=foot+axis*along+launch*age-up*(5.4f*age*age);
                if((p-eye).sqrMagnitude>1)
                    batch.Slash(p-launch*.045f,p,x*(.027f+f*.019f),i%3==0?hot:core,fade);
            }
        }
        void Survey(Burst b,V side,float t)
        {
            const int violet=0x9956ff,lilac=0xf6ceff;
            float fade=b.Power*(1-Mathf.SmoothStep(0,1,t));
            float lockOn=Mathf.SmoothStep(0,1,t*3.3f);
            V floor=b.At+V.up*.075f;
            // Scan light travels over the ground, leaving the sight picture
            // open. The raised brackets belong to the actual first lock only.
            float r=(.14f+.86f*lockOn)*12;
            float fan=Mathf.Lerp(4,56,lockOn);
            for(int j=-1;j<=1;j+=2) {
                V sweep=Quaternion.AngleAxis(j*fan,V.up)*b.Axis;
                V low=floor+sweep*1.2f,high=floor+sweep*13;
                batch.Quad(low,high,high+V.up*1.82f,low+V.up*.31f,violet,fade*.26f,FlareBatch.Shape.Strip,.16f);
                batch.Slash(low+V.up*.31f,high+V.up*1.82f,V.up*.046f,lilac,fade);
            }
            for(int j=-1;j<=1;j+=2) {
                V spoke=b.Axis;
                for(int i=1;i<=16;i++) {
                    V next=Quaternion.AngleAxis(j*3.75f*i,V.up)*b.Axis;
                    V a=floor+spoke*r,d=floor+next*r;
                    batch.Slash(a,d,(spoke+next)*.10f,0x421f94,fade,FlareBatch.Shape.Strip);
                    batch.Slash(a,d,(spoke+next)*.056f,lilac,fade,FlareBatch.Shape.Strip,.31f);
                    batch.Slash(a,d,(spoke+next)*.224f,violet,fade,FlareBatch.Shape.Glow,.36f);
                    if(i%4==0) batch.Slash(d-next*.57f,d+next*.24f,V.Cross(V.up,next)*.03f,lilac,fade);
                    spoke=next;
                }
            }
            if(b.Scale<=1.05f) return;
            V point=b.At+b.Axis*b.Scale+V.up*1.17f;
            float spread=Mathf.Clamp(b.Scale*.085f,.63f,1.51f)*(1.6f-.79f*lockOn);
            for(int i=-1;i<=1;i+=2) for(int j=-1;j<=1;j+=2) {
                V a=point+side*(spread*i)+V.up*(spread*j);
                V dir=side*(spread*i*.44f), lift=V.up*(spread*j*.44f);
                batch.Slash(a-dir,a,V.up*.092f,violet,fade);
                batch.Slash(a-lift,a,side*.092f,violet,fade);
                batch.Slash(a-dir,a,V.up*.032f,lilac,fade,FlareBatch.Shape.Strip,.32f);
                batch.Slash(a-lift,a,side*.032f,lilac,fade,FlareBatch.Shape.Strip,.32f);
            }
        }
    }
}
