using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using V = UnityEngine.Vector3;

namespace Ac.Remix
{
    // Batch procedural scenery into vertex-coloured meshes. An alpha of zero is ink
    // with a fixed colour (lights, road markings and telegraphs), not transparency.
    internal sealed class Art : Ac.View.ModelMeshBuilder
    {
        public const int Ink = 0x182037, Cream = 0xfff3cf, Red = 0xf74640, Gold = 0xffbb24;
        public const int Mint = 0x44f2c0, Steel = 0x3f5373, Brown = 0x783d38;
        public static Color32 C(int color) => new Color32((byte)(color >> 16), (byte)(color >> 8),
            (byte)color, (byte)(color >> 24 == 0 ? 255 : color >> 24 == 1 ? 0 : color >> 24 == 2 ? 192 : color >> 24 == 3 ? 120 :
                color >> 24 == 5 ? 224 : color >> 24 == 6 ? 236 : 60));
        public static int Lit(int color) => color | 0x1000000;
        public static V XZ(Point p, float y = 0) => new V(p.X, y, p.Z);
        public static V Radius(float angle, float radius) => Quaternion.Euler(0, angle, 0) * V.forward * radius;
        public static V At(float x, float y, float z) => new V(x,y,z);
        public void Box(V p, V dimensions, int color, float bevel = 0, float rx = 0, float ry = 0, float rz = 0)
        {
            BeveledBox(p, dimensions * .5f, bevel, C(color), Quaternion.Euler(rx, ry, rz));
        }
        public void Beam(V from, V to, float width, float height, int color, float bevel = 0)
        {
            var delta = to - from;
            if (delta.sqrMagnitude < .000001f) return;
            BeveledBox((to + from) / 2, new V(width, height, delta.magnitude) * .5f,
                bevel, C(color), Quaternion.LookRotation(delta, Math.Abs(delta.normalized.y) > .99f ? V.forward : V.up));
        }
        public void Tri(V a, V b, V c, V normal, int color)
        {
            Triangle(a,b,c,normal,C(color),V.zero,Quaternion.identity);
        }
        public void Quad(V a, V b, V c, V d, V normal, int color)
        {
            Face(a,b,c,d,normal,C(color),V.zero,Quaternion.identity);
        }
        public void Ball(V p, V radii, int color, int sides = 9, int rings = 6, float tilt = 0)
        {
            var rot = Quaternion.Euler(0,0,tilt);
            V Offset(int i, int j)
            {
                float a = i * Mathf.PI * 2 / sides, h = j * Mathf.PI / rings - Mathf.PI / 2;
                var unit = new V(Mathf.Cos(a) * Mathf.Cos(h), Mathf.Sin(h), Mathf.Sin(a) * Mathf.Cos(h));
                return rot * V.Scale(unit,radii);
            }
            for (int i = 0; i < sides; ++i)
                for (int j = 0; j < rings; ++j)
                {
                    V a = Offset(i,j), b = Offset(i+1,j), c = Offset(i+1,j+1), d = Offset(i,j+1);
                    if (j == 0) Tri(p+a,p+c,p+d,a+c+d,color);
                    else if (j == rings-1) Tri(p+a,p+b,p+c,a+b+c,color);
                    else Quad(p+a,p+b,p+c,p+d,a+b+c+d,color);
                }
        }
        public void Round(V p, float r, int color, int sides = 8) => Ball(p,V.one*r,color,sides,5);
        public void Tube(V a, V b, float ra, float rb, int color, int sides = 10)
        {
            V axis = (b-a).normalized;
            V u = V.Cross(axis, Mathf.Abs(axis.y) > .95f ? V.right : V.up).normalized;
            V v = V.Cross(axis,u);
            V Rim(int index)
            {
                float t = Mathf.PI * 2 * index / sides;
                return u * Mathf.Cos(t) + v * Mathf.Sin(t);
            }
            for (int i = 0; i < sides; ++i)
            {
                V t = Rim(i), s = Rim(i+1);
                if (rb > 0) Quad(a+ra*t,a+ra*s,b+rb*s,b+rb*t,t+s,color);
                else Tri(a+ra*t,a+ra*s,b,t+s,color);
                Tri(a,a+ra*t,a+ra*s,-axis,color);
                if (rb > 0) Tri(b,b+rb*t,b+rb*s,axis,color);
            }
        }
        public void Ring(V p, float r, float thickness, int color, int count = 40, bool broken = false)
        {
            for (int i = 0; i < count; ++i)
            {
                V a = Radius(i*360f/count,1), b = Radius((i+(broken ? .74f : 1f))*360f/count,1);
                Quad(p+a*r,p+b*r,p+b*(r-thickness),p+a*(r-thickness),V.up,color);
            }
        }
        public void Star(V p, float radius, int color, int tips = 5)
        {
            V Ray(int i) => Quaternion.AngleAxis(i*180f/tips,V.forward) * V.up * ((i%2==0 ? 1 : .45f)*radius);
            for (int i=0; i<tips*2; ++i)
            {
                Tri(p,p+Ray(i),p+Ray(i+1),V.back,color);
                Tri(p,p+Ray(i),p+Ray(i+1),V.forward,color);
            }
        }

        public static Transform Child(Transform parent, string name, V at = default)
        {
            var t = new GameObject(name).transform;
            t.SetParent(parent, false); t.localPosition = at;
            return t;
        }
        static Material shared;
        public static Material Material => shared ? shared : shared = Resources.Load<Material>("RemixInk");
        public static Transform Put(Transform parent, Mesh mesh, V at = default, bool shadow = true)
        {
            var t = Child(parent, mesh.name, at);
            t.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            var mr = t.gameObject.AddComponent<MeshRenderer>();
            mr.sharedMaterial = Material;
            mr.shadowCastingMode = shadow ? ShadowCastingMode.On : ShadowCastingMode.Off;
            mr.receiveShadows = shadow;
            mr.lightProbeUsage = LightProbeUsage.Off;
            mr.reflectionProbeUsage = ReflectionProbeUsage.Off;
            return t;
        }
        static readonly Dictionary<string,Mesh> cache = new Dictionary<string,Mesh>();
        public static Mesh Cached(string name, Action<Art> draw)
        {
            if (cache.TryGetValue(name,out var mesh) && mesh) return mesh;
            var a = new Art(); draw(a);
            return cache[name] = a.Finish(name);
        }
        public static void ClearCache()
        {
            foreach (var mesh in cache.Values) if (mesh) UnityEngine.Object.Destroy(mesh);
            cache.Clear();
        }
    }
}
