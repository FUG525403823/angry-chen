using UnityEngine;
using static Ac.Remix.Art;
using V=UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class Flock
    {
        // Mesh coordinates are half metres in battle. All three cameras use
        // the same articulated rig and the same server-authored mount points.
        sealed partial class BossRig
        {
            readonly int map;
            public readonly Data.BossShape Shape;
            public readonly Transform Body,Head;
            readonly Transform rotor,trim,plume;
            readonly Transform[] joints=new Transform[4],wheels=new Transform[4],arms=new Transform[2];
            readonly Transform[] shutters=new Transform[2],jets=new Transform[2];
            readonly V[] anchor=new V[4];
            readonly V face;
            const int Cyan=0x3cdeff,Pink=0xff4688,Violet=0x5a369a,Coal=0x30243b,Ember=0xff490b;
            static readonly int Brass=Metallic(0xe58c25),Alloy=Metallic(0x97abc8),
                Cherry=Lacquer(0xda2941),Blue=Lacquer(0x315379);
            Mesh Part(string name,System.Action<Art> draw) => Cached("Boss "+map+" / "+name,draw);
            public BossRig(Transform parent,int id)
            {
                map=id;Shape=Data.BossShapes[id];
                face=At(0,(Shape.FaceY-Shape.Center)*.5f,Shape.FaceZ*.5f);
                if(id>=6) {
                    Body=Put(parent,Part("royal armour",KingArmour));
                    Head=Put(Body,Part("boar crown",KingMask),face);
                    Head.localScale=V.one*Shape.HeadRadius;
                    for(int i=0;i<4;i++) {
                        int side=i%2==0?-1:1;
                        anchor[i]=At(side*.438f,.43f,i<2?.428f:-.42f);
                        joints[i]=Put(parent,Part("greave",Greave),anchor[i]);
                    }
                    for(int i=0;i<2;i++) {
                        int side=i==0?-1:1;
                        V socket=At(side*Shape.MountX,Shape.MountY-Shape.Center,Shape.MountZ)*.5f;
                        arms[i]=Put(Body,Part("relic "+side,a=>Regalia(a,side)),socket);
                    }
                    rotor=Put(Body,Part("royal mechanism",Crest),At(0,map==7?.016f:.54f,-.28f));
                    return;
                }
                Body=Put(parent,Part("body",Torso));
                Head=Put(Body,Part("head",Mask),face);
                Head.localScale=V.one*Shape.HeadRadius;
                for(int i=0;i<4;i++) {
                    int side=i%2==0?-1:1;
                    bool front=i<2;
                    float w=map==1?.29f:map==2?.51f:map==3?.58f:map==5?.53f:.43f;
                    float z=front?(map==0?.51f:.41f):-.46f;
                    anchor[i]=At(side*w,LegHeight,z);
                    joints[i]=Put(parent,Part("leg "+i,a=>Leg(a,side,front)),anchor[i]);
                    if(map==3) wheels[i]=Put(joints[i],Part("caster",Caster),V.down*(LegHeight-.197f));
                }
                for(int i=0;i<2;i++) {
                    int side=i==0?-1:1;
                    if(map==3 || map==5)
                        arms[i]=Put(Body,Part("arm "+i,a=>Arm(a,side)),
                            At(side*(map==3?.75f:.69f),map==3?.07f:.14f,.02f));
                    if(map==2 || map==5) {
                        V mount=At(side*Shape.MountX,Shape.MountY-Shape.Center,Shape.MountZ-(map==5?1.15f:.63f))*.5f;
                        shutters[i]=Put(Body,Part("pauldron "+i,a=>Pauldron(a,side)),mount);
                        jets[i]=Put(Body,Part("jet",Jet),map==5?At(side*.51f,-.12f,-.67f):At(side*.36f,.74f,-.32f),false);
                    }
                }
                if(map==0) {
                    plume=Put(parent,Part("dust",Dust),default,false);
                } else if(map==1) {
                    rotor=Put(Body,Part("drum",Drum),At(0,.41f,-.57f));
                    trim=Put(Body,Part("bulbs",Bulbs),default,false);
                } else if(map==2) {
                    trim=Put(Body,Part("magma",Magma),default,false);
                } else if(map==3) {
                    trim=Put(Body,Part("groceries",Cargo),At(0,.74f,-.54f));
                } else if(map==4) {
                    rotor=Put(Body,Part("gyro",Gyro));
                    trim=Put(Body,Part("points",StarPlates));
                } else {
                    rotor=Put(Body,Part("orbit",Orbit),At(0,.68f,-.23f));
                    trim=Put(Body,Part("crown",Halo),At(0,1.04f,-.19f));
                }
            }

            public void Plates(State s)
            {
                if(map>=6) {
                    for(int i=0;i<2;i++) arms[i].gameObject.SetActive(s.Exposed<=0 && (s.Barrier==0 || s.Parts[i]>0));
                    return;
                }
                if(map!=2 && map!=5) return;
                for(int i=0;i<2;i++) {
                    bool broken=s.Barrier>0 && s.Parts[i]==0 || s.Exposed>0;
                    shutters[i].localScale=broken?At(.76f,.66f,.62f):V.one;
                }
            }

            float LegHeight => map==1?.84f:map==2?.64f:map==3?.56f:map==5?.77f:.57f;
            public void Drive(Sheep s,float t,bool display,bool wind,bool dazed,float kick)
            {
                if(map>=6) { DriveKing(s,t,display,wind,dazed,kick);return; }
                bool rush=s.Intent==Intent.Rush;
                float breath=Mathf.Sin(t*3.7f)*.018f;
                float load=wind?Mathf.Clamp01(1-s.Timer/53f):0;
                float spring=map==4?(rush?.14f:.082f)*Mathf.Sin(t*(rush?26:9))-.13f*load:0;
                float hop=map==1?Mathf.Pow(Mathf.Abs(Mathf.Sin(t*(display?2.6f:5))),2)*.214f:0;
                float hover=map==5?.072f*Mathf.Sin(t*2.5f):0;
                float lean=map==0?(rush?18:load*21):map==5?load*6:load*11;
                float ride=map==3?0:(Mathf.Abs(kick)*.052f+breath+spring+hop+hover-load*.08f);
                Body.localPosition=At(0,Shape.Center*.5f+ride,0);
                Body.localRotation=Quaternion.Euler(dazed?12:lean+kick*(map==3?1.3f:3),0,
                    dazed?Mathf.Sin(t*5)*16:map==1?Mathf.Sin(t*5)*6:kick*2.1f);
                Head.localPosition=face+V.up*(map==3?Mathf.Sin(t*13)*.024f:0);
                Head.localRotation=Quaternion.Euler(dazed?17:wind?load*16:rush?9:display?-5:kick*4,
                    display?Mathf.Sin(t*1.8f)*7:0,map==1?Mathf.Cos(t*3)*11:display?-4:0);
                for(int i=0;i<4;++i) {
                    float step=(i==0 || i==3?1:-1)*kick;
                    float lift=map==3?0:map==4?ride:map==1?hop:map==5?hover*.9f:Mathf.Max(0,step)*.103f;
                    var leg=joints[i];
                    leg.localScale=map==4?At(1,Mathf.Max(.55f,1+ride/LegHeight),1):V.one;
                    leg.localPosition=anchor[i]+V.up*lift;
                    float stride=map==3 || map==4?0:map==5?7:28;
                    if(map==0 && i==0 && wind) {
                        float paw=(t*3)%1;
                        leg.localPosition+=At(0,Mathf.Sin(paw*Mathf.PI)*.16f,.15f-.33f*paw);
                        step=2*paw-1;
                    }
                    leg.localRotation=Quaternion.Euler(step*stride,0,0);
                    if(wheels[i]) wheels[i].localRotation=Quaternion.Euler(t*(rush?1600:display?55:440),0,0);
                }
                if(map==0) {
                    plume.gameObject.SetActive(wind || rush);
                    float h=t*5%1;
                    plume.localScale=At(1+h*.45f,.36f+h,1);
                    plume.localPosition=At(0,.016f,rush?-.3f-h*.8f:.45f);
                } else if(map==1) {
                    rotor.localRotation=Quaternion.Euler(t*236,0,0);
                    trim.localScale=V.one*(1+.065f*Mathf.Sin(t*14));
                    trim.localRotation=Quaternion.Euler(0,t*82,0);
                } else if(map==2) {
                    trim.localPosition=V.up*(.026f*Mathf.Sin(t*5.6f));
                    float split=s.MaxHp>0?1-Mathf.Clamp01(s.Hp/(float)s.MaxHp):0;
                    for(int i=0;i<2;i++) {
                        shutters[i].localRotation=Quaternion.Euler(0,0,(i==0?1:-1)*(split*22+(dazed?16:0)));
                        jets[i].localScale=At(1,(rush || wind?2.3f:.93f)+Mathf.Sin(t*20+i)*.26f,1);
                    }
                } else if(map==3) {
                    trim.localRotation=Quaternion.Euler(Mathf.Sin(t*9)*(rush?16:6),0,Mathf.Sin(t*6)*8);
                    for(int i=0;i<2;i++) arms[i].localRotation=Quaternion.Euler(-26*load+(i==0?1:-1)*kick*11,0,0);
                } else if(map==4) {
                    rotor.localRotation=Quaternion.Euler(20,t*(rush?470:96),14);
                    trim.localRotation=Quaternion.Euler(0,-t*47,0);
                    if((s.Flags&128)!=0) Body.localScale=At(1.11f,.83f,1.06f);
                    else Body.localScale=At(1-spring*.31f,1+spring*.34f,1-spring*.31f);
                } else {
                    rotor.localRotation=Quaternion.Euler(9,t*63,14);
                    trim.localRotation=Quaternion.Euler(-9,-t*112,0);
                    for(int i=0;i<2;i++) {
                        float deploy=wind || rush?1:.28f+.23f*Mathf.Sin(t*2.8f);
                        arms[i].localRotation=Quaternion.Euler(-deploy*54,0,(i==0?-1:1)*(12+deploy*17));
                        shutters[i].localRotation=Quaternion.Euler(-14*(1-deploy),0,0);
                        jets[i].localRotation=Quaternion.Euler(-132,0,0);
                        jets[i].localScale=At(1,(rush?2.1f:1)+Mathf.Sin(t*23+i)*.19f,1);
                    }
                }
            }
        }
    }
}
