using UnityEngine;
using UnityEngine.UI;
using static Ac.Remix.Art;

namespace Ac.Remix
{
    internal sealed partial class RemixGame
    {
        Page shopFrom;
        public Product Selection {get;private set;}
        public bool ShopConfirm {get;private set;}
        public bool ShowStock {get;private set;}
        public string ShopNote {get;private set;}="";
        public void OpenShop()
        {
            if(page!=Page.Home && page!=Page.Gear && page!=Page.Lobby) return;
            if(session!=null && (!InRoom || session.Me.Ready)) return;
            shopFrom=page;
            var type=page!=Page.Gear?Department.Suits:GearTab<=2?Department.Weapons:
                GearTab==3?Department.Gadgets:Department.Suits;
            var kit=Record.Kit;
            int index=0;
            if(page==Page.Gear) {
                if(type==Department.Weapons)
                    index=(GearTab+2)%3+(kit.Variant(GearTab)==2?Product.PageSize:0);
                else index=Mathf.Max(0,(type==Department.Suits?kit.Suit:kit.Gadget)-1);
            }
            Browse(type,Record.role,index);
        }
        public void Browse(Department type,int role,int index)
        {
            if(ShopConfirm) return;
            Selection=new Product(type,role,index);
            ShopNote=""; ShowStock=false;
            Show(Page.Shop);
        }
        public void Compare()
        {
            if(ShopConfirm) return;
            ShowStock=!ShowStock;
            ShopNote="";
            Show(Page.Shop);
        }
        public void CloseShop()
        {
            if(ShopConfirm) {
                ShopConfirm=false;
                Show(Page.Shop);
            } else if(shopFrom==Page.Gear) Show(Page.Gear);
            else CloseGear();
        }
        public void ShopButton(bool confirm)
        {
            if(page!=Page.Shop || confirm!=ShopConfirm) return;
            var item=Selection;
            if(!Record.CanPlay(item.Role)) return;
            if(item.Role!=Record.role) {
                int old=Record.role;
                if(!Record.Select(item.Role)) return;
                SaveCareer();
                if(SaveWarning) { Record.Select(old);ShopNote="出战角色保存失败"; }
                else ShopNote=Data.Roles[item.Role][0]+" 已出战";
                Show(Page.Shop);return;
            }
            var action=confirm?ShopAction.Buy:item.Equipped(Record.Kit)?ShopAction.Remove:ShopAction.Equip;
            if(!confirm && !Record.Owns(item)) {
                if(Record.coins<item.Price) return;
                ShopConfirm=true; ShowStock=false;
                Show(Page.Shop);return;
            }
            ShopConfirm=false;
            ShopResult result=Record.Trade(item,action,careerFile);
            if(result==ShopResult.Saved) {
                SaveWarning=false;
                ShopNote=action==ShopAction.Remove?"已卸下 "+item.Name:
                    (confirm?"购买成功，已装备 ":"已装备 ")+item.Name;
                ShowStock=action==ShopAction.Remove && item.Type!=Department.Gadgets;
                audioRig.Play(6,view.transform.position,true,.43f);
            } else if(result==ShopResult.SaveFailed) {
                SaveWarning=true;
                ShopNote="保存失败，本次变更已撤销";
            } else ShopNote=result==ShopResult.Short?"牧场币不足":"装备状态已变化，请重新选择";
            Show(Page.Shop);
        }
    }

    internal sealed partial class Overlay
    {
        static readonly string[] Departments={"人物皮肤","强化武器","随身道具"};
        static readonly Icon[] DepartmentIcons={Icon.Suit,Icon.Rifle,Icon.Crate};
        static readonly Icon[] SuitMarks={Icon.Wings,Icon.Crown,Icon.Cat,Icon.Stag,Icon.Hat,Icon.Diver};
        static readonly Icon[] GadgetMarks={Icon.Shield,Icon.Med,Icon.Rage,Icon.Prism,Icon.Clock,Icon.Pulse};
        static readonly string[,] Series={{"经典装束","远行装束"},{"高伤系列","续航系列"},{"恢复补给","战术装置"}};
        static Icon GadgetIcon(int id) => GadgetMarks[id];
        static Color GadgetTint(int id) => C(GadgetModel.Colors[id]);
        static Color ProductTint(Product p) => p.Type==Department.Gadgets?GadgetTint(p.Id):
            p.Type==Department.Suits?C(Uniform.Light[p.Id+1]):p.Page==1?Aqua:p.Slot==1?Sun:p.Slot==2?C(0xc6a5ff):Aqua;
        static Icon ProductIcon(Product p) => p.Type==Department.Gadgets?GadgetIcon(p.Id):
            p.Type==Department.Suits?SuitMarks[p.Id]:WeaponMark(p.BaseId);
        static string StockName(Product p) => p.Type==Department.Suits?"原版服装":
            p.Type==Department.Weapons?Data.Weapons[p.BaseId].Name:"不带道具";
        static string ShopScope(Product p) => p.Type==Department.Weapons && p.Slot!=0?
            Data.Roles[p.Role][0]+"专属":"全角色通用";

