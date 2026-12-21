using System.Collections.Generic;
using UnityEngine;

namespace Porto
{
    public sealed partial class Rua
    {
        // Les deux parvis reçoivent des voitures. Le bord le plus proche d'un
        // bâtiment n'est donc pas forcément une sortie praticable.
        const int GarageId=4, MotorsId=5, ToolsId=CityPlan.Tools, RealtyId=7, EmploymentId=8, PostId=9, NurseryId=CityPlan.Nursery,
            BlasonId=CityPlan.Blason,BagagerieId=CityPlan.Bagagerie, BellevueId=CityPlan.Bellevue, SiloId=CityPlan.SiloId, VeloursId=CityPlan.Velours, PoliceId=16, ArchivesId=17, TaxiId=18, RotondeId=19, AlmaId=20, PortId=21, ForgesId=22;
        static readonly int[] PublicAddresses={GarageId,MotorsId,ToolsId,RealtyId,EmploymentId,PostId,NurseryId,PoliceId,ArchivesId,TaxiId,RotondeId,AlmaId,SiloId,PortId,BellevueId,VeloursId,BlasonId,BagagerieId,ForgesId};
        static bool VisitAddress(int id)=>System.Array.IndexOf(PublicAddresses,id)>=0;
        // Après les adresses, les deux sens du parvis de Véla. Ces graphes
        // sont eux aussi invalidés à chaque reconstruction du décor.
        readonly VisitExit[] venueExits=new VisitExit[RocksId+3];
        VisitExit decorExit, decorTill, marketAisles, studioExit;

        sealed class VisitExit
        {
            readonly List<Vector3> anchors=new();
            readonly int[] next;
            readonly float[] cost;
            readonly bool villaInterior;
            int last=-1;
            Vector3 previous;

            static bool Visible(Vector3 a,Vector3 b,float radius=.306f)
            {
                Vector3 d=b-a;
                if(d.sqrMagnitude<.00001f)return true;
                return !Physics.CapsuleCast(a+Vector3.up*.426f,a+Vector3.up*1.399f,
                    radius,d.normalized,d.magnitude,~4,QueryTriggerInteraction.Ignore);
            }

