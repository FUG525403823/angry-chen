using UnityEngine;
using V=UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class GearMesh
    {
        // These are part of the machined frame or the part that actually moves.
        // No additional transforms or renderers are required for a readout.
        static int Charge(int n,int count) => 0x5000000 | ((n*255/count)<<16);

        void Instrument(int id,Part part,int mod)
        {
            if(part==Part.Slide && id==0) { PistolSerrations(mod);return; }
            if(part==Part.Accessory && id==3) { BeltCover();return; }
            if(part==Part.Mechanic && id==4) { BarrelBridge();return; }
            if(part==Part.Mechanic && id==3) { Links();return; }
            if(part==Part.Mechanic && id==8) { WireStock();return; }
            if(part==Part.Feed) { Cartridge(id,mod);return; }
            if(part!=Part.Frame) return;

            if(id==0) {
                PinAt(29,-6,32,3.1f);
                Rib(28,-14,36,4,8,17,Dark,28);
                for(int j=0;j<3;j++) Rib(30,-14,31+j*5,2,6,2,Pin,28);
                return;
            }
            if(id==1) {
                // Index marks are on the raised comb, below the sight window.
                Box(0,38.9f,-187,29,2.7f,39,Rubber,1);
                for(int i=-2;i<=2;i++) Box(i*4.6f,40.8f,-192,2.9f,1.6f,13,Charge(i+2,5),.52f);
                for(int s=-1;s<=1;s+=2) {
                    Box(s*24,36.5f,-173,5,3,65,Quiet,1);
                    for(int j=0;j<6;j++) Box(s*24,38.4f,-198+10*j,4,1,3,j==5?Brass:Steel);
                    Link(P(33*s,17,-122),P(42*s,7,-76),6,8,Dark,2);
                    Link(P(34*s,18,-118),P(43*s,9,-79),4,3,Pin,1);
                }
                PinAt(36,8,-132,4);
                Rib(43,24,155,4,18,20,Steel,10);
                PinAt(44,24,155,6);
            } else if(id==2) {
                PinAt(37,3,-125,4.7f);
                for(int s=-1;s<=1;s+=2) {
                    // Lower receiver and grooves underneath the two sight ears.
                    Box(s*26,53,12,11,3,90,Quiet,1);
                    for(int j=0;j<6;j++) {
                        Box(s*26,55,44-j*14,8,2.2f,7,Charge(j,6),.7f);
                        Box(s*26,61,-51+j*5,10,3,2,Deep,.65f);
                    }
                    Lathe(9,333,342,26,25,Dark,26*s);
                    for(int j=0;j<4;j++)
                        Box(26*s,32,350+11*j,14,4,6,j==0?Brass:Dark,1);
                }
            } else if(id==3 || id==7) {
                float back=id==3?-231:-291;
                Box(0,43,back+81,49,4,110,Rubber,2);
                for(int i=0;i<9;i++) Box(0,45.7f,back+34+11*i,41,2.3f,5,i==8?Steel:Quiet,1);
                PinAt(33,-17,back+3,7);
                Rib(32,3,back+64,6,20,54,Steel,-6);
                Rib(36,3,back+64,3,11,41,Deep,-6);
                for(int j=-1;j<=1;j++) Rib(38,3,back+64+j*11,2,7,4,Brass,25);
                if(id==7) Ocular();
                else {
                    for(int j=0;j<10;j++) {
                        // Recessed ventilation taper along the heavy shroud.
                        Box(0,38.7f,190+22*j,61,3,13,Deep,1);
                        Box(0,40.5f,190+22*j,40,1.4f,6,Steel);
                    }
                    PinAt(46,6,408,7);
                }
            } else if(id==4) {
                PinAt(43,9,81,8);
                // Hinged breech with a knurled lever and a low double notch.
                for(int s=-1;s<=1;s+=2) {
                    Box(s*21,50,-49,12,20,29,Quiet,3);
                    Box(s*21,56,-65,12,9,6,Steel,2);
                    Lathe(56,-69,-67,2.7f,3,Glass,21*s,12);
                }
                Box(0,44,-71,32,11,23,Steel,2);
                Box(0,45,-84,27,9,6,Deep,2);
                for(int i=-1;i<=1;i++) Box(i*7,45,-87.5f,5,4,2,Charge(i+1,3),.7f);
                Link(P(-14,36,-62),P(-29,24,-109),16,10,Brass,2);
                for(int j=0;j<5;j++) Box(-29,29,-109+4*j,15,3,2,Dark,1,0,16);
            } else if(id==8) {
                Rib(37,4,-50,5,30,49,Quiet,10);
                Rib(40,5,-49,3,19,39,Void,10);
                for(int i=0;i<4;i++) Rib(42,5,-61+i*8,2,13,4,Charge(i,4),10);
                Box(0,23,-116,42,5,31,Steel,2);
                for(int j=0;j<4;j++) Box(0,26,-128+j*8,32,3,4,Quiet,1);
                PinAt(37,8,128,6.6f);
            }
        }

        void PistolSerrations(int mod)
        {
            for(int s=-1;s<=1;s+=2) {
                var x=17*s;
                Box(x,60,-24,5,3,27,Dark,.9f);
                for(int j=0;j<4;j++) Box(x,62,-33+6*j,4,1.2f,2,Pin);
                Lathe(22,-98,-95,3,3,Void,s*23,12);
                // Peened sight fasteners. Keep the alignment dots unobstructed.
                Box(s*20,87.6f,-67,7,1.6f,15,Deep,.56f);
                Box(s*20,88.7f,-69,2,.9f,8,Pin);
                if(mod!=3) Box(s*27,49,-46,4,5,44,Steel,1,0,0,s*28);
            }
            Box(0,61,98,32,4,36,Dark,2);
            Box(0,63,98,26,2,31,Void,.95f);
            Box(0,64,99,21,2,25,Steel,.9f);
            for(int k=0;k<3;k++) Box(0,65.2f,92+k*6,17,1,2,Brass);
        }
        void Ocular() {
            // Calibration scales are radially placed around the glass, moving
            // with the optic body, independently of the rotating zoom collar.
            for(int i=0;i<32;i++) {
                float angle=i*11.25f;
                V outward=Quaternion.AngleAxis(angle,V.forward)*V.up;
                a.Box(P(0,106,-130.8f)+outward*.038f,P(i%4==0?2.4f:1.6f,i%4==0?5:3,2),
                    i%8==0?Brass:Pin,0,0,0,angle);
            }
            for(int i=0;i<8;i++) {
                float angle=148.5f+i*9;
                V outward=Quaternion.AngleAxis(angle,V.forward)*V.up;
                a.Box(P(0,106,-132.3f)+outward*.032f,P(3.4f,3.9f,1.8f),Charge(7-i,8),.0004f,0,0,angle);
            }
            Tube(P(-27,106,60),P(-37,106,60),16,15,Steel);
            Tube(P(-37,106,60),P(-42,106,60),15,14,Deep);
            Tube(P(-42,106,60),P(-43,106,60),9,9,Brass);
            for(int i=0;i<12;i++) {
                var d=Quaternion.AngleAxis(i*30,V.right)*V.up*.015f;
                Tube(P(-35,106,60)+d,P(-41,106,60)+d,1.7f,1.6f,i==0?Glass:Dark,7);
            }
        }
        void BeltCover() {
            for(int s=-1;s<=1;s+=2) {
                Box(s*30,63,63,14,6,81,Dark,2);
                for(int j=0;j<6;j++) Box(s*30,67,34+j*11,9,3,5,Pin,.7f);
                Lathe(55,-73,-67,5,5,Steel,s*32,10);
                Lathe(55,-74,-72,2.7f,3,Deep,s*32,6);
            }
            Box(0,52,-81,39,10,4,Deep,1);
            for(int i=0;i<7;i++) Box(i*5-15,52,-83.5f,3,5,2,Charge(i,7),.6f);
        }
        void Links() {
            for(int i=0;i<9;i++) {
                float x=-50-i*7,y=2-i*i*1.7f;
                Lathe(y,55,58,8.5f,8.5f,Pin,x,12);
                Lathe(y,54,55,6.8f,6.8f,Brass,x,12);
                Lathe(y,53,54,3.5f,3.5f,Quiet,x,9);
                if(i>0) Link(P(x,y,81),P(x+7,2-(i-1)*(i-1)*1.7f,81),14,17,Steel,3);
            }
        }
        void BarrelBridge() {
            Box(0,32,227,12,8,175,Quiet,2);
            for(int j=0;j<11;j++) Box(0,36,153+j*15,10,3,5,j==10?Brass:Pin,1);
            for(int s=-1;s<=1;s+=2) {
                Lathe(9,144,152,26,26,Brass,26*s);
                Lathe(9,154,158,26,26,Pin,26*s);
                for(int i=0;i<4;i++) Box(s*26,34,327+i*7,13,3,4,Steel,1);
            }
        }
        void WireStock() {
            Box(0,23,-161,45,13,33,Quiet,3);
            for(int i=0;i<5;i++) Box(0,30,-174+i*6,32,3,3,i==4?Brass:Pin,1);
            Rib(33,18,-171,6,21,17,Dark);
            PinAt(36,15,-171,5);
        }
        void Cartridge(int id,int mod)
        {
            if(id==0) {
                Lathe(-65,-51,-49,7.4f,7.4f,Edge);
                Lathe(-65,-52,-51,3.2f,3,Deep);
            } else if(id==2 || id==4) {
                Lathe(-47,75,77,9,9,Brass);
                Lathe(-47,74,75,5,5,Steel);
                Lathe(-47,73,74,2.6f,2.6f,Deep);
                for(int j=0;j<3;j++) Lathe(-47,131+j*4,133+j*4,12.4f,12.4f,Quiet);
            } else if(id!=3 && mod!=3) {
                // Feed lips travel with the magazine even on a full inspection.
                Rib(14,-48,97,7,13,38,Steel);
                Rib(17,-52,97,5,9,40,Dark);
                Lathe(-46,73,75,6,6,Brass);
                Lathe(-46,72,73,3,3,Deep);
                for(int i=0;i<5;i++) {
                    float y=-93-13*i,z=114+3*i;
                    Rib(29,y,z,3.5f,7,10,Void,-13);
                    Rib(31,y,z,1.8f,3,7,Charge(i,5),-13);
                }
            }
        }
    }
}
