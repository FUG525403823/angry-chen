using UnityEngine;
using V=UnityEngine.Vector3;
using static Ac.Remix.Art;

namespace Ac.Remix
{
    internal sealed partial class GearMesh
    {
        static Material lens;
        static void GlassPane(Transform frame,int mod,bool held)
        {
            var pane=Put(frame,Cached("Optic glass",art=>{
                var rim=Section(0,28,-23.25f,21.85f,10.64f);
                for(int k=0;k<rim.Length;k++) art.Tri(V.zero,rim[k],rim[(k+1)%rim.Length],V.back,Cream);
            }),P(0,96,mod==2?51:39),false);
            if(!lens) lens=Resources.Load<Material>("RemixLens");
            var renderer=pane.GetComponent<MeshRenderer>();
            renderer.sharedMaterial=lens;
            if(held) renderer.SetPropertyBlock(firstPerson);
        }

        // Separate badges cut into each coat. They stay legible in both the
        // turntable and the side-on inspection even with a different dye.
        void Badge(float x,float y,float z,float radius,int gun)
        {
            for(int side=-1;side<=1;side+=2) {
                V origin=P(side*x,y,z);
                V Out(float depth) => origin+V.right*(side*depth*.001f);
                Tube(Out(-2),Out(1.2f),radius,radius,Deep,12);
                Tube(Out(1.2f),Out(2),radius*.89f,radius*.84f,Brass,12);
                Tube(Out(2),Out(2.45f),radius*.7f,radius*.7f,Quiet,12);
                V ray=Out(2.7f);
                if(gun==0) {
                    V Corner(float u,float v) => ray+P(0,u*radius,side*v*radius);
                    a.Tri(Corner(.65f,.25f),Corner(-.08f,-.44f),Corner(.01f,.16f),V.right*side,Heat);
                    a.Tri(Corner(-.65f,-.25f),Corner(.08f,.44f),Corner(-.01f,-.16f),V.right*side,Heat);
                } else {
                    int count=gun==1?5:4;
                    V Offset(int k) => Quaternion.AngleAxis(k*180f/count,V.right)*V.up*
                                        (radius*(k%2==0?.00062f:.00027f));
                    for(int k=0;k<2*count;k++)
                        a.Tri(ray,ray+Offset(k),ray+Offset(k+1),V.right*side,gun==1?Glass:Heat);
                }
            }
        }
        void Trim(int gun,int mod)
        {
            if(gun==0) {
                Badge(30,-14,-20,9,0);
                for(int i=0;i<4;i++) {
                    Rib(20,-47,89+i*11,3,16,5,Deep,-23);
                    Rib(20.5f,-45,89+i*11,3,8,2,Steel,-23);
                }
                Box(0,-59,107,24,3,55,Rubber,1);
                if(mod==2) for(int i=0;i<4;i++) Rib(23,-159-i*7,-58-i*2,3,4,38,Brass,17);
            } else if(gun==1) {
                Badge(39,-42,153,10,1);
                // Shoulder latch, perforated barrel collar and rear sight hardware.
                Link(P(0,-22,140),P(0,-44,153),61,26,Quiet,4);
                Rib(35,-40,151,8,26,27,Steel,-12);
                for(int side=-1;side<=1;side+=2) {
                    Tube(P(side*42,84,43),P(side*49,84,43),6,6,Brass,12);
                    Tube(P(side*49,84,43),P(side*50,84,43),3,3,Deep,6);
                    for(int i=0;i<3;i++) Box(side*28,61,18+i*8,6,3,3,Pin,1);
                }
                for(int i=0;i<7;i++) Box(0,27,455+i*5,16,6,2,Steel);
                Box(0,35,-146,15,4,35,Steel,1);
                for(int i=0;i<3;i++) Box(0,37,-154+i*8,12,2,4,i==2?Heat:Glass);
                Box(42,14,87,4,26,76,Dark,2);
                Box(44,14,88,3,19,70,Void,1);
                Box(46,14,87,2,11,59,Steel);
                Box(47,15,80,2,7,31,Brass);
            } else {
                Badge(49,8,84,15,2);
                for(int j=0;j<6;j++) {
                    float z=111+j*19;
                    Box(0,35,z,19,4,10,Deep,1);
                    Box(0,37,z,13,2,5,j%2==0?Pin:Edge,1);
                }
                for(int i=0;i<3;i++) {
                    Rib(39,-6,-106+i*11,2,24,5,Brass,-19);
                    Box(0,21,-159+i*9,24,4,6,Dark,2);
                }
                Box(53,4,9,4,29,69,Steel,2);
                Box(56,4,9,3,21,61,Void,1);
                Box(58,4,9,3,11,55,Brass,1);
                Box(59,4,24,2,12,29,Dark,1);
                if(mod==3) {
                    Lathe(-30,352,443,20,20,Dark);
                    Lathe(-30,421,441,21,21,coat);
                }
            }
        }
    }
}
