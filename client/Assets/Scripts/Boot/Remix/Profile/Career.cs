using System;
using System.IO;
using UnityEngine;

namespace Ac.Remix
{
    [Serializable]
    internal sealed partial class Career
    {
        public int format=1, runs, wins, tours, shots, hits, kills, rescues, bestWave, highScore, maps;
        public int mods, contract, tool, skin, title;
        public int role, breaks;
        public int[] outfits = new int[4];
        public bool CanPlay(int id) => id==0 || id==1 && kills>=50 || id==2 && breaks>0 || id==3 && wins>0;
        public int Heroes => 1|(CanPlay(1)?2:0)|(CanPlay(2)?4:0)|(CanPlay(3)?8:0);
        public string Progress(int id) => id==1 ? "累计击杀  "+Math.Min(kills,50)+" / 50" : Data.Roles[id][5];
        public int PreviewSkin(int id) => id==role?skin:(outfits[id]>>11)&7;
        public int PreviewMod(int id) => id==role?Mod(1):(outfits[id]>>2)&3;
        void StoreOutfit() {
            outfits[role]=mods|(tool<<6)|(contract<<8)|(skin<<11)|(title<<14);
        }
        void ValidateOutfit() {
            mods&=63;
            tool=Mathf.Clamp(tool,0,Data.Tools.Length-1);
            contract=Mathf.Clamp(contract,0,Data.Contracts.Length-1);
            if(!Unlocked(title)) title=0;
            if(!Unlocked(skin)) skin=0;
        }
        public bool Select(int id) {
            if(id<0 || id>=4 || !CanPlay(id)) return false;
            StoreOutfit();
            role=id;
            int packed=outfits[id];
            mods=packed&63; tool=(packed>>6)&3; contract=(packed>>8)&7;
            skin=(packed>>11)&7; title=(packed>>14)&7;
            ValidateOutfit();
            return true;
        }
        [NonSerialized] bool recovered;
        [NonSerialized] string loaded;
        public bool Changed => loaded!=JsonUtility.ToJson(this);
        public int cards, relics, foes, bosses, pigs;
        public int[] defeated=new int[Data.BossCount];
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
        public int Result(State s,Player p,int mapsSeen,int elitesSeen,int bossSeen)
        {
            if(s.PvP) return 0;
            ++runs; shots+=p.Shots;hits+=p.Hits;rescues+=p.Rescues;
            maps|=mapsSeen;cards|=(int)p.Cards;relics|=p.Relics;foes|=elitesSeen;bosses|=bossSeen;
            if(s.Result==Outcome.Victory || (s.Result==Outcome.Evacuated && s.Wave>1)) {
                ++wins;
                if(s.Mode==Mode.Tour) ++tours;
            }
            if(s.Mode==Mode.Endless) bestWave=Math.Max(bestWave,s.Wave-1);
            highScore=Math.Max(highScore,s.Score);
            int earned=Math.Min(int.MaxValue-coins,Earnings(s,p));
            coins+=earned;
            return earned;
        }
        public static Career Open(string file,bool repair=true)
        {
            foreach(string path in new[]{file,file+".bak"})
            {
                if(!File.Exists(path)) continue;
                try {
                    var data=JsonUtility.FromJson<Career>(File.ReadAllText(path));
                    if(data==null || data.format!=1 || data.runs<0 || data.wins<0 || data.wins>data.runs ||
                       !data.ReadShop()) continue;
                    Array.Resize(ref data.defeated,Data.BossCount);
                    data.maps&=63;data.cards&=0xffffff;data.mods&=63;data.relics&=63;data.bosses&=(1<<Data.BossCount)-1;data.foes&=63;data.pigs&=63;
                    if(data.outfits==null || data.outfits.Length!=4) data.outfits=new int[4];
                    data.breaks=Math.Max(0,data.breaks);
                    if(!data.CanPlay(data.role)) data.role=0;
                    data.ValidateOutfit();
                    // 3.0 archives only have the top-level equipment. Keep it on Chen.
                    data.StoreOutfit();
                    for(int i=0;i<4;++i) {
                        if(!data.Unlocked(data.PreviewSkin(i))) data.outfits[i]&=~(7<<11);
                    }
                    for(int i=0;i<Data.BossCount;i++) data.defeated[i]=Math.Max(0,data.defeated[i]);
                    data.recovered=path!=file;
                    data.loaded=JsonUtility.ToJson(data);
                    if(data.recovered && repair) {
                        // Restore the exact original bytes, including 3.0.x fields, before any edits.
                        string temp=file+".recover";
                        try {
                            File.Copy(path,temp,true);
                            if(File.Exists(file)) File.Replace(temp,file,null);
                            else File.Move(temp,file);
                            data.recovered=false;
                        } catch(Exception e) { Debug.LogWarning("[profile] "+e.Message); }
                        Debug.Log("[profile] recovered backup");
                    }
                    return data;
                }
                catch(Exception e) {Debug.LogWarning("[profile] "+e.Message);}
            }
            return new Career();
        }
        // A standalone preview may outlive or precede the installed game. Seed
        // once, without even repairing a damaged primary in the release profile.
        public static Career OpenPreview(string original,string preview,out bool failed)
        {
            failed=false;
            if(File.Exists(preview) || File.Exists(preview+".bak")) return Open(preview);
            var copy=Open(original,false);
            failed=!copy.Save(preview);
            return copy;
        }
        public bool Save(string file)
        {
            StoreOutfit();
            string temp=file+".tmp";
            try {
                Directory.CreateDirectory(Path.GetDirectoryName(file));
                File.WriteAllText(temp,JsonUtility.ToJson(this,true));
                // A corrupt primary must never overwrite the last good backup.
                if(File.Exists(file)) File.Replace(temp,file,recovered?null:file+".bak");
                else File.Move(temp,file);
                recovered=false;
                loaded=JsonUtility.ToJson(this);
                return true;
            }
            catch(Exception e) { Debug.LogWarning("[profile] "+e.Message);return false; }
        }
    }

