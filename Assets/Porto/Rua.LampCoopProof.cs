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
            }
            yield return WaitUntilProof(()=>Balances()&&world.At(patron,0)?.kind==lamp&&world.At(patron,1)?.kind==tube,
                "Duo · deux articles et sommes personnelles synchronisés");
            int lampId=world.At(patron,0).id,tubeId=world.At(patron,1).id;
            Light[] Sources()=>scenery.GetComponentsInChildren<Light>();
            bool OnFloor(int id,int kind,Vector3 position)
            {
                var item=world.items.Find(f=>f.id==id);
                return item!=null&&item.holder==patron&&item.kind==kind&&item.slot==Furnishing.Placed&&
                    Vector3.Distance(item.pos,position)<.01f&&decor.TryGetValue(id,out var model)&&model&&
                    model.activeInHierarchy&&Vector3.Distance(model.transform.position,position)<.01f;
            }
            bool InRoom()
            {
                if(!Balances()||!OnFloor(lampId,lamp,near)||!OnFloor(tubeId,tube,north))return false;
                int count=0,mask=0;
                foreach(var l in Sources())
                {
                    if(l.name!=Rooms.FurnishingLightName||!l.isActiveAndEnabled||l.intensity<=.01f)continue;
                    count++;
                    var p=l.transform.position;
                    if(Vector3.Distance(p,near+V(0,1.368f,0))<.01f)mask|=1;
                    if(Vector3.Distance(p,north+V(-.077f,1.05f,0))<.01f)mask|=2;
                    if(Vector3.Distance(p,north+V(.077f,.5f,0))<.01f)mask|=4;
                }
                return count==3&&mask==7;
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
                yield return WaitUntilProof(()=>Running&&!Waiting("place")&&OnFloor(lampId,lamp,near),"Duo · lampadaire posé");
                Confirm(Act("place",tubeId,point:north),"Duo · demande de pose du néon");
            }
            else
            {
                Warp(eye+V(1.69f,0,-.52f),-19);pitch=16;
                File.WriteAllText(seen,"1");
            }

            yield return WaitUntilProof(()=>!Waiting("place")&&InRoom(),"Duo · deux meubles et trois sources dans le studio");
            Confirm(world.At(patron,0)==null&&world.At(patron,1)==null&&world.Valid(),"Duo · sac libéré sans doublon");
            Debug.Log("RUA_DUO_LIGHTS_OK profil="+profile+" sources=3");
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
            yield return WaitUntilProof(InRoom,"Duo · positions et trois sources retrouvées dans la copie");
            Debug.Log("RUA_DUO_RELOAD_OK profil=2 sources=3");
        }
    }
}
