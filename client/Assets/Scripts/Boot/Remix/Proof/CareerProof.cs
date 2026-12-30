using System;
using System.IO;
using UnityEngine;

namespace Ac.Remix
{
    internal sealed partial class RemixGame
    {
        static void VerifyBindings()
        {
            var restored=new KeyCode[DefaultKeys.Length];
            // Exercise the real reader without touching the player's registry.
            void Check(int revision,KeyCode pistol,KeyCode primary,KeyCode secondary,
                       KeyCode expectedPistol,KeyCode expectedPrimary,KeyCode expectedSecondary)
            {
                LoadBindings(restored,(key,fallback)=>{
                    switch(key) {
                        case "ac4.slotOrder":return revision;
                        case "ac4.key.5":return (int)KeyCode.C;
                        case "ac4.key.12":return (int)pistol;
                        case "ac4.key.13":return (int)primary;
                        case "ac4.key.14":return (int)secondary;
                        default:return fallback;
                    }
                });
                if(restored[(int)Bind.Pistol]!=expectedPistol || restored[(int)Bind.Primary]!=expectedPrimary ||
                   restored[(int)Bind.Secondary]!=expectedSecondary || restored[(int)Bind.Dash]!=KeyCode.C)
                    throw new InvalidOperationException("slot migration");
            }
            const KeyCode a=KeyCode.Alpha1,b=KeyCode.Alpha2,d=KeyCode.Alpha3;
            Check(0,a,b,d,d,a,b);
            Check(0,KeyCode.Mouse4,b,d,KeyCode.Mouse4,b,d);
            Check(0,b,a,d,b,a,d);
            Check(1,a,b,d,a,b,d);
            LoadBindings(restored,(key,fallback)=>key=="ac4.key.5"?(int)KeyCode.H:fallback);
            if(restored[(int)Bind.Dash]!=KeyCode.H || restored[(int)Bind.Gadget]==KeyCode.H)
                throw new InvalidOperationException("new gadget key replaced a custom binding");
            LoadBindings(restored,(key,fallback)=>key=="ac4.key.5"?(int)KeyCode.Space:
                key=="ac4.key.16"?(int)KeyCode.C:key=="ac4.key.19"?(int)KeyCode.Tab:fallback);
            if(restored[(int)Bind.Tool]!=KeyCode.C || restored[(int)Bind.Gadget]!=KeyCode.Tab ||
               restored[(int)Bind.Jump]!=KeyCode.Space || restored[(int)Bind.Dash]==KeyCode.C ||
               restored[(int)Bind.Scores]==KeyCode.Tab) throw new InvalidOperationException("movement collision");
            LoadBindings(restored,(key,fallback)=>key=="ac4.key.5"?(int)KeyCode.Space:fallback);
            for(int i=0;i<restored.Length;++i)
                if(restored[i]!=DefaultKeys[i]) throw new InvalidOperationException("new bindings");
            Debug.Log("[proof] default slots, legacy upgrade and custom bindings verified");
        }
        void VerifyCareer()
        {
            VerifyBindings();
            string file=Path.Combine(proof,"legacy-check.json");
            void Require(bool valid) { if(!valid) throw new InvalidOperationException("career migration"); }
            File.WriteAllText(file,@"{""format"":1,""kills"":49,""runs"":8,""wins"":0,""mods"":13,
                ""tool"":2,""contract"":3,""maps"":11,""skin"":3,""title"":3,""bestWave"":2,""highScore"":3790,""defeated"":[7,2,0,0,0,1],""bosses"":35}");
            var old=Career.Open(file);
            Require(!old.Changed && old.Heroes==1 && !old.Select(1) && !old.Select(2) && !old.Select(3) &&
                    old.coins==Data.StartingCoins && old.Kit.Packed==0);
            Require(old.defeated.Length==15 && old.defeated[0]==7 && old.defeated[5]==1 &&
                    old.defeated[6]==0 && old.bosses==35);
            old.defeated[14]=3;
            old.bosses|=1<<14;
            old.kills++;
            Require(old.Heroes==3 && old.Select(1) && old.mods==0 && old.skin==0);
            old.SetMod(1,3); old.tool=1; old.contract=1;
            old.breaks++;
            Require(old.Heroes==7 && old.Select(2) && old.tool==0);
            old.SetMod(2,2);
            old.Result(new State {Result=Outcome.Victory},new Player(),0,0,0);
            Require(old.Heroes==15 && old.Select(3));
            old.skin=old.title=1;
            Require(old.Save(file) && !old.Changed);
            string expected=File.ReadAllText(file);
            File.Copy(file,file+".bak",true);
            File.WriteAllText(file,@"{""format"":0}");
            string preview=Path.Combine(proof,"independent-preview","career-v1.json");
            var copy=Career.OpenPreview(file,preview,out bool failed);
            Require(!failed && copy.coins==old.coins && copy.mods==old.mods && copy.role==old.role &&
                File.ReadAllText(file)==@"{""format"":0}" && File.ReadAllText(file+".bak")==expected);
            copy.coins=0;
            Require(copy.Save(preview) && Career.OpenPreview(file,preview,out failed).coins==0 && !failed &&
                File.ReadAllText(file)==@"{""format"":0}" && File.ReadAllText(file+".bak")==expected);
            Debug.Log("[proof] preview import and separate wallet verified");
            var data=Career.Open(file);
            Require(File.ReadAllText(file)==expected && File.ReadAllText(file+".bak")==expected);
            Require(data.defeated[14]==3 && data.defeated[0]==7 && data.bosses==(35|(1<<14)));
            Require(data.Heroes==15 && data.role==3 && data.skin==1 && data.title==1 && data.highScore==3790 &&
                data.kills==50 && data.runs==9 && data.wins==1 && data.maps==11 && data.bestWave==2);
            Require(data.Select(2) && data.Mod(2)==2 && data.Mod(1)==0 && data.tool==0);
            Require(data.Select(1) && data.Mod(1)==3 && data.tool==1 && data.contract==1);
            Require(data.Select(0) && data.mods==13 && data.tool==2 && data.contract==3 && data.skin==3 && data.title==3);
            Require(data.Save(file) && !data.Changed && Career.Open(file).role==0);
            Debug.Log("[proof] legacy gear, independent roles, unlock and backup verified");
        }
    }
}
