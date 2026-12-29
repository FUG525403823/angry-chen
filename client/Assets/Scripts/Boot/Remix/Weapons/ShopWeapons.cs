using UnityEngine;
using static Ac.Remix.Art;

namespace Ac.Remix
{
    internal sealed partial class GearMesh
    {
        public static readonly int[] SpecialPaint={
            0xf25c45,0x236cb4,0x5a66d8,0x227f74,0xbe433c,0x4646b6,0xb85029,0x282e57,0x753cba,
            0x16899c,0x127e8c,0x486ca8,0x325582,0x1f89bb,0x107c61,0x2159ac,0x514eaa,0x167877
        };
        const int ArcLight=0x15bdeff;

        void SuitCuff(int suit,bool left)
        {
            int light=Lit(Uniform.Light[suit]);
            Lathe(0,95,211,67,77,coat,0,12);
            Lathe(0,212,425,76,84,coat,0,12);
            if(suit==1) {
                Lathe(0,103,131,69,71,Ivory,0,12);
                Lathe(0,132,141,72,72,light,0,12);
                Lathe(0,187,231,79,81,Ivory,0,12);
                for(int j=0;j<3;j++) Lathe(0,245+j*21,254+j*21,82,82,Quiet,0,12);
            } else if(suit==2) {
                for(int j=0;j<4;j++) {
                    int z=93+j*47;
                    Lathe(0,z,z+32,68+j*4,75+j*4,Deep,0,10);
                    Lathe(0,z+32,z+39,75+j*4,76+j*4,Brass,0,10);
                }
            } else if(suit==3) {
                Lathe(0,112,187,72,77,Deep,0,10);
                Lathe(0,123,134,75,76,light,0,10);
                Lathe(0,161,169,79,79,0x1fc63e7,0,10);
                for(int j=0;j<3;j++) Box(left?-60:60,42,204+j*25,22,31,12,light,4,0,0,left?34:-34);
            } else if(suit==4) {
                Lathe(0,113,219,72,81,0x754036,0,12);
                for(int j=0;j<3;j++) Lathe(0,121+j*39,133+j*39,77+j*3,78+j*3,Brass,0,12);
                for(int j=-1;j<=1;j++) Box(j*29,81,175,16,12,55,j==0?light:Ivory,4,0,j*20);
            } else if(suit==5) {
                Lathe(0,113,175,73,78,0xb43821,0,12);
                Lathe(0,171,186,81,82,Brass,0,12);
                for(int j=0;j<3;j++) Lathe(0,219+j*28,228+j*28,82,83,0x6f3824,0,12);
                Box(0,77,145,40,13,40,light,4,0,45);
            } else {
                for(int j=0;j<5;j++) Lathe(0,115+j*22,133+j*22,77+j*2,77+j*2,j%2==0?Brass:Quiet,0,12);
                Tube(P(0,78,172),P(0,96,172),54,51,Deep,14);
                Tube(P(0,96,172),P(0,99,172),44,43,light,14);
                Box(9,101,168,9,5,61,Deep,1,0,-31);
            }
        }

