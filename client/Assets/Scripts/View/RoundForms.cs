using UnityEngine;
using V=UnityEngine.Vector3;

namespace Ac.View
{
    public partial class ModelMeshBuilder
    {
        private void Indices(int a,int b,int c)
        {
            _indices.Add(a);_indices.Add(b);_indices.Add(c);
        }

        // A single vertex at each pole and a welded longitude seam. The inverse
        // radii transform the normal correctly on a flattened or tilted oval.
        public void Ellipsoid(V center,V radii,Quaternion rotation,Color32 color,int sides,int rings)
        {
            if(radii.x<=0 || radii.y<=0 || radii.z<=0 || sides<3 || rings<2) return;
            var inverse=new V(1/radii.x,1/radii.y,1/radii.z);
            int first=_vertices.Count;
            Vertex(center-rotation*V.up*radii.y,rotation*V.down,color);
            Vertex(center+rotation*V.up*radii.y,rotation*V.up,color);
            for(int j=1;j<rings;j++) {
                float h=j*(Mathf.PI/rings)-Mathf.PI*.5f;
                float y=Mathf.Sin(h),r=Mathf.Cos(h);
                int row=_vertices.Count;
                for(int i=0;i<sides;i++) {
                    float angle=i*(2*Mathf.PI/sides);
                    var unit=new V(r*Mathf.Cos(angle),y,r*Mathf.Sin(angle));
                    Vertex(center+rotation*V.Scale(unit,radii),rotation*V.Scale(unit,inverse).normalized,color);
                    int a=row+i,b=row+(i+1)%sides;
                    if(j==1) Indices(first,a,b);
                    else {
                        Indices(a-sides,a,b);
                        Indices(a-sides,b,b-sides);
                    }
                    if(j==rings-1) Indices(a,first+1,b);
                }
            }
        }

        // The side wall has a shared tangent field even on a tapered cylinder.
        // Duplicate the rim only at the planar caps to keep their hard edge.
        public void Frustum(V a,V b,float ra,float rb,Color32 color,int sides)
        {
            if(ra<=0) {
                if(rb>0) Frustum(b,a,rb,0,color,sides);
                return;
            }
            V axis=b-a;
            float length=axis.magnitude;
            if(length<.000001f || sides<3) return;
            axis/=length;
            V u=V.Cross(axis,Mathf.Abs(axis.y)>.95f?V.right:V.up).normalized;
            V v=V.Cross(axis,u);
            float da=2*Mathf.PI/sides,slope=(ra-rb)/length;
            V Rim(float t) => u*Mathf.Cos(t)+v*Mathf.Sin(t);
            int first=_vertices.Count;
            bool capped=rb>0;
            int stride=capped?4:3;
            Vertex(a,-axis,color);
            if(capped) Vertex(b,axis,color);
            int row=_vertices.Count;
            for(int i=0;i<sides;i++) {
                V dir=Rim(i*da),normal=(dir+axis*slope).normalized;
                V p=a+dir*ra,q=b+dir*rb;
                Vertex(p,normal,color);
                Vertex(p,-axis,color);
                int j=row+stride*i,k=row+stride*((i+1)%sides);
                Indices(first,k+1,j+1);
                if(capped) {
                    Vertex(q,normal,color);
                    Vertex(q,axis,color);
                    Indices(j,k,k+2);
                    Indices(j,k+2,j+2);
                    Indices(first+1,j+3,k+3);
                } else {
                    Vertex(b,(Rim((i+.5f)*da)+axis*slope).normalized,color);
                    Indices(j,k,j+2);
                }
            }
        }

