using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static Ac.Remix.Art;
using V = UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed class Turntable : MonoBehaviour, IDragHandler
    {
        Camera lens;
        RenderTexture canvas;
        Transform holder;
        float yaw=72, pitch, released;
        Squad actor;
        Player dressed;
        public void Display(int gun,int skin,int mod,bool outfit)
        {
            var root=Child(transform,"Studio");
            root.localScale=V.one;
            root.position=At(0,-700,0);
            var pivot=Child(root,"Turntable");
            holder=pivot;
            var weapon=Child(pivot,"Exhibit");
            var bounds=new Bounds();
            if(outfit) {
                yaw=154;
                weapon.localPosition=V.down*.99f;
                actor=new Squad(weapon,0);
                dressed=new Player {Hp=100,Skin=skin,Gun=gun,Mods=mod<<(gun*2)};
                actor.Pose(dressed,0,0,true);
            } else for(int i=0;i<3;++i) {
                if(gun==2 && i==2) continue;
                var piece=GearMesh.Mount(weapon,gun,skin,mod,(Part)i,false);
                var local=piece.GetComponent<MeshFilter>().sharedMesh.bounds;
                if(i==0) bounds=local; else bounds.Encapsulate(local);
            }
            if(!outfit) weapon.localPosition=-bounds.center;
            else Put(weapon,Cached("Fitting dais",a=>{
                a.Tube(V.down*.13f,V.up*.012f,.91f,.88f,0x26354d,22);
                a.Ring(V.up*.018f,.87f,.033f,Lit(Mint),30,true);
                a.Ring(V.up*.017f,.69f,.014f,0x6687aa);
            }),default,false);
            // Detach the model from canvas scaling in both the game and the capture camera.
            root.SetParent(null,false);
            root.position=At(0,-700,0);
            studio=root;
            lens=Child(root,"Inspect",At(0,.08f,-1.8f)).gameObject.AddComponent<Camera>();
            lens.transform.LookAt(root);
            lens.enabled=false;
            lens.orthographic=true;
            lens.orthographicSize=outfit?1.12f:Mathf.Max(.177f,bounds.size.z*.306f);
            lens.nearClipPlane=.1f;lens.farClipPlane=4;
            lens.clearFlags=CameraClearFlags.SolidColor;
            lens.backgroundColor=Overlay.Alpha(Overlay.Dark,0);
            lens.allowHDR=false;lens.allowMSAA=true;
            canvas=RenderTexture.GetTemporary(1280,620,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
            lens.targetTexture=canvas;
            GetComponent<RawImage>().texture=canvas;
            Draw();
        }
        Transform studio;
        public void OnDrag(PointerEventData e)
        {
            yaw+=e.delta.x*.42f;
            pitch=Mathf.Clamp(pitch-e.delta.y*.25f,-52,52);
            released=Time.unscaledTime;
        }
        void Draw()
        {
            if(!lens) return;
            float t=Time.unscaledTime;
            float rock=Mathf.Clamp01(t-released-2)*Mathf.Sin(t*.75f)*9;
            if(actor!=null) actor.Pose(dressed,Time.unscaledDeltaTime,t,true);
            holder.localRotation=Quaternion.Euler(pitch+(actor==null?6:0),yaw+rock,actor==null?-4:0);
            lens.Render();
        }
        void Update() { Draw(); }
        void OnDestroy()
        {
            if(lens) lens.targetTexture=null;
            if(studio) Destroy(studio.gameObject);
            if(canvas) RenderTexture.ReleaseTemporary(canvas);
        }
    }

    internal sealed partial class RemixGame
    {
        public int GearTab=1, LibraryTab;
        public void CloseGear() {
            SaveCareer();
            if(session!=null && session.Connected && session.State.Phase==Phase.Lobby) {
                SubmitGear(); Show(Page.Lobby);
            } else Show(Page.Home);
        }
    }

    internal sealed partial class Overlay
    {
        static readonly Color Slate=C(0x303959);
        static readonly string[] ArmoryTabs={"手枪","步枪","霰弹枪","工具","契约","涂装"};
        static readonly Icon[] GearTypes={Icon.Pistol,Icon.Rifle,Icon.Scatter,Icon.Crate,Icon.Bolt,Icon.Star};
        static void PictButton(Transform parent,Icon icon,string title,float x,float y,float w,float h,
                                Color color,Action action,bool primary=false,int size=22)
        {
            var btn=ActionButton(parent,title,x,y,w,h,color,action,primary,size);
            var label=btn.GetComponentInChildren<Text>();
            label.rectTransform.anchoredPosition=new Vector2(h*.23f,1);
            Mark(btn.transform,icon,-w*.5f+h*.62f,0,h*.52f,primary?Dark:Aqua);
        }
        static void Studio(Transform root,float x,float y,float width,int gun,int skin,int mod,bool outfit=false)
        {
            var holder=Rect(root,"Model",x,y,width,width*620/1280);
            var preview=holder.gameObject.AddComponent<RawImage>();
            preview.raycastTarget=true;
            holder.gameObject.AddComponent<Turntable>().Display(gun,skin,mod,outfit);
        }
        void Gear(RemixGame g)
        {
            int tab=g.GearTab;
            Career profile=g.Record;
            Panel(page,0,0,4000,2600,Alpha(Dark,.95f));
            Label(page,"整备",-645,-363,51,Sun,312,TextAnchor.MiddleCenter,false,2,true);
            for(int i=0;i<6;++i) {
                int k=i;bool on=i==tab;
                PictButton(page,GearTypes[i],ArmoryTabs[i],-384+i*194,-355,172,56,
                    on?Sun:Slate,()=>{g.GearTab=k;g.Show(Page.Gear);},on);
            }
            void Pick(int v) {
                if(tab<3) profile.SetMod(tab,v);
                if(tab==3) profile.tool=v;
                if(tab==4) profile.contract=v;
                if(tab==5 && profile.Unlocked(v)) profile.skin=profile.title=v;
                g.Show(Page.Gear);
            }
            bool left=tab<3||tab==5;
            if(left) {
                int gun=tab==5?1:tab;
                int mod=profile.Mod(gun);
                string name=tab==5?Career.Coats[profile.skin]:Data.Weapons[gun].Name;
                Panel(page,-266,-8,901,510,C(0x212b44),35);
                Panel(page,-266,251,902,5,Aqua,4);
                Mark(page,Icon.Spark,-518,-80,281,Alpha(Aqua,.05f));
                Label(page,name,-455,-209,35,Paper,442,TextAnchor.MiddleLeft,false,0,true);
                Label(page,tab==5?Career.Titles[profile.title]:mod==0?"标准":Data.Mods[gun*3+mod-1][0],
                    66,-207,22,Sun,180);
                Studio(page,-268,0,811,gun,profile.skin,mod,tab==5);
                Label(page,"拖动旋转",-287,213,18,Sub);
                int n=tab==5?6:4;
                for(int i=0;i<n;i++) {
                    int choice=i;bool dye=tab==5;
                    float y=dye?-214+i*86:-188+i*125;
                    bool owned=!dye||profile.Unlocked(i);
                    bool on=(dye?profile.skin:mod)==i;
                    var btn=ActionButton(page,"",503,y,445,dye?72:105,on?Sun:owned?Slate:C(0x24283f),
                        ()=>Pick(choice));
                    Transform line=btn.transform;
                    if(dye) Panel(line,-165,0,47,38,C(i==0?0xf0502f:GearMesh.Paint[i]),7);
                    else Mark(line,i==0?Icon.Tick:i==1?Icon.Bolt:i==2?Icon.Target:Icon.Stack,-177,0,39,on?Dark:Aqua);
                    string title=dye?Career.Coats[i]:i==0?"标准":Data.Mods[gun*3+i-1][0];
                    string desc=dye?owned?Career.Titles[i]:Career.Unlocks[i]:
                        i==0?"原厂配置":Data.Mods[gun*3+i-1][1];
                    if(dye) {
                        Label(line,title,-85,0,24,on?Dark:owned?Paper:Sub,132);
                        Label(line,desc,84,0,19,on?Dark:owned?Aqua:Sub,206);
                    } else {
                        Label(line,title,18,-19,26,on?Dark:Paper,314,TextAnchor.MiddleLeft);
                        Label(line,desc,24,18,18,on?Dark:Sub,326,TextAnchor.MiddleLeft);
                    }
                    btn.interactable=owned;
                }
            } else {
                bool risk=tab==4;
                var items=risk?Data.Contracts:Data.Tools;
                int pick=risk?profile.contract:profile.tool;
                Mark(page,risk?Icon.Bolt:pick==0?Icon.Med:pick==1?Icon.Snow:Icon.Crate,0,-168,109,Sun);
                Label(page,items[pick][0],0,-59,39,Paper);
                Label(page,items[pick][1],0,6,24,Aqua);
                Label(page,risk?(pick==0?"标准积分":"每胜一场   +350 分"):g.Key(Bind.Tool)+"    /    冷却 18 秒",0,63,20,Sub);
                for(int i=0;i<items.Length;i++) {
                    int v=i;bool on=i==pick;
                    ActionButton(page,items[i][0],(i-(items.Length-1)*.5f)*(risk?207:315),185,
                        risk?184:271,77,on?Sun:Slate,()=>Pick(v),on,24);
                }
            }
            Mark(page,profile.tool==0?Icon.Med:profile.tool==1?Icon.Snow:Icon.Crate,-682,352,39,Aqua);
            Label(page,Data.Tools[profile.tool][0]+"    /    "+Data.Contracts[profile.contract][0],-383,352,23,
                Sub,502,TextAnchor.MiddleLeft);
            ActionButton(page,"完成",586,352,276,69,Sun,g.CloseGear,true);
        }
    }
}
