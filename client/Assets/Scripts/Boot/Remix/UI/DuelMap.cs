using UnityEngine;
using UnityEngine.UI;

namespace Ac.Remix
{
    // Static floor plans rebuild on a level change. The eight moving arrows
    // and last-known contacts are independent UI objects.
    internal sealed class DuelMap : MaskableGraphic
    {
        Court field;
        float scale;
        int level=-1;
        public void Show(Court layout,float height)
        {
            int next=height>=2.61f?1:0;
            if(layout==field && level==next) return;
            field=layout;level=next;raycastTarget=false;
            scale=98/Mathf.Max(field.Width,field.Depth);
            SetVerticesDirty();
        }
        public Vector2 Position(Point p)=>new Vector2(p.X*scale,p.Z*scale);
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            if(field==null) return;
            void Box(float x,float z,float w,float d,int shade) {
                var c=Art.C(shade);
                float l=(x-w)*scale,r=(x+w)*scale,b=(z-d)*scale,t=(z+d)*scale;
                int k=mesh.currentVertCount;
                mesh.AddVert(new Vector3(l,b),c,Vector2.zero);
                mesh.AddVert(new Vector3(l,t),c,Vector2.zero);
                mesh.AddVert(new Vector3(r,t),c,Vector2.zero);
                mesh.AddVert(new Vector3(r,b),c,Vector2.zero);
                mesh.AddTriangle(k,k+1,k+2);mesh.AddTriangle(k,k+2,k+3);
            }
            Box(0,0,field.Width+.29f*field.Scale,field.Depth+.29f*field.Scale,0x96b8cd);
            Box(0,0,field.Width,field.Depth,0x344663);
            for(int j=-1;j<=1;j+=2) Box(0,j*(field.Depth-field.Scale),field.Width,field.Scale,j<0?0xa3464a:0x3668a3);
            // Show the accessible floor below an arch or a balcony. Roof
            // pitches are collision shapes, never a climbable route on radar.
            for(int pass=0;pass<3;pass++) foreach(var s in field.Solids) {
                if(s.Art==Data.Surface.Roof || s.Art==Data.Surface.Gable ||
                    s.Art==Data.Surface.Voussoir || s.Bottom>=level*3+1.8f) continue;
                bool incline=s.Gx!=0 || s.Gz!=0;
                bool crawl=s.Art==Data.Surface.Crawl;
                bool deck=level==1 && !incline && Mathf.Abs(s.Top-3)<.01f;
                if(level==1 && s.Top<3 && !incline) continue;
                bool solid=s.Top>level*3+1.32f && !incline && !crawl && !deck;
                if((deck?0:solid?2:1)!=pass) continue;
                int shade=deck?0x4f6372:crawl?0x469a90:incline?0xb88552:solid?0xb7c6cf:0x7288a2;
                float stroke=.15f*field.Scale;
                Box(s.X,s.Z,Mathf.Max(stroke,s.W),Mathf.Max(stroke,s.D),shade);
                if(!incline) continue;
                for(int i=1;i<=3;i++) {
                    float t=(i-2)*.53f;
                    if(s.Gx!=0) Box(s.X+t*s.W,s.Z,stroke,s.D*.65f,0xe5c389);
                    else Box(s.X,s.Z+t*s.D,s.W*.65f,stroke,0xe5c389);
                }
            }
        }
    }
}
