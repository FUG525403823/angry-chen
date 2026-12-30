using UnityEngine;
using UnityEngine.UI;
using static Ac.Remix.Art;
using V=UnityEngine.Vector3;

namespace Ac.Remix
{
    internal static class ImpactBearing
    {
        public static Vector2 Project(V incoming,V right)
        {
            incoming.y=right.y=0;
            if(incoming.sqrMagnitude<=.0225f) return Vector2.zero;
            return new Vector2(V.Dot(right,incoming),V.Dot(V.Cross(right,V.up),incoming)).normalized;
        }
    }

    // Fx.Damage reports the source and the victim's position on the same tick.
    // Only the yaw changes as the camera turns. A floor hazard has no bearing.
    internal sealed class DamageCompass : MaskableGraphic
    {
        V incoming;
        bool guarded;
        float observed=-10,amount,fade;
        Vector2 bearing;
        public void Notice(Effect hit)
        {
            incoming=XZ(hit.At)-XZ(hit.Dest);
            guarded=hit.Amount==0;
            observed=Time.unscaledTime;
        }

        public void UpdateView(RectTransform canvas,Camera camera,Player player)
        {
            float elapsed=Time.unscaledTime-observed;
            bool fresh=elapsed<.49f;
            float pulse=fresh?Mathf.Clamp01(1-elapsed/.49f):0;
            float intensity=Mathf.Max(Mathf.Clamp01(player.LastHit/18f),pulse*pulse);
            if(player.Stagger>0) intensity=Mathf.Max(.55f,intensity);
            if(intensity<=0 && amount<=0) return;
            rectTransform.sizeDelta=canvas.rect.size;
            amount=intensity;
            fade=pulse;
            bearing=fresh?ImpactBearing.Project(incoming,camera.transform.right):Vector2.zero;
            color=fresh && guarded?C(0x42dfff):Overlay.Coral;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper h)
        {
            h.Clear();
            if(amount<=0) return;
            void Strip(V a,V b,V c,V d,Color outside,Color inside)
            {
                int i=h.currentVertCount;
                h.AddVert(a,outside,Vector2.zero);h.AddVert(b,outside,Vector2.zero);
                h.AddVert(c,inside,Vector2.zero);h.AddVert(d,inside,Vector2.zero);
                h.AddTriangle(i,i+1,i+2);h.AddTriangle(i,i+2,i+3);
            }
            V Extent(int corner)
            {
                var r=rectTransform.rect;
                return new V((corner==0 || corner==3)?r.xMin:r.xMax,corner<2?r.yMax:r.yMin,0);
            }
            float inset=.69f-.18f*amount;
            for(int j=0;j<4;j++) {
                V a=Extent(j),b=Extent((j+1)%4);
                var side=new Vector2(a.x+b.x,a.y+b.y).normalized;
                float towards=Mathf.Max(0,Vector2.Dot(side,bearing));
                float gain=amount*(.31f+.27f*towards);
                Strip(a,b,b*.91f,a*.91f,Overlay.Alpha(color,gain),Overlay.Alpha(color,.46f*gain));
                Strip(a*.91f,b*.91f,b*inset,a*inset,Overlay.Alpha(color,.46f*gain),Overlay.Alpha(color,0));
            }
            if(bearing.sqrMagnitude<.5f || fade<=0) return;
            V heading=bearing;
            V Point(float angle) => Quaternion.AngleAxis(angle,V.forward)*heading;
            float reach=111+12*(1-fade);
            for(int k=-8;k<8;k++) {
                V u=Point(k*3),v=Point((k+1)*3);
                float strength=1-Mathf.Abs(k+.5f)/8;
                float r=reach-6*strength;
                var edge=Overlay.Alpha(color,fade*strength);
                var shadow=Overlay.Alpha(Overlay.Dark,.89f*fade*strength);
                Strip(u*(r-2),v*(r-2),v*(reach+7),u*(reach+7),shadow,shadow);
                Strip(u*r,v*r,v*(reach+5),u*(reach+5),edge,edge);
                Strip(u*(reach+5),v*(reach+5),v*(reach+26),u*(reach+26),edge,Overlay.Alpha(color,0));
            }
            var stroke=Overlay.Alpha(Overlay.Dark,fade);
            Strip(Point(-5)*(reach+4),Point(5)*(reach+4),heading*(reach+21),heading*(reach+21),stroke,stroke);
            Strip(Point(-3.4f)*(reach+5),Point(3.4f)*(reach+5),heading*(reach+17),
                heading*(reach+17),Overlay.Alpha(Overlay.Paper,fade),Overlay.Alpha(Overlay.Paper,fade));
        }
    }
}
