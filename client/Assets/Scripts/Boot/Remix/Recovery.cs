using UnityEngine;
using static Ac.Remix.Art;
using V = UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class Overlay
    {
        void RecoveryHint(RemixGame g,Camera camera,ref string hint)
        {
            var s=g.Link.State;
            target.text="收集物资    "+s.Carried+" / 4";
            if (s.Picked!=15)
            {
                int k=g.ClosestCache();
                if(k<0) return;
                var node=Data.Maps[s.Map].Nodes[k+1];
                float d=V.Distance(g.Feet,XZ(node));
                int channel=g.Link.Me.Channel;
                hint=d<2.5f?"长按 E 搬取物资   "+(channel*100/Data.Hz)+"%":"找到发光补给箱   /   "+Mathf.CeilToInt(d)+" 米";
                Beacon(camera,node,"箱 "+(k+1));
                progressBar.Set(s.Carried/4f);
                boss.text="收齐后返回撤离区";
            }
            else
            {
                boss.text="撤离倒计时   "+TimeText(s.Required-s.Progress);
                hint=s.Contested?"等待其他队员到齐":"守住撤离区";
                if(V.Distance(XZ(s.Objective),g.Feet)>4.6f) {
                    Beacon(camera,s.Objective,"撤离");
                    hint="前往撤离区";
                }
                else beacon.text="";
            }
        }
    }
    internal sealed partial class RemixGame
    {
        readonly Transform[] caches=new Transform[4];
        public int ClosestCache()
        {
            var s=session.State;
            int k=-1;
            float best=10000;
            for(int j=0;j<4;++j) {
                if((s.Picked&(1<<j))!=0) continue;
                float d=V.Distance(feet,XZ(Data.Maps[s.Map].Nodes[j+1]));
                if(d<best){best=d;k=j;}
            }
            return k;
        }
        void DrawCaches(State s)
        {
            for(int i=0;i<4;++i)
            {
                bool visible=s.Goal==Goal.Evac && (s.Picked&(1<<i))==0;
                if(visible && !caches[i])
                    caches[i]=Put(arenaRoot,Cached("Emergency supplies",a=>{
                        a.Box(V.up*.54f,At(1.29f,.99f,.94f),0xf9ac1f,.081f);
                        a.Box(V.up*.86f,At(1.34f,.11f,1),Ink);
                        for(int j=-1;j<=1;j+=2)
                            a.Box(At(.36f*j,.54f,0),At(.12f,1.07f,1.01f),Ink,.026f);
                        a.Box(At(0,.6f,0),At(.42f,.38f,1),0x304657,.052f);
                        a.Box(At(0,.6f,0),At(.31f,.11f,1.02f),Lit(Mint));
                        a.Ring(V.up*.058f,2.5f,.082f,Lit(Gold),28,true);
                        a.Tube(V.up*1.54f,V.up*2.12f,.032f,.26f,Lit(Gold),4);
                        a.Tube(V.up*2.12f,V.up*2.7f,.26f,0,Lit(Cream),4);
                    }));
                if(!caches[i]) continue;
                caches[i].gameObject.SetActive(visible);
                if(visible)
                {
                    caches[i].position=XZ(Data.Maps[s.Map].Nodes[i+1]);
                    caches[i].rotation=Quaternion.Euler(0,Clock*45,0);
                }
            }
        }
    }
}
