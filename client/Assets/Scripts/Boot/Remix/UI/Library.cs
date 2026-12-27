using UnityEngine;
using static Ac.Remix.Art;

namespace Ac.Remix
{
    internal sealed partial class Overlay
    {
        static readonly string[] Sections={"战绩","精准","冲锋","控场","援护","遗物","精英","首领"};
        static readonly Icon[] CardMarks={
            Icon.Target,Icon.Dash,Icon.Bolt,Icon.Heart,Icon.Stack,Icon.Rage,Icon.Spark,Icon.Shield,
            Icon.Rifle,Icon.Snow,Icon.Pistol,Icon.Clock,Icon.Star,Icon.Med,Icon.Crosshair,Icon.Horns,
            Icon.Flag,Icon.Heart,Icon.Reload,Icon.Bolt,Icon.Snow,Icon.Crate,Icon.Dash,Icon.Shield
        };
        static readonly Icon[] RelicMarks={Icon.Heart,Icon.Dash,Icon.Star,Icon.Crate,Icon.Bolt,Icon.Book};
        static Color GroupColor(int id)
        {
            switch(Data.Cards[id][2]) {
                case "精准猎手":return Sun;
                case "破阵冲锋":return C(0xff7054);
                case "控场连锁":return C(0xad9eff);
                default:return Aqua;
            }
        }
        void Library(RemixGame game)
        {
            var p=game.Record;
            int tab=game.LibraryTab;
            Panel(page,0,0,3600,2400,Alpha(Dark,.96f));
            Label(page,"档案",-637,-359,51,Sun,311,TextAnchor.MiddleCenter,false,2,true);
            for(int i=0;i<Sections.Length;++i) {
                int k=i;bool on=tab==i;
                ActionButton(page,Sections[i],-397+i*152,-354,134,54,on?Sun:Slate,
                    ()=>{game.LibraryTab=k;game.Show(Page.Library);},on,22);
            }
            if(tab==7) {
                BossGuide(game);
                return;
            }
            if(tab==0) {
                string[] headings={"行动","胜利","击杀","命中率","救援","远征通关","无尽最高波","最高分"};
                int[] values={p.runs,p.wins,p.kills,p.shots==0?0:(int)(p.hits*100L/p.shots),
                              p.rescues,p.tours,p.bestWave,p.highScore};
                Icon[] marks={Icon.Map,Icon.Crown,Icon.Skull,Icon.Target,Icon.Med,Icon.Flag,Icon.Bolt,Icon.Star};
                for(int i=0;i<8;i++) {
                    float x=(i%4-1.5f)*365,y=i<4?-149:60;
                    Panel(page,x,y,337,179,C(0x262f4c),16);
                    Mark(page,marks[i],x-110,y-42,40,Aqua);
                    Label(page,headings[i],x+10,y-41,21,Sub);
                    Digits(page,values[i]+(i==3?"%":""),x,y+24,53,Paper,316);
                }
                Panel(page,0,233,1426,77,C(0x263956),12);
                Label(page,"地图   "+Career.Count(p.maps)+" / 6          强化   "+Career.Count(p.cards)+
                    " / 24          遗物   "+Career.Count(p.relics)+" / 6          涂装   "+Career.Count(p.Owned)+" / 6",0,232,24,Aqua);
            } else {
                int found=0;
                for(int i=0;i<(tab<5?24:6);i++) {
                    if(tab<5 && !Data.Cards[i][2].StartsWith(Sections[tab],System.StringComparison.Ordinal) &&
                        !(tab==2 && Data.Cards[i][2]=="破阵冲锋")) continue;
                    int flags=tab<5?p.cards:tab==5?p.relics:tab==6?p.foes:p.bosses;
                    bool got=(flags&(1<<i))!=0;
                    int index=found++;
                    float x=(index%3-1)*486, y=index<3?-141:131;
                    string[] words=tab<5?AbilityCard(p.role,i):tab==5?Data.Relics[i]:tab==6?Data.Elites[i]:
                        new[]{Data.Maps[i].Boss,Data.Maps[i].Name};
                    var accent=tab<5?GroupColor(i):tab==5?Sun:tab==6?Coral:Aqua;
                    Panel(page,x,y,457,237,C(0x28324c),24);
                    Panel(page,x-1,y-115,456,6,got?accent:Slate);
                    if(tab>=6) {
                        Mark(page,Icon.Spark,x-116,y,206,Alpha(accent,.12f));
                        var portrait=Picture(page,game,(tab==6?12:6)+i,x-116,y,249,166);
                        if(!got) portrait.color=new Color(.66f,.75f,.83f);
                        Label(page,words[0],x+78,y-14,25,got?accent:Paper,244);
                        var desc=Label(page,words[1],x+81,y+40,18,Sub,221);
                        desc.horizontalOverflow=UnityEngine.HorizontalWrapMode.Wrap;
                        desc.rectTransform.sizeDelta=new Vector2(221,65);
                    } else {
                        Mark(page,tab<5?CardMarks[i]:RelicMarks[i],x,y-55,72,got?accent:Sub);
                        Label(page,words[0],x,y+14,28,Paper);
                        Label(page,words[1],x,y+66,19,Sub);
                    }
                    if(got) Mark(page,Icon.Tick,x+179,y-65,29,Aqua);
                }
            }
            Label(page,tab==0?Career.Titles[p.title]:tab<5?"已装备过的强化会点亮":"已发现的条目会点亮",-459,352,21,Sub,470,TextAnchor.MiddleLeft);
            ActionButton(page,"返回",574,352,272,68,Sun,game.CloseLibrary,true);
        }
    }
}
