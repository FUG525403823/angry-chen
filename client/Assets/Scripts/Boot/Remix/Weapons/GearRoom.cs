using System;
using UnityEngine;
using UnityEngine.UI;
using static Ac.Remix.Art;

namespace Ac.Remix
{
    internal sealed partial class RemixGame
    {
        public int GearTab=1, LibraryTab;
        public void PreviewSound(int gun) => audioRig.Play(AudioRig.WeaponSound(gun),view.transform.position,true,.43f);
        public void CloseGear() {
            if(Record.Changed) SaveCareer();
            if(session!=null && session.Connected && session.State.Phase==Phase.Lobby) {
                SubmitGear(); Show(Page.Lobby);
            } else Show(Page.Home);
        }
    }

    internal sealed partial class Overlay
    {
        static readonly Color Slate=C(0x303959);
        static readonly string[] ArmoryTabs={"手枪","主武器","第二武器","工具","契约","涂装"};
        static readonly string[] HandlingHints={
            "静止首发精准  ·  快速回正","短点射集中  ·  长连射上爬","直线上跳  ·  九丸圆形弹群",
            "起手后坐重  ·  连射趋稳","左右交替  ·  八丸横向扇形","","",
            "停步开镜精准  ·  回正较慢","低上抬  ·  左右横扫"
        };
        static string ContractText(int role,int id,bool details=false)
        {
            var item=Data.Contracts[id];
            int start=role==2 && item.Length==4?2:0;
            return item[start+(details?1:0)];
        }
        static readonly Icon[] GearTypes={Icon.Pistol,Icon.Rifle,Icon.Scatter,Icon.Crate,Icon.Bolt,Icon.Star};
        static void PictButton(Transform parent,Icon icon,string title,float x,float y,float w,float h,
                                Color color,Action action,bool primary=false,int size=22)
        {
            var btn=ActionButton(parent,title,x,y,w,h,color,action,primary,size);
            var label=btn.GetComponentInChildren<Text>();
            label.rectTransform.anchoredPosition=new Vector2(h*.23f,1);
            Mark(btn.transform,icon,-w*.5f+h*.62f,0,h*.52f,primary?Dark:Aqua);
        }
        public Turntable Bench {get;private set;}
        void Studio(Transform root,float x,float y,float width,int gun,int skin,int mod,bool outfit,int role,FieldKit kit)
        {
            // Reserve separate header and footer bands even at maximum zoom.
            var holder=Rect(root,"Model",x,y,width,width*Turntable.FrameHeight/Turntable.FrameWidth);
            var preview=holder.gameObject.AddComponent<RawImage>();
            preview.raycastTarget=true;
            var previous=Bench;
            Bench=holder.gameObject.AddComponent<Turntable>();
            Bench.Display(gun,skin,mod,outfit,previous,role,kit);
        }
        void Gear(RemixGame g)
        {
            int tab=g.GearTab;
            Career profile=g.Record;
            Panel(page,0,0,4000,2600,Alpha(Dark,.95f));
            Label(page,"整备",-645,-363,51,Sun,312,TextAnchor.MiddleCenter,false,2,true);
            for(int i=0;i<6;++i) {
                int k=i<3?(i+1)%3:i;bool on=k==tab;
                PictButton(page,k<3?WeaponMark(Data.Loadouts[profile.role,k]):GearTypes[k],ArmoryTabs[k],-384+i*194,-355,172,56,
                    on?Sun:Slate,()=>{g.GearTab=k;g.Show(Page.Gear);},on);
            }
            void Pick(int v) {
                if(tab<3) profile.SetMod(tab,v);
                if(tab==3) profile.tool=v;
                if(tab==4) profile.contract=v;
                if(tab==5 && profile.Unlocked(v)) profile.skin=profile.title=v;
                g.Show(Page.Gear);
            }
            bool left=tab<3||tab==5;
            if(left) {
                int gun=tab==5?1:tab;
                int mod=profile.Mod(gun);
                int id=Data.Loadouts[profile.role,gun];
                string name=tab==5?Career.Coats[profile.skin]:profile.Kit.Weapon(profile.role,gun).Name;
                Panel(page,-266,-8,901,510,C(0x212b44),35);
                Panel(page,-266,251,902,5,Aqua,4);
                Mark(page,Icon.Spark,-518,-80,281,Alpha(Aqua,.05f));
                Label(page,name,-455,-209,35,Paper,442,TextAnchor.MiddleLeft,false,0,true);
                Label(page,tab==5?Career.Titles[profile.title]:mod==0?"标准":Data.Mods[id*3+mod-1][0],
                    66,-207,22,Sun,180);
                Studio(page,-268,0,811,gun,profile.skin,mod,tab==5,profile.role,profile.Kit);
                Bench.PreviewSound=()=>g.PreviewSound(id);
                var guide=Label(page,"拖动旋转   /   滚轮缩放",-477,214,18,Sub,341,TextAnchor.MiddleLeft);
                Bench.ZoomHint=zoomed=>guide.text=zoomed?"右拖平移   /   右键复位":"拖动旋转   /   滚轮缩放";
                if(tab!=5) {
                    var specs=profile.Kit.Weapon(profile.role,gun);
                    string damage=specs.Damage+(specs.Pellets>1?" × "+specs.Pellets:"");
                    Label(page,g.Key(Bind.Pistol+gun)+" 键   /   基础伤害 "+damage+(specs.Clip>0?"   /   弹匣 "+specs.Clip:"   /   范围 "+specs.Range+" 米")+
                        (gun==0?"    无限备弹":""),-433,-164,18,Aqua,482,TextAnchor.MiddleLeft);
                    if(specs.Clip>0) Label(page,HandlingHints[id],-28,-164,18,Paper,322,TextAnchor.MiddleRight);
                }
                if(tab!=5) PictButton(page,WeaponMark(id),Data.Weapons[id].Clip>0?"试射":"试挥",-89,209,142,44,Aqua,Bench.Fire,true,19);
                var reset=ActionButton(page,"",52,209,66,44,Slate,Bench.ResetAngle);
                Mark(reset.transform,Icon.Reload,0,0,27,Paper);
                int n=tab==5?6:4;
                for(int i=0;i<n;i++) {
                    int choice=i;bool dye=tab==5;
                    float y=dye?-214+i*86:-188+i*125;
                    bool owned=!dye||profile.Unlocked(i);
                    bool on=(dye?profile.skin:mod)==i;
                    var btn=ActionButton(page,"",503,y,445,dye?72:105,on?Sun:owned?Slate:C(0x24283f),
                        ()=>Pick(choice));
                    Transform line=btn.transform;
                    if(dye) Panel(line,-165,0,47,38,C(i==0?0xf0502f:GearMesh.Paint[i]),7);
                    else Mark(line,i==0?Icon.Tick:i==1?Icon.Bolt:i==2?Icon.Target:Icon.Stack,-177,0,39,on?Dark:Aqua);
                    string title=dye?Career.Coats[i]:i==0?"标准":Data.Mods[id*3+i-1][0];
                    string desc=dye?owned?Career.Titles[i]:Career.Unlocks[i]:
                        i==0?"原厂配置":Data.Mods[id*3+i-1][1];
                    if(dye) {
                        Label(line,title,-85,0,24,on?Dark:owned?Paper:Sub,132);
                        Label(line,desc,84,0,19,on?Dark:owned?Aqua:Sub,206);
                    } else {
                        Label(line,title,18,-19,26,on?Dark:Paper,314,TextAnchor.MiddleLeft);
                        Label(line,desc,24,18,18,on?Dark:Sub,326,TextAnchor.MiddleLeft);
                    }
                    btn.interactable=owned;
                }
            } else {
                bool risk=tab==4;
                var items=risk?Data.Contracts:Data.Tools;
                int pick=risk?profile.contract:profile.tool;
                Mark(page,risk?Icon.Bolt:pick==0?Icon.Med:pick==1?Icon.Snow:Icon.Crate,0,-168,109,Sun);
                Label(page,risk?ContractText(profile.role,pick):items[pick][0],0,-59,39,Paper);
                Label(page,risk?ContractText(profile.role,pick,true):items[pick][1],0,6,24,Aqua);
                string toolHint=g.Key(Bind.Tool)+"    /    冷却 "+(profile.contract==5?27:18)+" 秒";
                Label(page,risk?(pick==0?"标准积分":"每胜一场   +350 分"):toolHint,0,63,20,Sub);
                for(int i=0;i<items.Length;i++) {
                    int v=i;bool on=i==pick;
                    ActionButton(page,risk?ContractText(profile.role,i):items[i][0],(i-(items.Length-1)*.5f)*(risk?207:315),185,
                        risk?184:271,77,on?Sun:Slate,()=>Pick(v),on,24);
                }
            }
            Mark(page,profile.tool==0?Icon.Med:profile.tool==1?Icon.Snow:Icon.Crate,-682,352,39,Aqua);
            string current=Data.Tools[profile.tool][0]+"    /    "+ContractText(profile.role,profile.contract);
            Label(page,current,-435,333,21,Sub,398,TextAnchor.MiddleLeft);
            var kit=profile.Kit;
            string suit=kit.Suit==0?"原版服装":Data.SuitNames[kit.Suit-1];
            string gadget=kit.Gadget==0?"未带道具":g.Key(Bind.Gadget)+"  "+Data.GadgetNames[kit.Gadget-1];
            Label(page,suit+"    /    "+gadget,-435,371,19,Aqua,398,TextAnchor.MiddleLeft);
            PictButton(page,Icon.Shop,"商城",-104,352,192,58,Slate,g.OpenShop,false,22);
            PictButton(page,Icon.Team,"换角色  ·  "+Data.Roles[profile.role][0],202,352,320,58,Slate,g.OpenHeroes,false,21);
            ActionButton(page,"完成",586,352,276,69,Sun,g.CloseGear,true);
        }
    }
}