        // Transport a section frame along a curved path. A colour boundary
        // duplicates its two end rings but never inserts a cap between them.
        public void Sweep(int sections,int sides,System.Func<float,V> center,
            System.Func<float,float> radius,System.Func<int,Color32> band,bool circle=false)
        {
            if(sections<2 || sides<3) return;
            V previous=V.zero,u=V.zero;
            float delta=.25f/sections;
            int lastRow=0,firstRow=_vertices.Count;
            Color32 lastColor=default;
            for(int j=0;j<=sections;j++) {
                float t=j/(float)sections;
                float lo=circle?t-delta:Mathf.Max(0,t-delta);
                float hi=circle?t+delta:Mathf.Min(1,t+delta);
                V p=center(t),tangent=center(hi)-center(lo);
                float r=radius(t),len=tangent.magnitude;
                if(len<.000001f || r<=0) return;
                tangent/=len;
                float taper=(radius(lo)-radius(hi))/len;
                if(j==0)
                    u=V.Cross(tangent,Mathf.Abs(tangent.y)>.92f?V.forward:V.up).normalized;
                else u=(Quaternion.FromToRotation(previous,tangent)*u).normalized;
                V v=V.Cross(tangent,u);
                Color32 color=band(Mathf.Min(j,sections-1));
                bool split=j>0 && !color.Equals(lastColor);
                int row=_vertices.Count;
                for(int i=0;i<sides;i++) {
                    float a=i*(2*Mathf.PI/sides);
                    V dir=u*Mathf.Cos(a)+v*Mathf.Sin(a);
                    if(circle && j==sections)
                        Vertex(_vertices[firstRow+i],_normals[firstRow+i],color);
                    else Vertex(p+dir*r,(dir+tangent*taper).normalized,split?lastColor:color);
                    if(j==0) continue;
                    int k=(i+1)%sides;
                    Indices(lastRow+i,lastRow+k,row+k);
                    Indices(lastRow+i,row+k,row+i);
                }
                if(!circle && (j==0 || j==sections)) {
                    int cap=_vertices.Count;
                    V axis=j==0?-tangent:tangent;
                    Vertex(p,axis,color);
                    for(int i=0;i<sides;i++) {
                        Vertex(_vertices[row+i],axis,color);
                        int next=cap+1+(i+1)%sides;
                        if(j==0) Indices(cap,next,cap+1+i);
                        else Indices(cap,cap+1+i,next);
                    }
                }
                lastRow=row;
                if(split) {
                    lastRow=_vertices.Count;
                    for(int i=0;i<sides;i++) Vertex(_vertices[row+i],_normals[row+i],color);
                }
                lastColor=color;
                previous=tangent;
            }
        }

        // Six samples in each corner octant form three face normals plus their
        // bisectors. Flat panels reuse the edge vertices without shading seams.
        public void FilletBox(V center,V half,float radius,Color32 color,Quaternion rotation)
        {
            float r=Mathf.Min(radius,.8f*Mathf.Min(half.x,Mathf.Min(half.y,half.z)));
            if(r<=0) { BeveledBox(center,half,0,color,rotation);return; }
            var inset=half-V.one*r;
            int first=_vertices.Count;
            void Tri(int a,int b,int c) {
                var normal=V.Cross(_vertices[b]-_vertices[a],_vertices[c]-_vertices[a]);
                if(V.Dot(normal,_normals[a])<0) Indices(a,c,b);
                else Indices(a,b,c);
            }
            void Patch(int a,int b,int c,int d) { Tri(a,b,c);Tri(a,c,d); }
            for(int m=0;m<8;m++) {
                V sign=new V((m&1)==0?-1:1,(m&2)==0?-1:1,(m&4)==0?-1:1);
                V seed=V.Scale(inset,sign);
                int p=_vertices.Count;
                void Surface(V n) => Vertex(center+rotation*(seed+n*r),rotation*n,color);
                V x=V.right*sign.x,y=V.up*sign.y,z=V.forward*sign.z;
                Surface(x);Surface(y);Surface(z);
                Surface((x+y)*.70710678f);Surface((x+z)*.70710678f);Surface((y+z)*.70710678f);
                Tri(p,p+3,p+4);Tri(p+1,p+5,p+3);Tri(p+2,p+4,p+5);Tri(p+3,p+5,p+4);
            }
            for(int axis=0;axis<3;axis++) {
                int u=(axis+1)%3,v=(axis+2)%3;
                int along=6<<axis,across=6<<u,up=6<<v;
                for(int side=0;side<2;side++) {
                    int p=first+along*side+axis;
                    Patch(p,p+across,p+across+up,p+up);
                }
                for(int mask=0;mask<4;mask++) {
                    int p=first+(mask&1)*across+((mask>>1)&1)*up,q=p+along,k=2+u+v;
                    Patch(p+u,q+u,q+k,p+k);
                    Patch(p+k,q+k,q+v,p+v);
                }
            }
        }
    }
}
