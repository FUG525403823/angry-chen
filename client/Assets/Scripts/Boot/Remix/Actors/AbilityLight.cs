using UnityEngine;
using static Ac.Remix.Art;
using V=UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class CombatLight
    {
        enum Wave { Focus, Surge, Ice, Aid, Heal, Supply, Rage, Phase, Pump }
        void Pulse(V at,Wave kind,int tint,float radius,bool own,bool boosted=false)
        {
            Add(new Burst {
                Type=Kind.Wave,Step=(int)kind,At=at+V.up*.082f,
                Life=kind==Wave.Focus?.32f:kind==Wave.Surge?.459f:.64f,
                Scale=radius,Power=own?.98f:.63f,Tint=tint,Hot=boosted?0xff982e:White,
                Count=radius>4.1f?18:radius>2?12:8
            });
        }
        public void Core(Effect e,bool own,V p)
        {
            switch(e.Amount) {
                case 0: Pulse(p,Wave.Focus,0xffc13b,.68f,own);break;
                case 1: Pulse(p,Wave.Surge,0xff7542,e.Flags>0?Data.ShockMasterMeters:Data.ShockMeters,own);break;
                case 2: Pulse(p,Wave.Ice,0x9295ff,Data.FrostMeters,own,e.Flags>0);break;
                case 3: Pulse(p,Wave.Aid,Mint,Data.AidMeters,own);break;
            }
        }
        public void Utility(Effect e,bool own,float height=0)
        {
            V p=XZ(e.At,height);
            if(e.Kind==Fx.Dodge) {
                V dir=XZ(e.Dest).normalized;
                if(dir.sqrMagnitude>.01f)
                    Add(new Burst { Type=Kind.Dash,At=p,Life=.269f,Axis=dir,Power=own?.67f:.51f,Scale=3.2f });
            } else if(e.Kind==Fx.Heal) Pulse(p,Wave.Heal,Mint,2.35f,own);
            else if(e.Kind==Fx.Roar) SkillBurst(e,p,own);
            else if(e.Amount==0) Pulse(p,Wave.Heal,0x3cffab,7,own);
            else if(e.Amount==1) Pulse(p,Wave.Ice,0x63eaff,7,own);
            else if(e.Amount==2) Pulse(p,Wave.Supply,0x42bfff,7,own);
        }
        public void Gadget(Effect e,int id,bool own)
        {
            V p=XZ(e.At);
            switch(id) {
                case 1: Pulse(p,Wave.Aid,0x40d8ff,2.14f,own);break;
                case 2: Pulse(p,Wave.Heal,0x46ffad,2.31f,own);break;
                case 3: Pulse(p,Wave.Rage,Gold,2.13f,own);break;
                case 4: Pulse(p,Wave.Phase,0xc68cff,1.86f,own);break;
                case 5: Pulse(p,Wave.Pump,0x5cfff5,2.34f,own);break;
                case 6: Pulse(p,Wave.Surge,0xff832e,Data.PulseMeters,own);break;
            }
        }
        public void Fracture(V at,int tint,bool armor,bool split)
        {
            Add(new Burst {
                Type=Kind.Fracture,At=at,Life=armor?.62f:.49f,Scale=armor?2.67f:split?1.62f:1.39f,
                Tint=tint,Hot=armor?0xbdf9ff:White,Step=armor?0:split?1:2,Power=armor?1:.8f,Count=armor?17:10
            });
        }
        void Radiate(Burst b,float t)
        {
            var mode=(Wave)b.Step;
            float ramp=1-(1-t)*(1-t)*(1-t);
            float fade=b.Power*(1-Mathf.SmoothStep(0,1,(t-.16f)*1.19f));
            if(mode==Wave.Focus) {
                float distance=(b.At-eye).magnitude;
                if(distance<.17f) return;
                float size=Mathf.Min(2.7f,distance*.23f);
                V p=b.At+y*(size*(.07f+.135f*ramp));
                for(int j=-1;j<=1;j+=2) {
                    V point=p+x*(size*j*(.55f-.28f*ramp));
                    V back=point+x*(size*j*.139f);
                    var width=y*(size*.064f);
                    for(int s=-1;s<=1;s+=2) {
                        V a=back+y*(s*.154f*size);
                        batch.Slash(a,point,width*1.74f,0x84291c,.87f*fade,FlareBatch.Shape.Strip);
                        batch.Slash(a,point,width,b.Tint,fade,FlareBatch.Shape.Strip,.16f);
                    }
                    batch.Spot(point,x*(size*.105f),y*(size*.105f),White,fade,.59f);
                }
                return;
            }
            float radius=b.Scale*(.071f+.929f*ramp);
            // Ring brightness peaks at UV radius .87. Place that crest at the
            // gameplay radius. Break up its interior to keep enemy tells clear.
            float edge=radius/.87f;
            batch.Spot(b.At,V.right*edge,V.forward*edge,b.Tint,fade*.54f,.31f,FlareBatch.Shape.Ring);
            if(mode==Wave.Surge || mode==Wave.Ice)
                batch.Spot(b.At,V.right*edge*.863f,V.forward*edge*.863f,b.Hot,
                    fade*.34f,.35f,FlareBatch.Shape.Ring);
            bool ward=mode==Wave.Aid || mode==Wave.Phase;
            for(int k=0;k<b.Count;k++) {
                float f=(k*.618034f)%1;
                float angle=k*360f/b.Count;
                V axis=Radius(angle,1), tangent=V.Cross(axis,V.up);
                V point=b.At+axis*radius;
                float height=(.27f+.59f*f)*fade;
                if(mode==Wave.Surge || mode==Wave.Rage) {
                    var top=point+V.up*height;
                    batch.Slash(point-axis*(1-t)*.35f,top+axis*.26f,tangent*.066f,b.Tint,fade);
                    batch.Spot(point,x*.61f,y*.38f,b.Tint,.42f*fade,.47f);
                    batch.Slash(point-axis*Mathf.Min(radius,.64f),point,tangent*.062f,White,fade*.85f);
                } else if(mode==Wave.Ice) {
                    // A dark facet, a bright facet, and the glint on the tip.
                    float h=height*Mathf.SmoothStep(0,1,5*t)*1.69f;
                    var tip=point+V.up*h+axis*(.29f*h);
                    var left=point-x*h*.213f;
                    var right=point+x*h*.185f;
                    var knee=point+V.up*h*.38f;
                    batch.Quad(point,left,knee-x*h*.17f,tip,b.Tint,.81f*fade,FlareBatch.Shape.Strip);
                    batch.Quad(point,right,knee+x*h*.19f,tip,0x91fbff,.86f*fade,FlareBatch.Shape.Strip,.21f);
                    batch.Slash(point,tip,x*.029f,White,fade);
                    batch.Spot(tip,x*.26f,y*.23f,b.Hot,fade*.7f,.63f);
                } else if(ward) {
                    // Segmented plates rise off the boundary. Leave gaps
                    // between the panels and a clear line of sight at eye level.
                    V a=b.At+Radius(angle-148f/b.Count,radius);
                    V d=b.At+Radius(angle+148f/b.Count,radius);
                    V lift=V.up*(.81f+.47f*f)*Mathf.Sin(t*Mathf.PI);
                    batch.Quad(a,d,d+lift,a+lift,b.Tint,.24f*fade,FlareBatch.Shape.Strip,.23f);
                    batch.Slash(a+lift,d+lift,V.up*.032f,b.Tint,fade);
                    batch.Slash(a,a+lift,tangent*.024f,b.Tint,fade*.61f);
                } else {
                    bool pump=mode==Wave.Pump;
                    V rise=b.At+axis*(radius*(pump?1-t*.81f:.63f+.26f*f))+V.up*(.22f+1.61f*t*(.41f+f));
                    float scale=.117f+.087f*f;
                    if((rise-eye).sqrMagnitude<1.27f) continue;
                    V side=x*scale,up=y*scale;
                    batch.Spot(rise,side*2,up*2,b.Tint,fade*.64f,.57f);
                    batch.Slash(rise-up,rise+up,side*.28f,b.Tint,fade,FlareBatch.Shape.Strip);
                    if(mode==Wave.Heal)
                        batch.Slash(rise-side,rise+side,up*.28f,White,fade,FlareBatch.Shape.Strip);
                    else
                        batch.Slash(rise-up+side*.57f,rise+up+side*.57f,side*.23f,White,fade);
                }
            }
        }
        void Rupture(Burst b,float t)
        {
            V p=b.At;
            float distance=(p-eye).magnitude;
            float near=Mathf.Clamp01((distance-.21f)/.91f);
            float sizeScale=Mathf.Min(1,distance/(b.Step==0?3.19f:1.92f));
            float reach=b.Scale*sizeScale;
            float r=reach*(1-(1-t)*(1-t));
            float fade=b.Power*(1-t)*near;
            if(t<.37f) {
                float heat=(1-t/.37f)*fade;
                batch.Star(p,x*reach,y*reach*.74f,b.Hot,heat);
                if(b.Step==0) batch.Spot(p,x*r,y*r,b.Tint,heat*.84f,.36f,FlareBatch.Shape.Ring);
            }
            for(int k=0;k<b.Count;k++) {
                float f=(k*.618034f)%1;
                V dir=Radius(k*137.5f,.53f+f);
                V v;
                if(b.Step==2) v=p+dir*r+V.up*((.4f+f)*r-t*t*reach*1.54f);
                else {
                    // The first shards skim the visible skin of the shell.
                    // Limit depth toward the eye, even on a point-blank break.
                    float angle=k*2.39996f;
                    V fan=x*Mathf.Cos(angle)+y*Mathf.Sin(angle);
                    v=p+fan*(r*(.48f+f*.68f))+V.up*reach*t*(.69f-1.76f*t);
                }
                if(v.y<.036f || (v-eye).sqrMagnitude<.177f) continue;
                float size=(.13f+f*.136f)*(1-t)*sizeScale;
                if(b.Step==2) {
                    float s=size*(1+3*t);
                    batch.Spot(v,x*s,y*s*1.42f,0xaaf3ff,fade*.57f,.083f);
                } else {
                    V h=x*(Mathf.Cos(k+t*12)*size),u=y*size;
                    batch.Quad(v-h,v-u,v+h,v+u,b.Tint,.65f*fade,FlareBatch.Shape.Strip,.23f);
                    batch.Slash(v+h,v+u,x*(.04f*sizeScale),b.Hot,fade);
                }
            }
        }
        void Gust(Burst b,float t)
        {
            V side=V.Cross(b.Axis,V.up);
            for(int k=0;k<8;k++) {
                float f=(k*.618034f)%1;
                V p=b.At+b.Axis*(t*b.Scale)+side*((k%2==0?1:-1)*(.23f+.4f*f))+V.up*(.11f+f*.86f);
                if((p-eye).sqrMagnitude<.46f) continue;
                batch.Slash(p-b.Axis*(.51f+f),p+b.Axis*.32f,V.up*.052f,
                    k%2==0?0x67ebff:White,(1-t)*b.Power,FlareBatch.Shape.Glow,.41f);
            }
        }
    }
}
