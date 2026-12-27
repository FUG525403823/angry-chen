using System;
using System.IO;
using UnityEngine;

namespace Ac.Remix
{
    internal sealed partial class RemixGame
    {
        void VerifyCareer()
        {
            string file=Path.Combine(proof,"legacy-check.json");
            void Require(bool valid) { if(!valid) throw new InvalidOperationException("career migration"); }
            File.WriteAllText(file,@"{""format"":1,""kills"":49,""runs"":8,""wins"":0,""mods"":13,
                ""tool"":2,""contract"":3,""maps"":11,""skin"":3,""title"":3,""bestWave"":2,""highScore"":3790}");
            var old=Career.Open(file);
            Require(!old.Changed && old.Heroes==1 && !old.Select(1) && !old.Select(2) && !old.Select(3));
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
            var data=Career.Open(file);
            Require(File.ReadAllText(file)==expected && File.ReadAllText(file+".bak")==expected);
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
