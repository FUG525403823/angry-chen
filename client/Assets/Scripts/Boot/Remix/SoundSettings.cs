using System;
using UnityEngine;
using UnityEngine.UI;
using static Ac.Remix.Art;

namespace Ac.Remix
{
    internal sealed partial class RemixGame
    {
        // Live sliders use linear gain. A proof run cannot raise the user's
        // volume or persist its own test settings, even if the game was loud.
        public int Master, Effects;
        public bool Muted;
        public bool Testing { get; private set; }
        Page beforeSettings;
        public void Settings() { beforeSettings=page; Show(Page.Settings); }
        public void ExitSettings() { if(!Testing) PlayerPrefs.Save(); Show(beforeSettings); }
        void LoadSound()
        {
            Testing=Array.IndexOf(Environment.GetCommandLineArgs(),"-remixProof")>=0;
            Master=Testing?1:Mathf.Clamp(PlayerPrefs.GetInt("ac4.master",1),0,100);
            Effects=Mathf.Clamp(PlayerPrefs.GetInt("ac4.effects",72),0,100);
            Muted=PlayerPrefs.GetInt("ac4.mute",0)!=0;
            Mix(false);
        }
        public void Mix(bool save=true)
        {
            Master=Mathf.Clamp(Master,0,Testing?1:100);
            Effects=Mathf.Clamp(Effects,0,100);
            AudioListener.volume=Muted?0:Master*.01f;
            if(audioRig!=null) audioRig.SetEffects(Effects*.01f);
            if(!save || Testing) return;
            PlayerPrefs.SetInt("ac4.master",Master);
            PlayerPrefs.SetInt("ac4.effects",Effects);
            PlayerPrefs.SetInt("ac4.mute",Muted?1:0);
        }
    }

    internal sealed partial class Overlay
    {
        public static Slider Range(Transform parent,string title,float x,float y,int min,int max,
                                  int value,string suffix,Action<int> change)
        {
            Label(parent,title,x-308,y,24,Paper,228,TextAnchor.MiddleLeft);
            var reading=Label(parent,value+suffix,x+371,y,24,Aqua,100,TextAnchor.MiddleRight);
            var track=Panel(parent,x+35,y,476,52,C(0x242940),6);
            track.raycastTarget=true;
            var rail=Panel(track.transform,0,0,444,10,C(0x50597b));
            var filled=Panel(rail.transform,0,0,0,10,Aqua).rectTransform;
            var knob=Panel(rail.transform,0,0,18,36,Sun,4);
            var slider=track.gameObject.AddComponent<Slider>();
            slider.targetGraphic=knob;
            slider.navigation=new Navigation {mode=Navigation.Mode.None};
            slider.minValue=min; slider.maxValue=max; slider.wholeNumbers=true;
            slider.fillRect=filled; slider.handleRect=knob.rectTransform;
            slider.SetValueWithoutNotify(value);
            slider.onValueChanged.AddListener(v=>{ reading.text=(int)v+suffix; change((int)v); });
            return slider;
        }
        void Settings(RemixGame game)
        {
            Panel(page,0,0,3600,2200,Alpha(Dark,.92f));
            Label(page,"声音设置",0,-310,54,Sun,800,TextAnchor.MiddleCenter,false,2,true);
            Range(page,"总音量",0,-125,0,100,game.Master,"%",v=>{game.Master=v;game.Mix();});
            Range(page,"音效",0,-22,0,100,game.Effects,"%",v=>{game.Effects=v;game.Mix();});
            ActionButton(page,game.Muted?"取消静音":"一键静音",0,97,284,58,C(0x344567),
                ()=>{game.Muted=!game.Muted;game.Mix();game.Show(Page.Settings);},false,23);
            Label(page,game.Testing?"自动测试音量上限为 1%":"调整立即生效，返回时自动保存",0,189,21,Sub);
            ActionButton(page,"返回",0,303,298,64,Sun,game.ExitSettings,true);
        }
    }
}
