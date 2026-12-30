using UnityEngine;
using UnityEngine.UI;
using static Ac.Remix.Art;

namespace Ac.Remix
{
    internal sealed partial class RemixGame
    {
        public int PreviewRole;
        public void OpenHeroes() {
            PreviewRole=Record.role;
            Show(Page.Heroes);
        }
        public void SelectHero() {
            if(!Record.Select(PreviewRole)) return;
            GearTab=1;
            SaveCareer();
            Show(Page.Gear);
        }
    }

    internal sealed partial class Overlay
    {
        static readonly int[] Accents={0x57d8ff,0xffae41,0xff7166,0xc8a7ff};
        static readonly Icon[] SkillMarks={Icon.Reload,Icon.Shield,Icon.Blade,Icon.Eye};
        static Icon WeaponMark(int id) => id==0?Icon.Pistol:id==5?Icon.Blade:id==6?Icon.Hammer:
            id==2 || id==4?Icon.Scatter:id==7?Icon.Target:Icon.Rifle;
        static string[] AbilityCard(int role,int id)
        {
            var card=Data.Cards[id];
            if(role!=2) return card;
            string desc;
            switch(id) {
                case 4:desc="近战间隔 -17% · 手枪快装扩容"; break;
                case 6:desc="斩击、震击和手枪均附加灼烧"; break;
                case 8:desc="近战范围 +0.55 米 · 手枪可贯穿"; break;
                case 10:desc="第一段斩击或满匣首发伤害 +80%"; break;
                case 14:desc="反击、重锤和瞄准伤害 +30%"; break;
                case 16:desc="每 4 次攻击命中标记 2 秒"; break;
                case 18:desc="每 4 次近战命中回复 12 护盾"; break;
                default:return card;
            }
            return new[]{card[0],desc,card[2]};
        }

        void Heroes(RemixGame game)
        {
            var profile=game.Record;
            int selected=game.PreviewRole;
            var role=Data.Roles[selected];
            Color accent=C(Accents[selected]);
            Panel(page,0,0,3700,2200,Alpha(Dark,.97f));
            Label(page,"角色",-580,-359,51,Sun,280,TextAnchor.MiddleLeft,false,2,true);
            Label(page,"已解锁   "+Career.Count(profile.Heroes)+" / 4",-244,-354,24,Aqua);
            Label(page,"出战中    "+Data.Roles[profile.role][0],529,-354,24,Paper,362,TextAnchor.MiddleRight);
            for(int i=0;i<4;++i) {
                int id=i;
                bool current=selected==id, unlocked=profile.CanPlay(id);
                var tile=ActionButton(page,"",-581,-207+138*i,286,115,current?accent:Slate,
                    ()=>{game.PreviewRole=id; game.Show(Page.Heroes);});
                var row=tile.transform;
                Label(row,Data.Roles[i][0],-12,-21,32,current?Dark:Paper,185,TextAnchor.MiddleLeft,false,0,true);
                Label(row,Data.Roles[i][2],-12,24,19,current?Dark:Sub,185,TextAnchor.MiddleLeft);
                Mark(row,i==profile.role?Icon.Tick:unlocked?Icon.Star:Icon.Clock,83,-7,36,current?Dark:unlocked?Aqua:Sub);
            }
            Panel(page,-85,1,632,546,C(0x222c45),25);
            Mark(page,Icon.Spark,-83,-18,481,Alpha(accent,.08f));
            var holder=Rect(page,"Role preview",-80,-10,1084,467);
            var image=holder.gameObject.AddComponent<RawImage>();
            image.raycastTarget=true;
            // Clip the wide weapon studio to the centre column so adjacent buttons remain clickable.
            var window=Rect(page,"Portrait",-85,0,605,506);
            window.gameObject.AddComponent<RectMask2D>();
            holder.SetParent(window,true);
            var turn=holder.gameObject.AddComponent<Turntable>();
            turn.Display(1,profile.PreviewSkin(selected),profile.PreviewMod(selected),true,null,selected,profile.KitFor(selected));
            Label(page,"拖动旋转   /   滚轮缩放",-85,245,18,Sub,462);
            Label(page,role[0],489,-251,40,accent,436,TextAnchor.MiddleLeft,false,1,true);
            Label(page,role[1]+"  ·  "+role[2],608,-247,21,Paper,221,TextAnchor.MiddleRight);
            for(int i=0;i<3;++i) {
                int slot=(i+1)%3;
                int id=Data.Loadouts[selected,slot];
                float y=-190+i*43;
                Panel(page,501,y,445,37,C(0x293655),10);
                Label(page,game.Key(Bind.Pistol+slot),312,y,19,Sun,72);
                Mark(page,WeaponMark(id),367,y,33,Aqua);
                var kit=profile.KitFor(selected);
                Label(page,id==0 && !kit.Upgraded(slot)?"小手枪  ·  无限备弹":kit.Weapon(selected,slot).Name,
                    556,y,21,kit.Upgraded(slot)?Sun:Paper,296,TextAnchor.MiddleLeft);
            }
            Label(page,"被动    "+role[3],496,-52,22,accent,436,TextAnchor.MiddleLeft);
            var info=Label(page,role[4],501,-9,18,Paper,444,TextAnchor.MiddleLeft);
            info.horizontalOverflow=HorizontalWrapMode.Wrap;
            info.rectTransform.sizeDelta=new Vector2(444,54);
            string help=selected==2?game.Key(Bind.Aim)+"  弹反 0.24 秒   /   失败僵直 0.4 秒":
                selected==0?"弹匣有余弹时，换弹时间缩短 24%":
                selected==1?"连续射击 12 发后达到最大稳定度":"瞄准命中后，全队共享 2.5 秒标记";
            Label(page,help,501,32,17,Sub,444,TextAnchor.MiddleLeft);
            var skill=Data.Skills[selected];
            var plate=Panel(page,501,172,454,220,C(0x202e47),14).transform;
            Panel(plate,-223,0,5,195,accent,3);
            Mark(plate,SkillMarks[selected],-185,-73,40,accent);
            Label(plate,skill[0],-55,-72,27,Paper,198,TextAnchor.MiddleLeft);
            string key=game.Key(Bind.Rage);
            Label(plate,key+"   /   "+Data.SkillTicks/Data.Hz+" 秒",114,-71,18,accent,180,TextAnchor.MiddleRight);
            var detail=Label(plate,skill[1],5,-13,18,Paper,412,TextAnchor.MiddleLeft);
            detail.horizontalOverflow=HorizontalWrapMode.Overflow;
            detail.rectTransform.sizeDelta=new Vector2(412,76);
            Panel(plate,1,35,404,1,Alpha(accent,.42f));
            Label(plate,skill[2]+"   +"+Data.StyleBonus,4,58,17,accent,410,TextAnchor.MiddleLeft);
            Label(plate,"每秒回复 "+Data.EnergyPerSecond+" 能量   ·   额外充能每 "+Data.StyleTicks/Data.Hz+" 秒一次",4,86,16,Sub,410,TextAnchor.MiddleLeft);
            bool can=profile.CanPlay(selected);
            Label(page,can?"已解锁   ·   "+role[5]:profile.Progress(selected),-188,351,23,can?Aqua:Sun,575);
            ActionButton(page,"返回",-589,351,238,60,Slate,game.CloseGear,false,22);
            ActionButton(page,!can?"尚未解锁":selected==profile.role?"整备装备":"选择并整备",550,351,337,71,
                can?Sun:Slate,game.SelectHero,can,25).interactable=can;
        }
    }
}
