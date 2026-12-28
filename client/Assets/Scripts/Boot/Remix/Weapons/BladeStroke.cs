using UnityEngine;
using UnityEngine.Rendering;
using static Ac.Remix.Art;
using V=UnityEngine.Vector3;

namespace Ac.Remix
{
    // The hand, the teammate rig and the edge of the crescent all sample this
    // same motion. A hit animation has one cutting pass; recovery travels low.
    internal static class Strike
    {
        public readonly struct Pose
        {
            public readonly V Position;
            public readonly Quaternion Rotation;
            public Pose(V point,Quaternion turn) { Position=point;Rotation=turn; }
            public Pose(V point,V angles) : this(point,Quaternion.Euler(angles)) {}
            public static Pose Blend(Pose a,Pose b,float weight) =>
                new Pose(V.Lerp(a.Position,b.Position,weight),Quaternion.Slerp(a.Rotation,b.Rotation,weight));
        }
        public static float Duration(int step,bool fast) =>
            (step==0?.62f:step==3?.43f:step==2?.337f:.316f)*(fast?.71f:1);
        public static float Duration(int step,Player p)
        {
            float seconds=Duration(step,p.Fury>0);
            int mod=(p.Mods>>(p.Gun*2))&3;
            if(step>0 && mod==1 || step==0 && mod==3) seconds*=.8f;
            if(step==0 && mod==2) seconds*=1.2f;
            return p.Contract==6?seconds*1.15f:seconds;
        }
        public static float Windup(int step) => step==0?.31f:step==3?.238f:.156f;
        public static float Finish(int step) => step==0?.562f:step==3?.508f:.49f;
        static float Smooth(float t) => Mathf.SmoothStep(0,1,t);
        static readonly V[] Start={
            At(.19f,-.091f,.369f),At(.244f,-.129f,.351f),At(-.129f,-.209f,.441f),At(.081f,-.052f,.352f)
        };
        static readonly V[] End={
            At(.027f,-.248f,.484f),At(-.176f,-.214f,.439f),At(.271f,-.093f,.384f),At(-.025f,-.249f,.451f)
        };
        static readonly V[] Raise={At(-68,18,8),At(-17,43,-44),At(2,-51,64),At(-51,22,-8)};
        static readonly V[] Follow={At(34,-9,5),At(32,-59,-64),At(-30,50,102),At(33,3,-15)};
        static readonly V[] Low={At(-3,3,6),At(28,-23,-24),At(-8,24,42),At(23,-22,8)};
        public static Pose Cut(int step,float u)
        {
            float arc=4*u*(1-u);
            var point=V.Lerp(Start[step],End[step],u);
            point.z+=arc*(step==0?.113f:.146f);
            point.y+=arc*(step==1?.063f:step==2?-.026f:.033f);
            var angle=V.Lerp(Raise[step],Follow[step],u);
            if(step==1) angle.x-=arc*14;
            if(step==2) angle.x+=arc*10;
            if(step==3) angle.y-=arc*13;
            return new Pose(point,angle);
        }
        public static Pose Sample(int step,float t,Pose origin,Pose rest,bool remote=false,float pitch=0)
        {
            float start=Windup(step),end=Finish(step);
            Pose Map(Pose value) => remote?Remote(value,pitch):value;
            if(t<start) return Pose.Blend(origin,Map(Cut(step,0)),Smooth(t/start));
            if(t<=end) return Map(Cut(step,Smooth((t-start)/(end-start))));
            var from=Map(Cut(step,1));
            float u=(t-end)/(1-end);
            float reach=step==2?.204f:.151f;
            var low=Map(new Pose(At(reach,step==2?-.172f:-.303f,.374f),Low[step]));
            // A quadratic arc keeps the guard from retracing the hit on return.
            u=Smooth(u);
            return Pose.Blend(Pose.Blend(from,low,u),Pose.Blend(low,rest,u),u);
        }
        public static Pose Remote(Pose value,float pitch)
        {
            return new Pose(At(value.Position.x*.87f,.047f+(value.Position.y+.191f)*1.32f,
                .38f+(value.Position.z-.397f)*1.16f),Quaternion.Euler(-pitch*.38f,0,0)*value.Rotation);
        }
    }

