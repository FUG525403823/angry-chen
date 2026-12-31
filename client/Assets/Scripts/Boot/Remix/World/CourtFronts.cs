using UnityEngine;
using static Ac.Remix.Art;
using V=UnityEngine.Vector3;
using Mat=Ac.Remix.Data.Surface;

namespace Ac.Remix
{
    internal sealed partial class Scenery
    {
        static readonly int[] ochre={0xe3bc89,0xc28b59,0xead5ab,0xe0a56e,0xd6b488,0xe8c599};
        static readonly int[] villa={0xf1cb93,0xe09761,0xc5734a,0xe2b16b,0xa9b8a2,0xf2d8b3};

        static void CourtHouse(Art a,Solid s,int index,bool town,bool border)
        {
            int body=(town?villa:ochre)[index%6];
            int baseColor=town?0x97705b:0xb58e61;
            int shutter=town?(index%3==0?0x496852:index%3==1?0x32574d:0x535549):
                (index%3==0?0x226678:index%3==1?0x456b79:0x835237);
            float h=s.Top-s.Bottom,w=2*s.W,d=2*s.D;
            V p=At(s.X,s.Bottom,s.Z);
            float trim=s.Bottom>0?.14f:town?.55f:.62f;
            Band(a,s,s.Bottom,s.Bottom+trim,Finish(Ground.Ashlar,baseColor),.013f);
            Band(a,s,s.Bottom+trim,s.Top-.285f,Finish(Ground.Stucco,body));
            Band(a,s,s.Top-.285f,s.Top-.196f,town?0x824532:0xaf8256,.017f);
            Band(a,s,s.Top-.196f,s.Top,town?Finish(Ground.Pantile,0xa45035):0xe9c793,0,.016f);
            int levels=Mathf.Max(1,Mathf.FloorToInt((h+.18f)/2.71f));
            for(int face=0;face<4;++face) {
                bool side=face%2==1;
                int sign=face<2?1:-1;
                V normal=(side?V.right:V.forward)*sign;
                V across=V.Cross(normal,V.up);
                float span=side?d:w,limit=side?s.W:s.D;
                if(span<1.45f || border && V.Dot(normal,p)>0) continue;
                if(border && Mathf.Abs(V.Dot(p,normal))<Mathf.Abs(V.Dot(p,across))*.63f) continue;
                V home=p+normal*limit;
                void Trim(V at,float length,float height,float thickness,int tint) =>
                    a.Box(at,side?At(thickness,height,length):At(length,height,thickness),tint);
                // Both spawn halls straddle the centre line and are shallow.
                // Street-facing houses can now exceed the old width threshold.
                bool depot=!border && !side && s.Bottom==0 && Mathf.Abs(s.X)<s.W &&
                    s.D<s.W*.25f && sign*s.Z>0;
                bool bazaar=s.Art==Mat.Market && !side && sign<0;
                if(bazaar) {
                    int pattern=home.z>0?1:home.x<0?0:2;
                    // Keep individual shop fronts and their wares at street scale.
                    int shops=Mathf.Max(1,Mathf.RoundToInt(span/6.2f));
                    float width=span/shops;
                    for(int shop=0;shop<shops;shop++) {
                        V door=home+across*((shop+.5f)*width-span*.5f);
                        int style=(pattern+shop)%3;
                        Souk(a,door,width,style);
                        Canopy(a,door+V.up*3.84f,normal,width-.21f,1.48f,
                            style==0?0x297278:style==1?0xb54c35:0x306987);
                    }
                }
                if(depot) {
                    // Keep both exits readable from all four initial positions.
                    Trim(home+V.up*1.87f+normal*.012f,span-.16f,2.03f,.024f,
                        Finish(Ground.Stucco,town?0xc68f60:0xb78658));
                    for(int n=-1;n<=1;n+=2) {
                        var at=home+V.right*(n*span*.237f)+V.up*1.84f+normal*.021f;
                        Plaque(a,at,normal,n==1?0:1,-sign*n,Mathf.Clamp(span/22,1.08f,1.28f));
                        StreetLamp(a,at+V.up*1.38f,normal);
                    }
                }
                // Gutters and corner drainpipes stop at the cornice. Leave
                // inside walls and the short faces beside doors unobstructed.
                if(town && h>4.3f && span>3.8f && (index+face)%3==1) {
                    var pipe=home+across*(span*.5f-.166f)+normal*.102f;
                    a.Tube(pipe+V.up*.29f,pipe+V.up*(h-.24f),.065f,.065f,0x724734,7);
                    for(int k=0;k<4;k++) {
                        var joint=pipe+V.up*Mathf.Lerp(.39f,h-.45f,k/3f);
                        a.Tube(joint,joint+V.up*.077f,.083f,.083f,0x483f35,7);
                    }
                    a.Tube(pipe+V.up*.32f,pipe+V.up*.185f+normal*.107f,.075f,.079f,0x634334,7);
                    Trim(home+V.up*(h-.235f)+normal*.079f,span-.081f,.122f,.102f,0x814633);
                }
                int columns=Mathf.Max(1,Mathf.FloorToInt(span/(town?2.46f:3.03f)));
                float space=span/columns;
                for(int i=0;i<columns;i++) for(int j=0;j<levels;j++) {
                    if((depot || bazaar) && j==0) continue;
                    int key=index*13+i*3+face*7+j*5;
                    var foot=home+across*(span*((i+.5f)/columns-.5f))+V.up*(j*h/levels);
                    if(j==0 && s.Bottom==0 && h>2.68f && space>2 && key%4==1) {
                        // Sealed doors have a recessed panel and a brass handle.
                        Trim(foot+V.up*1.19f+normal*.023f,1.65f,2.38f,.068f,0xe8c99b);
                        Trim(foot+V.up*1.086f+normal*.067f,1.34f,2.172f,.04f,Finish(Ground.Timber,shutter));
                        for(int n=-1;n<=1;n+=2) {
                            var frame=foot+across*(n*.335f)+normal*.102f;
                            Trim(frame+V.up*.566f,.523f,.89f,.045f,Finish(Ground.Timber,shutter));
                            Trim(frame+V.up*1.581f,.523f,.924f,.045f,Finish(Ground.Timber,shutter));
                            a.Round(frame-across*(n*.204f)+normal*.053f+V.up*1.05f,.055f,0xc8964b,6);
                        }
                        if(town && key%3==0)
                            StreetLamp(a,foot+across*.96f+V.up*2.18f,normal);
                        continue;
                    }
                    if(!town && (j==0 && h>4.7f || key%4==0)) {
                        if(key%3==0) {
                            var vent=foot+V.up*1.88f+normal*.038f;
                            Trim(vent,1.32f,.48f,.066f,0x513f38);
                            for(int k=-2;k<=2;k++)
                                Trim(vent+across*(k*.25f)+normal*.052f,.115f,.51f,.054f,0xcc9869);
                        }
                        continue;
                    }
                    if(h/levels<2.45f || space<(town?2.04f:1.88f)) continue;
                    V c=foot+V.up*Mathf.Min(1.72f,h/levels*.56f);
                    float width=town?1.01f:1.17f;
                    bool shut=town && key%4==3;
                    Trim(c+normal*.016f,width+.19f,1.456f,.053f,town?0xf3d5a8:0xaa754c);
                    Trim(c+normal*.053f,width,1.298f,.044f,shut?shutter:0x26363b);
                    Trim(c+normal*.087f,.049f,1.3f,.035f,shut?0x292f2c:shutter);
                    if(!shut) Trim(c+normal*.086f,width,.06f,.025f,shutter);
                    Trim(c-V.up*.737f+normal*.086f,width+.32f,.123f,.197f,town?0xe4c299:0xf2d4ac);
                    if(town) {
                        for(int n=-1;n<=1;n+=2) {
                            var leaf=c+across*(width*(shut?.246f:.76f)*n)+normal*.067f;
                            if(!shut) Trim(leaf,.459f,1.32f,.092f,Finish(Ground.Timber,shutter));
                            for(int k=-1;k<=1;k++)
                                Trim(leaf+V.up*(k*.515f)+normal*.069f,.46f,.066f,.05f,0x273f39);
                        }
                        if(j>0 && key%4==2) {
                            Trim(c-V.up*.618f+normal*.16f,.93f,.194f,.206f,0xa24e32);
                            for(int k=-2;k<=2;k++) {
                                V bud=c+across*(k*.172f)+normal*.198f-V.up*.48f;
                                a.Ball(bud,At(.142f,.13f,.151f),0x47702e,5,3);
                                a.Round(bud+V.up*.118f,.092f,k%2==0?0xd32e42:0xff8469,5);
                            }
                        }
                        if(j>0 && !shut && key%5==0) {
                            var railing=c+normal*.338f;
                            Trim(c-V.up*.796f+normal*.179f,1.41f,.092f,.413f,0xdaac81);
                            Trim(railing-V.up*.196f,1.37f,.068f,.074f,0x363930);
                            for(int bar=-3;bar<=3;bar++)
                                Trim(railing-V.up*.481f+across*(bar*.204f),.044f,.564f,.041f,0x353730);
                        }
                    } else {
                        for(int k=-2;k<=2;k++)
                            Trim(c+across*(k*.208f)+normal*.113f,.039f,1.31f,.044f,0x433a34);
                        Trim(c+V.up*.73f+normal*.084f,width+.37f,.151f,.231f,0xd6a46f);
                    }
                }
            }
        }

