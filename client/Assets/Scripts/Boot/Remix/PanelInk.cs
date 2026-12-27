using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static Ac.Remix.Art;

namespace Ac.Remix
{
    // A four-corner UGUI panel keeps the action silhouette sharp at any DPI.
    internal sealed class PanelInk : MaskableGraphic
    {
        public float Slant;
        public float Fade = 1f;
        protected override void OnPopulateMesh(VertexHelper h)
        {
            h.Clear();
            var r = rectTransform.rect;
            float s = Slant * .5f;
            var end = color; end.a *= Fade;
            h.AddVert(new Vector3(r.xMin-s, r.yMin), color, Vector2.zero);
            h.AddVert(new Vector3(r.xMin+s, r.yMax), color, Vector2.up);
            h.AddVert(new Vector3(r.xMax+s, r.yMax), end, Vector2.one);
            h.AddVert(new Vector3(r.xMax-s, r.yMin), end, Vector2.right);
            h.AddTriangle(0,1,2); h.AddTriangle(2,3,0);
        }
    }

    internal sealed partial class Overlay
    {
        public readonly RectTransform Root;
        static Font chinese, latin;
        public static readonly Color Paper = C(0xfff5d6), Dark = C(0x151529), Sun = C(0xffcf37),
                                     Aqua = C(0x48f9da), Coral = C(0xff484a), Sub = C(0xaac5dd);
        public static Color Alpha(Color c, float a) { c.a = a; return c; }
        public static RectTransform Rect(Transform parent, string name, float x, float y, float w, float h)
        {
            var t = new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();
            t.SetParent(parent,false);
            t.anchorMin = t.anchorMax = new Vector2(.5f,.5f);
            t.sizeDelta = new Vector2(w,h);
            t.anchoredPosition = new Vector2(x,-y);
            return t;
        }
        public Overlay(Transform parent,bool testing)
        {
            var canvas = new GameObject("Remix UI",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
            canvas.transform.SetParent(parent,false);
            if(testing) canvas.GetComponent<GraphicRaycaster>().enabled=false;
            canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvas.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1600,900);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            if (!EventSystem.current)
            {
                var ev = Child(parent,"Event system").gameObject;
                ev.AddComponent<EventSystem>(); ev.AddComponent<StandaloneInputModule>();
            }
            Root = Rect(canvas.transform,"Frame",0,0,1600,900);
            if (!chinese) chinese = Font.CreateDynamicFontFromOSFont(
                new[] {"Microsoft YaHei","Microsoft YaHei UI","SimHei","Arial"}, 42);
            if (!latin) latin = Font.CreateDynamicFontFromOSFont(new[] {"Arial Black","Impact","Arial"}, 42);
        }
        public static PanelInk Panel(Transform root, float x, float y, float w, float h, Color color,
                                     float slant = 0, float fade = 1)
        {
            var g = Rect(root,"Ink",x,y,w,h).gameObject.AddComponent<PanelInk>();
            g.color = color; g.Slant = slant; g.Fade = fade; g.raycastTarget = false;
            return g;
        }
        public static Text Label(Transform root, string value, float x, float y, int size, Color color,
                                 float width = 800, TextAnchor align = TextAnchor.MiddleCenter,
                                 bool black = false, float stroke = 0, bool italic = false)
        {
            var text = Rect(root, "Type", x,y,width,size*1.65f).gameObject.AddComponent<Text>();
            text.font = black ? latin : chinese;
            text.fontStyle = italic ? FontStyle.BoldAndItalic : FontStyle.Bold;
            text.fontSize = size; text.alignment = align;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.raycastTarget = false; text.supportRichText = false;
            text.color = color;
            if (stroke>0)
            {
                var edge=text.gameObject.AddComponent<Outline>();
                edge.effectColor=Dark; edge.effectDistance=new Vector2(stroke,-stroke);
            }
            text.text=value;
            return text;
        }
        public static Button ActionButton(Transform root, string text, float x, float y, float w, float h,
                                          Color color, Action action, bool primary = false, int size = 26)
        {
            var r = Rect(root,"Button • "+text,x,y,w,h);
            Panel(r,0,5,w+7,h+7,Dark,16);
            var face = Panel(r,0,0,w,h,color,16);
            face.raycastTarget = true;
            var button = face.gameObject.AddComponent<Button>();
            button.targetGraphic = face;
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            var colors=button.colors;
            colors.normalColor = Color.white; colors.highlightedColor = new Color(1.3f,1.4f,1.35f);
            colors.pressedColor = new Color(.76f,.83f,.9f); colors.fadeDuration=.06f;
            button.colors=colors;
            button.onClick.AddListener(()=>action());
            var fg = primary ? Dark : Paper;
            Label(face.transform,text,0,-1,size,fg,w,TextAnchor.MiddleCenter,false,0,primary);
            var hover = face.gameObject.AddComponent<Hover>();
            hover.Target = r;
            return button;
        }
        public static InputField Field(Transform root, string value, float x, float y, float w, int limit)
        {
            var panel=Panel(root,x,y,w,60,C(0x2f3451));
            panel.raycastTarget=true;
            Panel(panel.transform,0,29,w,2,Aqua);
            var text=Label(panel.transform,"",0,0,24,Paper,w-28,TextAnchor.MiddleLeft);
            var field=panel.gameObject.AddComponent<InputField>();
            field.textComponent=text; field.targetGraphic=panel;
            field.characterLimit=limit; field.text=value;
            return field;
        }
        public sealed class Bar
        {
            readonly RectTransform fill;
            readonly float width;
            public Bar(Transform root, float x, float y, float w, float h, Color tint)
            {
                var back=Panel(root,x,y,w+6,h+6,Dark,h*.32f);
                fill=Panel(back.transform,0,0,w,h,tint,h*.32f).rectTransform;
                width=w;
            }
            public void Set(float ratio)
            {
                ratio=Mathf.Clamp01(ratio);
                fill.sizeDelta=new Vector2(width*ratio,fill.sizeDelta.y);
                fill.anchoredPosition=new Vector2((ratio-1)*width/2,0);
            }
        }
    }
    internal sealed class Hover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        public RectTransform Target;
        public void OnPointerEnter(PointerEventData e) { Target.localScale=Vector3.one*1.047f; }
        public void OnPointerExit(PointerEventData e) { Target.localScale=Vector3.one; }
    }
}
