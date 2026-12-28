using UnityEngine;
using V=UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class GearMesh
    {
        void Accelerator()
        {
            // Broad heat fins and a chevron distinguish the rapid-fire receiver.
            Plate(44,4,Dark,(-58,-10),(-47,19),(16,19),(30,-1),(17,-12));
            Plate(48,1,Brass,(-54,-8),(-44,15),(-36,15),(-45,-8));
            for(int j=0;j<4;j++) {
                Rib(50,3,-28+j*12,5,24,7,Steel,23);
                Rib(53,3,-28+j*12,3,12,4,Heat,23);
            }
            for(int j=0;j<3;j++) Lathe(7,387+j*12,393+j*12,26,26,j==1?Brass:coat);
            Box(0,39,-26,70,12,54,Quiet,3);
        }
        void RangeKit()
        {
            // Reinforced fore-end, tapered muzzle shroud and indexed side dial.
            Lathe(7,479,502,34,35,Steel);
            Lathe(7,502,529,35,34,Quiet);
            Lathe(7,525,532,36,36,Brass);
            for(int i=0;i<4;i++) Rib(34,7,489+i*10,4,15,5,Deep,-14);
            for(int side=-1;side<=1;side+=2) {
                Link(P(side*32,-32,194),P(side*32,-32,310),18,16,Steel,4);
                Link(P(side*41,-32,211),P(side*41,-32,300),4,5,Brass,1);
            }
        }
        void RangeDial()
        {
            for(int side=-1;side<=1;side+=2) {
                V Knob(float x) => P(side*x,89,72);
                Tube(Knob(35),Knob(48),15,15,Dark);
                Tube(Knob(48),Knob(52),16,14,Brass);
                Tube(Knob(52),Knob(54),11,11,Void);
                Tube(Knob(54),Knob(55),5,5,Glass,8);
                for(int i=0;i<8;i++) {
                    V pos=Knob(51)+Quaternion.AngleAxis(45*i,V.right)*V.up*.014f;
                    Tube(pos,pos+V.right*side*.002f,1.8f,1.8f,Deep,6);
                }
            }
        }

        void Drum()
        {
            // A scalloped cast rim, visible round windows, inset spokes and
            // locking tabs keep the silhouette readable from both sides.
            Box(0,-82,103,58,73,75,Quiet,7);
            Box(0,-78,104,66,12,72,Steel,4);
            Tube(P(-62,-128,106),P(62,-128,106),63,63,Dark,36);
            V Center(int side,float x)=>P(side*x,-128,106);
            V Point(int side,float depth,float radius,float angle) =>
                Center(side,depth)+Quaternion.AngleAxis(angle,V.right)*V.up*(radius*.001f);
            for(int j=0;j<24;j++) {
                float angle=j*15;
                V a=Point(-1,62,63,angle), b=Point(1,62,63,angle);
                Link(a,b,5,6,Rubber,1);
            }
            for(int s=-1;s<=1;s+=2) {
                void Disk(float from,float to,float r0,float r1,int c,int n=36) =>
                    Tube(Center(s,from),Center(s,to),r0,r1,c,n);
                Disk(58,66,64,67,Rubber);
                Disk(66,70,67,65,Pin);
                Disk(70,73,65,61,coat);
                Disk(73,74,53,50,Deep);
                Disk(74,75,48,46,Steel);
                Disk(75,76,44,44,Quiet);
                Disk(76,77,36,36,Void);
                for(int i=0;i<6;i++) {
                    float angle=i*60+13;
                    V p=Point(s,74,57,angle);
                    V delta=P(s*2,0,0);
                    Tube(p-delta,p,3.4f,3.4f,Deep,10);
                    Tube(p,p+delta,2.3f,2.1f,Edge,6);
                    V outside=V.right*s;
                    a.Quad(Point(s,77.5f,20,angle-5),Point(s,77.5f,44,angle+4),
                        Point(s,77.5f,44,angle+24),Point(s,77.5f,20,angle+24),outside,Steel);
                    a.Quad(Point(s,78,20,angle-5),Point(s,78,44,angle+4),
                        Point(s,78,44,angle+9),Point(s,78,20,angle+1),outside,Pin);
                    Tube(Point(s,76,30,angle+40),Point(s,78,30,angle+40),5,5,Brass,12);
                    Tube(Point(s,78,30,angle+40),Point(s,79,30,angle+40),2,2,Quiet,8);
                    for(int k=0;k<3;k++) {
                        float t=angle+19+k*4;
                        a.Quad(Point(s,73.5f,55,t),Point(s,73.5f,61,t),
                            Point(s,73.5f,61,t+2.3f),Point(s,73.5f,55,t+2.3f),outside,trim);
                    }
                }
                Disk(76,79,23,21,Dark,12);
                Disk(79,80,18,16,Brass,12);
                Disk(80,82,12,10,Deep,6);
                Disk(82,83,6,6,Glass,6);
            }
        }

        void SlideBack(int mod)
        {
            // Recessed striker cover. The two fins flank the sight picture.
            Box(0,32,-99,38,39,7,Steel,3);
            Box(0,32,-103,32,34,5,Dark,2);
            Box(0,33,-106,24,14,2,Deep,1);
            for(int i=-1;i<=1;i++) Box(i*6,33,-107.5f,4,4,1.5f,i<1?Glass:Heat,.5f);
            for(int s=-1;s<=1;s+=2) {
                Lathe(44,-107,-105,2.6f,2.6f,Void,9*s,10);
                Lathe(44,-107.6f,-107,1.55f,1.7f,Edge,9*s,6);
                Link(P(s*6,24,-106),P(0,20,-106),2.1f,2.6f,Brass,.5f);
                Box(24*s,65,-76,9,12,28,Steel,2);
                Box(20*s,78,-68,15,21,26,Quiet,3);
                Box(20*s,84,-69,16,7,27,Steel,2);
                Lathe(81,-83,-80,5.3f,5.3f,Void,20*s);
                Lathe(81,-84,-83,3.5f,3.5f,Glass,20*s);
            }
            // The front blade sits on a dovetail that follows the moving slide.
            Box(0,55,136,25,11,33,Steel,3);
            Box(0,62,137,20,8,26,Dark,2);
            Box(0,73,137,14,21,24,Quiet,3);
            Box(0,83,137,9,7,12,Heat,2);
            if(mod==3) {
                Rib(29,51,-74,14,22,43,Brass);
                for(int i=0;i<4;i++) Rib(36,51,-87+i*9,3,16,4,Deep,19);
                Box(0,57,-94,50,5,9,Brass,2);
            }
        }

        void CheekRest(int mod)
        {
            // Crown inlay on the comb and a stepped sight ramp, visible while aiming.
            Hull(Dark,(-220,20,17,24,3),(-200,25,23,36,5),(-123,24,27,36,4),(-105,18,21,31,3));
            Box(0,36,-163,31,4,72,Rubber,2);
            for(int s=-1;s<=1;s+=2) {
                Link(P(17*s,37,-195),P(17*s,37,-132),2.5f,2,trim);
                Link(P(12*s,39,-182),P(0,39,-191),4,2,Brass);
                Link(P(12*s,39,-168),P(0,39,-177),4,2,Pin);
                Box(s*26,68,-43,15,22,36,Steel,3);
                Box(s*23,72,-61,15,12,4,Deep,1);
                Box(s*23,73,-64,9,4,3,Glass,1);
                Box(s*26,53,-61,8,6,8,Pin,1);
            }
            Box(0,46,-63,42,11,11,Steel,2);
            Box(0,46,-69,22,5,2,Deep,1);
            Box(0,46,-71,11,2,2,Brass);
            if(mod==2) {
                for(int s=-1;s<=1;s+=2) {
                    Lathe(9,433,470,26,27,coat,26*s);
                    for(int i=0;i<3;i++) {
                        float z=440+i*11;
                        Box(52*s,9,z,6,21,5,Deep,1,-15);
                        Box(26*s,35,z,20,6,5,Deep,1);
                    }
                }
            }
        }
    }
}
