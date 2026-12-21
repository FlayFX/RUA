using System.Collections.Generic;
using UnityEngine;

namespace Porto
{
    public sealed partial class Rua
    {
        // Les deux parvis reçoivent des voitures. Le bord le plus proche d'un
        // bâtiment n'est donc pas forcément une sortie praticable.
        const int MotorsId=5, TaxiId=18;
        VisitExit dealerExit, taxiExit, decorExit, decorTill, marketAisles;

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
                Vector3 front=store?(building==3?Street.DecorFront:marketDoor):door-Vector3.forward*1.72f;
                anchors.Add(door);
                void Node(float across,float depth)
                {
                    var q=front+V(across,0,-depth);
                    if(!Physics.CheckCapsule(q+Vector3.up*.426f,q+Vector3.up*1.399f,.306f,~4,QueryTriggerInteraction.Ignore))
                        anchors.Add(q);
                }
                if(!store){Node(0,.6f);Node(0,4.95f);}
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
                if(last<0||(p-previous).sqrMagnitude>.0064f)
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
            var lot=guideLots[building];
            return p.z<=lot.z && p.z>=lot.z-lot.d && Mathf.Abs(p.x-lot.x)<=lot.w*.5f;
        }

        bool VisitStart(Vector3 p,int id,int building)
        {
            if(!UnderHall(p,building))return false;
            if(id==building)return true;
            bool car=building==MotorsId;
            Vector3 stop=forecourts[building];
            var exit=car?(dealerExit??=new VisitExit(stop,MotorsId)):(taxiExit??=new VisitExit(stop,TaxiId));
            exit.Leave(route);
            // Garder l'axe central jusqu'à la chaussée pour éviter un raccourci
            // à travers les places de stationnement.
            route.Add(V(stop.x,0,car?-21:-18));
            return false;
        }
    }
}
