using System;
using UnityEngine;
using UnityEngine.UI;
using static Ac.Remix.Art;

namespace Ac.Remix
{
    internal enum Bind {
        Forward, Back, Left, Right, Sprint, Dash,
        Shoot, Aim, Reload, Next, Inspect, Ping,
        Pistol, Primary, Secondary, Rage, Tool, Use, Extract, Gadget, Jump, Crouch, Scores
    }

    internal sealed partial class RemixGame
    {
        static readonly KeyCode[] DefaultKeys={
            KeyCode.W,KeyCode.S,KeyCode.A,KeyCode.D,KeyCode.LeftShift,KeyCode.C,
            KeyCode.Mouse0,KeyCode.Mouse1,KeyCode.R,KeyCode.Q,KeyCode.V,KeyCode.Mouse2,
            KeyCode.Alpha3,KeyCode.Alpha1,KeyCode.Alpha2,KeyCode.F,KeyCode.G,KeyCode.E,KeyCode.X,KeyCode.H,
            KeyCode.Space,KeyCode.LeftControl,KeyCode.Tab
        };
        static readonly KeyCode[] Candidates=(KeyCode[])Enum.GetValues(typeof(KeyCode));
        readonly KeyCode[] keys=(KeyCode[])DefaultKeys.Clone();
        public int ConfigTab, Binding=-1;
        int listenAfter;
        public int MouseSpeed=100, AimSpeed=100, Fov=71, FrameLimit=144, Quality=2;
        public bool Invert;
        static bool ValidKey(KeyCode k)
        {
            return k!=KeyCode.None && k!=KeyCode.Escape && k!=KeyCode.Print &&
                k<=KeyCode.Mouse6 && k!=KeyCode.LeftWindows && k!=KeyCode.RightWindows &&
                k!=KeyCode.SysReq && k!=KeyCode.Pause && k!=KeyCode.Menu &&
                Array.IndexOf(Candidates,k)>=0;
        }
        static void LoadBindings(KeyCode[] target,Func<string,int,int> read)
        {
            // Reserve every explicitly saved key before assigning the three
            // new actions. One conflict must never reset the entire profile.
            Array.Clear(target,0,target.Length);
            bool legacy=read("ac4.movement",0)==0;
            for(int i=0;i<target.Length;++i) {
                var key=(KeyCode)read("ac4.key."+i,0);
                if(legacy && i==(int)Bind.Dash && key==KeyCode.Space) continue;
                if(ValidKey(key) && Array.IndexOf(target,key)<0) target[i]=key;
            }
            for(int i=0;i<target.Length;++i) if(target[i]==KeyCode.None) {
                var key=DefaultKeys[i];
                if(Array.IndexOf(target,key)>=0) {
                    foreach(var candidate in Candidates) {
                        if(!ValidKey(candidate) || (candidate<KeyCode.A || candidate>KeyCode.Z) &&
                            (candidate<KeyCode.F1 || candidate>KeyCode.F15)) continue;
                        if(Array.IndexOf(target,candidate)<0 && Array.IndexOf(DefaultKeys,candidate)<0) {
                            key=candidate; break;
                        }
                    }
                }
                target[i]=key;
            }
            // Preserve stored action indices and intentional choices in newer saves.
            int slot=(int)Bind.Pistol;
            if(read("ac4.slotOrder",0)==0 && target[slot]==KeyCode.Alpha1 &&
               target[slot+1]==KeyCode.Alpha2 && target[slot+2]==KeyCode.Alpha3)
                Array.Copy(DefaultKeys,slot,target,slot,3);
        }
        // Preview changes (especially the new default dodge binding) must
        // not replace the settings used by an older installed player.
        string SettingKey(string key)=>StandalonePreview?"preview-"+Edition.Version+"."+key:key;
        int ReadSetting(string key,int fallback=0) {
            if(StandalonePreview) fallback=PlayerPrefs.GetInt(key,fallback);
            return PlayerPrefs.GetInt(SettingKey(key),fallback);
        }
        void WriteSetting(string key,int value)=>PlayerPrefs.SetInt(SettingKey(key),value);
        void LoadControls()
        {
            if(!Testing) {
                LoadBindings(keys,ReadSetting);
                MouseSpeed=ReadSetting("ac4.speed",100);
                AimSpeed=ReadSetting("ac4.aim",100);
                Invert=ReadSetting("ac4.invert",0)!=0;
                Fov=ReadSetting("ac4.fov",71);
                Quality=ReadSetting("ac4.quality",2);
                FrameLimit=ReadSetting("ac4.fps",144);
            }
            ApplyVideo();
            LoadDisplay();
        }
        public void ApplyVideo()
        {
            MouseSpeed=Mathf.Clamp(MouseSpeed,15,250);AimSpeed=Mathf.Clamp(AimSpeed,15,200);
            Fov=Mathf.Clamp(Fov,58,94);Quality=Mathf.Clamp(Quality,0,2);
            if(FrameLimit!=60 && FrameLimit!=90 && FrameLimit!=120 && FrameLimit!=240) FrameLimit=144;
            QualitySettings.vSyncCount=0;
            Application.targetFrameRate=FrameLimit;
            if(Application.isEditor) return;
            var pipeline=UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline as
                UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset;
            if(pipeline) {
                pipeline.msaaSampleCount=1<<Quality;
                pipeline.shadowDistance=Quality==0?0:Quality==1?24:49;
                pipeline.renderScale=Quality==0?.8f:1;
            }
        }
        void SaveControls()
        {
            if(Testing) return;
            WriteSetting("ac4.slotOrder",1);
            WriteSetting("ac4.movement",1);
            for(int i=0;i<keys.Length;++i) WriteSetting("ac4.key."+i,(int)keys[i]);
            WriteSetting("ac4.speed",MouseSpeed); WriteSetting("ac4.aim",AimSpeed);
            WriteSetting("ac4.invert",Invert?1:0);WriteSetting("ac4.fov",Fov);
            WriteSetting("ac4.quality",Quality);WriteSetting("ac4.fps",FrameLimit);
        }
        public string Key(Bind bind)
        {
            var code=keys[(int)bind];
            if(code>=KeyCode.Alpha0 && code<=KeyCode.Alpha9) return (code-KeyCode.Alpha0).ToString();
            if(code>=KeyCode.Mouse0 && code<=KeyCode.Mouse6) return "M"+(1+code-KeyCode.Mouse0);
            switch(code) {
                case KeyCode.LeftShift: return "Shift";
                case KeyCode.RightShift: return "RShift";
                case KeyCode.LeftControl: return "Ctrl";
                case KeyCode.RightControl: return "RCtrl";
                case KeyCode.LeftAlt: return "Alt";
                case KeyCode.RightAlt: return "RAlt";
                case KeyCode.UpArrow: return "Up";
                case KeyCode.DownArrow: return "Down";
                case KeyCode.LeftArrow: return "Left";
                case KeyCode.RightArrow: return "Right";
                case KeyCode.Return: return "Enter";
                case KeyCode.Backspace:return "Back";
                default:return code.ToString().Replace("Keypad","Num");
            }
        }
        int HeldKey(Bind action) => Input.GetKey(keys[(int)action])?1:0;
        bool Down(Bind action) => Input.GetKeyDown(keys[(int)action]);
        public void ResetKeys() { Array.Copy(DefaultKeys,keys,keys.Length);Show(Page.Settings); }
        public void Listen(int action)
        {
            Binding=action; listenAfter=Time.frameCount;
            Show(Page.Settings);
        }
        public void Assign(KeyCode k)
        {
            if(Binding<0 || Binding>=keys.Length) return;
            if(ValidKey(k)) {
                int used=Array.IndexOf(keys,k);
                if(used>=0) keys[used]=keys[Binding];
                keys[Binding]=k;
            }
            Binding=-1;Show(Page.Settings);
        }
        void CaptureBinding()
        {
            if(Testing || Time.frameCount<=listenAfter || !Input.anyKeyDown) return;
            if(Input.GetKeyDown(KeyCode.Escape)) { Assign(KeyCode.Escape);return; }
            foreach(var key in Candidates) if(key!=KeyCode.None && key<=KeyCode.Mouse6 &&
                Input.GetKeyDown(key) && ValidKey(key)) { Assign(key); break; }
        }
    }

