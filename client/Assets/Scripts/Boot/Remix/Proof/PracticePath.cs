using UnityEngine;
using V = UnityEngine.Vector3;

namespace Ac.Remix
{
    // Used only by the unattended player proof. Search public map geometry, then
    // send ordinary movement buttons. A route never edits an authoritative pose.
    internal sealed class PracticePath
    {
        int size,limit;
        int[] previous,queue;
        int start=-1, goal=-1, next, version=-1;
        int Id(int x,int z) => (Mathf.Clamp(z,-limit,limit)+limit)*size+Mathf.Clamp(x,-limit,limit)+limit;
        V Point(int id) => new V(id%size-limit,0,id/size-limit);
        public static bool Sight(int map,V from,V to)
        {
            V line=to-from;
            var ray=new Ray(from,line);
            float length=line.magnitude;
            foreach(var box in Data.Maps[map].Solids) {
                var bounds=new Bounds(new V(box.X,.5f*box.H,box.Z),new V(2*box.W,box.H,2*box.D));
                if(bounds.IntersectRay(ray,out float hit) && hit<length-.01f) return false;
            }
            return true;
        }
        public V Waypoint(int map,V from,V to)
        {
            if(version!=map) {
                limit=Mathf.CeilToInt(Data.Maps[map].Limit); size=2*limit+1;
                previous=new int[size*size]; queue=new int[size*size]; start=goal=-1; version=map;
            }
            int a=Id(Mathf.RoundToInt(from.x),Mathf.RoundToInt(from.z));
            int b=Id(Mathf.RoundToInt(to.x),Mathf.RoundToInt(to.z));
            if(a==b || (to-from).sqrMagnitude<3.5f) return to;
            if(start==a && goal==b && map==version) return Point(next);
            start=a; goal=b; version=map;
            for(int i=0;i<previous.Length;i++) previous[i]=-1;
            previous[start]=start;
            int read=0, write=1;
            queue[0]=start;
            var m=Data.Maps[map];
            while(read<write && previous[b]<0)
            {
                int id=queue[read++];
                V pos=Point(id);
                for(int dx=-1;dx<=1;dx++) for(int dz=-1;dz<=1;dz++)
                {
                    float x=pos.x+dx, z=pos.z+dz;
                    if(!m.Free(x,z,.62f) || !m.Free(x-dx*.5f,z-dz*.5f,.45f)) continue;
                    int adjacent=Id((int)x,(int)z);
                    if(previous[adjacent]>=0) continue;
                    previous[adjacent]=id; queue[write++]=adjacent;
                }
            }
            next=b;
            if(previous[b]<0) return to;
            while(previous[next]!=start && (Point(next)-from).sqrMagnitude>4.5f) next=previous[next];
            return Point(next);
        }
    }
}
