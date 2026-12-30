using System;
using UnityEngine;
using V = UnityEngine.Vector3;
using static Ac.Remix.Art;

namespace Ac.Remix
{
    internal enum Part { Frame, Slide, Feed, Mechanic, Accessory, Grip, Support, LeftSleeve, RightSleeve, Fingers, Index }
    // Coordinates here use a local art grid. The held rigs and the equipment
    // preview share meshes. Dye affects the enamel, leaving the metal and fabric intact.
    internal sealed partial class GearMesh
    {
        readonly Art a;
        readonly int coat, trim, stripe, series;
        const int Steel=0x2546478, Edge=0x2a6bdcb, Quiet=0x32a3549, Deep=0x4101422,
                  Void=0x4080d19, Rubber=0x41b2435, Dark=0x2202b3c, Brass=0x2efac51,
                  Ivory=0xffefd6, Glass=0x13dfcd9, Heat=0x1ff502c, Pin=0x2768293;
        public static readonly int[] Paint={0,0x28cebe,0xffb01f,0x8b72ed,0xff5482,0xdadfe8};
        static Material finish;
        static readonly int ViewId=Shader.PropertyToID("_FirstPerson");
        static MaterialPropertyBlock firstPerson;
        GearMesh(Art art,int gun,int skin,int suit,int upgrade) {
            a=art;
            series=upgrade<0?0:upgrade<Data.Weapons.Length?1:2;
            coat=skin==0 ? gun==0?0xffac2c:gun==1?0xf0502f:0x1eb59b:Paint[skin];
            trim=skin==5?0x1a2946:gun==2?0xffc14b:Ivory;
            stripe=skin==5?0x2b801f:0x2f4b654;
            if(upgrade>=0) {
                if(skin==0) coat=SpecialPaint[upgrade];
                trim=upgrade<Data.Weapons.Length?Brass:Ivory;
                stripe=upgrade<Data.Weapons.Length?Glass:ArcLight;
            }
            if(suit!=0) { coat=Uniform.Fabric[suit];trim=Uniform.Light[suit]; }
        }
        public static Transform Mount(Transform parent,int gun,int skin,int mod,Part part,bool held,int role,FieldKit kit)
        {
            // Gloves only depend on the coat and grip, not on the attached magazine.
            int id=Data.Loadouts[role,gun];
            bool melee=id==5 || id==6;
            if(!HasPart(id,part)) return Child(parent,part.ToString());
            int rig=id==8?1:gun;
            int shape=part>=Part.Grip?0:mod;
            if(part==Part.Slide && rig==2 && mod!=3) shape=0;
            int suit=part>=Part.Grip?kit.Suit:0;
            int series=part<Part.Grip?kit.Variant(gun):0;
            string name="C"+role+"-"+(gun+1)+"-"+skin+"-"+shape+"-"+part+"-"+suit+"-"+series;
            var mesh=Cached(name,m=>{
                var draw=new GearMesh(m,gun,skin,suit,series>0?kit.UpgradeId(role,gun):-1);
                if(!melee) draw.Instrument(id,part,mod);
                if(series==1) draw.Upgrade(id,mod,part);
                if(series==2) draw.Endurance(id,mod,part);
                if(part==Part.Accessory) { draw.Accessory(id);return; }
                if(part==Part.Mechanic) { draw.MovingPart(id,mod);return; }
                if(part==Part.Slide && id==7) { draw.BoltHandle();return; }
                if(melee && part==Part.Frame) { draw.Forge(id,mod);return; }
                if(id>=3 && part==Part.Frame) { draw.SpecialGun(id,mod);return; }
                if(melee && (part==Part.Grip || part==Part.Support || part==Part.Index || part==Part.Fingers)) {
                    draw.SwordHand(part==Part.Support || part==Part.Fingers,part==Part.Index || part==Part.Fingers);
                    return;
                }
                switch(part) {
                    case Part.Frame:
                        if(gun==1) draw.Tempest(mod);
                        else if(gun==0) draw.Comet(mod);
                        else draw.Thunder(mod);
                        draw.Trim(gun,mod);
                        break;
                    case Part.Slide: draw.Mechanism(rig,mod); break;
                    case Part.Feed: draw.Feed(rig,id==3?3:mod); break;
                    case Part.Grip: draw.StrongHand(rig); draw.Glove(role,rig,false); break;
                    case Part.Support: draw.SupportArm(rig,false); draw.Glove(role,rig,true); break;
                    case Part.Fingers: draw.SupportArm(rig,true);break;
                    case Part.Index: draw.TriggerFinger(rig);break;
                    case Part.LeftSleeve: case Part.RightSleeve:
                        bool left=part==Part.LeftSleeve;
                        draw.Sleeve(left);
                        if(suit!=0) draw.SuitCuff(suit,left); else draw.Cuff(role,left);
                        break;
                }
            });
            var item=Put(parent,mesh,default,false);
            var renderer=item.GetComponent<MeshRenderer>();
            if(!finish) finish=Resources.Load<Material>("RemixGear");
            renderer.sharedMaterial=finish;
            if(held) {
                if(firstPerson==null) {
                    firstPerson=new MaterialPropertyBlock(); firstPerson.SetFloat(ViewId,1);
                }
                renderer.SetPropertyBlock(firstPerson);
            }
            if(part==Part.Mechanic && id==1) GlassPane(item,mod,held);
            return item;
        }
        public static bool HasPart(int id,Part part)
        {
            if(part==Part.Accessory) return id==2 || id==3 || id==4 || id==7 || id==8;
            if(part==Part.Mechanic) return id!=0 && id!=5;
            return (part!=Part.Feed && part!=Part.Slide) || (id!=5 && id!=6);
        }
        static V P(float x,float y,float z)=>new V(x,y,z)*.001f;
        void Box(float x,float y,float z,float width,float height,float depth,int c,
                 float bevel=0,float tilt=0,float turn=0,float roll=0)
            =>a.Box(P(x,y,z),P(width,height,depth),c,bevel*.001f,tilt,turn,roll);
        void Lathe(float y,float z0,float z1,float r0,float r1,int c,float x=0,int n=20)
            =>a.Tube(P(x,y,z0),P(x,y,z1),r0*.001f,r1*.001f,c,n);
        void Tube(V from,V to,float r,float end,int c,int n=18)
            =>a.Tube(from,to,r*.001f,end*.001f,c,n);
        void Link(V from,V to,float w,float h,int c,float bevel=0)
            =>a.Beam(from,to,w*.001f,h*.001f,c,bevel*.001f);
        static V[] Section(float z,float half,float bottom,float top,float bevel) {
            float b=Mathf.Min(half*.95f,Mathf.Min(bevel,(top-bottom)*.46f));
            return new[] { P(-half+b,top,z),P(half-b,top,z),P(half,top-b,z),P(half,bottom+b,z),
                           P(half-b,bottom,z),P(-half+b,bottom,z),P(-half,bottom+b,z),P(-half,top-b,z) };
        }
        void Hull(int c,params (float z,float half,float bottom,float top,float bevel)[] cuts) {
            V[] back=null;
            for(int j=0;j<cuts.Length;j++) {
                var (z,x,lo,hi,b)=cuts[j];
                var rim=Section(z,x,lo,hi,b);
                var middle=P(0,(hi+lo)*.5f,z);
                for(int k=0;k<8;++k) {
                    int l=(k+1)%8;
                    if(j==0 || j==cuts.Length-1)
                        a.Tri(middle,rim[k],rim[l],j==0?V.back:V.forward,c);
                    if(j==0) continue;
                    a.Quad(back[k],back[l],rim[l],rim[k],rim[k]+rim[l]-2*middle,c);
                }
                back=rim;
            }
        }
        void Plate(float x,float depth,int c,params (float z,float y)[] corners) {
            for(int s=-1;s<=1;s+=2) {
                var center=V.zero;
                foreach(var (z,y) in corners) center+=P((x+depth)*s,y,z);
                center/=corners.Length;
                for(int i=0;i<corners.Length;i++) {
                    var (z,y)=corners[i];var (z1,y1)=corners[(i+1)%corners.Length];
                    var lhs=P((x+depth)*s,y,z);var rhs=P((x+depth)*s,y1,z1);
                    a.Tri(center,lhs,rhs,V.right*s,c);
                    a.Quad(P(x*s,y,z),lhs,rhs,P(x*s,y1,z1),lhs+rhs-2*center,c);
                }
            }
        }
        void PinAt(float x,float y,float z,float size=4) {
            for(int s=-1;s<=1;s+=2) {
                Tube(P(s*x,y,z),P(s*(x+1.6f),y,z),size,size,Void,14);
                Tube(P(s*(x+1.5f),y,z),P(s*(x+2.2f),y,z),size*.73f,size*.61f,Pin,8);
                Tube(P(s*(x+2.1f),y,z),P(s*(x+2.5f),y,z),size*.33f,size*.33f,Deep,6);
            }
        }
        void Rib(float x,float y,float z,float thick,float h,float w,int c,float angle=0) {
            for(int s=-1;s<=1;s+=2) Box(x*s,y,z,thick,h,w,c,Math.Min(1.25f,thick*.3f),angle);
        }
        void Rails(float y,int z,int count,float w=31) {
            int len=count*10;
            Box(0,y,z+len*.5f-4,w-6,6,len,Quiet,2);
            for(int j=0;j<count;j++)
                Box(0,y+4,z+j*10,w,5,6,j==0?Steel:Dark,1.4f);
        }
        void Grip(int gun)
        {
            float stub=gun==0?0:-11;
            Box(0,-79+stub,-37,45,131,56,Rubber,10,17);
            Box(0,-85+stub,-37,48,99,39,Quiet,7,17);
            for(int i=0;i<8;++i) Rib(23,-49+stub-i*9,-27-i*2.8f,4,4,35,Deep,18);
            Rib(21,-43+stub,-34,7,13,33,coat,18);
            PinAt(25,-56+stub,-29,5);
            // A continuous trigger guard and a gold control inside it.
            Link(P(0,-32+stub,0),P(0,-66+stub,-1),12,11,Dark,2);
            Box(0,-65+stub,28,13,8,66,Quiet,3);
            Link(P(0,-65+stub,57),P(0,-17+stub,68),13,10,Steel,2);
            Link(P(0,-25+stub,24),P(0,-50+stub,16),9,9,Brass,2);
            Link(P(0,-50+stub,16),P(0,-58+stub,25),8,7,Brass,2);
        }
        void Visor(float y,float z,bool longLens)
        {
            // Clear sight window. Each lip has an inner wall and two coloured bevels.
            void Rim(float start,float depth,float u,float v,int color) {
                var outside=Section(z+start,u,y-u*.83f,y+u*.78f,u*.38f);
                var inside=Section(z+start,v,y-v*.83f,y+v*.78f,v*.38f);
                var offset=P(0,0,depth);
                for(int i=0;i<8;i++) {
                    int k=(i+1)%8;
                    var n=outside[k]+outside[i]-P(0,y*2,(z+start)*2);
                    a.Quad(outside[i],outside[k],inside[k],inside[i],V.back,color);
                    a.Quad(outside[i]+offset,outside[k]+offset,inside[k]+offset,inside[i]+offset,V.forward,color);
                    a.Quad(outside[i],outside[k],outside[k]+offset,outside[i]+offset,n,color);
                    a.Quad(inside[i],inside[k],inside[k]+offset,inside[i]+offset,-n,color);
                }
            }
            float depth=longLens?55:23;
            Box(0,y-33,z+depth/2,61,15,depth+18,Dark,3);
            Box(0,y-31,z+depth/2,72,8,depth+1,Steel,3);
            Rim(-2,depth+4,38,28,Quiet);
            Rim(-4,4,36,32,Edge);
            Rim(-5,3,32,28,Deep);
            Rim(0,depth-2,39,37,coat);
            Rim(depth-1,3,32,30,Glass);
            Box(0,y+29,z+depth/2,27,5,depth+2,Rubber,2);
            Box(0,y+28,z-4,13,3,2,Glass);
            Box(0,y-30,z-11,22,5,3,Void,1);
            for(int i=-1;i<2;++i) Box(i*6,y-30,z-13,3,2,1,Charge(i+1,3));
            for(int s=-1;s<=1;s+=2) {
                Box(s*35,y,z-5,3,10,2,Glass);
                Tube(P(s*36,y-12,z+depth*.5f),P(s*43,y-12,z+depth*.5f),9,9,Deep,18);
                Tube(P(s*43,y-12,z+depth*.5f),P(s*46,y-12,z+depth*.5f),8,6,Steel,18);
            }
        }
    }
}
