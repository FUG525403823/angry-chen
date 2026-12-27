using UnityEngine;
using UnityEngine.UI;

namespace Ac.Remix
{
    // One mesh for the rail, inset segments and highlight. Each meter has a
    // continuous partial segment, so the last point of health remains visible.
    internal sealed class Meter : MaskableGraphic
    {
        float ratio=1;
        int segments=1;
        public void Set(float amount,int ticks=1)
        {
            amount=Mathf.Clamp01(amount);
            if (Mathf.Approximately(amount,ratio) && ticks==segments) return;
            ratio=amount;segments=Mathf.Max(1,ticks);SetVerticesDirty();
        }
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            var r=rectTransform.rect;
            void Strip(float x,float y,float w,float h,Color c)
            {
                int n=mesh.currentVertCount;
                float x0=x+.25f*y, x1=x0+.25f*h;
                mesh.AddVert(new Vector3(x0,y),c,Vector2.zero);
                mesh.AddVert(new Vector3(x1,y+h),c,Vector2.up);
                mesh.AddVert(new Vector3(x1+w,y+h),c,Vector2.one);
                mesh.AddVert(new Vector3(x0+w,y),c,Vector2.right);
                mesh.AddTriangle(n,n+1,n+2);mesh.AddTriangle(n+2,n+3,n);
            }
            float unit=r.width/segments;
            float gap=segments==1 ? 0 : Mathf.Min(3,unit*.23f);
            Strip(r.xMin-4,r.yMin-4,r.width+8,r.height+8,Overlay.Alpha(Overlay.Dark,.94f));
            for(int i=0;i<segments;i++) {
                float x=r.xMin+unit*i+gap*.5f, w=unit-gap;
                Strip(x,r.yMin,w,r.height,new Color(.22f,.26f,.34f));
                float left=Mathf.Clamp01(ratio*segments-i);
                if(left<=0) continue;
                Strip(x,r.yMin,left*w,r.height,color);
                Strip(x,r.yMax-r.height*.24f,w*left,r.height*.24f,new Color(1,1,1,.28f));
            }
        }
    }

    internal sealed class Orbit : MaskableGraphic
    {
        float amount=1;
        public void Set(float progress)
        {
            progress=Mathf.Clamp01(progress);
            if(Mathf.Abs(amount-progress)<.002f && progress>0 && progress<1 || amount==progress) return;
            amount=progress; SetVerticesDirty();
        }
        protected override void OnPopulateMesh(VertexHelper h)
        {
            h.Clear();
            float r=rectTransform.rect.width*.5f;
            void Stroke(float a,float b,float start,float end,Color tint)
            {
                Vector3 Dir(float t) => new Vector3(Mathf.Sin(t*2*Mathf.PI),Mathf.Cos(t*2*Mathf.PI));
                var u=Dir(start);
                for(int i=1;i<=64;++i) {
                    var v=Dir(Mathf.Lerp(start,end,i/64f));
                    int j=h.currentVertCount;
                    h.AddVert(u*b,tint,Vector2.zero);h.AddVert(u*a,tint,Vector2.zero);
                    h.AddVert(v*a,tint,Vector2.zero);h.AddVert(v*b,tint,Vector2.zero);
                    h.AddTriangle(j,j+1,j+2);h.AddTriangle(j+2,j+3,j); u=v;
                }
            }
            Stroke(r+3,0,0,1,Overlay.Alpha(Overlay.Dark,.94f));
            Stroke(r,r-4,0,1,new Color(.26f,.29f,.39f));
            if(amount>0) Stroke(r,r-4,0,amount,color);
        }
    }

    internal sealed partial class Overlay
    {
        static Font numerals;
        static Text Digits(Transform parent,string value,float x,float y,int size,Color tint,float width=180,
                           TextAnchor anchor=TextAnchor.MiddleCenter,float shadow=2)
        {
            if(!numerals) numerals=Font.CreateDynamicFontFromOSFont(new[]{"Segoe UI Black","Arial Black","Arial"},56);
            var label=Label(parent,value,x,y,size,tint,width,anchor);
            label.font=numerals;
            label.fontStyle=FontStyle.BoldAndItalic;
            if(shadow>0) {
                var shade=label.gameObject.AddComponent<Shadow>();
                shade.effectColor=Dark;shade.effectDistance=new Vector2(shadow*.56f,-shadow);
            }
            return label;
        }
        static Meter Rail(Transform parent,float x,float y,float w,float h,Color tint)
        {
            var item=Rect(parent,"Segments",x,y,w,h).gameObject.AddComponent<Meter>();
            item.raycastTarget=false;item.color=tint;return item;
        }
        sealed class Ability
        {
            readonly Orbit ring;
            readonly Emblem icon;
            readonly Text remaining;
            readonly Color tint;
            public Ability(Transform root,Icon shape,float x,string key,Color color,float size)
            {
                tint=color;
                var pivot=Rect(root,"Skill",x,361,size,size);
                ring=Rect(pivot,"Cooldown",0,0,size,size).gameObject.AddComponent<Orbit>();
                ring.raycastTarget=false;
                icon=Mark(pivot,shape,0,-1,size*.55f,tint);
                remaining=Digits(pivot,"",0,-2,23,Paper,105,TextAnchor.MiddleCenter,0);
                float y=size*.5f+3;
                float w=key=="Space"?30:Mathf.Clamp(key.Length*10+8,30,89);
                Panel(pivot,0,y,w+6,24,Dark,4);
                Panel(pivot,0,y,w,19,Paper,3);
                if(key=="Space") Mark(pivot,Icon.Space,0,y,21,Dark);
                else Digits(pivot,key,0,y-1,key.Length>8?11:15,Dark,87,TextAnchor.MiddleCenter,0);
            }
            public void Set(float ratio,int left=0,bool glow=false)
            {
                ring.Set(ratio);
                ring.color=glow?Paper:tint;
                icon.color=left>0?Alpha(tint,.19f):ratio>=1?tint:Sub;
                remaining.text=left<=0?"":left<3*Data.Hz ? (left/(float)Data.Hz).ToString("0.0"):
                    ((left+Data.Hz-1)/Data.Hz).ToString();
            }
        }
    }
}
