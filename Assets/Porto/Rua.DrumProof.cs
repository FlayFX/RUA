using UnityEngine;
using System.Collections;
using System.IO;

namespace Porto
{
    public sealed partial class Rua
    {
        void CheckDrumRules()
        {
            var w=new World{version=2,loft=true,title="Contrôle",drumUnits=World.SampleUnits};
            var a=w.Join("local-1");var b=w.Join("local-2");
            bool Refuse(int n)=>w.WithdrawLoose(a,n,108)!=null && w.drumUnits==108 && w.Valid();
            Confirm(Refuse(0)&&Refuse(-1)&&Refuse(11)&&Refuse(int.MaxValue),"Quantités hors limites rejetées");
            a.Toggle(Member.Furniture);
            Confirm(Refuse(1),"Retrait sans droit refusé");
            a.Toggle(Member.Furniture);
            for(int i=0;i<w.Capacity;i++)
                w.items.Add(new Furnishing{id=w.next++,kind=1,holder=a.id,slot=i});
            Confirm(Refuse(1),"Sac plein sans pile");
            w.items.RemoveAt(1);
            Confirm(w.WithdrawLoose(a,2,108)==null && w.Space(a.id,1)<0 && w.WithdrawLoose(a,1,88)==null &&
                a.looseGrams==3 && a.loosePocket==2 && w.Valid(),"Empiler même sac plein");
            Confirm(w.WithdrawLoose(b,1,108)!=null && b.looseGrams==0 && w.drumUnits==78,"Rejeu sur second profil refusé");
            Confirm(w.MoveLoose(a,4)!=null && w.Move(a,w.items[0],1)!=null,"La pile réserve sa case");
            w.items[0].kind=4;
            Confirm(!w.Valid() && w.Move(a,w.items[0],0)!=null,"Recouvrement de la seconde case refusé");
            w.items[0].kind=1;
            a.looseGrams++;
            Confirm(!w.Valid(),"Conservation du total à la relecture");
        }

        IEnumerator DrumPair()
        {
            var pos=Rooms.DrumBase+V(-.1f,.025f,1.44f);
            if(Arg("-ruaHost"))
            {
                Begin(0);LaunchHost();
                Confirm(Running&&party.Hosting&&world.DrumTrial,"Profil isolé du fût");
                Debug.Log("RUA_NET_READY");
                yield return WaitUntilProof(()=>active.Count==2 && world.OnRoof(world.Person("local-2").pos),"P2 sur le palier");
                AtRoofDoor();Use();WalkToService();Use();WalkRoof(Vector3.right,147);
                Confirm(me.pos.y>9.7f && world.Valid(),"P1 sur la terrasse");
                yield return WaitUntilProof(()=>Rooftop.AtStreet(world.Person("local-2").pos),"P2 revenu au trottoir");
                WalkRoof(Vector3.left,164);
                WalkRoof(Vector3.back,4);Use();WalkToStreet();Use();
                Confirm(Rooftop.AtStreet(me.pos),"P1 revenu au trottoir");
                yield return WaitUntilProof(()=>active.Count==2 && DrumUnits==28,"Action de l’invité");
                Warp(pos+Vector3.left*.78f,166);
                Confirm(!Act("withdraw",1,108) && LooseGrams==0,"Requête concurrente sur ancien stock refusée");
                yield return WaitUntilProof(()=>guestHands.TryGetValue("local-2",out var h) && h.body && h.body.enabled &&
                    h.mesh.sharedMesh==heldAssets.loose,"Pile visible dans la main de P2");
                world.Person("local-2").cash=World.Cost[World.GreenStart+3];
                Confirm(Act("withdraw",2,28)&&LooseGrams==2&&DrumUnits==8,"Solde de l’hôte");
                yield return WaitUntilProof(()=>world.Person("local-2").loosePocket==10,"P2 a rangé sa pile");
                yield return WaitUntilProof(()=>world.At("local-2",0)?.kind==World.GreenStart+3 &&
                    world.Person("local-2").cash==0,"Les Serres · achat de P2 reçu par P1");
                int n=slot;
                yield return WaitUntilProof(()=>active.Count==1,"Déconnexion de l’invité");
                QuitWorld(); Begin(n);
                Confirm(Running && LooseGrams==2 && DrumUnits==8 && world.Person("local-2").looseGrams==8 &&
                    world.Person("local-2").loosePocket==10 && world.At("local-2",0)?.kind==World.GreenStart+3 &&
                    world.Valid(),"Deux piles et reliquat après reprise");
            }
            else
            {
                guestIndex=2;Connect();
                yield return WaitUntilProof(()=>Running && world.DrumTrial,"Connexion au fût");
                AtRoofDoor();Use();
                yield return WaitUntilProof(()=>!Waiting("roof") && world.InVilla(player.position)==1,"P2 dans le séjour");
                WalkToService();Use();
                yield return WaitUntilProof(()=>!Waiting("roof") && Rooftop.AtExit(player.position) &&
                    world.Person("local-1").pos.y>9.7f,"P2 voit P1 sur la terrasse");
                WalkRoof(Vector3.back,4);Use();
                yield return WaitUntilProof(()=>!Waiting("roof") && world.InVilla(player.position)==1,"P2 de retour dans le séjour");
                WalkToStreet();Use();
                yield return WaitUntilProof(()=>!Waiting("roof") && Rooftop.AtStreet(player.position) &&
                    Rooftop.AtStreet(world.Person("local-1").pos),"Deux retours confirmés");
                Warp(pos,180);FindFocus();Use();
                Confirm(page==Page.Drum,"Invité près du fût");
                Withdraw(8);Withdraw(1);
                yield return WaitUntilProof(()=>!Waiting("withdraw")&&LooseGrams==8&&DrumUnits==28,"Retrait unique confirmé");
                Back();
                yield return WaitUntilProof(()=>DrumUnits==8 && world.Person("local-1").looseGrams==2,"Reliquat commun visible");
                Confirm(Act("move",0,9),"Rangement demandé");
                yield return WaitUntilProof(()=>!Waiting("move")&&me.loosePocket==10,"Pile rangée");
                Warp(NurseryTill+V(0,.04f,1.27f),180);
                yield return null;
                FindFocus();Use();
                yield return WaitUntilProof(()=>page==Page.Shop && shopIndex==World.GreenShop,"Les Serres · catalogue de P2");
                ChangeBasketItem(World.GreenStart+3,1);
                PayBasket();
                yield return WaitUntilProof(()=>!CheckoutBusy && me.cash==0 && world.At(identity,0)?.kind==World.GreenStart+3,
                    "Les Serres · achat confirmé par l’hôte");
                QuitWorld();
            }
            Debug.Log("RUA_DRUM_PAIR_OK");
        }

