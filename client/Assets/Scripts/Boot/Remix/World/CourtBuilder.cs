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
            float scale=field.Scale;
            if(town) Atmosphere(0x1767bd,0xffe6c7,0xfff1b5,0xb8bcd3,0xffe4b9,1.17f,0,39*scale,109*scale);
            else Atmosphere(0x1477ba,0xffdfac,0xfff5d0,0xb1b9d1,0xffedd5,1.22f,0,43*scale,111*scale);
            key.transform.localRotation=Quaternion.Euler(town?48:54,town?38:-36,0);
            key.shadowStrength=town?.84f:.81f;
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
            int radius=field.Small?1:2;
            float cellX=field.Width*2/(2*radius+1),cellZ=field.Depth*2/(2*radius+1);
            for(int z=-radius;z<=radius;++z) for(int x=-radius;x<=radius;++x) {
                int north=z,east=x;
                bool InBlock(Solid s)=>Mathf.Clamp(Mathf.RoundToInt(s.X/cellX),-radius,radius)==east &&
                    Mathf.Clamp(Mathf.RoundToInt(s.Z/cellZ),-radius,radius)==north;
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
            a.Box(V.down*.21f,At(w*2+2,.42f,d*2+2),
                Finish(town?Ground.Cobbles:Ground.Sand,town?0xb39c81:0xd2aa76));
            // Only one sheet of paving. All paint is a single sided decal,
            // above the base and below character contact shadows.
            for(int side=-1;side<=1;side+=2) {
                var tint=side<0?0xb84a35:0x396c89;
                for(int j=0;j<4;j++) {
                    var spawn=field.Starts[j];
                    var at=At(-side*spawn.X,.013f,-side*spawn.Z);
                    a.Ring(at,.62f,.065f,tint,16,true);
                }
            }
            for(int site=0;site<2;site++) {
                var zone=field.Zones[site];
                var p=At(zone.X,(!town && site==0?3:0)+.012f,zone.Z);
                // The fountain stays a fixed size. Painted letters on the
                // other sites should remain legible across the wider streets.
                float paint=Mathf.Sqrt(field.Scale);
                float r=town && site==1?2.48f:(town?1.64f:1.47f)*paint;
                a.Ring(p,r,.114f*paint,site==0?0xaa4331:0x285b72,36);
                a.Ring(p,r+.217f*paint,.064f*paint,0xf5dca6,26,true);
                if(town && site==1) continue;
                DistrictLetter(a,p,V.right,V.forward,site,.94f*paint,site==0?0xa53725:0x214c6a);
            }
        }

        static void CourtVista(Art a,Court field,bool town)
        {
            var roll=new System.Random(416);
            // Keep even the nearest foothills beyond the farthest corner.
            float edge=Mathf.Sqrt(field.Width*field.Width+field.Depth*field.Depth);
            int hills=Mathf.CeilToInt((edge+36)*.46f);
            for(int i=0;i<hills;i++) {
                float t=360f*i/hills,offset=roll.Next(17);
                V center=Radius(t,edge+36+offset);
                float h=roll.Next(9,23)*Mathf.Sqrt(field.Scale);
                if(town) {
                    a.Ball(center-V.up*4,At(18,h*1.18f,18),i%3==0?0x5d8084:0x52748a,6,5);
                    a.Ball(Radius(t,edge+21+offset*.6f)-V.up*3,At(12,h*.71f,13),i%3==2?0x637751:0x587658,6,5);
                } else {
                    a.Ball(center-V.up*5,At(18,h*.84f,16),i%2==0?0xbc825a:0xdca36d,6,5);
                    if(i%3==0) a.Tube(center-V.up,center+V.up*h,10,6,0xc68e6d,7);
                }
            }
        }

        static void BorderHomes(Art a,Court f,int edge,bool town)
        {
            bool east=edge%2==1;
            int sign=edge<2?-1:1;
            V outDir=(east?V.right:V.forward)*sign;
            V line=east?V.forward:V.right;
            float half=east?f.Depth:f.Width,reach=east?f.Width:f.Depth;
            int count=Mathf.CeilToInt(half*2/7.35f);
            float length=half*2/count;
            var roll=new System.Random(287+edge+f.Id*197);
            for(int i=0;i<count;i++) {
                float pos=-half+(i+.5f)*length;
                float h=(i%4==2?3.04f:5.55f)+roll.Next(0,4)*.82f;
                V p=outDir*(reach+2.19f)+line*pos;
                var home=new Solid(p.x,p.z,east?2.18f:length*.5f,east?length*.5f:2.18f,0,h,0,0,Mat.Plaster);
                CourtHouse(a,home,i+19*edge,town,true);
                if(town) {
                    for(int j=-1;j<=1;j+=2) {
                        var c=p+line*j*length*.25f;
                        Gable(a,new Solid(c.x,c.z,east?2.18f:length*.25f,east?length*.25f:2.18f,h,h+length*.1f,
                            east?0:-j*.4f,east?-j*.4f:0,Mat.Gable));
                    }
                    if(i%2==0) Cypress(a,p+outDir*3,roll.Next(8,15));
                    if(i%3==1) Chimney(a,p+outDir*1.21f+line*1.36f+V.up*h,2.17f);
                } else {
                    if(i%3==1) Palm(a,p+outDir*2.83f,roll.Next(8,14));
                    if(i%3==2) Rooftop(a,p+V.up*h,outDir,i+edge);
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
            int stone=Finish(Ground.Stucco,town?0xd9a472:0xe1b17d);
            switch(s.Art) {
                case Mat.Arch: Archway(a,s,town);return;
                case Mat.Voussoir: return; // The arch owns the entire curved soffit.
                case Mat.Gable: Gable(a,s);return;
                case Mat.Fountain: TownFountain(a,s);return;
                case Mat.Logs: Lumber(a,s);return;
                case Mat.Step:case Mat.Incline: CourtSlope(a,s,town);return;
                case Mat.Van: DesertTruck(a,s);return;
                case Mat.Barrel: TownWine(a,s);return;
                case Mat.Planter: TownGarden(a,s);return;
                case Mat.Gate: CourtDoor(a,s,town);return;
                case Mat.Crate: Freight(a,s);return;
                case Mat.Market:case Mat.Plaster: CourtHouse(a,s,index,town,false);return;
                case Mat.Column:
                    if(town && s.Top>8) {TownTower(a,s);return;}
                    Band(a,s,s.Bottom,s.Bottom+.29f,town?0xb16c5a:0x916040,.018f,.016f);
                    Band(a,s,s.Bottom+.29f,s.Top-.29f,Finish(Ground.Ashlar,town?0xe5c09a:0xd7ab75));
                    Band(a,s,s.Top-.29f,s.Top,town?0xb16c5a:0x916040,0,.016f);
                    return;
                case Mat.Crawl:
                    Band(a,s,s.Bottom,s.Bottom+.26f,Finish(Ground.Timber,0x754830));
                    Band(a,s,s.Bottom+.26f,s.Top,Finish(Ground.Ashlar,town?0xcc9c70:0xc79866));
                    for(int j=-1;j<=1;j+=2) {
                        var normal=s.W>s.D?V.forward:V.right;
                        var tangent=V.Cross(V.up,normal);
                        var low=p-V.up*(h*.5f-.13f)+normal*(j*(Mathf.Min(s.W,s.D)+.02f));
                        for(int k=-1;k<=1;k++)
                            a.Beam(low+tangent*(.4f*k-.052f)+V.up*.095f,
                                low+tangent*(.4f*k+.052f)-V.up*.095f,.036f,.101f,0xf6c066);
                    }
                    return;
                case Mat.Wood:case Mat.Railing:case Mat.Slab:case Mat.Tile:case Mat.Roof:
                    int skin=s.Art==Mat.Tile || s.Art==Mat.Roof?Finish(Ground.Pantile,0x995237):
                        s.Art==Mat.Slab?town?Finish(Ground.Timber,0x83452a):Finish(Ground.Ashlar,0xb38a61):
                        Finish(Ground.Timber,town?0x924031:0x825035);
                    float cap=s.Top-Mathf.Min(.11f,h*.31f);
                    Band(a,s,s.Bottom,cap,skin);
                    int capColor=s.Art==Mat.Roof?0xae5836:s.Art==Mat.Slab || s.Art==Mat.Wood?
                        town?Finish(Ground.Timber,0xaa7046):Finish(Ground.Ashlar,0xccab85):town?0xc48d64:0xeec792;
                    Band(a,s,cap,s.Top,capColor,0,.009f);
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
                    int tint=s.Art==Mat.Stone?Finish(Ground.Ashlar,town?0xbf9573:0xcba176):stone;
                    if(h<=1.2f) {a.Box(p,size,tint,.018f);return;}
                    Band(a,s,s.Bottom,s.Bottom+.24f,0x94634c,.012f);
                    Band(a,s,s.Bottom+.24f,s.Top-.24f,tint);
                    Band(a,s,s.Top-.24f,s.Top,Finish(Ground.Ashlar,town?0xd4b28e:0xe6c394),0,.012f);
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
                // Preserve a human stride on a longer, shallower stair.
                int steps=Mathf.CeilToInt(Mathf.Max((s.Top-s.Bottom)*2/.16f,
                    2*(along?s.D:s.W)/.4f));
                V first=center-rise;
                V run=toward*(2*(along?s.D:s.W)/steps);
                float stepHeight=2*(s.Top-s.Bottom)/steps;
                for(int i=0;i<steps;i++) {
                    V foot=first+run*i;
                    V front=foot+V.up*((i==steps-1?steps:i+.5f)*stepHeight);
                    V back=front+run,lip=front+run*.19f;
                    V low=foot+V.up*(Mathf.Max(i-.5f,0)*stepHeight);
                    a.Quad(low-cross,low+cross,front+cross,front-cross,-toward,0xb07855);
                    a.Quad(front-cross,front+cross,lip+cross,lip-cross,V.up,0xe9b883);
                    a.Quad(lip-cross,lip+cross,back+cross,back-cross,V.up,i%2==0?0xd4a076:0xdba77c);
                    for(int j=-1;j<=1;j+=2) {
                        V edge=cross*j;
                        a.Quad(foot+edge,front+edge,back+edge,foot+run+edge,edge,0xae7250);
                    }
                }
                // The foot of the upper deck can also be viewed from the
                // passage behind it. Close the stair stringer at that end.
                var end=first+run*steps;
                var topEnd=end+V.up*(steps*stepHeight);
                a.Quad(end-cross,topEnd-cross,topEnd+cross,end+cross,toward,Finish(Ground.Ashlar,0xae7956));
                return;
            }
            int top=Finish(town?Ground.Cobbles:Ground.Ashlar,town?0xb69a80:0xc69969);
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
            for(int j=-1;j<=1;j+=2) {
                var p=center+cross*(j*.92f)+normal*.024f;
                a.Beam(p-rise,p+rise,.104f,.045f,town?0xf8ceb0:0x62403b);
            }
        }
    }
}
