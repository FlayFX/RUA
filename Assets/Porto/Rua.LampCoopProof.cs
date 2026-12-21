using System.Collections;
using System.IO;
using UnityEngine;

namespace Porto
{
    public sealed partial class Rua
    {
        // Après transfert, le patron P1 joue comme invité de P2 sur la copie.
        // Les témoins du dossier de test ne transportent ni état ni objets.
        IEnumerator LampCoopProof(bool buyer,string dir)
        {
            const string patron="local-1";
            const int lamp=3,tube=6;
            var seen=Path.Combine(dir,"sac-vu");
            var lit=Path.Combine(dir,"lumiere-vue");
            var eye=Station.At(-2.51f,4.23f,-10.46f);
            var near=Station.At(-1.35f,Station.Height,-8.4f);
            var north=Station.At(-3.45f,Station.Height,-7.4f);
            bool Balances()=>Running&&world.Person(patron)?.cash==75-World.Cost[lamp]-World.Cost[tube]&&
                world.Person("local-2")?.cash==5&&world.table==15&&world.At("local-2",0)?.kind==1&&world.items.Count==3;

            IEnumerator Purchase(int store,int kind,int pocket,Vector3 counter)
            {
                Warp(counter,0);pitch=2;
                FindFocus();
                Confirm(focus==(store==0?"shop":"deco"),"Duo · interaction au comptoir de "+World.Names[kind]);
                Use();
                yield return WaitUntilProof(()=>page==Page.Shop&&shopIndex==store,"Duo · catalogue de "+World.Names[kind]);
                ChangeBasketItem(kind,1);
                PayBasket();
                yield return WaitUntilProof(()=>Running&&!CheckoutBusy&&world.At(patron,pocket)?.kind==kind,
                    "Duo · achat confirmé de "+World.Names[kind]);
                To(Page.None);
                yield return WaitUntilProof(()=>!Waiting("leave"),"Duo · sortie de caisse");
            }

            Confirm(Running&&world.loft&&world.ShopOpen&&active.Count==2&&
                (buyer?party.Visiting&&identity==patron:party.Hosting&&identity=="local-2"),
                "Duo · rôles après transfert");
            if(buyer)
            {
                yield return Purchase(0,lamp,0,V(6,.04f,9.43f));
                yield return Purchase(1,tube,1,V(-5,.04f,30.43f));
                selection=0;
            }
            yield return WaitUntilProof(()=>Balances()&&world.At(patron,0)?.kind==lamp&&world.At(patron,1)?.kind==tube,
                "Duo · deux articles et sommes personnelles synchronisés");
            int lampId=world.At(patron,0).id,tubeId=world.At(patron,1).id;
            Light[] Sources()=>scenery.GetComponentsInChildren<Light>();
            bool Located(int id,int kind,Vector3? position,float yaw=0)
            {
                var item=world.items.Find(f=>f.id==id);
                if(item==null||item.holder!=patron||item.kind!=kind)return false;
                if(!position.HasValue)
                    return item.slot>=0&&world.At(patron,item.slot)?.id==id&&!decor.ContainsKey(id);
                return item.slot==Furnishing.Placed&&Vector3.Distance(item.pos,position.Value)<.01f&&
                    Mathf.Abs(Mathf.DeltaAngle(item.yaw,yaw))<.1f&&decor.TryGetValue(id,out var model)&&
                    model&&model.activeInHierarchy&&Vector3.Distance(model.transform.position,position.Value)<.01f&&
                    Quaternion.Angle(model.transform.rotation,Quaternion.Euler(0,yaw,0))<.1f;
            }
            // Une position absente désigne un appareil dans le sac. L'orientation
            // du tube détermine les deux côtés où doivent revenir ses ampoules.
            bool InRoom(Vector3? floorLamp,Vector3? floorTube,float yaw)
            {
                if(!Balances()||!Located(lampId,lamp,floorLamp)||!Located(tubeId,tube,floorTube,yaw))return false;
                var side=Quaternion.Euler(0,yaw,0)*Vector3.right*.077f;
                int count=0,mask=0;
                foreach(var l in Sources())
                {
                    if(l.name!=Rooms.FurnishingLightName||!l.isActiveAndEnabled)continue;
                    if(l.intensity<=.01f)return false;
                    count++;
                    var p=l.transform.position;
                    if(floorLamp.HasValue&&Vector3.Distance(p,floorLamp.Value+V(0,1.368f,0))<.01f)mask|=1;
                    if(!floorTube.HasValue)continue;
                    if(Vector3.Distance(p,floorTube.Value+V(0,1.05f,0)-side)<.01f)mask|=2;
                    if(Vector3.Distance(p,floorTube.Value+V(0,.5f,0)+side)<.01f)mask|=4;
                }
                return count==(floorLamp.HasValue?1:0)+(floorTube.HasValue?2:0)&&
                    mask==((floorLamp.HasValue?1:0)|(floorTube.HasValue?6:0));
            }
            // P1 ne change rien tant que P2 n'a pas constaté le même état. Les
            // valeurs observées proviennent exclusivement du jeu de chaque côté.
            int stage=0;
            IEnumerator Observe(string label,Vector3? floorLamp,Vector3? floorTube,float yaw=0)
            {
                string marker=Path.Combine(dir,"pose-"+(++stage));
                yield return WaitUntilProof(()=>!Waiting("place")&&!Waiting("take")&&
                    InRoom(floorLamp,floorTube,yaw),"Duo · "+label);
                Confirm(active.Count==2&&world.Valid(),"Duo · monde valide à l’étape "+stage);
                TabletLighting(out int lamps,out int neons);
                Confirm(lamps==(floorLamp.HasValue?1:0)&&neons==(floorTube.HasValue?1:0),
                    "Duo · relevé de la tablette à l’étape "+stage);
                if(floorLamp.HasValue&&floorTube.HasValue)
                    Confirm(world.At(patron,0)==null&&world.At(patron,1)==null,"Duo · sac libéré sans doublon");
                if(!floorLamp.HasValue&&!floorTube.HasValue)
                    Confirm(world.At(patron,0)?.id==lampId&&world.At(patron,1)?.id==tubeId,
                        "Duo · mêmes appareils dans les deux poches de P1");
                // À cet instant P1 est revenu dans le studio, les deux luminaires rangés.
                if(!buyer&&!floorLamp.HasValue&&!floorTube.HasValue)
                    yield return WaitUntilProof(()=>guestHands.TryGetValue(patron,out var hand)&&hand.body&&
                        hand.body.enabled&&hand.mesh.sharedMesh==heldAssets.items[lamp]&&
                        (hand.body.renderingLayerMask&Rooms.InteriorLightMask)!=0,
                        "Duo · objet du visiteur éclairé au studio");
                if(buyer)yield return WaitUntilProof(()=>File.Exists(marker),"Duo · constat de P2 à l’étape "+stage);
                else File.WriteAllText(marker,"1");
            }
            // Un meuble dans le sac est à l’origine. Le rayon de visibilité
            // ne doit pas masquer un oubli du filtre sur les objets non posés.
            if(!buyer)yield return WaitUntilProof(()=>!shopping.ContainsKey(patron),"Duo · sortie enregistrée chez l’hôte");
            Warp(Station.Park+Vector3.right*(buyer?0:1.4f),0);
            yield return null;yield return null;
            Confirm(!System.Array.Exists(Sources(),l=>l.name==Rooms.FurnishingLightName&&l.isActiveAndEnabled),
                "Duo · aucune lumière émise depuis le sac");
            Debug.Log("RUA_DUO_BASKET_OK profil="+profile+" lamp="+lampId+" neon="+tubeId);
            if(buyer)
            {
                yield return WaitUntilProof(()=>File.Exists(seen),"Duo · achat observé par P2");
                Warp(eye,9);pitch=16;
                Confirm(Act("place",lampId,point:near),"Duo · demande de pose du lampadaire");
                yield return WaitUntilProof(()=>Running&&!Waiting("place")&&Located(lampId,lamp,near),"Duo · lampadaire posé");
                Confirm(Act("place",tubeId,point:north),"Duo · demande de pose du néon");
            }
            else
            {
                Warp(eye+V(1.69f,0,-.52f),-19);pitch=16;
                File.WriteAllText(seen,"1");
            }

            yield return Observe("deux meubles et trois sources dans le studio",near,north);
            Debug.Log("RUA_DUO_LIGHTS_OK profil="+profile+" sources=3");

            // Déplacer les appareils un à un. Le luminaire restant doit continuer
            // d'éclairer, et aucune source ne doit rester au premier emplacement.
            var movedLamp=Station.At(-1.01f,Station.Height,-9.14f);
            var movedTube=Station.At(-2.08f,Station.Height,-7.65f);
            if(buyer)
            {
                Warp(Station.At(-2.51f,4.23f,-9.84f),9);
                Confirm(Act("take",lampId),"Duo · reprendre le lampadaire");
            }
            yield return Observe("néon seul, deux sources",null,north);
            if(buyer)Confirm(Act("place",lampId,point:movedLamp),"Duo · déplacer le lampadaire");
            yield return Observe("lampadaire déplacé et néon inchangé",movedLamp,north);
            if(buyer)Confirm(Act("take",tubeId),"Duo · reprendre le néon");
            yield return Observe("lampadaire seul, une source",movedLamp,null);
            if(buyer)Confirm(Act("place",tubeId,point:movedTube,angle:90),"Duo · déplacer et tourner le néon");
            yield return Observe("les trois sources ont changé de position",movedLamp,movedTube,90);

            if(buyer)Confirm(Act("take",lampId),"Duo · remettre le lampadaire en poche");
            yield return Observe("néon tourné toujours actif",null,movedTube,90);
            if(buyer)Confirm(Act("take",tubeId),"Duo · remettre le néon en poche");
            yield return Observe("aucune source active dans le studio",null,null);
            Debug.Log("RUA_DUO_OFF_OK profil="+profile+" sources=0");

            var finalLamp=Station.At(-3.67f,Station.Height,-8.36f);
            var finalTube=Station.At(-1.04f,Station.Height,-7.40f);
            if(buyer)Confirm(Act("place",lampId,point:finalLamp),"Duo · nouvelle pose du lampadaire");
            yield return Observe("lampadaire de nouveau actif",finalLamp,null);
            if(buyer)Confirm(Act("place",tubeId,point:finalTube,angle:180),"Duo · nouvelle pose du néon");
            yield return Observe("deux positions définitives et trois sources",finalLamp,finalTube,180);
            Debug.Log("RUA_DUO_MOVED_OK profil="+profile+" sources=3 lamp="+lampId+" neon="+tubeId);
            if(buyer)
            {
                var original=storage.Load(1);
                Confirm(original!=null&&original.items.Count==1&&original.Person(patron).cash==75,
                    "Duo · les achats restent dans la copie");
                File.WriteAllText(lit,"1");
                yield break;
            }

            yield return WaitUntilProof(()=>File.Exists(lit),"Duo · éclairage confirmé par P1");
            Confirm(Save(false),"Duo · sauvegarde des luminaires par P2");
            int savedSlot=slot;
            QuitWorld();
            // Laisser une image au menu pour exclure une lumière résiduelle
            // du monde précédent avant de vérifier le retour des trois sources.
            yield return null;
            Confirm(!Running&&decor.Count==0&&
                !System.Array.Exists(Sources(),l=>l.name==Rooms.FurnishingLightName&&l.isActiveAndEnabled),
                "Duo · extinction entre les deux sessions");
            Begin(savedSlot);
            ConfirmStudioArrival(2);
            Warp(eye,9);pitch=16;
            yield return WaitUntilProof(()=>InRoom(finalLamp,finalTube,180),"Duo · deux positions finales et trois sources retrouvées dans la copie");
            Debug.Log("RUA_DUO_RELOAD_OK profil=2 sources=3");
        }
    }
}