            // Les colliders des stands et des voitures sont statiques. Construire
            // les correspondances une fois à la première visite et les réutiliser.
            internal VisitExit(Vector3 door,int building,bool apron=false)
            {
                bool store=building==2||building==3;
                bool room=!store&&guideLots[building].PublicRoom;
                var orientation=Quaternion.Euler(0,guideLots[building].yaw,0);
                Vector3 front=store?(building==3?Street.DecorFront:marketDoor):guideLots[building].Front;
                anchors.Add(door);
                void Node(float across,float depth)
                {
                    var q=front+(room?orientation*V(across,0,depth):V(across,0,-depth));
                    if(!Physics.CheckCapsule(q+Vector3.up*.426f,q+Vector3.up*1.399f,.306f,~4,QueryTriggerInteraction.Ignore))
                        anchors.Add(q);
                }
                if(!store&&!apron){Node(0,.64f);Node(0,room?4.37f:4.95f);}
                foreach(int s in new[]{-1,1})
                {
                    if(apron)
                    {
                        // Les deux interstices suivent les épis à 85°. Côté
                        // garage, laisser davantage de place au rétroviseur du 4×4.
                        float mid=s>0?3.935f:-4.022f;
                        foreach(float z in new[]{1.24f,2.26f,4.42f,5.34f,6.65f,7.44f})
                            Node(mid-(z-4.35f)*Mathf.Tan(5*Mathf.Deg2Rad),-z);
                        // Longer le vitrage derrière les voitures et contourner
                        // le pied de chaque lampadaire par le trottoir.
                        Node(s*1.12f,-1.11f);Node(s*1.12f,-7.44f);
                        Node(s*7.13f,-1.14f);Node(s*7.13f,-4.41f);
                        Node(s*7.22f,-5.97f);Node(s*7.33f,-6.65f);
                        Node(s*7.39f,-7.33f);Node(s*6.23f,-7.46f);
                    }
                    else if(store)
                    {
                        // Au bout de chaque îlot, garder un passage vers l’allée centrale.
                        if(building==3)
                        {
                            foreach(float x in new[]{.85f,1.73f,3.83f})
                            {
                                Node(x*s,-2.03f);Node(x*s,-5.4f);
                            }
                            Node(2*s,-6.93f);
                        }
                        else
                        {
                            // La vitrine finit à 7,625 m et les îlots commencent à 8,71 m.
                            // Passer au milieu du couloir, comme le joueur à pied.
                            foreach(float x in new[]{1.12f,2.22f,3.39f})Node(x*s,-2.15f);
                            Node(3.39f*s,-3.29f);
                            Node(3.39f*s,-4.60f);
                            Node(2.22f*s,-4.60f);
                        }
                    }
                    else if(building==BlasonId||building==BagagerieId)
                    {
                        float edge=building==BlasonId?3.59f:4.60f;
                        Node(s*edge,2.14f);Node(s*edge,5.89f);
                    }
                    else if(building==BellevueId||building==VeloursId)
                    {
                        // Les assises sont en périphérie. Le point dans l’axe à
                        // 1,55 m donne une sortie franche depuis les bords du hall.
                        Node(s*5.9f,1.55f);Node(s*5.9f,7.1f);
                    }
                    else if(building==SiloId||building==PortId)
                    {
                        // Pour franchir les potelets de la file, revenir sur l'axe du seuil.
                        foreach(float x in new[]{1.38f,3.22f,4.93f,6.65f})
                        {
                            Node(s*x,.9f);Node(s*x,2.5f);Node(s*x,4.46f);
                            Node(s*x,6.77f);
                            if(building==SiloId)Node(s*x,9.1f);
                            else {Node(s*x,.6f);Node(s*x,6.44f);}
                        }
                    }
                    else if(building==ForgesId)
                    {
                        Node(3.32f*s,.74f);Node(3.32f*s,5.42f);
                    }
                    else if(building==ArchivesId)
                    {
                        foreach(float x in new[]{1.35f,5.68f})
                        {
                            Node(x*s,1.11f);Node(x*s,5.23f);
                        }
                    }
                    else if(building==PoliceId)
                    {
                        foreach(float x in new[]{1.5f,4.3f})
                        {
                            Node(x*s,1.5f);Node(x*s,4.44f);Node(x*s,6.6f);
                        }
                        if(s<0){Node(-6.15f,2);Node(-6.15f,6.6f);}
                    }
                    else if(building==NurseryId)
                    {
                        foreach(float x in new[]{1.5f,4.34f,6.32f})
                        {
                            Node(x*s,2.76f);Node(x*s,6.23f);Node(x*s,7.87f);
                        }
                        Node(1.5f*s,4.8f);
                        Node(6.32f*s,4.8f);
                    }
                    else if(building==GarageId)
                    {
                        foreach(float x in new[]{2.04f,5.14f,7.98f})
                        {
                            Node(x*s,1.39f);Node(x*s,2.77f);
                            Node(x*s,8.72f);
                            if(s<0)Node(x*s,10.16f);
                        }
                        Node(1.78f*s,5.49f);Node(7.98f*s,5.52f);
                    }
                    else if(building==ToolsId)
                    {
                        foreach(float x in new[]{1.7f,3.8f,5.98f})
                        {
                            Node(x*s,3.19f);Node(x*s,5.8f);
                        }
                    }
                    else if(guideLots[building].Agency||building==PostId)
                    {
                        foreach(float x in new[]{1.56f,3.02f,4.52f})
                        {
                            Node(x*s,.82f);Node(x*s,2.3f);
                            Node(x*s,3.55f);Node(x*s,4.48f);
                        }
                    }
                    else if(room)
                    {
                        foreach(float x in new[]{1.25f,2.45f,3.45f,4.61f})
                        {
                            Node(x*s,.68f);Node(x*s,2.34f);Node(x*s,4.54f);
                        }
                    }
                    else if(building==MotorsId)
                    {
                        foreach(float x in new[]{1.22f,2.49f,4.41f,6.344f})
                        {
                            Node(x*s,.601f);
                            Node(x*s,5.332f);
                            Node(x*s,6.895f);
                            Node(x*s,8.25f);
                        }
                        Node(6.34f*s,2.533f);Node(6.34f*s,4.5f);
                        Node(1.22f*s,2.4f);Node(1.22f*s,4.26f);
                    }
                    else
                    {
                        foreach(float x in new[]{1.31f,3.48f,5.07f,6.68f,8.41f})
                        {
                            Node(x*s,.385f);Node(x*s,6.02f);Node(x*s,9.21f);
                        }
                    }
                }
                // Le centre de la venelle est trop étroit pour le gabarit
                // de confort. Le premier point dégagé est juste après le coin.
                if(apron)Node(7.28f,-.76f);
                if(building==ToolsId)Node(0,3.19f);
                if(building==GarageId){Node(0,8.72f);Node(0,10.16f);}
                if(building==NurseryId)Node(0,2.76f);
                if(building==RealtyId)
                {
                    // La maquette laisse une venelle étroite le long du mur de droite.
                    Node(5.24f,.82f);Node(5.24f,3.22f);
                }
                (cost,next)=Connect();
            }

