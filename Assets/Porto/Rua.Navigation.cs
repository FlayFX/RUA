using System.Collections.Generic;
using UnityEngine;

namespace Porto
{
    public sealed partial class Rua
    {
        // L'étal est derrière le comptoir. La destination est le trottoir où E fonctionne.
        static readonly Vector3 decorStop=Street.DecorFront+Vector3.back;
        static readonly Vector3 marketExit=V(6,0,4);
        Vector3 MapGoal(int id)=>id==1?HomeTarget:id==2?marketDoor:decorStop;

        // Un seul réseau pour toute la ville. Construction et calcul vers les trois
        // adresses une fois, puis simple lecture des virages à partir du joueur.
        sealed class StreetRoutes
        {
            sealed class Junction
            {
                internal Vector3 at;
                internal readonly List<Junction> links=new(4);
                internal readonly Junction[] next=new Junction[4];
                internal readonly float[] cost={0,float.PositiveInfinity,float.PositiveInfinity,float.PositiveInfinity};
            }
            readonly List<Junction> nodes=new();
            readonly List<(Junction a,Junction b)> spans=new();
            readonly List<Rect> walls=new();

            Junction Point(Vector3 p)
            {
                foreach(var n in nodes)if(n.at==p)return n;
                var j=new Junction{at=p};nodes.Add(j);return j;
            }

            internal StreetRoutes()
            {
                foreach(var lot in CityPlan.Lots)
                {
                    var p=lot.Center;
                    // Même tolérance au bord d’une façade que CityPlan.Free.
                    walls.Add(new Rect(p.x-lot.Width/2+.08f,p.z-lot.Depth/2+.08f,lot.Width-.16f,lot.Depth-.16f));
                }
                walls.Add(new Rect(-22.9f,-29.5f,1.8f,7.5f));
                walls.Add(new Rect(-15-Station.HallWidth/2,-32.8f,Station.HallWidth,10.8f));
                walls.Add(new Rect(-8.8f,-30,9.8f,8));
                walls.Add(new Rect(-13.7f,6.1f,4.7f,4.7f)); // fontaine
                walls.Add(new Rect(-21,11.3f,4.7f,4.7f));   // kiosque

                // Prolongements piétons aux extrémités des rues, allées du jardin et passage.
                var t=Station.Trail;
                var ew=new List<Vector4>(CityPlan.EastWest){
                    new(-18,-26,1,0),new(-21,-30,-29.95f,0),
                    new(-24,28.2f,36,0),new(t[0].z,-29.95f,-6,0),new(4,-29.95f,14,0),
                    new(21.6f,-29.95f,14,0),new(-69,-90,90,0),new(69,-90,90,0)};
                var ns=new List<Vector4>(CityPlan.NorthSouth){
                    new(t[1].x,-18,t[1].z,0),new(t[0].x,t[0].z,21.6f,0),
                    new(Station.Foot.x,Station.Foot.z,-18,0),new(decorStop.x,21.6f,decorStop.z,0),
                    new(6,0,4,0),new(-24,0,4,0),new(85,-69,-46,0),
                    new(-34,-69,-46,0),new(10,-69,-46,0),new(-66,-69,-46,0),
                    new(-89.4f,45,69,0),new(-33,45,69,0),new(15,45,69,0),new(85,45,69,0)};
                foreach(var h in ew)foreach(var v in ns)
                    if(h.x>=v.y&&h.x<=v.z&&v.x>=h.y&&v.x<=h.z)Point(V(v.x,0,h.x));
                Point(marketExit);
                foreach(var h in ew)Connect(h,false);
                foreach(var v in ns)Connect(v,true);
                Prepare(1,V(Station.Foot.x,0,Station.Foot.z));
                Prepare(2,marketExit);
                Prepare(3,decorStop);
            }

            void Connect(Vector4 lane,bool vertical)
            {
                Point(vertical?V(lane.x,0,lane.y):V(lane.y,0,lane.x));
                Point(vertical?V(lane.x,0,lane.z):V(lane.z,0,lane.x));
                var row=new List<Junction>();
                foreach(var j in nodes)
                {
                    float along=vertical?j.at.z:j.at.x;
                    if((vertical?j.at.x:j.at.z)==lane.x&&along>=lane.y&&along<=lane.z)row.Add(j);
                }
                row.Sort((a,b)=>vertical?a.at.z.CompareTo(b.at.z):a.at.x.CompareTo(b.at.x));
                for(int i=1;i<row.Count;i++)
                {
                    var a=row[i-1];var b=row[i];
                    if(!Clear(a.at,b.at))continue;
                    a.links.Add(b);b.links.Add(a);spans.Add((a,b));
                }
            }

            void Prepare(int id,Vector3 goal)
            {
                var open=new Queue<Junction>();
                var start=Point(goal);
                start.cost[id]=0;
                open.Enqueue(start);
                while(open.Count!=0)
                {
                    var node=open.Dequeue();
                    foreach(var n in node.links)
                    {
                        float d=node.cost[id]+Vector3.Distance(node.at,n.at);
                        if(d>=n.cost[id])continue;
                        n.cost[id]=d;n.next[id]=node;
                        open.Enqueue(n);
                    }
                }
            }