        // The cyan rails, enlarged feeds and longer guards are part of their
        // moving joints, so changing mods still animates the correct hardware.
        void Endurance(int id,int mod,Part part)
        {
            if(id==0 && part==Part.Feed) {
                int y=mod==2?-204:-163, z=mod==2?-75:-62;
                Box(0,y,z,57,27,65,coat,5,17);
                Rib(29,y,z,3,10,47,ArcLight,17);
            }
            if(id==0 && part==Part.Slide) {
                Plate(30,4,Ivory,(-68,17),(-54,50),(122,50),(144,17));
                Plate(34,2,coat,(-53,21),(-45,44),(105,44),(123,21));
                for(int j=0;j<6;j++) Rib(37,32,-33+j*21,4,16,12,ArcLight,27);
            }
            if(part==Part.Feed && (id==1 || id==3 || id==7 || id==8)) {
                if(mod==3 || id==3) {
                    for(int s=-1;s<=1;s+=2) {
                        Tube(P(s*64,-129,110),P(s*83,-129,110),57,55,coat,12);
                        Tube(P(s*83,-129,110),P(s*86,-129,110),43,42,ArcLight,12);
                        Tube(P(s*86,-129,110),P(s*89,-129,110),32,31,Deep,12);
                    }
                } else {
                    Box(0,-185,133,65,36,80,coat,6,-13);
                    Rib(33,-185,133,4,10,59,ArcLight,-13);
                    for(int i=0;i<4;i++) Rib(31,-90-i*18,112+i*4,7,11,45,i<3?Ivory:ArcLight,-13);
                }
            }
            if(id==4 && part==Part.Mechanic) {
                for(int s=-1;s<=1;s+=2) {
                    Lathe(9,162,313,29,28,coat,s*26,12);
                    for(int j=0;j<6;j++) Lathe(9,177+j*21,185+j*21,31,31,j%2==0?Ivory:ArcLight,s*26,12);
                }
                Box(0,-27,239,79,33,163,Deep,8);
                Rib(40,-27,239,5,11,139,ArcLight);
            }
            if(id==6 && part==Part.Mechanic) {
                for(int s=-1;s<=1;s+=2) {
                    Tube(P(s*194,0,650),P(s*249,0,650),137,133,coat,8);
                    Tube(P(s*249,0,650),P(s*262,0,650),122,118,ArcLight,8);
                    Tube(P(s*262,0,650),P(s*273,0,650),96,88,Deep,8);
                    Tube(P(s*273,0,650),P(s*286,0,650),52,24,Ivory,6);
                }
                Lathe(0,727,761,91,82,coat,8,8);
                Lathe(0,761,777,72,67,ArcLight,8,8);
            }
            if(part!=Part.Frame) return;
            switch(id) {
                case 0:
                    Box(0,-42,100,59,42,77,Deep,7);
                    Rib(30,-42,100,4,10,57,ArcLight);
                    break;
                case 1:
                    Plate(38,9,coat,(139,-18),(191,44),(350,44),(410,2),(333,-24));
                    Plate(47,4,Deep,(163,-13),(200,35),(341,35),(383,4),(330,-16));
                    for(int i=0;i<7;i++) Rib(52,9,213+i*20,4,39,10,i%2==0?ArcLight:Ivory,26);
                    Lathe(7,383,441,37,28,Ivory,0,10);
                    Lathe(7,407,423,36,34,ArcLight,0,10);
                    break;
                case 2:
                    for(int s=-1;s<=1;s+=2) {
                        Lathe(-19,203,417,19,19,Deep,s*53,12);
                        for(int j=0;j<4;j++) Lathe(-19,215+46*j,249+46*j,21,21,j==3?ArcLight:coat,s*53,12);
                        Lathe(9,395,464,29,32,Ivory,s*26,10);
                        Lathe(9,433,448,33,33,ArcLight,s*26,10);
                    }
                    break;
                case 3:
                    for(int s=-1;s<=1;s+=2) {
                        Lathe(3,149,442,27,24,Deep,s*46,12);
                        for(int j=0;j<7;j++) Lathe(3,157+j*39,180+j*39,30,29,j%2==0?coat:ArcLight,s*46,12);
                    }
                    Lathe(7,448,541,49,41,coat,0,12);
                    for(int j=0;j<3;j++) Lathe(7,457+j*28,469+j*28,49-j*2,48-j*2,Ivory,0,12);
                    break;
                case 4:
                    Rib(36,-15,-78,11,42,109,coat,-18);
                    Rib(42,-15,-78,4,11,91,ArcLight,-18);
                    break;
                case 5:
                    float length=mod==2?911:757;
                    for(int s=-1;s<=1;s+=2) {
                        Link(P(0,0,117),P(0,98*s,60),32,22,coat,4);
                        Link(P(0,98*s,60),P(0,145*s,17),21,13,ArcLight,3);
                        Link(P(0,98*s,60),P(0,108*s,171),19,14,Ivory,3);
                    }
                    for(int j=0;j<16;j++) {
                        float u=j/16f,v=(j+1)/16f;
                        Link(P(0,72*u*u+21,164+length*u),P(0,72*v*v+21,164+length*v),18,16,j%4==0?Ivory:ArcLight,2);
                    }
                    Link(P(0,93,164+length),P(0,112,275+length),15,12,ArcLight,2);
                    break;
                case 6:
                    for(int s=-1;s<=1;s+=2) Lathe(0,169,527,11,13,ArcLight,s*30,8);
                    for(int j=0;j<4;j++) Lathe(0,183+j*93,207+j*93,44,45,coat,0,8);
                    break;
                case 7:
                    Lathe(7,421,622,31,27,coat,0,12);
                    for(int j=0;j<6;j++) Lathe(7,437+j*30,449+j*30,34,34,j%3==0?ArcLight:Ivory,0,12);
                    Rib(47,5,270,14,45,225,Deep);
                    Rib(55,5,270,5,16,198,ArcLight);
                    for(int j=0;j<3;j++) Lathe(106,128+j*20,142+j*20,53,53,j==1?ArcLight:Ivory,0,16);
                    break;
                case 8:
                    Plate(37,7,coat,(-107,-18),(-91,36),(110,36),(92,-18));
                    for(int j=0;j<6;j++) Rib(45,10,-69+j*27,6,36,13,j%3==0?Ivory:ArcLight,27);
                    Lathe(7,282,367,41,37,Deep,0,10);
                    for(int j=0;j<3;j++) Lathe(7,296+j*23,307+j*23,42,41,ArcLight,0,10);
                    break;
            }
        }

