using UnityEngine;
using static Ac.Remix.Art;
using V=UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class Flock
    {
        sealed partial class BossRig
        {
            int AlloyId => map==6?1:map==7?2:map==8?5:map==9?4:map==10?6:3;
            int Plate => Metallic(Boar.Metal[AlloyId]);
            int Polish => Metallic(Boar.Edge[AlloyId]);
            int Base => Metallic(Boar.Dark[AlloyId]);
            int Core => Lit(map==6?0xb1ffff:map==7?0xff4d2f:map==8?0xff9c18:
                            map==9?0xf275ff:map==10?0x93ffe2:0x5df6ff);
            void Greave(Art a)
            {
                a.Tube(V.up*.26f,V.down*.32f,.19f,.153f,Base,9);
                a.Tube(V.up*.064f,V.down*.187f,.24f,.207f,Plate,9);
                a.Tube(V.down*.125f,V.down*.189f,.232f,.239f,Polish,9);
                a.Box(At(0,-.041f,.19f),At(.173f,.213f,.086f),Base,.026f);
                a.Star(At(0,-.032f,.239f),.082f,Core,4);
                for(int s=-1;s<=1;s+=2) {
                    a.Box(At(s*.084f,-.315f,.052f),At(.16f,.224f,.39f),Coal,.038f,0,s*6);
                    a.Box(At(s*.084f,-.332f,.112f),At(.151f,.082f,.316f),Plate,.029f,0,s*6);
                }
            }
            void KingArmour(Art a)
            {
                float width=Shape.Radius*.49f;
                float height=Shape.HalfHeight*.49f;
                float depth=map==7?.735f:map==8?1.02f:.908f;
                a.Ball(V.zero,At(width,height,depth),Base,16,10);
                a.Ball(At(0,-.103f,.058f),At(width*.92f,height*.93f,depth*.99f),Plate,14,9);
                for(int i=0;i<3;++i) {
                    float size=1-i*.067f;
                    var p=At(0,.153f-i*.014f,.174f-.37f*i);
                    a.Ball(p,At(width*1.06f*size,height*.96f*size,.44f),Base,12,7);
                    a.Ball(p+At(0,.035f,-.028f),At(width*1.079f*size,height*.968f*size,.375f),Plate,12,7);
                    for(int j=-1;j<=1;j+=2) {
                        var rivet=p+At(j*width*1.062f*size,.02f,0);
                        a.Round(rivet,.094f,Base);
                        a.Round(rivet+V.right*j*.049f,.068f,Polish);
                        V axle=rivet+V.right*j*.107f;
                        a.Tube(axle,axle+V.right*j*.017f,.036f,.036f,Base,6);
                        a.Tube(axle+V.right*j*.015f,axle+V.right*j*.026f,.018f,.019f,Core,8);
                        a.Box(rivet+At(-j*.076f,.246f,0),At(.06f,.214f,.13f),Core,.018f,0,0,j*32);
                    }
                }
                SternPlate(a,depth);
                if(map==7) {
                    a.Ball(At(0,-.128f,.138f),At(.843f,.812f,.768f),Metallic(Gold),20,12);
                    a.Ring(V.down*.355f,.798f,.075f,Base,30);
                    for(int k=0;k<16;k++) a.Round(Radius(k*22.5f,.815f)-V.up*.37f,.055f,Lit(Cream));
                }
                if(map==8) for(int j=-1;j<=1;j+=2) for(int k=-1;k<=1;++k) {
                    var p=At(j*.56f,.44f,.29f*k);
                    a.Tube(p,p+At(j*.29f,.525f,-.24f),.15f,.014f,Coal,7);
                    a.Tube(p+At(j*.225f,.38f,-.177f),p+At(j*.29f,.54f,-.24f),.053f,.008f,Core,7);
                }
                if(map==9 || map==11) for(int j=-1;j<=1;j+=2) {
                    var p=At(j*.56f,.036f,-.48f);
                    a.Tube(p,p-V.forward*.57f,.27f,.234f,Coal);
                    a.Tube(p-V.forward*.37f,p-V.forward*.53f,.277f,.277f,Polish);
                    a.Tube(p-V.forward*.57f,p-V.forward*.613f,.173f,.15f,Core);
                }
                for(int j=-1;j<=1;j+=2) {
                    var p=At(j*.42f,.04f,.21f);
                    a.Beam(p,At(j*Shape.MountX*.5f,(Shape.MountY-Shape.Center)*.5f,Shape.MountZ*.5f),
                           .187f,.21f,Base,.029f);
                }
            }
            // The heraldic seal has a raised rim, distinct keeper screws
            // and three louvres. Its bracket enters the last overlapping plate.
            void SternPlate(Art a,float depth)
            {
                V p=At(0,.115f,-Mathf.Max(depth,.997f));
                a.Tube(p+V.forward*.21f,p+V.back*.023f,.384f,.319f,Base,8);
                a.Tube(p+V.back*.02f,p+V.back*.065f,.315f,.292f,Polish,8);
                a.Tube(p+V.back*.063f,p+V.back*.079f,.255f,.25f,Base,8);
                a.Tube(p+V.back*.077f,p+V.back*.087f,.196f,.19f,Plate,16);
                a.Star(p+V.back*.09f,.158f,Core,map==7?5:map==9?6:4);
                for(int i=0;i<4;i++) {
                    var q=p+Quaternion.AngleAxis(i*90+45,V.forward)*V.up*.272f;
                    a.Tube(q+V.back*.059f,q+V.back*.077f,.019f,.018f,Base,6);
                }
                a.Box(p+At(0,-.363f,.202f),At(.361f,.294f,.374f),Base,.055f,-21);
                for(int k=0;k<3;k++)
                    a.Box(p+At(0,-.349f-k*.066f,.047f*(k+1)),At(.456f-.061f*k,.043f,.196f),
                        k==0?Polish:Base,.012f,-21);
            }

            void KingMask(Art a)
            {
                Boar.Face(a,AlloyId,true);
                a.Ball(At(0,.267f,-.125f),At(.536f,.271f,.447f),Base,14,7);
                a.Ball(At(0,.321f,-.139f),At(.542f,.255f,.447f),Plate,14,8);
                for(int j=-1;j<=1;j+=2) {
                    a.Box(At(j*.22f,.281f,.336f),At(.461f,.126f,.19f),Polish,.036f,0,-j*14,j*17);
                    a.Box(At(j*.412f,.083f,.274f),At(.109f,.277f,.162f),Plate,.043f,0,-j*18,j*14);
                    if(map==8 || map==6)
                        a.Tube(At(j*.337f,.373f,.06f),At(j*.659f,.78f,-.39f),.129f,.01f,Polish);
                }
                a.Star(At(0,.367f,.443f),.126f,Core,4);
                if(map==7) {
                    a.Tube(V.up*.44f,V.up*.68f,.358f,.433f,Metallic(Gold),24);
                    a.Ring(V.up*.529f,.427f,.046f,Polish);
                    for(int k=0;k<8;k++) {
                        V q=Radius(k*45,.408f)+V.up*.658f;
                        a.Tube(q,q+V.up*(k%2==0?.324f:.21f),.143f,0,Gold,5);
                        a.Round(q+V.up*(k%2==0?.339f:.237f),.049f,Core);
                        var gem=Radius(k*45,.416f)+V.up*.593f;
                        a.Box(gem,At(.081f,.081f,.041f),Lacquer(k%2==0?0xe42332:0xff9731),.012f,0,k*45,45);
                    }
                } else if(map==10) {
                    for(int j=-1;j<=1;j+=2) for(int k=0;k<3;k++) {
                        var start=At(j*(.16f+k*.136f),.435f,0);
                        a.Tube(start,start+At(j*.26f,.613f-k*.14f,-.11f),.161f,.004f,k%2==0?Plate:Core,4);
                    }
                } else if(map==11 || map==9) {
                    a.Beam(At(0,.42f,-.08f),At(0,.804f,-.23f),.066f,.066f,Base);
                    a.Round(At(0,.805f,-.23f),.135f,Core);
                }
            }
            void Regalia(Art a,int j)
            {
                if(map==6) {
                    V Tusk(float u) => At(j*(.413f*Mathf.Sin(u*2.5f)-.266f+.046f*u),
                        -.233f+.75f*u*u,-.28f+.42f*Mathf.Sin(u*3));
                    a.Sweep(42,16,Tusk,t=>.014f+.179f*(1-t),
                        k=>C(k<9?Base:k==10 || k==12?Plate:k==23 || k==24?Core:Polish));
                } else if(map==7) {
                    a.Tube(V.back*.13f,V.forward*.13f,.264f,.264f,Gold,10);
                    a.Tube(V.forward*.13f,V.forward*.239f,.217f,.127f,Cherry,7);
                    a.Star(V.forward*.241f,.099f,Lit(Cream));
                } else if(map==8) {
                    a.Tube(V.down*.34f,V.up*.342f,.282f,.306f,Coal);
                    for(int k=-1;k<=1;k++) a.Tube(V.up*(k*.211f-.052f),V.up*(k*.211f+.03f),.302f,.303f,Core);
                    a.Tube(V.up*.311f,V.up*.391f,.346f,.346f,Base);
                    a.Tube(V.up*.37f,V.up*.774f,.27f,.015f,Core,7);
                } else if(map==9) {
                    a.Box(At(0,0,-.141f),At(.52f,.813f,.29f),Base,.106f);
                    for(int k=-1;k<=1;k+=2) {
                        var p=At(0,k*.265f,0);
                        a.Box(p,At(.489f,.284f,.506f),k<0?Red:Blue,.052f);
                        a.Box(p+V.forward*.26f,At(.468f,.269f,.145f),Polish,.036f);
                        a.Box(p+V.forward*.35f,At(.294f,.064f,.037f),Core,.008f);
                    }
                } else if(map==10) {
                    a.Tube(V.back*.19f,V.forward*.116f,.401f,.418f,Base,6);
                    a.Tube(V.forward*.108f,V.forward*.157f,.363f,.361f,Polish,6);
                    a.Tube(V.forward*.157f,V.forward*.238f,.316f,.119f,Plate,6);
                    a.Star(V.forward*.241f,.151f,Core,4);
                    for(int k=0;k<6;k++) {
                        var slot=Quaternion.AngleAxis(k*60,V.forward)*V.up*.317f;
                        a.Tube(slot+V.forward*.132f,slot+V.forward*.18f,.022f,.018f,Base,8);
                    }
                } else {
                    a.Box(V.zero,At(.56f,.504f,.641f),Base,.105f);
                    a.Box(V.up*.076f,At(.59f,.435f,.605f),Plate,.089f);
                    for(int k=-1;k<=1;++k) a.Box(At(0,.135f*k,.327f),At(.39f,.052f,.053f),Core,.013f);
                    for(int k=0;k<3;k++) {
                        var p=At(j*.15f,.24f,-.153f*k);
                        a.Tube(p,p+At(j*(.4f-.08f*k),.456f,-.67f),.085f,0,Polish,5);
                    }
                }
            }
            void Crest(Art a)
            {
                if(map==6) {
                    for(int i=-2;i<=2;i++) a.Box(At(0,.298f,.146f*i),At(.131f,.55f,.177f),Cherry,.047f,-i*14);
                } else if(map==7 || map==11) {
                    float r=map==7?1.16f:.936f;
                    a.Ring(V.zero,r,.038f,Core,42,true);
                    for(int i=0;i<8;i++) {
                        V p=Radius(i*45,r);
                        if(map==7) {
                            var u=p.normalized;
                            a.Tube(p-u*.048f,p+u*.048f,.161f,.161f,Metallic(Gold),24);
                            a.Tube(p+u*.048f,p+u*.057f,.119f,.119f,Polish,24);
                            a.Tube(p+u*.056f,p+u*.062f,.09f,.09f,Brass,16);
                            a.Box(p+u*.065f,At(.078f,.078f,.011f),Ink,.003f,0,i*45);
                        } else a.Round(p,i%2==0?.12f:.063f,i%2==0?Core:Polish);
                    }
                } else if(map==8) {
                    for(int i=-2;i<=2;++i) a.Tube(At(.12f*i,0,0),At(.17f*i,.56f-Mathf.Abs(i)*.08f,-.16f),.12f,.002f,Ember);
                } else {
                    for(int i=0;i<12;i++) {
                        var dir=Radius(i*30,1);
                        a.Tube(dir*.41f,dir*(i%2==0?.914f:.695f),.087f,.009f,i%2==0?Core:Polish,5);
                    }
                }
            }
            void DriveKing(Sheep s,float t,bool display,bool wind,bool dazed,float kick)
            {
                bool rush=s.Intent==Intent.Rush;
                float heat=s.MaxHp>0 && s.Hp*2<s.MaxHp?1.6f:1;
                float load=wind?1-Mathf.Clamp01(s.Timer/53f):0;
                float bob=map==11?.1f*Mathf.Sin(t*3):.058f*Mathf.Abs(kick);
                float swing=wind?Mathf.Sin(load*Mathf.PI):0;
                Body.localPosition=V.up*(Shape.Center*.5f+bob-.077f*load);
                Body.localRotation=Quaternion.Euler(dazed?14:load*13+kick*2,
                    map==7?swing*350:map==6?Mathf.Sin(load*9)*24:0,dazed?Mathf.Sin(t*7)*14:kick*2);
                Head.localRotation=Quaternion.Euler(load*16+kick*4,display?Mathf.Sin(t*1.6f)*6:0,dazed?15:0);
                for(int i=0;i<4;i++) {
                    float f=(i==0 || i==3?1:-1)*kick;
                    joints[i].localPosition=anchor[i]+V.up*(map==11?bob+.25f:Mathf.Max(f,0)*.131f);
                    joints[i].localRotation=Quaternion.Euler(f*(rush?43:28),0,0);
                }
                for(int i=0;i<2;i++) {
                    int j=i==0?-1:1;
                    arms[i].localRotation=Quaternion.Euler(map==9?-load*34:0,map==6?j*swing*44:0,
                        map==10?t*114*j:map==9?j*Mathf.Sin(t*3)*17:-j*load*12);
                }
                rotor.localRotation=map==6?Quaternion.Euler(-16+kick*8,0,0):
                    Quaternion.Euler(map==11?16:0,t*(rush?232:67)*heat,map==7?8:0);
                if(map==8) rotor.localScale=At(1,1+.29f*Mathf.Sin(t*16)*heat,1);
            }
        }
    }
}