        static void CourtDoor(Art a,Solid s,bool town)
        {
            V p=At(s.X,s.Bottom,s.Z);
            float h=s.Top-s.Bottom;
            int count=Mathf.Max(3,Mathf.RoundToInt(s.W*7));
            Band(a,s,s.Bottom,s.Top,0x483427);
            for(int i=0;i<count;i++)
                a.Box(p+At(((i+.5f)/count*2-1)*s.W,h*.5f,0),At(s.W*2/count-.018f,h-.078f,2*s.D+.052f),
                    Finish(Ground.Timber,i%2==0?0x78472b:0x845235));
            for(int j=-1;j<=1;j+=2) {
                var bar=p+V.forward*j*(s.D+.049f);
                for(int k=0;k<3;k++) {
                    var at=bar+V.up*(h*(.119f+k*.378f));
                    a.Box(at,At(s.W*2-.018f,.119f,.069f),0x392e26);
                    for(int n=-1;n<=1;n+=2) a.Round(at+At(n*s.W*.76f,0,j*.041f),.041f,0xb79866,5);
                }
                var latch=bar+At(s.W*(s.X<0?.46f:-.46f),1.21f,j*.053f);
                a.Box(latch,At(.182f,.21f,.055f),0x342e29,.017f);
                for(int k=0;k<10;k++) {
                    V Link(int m)=>latch+At(Mathf.Sin(m*Mathf.PI*.2f)*.1f,
                        Mathf.Cos(m*Mathf.PI*.2f)*.1f-.084f,.063f*j);
                    a.Beam(Link(k),Link(k+1),.032f,.032f,0xc58b45);
                }
            }
        }

