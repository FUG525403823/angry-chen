using UnityEngine;
using V=UnityEngine.Vector3;
using static Ac.Remix.Art;

namespace Ac.Remix
{
    internal sealed partial class GearMesh
    {
        // Distinct silhouettes, sights, feeds and heat shields share the same grip datum.
        void SpecialGun(int id,int mod)
        {
            bool heavy=id==3, shortGun=id==4, longGun=id==7;
            int paint=coat==0xf0502f || coat==0x1eb59b ?
                heavy?0xff9436:shortGun?0xc76125:longGun?0x785dbe:0x2dd8db:coat;
            int metal=heavy?0x248576b:longGun?0x24d3f71:Quiet;
            Grip(shortGun?2:1);
            float width=heavy?48:shortGun?41:33;
            Hull(metal,(-112,width-8,-26,28,8),(-85,width,-43,41,11),
                (shortGun?96:126,width,-43,41,9),(shortGun?124:162,width-9,-28,27,8));
            Hull(paint,(-95,width-3,-9,24,6),(-66,width+2,-24,36,9),
                (shortGun?96:111,width+2,-24,36,9),(shortGun?124:148,width-8,-8,27,6));
            Rib(width+2,6,21,3,30,129,Dark);
            for(int j=0;j<5;++j) Rib(width+4,8,14+j*13,2,19,6,j==mod?Glass:Steel,18);
            PinAt(width+4,6,-34,6);
            if(!heavy) {
                Box(0,39,shortGun?9:35,60,12,shortGun?158:212,Deep,4);
                Rails(46,-68,shortGun?15:19);
            }
            if(shortGun) {
                Hull(Rubber,(-184,17,-84,-35,8),(-162,30,-74,2,7),(-83,39,-33,28,9));
                for(int i=0;i<4;i++) {
                    float z=-48+i*36;
                    a.Tube(P(-52,-22,z),P(-52,26,z),.012f,.012f,Red,10);
                    a.Tube(P(-52,18,z),P(-52,32,z),.013f,.013f,Brass,10);
                }
                PinAt(46,-33,124,11);
                return;
            }
            float back=longGun?-291:heavy?-231:-162;
            for(int side=-1;side<=1;side+=2) {
                Lathe(-6,back+6,-86,13,13,Steel,side*19);
                Rib(32,-6,back+15,11,85,19,Dark);
            }
            if(longGun || heavy) {
                Box(0,-18,back,64,111,31,Rubber,8,-6);
                Box(0,12,back/2-44,59,32,-back-85,paint,7);
                Hull(metal,(back-6,26,-65,24,7),(back+25,31,-48,24,7),(-92,28,-15,18,4));
                Box(0,33,back+80,69,20,132,Dark,5);
            } else {
                Box(0,7,-118,58,32,48,Deep,6);
                for(int i=0;i<3;i++) Rib(31,7,-132+i*12,6,16,5,Glass);
            }
            float end=longGun?718:heavy?601:397;
            Lathe(7,111,end-14,heavy?26:18,longGun?12:17,Steel);
            float jacket=longGun?432:heavy?454:305;
            Box(0,0,(jacket+138)/2,heavy?87:67,73,jacket-138,metal,11);
            Box(0,22,(jacket+132)/2,heavy?91:72,33,jacket-132,paint,7);
            for(int i=0;i<(heavy?14:longGun?12:7);i++) {
                Rib(heavy?45:36,21,169+i*20,4,16,10,Void,24);
                Box(0,-31,165+i*12,75,30,8,Rubber,3);
            }
            for(int i=0;i<5;i++) Lathe(7,jacket+6+i*8,jacket+10+i*8,heavy?29:19,heavy?29:19,Dark);
            Lathe(7,end-70,end-20,27,27,Dark);
            for(int i=0;i<3;i++) Rib(26,7,end-55+i*11,5,26,5,Void,6);
            Lathe(7,end-26,end-16,28,28,mod==1?Heat:paint);
            a.Barrel(P(0,7,end-16),.026f,.012f,.016f,C(Edge),C(Void),24);
            if(heavy) {
                Box(0,38,30,90,9,193,Void,3);
                for(int i=-1;i<=1;i++) {
                    Lathe(43,24,87,7,7,Brass,i*19);
                    Lathe(43,87,106,7,2,Heat,i*19);
                    Lathe(43,23,29,8,8,Pin,i*19);
                }
                Tube(P(-48,51,131),P(48,51,131),9,9,Steel);
                for(int side=-1;side<=1;side+=2)
                    Link(P(side*26,-19,411),P(side*48,-92,291),14,19,Steel,3);
            } else if(longGun) {
                for(int i=0;i<2;i++) Box(0,74,-22+112*i,55,51,28,Deep,6);
                Lathe(106,-113,201,28,28,Dark);
                Lathe(106,-121,-65,41,37,metal);
                Lathe(106,145,199,28,49,metal);
                Lathe(106,199,223,49,49,paint);
                Lathe(106,222,225,42,42,Glass);
                // The ocular faces the shooter, opposite the objective lens.
                Lathe(106,-129,-119,42,42,Rubber,0,28);
                Lathe(106,-130,-129,36,36,Steel,0,28);
                Lathe(106,-131,-130,33,33,Void,0,28);
                Lathe(106,-132,-131,29,29,0x6235283,0,40);
                Lathe(106,-62,-55,39,39,Steel);
                Box(0,146,-58,6,4,12,Heat,1);
                Rib(37,5,-29,7,20,133,Void);
                Rib(40,5,-26,6,11,119,Steel);
                for(int side=-1;side<=1;side+=2) {
                    Box(14*side,106,-133,19,1.6f,1,Deep);
                    Box(0,106+14*side,-133,1.6f,19,1,Deep);
                }
                Box(0,106,-133,3,3,1,Heat);
                Box(-12,121,-133,12,2,1,Glass,0,0,0,35);
                for(int i=0;i<8;i++) Lathe(106,5+i*5,7+i*5,33,33,i==mod?paint:Steel);
                for(int side=-1;side<=1;side+=2)
                    Link(P(side*19,-15,384),P(side*51,-72,505),12,14,Steel,3);
            } else {
                Visor(91,15,false);
                Box(0,53,284,19,24,14,Glass,3);
                Box(0,-76,205,39,83,47,Dark,7,16);
                for(int i=0;i<4;i++) Rib(20,-58-i*11,191+i*3,6,4,46,Steel,17);
                Rib(38,23,217,6,23,138,Deep);
                for(int i=0;i<8;i++) Rib(42,23,164+i*15,3,14,7,0x2468994,-19);
            }
        }

