using UnityEngine;
using static Ac.Remix.Art;
using V=UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class Scenery
    {
        static void Freight(Art a,Solid s)
        {
            float h=s.Top-s.Bottom,w=s.W*2,d=s.D*2;
            V c=At(s.X,s.Bottom+h*.5f,s.Z);
            // The lid terminates at the server's step height. Straps are
            // inset into its own row so there is only one top face per texel.
            var timber=Finish(Ground.Timber,0xc77a3c);
            const float rim=.113f,strap=.044f,lip=.021f;
            Band(a,s,s.Bottom,s.Bottom+rim,0x783e26,.01f,.008f);
            Band(a,s,s.Bottom+rim,s.Top-rim,timber);
            Band(a,s,s.Top-rim,s.Top-lip,0x783e26,.01f);
            float last=-s.W;
            void Lid(float x0,float x1,int color) {
                a.Box(At(s.X+(x0+x1)*.5f,s.Top-lip*.5f,s.Z),At(x1-x0,lip,d+.02f),color);
            }
            for(int i=-1;i<=1;i+=2) {
                float buckle=i*w*.297f;
                Lid(last,buckle-strap,timber);
                Lid(buckle-strap,buckle+strap,Metallic(0x354457));
                last=buckle+strap;
                for(int j=-1;j<=1;j+=2)
                    a.Box(c+At(i*(s.W-.066f),0,j*(s.D-.066f)),At(.157f,h-rim*2,.157f),0xf2ac5e,.013f);
                int n=Mathf.Max(1,Mathf.RoundToInt(w/2.45f));
                for(int j=0;j<n;j++) {
                    var mid=c+At(w*((j+.5f)/n-.5f),0,i*(s.D+.008f));
                    for(int side=-1;side<=1;side+=2)
                        a.Beam(mid+At(.435f*w/n,side*h*.39f,0),mid-At(.435f*w/n,side*h*.39f,0),.04f,.128f,0x975226);
                    V label=mid+V.forward*i*.026f;
                    a.Box(label,At(.64f,.473f,.027f),0x26364b);
                    for(int k=-1;k<=1;k++)
                        a.Ball(label+At(k*.117f,.042f,.016f*i),At(.116f,.132f,.024f),0xfff5d6,7,4);
                    a.Ball(label+At(0,-.055f,.038f*i),At(.113f,.12f,.022f),Ink,7,4);
                }
                for(int j=-1;j<=1;j+=2)
                    a.Box(c+At(buckle,-lip*.5f,j*s.D),At(2*strap,h-lip,.052f),Metallic(0x354457));
                a.Beam(c+At(i*s.W,-h*.4f,-d*.42f),c+At(i*s.W,h*.4f,d*.42f),.056f,.156f,0x925036);
            }
            Lid(last,s.W,timber);
        }
        // The loaded bed, covered cab and high canvas top form one full-height
        // blocker. Windows are opaque, just as the server treats them.
        static void DesertTruck(Art a,Solid s)
        {
            V c=At(s.X,0,s.Z);
            float w=s.W,d=s.D;
            int rust=0xc04c32;
            Band(a,s,0,.80f,rust);
            Band(a,s,.80f,1.51f,0x383f53);
            Band(a,s,1.51f,s.Top,0xe9bf8c,.018f,.024f);
            for(int j=-1;j<=1;j+=2) {
                a.Box(c+At(j*w,1.18f,-.94f),At(.054f,.755f,2.57f),Finish(Ground.Timber,0xb4743b));
                for(int i=-1;i<=1;i+=2) {
                    a.Box(c+At(j*w,1.18f,i*.72f-1),At(.062f,.78f,.103f),Metallic(0x455163));
                    V hub=c+At(j*w,.412f,i*1.526f);
                    a.Tube(hub-V.right*j*.14f,hub+V.right*j*.123f,.416f,.416f,Ink,12);
                    a.Tube(hub+V.right*j*.121f,hub+V.right*j*.134f,.241f,.24f,0x90a1af,10);
                    a.Tube(hub+V.right*j*.134f,hub+V.right*j*.143f,.102f,.1f,Ink,10);
                }
                a.Box(c+At(j*w,1.17f,1.3f),At(.046f,.62f,1.696f),Lacquer(0x356782));
                a.Box(c+At(j*.78f,.62f,d),At(.358f,.212f,.072f),Lit(0xffdf93),.024f);
                a.Box(c+At(j*.96f,1.17f,d),At(.166f,.773f,.06f),rust);
                a.Box(c+At(j*.82f,.73f,-d),At(.21f,.204f,.063f),Lit(Red));
            }
            a.Box(c+At(0,.483f,d),At(1.096f,.337f,.08f),Ink,.026f);
            for(int j=0;j<3;j++) a.Box(c+At(0,.394f+j*.09f,d+.05f),At(.99f,.041f,.034f),Steel);
            a.Box(c+At(0,.21f,d),At(w*2,.133f,.2f),Metallic(0x8a909a));
            a.Box(c+At(0,1.206f,d),At(1.81f,.687f,.04f),Lacquer(0x35556f));
            a.Box(c+At(0,1.18f,-d),At(w*2,.755f,.042f),Finish(Ground.Timber,0xa16136));
        }

        static void Palm(Art a,V p,float height)
        {
            V crown=p+At(.087f,1,.024f)*height;
            for(int i=0;i<15;i++) {
                V q=V.Lerp(p,crown,i/15f);
                float r=height*(.026f-.0006f*i);
                a.Tube(q,V.Lerp(p,crown,(i+1)/15f),r*.87f,r,i%2==0?0x8b5f3a:0x976738,7);
            }
            for(int i=0;i<13;i++) {
                V dir=Radius(i*137.5f,1),side=V.Cross(V.up,dir);
                float y=.33f*(i%3)-.31f;
                V Spine(float t)=>crown+(dir*t+V.up*(y*t+.42f*Mathf.Sin(t*Mathf.PI)))*height*.356f;
                for(int k=0;k<7;k++) {
                    float t=k/7f;
                    V root=Spine(t),tip=Spine(t+1/7f);
                    a.Beam(root,tip,.051f,.047f,0x6f7933);
                    for(int s=-1;s<=1;s+=2) {
                        V leaf=tip+(side*(s*.139f)+dir*.097f-V.up*.109f)*height*.36f*
                            (.29f+.71f*Mathf.Sin((.055f+t)*Mathf.PI));
                        int color=i%3==0?0x698035:i%3==1?0x42744c:0x749339;
                        a.Tri(root,tip,leaf,V.up,color);
                        a.Tri(root,tip,leaf,V.down,color);
                    }
                }
            }
        }

        static void Rooftop(Art a,V p,V away,int seed)
        {
            V across=V.Cross(V.up,away);
            V basePt=p+across*.79f;
            if(seed%2==0) {
                a.Tube(basePt,basePt+V.up*1.56f,.86f,.86f,0x587379,12);
                for(int i=0;i<3;i++)
                    a.Tube(basePt+V.up*(.11f+i*.691f),basePt+V.up*(.2f+i*.691f),.88f,.88f,0x354754,12);
                a.Tube(basePt+V.up*1.56f,basePt+V.up*1.743f,.84f,.37f,0x446172,12);
            } else {
                var head=basePt+V.up*1.07f;
                a.Beam(basePt,head,.107f,.107f,Steel);
                V axis=(V.up-away).normalized;
                a.Tube(head-axis*.33f,head,.168f,.94f,0xc6b09b,12);
                a.Tube(head,head+axis*.067f,.94f,.91f,0xf6e6c8,12);
                a.Beam(head,head+axis*.61f,.061f,.061f,Ink);
                a.Round(head+axis*.61f,.121f,Steel,6);
            }
            p-=across*1.12f;
            a.Beam(p,p+V.up*3.05f,.062f,.062f,Steel);
            for(int i=0;i<4;i++) {
                var stem=p+V.up*(2.21f+i*.261f);
                a.Beam(stem-across*.58f,stem+across*.58f,.046f,.038f,Steel);
            }
        }

        // Recessed shopfront. The scarfs, pitchers and trays all stay
        // shallower than the clearance around a standing player.
        static void Souk(Art a,V wall,float width,int pattern)
        {
            var blue=pattern==0?0x285e6c:pattern==1?0x89402f:0x315269;
            V p=wall+V.back*.041f;
            float half=width*.5f-.39f;
            a.Box(p+V.up*1.46f,At(half*2,2.88f,.077f),Finish(Ground.Timber,0x67412e));
            a.Box(p+At(0,1.68f,-.051f),At(half*2-.2f,1.71f,.05f),0x463331);
            a.Box(p+At(0,2.72f,-.102f),At(half*2,.26f,.172f),Finish(Ground.Timber,blue));
            a.Box(p+At(0,.82f,-.144f),At(half*2,.114f,.27f),Finish(Ground.Timber,0x95603c));
            int n=Mathf.FloorToInt(half*2/.43f);
            for(int i=0;i<n;i++) {
                V at=p+At(((i+.5f)/n*2-1)*half,2.72f,-.197f);
                a.Quad(at-V.right*.146f,at+V.up*.096f,at+V.right*.146f,at-V.up*.096f,
                    V.back,i%2==0?0xf2c46f:0xed944b);
            }
            for(int j=-1;j<=1;j+=2) {
                V post=p+V.right*(j*(half-.099f));
                a.Box(post+At(0,1.31f,-.133f),At(.17f,2.48f,.18f),Finish(Ground.Timber,blue));
                StreetLamp(a,post+At(0,2.38f,-.135f),V.back);
                for(int i=0;i<3;i++) {
                    var roll=post+At(-j*(.34f+.26f*i),1.95f,-.12f);
                    var cloth=Fabric(i==0?0xc96c3b:i==1?0xbd933b:blue);
                    a.Box(roll,At(.239f,1.21f,.083f),cloth);
                    for(int k=0;k<3;k++)
                        a.Box(roll+At(0,-.529f+.063f*k,-.051f),At(.235f,.031f,.032f),0xfac581);
                }
            }
            for(int i=0;i<6;i++) {
                V clay=p+At((i-2.5f)*.312f,.877f,-.191f);
                float h=.247f+(i%3)*.097f;
                int glaze=i%2==0?0xc6773b:0xe5b569;
                a.Tube(clay,clay+V.up*h*.6f,.076f,.131f,glaze,7);
                a.Tube(clay+V.up*h*.6f,clay+V.up*h,.131f,.06f,glaze,7);
                a.Tube(clay+V.up*h,clay+V.up*(h+.048f),.081f,.081f,blue,7);
            }
        }

        static void Canopy(Art a,V p,V normal,float w,float reach,int color)
        {
            V line=V.Cross(normal,V.up);
            var end=p+normal*reach-V.up*.55f;
            int count=Mathf.CeilToInt(w/.37f);
            for(int i=0;i<count;i++) {
                V l=line*(w*(i/(float)count-.5f)),r=l+line*(w/count);
                int cloth=Fabric(i%2==0?color:0xe7ce9f);
                a.Quad(p+l,p+r,end+r,end+l,V.up,cloth);
                a.Quad(p+l,p+r,end+r,end+l,V.down,cloth);
                a.Quad(end+l,end+r,end+r-V.up*.17f,end+l-V.up*.17f,normal,cloth);
            }
            for(int i=-1;i<=1;i+=2) {
                V offset=line*(i*(w*.5f-.075f));
                a.Beam(p+offset-V.up*1.14f,end+offset,.067f,.067f,Brown);
            }
        }

        void DesertLife(Court f,string id)
        {
            Put(Root,Cached(id+"old city",a=>{
                // Anchor fixtures in the same street plan as the collision
                // volumes. Only spanning members grow with the street width.
                float scale=f.Scale;
                V Place(float x,float y,float z)=>XZ(f.World(x,z),y);
                // Rooftop silhouettes remain behind the playable parapets.
                for(int i=-1;i<=1;i+=2) {
                    var p=At(i*(f.Width+7),0,i*13*scale);
                    a.Tube(p,p+V.up*14.6f,2.19f,1.84f,Finish(Ground.Stucco,0xe8c28f),12);
                    a.Tube(p+V.up*12,p+V.up*12.52f,2.04f,2.56f,0xb77a4c,12);
                    a.Tube(p+V.up*14.6f,p+V.up*15.21f,2.11f,2.11f,0xf9e1b5,12);
                    a.Ball(p+V.up*15.17f,At(1.91f,2.09f,1.91f),0x2c7d82,16,8);
                    a.Tube(p+V.up*17,p+V.up*18.62f,.11f,.045f,Gold,7);
                    a.Round(p+V.up*17.63f,.27f,Gold);
                    V dome=At(-i*7*scale,0,i*(f.Depth+8));
                    a.Tube(dome,dome+V.up*9.41f,5.2f,5.2f,0xcc9056,12);
                    a.Ball(dome+V.up*9.22f,At(5,4.16f,5),0x458b94,16,8);
                    Palm(a,dome+V.right*6,12);
                }
                Rooftop(a,Place(-8.4f,6.25f,.4f),V.left,4);
                Rooftop(a,Place(11.1f,7.55f,-5),V.back,3);
                Rooftop(a,Place(21,7.7f,14),V.right,2);
                Rooftop(a,Place(-8,6.7f,-8.8f),V.left,1);
                a.Beam(Place(-8.4f,6.25f,1.5f),Place(-8.4f,7.98f,1.5f),.116f,.116f,Steel);
                a.Beam(Place(11.1f,7.55f,-4.1f),Place(11.1f,8.79f,-4.1f),.116f,.116f,Steel);
                for(int i=0;i<3;i++) {
                    V Wire(float t)=>V.Lerp(Place(-8.4f,7.89f-i*.21f,1.5f),Place(11.1f,8.73f-i*.21f,-4.1f),t)
                        -V.up*(.74f*Mathf.Sin(t*Mathf.PI));
                    for(int j=0;j<12;j++) a.Beam(Wire(j/12f),Wire((j+1)/12f),.031f,.029f,0x433a35);
                }
                Canopy(a,Place(15.2f,4.29f,-5.6f),V.right,4.93f*scale,1.32f,0xb34923);
                int joists=Mathf.RoundToInt(4*scale);
                for(int i=0;i<joists;i++) {
                    float z=-9.1f+14.55f*(i+.5f)/joists;
                    var beam=Place(-15.6f,3.12f,z);
                    a.Box(beam,At(7.4f*scale,.27f,.29f),Finish(Ground.Timber,0x735338));
                    a.Box(beam-V.up*.163f,At(1.44f,.11f,.348f),Ink);
                    a.Box(beam-V.up*.231f,At(1.32f,.04f,.276f),Lit(0xffdf85));
                }
                for(int i=-1;i<=1;i+=2) {
                    a.Box(Place(5.7f+i*.85f,2.56f,-.1f),At(.38f,.159f,1.56f),Lit(0xffd797));
                    a.Box(Place(11.3f+i*1.95f,3.03f,-.1f),At(.38f,.159f,1.56f),Lit(0xffd797));
                }
                // The walls facing both spawns and both sides of mid give
                // directions. Unarrowed signs identify the actual sites.
                float south=f.Small?-17.84f:-17.85f;
                Plaque(a,Place(-2.62f,1.91f,south),V.back,1,-1,1.32f);
                Plaque(a,Place(2.14f,1.91f,south),V.back,0,1,1.32f);
                Plaque(a,Place(-2.4f,1.83f,17.87f),V.forward,1,1,1.32f);
                Plaque(a,Place(2.4f,1.83f,17.87f),V.forward,0,-1,1.32f);
                Plaque(a,Place(0,4.48f,2.7f),V.back,0,1,1.04f);
                Plaque(a,Place(0,4.48f,4),V.forward,1,1,1.04f);
                Plaque(a,Place(-13.67f,4.65f,-10.25f),V.back,1,0,1.15f);
                Plaque(a,Place(18,4.4f,-14.6f),V.back,0,0,.94f);
                Plaque(a,Place(-11.4f,2.13f,6.5f),V.forward,1,0,1.68f);
                Plaque(a,Place(14.03f,1.78f,8.6f),V.back,0,0,1.42f);
            }));
        }
    }
}
