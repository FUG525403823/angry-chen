using UnityEngine;
using static Ac.Remix.Art;
using V = UnityEngine.Vector3;
using Mat = Ac.Remix.Data.Surface;

namespace Ac.Remix
{
    internal sealed partial class Scenery
    {
        // The field, not a second visual level description, defines the contact
        // faces. Cache by size as the small layouts have different boundaries.
        void BuildCourt(Court field)
        {
            bool town=field.Id==1;
            string id="Versus "+field.Id+" "+field.Depth+" ";
            if(town) Atmosphere(0x2574ce,0xffe4bf,0xffe78d,0xb9b2cf,0xffe6b5,1.33f,0,42,115);
            else Atmosphere(0x137cca,0xffdb9f,0xfff0c4,0xb7adc3,0xffe4b7,1.41f,0,50,127);
            key.transform.localRotation=Quaternion.Euler(town?48:52,town?32:-28,0);
            key.shadowStrength=town?.74f:.69f;
            Put(Root,Cached(id+"ground",a=>CourtPaving(a,field,town)));
            Put(Root,Cached(id+"skyline",a=>CourtVista(a,field,town)),default,false);
            for(int k=0;k<4;k++) {
                int edge=k;
                Put(Root,Cached(id+"street "+k,a=>BorderHomes(a,field,edge,town)));
            }
            contact=new FlareBatch(Root,"Footings",field.Solids.Length+5,-115);
            contact.Begin();
            foreach(var s in field.Solids) {
                if(s.Bottom>0 || s.Gx!=0 || s.Gz!=0) continue;
                contact.Spot(At(s.X,.014f,s.Z),V.right*(s.W+.48f),V.forward*(s.D+.48f),
                    0x170f27,.43f,0,FlareBatch.Shape.Shade);
            }
            contact.End();
            // Cull architecture by neighbourhood. Each batch uses one material.
            for(int z=-1;z<=1;++z) for(int x=-1;x<=1;++x) {
                int north=z,east=x;
                bool InBlock(Solid s)=>Mathf.Clamp(Mathf.RoundToInt(s.X/13),-1,1)==east &&
                    Mathf.Clamp(Mathf.RoundToInt(s.Z/17),-1,1)==north;
                if(!System.Array.Exists(field.Solids,InBlock)) continue;
                Put(Root,Cached(id+"district "+x+" "+z,a=>{
                    for(int j=0;j<field.Solids.Length;j++) {
                        var s=field.Solids[j];
                        if(InBlock(s)) CourtSolid(a,s,j,town);
                    }
                }));
            }
            if(town) TownLife(field,id);
            else DesertLife(field,id);
        }

