using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Ac.Remix
{
    internal sealed partial class RemixGame
    {
        IEnumerator<string> shopWalk;
        int shopBalance;
        bool triedGadget;
        bool partyShop, boughtInRoom;
        uint gadgetRun;
        static string SecondPage(Department tab,int role) => tab==Department.Suits?"远行装束":
            tab==Department.Gadgets?"战术装置":role==2?"远击系列":"续航系列";
        static int PartyIndex(Department tab,int seat) => tab==Department.Suits?seat==0?0:3+seat%3:
            tab==Department.Weapons?seat==0?0:seat==3?3:4:seat%2==1?3:0;

        // Exercise the actual lobby buttons before announcing a seat. All players
        // must observe matching loadouts, even after a replay or a socket change.
        bool ReviewPartyShop(State s)
        {
            if(page==Page.Lobby && !boughtInRoom) {
                if(session.Pending || !ui.ClickForProof("商城")) return true;
                int seat=session.Slot;
                void Buy(string tab) {
                    ShopCheck(ui.ClickForProof(tab),"lobby "+tab);
                    int index=PartyIndex(Selection.Type,seat);
                    if(index>=Product.PageSize)
                        ShopCheck(ui.ClickForProof(SecondPage(Selection.Type,Record.role)),"lobby page "+tab);
                    var item=new Product(Selection.Type,Record.role,index);
                    ShopCheck(ui.ClickForProof(item.Name) && ui.ClickForProof("购买并装备") &&
                        ui.ClickForProof("确认购买") && item.Equipped(Record.Kit),"lobby trade "+item.Name);
                }
                Buy("人物皮肤");
                Buy("强化武器");
                Buy("随身道具");
                ShopCheck(ui.ClickForProof("返回") && page==Page.Lobby,"return to lobby");
                boughtInRoom=true;
                return true;
            }
            if(page==Page.Battle && gadgetRun!=s.Run) {
                for(int i=0;i<s.Players.Length;i++) {
                    var ally=s.Players[i];
                    if(!ally.Present) continue;
                    var expected=new FieldKit();
                    foreach(Department tab in new[]{Department.Suits,Department.Weapons,Department.Gadgets})
                        expected=new Product(tab,ally.Role,PartyIndex(tab,i)).Apply(expected,true);
                    ShopCheck(ally.Kit.Packed==expected.Packed,"replicated ally "+i);
                }
                if(!triedGadget) {
                    ShopCheck(s.GadgetUses==Data.GadgetUses,"replay refill");
                    ActivateGadget();
                    triedGadget=true;
                } else if(s.GadgetUses==Data.GadgetUses-1 && s.GadgetLock>0) {
                    gadgetRun=s.Run;
                    triedGadget=false;
                    Debug.Log("[proof] shop team verified run="+s.Run+" kit="+session.Me.Kit.Packed);
                }
            }
            return false;
        }

        static void ShopCheck(bool ok,string message)
        {
            if(!ok) throw new InvalidOperationException("shop proof: "+message);
        }
        void VerifyShop()
        {
            VerifyBindings();
            string file=Path.Combine(proof,"trade-check.json");
            File.WriteAllText(file,@"{""format"":1,""kills"":51,""runs"":4,""wins"":1}");
            var c=Career.Open(file);
            var suit=new Product(Department.Suits,0,0);
            var pistol=new Product(Department.Weapons,0,2);
            var gear=new Product(Department.Gadgets,0,0);
            ShopCheck(c.coins==Data.StartingCoins && c.Kit.Packed==0,"migration");
            ShopCheck(c.Trade(new Product(Department.Weapons,-1,0),ShopAction.Buy,file)==ShopResult.Invalid &&
                c.Trade(new Product(Department.Weapons,0,-2),ShopAction.Buy,file)==ShopResult.Invalid &&
                c.Trade(new Product(Department.Weapons,0,int.MaxValue),ShopAction.Buy,file)==ShopResult.Invalid,
                "invalid catalog entry");
            ShopCheck(c.Trade(suit,ShopAction.Equip,file)==ShopResult.Invalid,"unowned");
            ShopCheck(c.Trade(suit,ShopAction.Buy,Path.Combine(file,"bad.json"))==ShopResult.SaveFailed &&
                !c.Owns(suit) && c.Kit.Packed==0 && c.coins==Data.StartingCoins && !c.Changed,"rollback");
            ShopCheck(c.Trade(suit,ShopAction.Buy,file)==ShopResult.Saved &&
                c.Trade(suit,ShopAction.Buy,file)==ShopResult.Invalid && c.coins==Data.StartingCoins-suit.Price,"duplicate");
            ShopCheck(c.Trade(pistol,ShopAction.Buy,file)==ShopResult.Saved && c.Select(1) && c.Kit.Packed==0,
                "separate loadouts");
            var shared=new Product(Department.Weapons,1,2);
            ShopCheck(c.Owns(shared) && c.Trade(shared,ShopAction.Equip,file)==ShopResult.Saved &&
                c.Trade(gear,ShopAction.Buy,file)==ShopResult.Invalid,"shared pistol and role check");
            ShopCheck(c.Select(0) && c.Kit.Suit==1 && c.Kit.Upgraded(0),"restore outfit");
            c.coins=gear.Price;
            ShopCheck(c.Trade(gear,ShopAction.Buy,file)==ShopResult.Saved,"exact funds");
            c=Career.Open(file);
            ShopCheck(c.coins==0 && gear.Equipped(c.Kit) && c.KitFor(1).Upgraded(0) &&
                c.Trade(new Product(Department.Weapons,0,0),ShopAction.Buy,file)==ShopResult.Short,"empty wallet");
            c.kits[0]=new FieldKit(2,7,2).Packed;
            ShopCheck(c.Save(file) && Career.Open(file).Kit.Packed==new FieldKit(0,1,0).Packed,"inventory mask");
            ShopCheck(c.Result(new State { Mode=Mode.Endless, Wave=1, Result=Outcome.Evacuated },
                new Player(),0,0,0)==0,"early exit");
            ShopCheck(c.Result(new State { Mode=Mode.Endless, Wave=99, Breaks=100, Difficulty=3, Result=Outcome.Evacuated },
                new Player { Kills=999, Rescues=100 },0,0,0)==1400,"reward limits");
            VerifySeries(file);
            Debug.Log("[proof] shop purchases and rollback verified");
        }

        static void VerifySeries(string file)
        {
            // A real 3.2 layout with both empty and equipped slots, zero coins
            // and all first-series items. No expansion bits may be inferred.
            File.WriteAllText(file,@"{""format"":1,""shopVersion"":1,""coins"":0,""suits"":7,""weapons"":511,
                ""gadgets"":7,""kits"":[127,42,74,0],""kills"":65,""wins"":2,""runs"":6,""breaks"":1}");
            var c=Career.Open(file);
            ShopCheck(c.coins==0 && c.Kit.Packed==127 && c.KitFor(1).Packed==42 && c.KitFor(2).Packed==74 &&
                c.KitFor(3).Packed==0 && c.weapons==511 && c.suits==7 && c.gadgets==7,"3.2 loadouts");
            int valid=0;
            for(int v=0;v<=65535;v++) {
                var k=new FieldKit(v);
                if(k.Valid) {
                    valid++;
                    ShopCheck(new FieldKit(k.Suit,k.Upgrades,k.Gadget,k.Second).Packed==v,"loadout roundtrip");
                } else ShopCheck(v>=128,"legacy range");
            }
            ShopCheck(valid==7*7*27,"valid kits");
            var alt=new Product(Department.Weapons,0,5);
            var old=new Product(Department.Weapons,0,2);
            c.coins=10000;
            ShopCheck(c.Save(file) && c.Trade(alt,ShopAction.Buy,Path.Combine(file,"bad"))==ShopResult.SaveFailed &&
                !c.Changed && !c.Owns(alt) && old.Equipped(c.Kit) && c.coins==10000,"new series rollback");
            int bill=0, purchases=0;
            for(int hero=0;hero<4;hero++) {
                ShopCheck(c.Select(hero),"hero selection");
                foreach(Department tab in new[]{Department.Suits,Department.Weapons,Department.Gadgets}) {
                    for(int i=3;i<6;i++) {
                        var p=new Product(tab,hero,i);
                        bool shared=hero!=0 && (tab!=Department.Weapons || p.Slot==0);
                        ShopCheck(c.Owns(p)==shared,"shared unlock");
                        if(!shared) { bill+=p.Price;purchases++; }
                        ShopCheck(c.Trade(p,shared?ShopAction.Equip:ShopAction.Buy,file)==ShopResult.Saved &&
                            c.Owns(p) && p.Equipped(c.Kit) && c.coins==10000-bill,"complete inventory "+p.Name);
                        if(tab==Department.Weapons) {
                            var first=new Product(tab,hero,i-3);
                            var before=c.Kit;
                            ShopCheck(!first.Equipped(before) && c.Trade(first,ShopAction.Remove,file)==ShopResult.Invalid &&
                                c.Trade(first,ShopAction.Equip,file)==ShopResult.Saved && first.Equipped(c.Kit) &&
                                c.Trade(p,ShopAction.Equip,file)==ShopResult.Saved && c.Kit.Packed==before.Packed &&
                                c.Kit.Weapon(hero,p.Slot).Name==p.Name && c.coins==10000-bill,"switch series "+p.Name);
                        }
                    }
                }
                ShopCheck(c.Kit.Packed==new FieldKit(6,7,6,7).Packed,"full kit");
            }
            c=Career.Open(file);
            ShopCheck(purchases==15 && c.coins==10000-bill && c.suits==63 && c.gadgets==63 &&
                c.weapons==(1<<18)-1 && Array.TrueForAll(c.kits,v=>v==new FieldKit(6,7,6,7).Packed),"all 30 products");
            c.weapons&=~(1<<alt.Id);
            c.kits[1]=4096;
            c.kits[2]=512;
            ShopCheck(c.Save(file),"corrupt equipment fixture");
            c=Career.Open(file);
            ShopCheck(c.KitFor(0).Packed==new FieldKit(6,6,6,6).Packed && c.KitFor(1).Packed==0 &&
                c.KitFor(2).Packed==0 && c.KitFor(3).Second==6,"bad kit and unowned variant removed");
            Debug.Log("[proof] 3.2 migration, 1323 kits, 30 products and free switching verified");
        }

        static readonly int[] SoloSuits={3,4,3,5}, SoloGadgets={3,0,5,4};
        IEnumerator<string> ShopWalk()
        {
            void Click(string button) => ShopCheck(ui.ClickForProof(button),button);
            int role=Record.role;
            yield return "home";
            Click("商城");
            for(int tab=0;tab<3;tab++) {
                if(tab>0) Click(tab==1?"强化武器":"随身道具");
                var type=(Department)tab;
                var item=new Product(type,role,tab==0?SoloSuits[role]:tab==1?3:SoloGadgets[role]);
                for(int i=0;i<Product.Count(type);i++) {
                    if(i==Product.PageSize) Click(SecondPage(type,role));
                    var p=new Product(type,role,i);
                    Click(p.Name);
                    ShopCheck(page==Page.Shop && Selection.Name==p.Name,"selection");
                    yield return (tab==0?"suit-":tab==1?"weapon-":"gadget-")+i;
                    if(tab==1) Click(Data.Weapons[p.BaseId].Clip>0?"试射":"试挥");
                    if(tab==0 && i>=Product.PageSize) {
                        var bench=ui.Bench;
                        var viewSize=bench.GetComponent<RectTransform>().rect.height*
                            bench.GetComponentInParent<Canvas>().scaleFactor;
                        bench.OnDrag(new UnityEngine.EventSystems.PointerEventData(
                            UnityEngine.EventSystems.EventSystem.current){delta=new Vector2(viewSize,0)});
                        yield return "back-"+i;
                        bench.ResetAngle();
                    }
                }
                if(item.Page==0) Click("恢复补给");
                Click(item.Name);
                if(tab==1) {
                    Click("对比原装");
                    ShopCheck(ShowStock && !Record.Owns(item),"comparison");
                    yield return "original";
                    Click("查看商品");
                }
                int before=Record.coins;
                Click("购买并装备");
                if(tab==0) {
                    yield return "confirm";
                    Click("取消");
                    ShopCheck(!ShopConfirm && Record.coins==before && !Record.Owns(item),"cancel");
                    Click("购买并装备");
                }
                Click("确认购买");
                ShopCheck(!ShopConfirm && Record.Owns(item) && item.Equipped(Record.Kit) &&
                    Record.coins==before-item.Price,"purchase");
                Click(tab==2?"卸下道具":"换回原装");
                ShopCheck(!item.Equipped(Record.Kit) && Record.Owns(item),"remove");
                Click("装备");
                var saved=Career.Open(careerFile);
                ShopCheck(saved.role==role && saved.coins==before-item.Price && saved.Kit.Packed==Record.Kit.Packed &&
                    item.Equipped(saved.Kit) && saved.Owns(item),"re-equip");
                if(tab==1) {
                    Click("高伤系列");
                    ShopCheck(Selection.Slot==item.Slot && !Selection.Equipped(Record.Kit),"series slot");
                    yield return "alternative";
                    Click("对比在用");
                    ShopCheck(ShowStock && item.Equipped(Record.Kit),"current comparison");
                    yield return "current";
                    Click("查看商品");
                    Click(SecondPage(type,role));
                    ShopCheck(Selection.Equipped(Record.Kit),"back to equipped series");
                }
            }
            shopBalance=Record.coins;
            yield return "equipped";
            if(Selection.Page!=0) Click("恢复补给");
            Click(Data.GadgetNames[1]);
            ShopCheck(shopBalance<Data.GadgetPrices[1] && !ui.ClickForProof("购买并装备") &&
                !ui.ClickForProof("还差 "+(Data.GadgetPrices[1]-shopBalance)+" 牧场币"),"insufficient funds");
            yield return "insufficient";
            Click("返回");
            Click("整备");
            yield return "shop-gear";
            Click("商城");
            ShopCheck(Selection.Type==Department.Weapons && Selection.Equipped(Record.Kit),"gear shortcut");
            Click("返回");
            Click("完成");
            Click("单人开战");
        }

        bool ReviewShop()
        {
            if(shopWalk.MoveNext()) { Capture(shopWalk.Current);return true; }
            if(page==Page.Battle && !captured.Contains("shop-fight")) {
                var s=session.State;
                var p=session.Me;
                ShopCheck(p.Kit.Suit==SoloSuits[p.Role]+1 && p.Kit.Variant(1)==2 && p.Kit.Gadget==SoloGadgets[p.Role]+1 &&
                    p.Kit.Weapon(p.Role,1).Damage>Data.Weapons[Data.Loadouts[p.Role,1]].Damage,"battle kit");
                if(!triedGadget) {
                    ShopCheck(s.GadgetUses==Data.GadgetUses,"initial charges");
                    if(p.Kit.Gadget==5 && p.ToolLock==0) {
                        if(captured.Add("use-tool")) { ActivateGadget();Press(Op.Tool); }
                        return true;
                    }
                    if(p.Kit.Gadget==6) {
                        // The melee hero waits for a target within the actual pulse radius.
                        if(captured.Add("empty-pulse")) { ActivateGadget();return true; }
                        bool near=false;
                        for(int i=0;i<session.Herd.Count;i++)
                            near|=(Art.XZ(session.Herd.Rows[i].At)-feet).magnitude<Data.PulseMeters-.4f;
                        if(!near || s.Elapsed<Data.Hz) return true;
                    }
                    ActivateGadget();
                    triedGadget=true;
                    return true;
                } else if(s.GadgetUses==Data.GadgetUses-1 && s.GadgetLock>0) {
                    ShopCheck(p.Kit.Gadget==1?p.Shield>=Data.GadgetAmounts[0]:
                        p.Kit.Gadget==4?p.Immune>2*Data.Hz:
                        p.Kit.Gadget==5?p.ToolLock>0 && p.ToolLock<=6*Data.Hz:p.Damage>0,"gadget effect");
                    Debug.Log("[proof] shop gadget activated id="+p.Kit.Gadget+" remaining="+s.GadgetUses);
                    Capture("shop-fight");
                } else return true;
            }
            if(page==Page.End) {
                int runs=Record.runs;
                Track(session.State);
                var saved=Career.Open(careerFile);
                ShopCheck(captured.Contains("shop-fight") && EarnedCoins>0 && saved.coins==shopBalance+EarnedCoins &&
                    saved.runs==runs && saved.Kit.Packed==Record.Kit.Packed && !Record.Changed,"payout");
                Debug.Log("[proof] shop playthrough passed earned="+EarnedCoins+" coins="+saved.coins);
                shopWalk.Dispose();
                shopWalk=null;
            }
            return false;
        }
    }
}
