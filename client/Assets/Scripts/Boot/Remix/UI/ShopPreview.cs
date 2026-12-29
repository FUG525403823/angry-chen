using UnityEngine;
using UnityEngine.UI;
using static Ac.Remix.Art;

namespace Ac.Remix
{
    internal sealed partial class Overlay
    {
        void ShopPreview(RemixGame game,Product p,FieldKit kit,Color tint)
        {
            const float cx=259;
            bool suit=p.Type==Department.Suits, gun=p.Type==Department.Weapons;
            bool original=game.ShowStock;
            bool current=gun && kit.Upgraded(p.Slot) && !p.Equipped(kit);
            string comparison=current?"对比在用":"对比原装";
            var career=game.Record;
            Panel(page,cx,-51,946,453,C(0x222e49),18);
            Panel(page,cx,-51,941,449,Alpha(tint,.087f),18,0);
            Panel(page,cx,-277,947,5,tint);
            Mark(page,ProductIcon(p),cx,-48,357,Alpha(tint,.055f));
            for(int j=0;j<5;j++) {
                Panel(page,-174+j*11,121,5,21,Alpha(tint,.32f),6);
                Panel(page,661+j*11,-195,5,21,Alpha(tint,.32f),6);
            }
            string other=current?kit.Weapon(p.Role,p.Slot).Name:StockName(p);
            Label(page,original?other:p.Name,73,-230,34,Paper,490,TextAnchor.MiddleLeft,false,0,true);
            string tag=original?current?"正在使用":"原装对比":p.Equipped(kit)?"已装备":suit?"试穿中":"预览中";
            Label(page,tag,467,-228,19,tint,131,TextAnchor.MiddleRight);
            if(suit || gun) ActionButton(page,original?"查看商品":comparison,630,-227,145,45,Slate,game.Compare,false,19);
            else Label(page,game.Key(Bind.Gadget)+"  使用",629,-228,20,Sun,168);

            // The wide studio camera includes padding for full rotation. Clip the
            // model and the drag target to the display so the list stays usable.
            int slot=gun?p.Slot:1;
            int mod=p.Role==career.role?career.Mod(slot):(career.outfits[p.Role]>>(slot*2))&3;
            var window=Rect(page,"Shop display",cx,-46,910,307);
            window.gameObject.AddComponent<RectMask2D>();
            // Keep the whole outfit camera inside the mask at default zoom.
            float width=gun?829:suit?307f*Turntable.FrameWidth/Turntable.FrameHeight:816;
            float height=width*Turntable.FrameHeight/Turntable.FrameWidth;
            var holder=Rect(window,"Model",0,0,width,height);
            holder.gameObject.AddComponent<RawImage>().raycastTarget=true;
            var last=Bench;
            Bench=holder.gameObject.AddComponent<Turntable>();
            Bench.Display(slot,career.PreviewSkin(p.Role),mod,suit,last,p.Role,original && current?kit:p.Apply(kit,!original),
                p.Type==Department.Gadgets?p.Id:-1);
            var guide=Label(page,"拖动旋转    /    滚轮缩放",26,140,18,Sub,391,TextAnchor.MiddleLeft);
            Bench.ZoomHint=zoomed=>guide.text=zoomed?"右拖平移    /    右键复位":"拖动旋转    /    滚轮缩放";
            if(gun) {
                Bench.PreviewSound=()=>game.PreviewSound(p.BaseId);
                PictButton(page,ProductIcon(p),Data.Weapons[p.BaseId].Clip==0?"试挥":"试射",
                    517,136,148,42,tint,Bench.Fire,true,19);
            }
            var reset=ActionButton(page,"",654,136,75,42,Slate,Bench.ResetAngle);
            Mark(reset.transform,Icon.Reload,0,0,26,Paper);

            Panel(page,cx,232,947,85,C(0x25304c),13);
            if(gun) {
                var before=current?kit.Weapon(p.Role,p.Slot):Data.Weapons[p.BaseId];
                var after=Data.Upgrades[p.Id];
                string pellets=before.Pellets>1?" × "+before.Pellets:"";
                string capacity=before.Clip>0?"弹匣   "+before.Clip+" → "+after.Clip:
                    "范围   "+before.Range.ToString("0.##")+" → "+after.Range.ToString("0.##")+" 米";
                Label(page,"基础伤害   "+before.Damage+pellets+" → "+after.Damage+pellets,-1,231,22,
                    before.Damage>after.Damage?Coral:Aqua,389);
                Panel(page,195,232,2,40,Slate);
                Label(page,capacity,353,231,22,before.Clip>after.Clip || before.Range>after.Range?Coral:Aqua,308);
                Panel(page,511,232,2,40,Slate);
                Label(page,current?"在用 → 所选":ShopScope(p),620,231,19,Sub,193);
            } else {
                Mark(page,ProductIcon(p),-151,231,45,tint);
                var info=suit?Data.SuitDetails[p.Id]:RemixGame.GadgetDescription(p.Id+1);
                var use=suit?"仅改变外观    ·    全角色通用":"每局 "+Data.GadgetUses+" 次    ·    冷却 "+
                    Data.GadgetCooldown/Data.Hz+" 秒    ·    无效不扣次";
                Label(page,info,98,230,22,Paper,402,TextAnchor.MiddleLeft);
                Label(page,use,494,231,20,Aqua,408,TextAnchor.MiddleRight);
            }
        }