        // First person, teammate and bench all assemble the same moving pieces.
        void MovingPart(int id,int mod)
        {
            if(id==1) {
                Visor(96,34,mod==2);
                for(int side=-1;side<=1;side+=2) {
                    Tube(P(side*42,84,43),P(side*49,84,43),6,6,Brass,12);
                    Tube(P(side*49,84,43),P(side*50,84,43),3,3,Deep,6);
                }
                if(mod==2) RangeDial();
            } else if(id==2) {
                Box(0,-53,87,41,6,69,Dark,3);
                Box(0,-57,85,29,4,44,Steel,2);
                for(int i=0;i<4;i++) Box(0,-60,76+i*8,24,2,3,Brass);
            } else if(id==3) {
                for(int i=0;i<9;i++) {
                    var p=P(-50-i*7,2-i*i*1.7f,57);
                    Tube(p,p+V.forward*.056f,8,8,Brass,10);
                    Tube(p+V.forward*.056f,p+V.forward*.076f,8,2,Heat,10);
                    Link(p+V.forward*.012f,p+V.forward*.022f,18,19,Deep,2);
                }
                Box(-48,3,85,15,29,73,Deep,3);
            } else if(id==4) {
                int paint=coat==0x1eb59b?0xc76125:coat,metal=Quiet;
                for(int side=-1;side<=1;side+=2) {
                    float x=side*26;
                    Lathe(9,124,344,25,23,metal,x);
                    Lathe(9,321,359,25,25,paint,x);
                    Lathe(9,354,364,26,26,Brass,x);
                    Lathe(9,124,130,24,24,Steel,x);
                    Lathe(9,123,124,21,21,Void,x);
                    a.Barrel(P(x,9,363),.025f,.017f,.016f,C(Edge),C(Void),24);
                }
                Box(0,40,321,12,16,15,Heat,2);
                Box(0,-27,146,69,21,44,Steel,3);
            } else if(id==6) {
                int enamel=coat==0x1eb59b?0xe93a44:coat;
                Box(0,0,650,351,164,167,Deep,26);
                Box(0,0,650,151,181,183,enamel,19);
                for(int side=-1;side<=1;side+=2) {
                    Box(side*167,0,650,80,212,213,Steel,18);
                    Box(side*185,0,650,28,219,219,mod==2?Heat:Brass,12);
                    Box(side*210,0,650,37,190,186,Rubber,13);
                    for(int j=0;j<4;j++) Box(side*231,-68+j*45,650,13,17,142,Edge,4);
                }
                HammerFaces(mod,enamel);
                Lathe(0,565,583,56,56,Dark,0,8);
                Lathe(0,559,568,39,39,Glass,0,8);
                for(int j=-1;j<=1;j+=2) {
                    Box(0,j*94,650,106,11,122,Dark,3);
                    for(int i=0;i<4;i++) Box(0,j*101,609+i*27,69,5,12,mod==2?Heat:Glass,2);
                }
            } else if(id==7) {
                int paint=coat==0xf0502f?0x785dbe:coat;
                Tube(P(0,121,61),P(0,156,61),20,21,Deep);
                Tube(P(0,151,61),P(0,157,61),22,22,paint);
                for(int j=0;j<12;j++) {
                    V notch=Quaternion.AngleAxis(j*30,V.up)*V.forward;
                    a.Box(P(0,148,61)+notch*.021f,P(4,11,5),j==0?Glass:Steel,.001f,0,j*30);
                }
                Box(0,158,70,4,3,21,Glass,1);
            } else if(id==8) {
                int paint=coat==0x1eb59b?0x2dd8db:coat;
                for(int s=-1;s<=1;s+=2) Lathe(-6,-176,-94,9,9,Edge,s*19);
                Box(0,-18,-177,64,111,31,Rubber,8,-6);
                Box(0,12,-155,59,32,52,paint,7);
                for(int i=0;i<4;i++) Rib(32,24-i*19,-176,4,9,24,i==0?Glass:Pin);
            }
        }