    // A short-lived swept blade surface. Fixed subdivisions, even at low frame
    // rates; no particle spacing, allocations per slash or extra damage events.
    internal sealed class BladeStroke
    {
        const int Segments=36, Bands=7;
        readonly V[] points=new V[(Segments+1)*Bands];
        readonly Color32[] colors=new Color32[(Segments+1)*Bands];
        static readonly float[] Width={-.86f,-.461f,-.153f,-.032f,.017f,.091f,.23f};
        static readonly float[] Alpha={0,.23f,.67f,.94f,1,.51f,0};
        readonly Transform root;
        readonly Mesh mesh;
        static Material glow;
        public BladeStroke(Transform parent)
        {
            mesh=new Mesh { name="Blade crescent" };
            mesh.MarkDynamic();
            mesh.vertices=points;
            var indices=new int[Segments*(Bands-1)*6];
            int k=0;
            for(int i=0;i<Segments;i++) for(int n=0;n<Bands-1;n++) {
                int j=i*Bands+n;
                indices[k++]=j;indices[k++]=j+Bands;indices[k++]=j+1;
                indices[k++]=j+1;indices[k++]=j+Bands;indices[k++]=j+Bands+1;
            }
            mesh.triangles=indices;
            mesh.bounds=new Bounds(V.zero,V.one*11);
            root=Put(parent,mesh,V.zero,false);
            var mr=root.GetComponent<MeshRenderer>();
            if(!glow) {
                var shader=Resources.Load<Shader>("RemixCut");
                if(shader && shader.isSupported) glow=new Material(shader) {name="Blade light"};
                else Debug.LogWarning("Blade light shader unavailable");
            }
            mr.sharedMaterial=glow;
            mr.shadowCastingMode=ShadowCastingMode.Off;
            Hide();
        }
        public void Hide() => root.gameObject.SetActive(false);
        public void Dispose() { if(mesh) Object.Destroy(mesh); }
        public static void Release() { if(glow) Object.Destroy(glow); }
        public void Draw(int step,float t,bool extended,bool remote=false,float pitch=0)
        {
            if(!glow || step<1 || step>3 || t<=Strike.Windup(step) || t>=.92f) { Hide();return; }
            float start=Strike.Windup(step),end=Strike.Finish(step);
            float tip=Mathf.SmoothStep(0,1,(t-start)/(end-start));
            float tail=Mathf.SmoothStep(0,.34f,(t-end-.035f)/.42f);
            float fade=1-Mathf.SmoothStep(0,1,(t-end-.038f)/.36f);
            float advance=Mathf.SmoothStep(0,1,(t-end+.16f)/.56f);
            float length=extended?1.167f:1.013f;
            float scale=remote?1.47f:1;
            V normal=step==3?At(-.99f,.17f,0):step==1?At(-.45f,.89f,0):At(.24f,-.97f,0);
            var forward=remote?Quaternion.Euler(-pitch*.38f,0,0)*V.forward:V.forward;
            // A cool leading edge, warm finisher, and a transparent tapered wake.
            var edge=step==3?new Color32(255,109,22,255):new Color32(13,174,255,255);
            var rim=step==3?new Color32(255,211,83,255):new Color32(86,255,244,255);
            for(int i=0;i<=Segments;i++) {
                float s=i/(float)Segments;
                float u=Mathf.Lerp(tail,tip,s);
                var pose=Strike.Cut(step,u);
                if(remote) pose=Strike.Remote(pose,pitch);
                // The newly drawn tip stays on the steel. The older edge
                // rolls forward as a single crescent, tapering at both ends.
                float travel=advance*(1-s*(1-Mathf.SmoothStep(0,1,(t-end)/.12f)));
                V ray=pose.Rotation*At(0,.1f,length);
                float profile=Mathf.Max(0,Mathf.Sin(s*Mathf.PI));
                V center=pose.Position+ray*scale+forward*(travel*(extended?2.02f:1.58f))
                         +normal*(profile*travel*(step==3?.33f:.43f));
                float size=(step==3?.304f:.237f)*profile*Mathf.Min(1,tip*5);
                for(int j=0;j<Bands;++j) {
                    int index=i*Bands+j;
                    float width=Width[j]*size;
                    points[index]=center+(normal*width+ray*(Mathf.Min(0,width)*.86f))*scale;
                    Color32 c=j==4?new Color32(255,255,237,255):j==3 || j==5?rim:edge;
                    c.a=(byte)(255*fade*Alpha[j]*Mathf.Min(1,profile*5));
                    colors[index]=c;
                }
            }
            root.gameObject.SetActive(true);
            mesh.vertices=points;
            mesh.colors32=colors;
        }
    }
}
