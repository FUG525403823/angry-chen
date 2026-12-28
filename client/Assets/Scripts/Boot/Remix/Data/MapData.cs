using System;

namespace Ac.Remix
{
    internal readonly struct Point
    {
        public readonly float X, Z;
        public Point(float x, float z) { X = x; Z = z; }
    }
    internal readonly struct Obstacle
    {
        public readonly float X, Z, W, D, H;
        public readonly int Art;
        public Obstacle(float x, float z, float w, float d, float h, int art)
        { X = x; Z = z; W = w; D = d; H = h; Art = art; }
    }
    internal readonly struct GroundArea
    {
        public readonly float X,Z,W,D;
        public GroundArea(float x,float z,float w,float d) { X=x;Z=z;W=w;D=d; }
    }
    internal sealed class MapData
    {
        public readonly string Name, Boss, Tip;
        public readonly string[] Guide;
        public readonly int Act;
        public readonly float Limit;
        public readonly Obstacle[] Boxes, Solids;
        public readonly Point[] Route, Nodes, Stations, Zones;
        public readonly Point Start, BossStart;
        public readonly GroundArea[] Fields;
        public bool Special(float x,float z)
        {
            foreach(var a in Fields)
                if(Math.Abs(x-a.X)<a.W && Math.Abs(z-a.Z)<a.D) return true;
            return false;
        }
        public readonly string[] ZoneNames;
        public string Region(float x,float z)
        {
            float best=float.MaxValue;int id=0;
            for(int i=0;i<Zones.Length;i++) {
                float dx=x-Zones[i].X,dz=z-Zones[i].Z;
                float d=dx*dx+dz*dz;
                if(d<best) {best=d;id=i;}
            }
            return ZoneNames[id];
        }
        public MapData(string name, string boss, string tip, int act, float limit,
                       Obstacle[] boxes, Point[] route, Point[] nodes, Point[] stations, string[] guide,
                       Point start, Point bossStart, Point[] zones, string[] zoneNames, GroundArea[] fields)
        {
            Name = name; Boss = boss; Tip = tip; Act = act; Limit = limit;
            Start=start; BossStart=bossStart; Zones=zones; ZoneNames=zoneNames; Fields=fields;
            Boxes = boxes; Route = route; Nodes = nodes; Stations = stations; Guide = guide;
            Solids = new Obstacle[boxes.Length+stations.Length];
            Array.Copy(boxes, Solids, boxes.Length);
            for(int i=0;i<stations.Length;i++)
                Solids[boxes.Length+i]=new Obstacle(stations[i].X,stations[i].Z,
                    Data.SupplyWidth,Data.SupplyDepth,Data.SupplyHeight,-1);
        }
        public bool Free(float x, float z, float r)
        {
            if (Math.Max(Math.Abs(x), Math.Abs(z)) + r > Limit) return false;
            foreach (var b in Solids)
                if (Math.Abs(x - b.X) < b.W + r && Math.Abs(z - b.Z) < b.D + r) return false;
            return true;
        }
    }
}