            // Le porche ne se rejoint que depuis le vestibule. Les deux maisons
            // partagent la traversée à 6,80 m, mais pas la disposition des meubles.
            internal VisitExit(int villa)
            {
                villaInterior=true;
                var origin=Rooftop.Origin(villa);
                anchors.Add(Rooftop.Vestibule(villa));
                void Row(float z,params float[] xs)
                {
                    foreach(float x in xs)
                    {
                        var p=origin+V(x,0,z);
                        if(!Physics.CheckCapsule(p+Vector3.up*.426f,p+Vector3.up*1.399f,.306f,~4,QueryTriggerInteraction.Ignore))
                            anchors.Add(p);
                    }
                }
                Row(6.8f,-5.1f,-3,-1.45f,0,1.45f,3,5.2f);
                if(villa==1)
                {
                    // Contourner la verrière à l’ouest, le canapé et l’îlot à l’est.
                    Row(1.5f,-4.8f,-3,-1.5f,1.6f,3,5.55f);
                    Row(4.05f,-5.1f,-3,-1.5f,0,1.6f,2.65f,4.65f,5.55f);
                    Row(5.95f,-5.1f,-3,1.6f,5.55f);
                    Row(9.4f,-5.1f,-3,-1.5f,0,1.25f,3,5.6f);
                }
                else
                {
                    // Les deux traversées encadrent la banquette et la salle à manger.
                    Row(1.96f,-6.13f,-4.6f,-2,1.45f,4,6.1f);
                    Row(4.19f,-6.13f,-5.2f,-4.8f,-2.8f,-2.15f,0,1.45f,6.1f);
                    Row(5.62f,-6.13f,-5.2f,-2,0,1.45f,4,6.1f);
                    Row(8.25f,-6.13f,-5,-2,0,1.6f,3,4.78f,6);
                    Row(9.4f,-6.13f,-5,-2,0,2.5f,5.1f);
                }
                (cost,next)=Connect();
            }

            // À l'étage, raccorder le receveur, le seuil, la cuisine et les deux
            // côtés de la table. Les meubles que le joueur pose bloquent aussi les liens.
            internal VisitExit(Vector3 landing)
            {
                anchors.Add(landing);
                void Add(Vector3 p)
                {
                    if(!Physics.CheckCapsule(p+Vector3.up*.426f,p+Vector3.up*1.399f,.306f,~4,QueryTriggerInteraction.Ignore))
                        anchors.Add(p);
                }
                Add(Station.Bath(-9.56f,-7.79f));
                Add(Station.Bath(-8.93f,-7.79f));
                Add(Station.Bath(-8.842f,-7.795f));
                Add(Station.Bath(-8.76f,-8.06f));
                Add(Station.Bath(-8.44f,-8.13f));
                Add(Station.Bath(-8.44f,-8.46f));
                Add(Station.Bath(-8.44f,-9.26f));
                foreach(float z in new[]{-8.21f,-9.02f,-11.71f,-12.84f,-13.75f})
                    foreach(float x in new[]{-11.16f,-9.27f,-8.36f,-7.37f,-6f,-4.71f,-3.36f,-1.03f})
                        Add(Station.At(x,Station.Height,z));
                Add(Station.At(-8.30f,Station.Height,-6.44f));
                Add(Station.At(-7.81f,Station.Height,-7.21f));
                Add(Station.At(-2.6f,Station.Height,-6.9f));
                Add(Station.At(-9.56f,Station.Height,-12.65f));
                (cost,next)=Connect();
            }