    internal sealed partial class RemixGame
    {
        string careerFile;
        int runMaps,runFoes,runPigs,runBosses, creditedKills, creditedBreaks, previousCoats,previousHeroes;
        float heroToastUntil;
        string heroMessage="";
        public string HeroToast => Clock<heroToastUntil?heroMessage:"";
        public string HeroRewards {get;private set;}="";
        uint trackedRun,recordedRun;
        readonly int[] trackedBossWins=new int[Data.BossCount];
        public int NewUnlocks {get;private set;}
        public int EarnedCoins {get;private set;}
        public Career Record {get;private set;}
        public bool SaveWarning {get;private set;}
        void ReadCareer()
        {
            string folder=Testing?Arg("-remixProof")??Application.temporaryCachePath:Application.persistentDataPath;
            careerFile=Path.Combine(folder,"career-v1.json");
            if(StandalonePreview && (!Testing || Arg("-proofPreview")=="1")) {
                string original=careerFile;
                careerFile=Path.Combine(folder,"preview-"+Edition.Version,"career-v1.json");
                Record=Career.OpenPreview(original,careerFile,out bool failed);
                SaveWarning=failed;
                if(Testing && !failed && !Record.Changed) Debug.Log("[proof] standalone preview profile ready");
            } else Record=Career.Open(careerFile);
            if(Testing) {
                if(int.TryParse(Arg("-proofRole"),out int role) && role>=0 && role<4) {
                    // Only the isolated proof profile receives the requested unlock prerequisites.
                    if(role==1) Record.kills=Math.Max(50,Record.kills);
                    if(role==2) Record.breaks=Math.Max(1,Record.breaks);
                    if(role==3) { Record.wins=Math.Max(1,Record.wins); Record.runs=Math.Max(1,Record.runs); }
                    Record.Select(role);
                }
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
            if(session.State.PvP) {SubmitStyle();return;}
            Press(Op.Loadout,96+Record.role);
            Press(Op.Loadout,Record.tool);
            Press(Op.Loadout,8+Record.contract);
            Press(Op.Loadout,16+Record.mods);
            Press(Op.Loadout,80+Record.skin);
            Press(Op.Loadout,88+Record.title);
            Press(Op.Kit,Record.Kit.Packed);
        }
        static string NamesOf(int mask)
        {
            string names="";
            for(int i=1;i<4;++i) if((mask&(1<<i))!=0) names+=(names.Length>0?"、":"")+Data.Roles[i][0];
            return names;
        }
        void Progress(State s)
        {
            if(s.PvP || s.Run!=trackedRun || s.Run==0 || s.Phase==Phase.Lobby) return;
            int heroes=Record.Heroes;
            int kills=session.Me.Kills;
            if(kills>creditedKills) { Record.kills+=kills-creditedKills; creditedKills=kills; }
            if(s.Breaks>creditedBreaks) { Record.breaks+=s.Breaks-creditedBreaks; creditedBreaks=s.Breaks; }
            if(Record.Heroes==heroes) return;
            heroMessage="已解锁  "+NamesOf(Record.Heroes & ~heroes)+"   ·   下一局可用";
            heroToastUntil=Clock+4.5f;
            SaveCareer();
            if(Testing) Debug.Log("[proof] "+heroMessage);
        }
        void Track(State s)
        {
            if(s.PvP) {RecordDuel(s); return;}
            if(s.Run==0) return;
            if(trackedRun!=s.Run) {
                creditedKills=creditedBreaks=0;
                previousCoats=Record.Owned; previousHeroes=Record.Heroes;
                HeroRewards=heroMessage=""; heroToastUntil=0;
                Array.Clear(trackedBossWins,0,trackedBossWins.Length);
                trackedRun=s.Run; runMaps=runFoes=runPigs=runBosses=NewUnlocks=EarnedCoins=0;
            }
            Progress(s);
            if(s.Phase==Phase.Fight) {
                runMaps|=1<<s.Map;
                if(s.Goal==Goal.King || s.Goal==Goal.Captain) runBosses|=1<<s.BossId;
            }
            for(int i=0;i<Data.BossCount;++i) {
                int wins=s.Defeated[i]-trackedBossWins[i];
                if(wins<=0) continue;
                trackedBossWins[i]=s.Defeated[i];
                Record.defeated[i]+=wins;
                Record.bosses|=1<<i;
                SaveCareer();
            }
            if(s.Phase!=Phase.Result || recordedRun==s.Run) return;
            recordedRun=s.Run;
            Record.pigs|=runPigs;
            EarnedCoins=Record.Result(s,session.Me,runMaps,runFoes,runBosses);
            NewUnlocks=Record.Owned & ~previousCoats;
            HeroRewards=NamesOf(Record.Heroes & ~previousHeroes);
            SaveCareer();
            if(Testing) {
                var disk=Career.Open(careerFile);
                bool saved=JsonUtility.ToJson(Record)==JsonUtility.ToJson(disk);
                Debug.Log("[proof] career readback="+saved+" runs="+disk.runs+" skins="+disk.Owned+
                    " relics="+disk.relics+" cards="+disk.cards+" elites="+disk.foes+" pigs="+disk.pigs);
                if(!saved) {Debug.LogError("[proof] career write"); Application.Quit(4);}
            }
        }
    }
}
