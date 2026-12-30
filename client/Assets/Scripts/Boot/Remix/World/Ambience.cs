using System.Collections.Generic;
using UnityEngine;
using static Ac.Remix.Art;
using V=UnityEngine.Vector3;

namespace Ac.Remix
{
    internal sealed partial class Scenery
    {
        Material air;
        FlareBatch contact;
        static readonly int Breeze=Shader.PropertyToID("_Breeze");

        void AirAndShade()
        {
            var map=Data.Maps[Map];
            // One ground batch for the entire level, including on low shadow
            // settings. Keep signs and projected combat warnings above it.
            contact=new FlareBatch(Root,"Ground contact",map.Solids.Length*3+8,-115);
            contact.Begin();
            foreach(var b in map.Solids) {
                if(b.Art==2 || b.Art==17 || b.Art==15) continue;
                V p=At(b.X,.015f,b.Z);
                V x=V.right*(b.W+.33f+Mathf.Min(.76f,b.W*.39f));
                V z=V.forward*(b.D+.33f+Mathf.Min(.76f,b.D*.39f));
                bool round=b.Art==11 || b.Art==16 || b.Art==19 || b.Art==3;
                contact.Spot(p,x,z,0x1a102a,round?.62f:.31f,0,
                    round?FlareBatch.Shape.Haze:FlareBatch.Shape.Shade);
                if(Map==4 && b.Art==11)
                    contact.Spot(p+V.up*.008f,x*1.73f,z*1.73f,b.X<0?NeonBlue:NeonPink,.51f,.79f);
                if(Map==2 && b.Art==6)
                    contact.Spot(p+V.up*.005f,x*1.61f,z*1.61f,0xff5412,.26f,.81f);
                if(Map==5 && b.Art==14)
                    contact.Spot(p+V.up*.009f,x*1.51f,z*1.51f,Mint,.29f,.8f);
            }
            contact.End();
            var shader=Resources.Load<Shader>("RemixAir");
            if(!shader || !shader.isSupported) {
                Debug.LogWarning("Atmospheric shader unavailable");
                return;
            }
            // One draw call, no CPU particle lifetimes or per-frame uploads.
            air=new Material(shader) {name="Air "+Map};
            air.SetFloat("_Climate",Map);
            var batch=Put(Root,CachedMesh("Drift "+Map,AirMesh),default,false).GetComponent<MeshRenderer>();
            batch.sharedMaterial=air;
            batch.sortingOrder=-110;
        }

        Mesh AirMesh()
        {
            int count=Map==0?720:Map==1?470:Map==2?1170:Map==3?380:Map==4?320:640;
            float edge=Data.Maps[Map].Limit;
            var roll=new System.Random(705+Map);
            float Range(float lo,float hi) => lo+(hi-lo)*(float)roll.NextDouble();
            var points=new V[count*4];
            var items=new List<Vector4>(count*4);
            var colors=new Color32[count*4];
            var indices=new int[count*6];
            for(int i=0;i<count;i++) {
                float x=Range(-edge,edge),z=Range(-edge,edge);
                float size=Range(.022f,.062f);
                int tint;
                switch(Map) {
                    case 0: tint=i%4==0?0xffffbf:i%3==0?0xffef79:0xfffdea;break;
                    case 1: tint=i%3==0?Gold:i%3==1?Pink:Mint;size*=1.54f;break;
                    case 2: tint=i%5==0?0xff601f:i%3==0?0xffba37:0xffdf72;size*=1.97f;break;
                    case 3:
                        var fields=Data.Maps[Map].Fields;
                        var ice=fields[i%fields.Length];
                        x=ice.X+Range(-ice.W,ice.W);z=ice.Z+Range(-ice.D,ice.D);
                        tint=0xbdffff;
                        break;
                    case 4:
                        x=(i%2==0?1:-1)*Range(14,edge);
                        tint=x<0?NeonBlue:NeonPink;
                        break;
                    default: tint=i%3==0?0x84bfff:0xe5f4ff;break;
                }
                int p=4*i,k=6*i;
                var home=At(x,Range(0,1),z);
                float seed=Range(.02f,.99f);
                for(int j=0;j<4;j++) {
                    points[p+j]=home;
                    colors[p+j]=C(tint);
                    items.Add(new Vector4(j==0 || j==3?-1:1,j<2?-1:1,size,seed));
                }
                indices[k]=p;indices[k+1]=p+1;indices[k+2]=p+2;
                indices[k+3]=p;indices[k+4]=p+2;indices[k+5]=p+3;
            }
            var mesh=new Mesh();
            mesh.vertices=points;
            mesh.colors32=colors;
            mesh.SetUVs(0,items);
            mesh.SetTriangles(indices,0,false);
            mesh.bounds=new Bounds(V.up*6,At(edge*2+16,26,edge*2+16));
            return mesh;
        }
    }
}