        void ShopFooter(RemixGame game,Product p,FieldKit kit)
        {
            var career=game.Record;
            bool owned=career.Owns(p), equipped=p.Equipped(kit);
            bool locked=!career.CanPlay(p.Role), other=p.Role!=career.role;
            int shortfall=p.Price-career.coins;
            string label=locked?"角色未解锁":other?"切换出战角色":equipped?
                (p.Type==Department.Gadgets?"卸下道具":"换回原装"):owned?"装备":
                shortfall>0?"还差 "+shortfall+" 牧场币":"购买并装备";
            bool enabled=!locked && (other || owned || shortfall<=0);
            Panel(page,0,304,1490,2,Slate);
            ActionButton(page,"返回",-633,363,208,57,Slate,game.CloseShop,false,22);
            string note=game.ShopNote;
            if(note.Length==0) note=locked?"解锁"+Data.Roles[p.Role][0]+"  ·  "+career.Progress(p.Role):
                other?"当前出战  "+Data.Roles[career.role][0]+"    /    正在预览  "+Data.Roles[p.Role][0]:
                game.ShowStock?"正在对比    ·    所选商品  "+p.Name:
                p.Type==Department.Weapons && kit.Upgraded(p.Slot) && !equipped?
                    "在用  "+kit.Weapon(p.Role,p.Slot).Name+"    →    所选  "+p.Name:
                equipped?"已装备   "+p.Name:owned?"已永久拥有，随时免费切换":
                "购买后永久拥有    ·    "+ShopScope(p);
            Label(page,note,-71,346,23,game.SaveWarning?Coral:game.ShopNote.Length!=0?Aqua:Paper,810,TextAnchor.MiddleLeft);
            Label(page,game.StandalonePreview?"购买和对局收益单独保存，正式版余额不变":
                "新档案赠送 "+Data.StartingCoins+" 牧场币，完成对局可继续赚取",-71,386,18,Sub,810,TextAnchor.MiddleLeft);
            var action=ActionButton(page,label,552,359,356,76,!enabled?Slate:equipped?Aqua:Sun,
                ()=>game.ShopButton(false),enabled,26);
            action.interactable=enabled;
        }

        void ConfirmPurchase(RemixGame game,Product p)
        {
            Panel(page,0,0,4000,2600,Alpha(Dark,.88f)).raycastTarget=true;
            Panel(page,0,0,736,432,Dark,21);
            Panel(page,0,-4,726,423,C(0x25314c),21);
            Panel(page,5,-217,727,7,Sun);
            Label(page,"确认购买",-116,-145,36,Paper,357,TextAnchor.MiddleLeft,false,0,true);
            Label(page,Data.Roles[p.Role][0],187,-142,23,Aqua,213,TextAnchor.MiddleRight);
            Panel(page,0,-51,600,92,Dark,9);
            Mark(page,ProductIcon(p),-254,-53,53,ProductTint(p));
            Label(page,p.Name,-43,-53,26,Paper,330,TextAnchor.MiddleLeft);
            Mark(page,Icon.Coin,180,-51,33,Sun);
            Digits(page,p.Price.ToString(),239,-54,29,Sun,100);
            Label(page,"永久拥有，购买后立即装备",0,32,21,Paper,591);
            Label(page,"牧场币    "+game.Record.coins+"    →    "+(game.Record.coins-p.Price),0,76,23,Sun,589);
            ActionButton(page,"取消",-154,149,242,57,Slate,game.CloseShop,false,22);
            ActionButton(page,"确认购买",144,149,284,62,Sun,()=>game.ShopButton(true),true,24);
        }
    }
}