        static void StreetLamp(Art a,V root,V normal)
        {
            var tip=root+normal*.29f;
            a.Beam(root,tip,.056f,.052f,0x352e2a);
            a.Tube(tip-V.up*.102f,tip,.207f,.073f,0x343035,6);
            a.Tube(tip-V.up*.435f,tip-V.up*.102f,.093f,.154f,Lit(0xffcf7c),6);
            a.Tube(tip-V.up*.492f,tip-V.up*.435f,.041f,.135f,0x343035,6);
        }
        static void Archway(Art a,Solid s,bool town)
        {
            bool along=s.W>=s.D;
            float radius=along?s.W:s.D;
            float rise=Mathf.Min(Data.ArchRise,s.Bottom-Data.SpringHeight);
            Band(a,s,s.Bottom,s.Top-.14f,Finish(Ground.Ashlar,town?0xb7835b:0xc79867));
            Band(a,s,s.Top-.14f,s.Top,town?0x98452e:0xeacc93);
            V outDir=along?V.forward:V.right;
            V line=along?V.right:V.forward;
            // One continuous intrados over the full opening, including the
            // door leaves. Its clearance is sampled by the collision strips.
            V center=At(s.X,s.Bottom-rise,s.Z);
            V span=outDir*(along?s.D:s.W);
            V Arc(int k) {
                float t=k*Mathf.PI/(Data.ArchSteps*2);
                return center+line*(Mathf.Sin(t)*radius)+V.up*(Mathf.Cos(t)*rise);
            }
            int masonry=Finish(Ground.Ashlar,town?0xc99770:0xd1a675);
            for(int i=-Data.ArchSteps;i<Data.ArchSteps;i++) {
                V l=Arc(i),r=Arc(i+1);
                a.Quad(l-span,l+span,r+span,r-span,V.down,masonry);
                V tl=l,tr=r;tl.y=tr.y=s.Bottom;
                for(int side=-1;side<=1;side+=2) {
                    V edge=span*side;
                    if(i==0) a.Tri(l+edge,r+edge,tr+edge,edge,masonry);
                    else if(i==-1) a.Tri(l+edge,r+edge,tl+edge,edge,masonry);
                    else a.Quad(l+edge,r+edge,tr+edge,tl+edge,edge,masonry);
                }
            }
            for(int face=-1;face<=1;face+=2) {
                V n=face*outDir;
                V middle=center+span*face+n*.038f;
                V Edge(float t,float offset) =>middle+line*(Mathf.Sin(t)*(radius+offset))+
                    V.up*(Mathf.Cos(t)*(rise+offset));
                // The keystone and voussoirs sit just ahead of the masonry.
                int stones=2*Mathf.Max(7,Mathf.CeilToInt(radius*2.6f))+1;
                for(int i=0;i<stones;i++) {
                    float a0=(i/(float)stones-.5f)*Mathf.PI+.004f;
                    float a1=((i+1)/(float)stones-.5f)*Mathf.PI-.004f;
                    bool key=i==stones/2;
                    float rim=key?.476f:.354f;
                    a.Quad(Edge(a0,0),Edge(a1,0),Edge(a1,rim),Edge(a0,rim),n,
                        key?0xffdeaa:i%2==0?0xe6bf92:0xce9f73);
                }
                for(int j=-1;j<=1;j+=2) {
                    V foot=middle+line*(j*(radius+.173f));
                    float h=s.Bottom-rise;
                    if(h>0) a.Box(foot-V.up*.5f*h,along?At(.352f,h,.107f):At(.107f,h,.352f),
                        Finish(Ground.Ashlar,0xdeb791));
                }
            }
        }

