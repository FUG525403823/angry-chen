using UnityEngine;
using static Ac.Remix.Art;
using V=UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class GearMesh
    {
        // Closed cross sections in millimetres. Ridge, recessed channel and
        // cutting bevel meet at shared coordinates all the way into the point.
        void SteelBlade(int mod,int enamel)
        {
            int light=series==2?ArcLight:series==1?Glass:mod==3?Heat:0x193e9ff;
            int spine=series==2?0x2325888:series==1?0x2613842:0x2334865;
            float tip=mod==2?1167:1013;
            float shoulder=tip-115;
            var sections=new[] {
                (z:165f,w:1f,h:1f,mid:0f),(z:239f,w:1f,h:1f,mid:0f),
                (z:shoulder-87,w:.88f,h:.91f,mid:1f),(z:shoulder,w:.84f,h:.9f,mid:1.5f),
                (z:tip-62,w:.6f,h:.60f,mid:7f),(z:tip-18,w:.21f,h:.21f,mid:15.1f)
            };
            // x is half thickness, y is the height above the grip centre.
            var contour=new[] {
                (0f,24f),(4f,24f),(7f,20f),(7.5f,15f),(5.6f,13f),(5.6f,10f),
                (8f,8f),(8.6f,3f),(6.8f,-10f),(3.4f,-21f),(1.5f,-25f),(0f,-27f)
            };
            int[] face={Edge,0x27d95ae,spine,Quiet,light,0x2b5dcf2,spine,
                        series==2?0x24478a3:0x26790b4,0x2b7daf1,0x2eefbff,0x1fffef3};
            for(int s=-1;s<=1;s+=2) {
                V Point(int station,int edge) {
                    var (z,w,h,mid)=sections[station];
                    var (x,y)=contour[edge];
                    return P(x*s*w,y*h+mid,z);
                }
                for(int k=0;k<face.Length;k++) {
                    var n=At(s*.2f,k==0?1:k==face.Length-1?-1:0,0);
                    for(int j=1;j<sections.Length;j++)
                        a.Quad(Point(j-1,k),Point(j,k),Point(j,k+1),Point(j-1,k+1),n,face[k]);
                    int end=sections.Length-1;
                    a.Tri(Point(end,k),Point(end,k+1),P(0,19,tip),n,face[k]);
                }
                // Stamped lozenges above the collar, with a fine gilt keyline.
                for(int j=0;j<4;j++) {
                    int z=207+j*17;
                    a.Quad(P(8.95f*s,2,z-7),P(8.95f*s,6,z),P(8.95f*s,2,z+7),
                           P(8.95f*s,-2,z),V.right*s,j==0?light:Brass);
                }
            }
            Hull(Brass,(131,19,-29,29,6),(145,18,-30,30,6),(189,13,-28,26,4));
            Hull(enamel,(143,19,-31,31,6),(152,19,-31,31,6),(172,16,-29,29,4));
            Rib(18,0,155,2,25,14,Dark);
            PinAt(19,0,155,5);
            for(int k=-1;k<=1;k+=2) {
                Link(P(0,0,-172),P(k*28,-47,-222-k*9),10,5,enamel,1);
                Link(P(k*28,-47,-222-k*9),P(k*35,-64,-246-k*9),13,7,mod==3?Glass:Brass,2);
            }
        }

        // Pierced quatrefoil guard. A rolled lip surrounds the openwork,
        // so the surface facing the player has the same relief as the front.
        void Guard(int enamel,int mod)
        {
            int light=series==2?ArcLight:mod==3?Heat:Glass;
            Lathe(0,102,110,30,36,Brass,0,24);
            Lathe(0,110,132,37,37,Dark,0,24);
            Lathe(0,108,113,34,35,enamel,0,24);
            Lathe(0,132,138,39,35,Brass,0,24);
            const int count=64;
            V Rim(int index,float inset,float z) {
                float t=index*(Mathf.PI*2/count);
                float r=82+6*Mathf.Cos(4*t)-inset;
                return P(.95f*r*Mathf.Cos(t),r*Mathf.Sin(t),z);
            }
            for(int i=0;i<count;i++) {
                V p=Rim(i,0,0),q=Rim(i+1,0,0);
                void Band(float inner,float z0,float outer,float z1,int c,V outward) =>
                    a.Quad(Rim(i,inner,z0),Rim(i+1,inner,z0),Rim(i+1,outer,z1),Rim(i,outer,z1),outward,c);
                Band(0,117,0,127,Brass,p+q);
                Band(17,116,17,128,Steel,-p-q);
                for(int s=-1;s<=1;s+=2) {
                    V n=V.forward*s;
                    Band(0,122+5*s,3,122+8*s,0x2ffe1a1,n);
                    Band(3,122+8*s,6,122+8*s,Brass,n);
                    Band(6,122+8*s,7,122+7*s,Dark,n);
                    Band(7,122+7*s,14,122+7*s,i%16==0?light:Quiet,n);
                    Band(14,122+7*s,17,122+6*s,Brass,n);
                }
            }
            for(int i=0;i<8;i++) {
                float angle=i*45;
                V ray=Quaternion.AngleAxis(angle,V.forward)*V.up;
                V Seat(float r,float z) => P(0,0,z)+ray*(r*.001f);
                a.Box(Seat(49,122),P(17,55,13),Dark,.0025f,0,0,angle);
                a.Box(Seat(47,122),P(10,34,15),i%2==0?enamel:Brass,.002f,0,0,angle);
                Tube(Seat(51,113),Seat(51,131),5,5,Brass,10);
                Tube(Seat(51,111),Seat(51,113),3.3f,3.3f,light,8);
                Tube(Seat(51,131),Seat(51,133),3.3f,3.3f,light,8);
            }
        }

        void Binding(int enamel)
        {
            Lathe(0,-177,118,20,21,Deep,0,18);
            Lathe(0,-181,-160,25,25,Brass);
            Lathe(0,-184,-179,18,24,Dark);
            Lathe(0,-174,-165,26,26,enamel);
            Lathe(0,-181,-174,26,26,Quiet);
            // Overlapping tapes, with the underwrap visible through the diamonds.
            for(int j=0;j<2;j++) {
                V Coil(int k,float offset) {
                    float t=k*(Mathf.PI/6)*((j==0)?1:-1);
                    float r=22.8f+.68f*Mathf.Cos(t*2+j*Mathf.PI);
                    return P(r*Mathf.Cos(t),r*Mathf.Sin(t),-159+k*3.5f+offset);
                }
                for(int k=0;k<73;k++) {
                    var n=Coil(k,0);n.z=0;
                    a.Quad(Coil(k,0),Coil(k+1,0),Coil(k+1,10),Coil(k,10),n,j==0?enamel:Quiet);
                    a.Quad(Coil(k,10),Coil(k+1,10),Coil(k+1,12),Coil(k,12),n,j==0?Brass:Steel);
                }
            }
        }
    }
}
