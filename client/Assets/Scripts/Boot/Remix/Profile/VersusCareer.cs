using System;
using System.IO;
using UnityEngine;

namespace Ac.Remix
{
    [Serializable]
    internal sealed class VersusLine
    {
        public int played, won, lost, tied, kills, deaths, assists, best, damage, mvps;
        public string Rate=>played==0?"—":(100.0*won/played).ToString("0.#")+"%";
        public bool Valid=>played>=0 && won>=0 && lost>=0 && tied>=0 && won+lost+tied==played &&
            kills>=0 && deaths>=0 && assists>=0 && best>=0 && best<=kills && damage>=0 && mvps>=0 && mvps<=played;
        public void Tally(Player p,int winner,bool mvp)
        {
            played++;
            if(winner==2) tied++;
            else if(winner==p.Side) won++;
            else lost++;
            if(mvp) mvps++;
            kills+=p.Kills;deaths+=p.Deaths;assists+=p.Assists;
            best=Math.Max(best,p.Best);
            damage+=p.Damage;
        }
    }

    // No career, unlock, currency or loadout fields are shared with co-op.
    [Serializable]
    internal sealed class VersusCareer
    {
        public int version=1;
        public VersusLine total=new VersusLine();
        public VersusLine[] roles={new VersusLine(),new VersusLine(),new VersusLine(),new VersusLine()};
        public string[] matches=new string[64];
        [NonSerialized] bool backup;
        bool Valid() {
            if(version!=1 || total==null || !total.Valid || roles==null || roles.Length!=4 ||
               matches==null || matches.Length!=64) return false;
            int count=0;
            foreach(var line in roles) {
                if(line==null || !line.Valid) return false;
                count+=line.played;
            }
            return count==total.played;
        }
        public bool Record(State s,int seat,int code)
        {
            if(!s.PvP || s.Phase!=Phase.Result || s.Winner<0 || s.Run==0) return false;
            var me=s.Players[seat];
            if(!me.Present || me.Departed) return false;
            string id=code+"-"+s.Run+"-"+s.Instance;
            if(Array.IndexOf(matches,id)>=0) return false;
            matches[total.played%matches.Length]=id;
            total.Tally(me,s.Winner,s.MVP==seat);
            roles[me.Role].Tally(me,s.Winner,s.MVP==seat);
            return true;
        }
        public static VersusCareer Open(string file)
        {
            foreach(string path in new[]{file,file+".bak"}) {
                if(!File.Exists(path)) continue;
                try {
                    var data=JsonUtility.FromJson<VersusCareer>(File.ReadAllText(path));
                    if(data==null || !data.Valid()) continue;
                    data.backup=path!=file;
                    return data;
                } catch(Exception ex) {Debug.LogWarning("[versus] "+ex.Message);}
            }
            return new VersusCareer();
        }
        public bool Save(string file)
        {
            try {
                string temp=file+".tmp";
                Directory.CreateDirectory(Path.GetDirectoryName(file));
                File.WriteAllText(temp,JsonUtility.ToJson(this,true));
                if(File.Exists(file)) File.Replace(temp,file,backup?null:file+".bak");
                else File.Move(temp,file);
                backup=false;
                return true;
            } catch(Exception ex) {Debug.LogWarning("[versus] "+ex.Message);return false;}
        }
    }

    internal sealed partial class RemixGame
    {
        public VersusCareer Duels {get;private set;}
        public bool DuelSaveWarning {get;private set;}
        string duelFile;
        void ReadDuels()
        {
            duelFile=Path.Combine(Path.GetDirectoryName(careerFile),"versus-v1.json");
            Duels=VersusCareer.Open(duelFile);
        }
        void RecordDuel(State s)
        {
            if(!Duels.Record(s,session.Slot,session.Code)) return;
            DuelSaveWarning=!Duels.Save(duelFile);
            if(Testing) Debug.Log("[versus] career played="+Duels.total.played+" saved="+!DuelSaveWarning);
        }
        public void ChooseHero(int id)
        {
            if(!InRoom || !session.State.PvP || session.Me.Ready || session.Pending ||
               session.State.CountSide(session.Me.Side,id)>=2 || id==session.Me.Role) return;
            Press(Op.Hero,id);
            gearDirty=true;
        }
        void SubmitStyle()
        {
            if(session.Me.Ready) return;
            int id=session.Me.Role;
            int suit=Record.KitFor(id).Suit, skin=Record.PreviewSkin(id);
            if(session.Me.Kit.Suit!=suit || session.Me.Skin!=skin)
                Press(Op.Style,(suit<<3)|skin);
        }
    }
}
