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

        // Exercise the actual lobby buttons before announcing a seat. All players
        // must observe matching loadouts, even after a replay or a socket change.
        bool ReviewPartyShop(State s)
        {
            if(page==Page.Lobby && !boughtInRoom) {
                if(session.Pending || !ui.ClickForProof("商城")) return true;
                int seat=session.Slot;
                void Buy(string tab,int index) {
                    ShopCheck(ui.ClickForProof(tab),"lobby "+tab);
                    var item=new Product(Selection.Type,Record.role,index);
                    ShopCheck(ui.ClickForProof(item.Name) && ui.ClickForProof("购买并装备") &&
                        ui.ClickForProof("确认购买") && item.Equipped(Record.Kit),"lobby trade "+item.Name);
                }
                Buy("人物皮肤",seat%3);
                Buy("强化武器",seat%3==0?0:1);
                Buy("随身道具",0);
                ShopCheck(ui.ClickForProof("返回") && page==Page.Lobby,"return to lobby");
                boughtInRoom=true;
                return true;
            }
            if(page==Page.Battle && gadgetRun!=s.Run) {
                for(int i=0;i<s.Players.Length;i++) {
                    var ally=s.Players[i];
                    if(!ally.Present) continue;
                    ShopCheck(ally.Kit.Suit==i%3+1 && ally.Kit.Upgraded(i%3==0?1:2) &&
                        ally.Kit.Gadget==1,"replicated ally "+i);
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
            Debug.Log("[proof] shop purchases and rollback verified");
        }

        IEnumerator<string> ShopWalk()
        {
            void Click(string button) => ShopCheck(ui.ClickForProof(button),button);
            int role=Record.role;
            yield return "home";
            Click("商城");
            for(int tab=0;tab<3;tab++) {
                if(tab>0) Click(tab==1?"强化武器":"随身道具");
                var type=(Department)tab;
                var item=new Product(type,role,0);
                for(int i=0;i<3;i++) {
                    var p=new Product(type,role,i);
                    Click(p.Name);
                    ShopCheck(page==Page.Shop && Selection.Name==p.Name,"selection");
                    yield return (tab==0?"suit-":tab==1?"weapon-":"gadget-")+i;
                    if(tab==1) Click(Data.Weapons[p.Id].Clip>0?"试射":"试挥");
                }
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
            }
            shopBalance=Record.coins;
            yield return "equipped";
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
                ShopCheck(p.Kit.Suit==1 && p.Kit.Upgraded(1) && p.Kit.Gadget==1 &&
                    p.Kit.Weapon(p.Role,1).Damage>Data.Weapons[Data.Loadouts[p.Role,1]].Damage,"battle kit");
                if(!triedGadget) {
                    ShopCheck(s.GadgetUses==Data.GadgetUses,"initial charges");
                    ActivateGadget();
                    triedGadget=true;
                } else if(s.GadgetUses==Data.GadgetUses-1 && s.GadgetLock>0) {
                    ShopCheck(p.Shield>=Data.GadgetAmounts[0],"shield gain");
                    ActivateGadget();
                    Capture("shop-fight");
                }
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
