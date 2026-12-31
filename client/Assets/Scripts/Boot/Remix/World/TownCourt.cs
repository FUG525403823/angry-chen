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
            Band(a,s,.09f,h-.17f,Finish(Ground.Timber,0x57362a),-.06f);
            Band(a,s,h-.17f,h-.096f,0x915331,.014f);
            int nx=Mathf.Max(1,Mathf.RoundToInt(w*2)),nz=Mathf.Max(1,Mathf.RoundToInt(d*2));
            for(int x=0;x<nx;x++) for(int z=0;z<nz;z++) {
                float r=Mathf.Min(w/nx,d/nz);
                V center=p+At(((x+.5f)/nx*2-1)*w,0,((z+.5f)/nz*2-1)*d);
                a.Tube(center,center+V.up*.5f*h,r*.92f,r+.058f,Finish(Ground.Timber,0x92542e),10);
                a.Tube(center+V.up*.5f*h,center+V.up*(h-.04f),r+.058f,r*.92f,Finish(Ground.Timber,0x9e5a34),10);
                a.Tube(center+V.up*(h-.04f),center+V.up*h,r*.826f,r*.826f,0xc47b48,10);
                for(int i=0;i<3;i++) {
                    float y=h*(.15f+.35f*i),radius=r+(i==1?.071f:.014f);
                    a.Tube(center+V.up*(y-.049f),center+V.up*(y+.049f),radius,radius,Metallic(0x3f3a44),10);
                }
            }
        }
        static void TownTower(Art a,Solid s)
        {
            var p=V.up*s.Bottom;
            float h=s.Top-s.Bottom;
            a.Box(p+V.up*(h-.12f)*.5f,At(1.6f,h-.12f,1.6f),0xe19054,.031f);
            for(int x=-1;x<=1;x+=2) for(int z=-1;z<=1;z+=2)
                a.Box(p+At(x*.692f,(h-.12f)*.5f,z*.692f),At(.248f,h-.12f,.248f),0xffd89f);
            foreach(float y in new[]{1.42f,4.35f,4.71f,7.4f,8.4f}) {
                a.Box(V.up*y,At(1.69f,.15f,1.69f),0x9d4934);
                a.Box(V.up*(y+.114f),At(1.72f,.08f,1.72f),0xffdda6);
            }
            for(int k=0;k<4;k++) {
                V outward=Radius(90*k,1);
                V right=V.Cross(V.up,outward);
                V center=V.up*6.12f+outward*.817f;
                a.Tube(center,center+outward*.05f,.76f,.76f,0x483244,20);
                a.Tube(center+outward*.05f,center+outward*.07f,.661f,.661f,0xffe3a1,20);
                for(int i=0;i<12;i++) {
                    V dir=Quaternion.AngleAxis(i*30,outward)*V.up;
                    a.Beam(center+outward*.076f+dir*.528f,center+outward*.076f+dir*.632f,.043f,.043f,Ink);
                }
                a.Beam(center+outward*.081f,center+outward*.081f-right*.367f+V.up*.233f,.069f,.065f,Brown);
                for(int j=-1;j<=1;j+=2) {
                    V at=outward*.808f+V.up*3.31f+right*j*.25f;
                    a.Box(at,At(.316f,1.166f,.081f),0x392637,0,0,k*90);
                    a.Tube(at+V.up*.583f,at+V.up*.583f+outward*.058f,.159f,.159f,0x392637,8);
                }
            }
            a.Box(V.up*8.54f,At(1.77f,.12f,1.77f),0xc7542c,.022f);
        }
        static void TownFountain(Art a,Solid s)
        {
            Band(a,s,0,s.Top-.15f,0xc5916f);
            a.Box(V.up*(s.Top-.12f),At(2.92f,.06f,2.92f),Lacquer(0x31b5ca));
            for(int i=-1;i<=1;i+=2) {
                a.Box(At(i*1.58f,s.Top-.075f,0),At(.24f,.15f,3.4f),0xffcd92,.014f);
                a.Box(At(0,s.Top-.075f,i*1.58f),At(2.92f,.15f,.24f),0xffcd92,.014f);
                for(int j=-2;j<=2;j++) {
                    a.Box(At(i*1.703f,.553f,.647f*j),At(.049f,.641f,.612f),0xcd976e);
                    a.Box(At(.647f*j,.553f,i*1.703f),At(.612f,.641f,.049f),0xcd976e);
                }
            }
        }
        void TownLife(Court field,string id)
        {
            for(int k=0;k<4;k++) {
                V n=Radius(k*90,1),center=V.up*6.12f+n*.919f;
                var hand=Put(Root,Cached("Belfry hand",a=>{
                    a.Box(V.up*.252f,At(.066f,.543f,.032f),Ink);
                    a.Round(V.zero,.099f,Gold,8);
                }),center,false);
                var rot=Quaternion.LookRotation(n);
                movers.Add(t=>hand.localRotation=rot*Quaternion.Euler(0,0,-6*t));
            }
            Put(Root,Cached(id+"wine and gardens",a=>{
                for(int i=0;i<4;i++) {
                    var n=Radius(90*i,1);
                    var side=V.Cross(n,V.up);
                    V tap=n*.84f+V.up*1.51f;
                    a.Tube(tap,tap+n*.091f,.133f,.097f,Gold,10);
                    for(int k=0;k<6;k++) {
                        V Stream(float t)=>tap+n*(.089f+t*.457f)+V.up*(.08f*t-.47f*t*t);
                        a.Beam(Stream(k/6f),Stream((k+1)/6f),.044f,.046f,Lit(0x88f6ff));
                    }
                    a.Beam(n*1.36f+V.up*1.129f-side*.15f,n*1.36f+V.up*1.129f+side*.15f,.065f,.008f,0xc7fffe);
                }
                for(int j=-1;j<=1;j+=2) {
                    float z=j*(field.Depth+3.53f);
                    V pedestal=At(0,7.21f,z);
                    a.Box(At(0,3.6f,z),At(3.32f,7.23f,3.56f),0xc17c4e);
                    a.Box(pedestal,At(4.36f,.327f,4.27f),0xffd08d);
                    RamStatue(a,pedestal,-j);
                    for(int k=0;k<4;k++) {
                        var p=At(j*(field.Width+3.82f),0,-12+k*8);
                        Cypress(a,p,8+k%2*4);
                    }
                }
                // Clotheslines run outside navigable headroom and the balcony.
                for(int j=-1;j<=1;j+=2) {
                    V Clothes(float u)=>At(-10.3f-8*u,6.42f-.69f*Mathf.Sin(u*Mathf.PI),j*6.8f+u*1.83f);
                    for(int k=0;k<12;k++) {
                        var p=Clothes(k/12f);
                        a.Beam(p,Clothes((k+1)/12f),.021f,.023f,Ink);
                        if(k%2==0 || k==11) continue;
                        int tint=k%3==0?0xf0a73e:k%3==1?0x338aab:Cream;
                        a.Box(p+V.down*.435f,At(.728f,.91f,.031f),Fabric(tint),0,0,12,4*j);
                        a.Box(p+V.down*.157f,At(1.06f,.319f,.046f),Fabric(tint),0,0,12,4*j);
                    }
                }
                for(float pole=-6;pole<6;pole+=3)
                    a.Box(At(5.964f,5.76f,pole+1.5f),At(.085f,.24f,2.97f),Finish(Ground.Timber,0x85432e));
                for(int i=-1;i<=1;i+=2) {
                    Vine(a,At(5.84f,5.93f,i*3.19f),V.forward*i,2.75f);
                    a.Box(At(5.967f,1.135f,i*2.78f),At(.1f,.311f,.93f),0xc44135);
                    a.Box(At(10,3.009f,i*4.33f),At(3.14f,.013f,2.42f),Fabric(0x9e3445));
                    for(int j=-1;j<=1;j+=2)
                        a.Box(At(10+j*1.372f,3.019f,i*4.33f),At(.06f,.006f,2.31f),Gold);
                }
                CourtBadge(a,At(-8.4f,1.87f,-9.635f),1,true,1);
            }));
        }
        static void RamStatue(Art a,V p,int sign)
        {
            int baseColor=0xffda94;
            a.Ball(p+V.up*1.76f,At(1.45f,1.381f,1.43f),baseColor,12,9);
            a.Ball(p+At(0,1.73f,sign),At(.897f,.975f,.731f),0xba7f53,10,7);
            for(int i=-1;i<=1;i+=2) {
                V loc=p+At(i*1.141f,2.226f,sign*.957f);
                for(int j=0;j<14;j++) {
                    V Horn(int k) {
                        float t=k*.42f, r=.973f-k*.058f;
                        return loc+At(i*r*Mathf.Sin(t),r*Mathf.Cos(t),.023f*k*sign);
                    }
                    a.Tube(Horn(j),Horn(j+1),.282f-j*.011f,.271f-j*.011f,0xe4a654,8);
                }
                a.Round(p+At(i*.338f,1.827f,sign*1.641f),.113f,Ink);
                for(int j=-1;j<=1;j+=2)
                    a.Tube(p+At(i*.64f,.174f,j*.52f),p+At(i*.62f,1,j*.46f),.237f,.205f,0xb77743,7);
            }
        }
    }
}
