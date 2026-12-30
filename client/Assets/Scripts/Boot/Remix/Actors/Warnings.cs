using UnityEngine;
using static Ac.Remix.Art;
using V=UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class RemixGame
    {
        readonly Transform[] missiles=new Transform[8], incoming=new Transform[28];
        readonly V[] firedFrom=new V[8], aimAt=new V[8];
        readonly float[] firedAt=new float[8];
        readonly int[] warningStyle=new int[28];
        int missileCursor;
        void LaunchGlob(Effect e)
        {
            int i=missileCursor++%missiles.Length;
            if(!missiles[i]) missiles[i]=Put(arenaRoot,Cached("Acid glob",a=>{
                a.Round(V.zero,.22f,0x9029d3);
                a.Round(V.up*.06f,.166f,Lit(Mint));
                a.Round(At(.18f,-.02f,.12f),.072f,Lit(0xeab0ff));
            }),default,false);
            firedFrom[i]=XZ(e.At,1.76f);aimAt[i]=XZ(e.Dest,.08f);
            missiles[i].position=firedFrom[i];
            firedAt[i]=Clock;
            missiles[i].gameObject.SetActive(true);
        }
        static int WarningColor(int id)
        {
            switch(id) {
                case 8:return 0xe782ff;
                case 11:return 0xffdc43;
                case 12:case 13:case 18:return 0x59f1ff;
                case 15:return 0xadff52;
                case 16:return 0xff9c3d;
                case 19:return 0xff425c;
                default:return 0xff4133;
            }
        }
        static Mesh GroundRing(int style)
        {
            int id=style/2;
            bool hit=(style&1)!=0;
            return Cached("Warning "+style,a=>{
                int col=Lit(WarningColor(id));
                if(id==19) {
                    // Adjacent capsules share a heading. Join them into one
                    // lane and keep the two edges fixed through the flash.
                    for(int j=-1;j<=1;j+=2) {
                        a.Box(At(j*.9f,0,0),At(.072f,.037f,1.87f),col);
                        a.Beam(At(j*.29f,0,-.35f),At(0,0,.05f),.067f,.024f,Lit(Gold));
                        if(hit) a.Box(At(.11f*j,.77f,0),At(.18f,.156f,1.96f),col);
                    }
                    a.Box(At(0,hit?.78f:.013f,0),At(.09f,.093f,1.98f),Lit(Cream));
                    return;
                }
                if(id==18 && hit) for(int j=0;j<7;j++) {
                    V corner=Radius(51*j,.58f)+V.up*.63f;
                    a.Beam(V.up*.23f,corner,.052f,.045f,col);
                    a.Beam(corner,Radius(j*51+13,.955f),.051f,.051f,Lit(Cream));
                }
                if(id==16) for(int j=0;j<10;j++) {
                    V p=Radius(36*j,.612f);
                    a.Tube(p,p*(hit?1.24f:1.04f)+V.up*(hit?.81f:.11f),.109f,.02f,0x9f503c,6);
                }
                a.Ring(V.zero,1,hit?.095f:.048f,col,40);
                a.Ring(V.up*.005f,.91f,.043f,Lit(hit?Cream:Gold),24,true);
                if(hit) {
                    for(int j=0;j<7;j++) {
                        var p=Radius(j*137,.18f+j*.098f);
                        if(id==8 || id==15) a.Ball(p,At(.228f,.045f,.194f),col,7,4);
                        else a.Tube(p,p+V.up*(.1f+j*.034f),.069f,0,col,5);
                    }
                } else for(int j=0;j<4;j++) {
                    var p=Radius(j*90,.69f);
                    a.Beam(p+Radius(j*90-30,.16f),p,.032f,.023f,col);
                    a.Beam(p+Radius(j*90+30,.16f),p,.032f,.023f,col);
                }
            });
        }
        void DrawWarnings(State s)
        {
            for(int i=0;i<missiles.Length;i++) {
                var t=missiles[i];
                if(!t || !t.gameObject.activeSelf) continue;
                float u=(Clock-firedAt[i])*(Data.Hz/57f);
                if(u>=1) {t.gameObject.SetActive(false);continue;}
                t.position=V.Lerp(firedFrom[i],aimAt[i],u)+V.up*(12*u*(1-u));
                t.rotation=Quaternion.Euler(Clock*273,0,Clock*120);
            }
            for(int i=0;i<danger.Length;++i) {
                if(i>=s.Count) {
                    if(danger[i]) danger[i].gameObject.SetActive(false);
                    if(incoming[i]) incoming[i].gameObject.SetActive(false);
                    continue;
                }
                var h=s.Threats[i];
                int style=h.Kind*2+(h.Delay==0?1:0);
                if(!danger[i]) danger[i]=Put(arenaRoot,GroundRing(style),default,false);
                else if(warningStyle[i]!=style) danger[i].GetComponent<MeshFilter>().sharedMesh=GroundRing(style);
                warningStyle[i]=style;
                danger[i].gameObject.SetActive(true);
                danger[i].position=XZ(h.At,.053f);
                danger[i].localScale=V.one*h.Radius;
                danger[i].rotation=Quaternion.Euler(0,h.Kind==19?h.Heading:Clock*85,0);
                Incoming(i,h);
            }
        }
        readonly int[] payloadKind=new int[28];
        static Mesh Payload(int kind) => Cached("Payload "+kind,a=>{
            if(kind==13) {
                // A mirror image has the boar silhouette, but no crown marker.
                Boar.Face(a,6,true);
                Boar.Eyes(a,true);
                a.Ball(At(0,-.05f,-.58f),At(.69f,.61f,.84f),0x6385ee);
                for(int k=0;k<3;k++) a.Ring(At(0,k*.19f-.23f,-.4f),.75f-k*.07f,.027f,Lit(Mint),20,true);
            } else if(kind==11) {
                a.Tube(V.back*.076f,V.forward*.076f,.49f,.49f,Gold,16);
                for(int j=-1;j<=1;j+=2) {
                    a.Tube(V.forward*.075f*j,V.forward*.082f*j,.408f,.408f,Lit(0xffd72e),14);
                    a.Star(V.forward*.087f*j,.341f,0xb96913);
                }
            } else if(kind==3) {
                a.Box(V.zero,At(1.41f,.8f,1.6f),Steel,.12f);
                a.Box(V.up*.3f,At(1.49f,.144f,1.7f),Red,.058f);
                for(int j=-1;j<=1;j+=2) {
                    a.Box(At(j*.414f,0,.8f),At(.343f,.245f,.084f),Lit(Cream),.025f);
                    a.Round(At(j*.43f,.47f,0),.373f,j<0?Red:Gold);
                }
            } else if(kind==2) {
                a.Round(V.zero,.46f,0xff5728);
                for(int j=-1;j<=1;++j) a.Tube(At(j*.264f,0,0),At(.093f*j,1.05f-Mathf.Abs(j)*.43f,0),.191f,.017f,Lit(Gold),7);
            } else if(kind==12) {
                for(int j=0;j<3;j++) a.Ring(V.up*(.14f*j),1-.15f*j,.03f,Lit(0x5adfff),32,true);
            } else {
                a.Tube(V.up*.57f,V.zero,.19f,.04f,Lit(Gold),6);
                a.Tube(V.up*.7f,V.up*.57f,.187f,.187f,Lit(Cream),6);
            }
        });
        void Incoming(int i,Threat h)
        {
            bool actor=h.Kind==2 || h.Kind==3 || h.Kind==11 || h.Kind==12 || h.Kind==13;
            if(!actor && (h.Delay==0 || h.Kind==8 || h.Kind==9 || h.Kind>=18)) {
                if(incoming[i]) incoming[i].gameObject.SetActive(false);
                return;
            }
            int kind=actor?h.Kind:0;
            if(!incoming[i]) incoming[i]=Put(arenaRoot,Payload(kind),default,false);
            else if(kind!=payloadKind[i]) incoming[i].GetComponent<MeshFilter>().sharedMesh=Payload(kind);
            payloadKind[i]=kind;
            var t=incoming[i]; t.gameObject.SetActive(true);
            t.position=XZ(h.At,kind==13?1.59f:kind==12?.037f:actor?.69f:.08f+h.Delay*.055f);
            t.rotation=Quaternion.Euler(0,kind==11?Clock*306:kind==12?Clock*145:h.Heading,0);
            t.localScale=V.one*(kind==13?2.07f:kind==12?h.Radius*(1-Clock*1.7f%1)*.9f:1);
        }
    }
}