        static void CourtPaving(Art a,Court field,bool town)
        {
            float w=field.Width,d=field.Depth;
            a.Box(V.down*.21f,At(w*2+3,.42f,d*2+3),Finish(town?Ground.Tile:Ground.Dirt,town?0xe4b88c:0xe2aa66));
            var rand=new System.Random(17+field.Id);
            for(int i=0;i<620;i++) {
                float x=(float)(rand.NextDouble()*2-1)*w,z=(float)(rand.NextDouble()*2-1)*d;
                float q=(float)rand.NextDouble();
                if(town) {
                    if(i%2==0) continue;
                    x=Mathf.Round(x*2)*.5f;z=Mathf.Round(z*3)/3;
                    a.Box(At(x,.001f,z),At(.457f,.003f,.29f),i%3==0?0xd9ab85:0xe6c79d);
                } else {
                    a.Box(At(x,.001f,z),At(.047f+q*.116f,.003f,.08f+q*.16f),i%3==0?0xc89055:0xedc17a,0,0,q*185);
                }
            }
            for(int sign=-1;sign<=1;sign+=2) {
                int side=sign==1?0x1c74d3:0xc44135;
                float lane=w-(town?3.32f:3.51f);
                a.Box(At(sign*lane,.001f,0),At(town?4.15f:5.09f,.004f,2*d-.08f),
                    Finish(town?Ground.Tile:Ground.Dirt,town?0xb5806b:0xd8a060));
                for(int j=-1;j<=1;j+=2) {
                    float x=lane*sign+j*(town?1.97f:2.4f);
                    a.Box(At(x,.005f,0),At(.118f,.004f,d*2),town?0xdab195:0xf9d890);
                    for(float z=-d+1;z<d;z+=2.42f)
                        a.Box(At(x-j*.16f,.005f,z),At(.105f,.004f,1.05f),town?0x855750:0xc3864e);
                }
                for(int i=-4;i<=4;i++) for(int j=-1;j<=1;j+=2) {
                    float z=(d-1.16f)*sign;
                    a.Beam(At(i*1.74f,.01f,z),At(i*1.74f+j*.43f,.01f,z+sign*.39f),.133f,.008f,side);
                }
                a.Box(At(0,.006f,sign*(d-.19f)),At(2*w,.006f,.22f),side);
            }
            if(town) {
                a.Ring(V.up*.007f,4.6f,.4f,0xa9745e,40);
                a.Ring(V.up*.009f,4.372f,.09f,Cream,40,true);
                a.Ring(V.up*.007f,3.64f,.25f,0x3b8991,40,true);
                a.Box(At(10,.007f,0),At(8,.009f,12),Finish(Ground.Tile,0xe2b480));
            } else {
                a.Box(At(0,.005f,0),At(12,.006f,6.4f),Finish(Ground.Boardwalk,0x926451));
                for(int x=-2;x<=2;x++) for(int j=-1;j<=1;j+=2) {
                    a.Box(At(x*1.2f,.012f,3.15f*j),At(.72f,.007f,.146f),0xf7c53c,0,0,24);
                }
            }
        }

        static void CourtVista(Art a,Court field,bool town)
        {
            var roll=new System.Random(416);
            for(int i=0;i<48;i++) {
                float t=360f*i/48;
                V center=Radius(t,63+roll.Next(18));
                float h=roll.Next(6,22);
                if(town) {
                    a.Ball(center-V.up*3,At(14,h,16),i%3==0?0x527e86:0x558895,9,6);
                    if(i%2==0) a.Ball(center*.87f-V.up*2,At(8,h*.57f,11),0x668452,8,6);
                } else {
                    a.Ball(center-V.up*5,At(17,h*.81f,14),i%2==0?0xc0785f:0xe19965,7,5);
                    if(i%4==0) a.Tube(center-V.up,center+V.up*h,9,6,0xc27b5e,7);
                }
                if(i%5==1) for(int j=0;j<5;j++)
                    a.Ball(center+At(j*4-8,24+roll.Next(4),0),At(6,j==2?4:2,4),Finish(Ground.Cloud,0xfff6db),10,6);
            }
        }
        static void BorderHomes(Art a,Court f,int edge,bool town)
        {
            bool east=edge%2==1;
            int sign=edge<2?-1:1;
            V outDir=(east?V.right:V.forward)*sign;
            V line=east?V.forward:V.right;
            float half=east?f.Depth:f.Width,reach=east?f.Width:f.Depth;
            int count=Mathf.CeilToInt(half*2/6f);
            float length=half*2/count;
            var roll=new System.Random(287+edge+f.Id*197);
            for(int i=0;i<count;i++) {
                float pos=-half+(i+.5f)*length;
                float h=(i%3==2?2.28f:3.76f)+roll.Next(0,4)*.96f;
                V p=outDir*(reach+1.51f)+line*pos;
                var home=new Solid(p.x,p.z,east?1.5f:length*.5f,east?length*.5f:1.5f,0,h,0,0,Mat.Plaster);
                CourtHouse(a,home,i+19*edge,town,true);
                if(town) {
                    if(i%2==0) Cypress(a,p+outDir*1.96f,roll.Next(6,12));
                    if(i%3==1) TownPot(a,p+V.up*h,1.45f);
                } else {
                    if(i%3==1) DesertCactus(a,p+outDir*2,5.7f);
                    if(i%2==0) DesertCactus(a,p+V.up*h,.92f);
                }
            }
        }

