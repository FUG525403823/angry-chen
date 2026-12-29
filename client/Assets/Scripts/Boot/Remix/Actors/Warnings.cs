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
                default:return 0xff4133;
            }
        }
        static Mesh GroundRing(int style)
        {
            int id=style/2;
            bool hit=(style&1)!=0;
            return Cached("Warning "+style,a=>{
                int col=Lit(WarningColor(id));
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
                danger[i].rotation=Quaternion.Euler(0,Clock*85,0);
                Incoming(i,h);
            }
        }
        void Incoming(int i,Threat h)
        {
            if(h.Delay==0 || h.Kind==8 || h.Kind==9) {
                if(incoming[i]) incoming[i].gameObject.SetActive(false);
                return;
            }
            if(!incoming[i]) incoming[i]=Put(arenaRoot,Cached("Falling telegraph",a=>{
                a.Tube(V.up*.57f,V.zero,.19f,.04f,Lit(Gold),6);
                a.Tube(V.up*.7f,V.up*.57f,.187f,.187f,Lit(Cream),6);
            }),default,false);
            incoming[i].gameObject.SetActive(true);
            incoming[i].position=XZ(h.At,.08f+h.Delay*.055f);
        }
    }
}
