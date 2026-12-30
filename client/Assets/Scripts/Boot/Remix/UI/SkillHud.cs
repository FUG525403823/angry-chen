using UnityEngine;
using UnityEngine.UI;
using static Ac.Remix.Art;

namespace Ac.Remix
{
    internal sealed partial class Overlay
    {
        static readonly string[] SkillUse={"切枪补满","团队护盾","连斩追击","瞄准贯穿"};
        static readonly string[] SkillBonus={"交替命中","稳守援护","近战技巧","精准狙击"};
        Text skillState,skillBonus,skillKey;
        PanelInk skillCap;
        Color skillTone;
        int lastSkillState;
        void SkillHud(RemixGame game,Player p,float shift)
        {
            skillTone=C(Accents[p.Role]);
            rage=new Ability(page,SkillMarks[p.Role],shift,skillTone,72);
            string key=game.Key(Bind.Rage);
            float w=Mathf.Clamp(15+key.Length*10,33,110);
            var box=Panel(page,shift,302,w+184,36,Alpha(Dark,.9f),9).transform;
            skillCap=Panel(box,-83,0,w,24,skillTone,5);
            skillKey=Label(box,key,-83,0,key.Length>7?13:16,Dark,w);
            skillState=Label(box,"",w*.5f,0,17,Paper,172);
            skillBonus=Label(page,"",shift,266,18,skillTone,324,TextAnchor.MiddleCenter,false,2);
            skillBonus.text=SkillBonus[p.Role]+"   +"+Data.StyleBonus;
            lastSkillState=-1;
        }
        void RefreshSkill(State s,Player p)
        {
            int duration=s.PvP?Data.PvSkillDuration:Data.SkillTicks+(((p.Cards & (1u<<5))!=0?3:0)+(p.Tactic==3?2:0))*Data.Hz;
            bool running=p.Fury>0;
            bool ready=!running && p.Rage>=100 && p.Hp>0 && !s.Carrying && p.Stagger==0 && p.Parry==0;
            rage.Set(running?p.Fury/(float)duration:p.Rage*.01f,p.Fury,running);
            int code=running?102:ready?101:p.Rage;
            if(lastSkillState!=code) {
                lastSkillState=code;
                string name=s.PvP?DuelSkills[p.Role]:Data.Skills[p.Role][0];
                skillState.text=running?name+"  ·  "+(s.PvP && p.Role==3?"视野标记":SkillUse[p.Role]):
                    ready?name+"   已就绪":name+"   "+p.Rage+"%";
                skillState.color=running?Paper:ready?skillTone:Sub;
                skillCap.color=ready?skillTone:Slate;
                skillKey.color=ready?Dark:Paper;
            }
            float shown=(Data.StyleTicks-s.StyleLock)/(float)Data.Hz;
            float glow=!running && p.Hp>0?Mathf.Clamp01((1.1f-shown)*3):0;
            skillBonus.enabled=glow>0;
            if(glow>0) skillBonus.color=Alpha(skillTone,glow);
        }
    }
}
