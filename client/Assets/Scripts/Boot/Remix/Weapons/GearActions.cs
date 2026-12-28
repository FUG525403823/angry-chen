using UnityEngine;
using V=UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class GearMesh
    {
        // Separate drawables only for joints with a second independent travel.
        // The bench, carried model and first person all share their rest pose.
        void Accessory(int id)
        {
            switch(id) {
                case 2: // Shell resting on the elevator, behind the loading gate.
                    Lathe(-49,65,110,13,13,0xe93929);
                    Lathe(-49,62,71,14,14,Brass);
                    Lathe(-49,61,63,8,8,Steel);
                    Lathe(-49,108,113,12,10,trim);
                    break;
                case 3: // Forward-hinged belt cover carries the entire sight.
                    Box(0,53,31,89,15,202,Quiet,5);
                    Box(0,58,28,80,9,190,coat==0xf0502f?0xff9436:coat,3);
                    Rails(63,-62,19);
                    Box(0,74,86,24,23,24,Dark,4);
                    Visor(104,-28,false);
                    for(int i=0;i<5;i++) {
                        Rib(43,53,11+i*20,6,11,9,Steel);
                        Box(0,44,11+i*20,53,4,8,Pin,1);
                    }
                    Box(0,51,-72,41,14,16,Brass,2);
                    break;
                case 4: // Both shell heads move along the tilted chamber axes.
                    for(int s=-1;s<=1;s+=2) {
                        float x=26*s;
                        Lathe(9,124,166,17,17,0xd43d2e,x);
                        Lathe(9,118,132,18,18,Brass,x);
                        Lathe(9,116,119,20,20,Brass,x);
                        Lathe(9,115,116,10,10,Deep,x);
                        Lathe(9,114,116,7,7,Edge,x);
                        for(int i=0;i<6;i++) {
                            V p=P(x,9,116)+Quaternion.AngleAxis(i*60,V.forward)*V.up*.014f;
                            Tube(p,p+V.back*.001f,1.5f,1.5f,Quiet,6);
                        }
                    }
                    break;
                case 7: // Oversized indexed ocular ring, clear through its centre.
                    Lathe(106,-114,-67,43,43,Rubber,0,28);
                    Lathe(106,-74,-68,45,45,Brass,0,28);
                    for(int i=0;i<24;i++) {
                        float angle=i*15;
                        V pos=P(0,106,-89)+Quaternion.AngleAxis(angle,V.forward)*V.up*.044f;
                        a.Box(pos,P(i%6==0?8:5,5,i%6==0?39:23),
                              i==0?Glass:i%6==0?Brass:Steel,.001f,0,0,angle);
                    }
                    break;
                case 8: // Travelling indicator on the recessed light rail.
                    for(int i=0;i<3;i++) {
                        Rib(44,23,158+i*11,4,17,8,i==2?0x1edffff:Glass,-19);
                        Rib(39,33,158+i*11,10,3,7,Glass,-19);
                    }
                    break;
            }
        }

        void BoltHandle()
        {
            Lathe(7,-106,42,17,17,Steel);
            Lathe(7,-109,-91,19,19,Brass);
            var root=P(-31,7,-26);
            var knob=P(-92,-12,-47);
            Tube(P(0,7,-26),root,14,14,Quiet);
            Tube(root,knob,10,8,Edge);
            a.Ball(knob,P(19,19,21),Dark,14,10);
            Tube(knob+V.left*.011f,knob+V.left*.019f,16,12,Brass);
            Tube(knob+V.left*.019f,knob+V.left*.021f,10,9,Glass);
        }
    }
}