        static void Gable(Art a,Solid s)
        {
            bool along=s.Gx!=0;
            var run=along?V.right*Mathf.Sign(s.Gx)*s.W:V.forward*Mathf.Sign(s.Gz)*s.D;
            var side=along?V.forward*s.D:V.right*s.W;
            var basePt=At(s.X,s.Bottom,s.Z);
            var eave=basePt-run;
            var ridge=basePt+run+V.up*(2*(s.Top-s.Bottom));
            a.Quad(eave-side,eave+side,ridge+side,ridge-side,At(-s.Gx,1,-s.Gz),
                Finish(Ground.Pantile,0xb75332));
            for(int j=-1;j<=1;j+=2) {
                var edge=side*j;
                a.Tri(eave+edge,ridge+edge,basePt+run+edge,edge,Finish(Ground.Stucco,0xe7bd8d));
            }
        }

        // Painted route lettering and ceramic direction plaques. The same
        // letter marks the courtyard on the ground and on the approach signs.
        static void DistrictLetter(Art a,V p,V right,V up,int id,float size,int tint)
        {
            var normal=V.Cross(up,right);
            V P(float x,float y)=>p+(right*x+up*y)*size;
            void Stroke(float x,float y,float u,float v,float width=.184f) {
                var from=P(x,y);var to=P(u,v);
                var across=V.Cross(normal,(to-from).normalized)*(size*width*.5f);
                a.Quad(from-across,from+across,to+across,to-across,normal,tint);
            }
            if(id==0) {
                Stroke(-.51f,-.704f,-.032f,.69f,.231f);
                Stroke(.51f,-.704f,.032f,.69f,.231f);
                Stroke(-.302f,-.19f,.302f,-.19f);
            } else {
                Stroke(-.38f,-.76f,-.38f,.76f,.229f);
                for(int i=0;i<2;i++) {
                    float c=(i==0?.328f:-.328f),x=i==0?.065f:.121f;
                    if(i==0) Stroke(-.38f,.655f,x,.655f,.211f);
                    Stroke(-.38f,c-.328f,i==0?.128f:x,c-.328f,.211f);
                    for(int j=0;j<9;j++) {
                        float t=j*Mathf.PI/9,u=(j+1)*Mathf.PI/9;
                        float r=.327f;
                        a.Quad(P(x+Mathf.Sin(t)*(r-.107f),c+Mathf.Cos(t)*(r-.107f)),
                            P(x+Mathf.Sin(u)*(r-.107f),c+Mathf.Cos(u)*(r-.107f)),
                            P(x+Mathf.Sin(u)*(r+.107f),c+Mathf.Cos(u)*(r+.107f)),
                            P(x+Mathf.Sin(t)*(r+.107f),c+Mathf.Cos(t)*(r+.107f)),normal,tint);
                    }
                }
            }
        }
        static void Plaque(Art a,V at,V normal,int site,int arrow=0,float scale=1)
        {
            var right=V.Cross(normal,V.up);
            V p=at+normal*.074f;
            float half=arrow!=0?1.14f:.66f;
            var w=right*(half*scale);
            var h=V.up*(.68f*scale);
            var edge=p-normal*.026f;
            a.Box(edge,At(Mathf.Abs(w.x*2)+.092f,1.456f*scale,Mathf.Abs(w.z*2)+.092f),0xf1d5a2,.022f);
            p+=normal*.043f;
            a.Quad(p-w-h,p-w+h,p+w+h,p+w-h,normal,site==0?0xaa3824:0x185572);
            p+=normal*.014f;
            DistrictLetter(a,p-right*(arrow*.485f*scale),right,V.up,site,.668f*scale,Cream);
            if(arrow==0) return;
            var tip=p+right*(arrow*.94f*scale);
            var tail=p+right*(arrow*.065f*scale);
            var d=V.up*.079f*scale;
            var corner=tip-right*(arrow*.356f*scale);
            a.Quad(tail-d,tail+d,corner+d,corner-d,normal,Cream);
            a.Tri(corner-d*4,corner+d*4,tip,normal,Cream);
        }
    }
}
