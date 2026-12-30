using System.Collections.Generic;
using UnityEngine;
using static Ac.Remix.Art;
using V=UnityEngine.Vector3;

namespace Ac.Remix
{
    // All ribbons, glows and soft particles in a batch share a single dynamic
    // mesh. Indices and UVs are bounded and no GameObject is spawned per hit.
    internal sealed class FlareBatch
    {
        public enum Shape { Edge, Glow, Haze, Ring, Strip, Plume, Shade }
        readonly Mesh mesh;
        readonly MeshRenderer renderer;
        readonly List<V> points;
        readonly List<Vector4> uv;
        readonly List<Color32> colors;
        readonly int[] indices;
        static Material light;

        static Material Light {
            get {
                if(!light) {
                    var shader=Resources.Load<Shader>("RemixFlare");
                    if(shader && shader.isSupported) light=new Material(shader) {name="Combat light"};
                    else Debug.LogError("Combat light shader unavailable");
                }
                return light;
            }
        }

        // Shared, feathered contact patches stay on the ground through the
        // walk cycle and soften against both grass and bright arena floors.
        public static Transform Contact(Transform root,string name,float width,float length)
        {
            Mesh patch=Cached(name,a=>{
                V x=V.right*width,z=V.forward*length;
                a.Quad(-x-z,x-z,x+z,-x+z,V.up,0x130e2a);
                x*=.66f;z*=.68f;
                a.Quad(-x-z,x-z,x+z,-x+z,V.up,0x110f24);
            });
            if(!patch.HasVertexAttribute(UnityEngine.Rendering.VertexAttribute.TexCoord0)) {
                var coords=new List<Vector4>(8);
                var colors=patch.colors32;
                var vertices=patch.vertices;
                for(int i=0;i<8;i++) {
                    var point=vertices[i];
                    coords.Add(new Vector4(Mathf.Sign(point.x),Mathf.Sign(point.z),(float)Shape.Haze,0));
                    colors[i].a=i<4?(byte)101:(byte)72;
                }
                patch.SetUVs(0,coords);
                patch.colors32=colors;
            }
            var at=Put(root,patch,V.up*.024f,false);
            var mr=at.GetComponent<MeshRenderer>();
            mr.sharedMaterial=Light;
            mr.sortingOrder=-100;
            return at;
        }

        public FlareBatch(Transform parent,string name,int limit,int order=-10)
        {
            int capacity=4*limit;
            points=new List<V>(capacity);
            uv=new List<Vector4>(capacity);
            colors=new List<Color32>(capacity);
            indices=new int[6*limit];
            for(int n=0;n<limit;n++) {
                int j=n*6,k=n*4;
                indices[j]=k;indices[j+1]=k+1;indices[j+2]=k+2;
                indices[j+3]=k+2;indices[j+4]=k+3;indices[j+5]=k;
            }
            mesh=new Mesh {name=name};
            mesh.MarkDynamic();
            renderer=Put(parent,mesh,default,false).GetComponent<MeshRenderer>();
            renderer.sharedMaterial=Light;
            renderer.sortingOrder=order;
            Hide();
        }
        public void Begin() { points.Clear();uv.Clear();colors.Clear(); }
        public void Hide() => renderer.enabled=false;
        public void Dispose() {
            if(renderer) Object.Destroy(renderer.gameObject);
            if(mesh) Object.Destroy(mesh);
        }
        public static void Release() { if(light) Object.Destroy(light); }
        public void End() {
            if(points.Count==0 || !light) { Hide();return; }
            mesh.Clear();
            mesh.SetVertices(points);
            mesh.SetColors(colors);
            mesh.SetUVs(0,uv);
            mesh.SetTriangles(indices,0,points.Count/4*6,0,true);
            renderer.enabled=true;
        }
        public void Quad(V a,V b,V c,V d,int tint,float alpha,Shape shape,float add=0)
        {
            if(alpha<.004f || points.Count>=points.Capacity) return;
            var col=C(tint);
            col.a=(byte)Mathf.RoundToInt(255*Mathf.Clamp01(alpha));
            points.Add(a);points.Add(b);points.Add(c);points.Add(d);
            colors.Add(col);colors.Add(col);colors.Add(col);colors.Add(col);
            uv.Add(new Vector4(-1,-1,(float)shape,add));uv.Add(new Vector4(1,-1,(float)shape,add));
            uv.Add(new Vector4(1,1,(float)shape,add));uv.Add(new Vector4(-1,1,(float)shape,add));
        }
        public void Slash(V start,V end,V width,int tint,float alpha,Shape shape=Shape.Edge,float add=0)
            => Quad(start-width,end-width,end+width,start+width,tint,alpha,shape,add);
        public void Spot(V at,V right,V up,int tint,float alpha,float add=.28f,Shape shape=Shape.Haze)
            => Slash(at-right,at+right,up,tint,alpha,shape,add);
        public void Star(V at,V x,V y,int tint,float strength)
        {
            Spot(at,x*.51f,y*.51f,tint,strength*.63f,.64f);
            Slash(at-x,at+x,.14f*y,tint,strength,Shape.Glow,.52f);
            Slash(at-y,at+y,.14f*x,tint,strength,Shape.Glow,.52f);
            Slash(at-x*.74f,at+x*.74f,.027f*y,0xfffff4,strength);
            Slash(at-y*.74f,at+y*.74f,.027f*x,0xfffff4,strength);
        }
    }
}