        // Build decorations into the correct moving mesh. The slide, hinged
        // barrels and hammer head still follow their own inspection joints.
        void Upgrade(int id,int mod,Part part)
        {
            if(id==0 && part==Part.Slide) {
                Plate(30,4,Brass,(-76,19),(-52,51),(55,51),(89,19));
                Plate(34,2,Deep,(-59,24),(-48,46),(43,46),(68,24));
                for(int j=0;j<5;j++) Rib(37,34,-38+j*16,3,17,7,j<3?Heat:Brass,-27);
            }
            if(id==4 && part==Part.Mechanic) {
                for(int side=-1;side<=1;side+=2) {
                    Lathe(9,176,312,29,29,Deep,side*26,12);
                    for(int j=0;j<4;j++) Lathe(9,198+j*25,208+j*25,31,31,j%2==0?Brass:Heat,side*26,12);
                }
                Box(0,39,242,41,12,149,coat,4);
            }
            if(id==6 && part==Part.Mechanic) {
                for(int side=-1;side<=1;side+=2) {
                    Box(0,side*106,650,131,18,139,Brass,6);
                    Box(0,side*117,650,102,9,104,Heat,3);
                    for(int j=-1;j<=1;j++) Box(side*242,42*j,650,19,23,171,Heat,6);
                }
                Lathe(0,738,761,78,57,Quiet,0,8);
                Lathe(0,761,769,52,46,Heat,0,8);
            }
            if(part!=Part.Frame) return;
            switch(id) {
                case 0:
                    Box(0,-52,111,55,29,72,coat,7);
                    Rib(28,-52,109,3,11,48,Heat);
                    break;
                case 1:
                    // Twin solar fins sit below the sight line and frame a lit core.
                    Plate(40,7,Brass,(169,4),(205,42),(352,42),(386,3),(345,-8),(196,-8));
                    Plate(47,2,Deep,(187,6),(214,35),(342,35),(363,6),(336,-1),(213,-1));
                    for(int j=0;j<7;j++) Rib(50,16,219+j*18,4,24,9,j<5?Glass:Brass,-27);
                    Lathe(7,390,432,32,37,coat,0,10);
                    Lathe(7,405,415,37,37,Glass,0,10);
                    Rib(38,1,-159,7,25,112,Brass,-8);
                    Rib(42,1,-163,3,12,96,Glass,-8);
                    break;
                case 2:
                    for(int side=-1;side<=1;side+=2) {
                        Lathe(9,338,407,32,33,coat,side*26,12);
                        for(int j=0;j<3;j++) Lathe(9,350+18*j,358+18*j,34,34,j==1?Glass:Brass,side*26,12);
                    }
                    Box(0,44,377,62,7,108,Deep,2);
                    for(int j=0;j<5;j++) Box(0,49,353+j*13,42,4,7,Glass,1);
                    break;
                case 3:
                    for(int j=0;j<7;j++) Lathe(7,456+11*j,463+11*j,41,41,j%3==0?Brass:Deep,0,12);
                    Plate(47,6,Brass,(133,7),(163,41),(407,41),(447,-13),(169,-13));
                    Plate(53,1,Quiet,(154,8),(173,34),(399,34),(427,-4),(171,-4));
                    for(int j=0;j<13;j++) Rib(55,14,189+j*17,3,25,8,j%3==0?Glass:Edge,22);
                    break;
                case 4:
                    Rib(32,-35,-121,8,31,74,Brass,-20);
                    Rib(37,-35,-121,3,16,61,Heat,-20);
                    break;
                case 5:
                    float length=mod==2?911:757;
                    for(int j=0;j<12;j++) {
                        float u=j/12f,v=(j+1)/12f;
                        Link(P(0,72*u*u+14,164+length*u),P(0,72*v*v+14,164+length*v),16,9,Glass,2);
                    }
                    for(int s=-1;s<=1;s+=2) {
                        Link(P(0,0,124),P(0,110*s,150),36,32,Brass,5);
                        Link(P(0,110*s,150),P(0,121*s,218),29,19,coat,4);
                        Link(P(0,121*s,218),P(0,91*s,264),20,11,Glass,2);
                    }
                    break;
                case 6:
                    for(int j=0;j<5;j++) Lathe(0,219+j*57,241+j*57,33,34,j%2==0?Brass:Heat,0,8);
                    break;
                case 7:
                    Lathe(7,498,603,32,29,coat,0,12);
                    for(int j=0;j<4;j++) Lathe(7,514+j*21,522+j*21,34,34,j==1?Glass:Brass,0,12);
                    Lathe(106,162,188,51,56,Brass,0,16);
                    Lathe(106,188,198,55,53,Glass,0,16);
                    Rib(43,9,264,14,23,179,Brass);
                    Rib(51,9,268,4,9,159,Glass);
                    break;
                case 8:
                    Lathe(7,307,353,36,32,Deep,0,12);
                    Lathe(7,318,328,37,37,0x1f968ff,0,12);
                    Plate(38,5,Brass,(-98,-13),(-77,37),(39,37),(16,-13));
                    for(int j=0;j<4;j++) Rib(44,13,-66+j*19,5,35,9,j<2?Glass:0x1f968ff,22);
                    break;
            }
        }
    }
}
