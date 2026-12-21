using System.Collections.Generic;
using UnityEngine;

namespace Porto
{
    public sealed partial class Rua
    {
        static readonly Vector3 decorStop=Street.DecorFront+Vector3.back;
        static readonly Vector3 decorAisle=Street.DecorFront+Vector3.forward*1.83f;
        static readonly Vector3 decorCounter=Street.DecorFront+Vector3.forward*4.48f;
        bool GuideToTill=>Rooms.IsLoft&&world!=null&&world.ShopOpen;
        static readonly Vector3 marketExit=V(6,0,4);
        // Les repères d'exploration se terminent dans la rue, sans proposer
        // d'ouvrir une boutique encore en décor. Les trois premiers restent jouables.
        static readonly string[] guidePages={"Essentiels","Ateliers","Services","Fournisseurs","Vie nocturne","En ville","Cafés","Les Forges"};
        static readonly string[] guideNames={"","Studio 12","F-Market","Décorative",
            "Garage","Concessionnaire","Outillage","Agence immobilière","Centre d’emploi","Poste",
            "Serres du Canal","Armurerie","Le Casse","Casino Bellevue","Le Silo","Velours",
            "Commissariat","Les Archives","Halle des taxis","La Rotonde","Chez Alma","Bar du Port","Maison de quartier"};
        static readonly string[] placeLetters={"A","B","C"};
        // Les deux adresses d’essai suivent le repère libre, absent de la liste.
        static int PinId=>guideNames.Length;
        static int RoofId=>PinId+1;
        static int RocksId=>PinId+2;
        static int AddressCount(bool withRoof)=>withRoof?GuideRow(RocksId):PinId-1;
        int GuideCount=>AddressCount(world.DrumTrial);
        static int GuideId(int row)=>row>=PinId?row+1:row;
        static int GuideRow(int id)=>id>PinId?id-1:id;
        static readonly bool[] sideDoors=new bool[RocksId+1];
        static readonly CityPlan.Lot[] guideLots=new CityPlan.Lot[RocksId+1];
        static readonly Vector3[] forecourts=LocateFronts();
        static Vector3[] LocateFronts()
        {
            var result=new Vector3[RocksId+1];
            guideLots[1]=new CityPlan.Lot(guideNames[1],CityPlan.Kind.Hall,Station.Offset.x-6,
                Station.Offset.z+Station.StreetZ,Station.HallWidth,10.8f,2,180);
            for(int i=2;i<guideNames.Length;i++)
            {
                var lot=System.Array.Find(CityPlan.Lots,l=>l.name==guideNames[i]);
                if(lot.name==null)throw new System.InvalidOperationException("Adresse absente : "+guideNames[i]);
                // Axes exacts pour les jonctions qui partagent une même coordonnée.
                guideLots[i]=lot;
                sideDoors[i]=lot.yaw%180!=0;
                Vector3 approach=((lot.yaw%360+360)%360) switch{
                    0=>Vector3.back,180=>Vector3.forward,270=>Vector3.right,90=>Vector3.left,
                    _=>throw new System.InvalidOperationException(lot.name)};
                result[i]=lot.Front+approach*1.72f;
            }
            guideLots[RoofId]=System.Array.Find(CityPlan.Lots,l=>l.name=="La Passerelle");
            result[RoofId]=Rooftop.StreetDoor;
            guideLots[RocksId]=System.Array.Find(CityPlan.Lots,l=>l.name=="Les Roches");
            result[RocksId]=Rooftop.RocksDoor;
            return result;
        }

        Vector3 MapGoal(int id)=>id==PinId?streets.Pin:
            id switch{1=>HomeTarget,2=>marketDoor,3=>GuideToTill?decorCounter:decorStop,_=>forecourts[id]};

        // Les trajets vers les adresses sont précalculés à la construction du réseau.
        sealed partial class StreetRoutes
        {
            sealed class Junction
            {
                internal Vector3 at;
                internal readonly List<Junction> links=new(4);
                internal readonly Junction[] next=new Junction[RocksId+1];
                internal readonly float[] cost=new float[RocksId+1];
                internal Junction()=>System.Array.Fill(cost,float.PositiveInfinity);
            }
            readonly List<Junction> nodes=new();
            readonly List<(Junction a,Junction b)> spans=new();
            readonly List<Rect> walls=new();

