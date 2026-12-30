using UnityEngine;
using static Ac.Remix.Art;
using V = UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class RemixGame
    {
        readonly Transform[] weak=new Transform[4], flights=new Transform[4], bottles=new Transform[2];
        readonly Transform[] dots=new Transform[25], guards=new Transform[2];
        Transform bottle;
        int shieldMap=-1;
        static void HideAll(Transform[] items) {
            foreach(var t in items) if(t) t.gameObject.SetActive(false);
        }
        static void ClearParts(Transform[] items) {
            for(int i=0;i<items.Length;i++) {
                if(items[i]) Destroy(items[i].gameObject);
                items[i]=null;
            }
        }
        public static Mesh PartMesh(int map,int n)
        {
            if(map>=6 && (map!=11 || n<2)) return Cached("Royal weak point "+map,a=>{
                int core=Lit(map==7?0xff4361:map==8?0xffb433:map==9?0xeb89ff:0x5cf4ff);
                V Orbit(float t) => At(Mathf.Cos(t*Mathf.PI*2),Mathf.Sin(t*Mathf.PI*2),0);
                a.Sweep(48,8,t=>Orbit(t)*.636f,t=>.072f,k=>C(Metallic(0x223153)),true);
                a.Sweep(48,8,t=>Orbit(t)*.636f+V.back*.068f,t=>.044f,
                    k=>C(k%12<2?Lit(Cream):core),true);
                for(int i=0;i<4;i++) {
                    var axis=Orbit(i*.25f);
                    a.Tube(axis*.593f,axis*.467f,.093f,.022f,Metallic(Gold),12);
                    a.Round(axis*.643f+V.back*.107f,.062f,Lit(Cream),9);
                }
                a.Star(V.back*.062f,.419f,Lit(Cream),4);
                a.Star(V.back*.074f,.327f,core,4);
                a.Ball(V.back*.091f,At(.104f,.104f,.061f),Lit(Cream));
            });
            int type=map==0?0:map==2?1:map==5 && n<2?2:3;
            return Cached("Shield target "+type,a=>{
                int rim=Lit(0x42ceff), bright=Lit(0xffe24b);
                if(type==0) {
                    a.Tube(V.down*.44f,V.up*.06f,.34f,.29f,Metallic(Gold),24);
                    a.Tube(V.up*.06f,At(0,.64f,.12f),.295f,.012f,Lit(0xfffb92),24);
                    a.Tube(V.down*.36f,V.down*.13f,.376f,.35f,Metallic(Ink),24);
                    a.Tube(V.down*.29f,V.down*.19f,.38f,.369f,rim,24);
                    for(int i=0;i<8;i++) a.Round(Radius(i*45,.365f)-V.up*.245f,.044f,Metallic(Cream));
                } else if(type==1 || type==2) {
                    a.Box(V.zero,At(.9f,1.05f,.94f),Metallic(Steel),.18f);
                    a.Box(V.zero,At(.94f,.79f,.98f),Lacquer(type==1?0xe84c29:0x3068b4),.13f);
                    for(int s=-1;s<=1;s+=2) {
                        a.Box(At(.34f*s,0,-.466f),At(.112f,.79f,.126f),Metallic(Ink),.032f);
                        for(int j=-1;j<=1;j+=2)
                            a.Tube(At(.34f*s,.318f*j,-.521f),At(.34f*s,.318f*j,-.546f),.038f,.036f,Metallic(Cream),6);
                    }
                    for(int i=-1;i<=1;i++)
                        a.Box(V.up*(i*.2f),At(.97f,.095f,1),type==1?bright:rim,.04f);
                } else {
                    a.Tube(V.back*.11f,V.forward*.11f,.45f,.45f,Lacquer(0x1e6bd9),24);
                    a.Sweep(32,6,t=>Quaternion.AngleAxis(t*360,V.forward)*V.up*.449f+V.back*.09f,
                        t=>.045f,j=>C(j%8==0?Lit(Cream):rim),true);
                    a.Star(V.back*.15f,.7f,bright);
                    a.Star(V.back*.17f,.32f,Lit(Cream));
                }
                a.Ring(V.down*.53f,.66f,.054f,rim,18,true);
            });
        }
        static Mesh BottleMesh() => Cached("Cryo flask",a=>{
            int alloy=Metallic(0x94b6cf), dark=Metallic(0x243354), cold=Lit(0x79f8ff);
            void Band(float low,float high,float r,float top,int col) =>
                a.Tube(V.up*low,V.up*high,r,top,col,28);
            Band(-.337f,-.283f,.189f,.241f,alloy);
            Band(-.283f,.219f,.221f,.221f,Lacquer(0x079bfa));
            Band(-.317f,-.244f,.236f,.244f,dark);
            Band(-.253f,-.227f,.244f,.23f,cold);
            Band(.172f,.208f,.231f,.244f,cold);
            Band(.208f,.255f,.244f,.234f,dark);
            Band(.255f,.297f,.235f,.152f,alloy);
            Band(.296f,.324f,.137f,.137f,dark);
            Band(.324f,.379f,.151f,.151f,Metallic(Gold));
            Band(.379f,.386f,.114f,.104f,dark);
            Band(.386f,.394f,.076f,.062f,cold);
            for(int j=0;j<12;j++)
                a.Box(Radius(j*30,.151f)+V.up*.349f,At(.031f,.047f,.012f),Metallic(0xcb7119),.003f,0,j*30);
            for(int j=0;j<4;j++) {
                V d=Radius(j*90+45,1);
                a.Box(d*.221f-V.up*.029f,At(.055f,.419f,.033f),alloy,.011f,0,j*90+45);
                a.Box(d*.239f-V.up*.029f,At(.017f,.312f,.006f),Lit(Cream),0,0,j*90+45);
                for(int i=0;i<2;i++) a.Round(d*.241f+V.up*(i==0?-.279f:.23f),.015f,alloy);
                // A six-spoke cryo seal with forked tips on each face.
                V n=Radius(j*90,1), p=n*.223f-V.up*.023f;
                a.Tube(p-n*.024f,p,.14f,.132f,dark,24);
                for(int k=0;k<6;k++) {
                    V axis=Quaternion.AngleAxis(k*60,n)*V.up;
                    V side=V.Cross(axis,n);
                    a.Beam(p,p+axis*.112f,.019f,.019f,cold);
                    for(int s=-1;s<=1;s+=2)
                        a.Beam(p+axis*.059f,p+axis*.091f+side*(s*.03f),.013f,.013f,Lit(Cream));
                }
            }
        });
        void DrawBarrier(State s)
        {
            if(shieldMap!=s.BossId) {
                shieldMap=s.BossId; ClearParts(weak); ClearParts(guards);
            }
            if(bottle) bottle.gameObject.SetActive(false);
            HideAll(dots);
            if(s.Barrier<=0) {
                HideAll(weak); HideAll(flights); HideAll(bottles); HideAll(guards);
                return;
            }
            for(int i=0;i<4;i++) {
                if(s.Parts[i]==0) { if(weak[i]) weak[i].gameObject.SetActive(false); }
                else {
                    if(!weak[i]) weak[i]=Put(arenaRoot,PartMesh(s.BossId,i),default,false);
                    var t=weak[i]; t.gameObject.SetActive(true);
                    t.position=XZ(s.Nodes[i],s.NodeY[i]);
                    t.rotation=view.transform.rotation*Quaternion.Euler(0,0,s.BossId==0?(i==0?16:-16):Mathf.Sin(Clock*4)*12);
                    t.localScale=V.one*(Data.BossShapes[s.BossId].PartRadius/.68f)*(.96f+.04f*Mathf.Sin(Clock*9));
                }
                if(s.Flights[i]==0) { if(flights[i]) flights[i].gameObject.SetActive(false); }
                else {
                    if(!flights[i]) flights[i]=Put(arenaRoot,BottleMesh());
                    flights[i].gameObject.SetActive(true);
                    flights[i].position=XZ(s.Cans[i],s.CanY[i]);
                    flights[i].rotation=Quaternion.Euler(Clock*490,0,20);
                }
            }
            int count=0;
            var herd=session.Herd;
            for(int i=0;i<herd.Count && count<2;i++) {
                var guard=herd.Rows[i];
                if((guard.Flags&32)==0) continue;
                bool drum=s.BossId==1 || s.BossId==7;
                if(!guards[count]) guards[count]=Put(arenaRoot,Cached(drum?"Drummer":"Battery",a=>{
                    if(drum) {
                        a.Tube(V.down*.19f,V.up*.19f,.33f,.33f,Red,12);
                        a.Tube(V.up*.18f,V.up*.21f,.35f,.35f,Lit(Cream),12);
                        a.Ring(V.up*.22f,.34f,.07f,Lit(Gold));
                        for(int j=-1;j<=1;j+=2) a.Beam(At(.29f*j,.44f,0),At(-.1f*j,.24f,0),.045f,.045f,Gold);
                    } else {
                        a.Box(V.zero,At(.47f,.62f,.33f),Steel,.06f);
                        a.Box(V.up*.33f,At(.19f,.11f,.19f),Gold,.02f);
                        for(int j=-1;j<=1;j++) a.Box(V.up*.15f*j,At(.39f,.11f,.36f),Lit(Mint),.03f);
                    }
                }));
                var t=guards[count++];
                t.gameObject.SetActive(true); t.position=XZ(guard.At,guard.Radius*2.6f+.44f);
                t.rotation=Quaternion.Euler(18,Clock*66,0);
            }
            for(;count<2;count++) if(guards[count]) guards[count].gameObject.SetActive(false);
            if(s.BossId!=2 && s.BossId!=3 && s.BossId!=8) { HideAll(bottles); return; }
            for(int i=0;i<2;i++) {
                if(!bottles[i]) {
                    bottles[i]=Put(arenaRoot,BottleMesh());
                    Put(bottles[i],Cached("Can beacon",a=>{
                        a.Ring(V.down*.52f,1,.09f,Lit(0x59dfff));
                        a.Tube(V.up*1.37f,V.up*.75f,.21f,0,Lit(Cream),5);
                    }),default,false);
                }
                bottles[i].position=XZ(Data.Maps[s.Map].Nodes[i+2],.58f);
                bottles[i].gameObject.SetActive(s.CanLocks[i]==0);
            }
            if(!s.Carrying || page!=Page.Battle) return;
            var cam=view.transform;
            if(!bottle) bottle=Put(arenaRoot,BottleMesh(),default,false);
            bottle.gameObject.SetActive(true);
            bottle.localScale=V.one*.57f;
            bottle.position=cam.TransformPoint(At(.26f,-.23f,.55f));
            bottle.rotation=cam.rotation*Quaternion.Euler(16,0,-27);
            // Match the 50 Hz semi-implicit integration on the host, including cover.
            V point=feet+V.up*(1.55f+session.Me.Height);
            V v=Quaternion.Euler(-Mathf.Clamp(pose.Pitch,-60,60),pose.Yaw,0)*V.forward*20+V.up*5;
            for(int tick=1;tick<=100;tick++) {
                v.y-=16f/Data.Hz; point+=v/Data.Hz;
                bool stop=point.y<=.12f || Mathf.Max(Mathf.Abs(point.x),Mathf.Abs(point.z))>=Data.Maps[s.Map].Limit;
                foreach(var box in Data.Maps[s.Map].Boxes)
                    if(point.y<=box.H+.12f && Mathf.Abs(point.x-box.X)<box.W+.12f && Mathf.Abs(point.z-box.Z)<box.D+.12f) stop=true;
                for(int j=0;j<herd.Count;j++) if(herd.Rows[j].Breed==Breed.Boss &&
                    point.y<=3.7f && (XZ(herd.Rows[j].At,point.y)-point).sqrMagnitude<=3.61f) stop=true;
                if(stop || tick%4==0) {
                    int k=(tick-1)/4;
                    if(!dots[k]) dots[k]=Put(arenaRoot,Cached("Arc dot",a=>a.Round(V.zero,.072f,Lit(Mint),8)),default,false);
                    dots[k].gameObject.SetActive(true);
                    dots[k].position=point;
                    dots[k].localScale=V.one*(stop?2.7f:1);
                }
                if(stop) break;
            }
        }
    }
    internal sealed partial class Overlay
    {
        void ShieldHint(RemixGame g,Camera cam,ref string hint)
        {
            var s=g.Link.State;
            barrierBar.gameObject.SetActive(s.Barrier>0);
            barrierHelp.text="";
            if(s.Exposed>0) {
                barrierHelp.text="破盾   "+(s.Exposed/(float)Data.Hz).ToString("0.0");
                return;
            }
            if(s.Barrier<=0) return;
            var m=Data.Maps[s.Map];
            barrierBar.Set(s.Barrier/(float)s.BarrierMax,2);
            barrierHelp.text="盾   "+Mathf.CeilToInt(s.Barrier*100f/s.BarrierMax)+"%";
            if(s.BossId!=2 && s.BossId!=3 && s.BossId!=8) return;
            string item=s.Map==2?"冷却罐":"冷冻罐";
            if(s.Carrying) { hint=g.Key(Bind.Shoot)+"   投掷"+item; return; }
            int nearest=-1;float d=float.MaxValue;
            for(int i=0;i<2;i++) {
                float gap=V.Distance(g.Feet,XZ(m.Nodes[i+2]));
                if(s.CanLocks[i]!=0 || gap>=d) continue;
                d=gap; nearest=i;
            }
            if(nearest<0) { hint=item+"补充中"; return; }
            if(d<=2.5f) hint=g.Key(Bind.Use)+"   拾取"+item;
            else Beacon(cam,m.Nodes[nearest+2],item+" "+Mathf.CeilToInt(d)+"m");
        }
    }
}
