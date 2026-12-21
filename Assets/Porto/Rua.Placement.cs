using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Porto
{
    public sealed partial class Rua
    {
        GameObject boundsGuide, gridGuide;
        Material guideInk;
        string placeTip="";

        // Thin strips float only 8 mm above the floor. They cannot intercept a ray or a character.
        void ShowGuide(bool visible)
        {
            if(visible && !boundsGuide)
            {
                guideInk=Tint(new Color(.43f,.91f,.63f,.115f));
                boundsGuide=GuideMesh(false);
                gridGuide=GuideMesh(true);
            }
            if(boundsGuide)boundsGuide.SetActive(visible);
            if(gridGuide)gridGuide.SetActive(visible&&snap);
        }
        GameObject GuideMesh(bool grid)
        {
            var go=new GameObject(grid?"Pas de 25 cm":"Zone de pose");
            go.transform.SetParent(map,false);
            var points=new List<Vector3>();var indices=new List<int>();
            void Strip(float x0,float x1,float z0,float z1)
            {
                int k=points.Count;
                float y=world.FloorY+(grid?.008f:.011f);
                points.Add(V(x0,y,z0));points.Add(V(x0,y,z1));
                points.Add(V(x1,y,z1));points.Add(V(x1,y,z0));
                indices.AddRange(new[]{k,k+1,k+2,k,k+2,k+3});
            }
            float left=world.West,right=world.East,lower=world.South,upper=world.North;
            if(grid)
            {
                for(float x=world.loft?Mathf.Ceil(left*4)*.25f:left+.25f;x<right;x+=.25f)Strip(x-.004f,x+.004f,lower,upper);
                for(float z=Mathf.Ceil(lower*4)*.25f;z<upper;z+=.25f)Strip(left,right,z-.004f,z+.004f);
            }
            else
            {
                Strip(left,left+.042f,lower,upper);Strip(right-.042f,right,lower,upper);
                Strip(left,right,lower,lower+.042f);Strip(left,right,upper-.042f,upper);
                if(world.loft)
                {
                    // Fin contour des accès protégés, notamment le colis encore invisible.
                    foreach(var zone in StudioFloor.service)
                    {
                        float x=zone.x+Station.Offset.x,z=zone.z+Station.Offset.z;
                        float x0=Mathf.Max(left,x-zone.rx),x1=Mathf.Min(right,x+zone.rx);
                        float z0=Mathf.Max(lower,z-zone.rz),z1=Mathf.Min(upper,z+zone.rz);
                        Strip(x0,x0+.017f,z0,z1);Strip(x1-.017f,x1,z0,z1);
                        Strip(x0,x1,z0,z0+.017f);Strip(x0,x1,z1-.017f,z1);
                    }
                }
            }
            var mesh=new Mesh{name=go.name};
            mesh.SetVertices(points);mesh.SetTriangles(indices,0);mesh.RecalculateNormals();
            go.AddComponent<MeshFilter>().sharedMesh=mesh;
            var renderer=go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial=guideInk;renderer.shadowCastingMode=ShadowCastingMode.Off;
            return go;
        }
        void ReleaseGuide()
        {
            if(boundsGuide)Destroy(boundsGuide.GetComponent<MeshFilter>().sharedMesh);
            if(gridGuide)Destroy(gridGuide.GetComponent<MeshFilter>().sharedMesh);
            if(guideInk)Destroy(guideInk);
        }

        // Même ligne de vue pour le fantôme et l’hôte, y compris à la troisième personne.
        bool CanSeePlacement(Vector3 feet,bool duck,Vector3 point,int kind,int support,int ignoreRack=0)
        {
            var from=feet+Vector3.up*(duck?1.12f:1.64f);
            var center=point+Vector3.up*(World.Size[kind].y*.5f);
            if(ignoreRack!=0)
            {
                Vector3 path=center-from;
                int count=Physics.RaycastNonAlloc(from,path,rackRay,path.magnitude,~4,QueryTriggerInteraction.Ignore);
                if(count==rackRay.Length)return false;
                for(int n=0;n<count;n++)
                {
                    if(!PartOfRack(ignoreRack,rackRay[n].collider.gameObject))return false;
                }
                return true;
            }
            if(!Physics.Linecast(from,center,out var hit,~4,QueryTriggerInteraction.Ignore))return true;
            return support!=0 && decor.TryGetValue(support,out var rack) && hit.collider.gameObject==rack;
        }

        void ConfirmPlacement()
        {
            if(!ghost || Waiting("place") || Waiting("relocate"))return;
            if(!legal){Notice(placeTip,true);return;}
            if(Act(movingRack?"relocate":"place",placing,shelf,movingRack?rackRevision:0,point:ghost.transform.position,angle:turnForPlacement)&&!party.Visiting)CancelPlace();
        }
        float turnForPlacement;
    }
}
