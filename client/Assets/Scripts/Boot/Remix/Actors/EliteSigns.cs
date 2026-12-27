using UnityEngine;
using V=UnityEngine.Vector3;
using static Ac.Remix.Art;

namespace Ac.Remix
{
    internal sealed partial class Flock
    {
        Transform aura;
        int variant;
        static readonly int[] Signal={0,0xffaf3d,0xff552e,0x73caff,0xe488ff,0x7fff96,0xffe640};
        void Trait(int id,float t)
        {
            if(variant!=id) {
                variant=id;
                if(aura) { aura.gameObject.SetActive(false); Object.Destroy(aura.gameObject); }
                if(id==0) return;
                aura=Put(body,Cached("Elite "+id,mesh=>Adornment(mesh,id)),default,false);
            }
            if(id==0 || !aura) return;
            aura.localPosition=V.up*(.033f*Mathf.Sin(4*t));
            if(id==5 || id==6) aura.localRotation=Quaternion.Euler(0,t*72,0);
        }
        static void Adornment(Art a,int id)
        {
            int c=Lit(Signal[id]);
            for(int s=-1;s<=1;s+=2) {
                switch(id) {
                    case 1:
                        for(int k=0;k<3;k++) {
                            var start=At(s*.43f,.2f,-.12f+k*.12f);
                            a.Beam(start,At(s*(1.07f-.1f*k),.67f+k*.12f,-.56f+k*.11f),.105f,.16f,c,.035f);
                        }
                        break;
                    case 2:
                        a.Round(At(s*.56f,.26f,-.09f),.31f,Ink);
                        a.Round(At(s*.62f,.28f,-.12f),.29f,c);
                        a.Tube(At(s*.62f,.46f,-.1f),At(s*.76f,1,-.23f),.17f,0,Lit(Gold));
                        break;
                    case 3:
                        for(int k=0;k<3;k++) {
                            a.Box(At(s*.59f,.07f-k*.12f,.24f-k*.27f),At(.37f,.69f,.32f),Steel,.064f,0,0,-s*18);
                            a.Box(At(s*.621f,.18f-k*.12f,.26f-k*.27f),At(.38f,.29f,.268f),c,.047f,0,0,-s*18);
                        }
                        break;
                    case 4:
                        a.Beam(At(0,.49f,0),At(s*.57f,.49f,0),.2f,.22f,Ink,.04f);
                        a.Box(At(s*.48f,.77f,0),At(.21f,.57f,.23f),s==1?Red:0x467eff,.028f);
                        a.Box(At(s*.48f,1.03f,0),At(.23f,.16f,.25f),c,.028f);
                        break;
                    case 5:
                        var p=At(s*.77f,.76f,0);
                        a.Box(p,At(.37f,.126f,.118f),c);
                        a.Box(p,At(.122f,.37f,.118f),c);
                        break;
                    case 6:
                        for(int j=0;j<2;++j) {
                            var u=Radius(j*90,s*.73f);
                            a.Tube(u+V.up*.43f,u+V.up*.88f,.12f,0,c,4);
                            a.Tube(u+V.up*.43f,u+V.up*.21f,.12f,0,Lit(0xff961a),4);
                        }
                        break;
                }
            }
            if(id>=5) a.Ring(V.up*.75f,.76f,.058f,c,24,true);
        }
    }
}