            // Le raccord entre une cour et sa rue doit rester du même côté des façades.
            bool Clear(Vector3 a,Vector3 b)
            {
                float x0=Mathf.Min(a.x,b.x),x1=Mathf.Max(a.x,b.x);
                float z0=Mathf.Min(a.z,b.z),z1=Mathf.Max(a.z,b.z);
                foreach(var r in walls)
                {
                    if(x0>=r.xMax||x1<=r.xMin||z0>=r.yMax||z1<=r.yMin)continue;
                    // Tolérer le départ sur le bord d’une emprise ou dans le kiosque.
                    if(a.x>r.xMin&&a.x<r.xMax&&a.z>r.yMin&&a.z<r.yMax)continue;
                    if(a.x==b.x||a.z==b.z)return false;
                    float dz=(b.z-a.z)/(b.x-a.x);
                    float s=a.z+(r.xMin-a.x)*dz,e=a.z+(r.xMax-a.x)*dz;
                    if(Mathf.Min(s,e)<r.yMax&&Mathf.Max(s,e)>r.yMin)return false;
                }
                return true;
            }

            internal void Follow(List<Vector3> points,int id)
            {
                var p=points[points.Count-1];
                float best=float.PositiveInfinity;
                Junction next=null;
                Vector3 join=p;
                foreach(var (a,b) in spans)
                {
                    var q=V(Mathf.Clamp(p.x,a.at.x,b.at.x),0,Mathf.Clamp(p.z,a.at.z,b.at.z));
                    float toA=a.cost[id]+Vector3.Distance(q,a.at),toB=b.cost[id]+Vector3.Distance(q,b.at);
                    // Favoriser le réseau, mais ne pas imposer un détour par une impasse voisine.
                    float score=Vector3.Distance(p,q)*2+Mathf.Min(toA,toB);
                    if(score>=best||!Clear(p,q))continue;
                    join=q;best=score;next=toA<=toB?a:b;
                }
                if(p!=join)points.Add(join);
                for(var n=next;n!=null;n=n.next[id])
                    if(points[points.Count-1]!=n.at)points.Add(n.at);
            }
        }

        StreetRoutes streets;
        readonly List<Vector3> route=new(48);
        void BuildRoute(Vector3 p,int id)
        {
            route.Clear();
            route.Add(p);
            bool home=Home(p);
            if(id==1&&home||id==2&&Shop(p)||id==3&&AtCounter(p,1))return;
            if(id==2&&Mathf.Abs(p.x-6)<.8f&&p.z>=4&&p.z<=6){route.Add(marketDoor);return;}
            if(Shop(p))
            {
                route.Add(marketDoor);
                route.Add(marketExit);
                p=marketExit;
            }
            if(!world.loft)
            {
                if(home){p=DoorPoint;route.Add(p);}
                if(id==3)
                {
                    if(p.z<4)route.Add(V(p.x,0,4));
                    if(p.z<21.6f)
                    {
                        route.Add(V(-6,0,Mathf.Max(4,p.z)));
                        route.Add(V(-6,0,21.6f));
                        route.Add(V(decorStop.x,0,21.6f));
                    }
                }
                else
                {
                    if(p.z>6){route.Add(V(-6,0,p.z));p=V(-6,0,4);}
                    if(p.z>=4||id==2)route.Add(V(p.x,0,4));
                    if(id==1)
                    {
                        route.Add(V(p.x,0,-4.68f));
                        route.Add(V(-6,0,-4.68f));
                    }
                    else route.Add(marketExit);
                }
                route.Add(MapGoal(id));
                return;
            }

            var foot=Station.Foot;
            float baseZ=Station.Offset.z+Station.StreetZ;
            var bottom=V(foot.x,0,baseZ);
            var top=V(foot.x,Station.Height,baseZ-Station.StairRun);
            bool stair=p.x>=foot.x-.9f&&p.x<=Station.Gate.x+.12f&&
                       p.z<=foot.z&&p.z>=Station.Approach.z-1.05f&&!Station.Inside(p);
            if(home||Station.AtGate(p)||stair)
            {
                if(id==1)
                {
                    if(p.z>baseZ)route.Add(bottom);
                    if(p.z>top.z)route.Add(top);
                    if(world.unlocked&&p.z>Station.Approach.z+.1f)route.Add(Station.Approach);
                    route.Add(HomeTarget);
                    return;
                }
                if(home){route.Add(Station.Landing);route.Add(Station.Gate);}
                if(home||p.z<=top.z)
                {
                    if(home||Mathf.Abs(p.x-foot.x)>.18f)route.Add(Station.Approach);
                    route.Add(top);
                }
                if(home||p.z<baseZ)route.Add(bottom);
                route.Add(foot);
            }
            else if(Station.Inside(p))
            {
                // Le quai est ouvert au nord. La volée n'est accessible que depuis la rue.
                float exit=p.x> -11.55f?-10.5f:-17;
                if(p.z< -30.5f)route.Add(V(exit,0,p.z));
                route.Add(V(exit,0,-21));
                if(id==1)route.Add(V(foot.x,0,-21));
            }

            streets??=new StreetRoutes();
            streets.Follow(route,id);
            if(id==1)
            {
                route.Add(bottom);route.Add(top);route.Add(Station.Approach);
                if(world.unlocked){route.Add(Station.Gate);route.Add(Station.Landing);}
            }
            else if(id==2)route.Add(marketDoor);
        }
    }
}
