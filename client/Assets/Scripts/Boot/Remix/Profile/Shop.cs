using System;

namespace Ac.Remix
{
    internal enum Department { Suits, Weapons, Gadgets }
    internal enum ShopAction { Buy, Equip, Remove }
    internal enum ShopResult { Saved, Invalid, Short, SaveFailed }

    // Suits and gadgets are shared. A weapon belongs to its base model, so the
    // pistol can be bought once and equipped independently by all four heroes.
    internal readonly struct Product
    {
        public readonly Department Type;
        public readonly int Role, Index, Slot, Id;
        public Product(Department type,int role,int index)
        {
            Type=type; Role=role; Index=index;
            Slot=(index+1)%3;
            Id=type==Department.Weapons ? Data.Loadouts[role,Slot] : index;
        }
        public string Name => Type==Department.Suits?Data.SuitNames[Id]:
            Type==Department.Weapons?Data.Upgrades[Id].Name:Data.GadgetNames[Id];
        public int Price => Type==Department.Suits?Data.SuitPrices[Id]:
            Type==Department.Weapons?Data.WeaponPrices[Id]:Data.GadgetPrices[Id];
        public bool Equipped(FieldKit kit) => Type==Department.Suits?kit.Suit==Id+1:
            Type==Department.Weapons?kit.Upgraded(Slot):kit.Gadget==Id+1;
        public FieldKit Apply(FieldKit kit,bool active)
        {
            int choice=active?Id+1:0;
            if(Type==Department.Suits) return new FieldKit(choice,kit.Upgrades,kit.Gadget);
            if(Type==Department.Gadgets) return new FieldKit(kit.Suit,kit.Upgrades,choice);
            int bit=1<<Slot;
            return new FieldKit(kit.Suit,active?kit.Upgrades|bit:kit.Upgrades&~bit,kit.Gadget);
        }
    }

    internal sealed partial class Career
    {
        public int shopVersion=1, coins=Data.StartingCoins, suits, weapons, gadgets;
        public int[] kits=new int[4];
        public FieldKit Kit => new FieldKit(kits[role]);
        public FieldKit KitFor(int id) => new FieldKit(kits[id]);
        public bool Owns(Product product)
        {
            int mask=product.Type==Department.Suits?suits:product.Type==Department.Weapons?weapons:gadgets;
            return (mask&(1<<product.Id))!=0;
        }

        // Missing store data is a pre-shop career. A zero wallet is a valid
        // post-purchase balance and must never trigger a second starter grant.
        bool ReadShop()
        {
            if(shopVersion==0) {
                shopVersion=1; coins=Data.StartingCoins;
                suits=weapons=gadgets=0;
                kits=new int[4];
            }
            if(shopVersion!=1 || coins<0) return false;
            suits&=(1<<Data.SuitNames.Length)-1;
            weapons&=(1<<Data.Weapons.Length)-1;
            gadgets&=(1<<Data.GadgetNames.Length)-1;
            if(kits==null || kits.Length!=4) kits=new int[4];
            for(int i=0;i<kits.Length;i++) {
                var kit=KitFor(i);
                if(kit.Packed<0 || kit.Packed>=128) { kits[i]=0;continue; }
                int mask=kit.Upgrades;
                for(int slot=0;slot<3;slot++)
                    if((weapons&(1<<Data.Loadouts[i,slot]))==0) mask&=~(1<<slot);
                int suit=kit.Suit>0 && (suits&(1<<(kit.Suit-1)))!=0?kit.Suit:0;
                int gadget=kit.Gadget>0 && (gadgets&(1<<(kit.Gadget-1)))!=0?kit.Gadget:0;
                kits[i]=new FieldKit(suit,mask,gadget).Packed;
            }
            return true;
        }

        public ShopResult Trade(Product product,ShopAction action,string file)
        {
            if(product.Role!=role || !CanPlay(role) || product.Index<0 || product.Index>=3 ||
               product.Type<Department.Suits || product.Type>Department.Gadgets) return ShopResult.Invalid;
            bool owned=Owns(product), equipped=product.Equipped(Kit);
            switch(action) {
                case ShopAction.Buy:
                    if(owned) return ShopResult.Invalid;
                    if(coins<product.Price) return ShopResult.Short;
                    break;
                case ShopAction.Equip: if(!owned || equipped) return ShopResult.Invalid; break;
                case ShopAction.Remove: if(!equipped || !owned) return ShopResult.Invalid; break;
                default: return ShopResult.Invalid;
            }
            int balance=coins, oldSuits=suits, oldWeapons=weapons, oldGadgets=gadgets, oldKit=kits[role];
            if(action==ShopAction.Buy) {
                coins-=product.Price;
                if(product.Type==Department.Suits) suits|=1<<product.Id;
                else if(product.Type==Department.Weapons) weapons|=1<<product.Id;
                else gadgets|=1<<product.Id;
            }
            kits[role]=product.Apply(Kit,action!=ShopAction.Remove).Packed;
            if(Save(file)) return ShopResult.Saved;
            coins=balance; suits=oldSuits; weapons=oldWeapons; gadgets=oldGadgets; kits[role]=oldKit;
            return ShopResult.SaveFailed;
        }

        static int Earnings(State s,Player p)
        {
            // Leaving via the menu or extracting before wave one gives no completion bonus.
            int pay=Math.Min(120,Math.Max(0,p.Kills))+10*Math.Min(5,Math.Max(p.Rescues,0))+
                    15*Math.Min(6,Math.Max(s.Breaks,0));
            if(s.Mode==Mode.Endless) pay+=20*Math.Min(50,Math.Max(0,s.Wave-1));
            if(s.Result==Outcome.Victory || (s.Result==Outcome.Evacuated && s.Wave>1))
                pay+=80+20*s.Difficulty+(s.Mode==Mode.Tour?120:0);
            return pay;
        }
    }
}
