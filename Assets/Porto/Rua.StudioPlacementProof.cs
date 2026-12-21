using System.Collections;
using UnityEngine;

namespace Porto
{
    public sealed partial class Rua
    {
        // Après l'achat, avant le premier aménagement. Aucun meuble dynamique au sol.
        IEnumerator StudioPlacementProof()
        {
            Vector3 At(float x,float z)=>Station.At(x,Station.Height,z);
            bool Allowed(int k,Vector3 p,float yaw=0)=>world.Fits(k,p,yaw,0)&&world.KeepsAccess(k,p,yaw,0);
            var box=world.At(identity,1);
            Confirm(box?.kind==1 && world.items.TrueForAll(i=>i.slot>=0),"Studio · sol initial libre");
            Confirm(!world.Fits(1,Station.Parcel,0,0)&&!world.Fits(1,Station.Landing,90,0)&&
                !world.Fits(1,Station.Stand,45,0)&&!world.Fits(0,Station.Seat,0,0)&&
                !world.Fits(1,At(-6,-10),0,0)&&!world.Fits(1,At(Station.BedX,Station.BedZ),0,0)&&
                !world.Fits(1,At(-6,Station.North-.39f),0,0)&&!world.Fits(1,Station.Bath(-9.52f,-7.48f),0,0)&&
                !world.Fits(4,At(-5.28f,Station.South+.42f),0,0),"Studio · mobilier fixe et accès protégés");

            var choke=At(Station.West+1.56f,Station.North-2.57f);
            var rack=world.At(identity,0);
            Confirm(world.Fits(0,choke,0,0)&&!world.KeepsAccess(0,choke,0,0)&&
                world.Place(me,rack,choke,0,0)!=null&&rack.slot==0,"Studio · barrage devant la salle d’eau refusé sans perte");
            Confirm(Allowed(1,At(-8.49f,Station.North-.41f),45)&&
                Allowed(1,At(Station.West+.44f,-9.32f))&&Allowed(2,At(-6.20f,Station.South+.48f),15),
                "Studio · alcôve, mur ouest et pied du vestiaire");
            var isolated=new World{loft=true,version=2};
            var actor=isolated.Join("hote");
            var guest=isolated.Join("invite");
            var guests=new System.Collections.Generic.List<Presence>{new Presence{id=guest.id}};
            var wardrobe=new Furnishing{id=2,kind=4,holder=actor.id,slot=0};
            isolated.items.Add(new Furnishing{id=1,kind=4,holder=actor.id,slot=Furnishing.Placed,pos=At(-1.35f,-12.65f)});
            isolated.items.Add(wardrobe);
            guest.pos=At(-1.25f,-13.60f);
            var closing=At(-2.58f,-13.26f);
            Confirm(isolated.Fits(4,closing,90,0)&&isolated.KeepsAccess(4,closing,90,0)&&
                isolated.Place(actor,wardrobe,closing,90,0,guests)!=null&&wardrobe.slot==0,
                "Studio · dernier passage d'un invité conservé");
            guest.pos-=Vector3.up*Station.Height;
            Confirm(isolated.Place(actor,wardrobe,closing,90,0,guests)==null,
                "Studio · personne à l'étage, pose autorisée");
            // Contrôle croisé sur les colliders réellement construits, y compris à 45°.
            Physics.SyncTransforms();
            int ok=0,prior=0,conflicts=0;
            for(int k=0;k<World.Size.Length;k++)
            for(int yaw=0;yaw<180;yaw+=45)
            for(float x=Station.West+.125f;x<Station.East;x+=.25f)
            for(float z=Station.South+.125f;z<Station.North;z+=.25f)
            {
                var point=At(x,z);
                var half=World.Size[k]*.5f;
                float c=Mathf.Abs(Mathf.Cos(yaw*Mathf.Deg2Rad)),s=Mathf.Abs(Mathf.Sin(yaw*Mathf.Deg2Rad));
                float dx=c*half.x+s*half.z,dz=s*half.x+c*half.z;
                bool old=x-dx>=-4.75f && x+dx<=Station.East-.18f &&
                    z-dz>=Station.South+.18f && z+dz<=Station.North-.94f;
                bool fits=world.Fits(k,point,yaw,0);
                if(old){prior++;if(!fits)Confirm(false,"Studio · ancienne pose refusée "+k+" "+x+" "+z);}
                if(!fits)continue;
                ok++;
                var rotation=Quaternion.Euler(0,yaw,0);
                if(Physics.CheckBox(point+Vector3.up*half.y,half-Vector3.one*.006f,rotation,~4,QueryTriggerInteraction.Ignore))
                {
                    if(++conflicts<=5)
                        foreach(var hit in Physics.OverlapBox(point+Vector3.up*half.y,half-Vector3.one*.006f,rotation,~4,QueryTriggerInteraction.Ignore))
                            Debug.Log("RUA_PLACEMENT_HIT "+k+" "+yaw+" "+point+" "+hit.gameObject.name+" "+hit.bounds);
                }
            }
            Debug.Log("RUA_PLACEMENT_GRID avant="+prior+" après="+ok+" collisions="+conflicts);
            Confirm(prior>5000&&ok>prior*2&&conflicts==0,"Studio · toutes les anciennes poses et aucune collision fixe");
            // Poser réellement la caisse depuis la caméra en visant au-delà des deux bords.
            bool previous=snap;
            for(int n=0;n<3;n++)
            {
                snap=n!=1;
                bool left=n==0,top=n==2;
                var aim=At(left?Station.West:Station.East,top?Station.North:Station.South);
                var feet=aim+V(left?1.18f:-1.85f,.025f,top?-1.68f:1.98f);
                Warp(feet,0);wish=Vector3.zero;
                yield return AimPlacement(1,aim);
                var pose=ghost.transform.position;
                Confirm(legal&&Mathf.Abs(pose.x-(left?world.West+.227f:world.East-.227f))<.02f &&
                    Mathf.Abs(pose.z-(top?world.North-.202f:world.South+.202f))<.02f,"Studio · angle visé "+n+" "+pose);
                notice=0;
                if(n==0)yield return Shot("studio-pose-ouest");
                ConfirmPlacement();
                Confirm(!ghost && box.slot==Furnishing.Placed&&world.Valid(),"Studio · pose effective "+n);
                var saved=storage.Load(slot);
                Confirm(saved!=null && saved.items.Exists(i=>i.id==box.id && i.slot==Furnishing.Placed&&
                    Vector3.Distance(i.pos,pose)<.003f),"Studio · reprise de la caisse en angle "+n);
                if(n==2)yield return Shot("studio-pose-nord");
                Confirm(Act("take",box.id)&&box.slot==1,"Studio · récupération après pose "+n);
                yield return null;
            }
            snap=previous;
            Warp(Station.Stand,90);wish=Vector3.zero;
            Debug.Log("RUA_ANGLES_OK");
        }
    }
}
