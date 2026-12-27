using System;
using System.IO;
using UnityEngine;

namespace Ac.Remix
{
    [Serializable]
    internal sealed class Career
    {
        public int format=1, runs, wins, tours, shots, hits, kills, rescues, bestWave, highScore, maps;
        public int mods, contract, tool, skin, title;
        [NonSerialized] bool recovered;
        public int cards, relics, foes, bosses;
        public int[] defeated=new int[6];
        public static readonly string[] Coats={"原色","薄荷","日出","星云","绯樱","极昼"};
        public static readonly string[] Titles={"新兵","突围者","王牌","领航员","守夜人","羊王克星"};
        public static readonly string[] Unlocks={"初始","赢下一局","累计 100 击杀","踏入 3 张地图","打完无尽第 5 波","远征通关"};
        public static int Count(int mask)
        {
            int n=0;
            for(uint v=(uint)mask;v!=0;v&=v-1) n++;
            return n;
        }
        public bool Unlocked(int i)
        {
            switch(i) {
                case 0:return true;
                case 1:return wins>0;
                case 2:return kills>=100;
                case 3:return Count(maps)>=3;
                case 4:return bestWave>=5;
                case 5:return tours>0;
                default:return false;
            }
        }
        public int Owned {
            get { int v=0;for(int i=0;i<6;i++) if(Unlocked(i))v|=1<<i;return v; }
        }
        public int Mod(int gun) => (mods>>(gun*2))&3;
        public void SetMod(int gun,int value)
        {
            int shift=gun*2;
            mods=(mods & ~(3<<shift)) | ((value&3)<<shift);
        }
        public void Result(State s,Player p,int mapsSeen,int elitesSeen,int bossSeen)
        {
            ++runs; shots+=p.Shots;hits+=p.Hits;kills+=p.Kills;rescues+=p.Rescues;
            maps|=mapsSeen;cards|=(int)p.Cards;relics|=p.Relics;foes|=elitesSeen;bosses|=bossSeen;
            if(s.Result==Outcome.Victory || (s.Result==Outcome.Evacuated && s.Wave>1)) {
                ++wins;
                if(s.Mode==Mode.Tour) ++tours;
            }
            if(s.Mode==Mode.Endless) bestWave=Math.Max(bestWave,s.Wave-1);
            highScore=Math.Max(highScore,s.Score);
        }
        public static Career Open(string file)
        {
            foreach(string path in new[]{file,file+".bak"})
            {
                if(!File.Exists(path)) continue;
                try {
                    var data=JsonUtility.FromJson<Career>(File.ReadAllText(path));
                    if(data==null || data.format!=1 || data.runs<0 || data.wins<0 || data.wins>data.runs) continue;
                    if(data.defeated==null || data.defeated.Length!=6) data.defeated=new int[6];
                    data.maps&=63;data.cards&=0xffffff;data.mods&=63;data.relics&=63;data.bosses&=63;data.foes&=63;
                    data.tool=Mathf.Clamp(data.tool,0,Data.Tools.Length-1);
                    data.contract=Mathf.Clamp(data.contract,0,Data.Contracts.Length-1);
                    if(!data.Unlocked(data.title)) data.title=0;
                    if(!data.Unlocked(data.skin)) data.skin=0;
                    data.recovered=path!=file;
                    if(data.recovered) Debug.Log("[profile] recovered backup");
                    return data;
                }
                catch(Exception e) {Debug.LogWarning("[profile] "+e.Message);}
            }
            return new Career();
        }
        public bool Save(string file)
        {
            string temp=file+".tmp";
            try {
                Directory.CreateDirectory(Path.GetDirectoryName(file));
                File.WriteAllText(temp,JsonUtility.ToJson(this,true));
                // A corrupt primary must never overwrite the last good backup.
                if(File.Exists(file)) File.Replace(temp,file,recovered?null:file+".bak");
                else File.Move(temp,file);
                recovered=false;
                return true;
            }
            catch(Exception e) { Debug.LogWarning("[profile] "+e.Message);return false; }
        }
    }

    internal sealed partial class RemixGame
    {
        string careerFile;
        int runMaps,runFoes,runBosses;
        uint trackedRun,recordedRun;
        readonly int[] trackedBossWins=new int[6];
        public int NewUnlocks {get;private set;}
        public Career Record {get;private set;}
        public bool SaveWarning {get;private set;}
        void ReadCareer()
        {
            careerFile=Path.Combine(Testing?Arg("-remixProof")??Application.temporaryCachePath:
                Application.persistentDataPath,"career-v1.json");
            Record=Career.Open(careerFile);
            if(Testing) {
                if(int.TryParse(Arg("-proofTool"),out int tool)) Record.tool=Mathf.Clamp(tool,0,2);
                if(int.TryParse(Arg("-proofContract"),out int risk)) Record.contract=Mathf.Clamp(risk,0,6);
                if(int.TryParse(Arg("-proofMods"),out int mods)) Record.mods=mods&63;
                Debug.Log("[proof] profile loaded runs="+Record.runs+" skins="+Record.Owned);
            }
        }
        public void SaveCareer() {SaveWarning=!Record.Save(careerFile);}
        bool gearDirty;
        void SubmitGear()
        {
            gearDirty=session.Resuming || session.Pending;
            if(gearDirty) return;
            Press(Op.Loadout,Record.tool);
            Press(Op.Loadout,8+Record.contract);
            Press(Op.Loadout,16+Record.mods);
            Press(Op.Loadout,80+Record.skin);
            Press(Op.Loadout,88+Record.title);
        }
        void Track(State s)
        {
            if(s.Run==0) return;
            if(trackedRun!=s.Run) {
                Array.Clear(trackedBossWins,0,6);
                trackedRun=s.Run; runMaps=runFoes=runBosses=NewUnlocks=0;
            }
            if(s.Phase==Phase.Fight) {
                runMaps|=1<<s.Map;
                if(s.Goal==Goal.King || s.Goal==Goal.Captain) runBosses|=1<<s.Map;
            }
            for(int i=0;i<6;++i) {
                int wins=s.Defeated[i]-trackedBossWins[i];
                if(wins<=0) continue;
                trackedBossWins[i]=s.Defeated[i];
                Record.defeated[i]+=wins;
                Record.bosses|=1<<i;
                SaveCareer();
            }
            if(s.Phase!=Phase.Result || recordedRun==s.Run) return;
            recordedRun=s.Run;
            int before=Record.Owned;
            Record.Result(s,session.Me,runMaps,runFoes,runBosses);
            NewUnlocks=Record.Owned & ~before;
            SaveCareer();
            if(Testing) {
                var disk=Career.Open(careerFile);
                bool saved=JsonUtility.ToJson(Record)==JsonUtility.ToJson(disk);
                Debug.Log("[proof] career readback="+saved+" runs="+disk.runs+" skins="+disk.Owned+
                    " relics="+disk.relics+" cards="+disk.cards+" elites="+disk.foes);
                if(!saved) {Debug.LogError("[proof] career write"); Application.Quit(4);}
            }
        }
    }
}