            Junction Point(Vector3 p)
            {
                foreach(var n in nodes)if(n.at==p)return n;
                var j=new Junction{at=p};nodes.Add(j);return j;
            }

            internal readonly bool withRoof;
            internal StreetRoutes(bool withRoof=false)
            {
                this.withRoof=withRoof;
                foreach(var lot in CityPlan.Lots)
                {
                    var p=lot.Center;
                    // Même tolérance au bord d’une façade que CityPlan.Free.
                    walls.Add(new Rect(p.x-lot.Width/2+.08f,p.z-lot.Depth/2+.08f,lot.Width-.16f,lot.Depth-.16f));
                }
                walls.Add(new Rect(-22.9f,-29.5f,1.8f,7.5f));
                walls.Add(CityPlan.Hangar);
                walls.Add(CityPlan.Annex);
                walls.Add(new Rect(-13.7f,6.1f,4.7f,4.7f)); // fontaine
                walls.Add(new Rect(-21,11.3f,4.7f,4.7f));   // kiosque
                if(withRoof)for(int id=RoofId;id<=RocksId;id++)
                {
                    // Les deux clôtures sont au même niveau sur le boulevard nord.
                    // Garder l’axe de chaque porche jusqu’à 50 cm devant les piliers.
                    var lot=guideLots[id];
                    float edge=lot.w*.5f;
                    const float pavement=49.6f;
                    walls.Add(new Rect(lot.x-edge,pavement,edge-1,lot.z-pavement));
                    walls.Add(new Rect(lot.x+1,pavement,edge-1,lot.z-pavement));
                }

                // Carrosserie plus la largeur d’un demi-piéton.
                foreach(var car in CityPlan.Parked)
                    walls.Add(new Rect(car.x-2.5f,car.y-1.2f,5,2.4f));
                // Les raccords venant du reste de la ville ne doivent pas
                // couper en diagonale les deux rangées de la concession.
                var motors=guideLots[MotorsId];
                foreach(var car in CityPlan.ShowCars)
                {
                    var outline=new Rect(0,0,car.width+1.14f,car.length+.84f);
                    outline.center=new Vector2(motors.x-car.x,motors.z-car.z);
                    walls.Add(outline);
                }
                // Éviter les quatre bornes dans les raccords obliques au jardin.
                foreach(float x in new[]{-24f,1f})foreach(float z in new[]{-2.43f,2.43f})
                    walls.Add(new Rect(x-.39f,z-.39f,.78f,.78f));

                // Prolongements piétons aux extrémités des rues, allées du jardin et passage.
                var t=Station.Trail;
                var ew=new List<Vector4>(CityPlan.EastWest){
                    CityPlan.StationLane,new(-21,-30,-29.95f,0),
                    new(t[0].z,-29.95f,-6,0),new(4,-29.95f,14,0),
                    new(21.6f,-29.95f,14,0),new(-CityPlan.Towpath,-90,90,0),new(CityPlan.Towpath,-90,90,0)};
                var ns=new List<Vector4>(CityPlan.NorthSouth){
                    new(t[1].x,-18,t[1].z,0),new(t[0].x,t[0].z,21.6f,0),
                    new(Station.Foot.x,Station.Foot.z,-18,0),new(decorStop.x,21.6f,decorStop.z,0),
                    new(6,0,4,0),new(-24.62f,0,4,0)};
                ns.AddRange(CityPlan.QuayPaths);
                // Relier chaque trottoir à l'axe existant le plus proche qui ne
                // traverse pas de bâtiment. Ne pas utiliser une autre entrée comme axe.
                int horizontal=ew.Count,vertical=ns.Count;
                int countAddresses=AddressCount(withRoof);
                for(int row=4;row<=countAddresses;row++)
                {
                    int id=GuideId(row);
                    Vector3 stop=forecourts[id];
                    bool across=sideDoors[id];
                    var lanes=across?ns:ew;
                    int count=across?vertical:horizontal;
                    float along=across?stop.z:stop.x;
                    float at=across?stop.x:stop.z;
                    float closest=float.PositiveInfinity,road=0;
                    for(int j=0;j<count;j++)
                    {
                        var lane=lanes[j];
                        if(along<lane.y || along>lane.z || Mathf.Abs(at-lane.x)>=closest)continue;
                        Vector3 end=across?V(lane.x,0,along):V(along,0,lane.x);
                        if(!Clear(stop,end))continue;
                        road=lane.x;closest=Mathf.Abs(at-road);
                    }
                    if(float.IsInfinity(closest))throw new System.InvalidOperationException(guideLots[id].name);
                    Point(stop);
                    (across?ew:ns).Add(new Vector4(along,Mathf.Min(road,at),Mathf.Max(road,at),0));
                }
                // Raccorder la venelle après les accès sur rue pour conserver leurs axes.
                // Raccourci piéton entre La Rotonde et le Centre d'emploi.
                ew.Add(new Vector4(CityPlan.PassageZ,-47.5f,-29.95f,0));
                var contact=forecourts[ForgesId];
                ns.Add(new Vector4(CityPlan.ForgesLane,contact.z,45,0));
                ew.Add(new Vector4(contact.z,CityPlan.ForgesLane,contact.x,0));
                foreach(var h in ew)foreach(var v in ns)
                    if(h.x>=v.y&&h.x<=v.z&&v.x>=h.y&&v.x<=h.z)Point(V(v.x,0,h.x));
                Point(marketExit);
                foreach(var h in ew)Connect(h,false);
                foreach(var v in ns)Connect(v,true);
                Prepare(1,V(Station.Foot.x,0,Station.Foot.z));
                Prepare(2,marketExit);
                Prepare(3,decorStop);
                for(int row=4;row<=countAddresses;row++)
                {
                    int id=GuideId(row);
                    Prepare(id,forecourts[id]);
                }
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
                var start=Point(goal);
                start.cost[id]=0;
                Flood(id,start,null);
            }

