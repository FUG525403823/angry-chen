using UnityEngine;
using static Ac.Remix.Art;
using V=UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class Scenery
    {
        static readonly int[] ochre={0xffc57f,0xd79053,0xe1a463,0xffdb9e,0xebaf73};
        static readonly int[] villa={0xffd6a6,0xffac72,0xe69565,0xffd386,0xa5c3aa};
        static void CourtHouse(Art a,Solid s,int index,bool town,bool border)
        {
            int body=(town?villa:ochre)[index%5];
            int dark=town?0x965044:0xa96943;
            int shutter=town?(index%3==0?0x477b69:0x275661):0x176da4;
            float h=s.Top-s.Bottom,w=2*s.W,d=2*s.D;
            V p=At(s.X,s.Bottom,s.Z);
            a.Box(p+V.up*h*.5f,At(w,h,d),body,.014f);
            a.Box(p+V.up*.225f,At(w+.032f,.45f,d+.032f),dark);
            a.Box(p+V.up*(h-.123f),At(w+.052f,.243f,d+.052f),town?0xb55439:0xffdf9e,.019f);
            a.Box(p+V.up*(h-.353f),At(w+.042f,.079f,d+.042f),town?0x884333:0xc88752);
            if(town) {
                // The tile band lies entirely inside the upper edge of cover.
                int rows=Mathf.Clamp(Mathf.RoundToInt(w*4),1,51);
                for(int k=0;k<rows;k++) {
                    float x=w*((k+.5f)/rows-.5f);
                    a.Box(p+At(x,h-.057f,0),At(w/rows*.87f,.113f,d+.069f),k%4==0?0xdd7148:0xcc603e,.013f);
                }
            }
            for(int face=0;face<4;++face) {
                bool side=face%2==1;
                int sign=face<2?1:-1;
                V normal=(side?V.right:V.forward)*sign;
                V across=V.Cross(normal,V.up);
                float span=side?d:w,limit=side?s.W:s.D;
                if(span<1.25f) continue;
                if(border && V.Dot(normal,p)>0) continue;
                V home=p+normal*limit;
                void Trim(V at,float length,float height,float thickness,int tint) =>
                    a.Box(at,side?At(thickness,height,length):At(length,height,thickness),tint);
                int columns=Mathf.Max(1,Mathf.FloorToInt(span/2.64f));
                int levels=Mathf.Max(1,Mathf.FloorToInt((h+.31f)/2.51f));
                for(int i=0;i<columns;i++) for(int j=0;j<levels;j++) {
                    var foot=home+across*(span*((i+.5f)/columns-.5f))+V.up*(j*h/levels);
                    if((i+index+face)%3==0 && j==0 && span>2 && h>2.66f) {
                        Trim(foot+V.up*1.16f+normal*.014f,1.57f,2.31f,.047f,0xffe3ae);
                        Trim(foot+V.up*1.06f+normal*.032f,1.34f,2.12f,.038f,shutter);
                        Trim(foot+V.up*1.06f+normal*.058f,.032f,2.11f,.026f,Ink);
                        for(int n=0;n<2;++n) {
                            Trim(foot+V.up*(.28f+n*1.51f)+normal*.065f,1.34f,.084f,.02f,0x24364a);
                            a.Round(foot+normal*.087f+V.up*1.02f+across*(.14f-n*.28f),.065f,Gold,6);
                        }
                    } else {
                        V c=foot+V.up*Mathf.Min(1.55f,h/levels*.55f);
                        float width=Mathf.Min(1.12f,span*.6f);
                        Trim(c+normal*.014f,width+.12f,1.22f,.036f,town?0xfae2b9:0xb16b40);
                        Trim(c+normal*.031f,width,1.09f,.043f,0x213953);
                        Trim(c+normal*.059f,.045f,1.08f,.019f,shutter);
                        Trim(c+normal*.059f,width,.06f,.02f,shutter);
                        Trim(c-V.up*.64f+normal*.052f,width+.25f,.117f,.104f,town?0xe7bc90:0xefc880);
                        for(int n=-1;n<=1;n+=2) {
                            V basePt=c+across*(width*.44f*n)+normal*.064f;
                            Trim(basePt,.202f,1.12f,.047f,shutter);
                            Trim(basePt+V.up*.42f+normal*.026f,.202f,.044f,.015f,0x132835);
                        }
                        if(town && (i+face+j)%3==1) Vine(a,c+across*width*.53f+V.up*.59f+normal*.109f,across,1.55f);
                    }
                }
                int blocks=Mathf.RoundToInt(span/1.25f);
                for(int j=0;j<blocks;j++) {
                    V stripe=home+V.up*.21f+normal*.019f+across*((j+.5f)*span/blocks-span*.5f);
                    Trim(stripe,span/blocks-.042f,.35f,.024f,town?0xaf755f:0xbd794c);
                }
            }
        }
        static void CourtDoor(Art a,Solid s,bool town)
        {
            V p=At(s.X,s.Bottom,s.Z);
            float h=s.Top-s.Bottom;
            a.Box(p+V.up*h*.5f,At(2*s.W,h,2*s.D),town?0x703833:0x174d7c,.021f);
            int n=Mathf.Max(4,Mathf.RoundToInt(s.W*5));
            for(int i=0;i<n;i++)
                a.Box(p+At(((i+.5f)/n*2-1)*s.W,h*.5f,0),At(s.W*2/n-.023f,h-.05f,2*s.D+.035f),
                    Finish(Ground.Timber,town?(i%2==0?0x90412d:0x9b4b31):(i%2==0?0x176cb0:0x1e7cbf)));
            for(int i=-1;i<=1;i+=2) {
                a.Box(p+V.up*(h*.5f+i*h*.347f),At(s.W*2,.16f,2*s.D+.086f),Metallic(0x29384a));
                for(int j=-1;j<=1;j+=2) {
                    V bolt=p+At(s.W*.16f*i,h*.47f,j*(s.D+.054f));
                    a.Tube(bolt,bolt+V.forward*j*.066f,.087f,.064f,Gold,8);
                }
            }
        }
        static void CourtBadge(Art a,V p,int face,bool town,float r)
        {
            V AtSign(float x,float y,float height=0)=>p+At(-face*x*r,y*r,face*height);
            int tint=face==1?0x285280:0xa2372d;
            a.Box(p,At(4.73f*r,1.66f*r,.04f),0xffce77);
            a.Box(AtSign(0,0,.02f),At(4.57f*r,1.52f*r,.038f),tint);
            V logo=AtSign(-1.36f,.14f,.046f);
            for(int k=0;k<7;k++) {
                var pos=logo+At(Mathf.Sin(k*.9f)*.38f*r,Mathf.Cos(k*.9f)*.32f*r,0);
                a.Ball(pos,At(.23f*r,.21f*r,.044f),Cream,7,4);
            }
            a.Ball(AtSign(-1.36f,-.09f,.083f),At(.357f*r,.38f*r,.053f),Ink,10,6);
            for(int e=-1;e<=1;e+=2) {
                a.Round(AtSign(-1.36f+e*.154f,-.054f,.141f),.066f*r,Gold,6);
                a.Ball(AtSign(-1.36f+e*.48f,.02f,.085f),At(.16f*r,.089f*r,.053f),Brown,7,4);
            }
            void Line(float x,float y,float x2,float y2) =>
                a.Beam(AtSign(x,y,.065f),AtSign(x2,y2,.065f),.078f*r,.071f*r,Cream);
            if(town) {
                for(int j=0;j<3;j++) for(int i=0;i<3-j;i++)
                    a.Ball(AtSign(.65f+(i-1+j*.5f)*.414f,.23f-j*.37f,.076f),
                        At(.2f*r,.203f*r,.057f),0xbba3ff,8,5);
                Line(.65f,.35f,.48f,.63f);
                Line(.55f,.41f,1.1f,.56f);
                return;
            }
            // Painted 问界 lettering made from sign strokes.
            Line(-.51f,.31f,-.51f,-.53f);Line(-.47f,.56f,-.35f,.39f);
            Line(-.21f,.46f,.43f,.46f);Line(.43f,.46f,.43f,-.53f);Line(.43f,-.53f,.25f,-.49f);
            Line(-.26f,.15f,.19f,.15f);Line(-.26f,.15f,-.26f,-.28f);Line(.19f,.15f,.19f,-.28f);
            Line(-.26f,-.26f,.19f,-.26f);
            for(int i=0;i<3;i++) {
                Line(.84f+i*.45f,.56f,.84f+i*.45f,0);Line(.84f,i*.266f,1.74f,i*.266f);
            }
            Line(1.28f,.018f,.71f,-.28f);Line(1.28f,.018f,1.87f,-.28f);
            Line(1.09f,-.11f,1.06f,-.42f);Line(1.06f,-.42f,.86f,-.59f);Line(1.52f,-.14f,1.52f,-.6f);
        }
    }
}
