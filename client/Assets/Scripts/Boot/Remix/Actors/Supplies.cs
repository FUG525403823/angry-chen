using UnityEngine;
using static Ac.Remix.Art;
using V = UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class RemixGame
    {
        static readonly string[] SupplyNames={"","小型弹药包","大型弹药包","补给站已补充弹药","弱点三杀  ·  主武器备弹提升"};
        float supplyUntil;
        string supplyMessage;
        readonly Transform[] lockers=new Transform[2], drops=new Transform[24];
        static Mesh AmmoCase(bool locker,bool ready)
        {
            string id=locker?(ready?"Armory online":"Armory empty"):"Ammo box";
            return Cached(id,a=>{
                int light=ready?Lit(Mint):Steel;
                if(locker) {
                    a.Ring(V.up*.045f,2.45f,.078f,light,36,true);
                    a.Tube(V.zero,V.up*.13f,.93f,.84f,Metallic(Ink),16);
                    a.Tube(V.up*.085f,V.up*.121f,.884f,.872f,light,16);
                    a.Box(V.up*.54f,At(1.15f,.94f,.76f),Metallic(Steel),.09f);
                    for(int s=-1;s<=1;s+=2) {
                        a.Box(At(0,.53f,s*.377f),At(.84f,.54f,.07f),Ink,.034f);
                        for(int j=-2;j<=2;j++)
                            a.Box(At(j*.135f,.529f,s*.416f),At(.074f,.306f,.022f),
                                ready?light:Metallic(Steel),.006f,0,0,-16);
                    }
                    a.Box(V.up*.9f,At(1.21f,.09f,.8f),light,.02f);
                    a.Tube(V.up,V.up*2.25f,.06f,.05f,Ink,8);
                    a.Tube(V.up*2.25f,V.up*2.59f,.145f,.13f,light,16);
                    a.Tube(V.up*2.59f,V.up*2.64f,.147f,.114f,Metallic(Ink),16);
                }
                V center=V.up*(locker?1.31f:.3f);
                a.Box(center,At(1.02f,.48f,.6f),Lacquer(0x202b41),.06f);
                a.Box(center-V.up*.191f,At(1.036f,.062f,.618f),Metallic(Steel),.016f);
                if(!locker) {
                    a.Box(center+V.up*.339f,At(.41f,.059f,.074f),Metallic(Steel),.019f);
                    for(int j=-1;j<=1;j+=2)
                        a.Box(center+At(j*.172f,.289f,0),At(.062f,.101f,.074f),Metallic(Steel),.014f);
                }
                a.Box(center+V.up*.21f,At(1.06f,.1f,.65f),light,.015f);
                for(int side=-1;side<=1;side+=2) {
                    a.Box(center+V.right*side*.36f,At(.084f,.53f,.669f),Metallic(Steel),.012f);
                    for(int j=-1;j<=1;j+=2)
                        a.Box(center+At(side*.36f,.089f,.345f*j),At(.142f,.147f,.04f),Metallic(Gold),.012f);
                    for(int j=-1;j<=1;++j) {
                        V round=center+At(.138f*j,-.12f,side*.306f);
                        a.Tube(round,round+V.up*.17f,.049f,.049f,Metallic(Gold),10);
                        a.Tube(round+V.up*.17f,round+V.up*.245f,.049f,0,Lit(Cream),10);
                    }
                }
                if(!locker) a.Ring(V.up*.018f,.76f,.052f,light,20,true);
            });
        }
        void DrawSupplies(State s)
        {
            for(int i=0;i<2;i++) {
                var mesh=AmmoCase(true,s.StationLock[i]==0);
                if(!lockers[i]) lockers[i]=Put(arenaRoot,mesh);
                var locker=lockers[i];
                if(locker.name!=mesh.name) {
                    locker.GetComponent<MeshFilter>().sharedMesh=mesh;
                    locker.name=mesh.name;
                }
                locker.position=XZ(Data.Maps[s.Map].Stations[i]);
            }
            if(session.Me.Role==2) { HideAll(drops);return; }
            for(int i=0;i<drops.Length;++i) {
                if(i>=s.PackCount) { if(drops[i]) drops[i].gameObject.SetActive(false); continue; }
                if(!drops[i]) drops[i]=Put(arenaRoot,AmmoCase(false,true));
                var pack=s.Packs[i];
                var t=drops[i];
                t.gameObject.SetActive(true);
                t.position=XZ(pack.At,.06f+.04f*Mathf.Sin(Clock*4));
                t.localScale=V.one*(pack.Large?1.14f:.75f);
                t.rotation=Quaternion.Euler(0,Clock*56,0);
            }
        }
        static string GadgetStat(int id) => id==1?"护盾":id==2?"生命":"怒气";
        public static string GadgetSummary(int id)
        {
            int n=Data.GadgetAmounts[id-1];
            return id<=3?GadgetStat(id)+" +"+n:id==4?"免伤 "+n+" 秒":
                id==5?"工具冷却 −"+n+" 秒":Data.PulseMeters+" 米群伤";
        }
        public static string GadgetDescription(int id)
        {
            int n=Data.GadgetAmounts[id-1];
            return id<=3?"立即恢复 "+n+" 点"+GadgetStat(id):id==4?"接下来 "+n+" 秒免受伤害":
                id==5?"工具冷却最多缩短 "+n+" 秒":Data.PulseMeters+" 米内可见小怪  ·  基础伤害 "+n;
        }
        void GadgetFeedback(Effect e)
        {
            int id=e.Flags-4;
            if(e.Amount>0) {
                combatLight.Gadget(e,id,e.Slot==session.Slot);
                ObserveAbility(e);
            }
            if(e.Slot!=session.Slot) return;
            string detail=id<=3?GadgetStat(id)+" +"+e.Amount:id==4?"免伤 "+e.Amount+" 秒":
                id==5?"工具冷却缩短 "+(e.Amount/(float)Data.Hz).ToString("0.##")+" 秒":
                e.Amount>0?"命中 "+e.Amount+" 个目标":"附近无可命中目标，未消耗";
            supplyUntil=Clock+1.7f;
            supplyMessage=Data.GadgetNames[id-1]+"   ·   "+detail;
        }
        void ActivateGadget()
        {
            var p=session.Me;
            int id=p.Kit.Gadget;
            if(id==0) return;
            var s=session.State;
            string why=s.GadgetUses==0?"道具已用完，下局补满":s.GadgetLock>0?"道具冷却中":
                id==1 && p.Shield>=100?"护盾已满":id==2 && p.Hp>=p.MaxHp?"生命已满":
                id==3 && p.Fury>0?"狂暴中无法充能":id==3 && p.Rage>=100?"怒气已满":
                id==4 && p.Immune>=Data.GadgetAmounts[3]*Data.Hz?"免伤已生效":
                id==5 && p.ToolLock==0?"工具已就绪":"";
            if(why.Length==0) { Press(Op.Gadget);return; }
            supplyUntil=Clock+1.4f;
            supplyMessage=why;
        }
        public string SupplyHint()
        {
            if(Clock<supplyUntil) return supplyMessage;
            if(session.Me.Role==2) return "";
            var state=session.State;
            for(int i=0;i<2;i++) {
                if((XZ(Data.Maps[state.Map].Stations[i])-feet).sqrMagnitude>6.25f) continue;
                int ticks=state.StationLock[i];
                return ticks>0?"补给站   "+Mathf.CeilToInt(ticks/(float)Data.Hz)+" 秒":Key(Bind.Use)+"   补充弹药";
            }
            return "";
        }
    }
}
