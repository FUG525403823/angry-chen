using UnityEngine;
using V = UnityEngine.Vector3;
using static Ac.Remix.Art;

namespace Ac.Remix
{
    internal sealed partial class GearMesh
    {
        void Mechanism(int gun,int mod) {
            if(gun==0) {
                Hull(Quiet,(-91,20,4,43,6),(-80,29,3,57,9),(118,29,3,57,9),(164,23,7,51,9));
                Hull(trim,(-76,25,12,58,8),(-66,31,8,61,10),(110,31,8,61,9),(145,27,9,52,9));
                Hull(coat,(-99,23,11,47,7),(-86,32,5,61,10),(-31,32,5,61,10),(-12,26,12,58,6));
                Plate(31,2,coat,(-19,10),(-8,37),(42,37),(52,10));
                for(int i=0;i<6;i++) Rib(32,33,-76+8*i,3,38,4,Dark,19);
                for(int i=0;i<4;i++) Rib(31,27,61+14*i,4,22,8,Void,-21);
                PinAt(33,21,3);
                Box(0,60,9,29,5,195,Steel,2);
                Box(0,64,32,26,4,72,Deep,1);
                Box(0,68,35,22,3,43,Quiet,1);
                for(int i=0;i<3;i++) Box(0,70,24+i*10,14,1,3,i==1?Glass:Steel);
                Box(0,65,-65,53,11,32,Dark,3);
                SlideBack(mod);
            } else if(gun==1) {
                Box(0,35,-81,73,13,18,Steel,3);
                Rib(38,32,-80,22,26,21,Dark);
                Rib(40,33,-91,9,8,3,Glass);
                Box(0,32,-93,35,13,5,Deep,1);
                Box(0,32,-96,21,3,2,Heat);
                Box(-47,9,-5,17,10,23,Brass,3);
                Box(-59,9,-5,10,18,25,Dark,3);
                for(int i=0;i<3;i++) Box(-64,9,-11+i*6,3,12,3,Pin);
            } else {
                Hull(coat,(151,38,-55,-9,11),(171,51,-66,4,12),(299,51,-66,4,13),(318,37,-48,-2,10));
                for(int j=0;j<9;++j) Box(0,-35,179+14*j,106,67,10,Rubber,4);
                Rib(52,-18,234,6,14,98,Dark);
                if(mod==3) {
                    Rib(55,-18,234,3,6,80,Deep);
                    for(int j=0;j<5;j++) Rib(56,-18,198+j*18,4,12,8,Brass,-18);
                    Rib(54,-33,295,6,50,12,trim);
                } else Rib(55,-18,234,3,6,80,trim);
                Rib(54,-28,173,5,53,13,Brass);
            }
        }
        void Feed(int gun,int mod) {
            if(gun==1) {
                if(mod==3) {
                    Drum();
                } else {
                    Box(0,-115,116,51,133,65,Dark,6,-13);
                    Rib(25,-119,117,4,96,45,Steel,-13);
                    for(int i=0;i<3;i++) Rib(27,-118,103+i*15,3,80,6,Rubber,-13);
                    Box(0,-161,127,55,17,69,coat,4,-13);
                    Box(0,-181,132,59,23,75,Rubber,5,-13);
                    Box(0,-72,107,53,7,67,Brass,2,-13);
                }
                // Top cartridge is exposed when the magazine clears the receiver.
                Lathe(-46,76,116,9,9,Brass);
                Lathe(-46,116,132,9,3,Pin);
                Lathe(-46,74,78,10,10,Edge);
            } else if(gun==0) {
                Box(0,-109,-46,34,86,36,Dark,5,17);
                Rib(17,-96,-42,3,48,25,Steel,17);
                for(int i=0;i<4;i++) Rib(19,-77-i*11,-37-i*3,2,4,14,Brass,17);
                Lathe(-65,-50,-31,7,7,Brass);
                Lathe(-65,-31,-23,7,3,Pin);
                if(mod==2) {
                    Box(0,-161,-61,42,63,49,Steel,4,17);
                    Rib(21,-166,-62,3,36,42,Dark,17);
                    for(int i=0;i<4;i++) Rib(23,-155-i*7,-59-i*2,3,4,35,Brass,17);
                }
                Box(0,mod==2?-189:-148,mod==2?-70:-58,53,15,63,coat,4,17);
                Box(0,mod==2?-197:-155,mod==2?-72:-60,52,9,63,Dark,3,17);
            } else {
                Lathe(-47,85,156,12,12,0xe7382a);
                Lathe(-47,78,91,13,13,Brass);
                Lathe(-47,76,80,14,14,Edge);
                Lathe(-47,144,153,12.6f,12.6f,trim);
                Lathe(-47,153,157,12,9,Dark);
            }
        }
        // The glove follows its prop. The cuff and sleeve pivot independently
        // around the heel of the glove, with their local Z towards the elbow.
        public static V Wrist(int gun,bool left)
        {
            if(!left) return P(39,gun==0?-111:-123,-68);
            return gun==0?P(-41,-132,-47):gun==2?P(-85,-89,226):P(-72,-77,203);
        }
        void Sleeve(bool left) {
            V axis=V.forward, wrist=V.zero, fore=P(0,0,left?154:140), elbow=P(0,0,690);
            a.Ball(V.zero,P(41,40,41),Rubber,14,8);

            Tube(fore,elbow,60,84,0x42d4158);
            Tube(fore,fore+axis*.046f,65,68,0x43e5867);
            Tube(fore+axis*.047f,fore+axis*.065f,64,70,Deep);
            Tube(fore+axis*.052f,fore+axis*.060f,70,70,coat);
            Tube(wrist,fore,43,57,Rubber);
            for(int i=0;i<5;i++) {
                V start=V.Lerp(wrist,fore,.18f+i*.15f);
                Tube(start,start+axis*.006f,48+i*2,49+i*2,Quiet);
            }
            Tube(fore-axis*.016f,fore,62,58,Dark);
            Tube(fore-axis*.011f,fore-axis*.006f,63,63,trim);
            if(!left) return;
            Tube(P(0,0,36),P(0,0,89),56,57,Deep);
            Tube(P(0,0,44),P(0,0,81),57,57,Steel);
            Box(0,50,63,63,24,58,Dark,8);
            Box(0,62,63,55,7,51,Pin,3);
            Box(0,66,63,47,4,44,Deep,2);
            for(int i=0;i<3;i++) Box((i-1)*10,69,63,6,3,24,i==2?Heat:Glass,1,-3,12);
            Box(-31,52,54,5,8,12,coat,2);
            for(int s=-1;s<=1;s+=2) {
                Box(20*s,68,63,3,3,39,Steel,.8f);
                for(int k=0;k<2;k++) {
                    var p=P(21*s,67,46+k*34);
                    Tube(p,p+V.up*.003f,2.8f,2.5f,Brass,10);
                    Tube(p+V.up*.003f,p+V.up*.004f,1.43f,1.35f,Deep,6);
                }
            }
            // Strap stitching on the outside edge, away from the weapon.
            for(int k=0;k<10;k++) {
                float angle=36*k;
                var radial=Quaternion.AngleAxis(angle,V.forward)*V.up;
                a.Box(radial*.057f+P(0,0,39),P(16,3,2),Pin,.0006f,0,0,angle);
                a.Box(radial*.058f+P(0,0,85),P(16,3,2),Pin,.0006f,0,0,angle);
            }
        }
        void StrongHand(int gun)
        {
            float y=gun==0?-76:-88;
            a.Ball(P(32,y-4,-46),P(38,45,44),Rubber,15,8);
            a.Ball(P(-11,y+18,-54),P(31,23,30),Rubber,10,7,-17);
            Link(P(17,y+6,-64),P(-33,y+21,-30),33,26,Rubber,7);
            // Low-profile plates protect the knuckles without opening the grip.
            for(int j=0;j<3;j++) {
                float h=y+12-j*17;
                Box(53,h,-63,19,13,35,Quiet,4,0,-27,-4);
                Box(59,h+.6f,-67,11,7,22,0x4435267,2,0,-27,-4);
                Box(45,h,-79,15,3,3,j==0?coat:Steel,1,0,-27,-4);
            }
            Link(P(-32,y+22,-32),P(-29,y+31,-4),25,22,Quiet,6);
            for(int i=0;i<3;i++) {
                float h=y+7-i*17,z=-15-i*4;
                Link(P(28,h,z),P(-9,h,z+15),20,17,Rubber,6);
                Link(P(-8,h,z+15),P(-30,h,z),18,15,Quiet,5);
                a.Round(P(-10,h,z+11),.009f,Quiet,9);
            }
        }
        void TriggerFinger(int gun)
        {
            float y=gun==0?-76:-88;
            Link(P(32,y+21,-31),P(22,y+30,33),19,17,Quiet,6);
            Link(P(22,y+30,33),P(4,y+34,31),17,17,Deep,5);
            Box(33,y+26,10,9,15,18,Steel,3,-8,-12);
            for(int k=0;k<3;k++) Box(30,y+26,-20+6*k,20,18,2,Deep,1,-8,-9);
        }
        void SupportArm(int gun,bool fingers)
        {
            float x=gun==0?-20:gun==2?-64:-51;
            float y=gun==0?-98:gun==2?-55:-43;
            float z=gun==0?-19:gun==2?254:231;
            if(fingers) { Curl(x,y,z);return; }
            a.Ball(P(x,y-7,z),P(34,41,59),Rubber,15,10,9);
            a.Ball(P(x-23,y+1,z-1),P(14,26,45),Quiet,12,8,10);
            for(int k=0;k<3;k++) Box(x-35,y,z-18+k*16,6,33,9,Dark,2,16);
            Box(x-38,y+3,z+5,3,6,34,coat,1);
            Link(P(x-14,y+10,z-31),P(x-8,y+45,z+1),27,27,Rubber,8);
            Link(P(x-8,y+45,z-1),P(x+2,y+46,z+30),24,25,Quiet,8);
            a.Ball(P(x-6,y+43,z+1),P(14,15,14),Quiet,10,8);
            for(int j=0;j<4;j++) {
                float u=z-26+j*13;
                Box(x-17,y+17,u,23,12,9,0x4314056,3,0,0,26);
                Box(x-20,y+22,u,14,2,3,j==3?coat:Pin,.7f,0,0,26);
            }
            for(int k=0;k<5;k++) Box(x-28,y-7+k*6,z-32,7,3,3,Pin,1,0,11,17);
            Link(P(x-19,y+41,z+10),P(x-13,y+42,z+26),8,12,Dark,2);
        }
        void Curl(float x,float y,float z)
        {
            for(int j=0;j<4;j++) {
                float u=z-16+j*20;
                var p=P(x+5,y-22,u);var q=P(3,y-33,u);var t=P(-x-11,y-17,u+2);
                Link(p,q,17,21,Rubber,5);
                Link(q,t,16,20,Quiet,5);
                Link(t,t+P(4,25,2),17,16,Deep,5);
                a.Ball(t,P(10,11,9),Quiet,9,6);
                a.Box(t+P(9,6,1),P(6,13,12),Steel,.0025f,0,0,-9);
                a.Box(q+P(0,-10,0),P(18,4,13),Dark,.0018f,0,0,3);
            }
        }
    }
}
