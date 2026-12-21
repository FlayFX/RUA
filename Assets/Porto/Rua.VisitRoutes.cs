using System.Collections.Generic;
using UnityEngine;

namespace Porto
{
    public sealed partial class Rua
    {
        // Les deux parvis reçoivent des voitures. Le bord le plus proche d'un
        // bâtiment n'est donc pas forcément une sortie praticable.
        const int GarageId=4, MotorsId=5, ToolsId=CityPlan.Tools, RealtyId=7, EmploymentId=8, PostId=9, NurseryId=CityPlan.Nursery,
            BlasonId=CityPlan.Blason,BagagerieId=CityPlan.Bagagerie, BellevueId=CityPlan.Bellevue, SiloId=CityPlan.SiloId, VeloursId=CityPlan.Velours, PoliceId=16, ArchivesId=17, TaxiId=18, RotondeId=19, AlmaId=20, PortId=21;
        static readonly int[] PublicAddresses={GarageId,MotorsId,ToolsId,RealtyId,EmploymentId,PostId,NurseryId,PoliceId,ArchivesId,TaxiId,RotondeId,AlmaId,SiloId,PortId,BellevueId,VeloursId,BlasonId,BagagerieId};
        static bool VisitAddress(int id)=>System.Array.IndexOf(PublicAddresses,id)>=0;
        readonly VisitExit[] venueExits=new VisitExit[guideNames.Length];
        VisitExit decorExit, decorTill, marketAisles;

        sealed class VisitExit
        {
            readonly List<Vector3> anchors=new();
            readonly int[] next;
            readonly float[] cost;
            int last=-1;
            Vector3 previous;

            static bool Visible(Vector3 a,Vector3 b)
            {
                Vector3 d=b-a;
                if(d.sqrMagnitude<.00001f)return true;
                return !Physics.CapsuleCast(a+Vector3.up*.426f,a+Vector3.up*1.399f,
                    .306f,d.normalized,d.magnitude,~4,QueryTriggerInteraction.Ignore);
            }

            // Les colliders des stands et des voitures sont statiques. Construire
            // les correspondances une fois à la première visite et les réutiliser.
            internal VisitExit(Vector3 door,int building)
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
                if(!store){Node(0,.64f);Node(0,room?4.37f:4.95f);}
                foreach(int s in new[]{-1,1})
                {
                    if(store)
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
                            foreach(float x in new[]{1.12f,2.29f,3.35f})
                            {
                                Node(x*s,-1.63f);Node(x*s,-4.68f);
                            }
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
                if(building==ToolsId)Node(0,3.19f);
                if(building==GarageId){Node(0,8.72f);Node(0,10.16f);}
                if(building==NurseryId)Node(0,2.76f);
                if(building==RealtyId)
                {
                    // La maquette laisse une venelle étroite le long du mur de droite.
                    Node(5.24f,.82f);Node(5.24f,3.22f);
                }
                int n=anchors.Count;
                cost=new float[n];next=new int[n];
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
            }

            internal void Leave(List<Vector3> points)
            {
                var p=points[points.Count-1];
                p.y=0;
                if(last<0||(p-previous).sqrMagnitude>.000625f)
                {
                    last=-1;previous=p;
                    float best=float.PositiveInfinity;
                    for(int j=0;j<anchors.Count;j++)
                    {
                        float score=cost[j]+Vector3.Distance(p,anchors[j]);
                        if(score>=best||!Visible(p,anchors[j]))continue;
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
