using UnityEngine;
using static Ac.Remix.Art;

namespace Ac.Remix
{
    internal sealed partial class GearMesh
    {
        public static readonly int[] SpecialPaint={
            0xf25c45,0x236cb4,0x5a66d8,0x227f74,0xbe433c,0x4646b6,0xb85029,0x282e57,0x753cba
        };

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
            } else {
                Lathe(0,112,187,72,77,Deep,0,10);
                Lathe(0,123,134,75,76,light,0,10);
                Lathe(0,161,169,79,79,0x1fc63e7,0,10);
                for(int j=0;j<3;j++) Box(left?-60:60,42,204+j*25,22,31,12,light,4,0,0,left?34:-34);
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