            (float[],int[]) Connect()
            {
                int n=anchors.Count;
                var cost=new float[n];var next=new int[n];
                System.Array.Fill(cost,float.PositiveInfinity);
                System.Array.Fill(next,-1);
                var seen=new bool[n];
                cost[0]=0;
                for(int k=0;k<n;k++)
                {
                    int chosen=-1;
                    for(int i=0;i<n;i++)
                        if(!seen[i]&&!float.IsInfinity(cost[i])&&(chosen<0||cost[i]<cost[chosen]))chosen=i;
                    if(chosen<0)break;
                    seen[chosen]=true;
                    for(int j=0;j<n;j++)
                    {
                        if(seen[j])continue;
                        float d=cost[chosen]+Vector3.Distance(anchors[chosen],anchors[j]);
                        if(d>=cost[j]||!Visible(anchors[chosen],anchors[j]))continue;
                        cost[j]=d;next[j]=chosen;
                    }
                }
                return (cost,next);
            }

            internal void Leave(List<Vector3> points,CharacterController apronMotor=null)
            {
                var p=points[points.Count-1];
                // Sur un meuble, projeter au sol placerait la sonde dans le plateau.
                if(!villaInterior||p.y<anchors[0].y+.25f)p.y=anchors[0].y;
                bool moved=apronMotor ? p!=previous : (p-previous).sqrMagnitude>.000625f;
                if(last<0||moved)
                {
                    last=-1;previous=p;
                    // Au contact d’un étal ou d’une portière, la sonde peut déjà
                    // chevaucher l’obstacle. Un balayage partant de là ignore
                    // alors sa surface. Repartir du point libre vers le joueur,
                    // avec le rayon du contrôleur, uniquement pour ce raccord.
                    bool Touching(float r)=>Physics.CheckCapsule(p+Vector3.up*.426f,p+Vector3.up*1.399f,
                        r,~4,QueryTriggerInteraction.Ignore);
                    bool tight=apronMotor && Touching(.306f);
                    float radius=tight ? apronMotor.radius : .306f;
                    // En appui prolongé, le contrôleur tolère sa marge de peau.
                    if(tight && Touching(radius))radius-=apronMotor.skinWidth;
                    float best=float.PositiveInfinity;
                    for(int j=0;j<anchors.Count;j++)
                    {
                        float score=cost[j]+Vector3.Distance(p,anchors[j]);
                        if(score>=best)continue;
                        bool clear=tight ? Visible(anchors[j],p,radius) : Visible(p,anchors[j]);
                        if(!clear)continue;
                        best=score;last=j;
                        if(j==0)break;
                    }
                }
                for(int n=last;n>=0;n=next[n])points.Add(anchors[n]);
            }
        }

        static bool UnderHall(Vector3 p,int building)
        {
            return guideLots[building].Contains(p);
        }

        bool VisitStart(Vector3 p,int id,int building)
        {
            if(building==MotorsId)
            {
                var hall=guideLots[building];
                float depth=p.z-hall.z;
                // Les places ne font pas partie de la salle. Le guidage reste
                // actif jusqu'au seuil si Véla est la destination.
                var garage=guideLots[GarageId];
                bool alley=id==MotorsId && depth<=0 && p.z>garage.z-garage.d &&
                    p.x>hall.x+hall.w*.5f && p.x<garage.x-garage.w*.5f;
                if(alley || (depth>0 && depth<7.55f && Mathf.Abs(p.x-hall.x)<hall.w*.5f+.55f))
                {
                    bool entering=id==MotorsId;
                    int slot=RocksId+(entering?1:2);
                    Vector3 goal=entering?forecourts[building]:V(hall.x,0,hall.z+7.65f);
                    (venueExits[slot]??=new VisitExit(goal,building,true)).Leave(route,motor);
                    if(entering)return true;
                    route.Add(V(hall.x,0,-21));
                    return false;
                }
            }
            if(!UnderHall(p,building))return false;
            if(id==building)return true;
            bool car=building==MotorsId;
            Vector3 stop=forecourts[building];
            (venueExits[building]??=new VisitExit(stop,building)).Leave(route);
            if(guideLots[building].PublicRoom)return false;
            // Garder l'axe central jusqu'à la chaussée pour éviter un raccourci
            // à travers les places de stationnement.
            route.Add(V(stop.x,0,car?-21:-18));
            return false;
        }
    }
}
