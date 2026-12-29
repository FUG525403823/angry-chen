using UnityEngine;
using static Ac.Remix.Art;
using V=UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class SignatureView
    {
        void Dance() {
            float size=cast.Fierce?2.75f:3.25f;
            bool slam=tick>=hit;
            float radius=size*.495f;
            float beatPop=slam?1-(tick-hit)/9f:0;
            for(int x=-2;x<=2;x++) for(int z=-2;z<=2;z++) {
                V p=center+At(x*size,0,z*size);
                bool hot=((x+z+beat)&1)==0;
                int hue=hot?theme:Cool;
                int baseColor=hot?0xbc0962:0x006a83;
                Panel(p,V.right*radius,V.forward*radius,Night,.79f);
                Panel(p,V.right*(radius-.06f),V.forward*(radius-.06f),baseColor,.75f);
                Panel(p,V.right*(radius-.1f),V.forward*(radius-.1f),hue,
                    hot?.16f+charge*.27f:slam?.28f:.4f);
                float h=hot?beatPop*1.38f+.06f+.23f*charge:.1f;
                for(int i=0;i<4;i++) {
                    V a=Ray(i*90), b=Right(a);
                    V edge=p+a*(radius-.06f);
                    Stripe(edge-b*(radius-.02f),edge+b*(radius-.02f),.089f,hue);
                    if(hot) {
                        Wall(edge-b*radius,edge+b*radius,h,hue,.31f+beatPop*.45f);
                        V tip=p+a*(radius-.12f-charge*.52f);
                        Stripe(tip,tip+a*.21f+b*.27f,.085f,White,.89f);
                        Stripe(tip,tip+a*.21f-b*.27f,.085f,White,.89f);
                    } else Stripe(p+a*.61f,p+b*.61f,.095f,Cool);
                }
                if(!hot) continue;
                for(int j=-1;j<=1;j+=2) {
                    V d=At(.38f,0,j*.38f);
                    Stripe(p-d,p+d,.19f,Night);
                    Stripe(p-d,p+d,.10f,White);
                }
                if(slam) {
                    Field(p,1.38f,White,beatPop*.77f,0);
                    Sparks(p,1.26f,2,8,hue,1-beatPop,beatPop);
                }
            }
            // A travelling spectrum behind the last row, never across the sight.
            for(int i=-10;i<=10;i++) {
                V p=center+At(size*i*.25f,0,2.5f*size);
                float h=.4f+Mathf.Abs(Mathf.Sin(i*.51f+time*5))*(.66f+beatPop*1.17f);
                Wall(p-V.right*.24f,p+V.right*.24f,h,i%2==0?theme:Cool,.91f);
            }
        }

        void Fire(V p,float radius,float height,int n,float strength) {
            float cycle=time*2.24f;
            for(int i=0;i<n;i++) {
                float u=Mathf.Repeat(cycle+i*.619f,1);
                V d=Ray(i*360f/n+u*8);
                V foot=p+d*radius;
                V top=foot+Up*(height*(.37f+.63f*Mathf.Sin(u*Mathf.PI)))+Right(d)*.35f;
                Line(foot,top,.31f,0xff4128,strength*(1-u*.85f),0);
                Line(foot,V.Lerp(foot,top,.74f),.165f,0xffda38,strength,0);
                Shine(top+Up*u*.38f,.081f,0xffb323,(1-u)*strength,1.6f);
            }
        }
        void Tide() {
            float r=cast.Span,w=cast.Fierce?.91f:.72f;
            float strength=tick<0?.48f:.96f;
            float wave=.91f+.11f*Mathf.Sin(time*6);
            Ring(center,r+w,w*2,0xff3929,.49f*strength);
            Rim(center,r+w,0xff5014);
            Rim(center,r-w,0xffdb15);
            Halo(center,r,wave*1.17f,0xff6100,.85f*strength,beat==1?-.6f:.6f);
            Dots(center,r+.09f,time*49,19,White,.21f);
            Fire(center,r,wave*1.36f,Mathf.CeilToInt(8.7f*r),strength);
            for(int j=0;j<15;j++) {
                var d=Ray(j*24);
                var dir=beat==0?d:-d;
                var tip=center+d*r+dir*(w+.54f+.46f*Mathf.Repeat(time*1.7f,1));
                for(int k=-1;k<=1;k+=2) {
                    V tail=tip-dir*.49f+Right(dir)*(.36f*k);
                    Stripe(tip,tail,.19f,0x99222a);
                    Stripe(tip,tail,.1f,0xffe16d);
                }
            }
        }
    }
}