        // A cap is a slice of the solid, never another full box with its top
        // at the same height. Keep trim below the exposed deck on all four sides.
        static void Band(Art a,Solid s,float bottom,float top,int color,float lip=0,float bevel=0)
        {
            if(top<=bottom) return;
            a.Box(At(s.X,(bottom+top)*.5f,s.Z),At(2*(s.W+lip),top-bottom,2*(s.D+lip)),color,bevel);
        }

        internal static void CourtSolid(Art a,Solid s,int index,bool town)
        {
            float y=(s.Bottom+s.Top)*.5f,h=s.Top-s.Bottom;
            var p=At(s.X,y,s.Z);var size=At(2*s.W,h,2*s.D);
            int stone=town?0xdfb285:0xe3a362;
            switch(s.Art) {
                case Mat.Step:case Mat.Incline: CourtSlope(a,s,town);return;
                case Mat.Van: DesertTruck(a,s);return;
                case Mat.Barrel: TownWine(a,s);return;
                case Mat.Planter: TownGarden(a,s);return;
                case Mat.Gate: CourtDoor(a,s,town);return;
                case Mat.Crate: Freight(a,s);return;
                case Mat.Plaster: CourtHouse(a,s,index,town,false);return;
                case Mat.Column:
                    if(town && s.Top>8) {TownTower(a,s);return;}
                    Band(a,s,s.Bottom,s.Bottom+.29f,town?0xb16c5a:0x916040,.018f,.016f);
                    Band(a,s,s.Bottom+.29f,s.Top-.29f,town?0xe5c09a:0xd1894e,.025f);
                    Band(a,s,s.Top-.29f,s.Top,town?0xb16c5a:0x916040,.018f,.016f);
                    return;
                case Mat.Crawl:
                    a.Box(p,size,town?0xd47b55:0x20719b,.02f);
                    for(int j=-1;j<=1;j+=2) for(int i=-2;i<=2;i++) {
                        a.Box(p+At(i*.5f,-h*.5f+.18f,j*(s.D+.007f)),At(.26f,.25f,.015f),Gold,0,0,0,-33);
                    }
                    return;
                case Mat.Wood:case Mat.Railing:case Mat.Slab:case Mat.Tile:case Mat.Roof:
                    int skin=s.Art==Mat.Tile || s.Art==Mat.Roof?Finish(Ground.Tile,0xb95438):
                        s.Art==Mat.Slab && town?Finish(Ground.Boardwalk,0xb67349):Finish(Ground.Timber,town?0xa55737:0x965134);
                    float cap=s.Top-Mathf.Min(.11f,h*.31f);
                    Band(a,s,s.Bottom,cap,skin);
                    Band(a,s,cap,s.Top,s.Art==Mat.Roof?0xdf8151:town?0xe0b389:0xe9ad6e,.022f,.012f);
                    if(s.Art==Mat.Railing || s.Art==Mat.Wood && h>1) {
                        int n=Mathf.CeilToInt(Mathf.Max(s.W,s.D)*2);
                        for(int j=0;j<n;j++) {
                            var offset=s.W>s.D?At(((j+.5f)/n*2-1)*s.W,0,0):At(0,0,((j+.5f)/n*2-1)*s.D);
                            a.Box(p+offset-V.up*(s.Top-cap)*.5f,
                                s.W>s.D?At(.101f,cap-s.Bottom,size.z+.034f):At(size.x+.034f,cap-s.Bottom,.101f),0x553635);
                        }
                    }
                    return;
                default:
                    int tint=s.Art==Mat.Stone?town?0xc5916f:0xf0b573:stone;
                    if(s.Art==Mat.Stone && s.X==0 && s.Z==0 && town) {TownFountain(a,s);return;}
                    if(h<=1.2f) {a.Box(p,size,tint,.018f);return;}
                    Band(a,s,s.Bottom,s.Bottom+.24f,0x94634c,.012f);
                    Band(a,s,s.Bottom+.24f,s.Top-.24f,tint);
                    Band(a,s,s.Top-.24f,s.Top,0xffcf92,.018f,.012f);
                    if(s.W>4) for(int j=-1;j<=1;j+=2)
                        CourtBadge(a,p+At(0,.06f,j*(s.D+.025f)),j,town,Mathf.Min(1,h*.35f));
                    return;
            }
        }