        void Forge(int id,int mod)
        {
            bool blade=id==5;
            int enamel=coat==0xf0502f || coat==0x1eb59b?0xe93a44:coat;
            Binding(enamel);
            if(blade) {
                Guard(enamel,mod);
                SteelBlade(mod,enamel);
            } else {
                Lathe(0,97,636,20,22,Dark);
                Lathe(0,110,146,26,33,Steel);
                Lathe(0,118,126,31,32,Brass);
                Lathe(0,147,519,25,25,Rubber);
                for(int i=0;i<17;i++) {
                    float z=147+i*21;
                    Lathe(0,z,z+5,27,27,i%4==0?Steel:Quiet,0,14);
                    if(i%4==0) Lathe(0,z+5,z+8,26,26,enamel,0,14);
                }
                Lathe(0,505,543,26,46,Dark,0,16);
                Lathe(0,523,532,45,46,Glass,0,16);
                Lathe(0,532,561,46,49,Brass,0,16);
                Lathe(0,561,733,40,40,Quiet,0,16);
            }
            for(int j=0;j<mod;j++) Lathe(0,79+j*8,83+j*8,25,25,Glass);
        }
        void HammerFaces(int mod,int enamel)
        {
            // A separate sprung striking plate and keyed end caps. These stay
            // on the rotating head during inspection, clear of the shaft.
            int glow=mod==2?Heat:series==2?ArcLight:Glass;
            for(int s=-1;s<=1;s+=2) {
                Box(103*s,0,564,46,126,17,Steel,7);
                Box(103*s,0,554,37,109,8,Void,3);
                for(int j=-2;j<=2;j++) Box(103*s,18*j,548,26,7,7,j==2?Brass:glow,2,0,0,s*13);
                Box(148*s,0,544,31,150,15,Quiet,4);
                Box(148*s,0,535,17,81,4,enamel,2);
                for(int side=-1;side<=1;side+=2) {
                    Tube(P(148*s,side*58,535),P(148*s,side*58,530),12,11,Brass,12);
                    Tube(P(148*s,side*58,530),P(148*s,side*58,528),7,7,Dark,6);
                    Box(59*s,side*56,555,19,31,13,Dark,3,0,0,s*side*31);
                    Tube(P(59*s,side*56,549),P(59*s,side*56,545),6,6,Edge,6);
                    Box(213*s,side*93,650,32,19,176,Steel,4);
                }
                Box(209*s,0,555,25,114,8,Pin,2);
                for(int j=0;j<5;j++) Box(213*s,24*j-48,552,19,6,9,j==2?glow:Quiet,1);
            }
            Lathe(0,739,752,67,62,Quiet,0,16);
            Lathe(0,752,756,56,54,glow,0,16);
            Lathe(0,756,762,46,40,Steel,0,12);
            Lathe(0,762,765,24,24,Dark,0,6);
            Lathe(0,765,767,15,15,Brass,0,6);
        }

