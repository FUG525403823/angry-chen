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
                for(int k=0;k<16;k++) {
                    V P(int v)=>At(Mathf.Cos(v*Mathf.PI/8),Mathf.Sin(v*Mathf.PI/8),.22f)*.694f;
                    a.Tube(P(k),P(k+1),.068f,.068f,k%4==0?Lit(Cream):core,6);
                }
                a.Star(V.forward*.53f,.405f,Lit(Cream),4);
                a.Star(V.forward*.546f,.305f,core,4);
            });
            int type=map==0?0:map==2?1:map==5 && n<2?2:3;
            return Cached("Shield target "+type,a=>{
                int rim=Lit(0x42ceff), bright=Lit(0xffe24b);
                if(type==0) {
                    a.Tube(V.down*.44f,V.up*.06f,.34f,.29f,Gold);
                    a.Tube(V.up*.06f,At(0,.64f,.12f),.295f,.03f,Lit(0xfffb92));
                    a.Tube(V.down*.29f,V.down*.19f,.36f,.35f,rim);
                } else if(type==1 || type==2) {
                    a.Box(V.zero,At(.9f,1.05f,.94f),Steel,.18f);
                    a.Box(V.zero,At(.94f,.79f,.98f),type==1?0xe84c29:0x3068b4,.13f);
                    for(int i=-1;i<=1;i++)
                        a.Box(V.up*(i*.2f),At(.97f,.095f,1),type==1?bright:rim,.04f);
                } else {
                    a.Tube(V.back*.11f,V.forward*.11f,.38f,.38f,0x1e6bd9,12);
                    a.Star(V.back*.15f,.7f,bright);
                    a.Star(V.back*.17f,.32f,Lit(Cream));
                }
                a.Ring(V.down*.53f,.66f,.054f,rim,18,true);
            });
        }
        static Mesh BottleMesh() => Cached("Cryo flask",a=>{
            a.Tube(V.down*.34f,V.up*.28f,.22f,.22f,Steel,10);
            a.Tube(V.down*.24f,V.up*.2f,.23f,.23f,Lit(0x27bbff),10);
            a.Tube(V.up*.27f,V.up*.38f,.125f,.125f,Gold,8);
            for(int j=0;j<4;j++)
                a.Box(Radius(90*j,.23f),At(.08f,.32f,.028f),Lit(Cream),.012f,0,j*90);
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
                    if(!dots[k]) dots[k]=Put(arenaRoot,Cached("Arc dot",a=>a.Round(V.zero,.072f,Lit(Mint),6)),default,false);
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
                barrierHelp.text="破盾  ·  全身弱点  "+(s.Exposed/(float)Data.Hz).ToString("0.0")+" 秒    +弹药  +15 护盾";
                return;
            }
            if(s.Barrier<=0) return;
            var m=Data.Maps[s.Map];
            barrierBar.Set(s.Barrier/(float)s.BarrierMax,2);
            barrierHelp.text=Data.BossGuides[s.BossId][0]+"   /   "+Data.BossGuides[s.BossId][1]+"   ·   攻击本体也能削盾";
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