        static void CourtSlope(Art a,Solid s,bool town)
        {
            // The collision surface stays continuous. A visible stair has
            // treads and risers only, with no sloping face cutting through them.
            bool along=s.Gz!=0;
            V toward=along?V.forward*Mathf.Sign(s.Gz):V.right*Mathf.Sign(s.Gx);
            V cross=along?V.right*s.W:V.forward*s.D;
            V rise=toward*(along?s.D:s.W)+V.up*(s.Top-s.Bottom);
            V center=At(s.X,s.Top,s.Z);
            if(s.Art==Mat.Step) {
                int steps=Mathf.CeilToInt((s.Top-s.Bottom)*2/.16f);
                V first=center-rise;
                V run=toward*(2*(along?s.D:s.W)/steps);
                float stepHeight=2*(s.Top-s.Bottom)/steps;
                for(int i=0;i<steps;i++) {
                    V foot=first+run*i;
                    V front=foot+V.up*((i+.5f)*stepHeight);
                    V back=front+run,lip=front+run*.19f;
                    V low=front-V.up*(i==0?stepHeight*.5f:stepHeight);
                    a.Quad(low-cross,low+cross,front+cross,front-cross,-toward,0xb07855);
                    a.Quad(front-cross,front+cross,lip+cross,lip-cross,V.up,0xe9b883);
                    a.Quad(lip-cross,lip+cross,back+cross,back-cross,V.up,i%2==0?0xd4a076:0xdba77c);
                    for(int j=-1;j<=1;j+=2) {
                        V edge=cross*j;
                        a.Quad(foot+edge,front+edge,back+edge,foot+run+edge,edge,0xae7250);
                    }
                }
                return;
            }
            int top=Finish(town?Ground.Tile:Ground.Boardwalk,town?0xd59364:0xbb8052);
            V Bottom(int x,int z)=>At(s.X+x*s.W,s.Bottom,s.Z+z*s.D);
            V Up(int x,int z) {
                V p=Bottom(x,z);p.y=s.Roof(p.x,p.z);return p;
            }
            var normal=At(-s.Gx,1,-s.Gz).normalized;
            a.Quad(Up(-1,-1),Up(-1,1),Up(1,1),Up(1,-1),normal,top);
            // At the toe, one side of the quad has zero height. A degenerate
            // first triangle cannot supply the winding or normal of that face.
            void Wall(V l,V u,V v,V r,V outwards,int color) {
                bool left=u.y>l.y+.0001f,right=v.y>r.y+.0001f;
                if(left && right) a.Quad(l,u,v,r,outwards,color);
                else if(left) a.Tri(l,u,r,outwards,color);
                else if(right) a.Tri(l,v,r,outwards,color);
            }
            for(int i=-1;i<=1;i+=2) {
                Wall(Bottom(i,-1),Up(i,-1),Up(i,1),Bottom(i,1),V.right*i,town?0xb57852:0x875336);
                Wall(Bottom(-1,i),Up(-1,i),Up(1,i),Bottom(1,i),V.forward*i,town?0xce956f:0x986341);
            }
            const int count=14;
            for(int i=0;i<count;i++) {
                V plank=center+rise*((i+.5f)*2/count-1)+normal*.012f;
                a.Beam(plank-cross,plank+cross,.052f,.016f,i%3==0?0xf5bc6a:0x825032);
            }
            for(int j=-1;j<=1;j+=2) {
                var p=center+cross*(j*.92f)+normal*.024f;
                a.Beam(p-rise,p+rise,.104f,.045f,town?0xf8ceb0:0x62403b);
            }
        }
    }
}