        void SwordHand(bool left,bool fingers) {
            int side=left?-1:1, at=left?-109:32;
            if(!fingers) {
                a.Ball(P(34*side,-8,at),P(33,44,55),Rubber,14,9);
                var thumb=P(23*side,-32,at+27);
                Link(P(43*side,-18,at+6),thumb,32,27,Quiet,7);
                a.Round(thumb,.014f,Quiet,10);
                Link(thumb,P(-13*side,-28,at+38),24,22,0x4373040,6);
                Box(56*side,-1,at,18,53,69,Dark,6);
                Box(64*side,-1,at,10,37,52,coat,4);
                Box(69*side,-1,at,4,27,39,Quiet,1);
                for(int i=-1;i<2;i++) Box(72*side,0,at+i*10,2,17,5,i==0?Glass:Brass,.6f,-18);
                return;
            }
            for(int i=0;i<4;i++) {
                float z=at-32+i*21;
                float y=i==0?21:25;
                V knuckle=P(22*side,y,z),middle=P(-16*side,29,z),joint=P(-30*side,9,z-1);
                Link(knuckle,middle,20,20,Quiet,5);
                Link(middle,joint,20,20,Quiet,5);
                Link(joint,P(-23*side,-17,z-2),18,19,0x4382e40,5);
                a.Round(middle,.0096f,Quiet,9);
                a.Round(joint,.0094f,0x4382e40,9);
                Box(4*side,y+11,z,22,6,16,Steel,2,0,0,-5*side);
                Box(3*side,y+14,z,11,2,11,i==3?Brass:Dark,.55f);
                Box(-39*side,6,z,4,17,13,Steel,1.2f,0,0,-8*side);
                Box(-41*side,8,z,2,4,11,i==3?Brass:0x4923e41,.6f);
            }
        }
        void Cuff(int role,bool left) {
            int color=role==1?0xe6a033:role==2?0xc52b46:0x9d79f2;
            if(role==0) return;
            if(role==1) {
                Lathe(0,88,223,66,85,Steel,0,10);
                for(int j=0;j<5;j++) Lathe(0,102+j*26,116+j*26,72+j*4,72+j*4,j==1?color:Deep,0,10);
            } else if(role==2) {
                for(int i=0;i<6;i++) {
                    int z=21+i*29;
                    float r=54+i*4;
                    Lathe(0,z,z+24,r,r+3,i%2==0?0x66233c:color,0,14);
                    Lathe(0,z+21,z+25,r+4,r+4,i==2?Brass:Dark,0,14);
                    for(int s=-1;s<=1;s+=2) {
                        Tube(P(0,s*(r-1),z+11),P(0,s*(r+4),z+11),5,4,Brass,10);
                        Box(21*s,r-3,z+10,6,6,17,Quiet,2,0,0,-21*s);
                    }
                }
                Box(0,70,144,42,12,59,Dark,5,-7);
                Box(0,77,144,28,5,47,Brass,2,-7);
                Box(0,80,144,21,4,38,0x7b2535,1,-7);
                for(int j=-1;j<=1;j++) Box(0,82+j,144+j*9,13,3,4,j==1?Glass:Ivory,.7f,-7);
            } else {
                Lathe(0,100,249,63,74,0x3c3756);
                for(int i=0;i<5;i++) Lathe(0,124+i*21,130+i*21,72,73,i==1?Glass:color);
                if(left) Box(-53,21,131,29,38,97,color,8);
            }
        }
        void Glove(int role,int gun,bool left) {
            if(role==0) return;
            int color=role==1?0xd8851b:role==2?0xbf3040:0x9571de;
            V w=Wrist(gun,left);
            var v=left?V.left:V.right;
            for(int j=0;j<3;j++)
                a.Box(w+v*.027f+At(0,.026f,.02f+.016f*j),At(.021f,.037f,.011f),j==0?color:Steel,.004f);
        }
    }
}