        IEnumerator DrumProof()
        {
            Begin(0);
            Confirm(Running && DrumUnits==108 && world.Valid(),"Lot de démonstration isolé");
            CheckDrumRules();
            string path=storage.FileAt(slot)+".legacy-test";
            var plain=new World{version=2,loft=true,title="V2"};
            plain.Join("local-1");
            string before=JsonUtility.ToJson(plain);
            File.WriteAllText(path,before.Replace("\"looseGrams\":0,",""));
            Confirm(storage.Read(path)==null,"Champ de quantité partiel refusé");
            string old=before.Replace("\"looseGrams\":0,","").Replace("\"loosePocket\":0,","")
                .Replace("\"drumUnits\":0,","").Replace(",\"drumUnits\":0}","}");
            Confirm(!old.Contains("loose") && !old.Contains("drumUnits"),"Absence des trois champs ajoutés");
            File.WriteAllText(path,old);
            var legacy=storage.Read(path);
            Confirm(legacy!=null && legacy.Valid()&&!legacy.DrumTrial,"Ancien monde sans réserve inchangé");
            world.minute=16*60;
            clean=true;
            notice=0;
            // Uniquement pour cette maquette, cadrer après la caméra du personnage.
            IEnumerator RoofView(string name,Vector3 offset,Vector3 target,float angle)
            {
                for(int frame=0;frame<4;frame++)
                {
                    yield return null;
                    cam.fieldOfView=angle;
                    cam.transform.position=Rooms.RoofOrigin+offset;
                    cam.transform.LookAt(Rooms.RoofOrigin+target);
                    yield return new WaitForEndOfFrame();
                }
                var shot=ScreenCapture.CaptureScreenshotAsTexture();
                File.WriteAllBytes(Path.Combine(proofDir,"toit-"+name+".png"),shot.EncodeToPNG());
                Destroy(shot);
            }
            yield return RoofView("terrasse",V(-6.13f,6.95f,-6.7f),V(-.8f,.35f,0),43);
            yield return RoofView("plan",V(-2.94f,12,-.08f),V(-2.94f,0,0),45);
            yield return RoofView("palier",V(-3.45f,1.59f,0),V(1.5f,.72f,0),76);
            var display=CityPlan.DoorLots[CityPlan.Nursery].Front+V(-2.52f,1.64f,-9.28f)-Rooms.RoofOrigin;
            yield return RoofView("echantillons",display+V(0,.09f,1.56f),display,34);
            yield return RoofProof(legacy);
            world.minute=12*60;
            Confirm(Apply(me,new Request{verb="withdraw",a=5,b=108})!=null && DrumUnits==108,"Retrait distant refusé");
            Warp(Rooms.DrumBase+V(-.17f,.025f,1.46f),182);
            pitch=34;
            yield return null;
            Confirm(SafePoint(me.pos)&&NearDrum(me.pos),"Accès au fût des Serres");
            yield return Shot("fut-04");
            float fullTop=Rooms.TrialDrum.top.localPosition.y;
            FindFocus();
            clean=false;
            Confirm(focus=="drum","Action associée au fût");
            yield return Shot("fut-action");
            Use();
            Confirm(page==Page.Drum,"Ouverture par interaction");
            yield return null;
            yield return Tap(width-410,Y-16);
            Confirm(drumAmount==1,"Minimum de 1 g");
            yield return Tap(width-107,Y-16);
            Confirm(drumAmount==10,"Maximum entier 10 g");
            yield return Tap(width-452,Y-16);
            yield return Tap(width-452,Y-16);
            Confirm(drumAmount==8,"Retrait réglé à 8 g");
            yield return Shot("fut-curseur");
            yield return Tap(width-270,Y+101);
            Confirm(DrumUnits==28 && LooseGrams==8 && me.loosePocket==1 && world.Valid(),"Reliquat 2,8 g et pile en poche");
            Confirm(Apply(me,new Request{verb="withdraw",a=1,b=108})!=null && DrumUnits==28,"Rejeu rejeté");
            yield return Shot("fut-solde");
            float partialTop=Rooms.TrialDrum.top.localPosition.y;
            Confirm(partialTop<fullTop-.3f,"Fût ouvert · baisse après retrait");
            Back();notice=0;tip="";
            Warp(Rooms.DrumBase+V(-.3f,.01f,2.65f),178);pitch=12;
            yield return Shot("fut-main");
            Confirm(myHand.body.enabled && myHand.mesh.sharedMesh==heldAssets.loose,"Vrac en main, modèle du sac");
            To(Page.Inventory);
            yield return null;
            var cell=BagCell(0);
            yield return Tap(cell.x+30,cell.y+30);
            cell=BagCell(9);
            yield return Tap(cell.x+30,cell.y+30);
            Confirm(me.loosePocket==10 && world.Space(identity,1)==0 && world.Valid(),"Pile déplacée dans le sac");
            yield return Shot("fut-sac");
            Back();
            Confirm(Act("move",0,0),"Remettre en poche");
            int saveSlot=slot;
            QuitWorld();Begin(saveSlot);
            Confirm(Running && LooseGrams==8 && DrumUnits==28 && me.loosePocket==1,"Solde et poche après rechargement");
            Warp(Rooms.DrumBase+V(-.17f,.025f,1.46f),182);pitch=34;
            FindFocus();Use();
            yield return null;
            yield return Tap(width-270,Y+101);
            Confirm(DrumUnits==8 && LooseGrams==10 && world.Valid(),"Reliquat 0,8 g conservé");
            yield return Tap(width-270,Y+101);
            Confirm(DrumUnits==8 && LooseGrams==10 && !unwritten,"Blocage sous le gramme");
            yield return Shot("fut-reste");
            Confirm(Rooms.TrialDrum.top.localPosition.y<partialTop &&
                Mathf.Abs(Rooms.TrialDrum.gauge.localScale.y-8f/108)<.001f,"Fût ouvert · témoin et reliquat");
            Back();notice=0;
            Warp(Rooms.Vendor+V(0,.04f,-1.6f),0);pitch=0;
            FindFocus();Use();yield return null;
            Confirm(page==Page.Shop && productAtlas && productAtlas.IsCreated(),"F-Market · vignettes de la caméra 3D");
            yield return Shot("fut-market");
            CheckProductAtlas();
            yield return InspectProduct(2);
            yield return InspectProduct(3);
            Back();
            Warp(V(-5,.04f,30.4f),0);
            FindFocus();Use();yield return null;
            Confirm(page==Page.Shop && shopIndex==1 && productAtlas.IsCreated(),"Décorative · vignettes de la caméra 3D");
            yield return Shot("fut-decorative");
            yield return InspectProduct(9);
            yield return ProductProof();
            Debug.Log("RUA_DRUM_OK");
        }
    }
}