            static void Flood(int id,Junction first,Junction second)
            {
                var open=new Queue<Junction>();
                open.Enqueue(first);
                if(second!=null)open.Enqueue(second);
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

            Junction pinA,pinB;
            internal Vector3 Pin {get;private set;}

            static Vector3 Nearest(Vector3 p,Junction a,Junction b)=>
                V(Mathf.Clamp(p.x,a.at.x,b.at.x),0,Mathf.Clamp(p.z,a.at.z,b.at.z));

            // Recalcul seulement au clic, jamais pendant le déplacement. Le point
            // rejoint une voie accessible, sans créer de nœud permanent sur le plan.
            internal bool SetPin(Vector3 pick)
            {
                float best=float.PositiveInfinity;
                Junction first=null,second=null;
                foreach(var (a,b) in spans)
                {
                    if(float.IsInfinity(a.cost[1]))continue;
                    var q=Nearest(pick,a,b);
                    float d=(q-pick).sqrMagnitude;
                    if(d>=best || Physics.CheckCapsule(q+V(0,.41f,0),q+V(0,1.41f,0),.31f,~4,
                        QueryTriggerInteraction.Ignore))continue;
                    first=a;second=b;Pin=q;best=d;
                }
                if(first==null)return false;
                pinA=first;pinB=second;
                foreach(var node in nodes)
                {
                    node.cost[PinId]=float.PositiveInfinity;
                    node.next[PinId]=null;
                }
                pinA.cost[PinId]=Vector3.Distance(pinA.at,Pin);
                pinB.cost[PinId]=Vector3.Distance(pinB.at,Pin);
                Flood(PinId,pinA,pinB);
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
                    var q=Nearest(p,a,b);
                    if(id==PinId && a==pinA && b==pinB)
                    {
                        // Si le joueur est sur le même tronçon, ne pas l’envoyer
                        // faire demi-tour à l’intersection.
                        float direct=Vector3.Distance(p,q)*2+Vector3.Distance(q,Pin);
                        if(direct<best && Clear(p,q)){join=q;best=direct;next=null;}
                        continue;
                    }
                    float toA=a.cost[id]+Vector3.Distance(q,a.at),toB=b.cost[id]+Vector3.Distance(q,b.at);
                    // Favoriser le réseau, mais ne pas imposer un détour par une impasse voisine.
                    float score=Vector3.Distance(p,q)*2+Mathf.Min(toA,toB);
                    if(score>=best||!Clear(p,q))continue;
                    join=q;best=score;next=toA<=toB?a:b;
                }
                if(p!=join)points.Add(join);
                for(var n=next;n!=null;n=n.next[id])
                    if(points[points.Count-1]!=n.at)points.Add(n.at);
                if(id==PinId && !float.IsInfinity(best) && points[points.Count-1]!=Pin)points.Add(Pin);
            }
        }

