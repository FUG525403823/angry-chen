using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static Ac.Remix.Art;
using V=UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class RemixGame
    {
        public int GuideMap;
        public void CurrentGuide() {
            LibraryTab=7;
            GuideMap=session.State.BossId;
            Show(Page.Library);
        }
        public void CloseLibrary() => Show(session!=null && session.State.Phase==Phase.Fight ? Page.Pause : Page.Home);
    }

    internal sealed partial class Overlay
    {
        public BossGuide GuideViewer { get; private set; }
        void BossGuide(RemixGame g)
        {
            int map=g.GuideMap;
            var data=Data.Maps[Data.BossHome[map]];
            int group=map/6;
            for(int i=0;i<3;i++) {
                int n=i;
                bool active=group==i;
                ActionButton(page,i==0?"羊族":i==1?"猪王":"蚯蚯族",-677+i*112,-259,102,52,
                    active?Sun:Slate,()=>{g.GuideMap=n*6;g.Show(Page.Library);},active,21);
            }
            for(int i=0;i<6 && group*6+i<Data.BossCount;i++) {
                int n=group*6+i;
                bool active=n==map;
                ActionButton(page,Data.BossNames[n],(group==2?-200:-282)+i*(group==2?329:182),-259,group==2?294:169,52,
                    active?Aqua:Slate,()=>{g.GuideMap=n;g.Show(Page.Library);},active,22);
            }
            Panel(page,-401,37,627,493,C(0x212b45),28);
            Mark(page,Icon.Crown,-634,-154,36,Sun);
            Label(page,data.Name,-385,-154,25,Paper,424,TextAnchor.MiddleLeft);
            string count="击败  "+g.Record.defeated[map]+" 次";
            Label(page,count,-198,-154,19,Aqua,165);
            var display=Rect(page,"Boss model",-401,39,590,367);
            var surface=display.gameObject.AddComponent<RawImage>();
            var turn=display.gameObject.AddComponent<BossGuide>();
            GuideViewer=turn;
            turn.Display(map,surface);
            Label(page,"拖动旋转   /   滚轮缩放   /   右键复位",-401,246,18,Sub,512);
            string[] labels={"弱点","攻击","破盾","道具","弹反","近战"};
            var text=Data.BossGuides[map];
            string[] lines={text[2],text[3],text[0]+"，或"+text[1],text[4],
                "红线消失后，迎面撞上前 0.24 秒内按右键。",text[5]};
            if(map==2 || map==3 || map==8) lines[3]=g.Key(Bind.Use)+" 拾取，"+g.Key(Bind.Shoot)+" 投掷。"+text[4];
            else labels[3]="场地";
            if(map>=12) {
                labels[2]="断节"; labels[3]="躲避";
                lines[2]=text[1]+"。两截各眩晕 1 秒，随后独立追击。";
                if(map!=13) {
                    labels[4]="集火";
                    lines[4]=map==12?"瞄准鼻尖打出暴击，跳扑落地后追击。":"钻地时无法命中，离开红圈再瞄准头部。";
                }
            }
            lines[4]=lines[4].Replace("右键",g.Key(Bind.Aim));
            var cast=Data.Casts[map];
            var tint=C(cast.Tint);
            Panel(page,344,-165,788,88,Dark,14);
            Panel(page,-42,-165,6,71,tint,8);
            Mark(page,CastIcons[map],39,-182,34,tint);
            Label(page,cast.Name,39,-146,21,tint,142);
            // Split the tell and the counter at a sentence boundary. In
            // particular, keep the duration and its unit on the same line.
            var guide=cast.Guide;
            int stop=guide.IndexOf('。');
            if(stop>=0 && stop+1<guide.Length) guide=guide.Insert(stop+1,"\n");
            var skill=Label(page,guide,414,-165,21,Paper,596,TextAnchor.MiddleLeft);
            skill.horizontalOverflow=HorizontalWrapMode.Wrap;
            skill.rectTransform.sizeDelta=new Vector2(596,78);
            for(int i=0;i<6;i++) {
                float y=-84+i*67;
                Panel(page,344,y,788,60,i==2?C(0x1e4652):C(0x28324c),13);
                Label(page,labels[i],22,y,21,i==2?Sun:Aqua,108);
                var line=Label(page,lines[i],382,y,21,Paper,614,TextAnchor.MiddleLeft);
                line.horizontalOverflow=HorizontalWrapMode.Wrap;
                line.rectTransform.sizeDelta=new Vector2(614,60);
            }
            Label(page,map>=12?"全长 24 节，最多分成 4 截。打头可暴击，最后一截倒下才算击败。":"攻击本体可削盾。破盾后眩晕 3 秒，全身都是弱点。",-232,351,23,Sun,974,TextAnchor.MiddleLeft);
            ActionButton(page,"返回",574,352,272,68,Sun,g.CloseLibrary,true);
        }
    }

    // A separate, square-pixel render target keeps the battle camera and HUD untouched.
    internal sealed class BossGuide : MonoBehaviour,IDragHandler,IScrollHandler,IPointerClickHandler
    {
        Transform stage, pivot;
        Camera lens;
        RenderTexture canvas;
        Flock actor;
        int map;
        float yaw=201,pitch,zoom=1;
        public bool Spin;
        readonly Transform[] points=new Transform[4];
        public void Display(int index,RawImage image)
        {
            map=index;
            stage=new GameObject("Guide").transform;
            stage.position=V.up*620;
            pivot=Child(stage,"Spin");
            actor=new Flock(pivot,Breed.Boss,map);
            for(int i=0;i<(map>=12?0:map==5 || map==11?4:map==3?0:2);i++)
                points[i]=Put(pivot,RemixGame.PartMesh(map,i),default,false);
            lens=Child(stage,"Guide camera",At(0,.55f,-6)).gameObject.AddComponent<Camera>();
            lens.enabled=false; lens.orthographic=true; lens.transform.LookAt(stage.position);
            lens.nearClipPlane=.1f; lens.farClipPlane=13;
            lens.clearFlags=CameraClearFlags.SolidColor; lens.backgroundColor=Color.clear;
            lens.allowHDR=false;
            canvas=RenderTexture.GetTemporary(944,588,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
            lens.targetTexture=canvas; image.texture=canvas;
            Draw();
        }
        public void OnDrag(PointerEventData e) {
            e.eligibleForClick=false;
            Spin=false; yaw+=e.delta.x*.55f;
            pitch=Mathf.Clamp(pitch-e.delta.y*.33f,-53,53);
        }
        public void OnScroll(PointerEventData e) => zoom=Mathf.Clamp(zoom*Mathf.Pow(1.13f,e.scrollDelta.y),.75f,1.6f);
        public void OnPointerClick(PointerEventData e) {
            if(e.button==PointerEventData.InputButton.Right) { yaw=201;pitch=0;zoom=1; }
        }
        // Capture the actual rotating guide model without UI or target overlays.
        public void CaptureModel(string path,float angle)
        {
            float original=yaw;
            yaw=angle;actor.ShowShadow(false);
            foreach(var point in points) if(point) point.gameObject.SetActive(false);
            Draw();
            var old=RenderTexture.active;
            var tex=new Texture2D(canvas.width,canvas.height,TextureFormat.RGBA32,false);
            try {
                RenderTexture.active=canvas;
                tex.ReadPixels(new Rect(0,0,canvas.width,canvas.height),0,0);
                System.IO.File.WriteAllBytes(path,tex.EncodeToPNG());
            }
            finally {
                Destroy(tex);
                RenderTexture.active=old;
                foreach(var point in points) if(point) point.gameObject.SetActive(true);
                yaw=original;actor.ShowShadow(true);
                Draw();
            }
        }
        void Update() {
            if(Spin) yaw+=Time.unscaledDeltaTime*14f;
            Draw();
        }
        void Draw()
        {
            if(!lens) return;
            float t=Time.unscaledTime;
            var shape=Data.BossShapes[map];
            float center=map>=12?1.97f:map>=6?2.27f:map==1?2.82f:map==2?2.48f:map==3?2.41f:map==5?2.35f:2.04f;
            actor.Place(new Sheep {Id=21,Radius=shape.Radius},0,t,true);
            actor.Root.localPosition=map>=12?At(0,-center,1.96f):V.down*center;
            actor.Root.localRotation=Quaternion.identity;
            pivot.localRotation=Quaternion.Euler(pitch+(map>=12?-10:0),yaw,0);
            for(int i=0;i<points.Length;++i) {
                var p=points[i]; if(!p) continue;
                float sign=i%2==0?-1:1;
                var angle=t*(map==1?56:77.5f);
                bool orb=map==1 || map==4 || i>=2;
                p.localPosition=(orb?Radius(angle,shape.Orbit*sign)+V.up*(map==4?1.04f+2.36f*Mathf.Abs(Mathf.Sin(angle*Mathf.Deg2Rad*2)):2.52f+.66f*sign*Mathf.Sin(angle*Mathf.Deg2Rad*2)):
                    At(shape.MountX*sign,shape.MountY,shape.MountZ))-V.up*center;
                p.localScale=V.one*(shape.PartRadius/.68f);
                p.rotation=lens.transform.rotation*Quaternion.Euler(0,0,map==0?-16*sign:0);
            }
            lens.orthographicSize=(center+.58f)/zoom;
            lens.Render();
        }
        // Destruction is deferred until end of frame. Hide the detached studio
        // immediately so the next portrait cannot capture two actors together.
        void OnDisable() { if(stage) stage.gameObject.SetActive(false); }
        void OnEnable() { if(stage) stage.gameObject.SetActive(true); }
        void OnDestroy()
        {
            if(lens) lens.targetTexture=null;
            if(stage) Destroy(stage.gameObject);
            if(canvas) RenderTexture.ReleaseTemporary(canvas);
        }
    }
}
