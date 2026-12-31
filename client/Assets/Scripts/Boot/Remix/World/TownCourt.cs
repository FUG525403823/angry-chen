using UnityEngine;
using static Ac.Remix.Art;
using V=UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class Scenery
    {
        static void Vine(Art a,V p,V side,float h)
        {
            for(int i=0;i<2;++i) {
                V stem=p+side*i*.22f;
                for(int k=0;k<6-i*2;k++) {
                    V to=stem+V.down*h/6+side*(k%2==0?.088f:-.06f);
                    a.Beam(stem,to,.026f,.026f,0x556135);
                    V leaf=to+side*(k%2==0?.06f:-.066f);
                    a.Ball(leaf,At(.128f,.161f,.121f),k%3==0?0x95b73c:0x45843e,5,4);
                    if(k%3==2) a.Round(leaf+V.down*.081f,.104f,0xce3485,5);
                    stem=to;
                }
            }
        }
        static void TownPot(Art a,V foot,float height)
        {
            a.Tube(foot,foot+V.up*height*.45f,.19f*height,.29f*height,0xbc583d,8);
            a.Tube(foot+V.up*height*.39f,foot+V.up*height*.47f,.31f*height,.31f*height,0xe67c48,8);
            for(int i=0;i<6;i++) {
                V leaf=foot+(V.up*(i%2==0?.68f:.79f)+Radius(i*60,.21f))*height;
                a.Ball(leaf,At(.2f,.27f,.19f)*height,i%2==0?0x72a63a:0x306446,6,4);
                a.Round(leaf+V.up*height*.216f,.095f*height,i%2==0?0xf24458:0xffde57,5);
            }
        }
        static void Cypress(Art a,V p,float h)
        {
            a.Tube(p,p+V.up*h*.6f,h*.036f,h*.025f,Brown,6);
            a.Ball(p+V.up*h*.65f,At(.124f,.4f,.124f)*h,0x2e5940,7,6);
            a.Ball(p+V.up*h*.78f,At(.105f,.37f,.105f)*h,0x417552,7,6);
        }
        static void TownGarden(Art a,Solid s)
        {
            float w=s.W,d=s.D;
            V p=At(s.X,0,s.Z);
            a.Box(p+V.up*.37f,At(w*2,.74f,d*2),0xb86348,.022f);
            a.Box(p+V.up*.696f,At(w*2+.034f,.149f,d*2+.034f),0xf6bc84,.024f);
            a.Box(p+V.up*((s.Top+.7f)*.5f),At(2*w,s.Top-.7f,2*d),0x366534,.039f);
            int n=Mathf.CeilToInt(w*3),k=Mathf.CeilToInt(d*3);
            for(int x=0;x<n;x++) for(int z=0;z<k;z++) {
                V bud=p+At(((x+.5f)/n*2-1)*w,s.Top-.121f,((z+.5f)/k*2-1)*d);
                a.Ball(bud,At(w/n,.151f,d/k),(x+z)%2==0?0x94ab37:0x71a43b,6,4);
                if((x+2*z)%4==0) a.Round(bud+V.up*.127f,.09f,(x+z)%2==0?0xff534d:0xffd949,5);
            }
        }
        static void TownWine(Art a,Solid s)
        {
            float w=s.W,d=s.D,h=s.Top;
            V p=At(s.X,0,s.Z);
            // Recess the rack below the cask lids. Each stave, cap and
            // hoop ends at a different radius or height.
            Band(a,s,0,.09f,0x915331,.015f);
            Band(a,s,.09f,h-.17f,Finish(Ground.Timber,0x513427),-.19f);
            Band(a,s,h-.17f,h-.096f,0x854827,.014f);
            int nx=Mathf.Max(1,Mathf.RoundToInt(w*2)),nz=Mathf.Max(1,Mathf.RoundToInt(d*2));
            for(int x=0;x<nx;x++) for(int z=0;z<nz;z++) {
                float r=Mathf.Min(w/nx,d/nz);
                V center=p+At(((x+.5f)/nx*2-1)*w,0,((z+.5f)/nz*2-1)*d);
                a.Tube(center,center+V.up*.5f*h,r*.86f,r*.993f,Finish(Ground.Timber,0x92542e),12);
                a.Tube(center+V.up*.5f*h,center+V.up*(h-.04f),r*.993f,r*.88f,Finish(Ground.Timber,0x9e5a34),12);
                a.Tube(center+V.up*(h-.04f),center+V.up*h,r*.814f,r*.814f,0xc47b48,12);
                for(int i=0;i<3;i++) {
                    float y=h*(.15f+.35f*i),radius=r*(i==1?1.022f:.942f);
                    a.Tube(center+V.up*(y-.049f),center+V.up*(y+.049f),radius,radius,Metallic(0x433937),12);
                }
            }
        }
        static void Lumber(Art a,Solid s)
        {
            float w=s.W,d=s.D,h=s.Top-s.Bottom;
            V p=At(s.X,s.Bottom,s.Z);
            Band(a,s,s.Bottom,s.Top-.16f,Finish(Ground.Timber,0x72462f),-.046f);
            int n=Mathf.Max(2,Mathf.RoundToInt(d*5));
            const float strap=.046f;
            float r=Mathf.Min(d/n,(h-strap)/6);
            for(int side=-1;side<=1;side+=2) {
                var band=p+V.right*(side*w*.71f);
                a.Box(band+V.up*(h-strap*.5f),At(.117f,strap,d*2+.046f),Metallic(0x534338));
                for(int j=-1;j<=1;j+=2)
                    a.Box(band+At(0,(h-strap)*.5f,j*d),At(.117f,h-strap,.046f),Metallic(0x534338));
            }
            for(int j=0;j<n;j++) for(int k=0;k<3;k++) {
                var at=p+At(0,h-strap-(2*k+1)*r,-d+(j+.5f)*2*d/n);
                a.Tube(at-V.right*w,at+V.right*w,r,r,Finish(Ground.Timber,0x7a4729),8);
                for(int side=-1;side<=1;side+=2) {
                    V end=at+V.right*(w*side);
                    a.Tube(end,end+V.right*(side*.023f),r*.83f,r*.83f,0xe4ad6c,8);
                    a.Tube(end+V.right*(side*.023f),end+V.right*(side*.04f),r*.32f,r*.32f,0xab6131,6);
                }
            }
        }

        static void Chimney(Art a,V foot,float height)
        {
            V top=foot+V.up*height;
            a.Box((foot+top)*.5f,At(.59f,height,.59f),Finish(Ground.Ashlar,0xb26543));
            a.Box(top+V.up*.049f,At(.82f,.098f,.82f),0x713d2b);
            a.Tube(top+V.up*.098f,top+V.up*.531f,.245f,.193f,0xed9a54,8);
            a.Tube(top+V.up*.531f,top+V.up*.611f,.235f,.235f,0x843827,8);
        }

        static void TownTower(Art a,Solid s)
        {
            V p=At(s.X,s.Bottom,s.Z);
            float h=s.Top-s.Bottom;
            Band(a,s,s.Bottom,s.Bottom+1.47f,Finish(Ground.Ashlar,0xbf8861));
            Band(a,s,s.Bottom+1.47f,s.Top-.18f,Finish(Ground.Stucco,0xe9a355));
            Band(a,s,s.Top-.18f,s.Top,Finish(Ground.Pantile,0xb55533),.116f,.019f);
            for(int x=-1;x<=1;x+=2) for(int z=-1;z<=1;z+=2)
                a.Box(p+At(x*.736f,(h-.26f)*.5f,z*.736f),At(.189f,h-.26f,.189f),0xf6d6a1);
            foreach(float y in new[]{1.42f,4.35f,4.71f,7.4f,8.24f}) {
                a.Box(p+V.up*y,At(1.69f,.15f,1.69f),0x9d4934);
                a.Box(p+V.up*(y+.114f),At(1.76f,.078f,1.76f),0xffdda6);
            }
            // The clock tower moves with the square but its footprint stays
            // fixed. Mount each plaque on the masonry face, like the clock.
            for(int i=-1;i<=1;i+=2)
                Plaque(a,p+V.up*2.14f+V.forward*(i*s.D),V.forward*i,0,0,.74f);
            for(int k=0;k<4;k++) {
                V outward=Radius(90*k,1);
                V right=V.Cross(V.up,outward);
                V center=p+V.up*6.12f+outward*.817f;
                a.Tube(center,center+outward*.05f,.76f,.76f,0x483244,24);
                a.Tube(center+outward*.05f,center+outward*.07f,.661f,.661f,0xffe3a1,24);
                for(int i=0;i<12;i++) {
                    V dir=Quaternion.AngleAxis(i*30,outward)*V.up;
                    a.Beam(center+outward*.076f+dir*.528f,center+outward*.076f+dir*.632f,.043f,.043f,Ink);
                }
                a.Beam(center+outward*.081f,center+outward*.081f-right*.367f+V.up*.233f,.069f,.065f,Brown);
                for(int j=-1;j<=1;j+=2) {
                    V at=p+outward*.808f+V.up*3.31f+right*j*.25f;
                    a.Box(at,At(.316f,1.166f,.081f),0x392637,0,0,k*90);
                    a.Tube(at+V.up*.583f,at+V.up*.583f+outward*.058f,.159f,.159f,0x392637,8);
                }
            }
        }
        static void TownFountain(Art a,Solid s)
        {
            V p=At(s.X,s.Top,s.Z);
            Band(a,s,0,.184f,Finish(Ground.Ashlar,0xb3704e));
            Band(a,s,.184f,s.Top-.15f,0xbf8a63,-.038f);
            a.Box(p-V.up*.12f,At(2.92f,.06f,2.92f),Lacquer(0x31b5ca));
            for(int i=-1;i<=1;i+=2) {
                a.Box(p+At(i*1.58f,-.075f,0),At(.24f,.15f,3.4f),0xffdcad,.014f);
                a.Box(p+At(0,-.075f,i*1.58f),At(2.92f,.15f,.24f),0xffdcad,.014f);
                for(int j=-2;j<=2;j++) {
                    a.Box(p+At(i*1.661f,-.552f,.647f*j),At(.049f,.641f,.612f),0xe5b68c);
                    a.Box(p+At(.647f*j,-.552f,i*1.661f),At(.612f,.641f,.049f),0xe5b68c);
                }
            }
            // Only jets rise above the cover line. Keep the basin low enough
            // to shoot over and leave the centre free to land on.
            a.Tube(p-V.up*.09f,p-V.up*.015f,.432f,.332f,0xac754a,12);
            for(int i=0;i<6;i++) {
                V n=Radius(i*60,1);
                V Stream(float t)=>p+n*(.17f+t*.867f)+V.up*(1.99f*t*(1-t)-.012f-.067f*t);
                for(int k=0;k<8;k++) a.Beam(Stream(k/8f),Stream((k+1)/8f),.031f,.035f,Lit(0xb4f9ff));
                a.Ring(Stream(1),.173f,.038f,0xa1f5fb,14,true);
            }
        }

        static void Laundry(Art a,V start,V end,int seed)
        {
            var dir=(end-start).normalized;
            float angle=Mathf.Atan2(-dir.z,dir.x)*Mathf.Rad2Deg;
            V Cord(float t)=>V.Lerp(start,end,t)-V.up*(.36f*Mathf.Sin(t*Mathf.PI));
            for(int k=0;k<16;k++) {
                var p=Cord(k/16f);
                a.Beam(p,Cord((k+1)/16f),.026f,.026f,0x342f2a);
                if(k<3 || k>13 || (k-3)%3!=0) continue;
                int j=(seed+k/3)%5;
                int tint=Fabric(j==0?0xc85944:j==1?0xf1af57:j==2?0x468094:Cream);
                float h=j<2?1.06f:.73f;
                a.Box(p-V.up*(h*.5f),At(.574f,h,.032f),tint,0,angle,(k-8)*1.52f);
                if(j>=2) a.Box(p-V.up*.185f,At(.937f,.287f,.047f),tint,0,angle,(k-8)*1.52f);
            }
        }

        static void Belfry(Art a,V p)
        {
            a.Box(p+V.up*6.1f,At(5.31f,12.2f,5.31f),Finish(Ground.Stucco,0xf2c180));
            a.Box(p+V.up*12.31f,At(5.84f,.22f,5.84f),0xe6b073);
            for(int x=-1;x<=1;x+=2) for(int z=-1;z<=1;z+=2) {
                V foot=p+At(2.02f*x,12.42f,2.02f*z);
                a.Box(foot+V.up*2.19f,At(1.23f,4.38f,1.23f),0xe7b78a);
            }
            a.Tube(p+V.up*13.05f,p+V.up*15.43f,1.42f,.64f,Metallic(0x985841),10);
            a.Tube(p+V.up*15.42f,p+V.up*16.84f,.265f,.265f,Ink,8);
            a.Box(p+V.up*16.96f,At(5.97f,.32f,5.97f),0xfad6a1);
            a.Tube(p+V.up*17.12f,p+V.up*22.1f,4.24f,0,Finish(Ground.Pantile,0xa3472e),4);
            a.Round(p+V.up*22.06f,.238f,Gold,7);
        }
        void TownLife(Court field,string id)
        {
            foreach(var s in field.Solids) {
                if(s.Art!=Data.Surface.Column || s.Top<=8) continue;
                for(int k=0;k<4;k++) {
                    V n=Radius(k*90,1),center=At(s.X,6.12f,s.Z)+n*.939f;
                    var hand=Put(Root,Cached("Belfry hand",a=>{
                        a.Box(V.up*.252f,At(.066f,.543f,.032f),Ink);
                        a.Round(V.zero,.097f,Gold,8);
                    }),center,false);
                    var rot=Quaternion.LookRotation(n);
                    movers.Add(t=>hand.localRotation=rot*Quaternion.Euler(0,0,-6*t));
                }
            }
            Put(Root,Cached(id+"terraces",a=>{
                float scale=field.Scale;
                V Place(float x,float y,float z)=>XZ(field.World(x,z),y);
                Belfry(a,At(-14*scale,0,field.Depth+9));
                for(int i=-1;i<=1;i+=2) {
                    for(int k=0;k<Mathf.RoundToInt(6*scale);k++)
                        Cypress(a,At(i*(field.Width+5.61f),0,-16*scale+k*6),9+k%3*2);
                    for(int k=0;k<Mathf.RoundToInt(5*scale);k++)
                        Cypress(a,At(7*scale+k*3.17f,0,i*(field.Depth+5.83f)),9+k%2*2);
                }
                Chimney(a,Place(11.02f,6.51f,4.22f),2.83f);
                Chimney(a,Place(-16.23f,6.54f,16.34f),2.18f);
                Chimney(a,Place(-19.18f,5.42f,-9.33f),2.64f);
                Chimney(a,Place(-2.58f,5.71f,10),2.13f);
                Laundry(a,Place(13.96f,5.57f,-4.21f),Place(17.66f,5.9f,-2.8f),3);
                Laundry(a,Place(13.96f,5.74f,1.6f),Place(18.88f,5.21f,.31f),1);
                Laundry(a,Place(-17.58f,5.01f,-9.34f),Place(-14.13f,5.36f,-11.65f),2);
                Laundry(a,Place(-3.26f,5.7f,-8.53f),Place(2.87f,5.41f,-10.61f),0);
                Canopy(a,Place(-6.26f,3.45f,-11.7f),V.back,4.92f*scale,1.46f,0x9f3f37);
                Canopy(a,Place(4.99f,3.33f,-12.72f),V.back,3.77f*scale,1.15f,0x3d6e52);
                Canopy(a,Place(-5.51f,3.14f,13.71f),V.back,3.59f*scale,1.12f,0x933c34);
                int beams=Mathf.RoundToInt(5*scale);
                for(int i=-1;i<=1;i+=2) {
                    // Stained timber joists demarcate the open balcony.
                    V root=Place(5.83f,6.27f,i*2.36f);
                    V tip=Place(4.14f,5.78f,i*2.36f);
                    a.Beam(root,tip,.149f,.216f,Finish(Ground.Timber,0x744527));
                    a.Beam(V.Lerp(root,tip,.89f),Place(6.03f,5.04f,i*2.36f),.149f,.155f,0x824d32);
                    Vine(a,tip,V.forward*i,1.17f);
                    Vine(a,Place(5.84f,6.08f,i*4.32f),V.forward*i,2.12f);
                    TownPot(a,Place(5.49f,3,i*2.22f),.87f);
                    StreetLamp(a,Place(6,2.24f,i*2.47f),V.left);
                    StreetLamp(a,Place(13.6f,5,i*3.01f),V.left);
                    StreetLamp(a,Place(-8.1f,2.7f,11.83f+i*2.11f),V.left);
                    for(int j=0;j<=1;j++) {
                        var foot=Place(10,3*j,i*4.16f);
                        a.Box(foot+V.up*.008f,At(3.31f*scale,.016f,2.29f*scale),Fabric(j==1?0xa03e32:0x3b6c76));
                        for(int b=-1;b<=1;b+=2)
                            a.Box(foot+At(b*1.46f*scale,.021f,0),At(.061f,.01f,2.19f*scale),0xe7ae71);
                        for(int k=0;k<beams;k++) {
                            var beam=Place(10,(j==0?2.62f:6.05f)-.047f,5*(k+.5f)/beams*i);
                            a.Box(beam,At(7.32f*scale,.108f,.135f),Finish(Ground.Timber,0x5f3c2e));
                        }
                    }
                }
                a.Box(Place(4.14f,5.78f,0),At(.18f,.21f,4.72f*scale),Finish(Ground.Timber,0x813e29));
                Canopy(a,Place(5.845f,6.41f,0),V.left,5.18f*scale,1.91f*scale,0x426858);
                int vines=Mathf.RoundToInt(6*scale);
                for(int k=0;k<=vines;k++) {
                    var p=Place(15.74f+4.752f*k/vines,4.06f,6.68f);
                    Vine(a,p,V.right,k%2==0?1.18f:.67f);
                }
                Plaque(a,Place(-2.68f,1.91f,-17.92f),V.back,1,-1,1.32f);
                Plaque(a,Place(2.59f,1.91f,-17.92f),V.back,0,1,1.32f);
                Plaque(a,Place(-2.1f,1.93f,18.36f),V.forward,1,1,1.32f);
                Plaque(a,Place(3.21f,1.93f,18.36f),V.forward,0,-1,1.32f);
                Plaque(a,Place(-4.92f,1.92f,-1.95f),V.back,0,1,1.12f);
                Plaque(a,Place(-15.22f,1.79f,-4.24f),V.back,1,0,1.03f);
                Plaque(a,Place(-19.05f,1.86f,8.45f),V.back,1,0,1.42f);
            }));
        }
    }
}