        void Shop(RemixGame game)
        {
            var data=game.Record;
            var item=game.Selection;
            var kit=data.KitFor(item.Role);
            Color tint=ProductTint(item);
            Panel(page,0,0,4200,2400,Alpha(Dark,.985f));
            Panel(page,0,-376,4000,136,C(0x1d2541));
            Panel(page,-470,-310,570,4,Sun,2);
            Mark(page,Icon.Shop,-700,-371,62,Sun);
            Label(page,"商城",-581,-374,53,Paper,169,TextAnchor.MiddleCenter,false,2,true);
            for(int i=0;i<3;i++) {
                var tab=(Department)i;
                bool active=item.Type==tab;
                PictButton(page,DepartmentIcons[i],Departments[i],-288+233*i,-370,210,57,active?Sun:Slate,
                    ()=>game.Browse(tab,item.Role,0),active,24);
            }
            Panel(page,574,-370,332,60,Dark,13);
            Mark(page,Icon.Coin,449,-370,39,Sun);
            var balance=Digits(page,data.coins.ToString(),556,-373,33,Sun,158);
            balance.resizeTextForBestFit=true; balance.resizeTextMinSize=18; balance.resizeTextMaxSize=33;
            Label(page,"牧场币",677,-370,21,Paper,95);
            for(int i=0;i<4;i++) {
                int role=i;
                bool selected=item.Role==role, available=data.CanPlay(role);
                var button=ActionButton(page,Data.Roles[role][0],-685+121*i,-247,105,47,
                    selected?Aqua:available?Slate:C(0x252c48),()=>game.Browse(item.Type,role,item.Index),selected,19);
                if(!available || data.role==role) {
                    var label=button.GetComponentInChildren<Text>();
                    label.rectTransform.anchoredPosition=new Vector2(11,1);
                    label.color=selected?Dark:available?Paper:Sub;
                    Mark(button.transform,available?Icon.Tick:Icon.Lock,-35,0,20,selected?Dark:available?Aqua:Sub);
                }
            }
            for(int i=0;i<Product.PageSize;i++)
                ShopRow(game,new Product(item.Type,item.Role,item.Page*Product.PageSize+i),kit);
            for(int j=0;j<Product.Count(item.Type)/Product.PageSize;j++) {
                int start=j*Product.PageSize, owned=0;
                bool equipped=false, selected=item.Page==j;
                for(int i=0;i<Product.PageSize;i++) {
                    var entry=new Product(item.Type,item.Role,start+i);
                    if(data.Owns(entry)) owned++;
                    equipped|=entry.Equipped(kit);
                }
                // Keep the same weapon slot in view when switching series.
                int index=start+item.Index%Product.PageSize;
                string title=Series[(int)item.Type,j];
                if(item.Type==Department.Weapons && j==1 && item.Role==2) title="远击系列";
                var tab=ActionButton(page,title,-623+241*j,256,222,44,selected?Aqua:Slate,
                    ()=>game.Browse(item.Type,item.Role,index),selected,20);
                tab.GetComponentInChildren<Text>().rectTransform.anchoredPosition=new Vector2(-17,1);
                if(equipped) Mark(tab.transform,Icon.Tick,-80,0,20,selected?Dark:Aqua);
                Label(tab.transform,owned+" / "+Product.PageSize,66,0,17,selected?Dark:Sub,65);
            }
            ShopPreview(game,item,kit,tint);
            ShopFooter(game,item,kit);
            if(game.ShopConfirm) ConfirmPurchase(game,item);
        }
        void ShopRow(RemixGame game,Product p,FieldKit kit)
        {
            int y=-139+145*(p.Index%Product.PageSize);
            bool active=game.Selection.Index==p.Index, owns=game.Record.Owns(p), equipped=p.Equipped(kit);
            var tint=ProductTint(p);
            var button=ActionButton(page,"",-503,y,466,124,active?C(0x354564):C(0x252f4c),
                ()=>game.Browse(p.Type,p.Role,p.Index));
            // Keep the slanted row hit area, including price and status.
            var row=button.transform;
            row.parent.name="Button • "+p.Name;
            if(active) Panel(row.parent,0,0,474,132,tint,16).transform.SetSiblingIndex(1);
            Panel(row,-226,0,8,124,active?tint:Alpha(tint,.38f),16);
            Panel(row,-168,0,79,79,Alpha(Dark,.67f),9);
            Mark(row,ProductIcon(p),-168,0,55,tint);
            Label(row,p.Name,39,-20,26,Paper,304,TextAnchor.MiddleLeft,false,0,true);
            string detail=p.Type==Department.Weapons?ArmoryTabs[p.Slot]:p.Type==Department.Suits?"全角色通用":
                RemixGame.GadgetSummary(p.Id+1);
            Label(row,detail,-28,23,19,Sub,166,TextAnchor.MiddleLeft);
            if(owns) {
                Mark(row,equipped?Icon.Tick:Icon.Stack,113,24,23,equipped?Aqua:Sub);
                Label(row,equipped?"已装备":"已拥有",166,23,19,equipped?Aqua:Sub,80);
            } else {
                Mark(row,Icon.Coin,127,23,27,Sun);
                Digits(row,p.Price.ToString(),174,21,24,Sun,72);
            }
        }
    }
}
