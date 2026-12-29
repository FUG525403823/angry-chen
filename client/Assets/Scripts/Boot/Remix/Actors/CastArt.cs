using System.Collections.Generic;
using UnityEngine;
using static Ac.Remix.Art;
using V=UnityEngine.Vector3;

namespace Ac.Remix
{
    // One reusable vertex-colour batch for the entire encounter. Draw thin
    // high-contrast edges on top of soft ribbons. Real scene depth keeps
    // both the colour and the falloff behind cover and first-person weapons.
    internal sealed partial class SignatureView
    {
        readonly Mesh mesh;
        readonly MeshRenderer renderer;
        readonly Transform parent;
        readonly Transform[] props=new Transform[12];
        readonly MeshFilter[] shapes=new MeshFilter[12];
        int drawn;
        readonly Material light;
        readonly List<V> points=new List<V>(12288);
        readonly List<Color32> colors=new List<Color32>(12288);
        readonly List<int> cells=new List<int>(18432);
        V camera,across,vertical;
        static readonly V Up=V.up;
        const int White=0xfffbdc, Night=0x241935, Cool=0x24ffe1, Danger=0xff354e;
        public SignatureView(Transform parent,AudioRig rig)
        {
            audio=rig;
            this.parent=parent;
            mesh=new Mesh {name="Boss cast"};
            mesh.MarkDynamic();
            renderer=Put(parent,mesh,default,false).GetComponent<MeshRenderer>();
            renderer.enabled=false;
            var shader=Resources.Load<Shader>("RemixCut");
            if(shader && shader.isSupported) {
                light=new Material(shader) {name="Telegraph",renderQueue=2980};
                renderer.sortingOrder=-20;
                renderer.sharedMaterial=light;
            } else Debug.LogError("Missing telegraph shader");
        }
        public void Dispose() {
            if(mesh) Object.Destroy(mesh);
            if(light) Object.Destroy(light);
        }
        void Solid(Mesh shape,V point,Quaternion rotation,float size=1) {
            int i=drawn++;
            var t=props[i];
            if(!t) {
                props[i]=t=Put(parent,shape,default,false);
                shapes[i]=t.GetComponent<MeshFilter>();
            }
            if(shapes[i].sharedMesh!=shape) shapes[i].sharedMesh=shape;
            t.SetPositionAndRotation(point,rotation);
            t.localScale=V.one*size;
            if(!t.gameObject.activeSelf) t.gameObject.SetActive(true);
        }
        void HideUnused() {
            for(int i=drawn;i<props.Length && props[i];i++)
                if(props[i].gameObject.activeSelf) props[i].gameObject.SetActive(false);
        }
        void Upload()
        {
            HideUnused();
            renderer.enabled=points.Count!=0 && light;
            if(!renderer.enabled) return;
            mesh.Clear(false);
            mesh.SetVertices(points);
            mesh.SetColors(colors);
            mesh.SetTriangles(cells,0,true);
        }
        static Color32 Inked(int rgb,float opacity=1) {
            Color32 c=C(rgb);
            c.a=(byte)(Mathf.Clamp01(opacity)*255);
            return c;
        }
        static V Ray(float angle,float radius=1) {
            float t=angle*Mathf.Deg2Rad;
            return new V(Mathf.Sin(t)*radius,0,Mathf.Cos(t)*radius);
        }
        static V Right(V axis) => new V(axis.z,0,-axis.x);
        void Face(V a,V b,V c,V d,Color32 low,Color32 high)
        {
            int i=points.Count;
            points.Add(a);points.Add(b);points.Add(c);points.Add(d);
            colors.Add(low);colors.Add(low);colors.Add(high);colors.Add(high);
            cells.Add(i);cells.Add(i+1);cells.Add(i+2);
            cells.Add(i);cells.Add(i+2);cells.Add(i+3);
        }
        void Panel(V p,V x,V y,int color,float opacity) {
            var c=Inked(color,opacity);
            Face(p-x-y,p+x-y,p+x+y,p-x+y,c,c);
        }
        void Wall(V a,V b,float height,int color,float opacity) =>
            Face(a,b,b+Up*height,a+Up*height,Inked(color,opacity),Inked(color,0));
        void Stripe(V a,V b,float width,int color,float opacity=1) {
            var offset=Right((b-a).normalized)*(.5f*width);
            var c=Inked(color,opacity);
            Face(a-offset,b-offset,b+offset,a+offset,c,c);
        }
        void Line(V a,V b,float width,int color,float opacity=1,float taper=1) {
            var offset=V.Cross(b-a,camera-(a+b)*.5f).normalized*(width*.5f);
            var c=Inked(color,opacity);
            Face(a-offset,a+offset,b+offset*taper,b-offset*taper,c,c);
        }
        void Shine(V p,float size,int color,float opacity=1,float stretch=1) {
            V x=across*size,y=vertical*(size*stretch);
            var c=Inked(color,opacity);
            Face(p-x,p-y,p+x,p+y,c,c);
        }
        void Flash(V p,float size,int color,float opacity=1) {
            Shine(p,size,color,opacity*.36f);
            Shine(p,.68f*size,White,opacity,.23f);
            Shine(p,.19f*size,White,opacity,4.3f);
        }
        // Collars also form a ground disk (inner=0), luminous cylindrical
        // walls (inner=outer), tapered wakes and tilted billboard arcs.
        void Arc(V p,V u,V v,float inner,float outer,int color,float a,float b,
            float start,float angle,int steps,float height=0)
        {
            if(angle==0 || steps<1) return;
            var lo=Inked(color,a);var hi=Inked(color,b);
            float r=start*Mathf.Deg2Rad;
            V prev=u*Mathf.Sin(r)+v*Mathf.Cos(r);
            for(int i=1;i<=steps;i++) {
                r=(start+angle*i/steps)*Mathf.Deg2Rad;
                V next=u*Mathf.Sin(r)+v*Mathf.Cos(r);
                Face(p+prev*inner,p+next*inner,p+next*outer+Up*height,p+prev*outer+Up*height,lo,hi);
                prev=next;
            }
        }
        void Ring(V p,float radius,float width,int color,float opacity=1,float start=0,float angle=360) =>
            Arc(p,V.right,V.forward,Mathf.Max(0,radius-width),radius,color,opacity,opacity,start,angle,
                Mathf.Max(3,Mathf.CeilToInt(Mathf.Abs(angle)/(radius>5?5:10))));
        void Field(V p,float radius,int color,float inner,float outer) =>
            Arc(p,V.right,V.forward,0,radius,color,inner,outer,0,360,48);
        void Halo(V p,float radius,float height,int color,float opacity,float spread=0) =>
            Arc(p,V.right,V.forward,radius,radius+spread,color,opacity,0,0,360,radius>5?72:40,height);
        void Rim(V p,float radius,int color,float opacity=1) {
            Ring(p,radius+.05f,.21f,Night,.8f*opacity);
            Ring(p,radius,.108f,color,opacity);
            Halo(p,radius,.58f,color,.6f*opacity);
        }
        void Dots(V p,float radius,float start,int count,int color,float width=.09f,float duty=.63f) {
            for(int i=0;i<count;i++) Ring(p,radius,width,color,.95f,start+i*360f/count,duty*360/count);
        }
        void Sparks(V p,float radius,float high,int count,int color,float phase,float opacity=1) {
            for(int i=0;i<count;i++) {
                float u=Mathf.Repeat(i*.749f+phase*(.77f+i%5*.087f),1);
                V at=p+Ray(i*137.51f+u*19,radius*(.72f+.064f*(i%5)+.14f*u))+Up*(high*u);
                Shine(at,(.032f+.022f*(i%4)),i%4==1?White:color,4*u*(1-u)*opacity,1.45f);
            }
        }
    }
}