    internal sealed partial class Overlay
    {
        static readonly string[] BindNames={
            "向前","后退","向左","向右","冲刺","闪避","攻击","瞄准 / 弹反","装填","换枪","检视","标记",
            "小手枪","主武器","第二武器","角色技能","工具","交互 / 救援","撤离投票","随身道具","跳跃","下蹲（按住）","对战计分板"
        };
        static readonly string[] SettingsTabs={"声音","画面","鼠标","按键"};
        static readonly Icon[] TabIcons={Icon.Speaker,Icon.Spark,Icon.Target,Icon.Space};
        void Settings(RemixGame game)
        {
            int tab=game.ConfigTab;
            Panel(page,0,0,3600,2200,Alpha(Dark,.954f));
            if(game.PreviewingDisplay) { ConfirmDisplay(game);return; }
            Label(page,"设置",-619,-360,51,Sun,259,TextAnchor.MiddleLeft,false,2,true);
            for(int i=0;i<4;i++) {
                int k=i;bool on=tab==i;
                PictButton(page,TabIcons[i],SettingsTabs[i],-235+i*270,-351,234,58,on?Sun:Slate,
                    ()=>{game.ConfigTab=k;game.Show(Page.Settings);},on,23);
            }
            void Repaint(){game.ApplyVideo();game.Show(Page.Settings);}
            if(tab==0) {
                Range(page,"总音量",0,-179,0,100,game.Master,"%",v=>{game.Master=v;game.Mix();});
                Range(page,"音效",0,-77,0,100,game.Effects,"%",v=>{game.Effects=v;game.Mix();});
                Range(page,"音乐",0,25,0,100,game.Music,"%",v=>{game.Music=v;game.Mix();});
                PictButton(page,Icon.Speaker,game.Muted?"取消静音":"一键静音",0,150,281,61,game.Muted?Aqua:Slate,
                    ()=>{game.Muted=!game.Muted;game.Mix();game.Show(Page.Settings);},game.Muted);
                if(game.Testing) Label(page,"测试音量上限 1%",0,228,19,Sub);
            } else if(tab==1) {
                DisplayControls(game);
                Label(page,"画质",-311,-15,24,Paper,216,TextAnchor.MiddleLeft);
                for(int i=0;i<3;i++) {
                    int q=i; bool on=game.Quality==q;
                    ActionButton(page,i==0?"流畅":i==1?"均衡":"清晰",-109+i*203,-15,177,54,
                        on?Aqua:Slate,()=>{game.Quality=q;Repaint();},on,21);
                }
                Label(page,"帧率",-311,85,24,Paper,216,TextAnchor.MiddleLeft);
                int[] rates={60,90,120,144,240};
                for(int i=0;i<rates.Length;i++) {
                    int rate=rates[i];bool on=game.FrameLimit==rate;
                    ActionButton(page,rate.ToString(),-146+i*121,85,99,54,on?Aqua:Slate,
                        ()=>{game.FrameLimit=rate;Repaint();},on,21);
                }
                Range(page,"视野",0,185,58,94,game.Fov,"°",v=>game.Fov=v);
            } else if(tab==2) {
                Range(page,"灵敏度",0,-151,15,250,game.MouseSpeed,"%",v=>game.MouseSpeed=v);
                Range(page,"瞄准",0,-37,15,200,game.AimSpeed,"%",v=>game.AimSpeed=v);
                ActionButton(page,game.Invert?"反转 Y 轴  /  开":"反转 Y 轴  /  关",0,103,301,58,Slate,
                    ()=>{game.Invert=!game.Invert;game.Show(Page.Settings);},false,22);
            } else {
                for(int i=0;i<BindNames.Length;i++) {
                    int bind=i>=12 && i<=14 ? 12+(i-11)%3 : i;
                    float x=(i/8-1)*473,y=-233+i%8*72;
                    Label(page,BindNames[bind],x-103,y,22,Paper,186,TextAnchor.MiddleLeft);
                    string key=game.Key((Bind)bind);
                    ActionButton(page,key,x+85,y,204,52,Slate,()=>game.Listen(bind),false,key.Length>10?16:21);
                }
                ActionButton(page,"还原按键",-557,350,283,58,Slate,game.ResetKeys,false,22);
                Label(page,"重复按键自动交换",0,350,19,Sub);
            }
            if(game.DisplayChanged)
                ActionButton(page,"应用画面",577,355,273,65,Sun,game.PreviewDisplay,true);
            else ActionButton(page,"完成",577,355,273,65,Sun,game.ExitSettings,true);
            if(game.Binding<0) return;
            Panel(page,0,0,3600,2300,Alpha(Dark,.91f)).raycastTarget=true;
            Label(page,BindNames[game.Binding],0,-104,44,Sun);
            Label(page,"按下新按键",0,-12,31,Paper);
            Label(page,"ESC  取消",0,74,21,Sub);
        }
    }
}
