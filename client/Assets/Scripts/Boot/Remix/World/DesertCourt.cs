using UnityEngine;
using static Ac.Remix.Art;
using V=UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class Scenery
    {
        static void DesertCactus(Art a,V at,float h)
        {
            V P(float x,float y)=>at+At(x*h,y*h,0);
            a.Tube(at,P(0,.9f),h*.089f,h*.082f,0x358659,7);
            a.Round(P(0,.9f),h*.082f,0x54a061,7);
            for(int i=-1;i<=1;i+=2) {
                float y=i==1?.33f:.53f;
                a.Tube(P(0,y),P(i*.221f,y+.056f),h*.064f,h*.06f,0x3f9c64,7);
                a.Tube(P(i*.221f,y+.045f),P(i*.232f,y+.305f),h*.063f,h*.052f,0x54a854,7);
                a.Round(P(i*.232f,y+.305f),h*.055f,0x93b851,7);
            }
            a.Round(P(.032f,1),h*.054f,0xff4a40,7);
        }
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

        void DesertLife(Court f,string id)
        {
            Put(Root,Cached(id+"station",a=>{
                for(int j=-1;j<=1;j+=2) {
                    // Recessed lighting marks the two entrances below the overpass.
                    for(int i=-1;i<=1;i+=2) {
                        var lamp=At(j*2.07f,2.606f,i*2.08f);
                        a.Box(lamp,At(1.57f,.072f,.304f),Ink);
                        a.Box(lamp-V.up*.037f,At(1.45f,.057f,.206f),Lit(0xffd99a));
                    }
                    var aim=At(j*4.72f,1.32f,3.23f*j);
                    for(int i=-1;i<=1;i+=2)
                        a.Beam(aim,aim+At(.62f*j,i*.48f,0),.06f,.151f,0xffdf74);
                    a.Box(At(0,2.82f,j*3.204f),At(11.98f,.169f,.024f),0x284964);
                    for(int i=-14;i<=14;i++)
                        a.Box(At(i*.394f,2.82f,j*3.218f),At(.204f,.154f,.024f),0xffc638,0,0,0,21);
                    float z=(f.Depth+4.52f)*j;
                    a.Box(At(0,9,z),At(9.3f,3.4f,.28f),0x87543a);
                    for(int i=-1;i<=1;i+=2) {
                        a.Box(At(3.3f*i,4.5f,z),At(.337f,9,.282f),Metallic(Steel));
                        a.Beam(At(3.3f*i,5.6f,z),At(-3.3f*i,7.72f,z),.14f,.11f,Ink);
                    }
                    CourtBadge(a,At(0,9,z-j*.16f),-j,false,1.97f);
                }
            }));
            for(int i=0;i<4;i++) {
                V loc=At((i%2==0?1:-1)*(f.Width+9),0,(i<2?1:-1)*(f.Depth+3));
                var mast=Put(Root,Cached("Courts • sand mill",a=>{
                    a.Tube(V.zero,V.up*12,.59f,.251f,Cream,10);
                    for(int j=0;j<4;j++) a.Tube(V.up*(9+j*.68f),V.up*(9.3f+j*.68f),.36f,.34f,0xce4d34,10);
                    a.Box(V.up*12,At(1.05f,1.05f,1.41f),0xe78743,.17f);
                }),loc);
                mast.localRotation=Quaternion.LookRotation(-loc.normalized);
                var sails=Put(mast,Cached("Courts • painted sails",a=>{
                    for(int j=0;j<6;j++) {
                        var rot=Quaternion.Euler(0,0,60*j);
                        a.Beam(V.zero,rot*(V.up*5.33f),.179f,.174f,Steel);
                        a.Box(rot*At(.33f,3.32f,0),At(.722f,3.76f,.084f),Cream,.009f,0,0,j*60);
                        a.Box(rot*At(.33f,4.63f,.044f),At(.722f,.41f,.057f),Red,.008f,0,0,j*60);
                    }
                    a.Round(V.zero,.621f,Gold,10);
                }),At(0,12,.91f));
                float rate=8.8f+i*1.7f;
                movers.Add(t=>sails.localRotation=Quaternion.Euler(0,0,t*rate));
            }
        }
    }
}