        StreetRoutes streets;
        StreetRoutes StreetNetwork=>streets!=null&&streets.withRoof==world.DrumTrial?
            streets:(streets=new StreetRoutes(world.DrumTrial));
        readonly List<Vector3> route=new(48);
        int serviceTransition,streetTransition;
        void BuildRoute(Vector3 p,int id)
        {
            route.Clear();
            route.Add(p);
            serviceTransition=streetTransition=0;
            int villa=world.InVilla(p);
            if(world.OnRoof(p))
            {
                if(id==RoofId)return;
                // Retour par l'allée entre les bacs, puis la volée et le palier.
                var origin=Rooms.RoofOrigin;
                var roofTop=origin+V(-3,0,0);
                var roofBottom=origin+V(-7.68f,-3.06f,0);
                if(p.x>roofTop.x)
                {
                    route.Add(V(p.x,origin.y,origin.z));
                    route.Add(roofTop);
                }
                if(p.x>roofBottom.x)route.Add(roofBottom);
                route.Add(Rooftop.Exit);
                // Le rez-de-chaussée ne sera actif qu’après le changement d’étage.
                // Suivre son passage libre depuis la porte de service côté nord.
                villa=1;
                serviceTransition=route.Count;
                route.Add(Rooftop.Service);
                var hall=Rooftop.Origin(villa)+V(0,0,6.8f);
                route.Add(V(Rooftop.Service.x,hall.y,hall.z));
                route.Add(hall);
                route.Add(Rooftop.Vestibule(villa));
            }
            if(villa!=0)
            {
                int address=villa==1?RoofId:RocksId;
                if(id==address)return;
                if(serviceTransition==0)
                {
                    (venueExits[address]??=new VisitExit(villa)).Leave(route,motor);
                    if(route.Count==1)return;
                }
                streetTransition=route.Count;
                p=forecourts[address];
                route.Add(p);
            }
            bool home=Home(p);
            if(id==1&&home||id==2&&Shop(p)||id==3&&AtCounter(p,1))return;
            if(id==2&&Mathf.Abs(p.x-6)<.8f&&p.z>=4&&p.z<=6){route.Add(marketDoor);return;}
            if(Access.InDecor(p))
            {
                if(id==3 && GuideToTill)
                {
                    (decorTill??=new VisitExit(decorCounter,3)).Leave(route);
                    return;
                }
                if(p.z>decorAisle.z||Mathf.Abs(p.x-decorAisle.x)>1)(decorExit??=new VisitExit(decorAisle,3)).Leave(route);
                route.Add(decorStop);
                if(id==3)return;
                p=decorStop;
            }
            if(Shop(p))
            {
                if(world.loft && (p.z>7.28f||Mathf.Abs(p.x-6)>1))(marketAisles??=new VisitExit(V(6,0,7.28f),2)).Leave(route,motor);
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

            foreach(int venue in PublicAddresses)
                if(VisitStart(p,id,venue))return;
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
                if(home)
                {
                    (studioExit??=new VisitExit(Station.Landing)).Leave(route,motor);
                    // Pas de ligne à travers une cloison si l’ameublement condamne la sortie.
                    if(route.Count==1)return;
                    route.Add(Station.Gate);
                }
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

            StreetNetwork.Follow(route,id);
            if(id==1)
            {
                route.Add(bottom);route.Add(top);route.Add(Station.Approach);
                if(world.unlocked){route.Add(Station.Gate);route.Add(Station.Landing);}
            }
            else if(id==2)route.Add(marketDoor);
            else if(id==3 && GuideToTill)route.Add(decorCounter);
        }
    }
}
