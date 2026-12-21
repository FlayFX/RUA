using System;
using System.IO;
using System.Collections;
using UnityEngine;

namespace Porto
{
    public sealed partial class Rua
    {
        bool clean, testHold;
        IEnumerator RefusalProof()
        {
            int oldSlot=slot;
            QuitWorld();
            Confirm(!Running,"Retour préalable au menu");
            string path=storage.FileAt(oldSlot);
            testHold=true;
            using(var blocker=File.Open(path,FileMode.Open,FileAccess.Read,FileShare.Read))
            {
                Begin(oldSlot);
                Confirm(!Running&&lease==null&&page==Page.Home,"Ouverture bloquée si enregistrement impossible");
            }
            testHold=false;
            Begin(oldSlot);
            Confirm(Running&&!unwritten&&me.cash==40,"Reprise après levée du verrou");
            testHold=true;
            using(var blocker=File.Open(path,FileMode.Open,FileAccess.Read,FileShare.Read))
            {
                Confirm(!CanClose()&&page==Page.Disk&&unwritten,"Fermeture interrompue si écriture impossible");
                notice=0;
                yield return Shot("42-reprise");
                Back();
                Confirm(Running&&page==Page.Pause&&unwritten,"Le monde reste en mémoire");
            }
            testHold=false;
            Confirm(Save(false)&&!unwritten&&storage.Load(oldSlot)?.table==25,"Réessai après déverrouillage");
            Debug.Log("RUA_DISK_OK");
        }
        string proofDir => Path.Combine(Application.dataPath,"..","..","..","Logs","Captures");
        IEnumerator Shot(string name)
        {
            yield return null;
            yield return null;
            yield return new WaitForEndOfFrame();
            var frame=ScreenCapture.CaptureScreenshotAsTexture();
            Confirm(frame && frame.width>200 && (frame.GetPixel(frame.width/2,frame.height/2).maxColorComponent>.01f ||
                frame.GetPixel(frame.width/4,frame.height/4).maxColorComponent>.01f),"Rendu de "+name);
            File.WriteAllBytes(Path.Combine(proofDir,name+".png"),frame.EncodeToPNG());
            Destroy(frame);
        }
        IEnumerator WalkTo(float x,float z)
        {
            Vector3 dest=V(x,0,z);
            for(int j=0;j<280 && Distance(player.position,dest)>.062f;j++)
            {
                Vector3 delta=dest-player.position;
                delta.y=0;
                player.forward=delta.normalized;
                for(int sub=0;sub<3&&Distance(player.position,dest)>.062f;sub++)
                    motor.Move(player.forward*.055f+Vector3.down*.035f);
                me.pos=player.position;me.yaw=player.eulerAngles.y;
                yield return null;
            }
            Confirm(Distance(player.position,dest)<.14f,"Trajet "+dest+" depuis "+player.position);
        }

        IEnumerator AimPlacement(int item,Vector3 target)
        {
            Vector3 delta=target-player.position;
            float yaw=Mathf.Atan2(delta.x,delta.z)*Mathf.Rad2Deg;
            player.eulerAngles=V(0,yaw,0);
            selection=item;
            StartPlace(world.At(identity,selection));
            pitch=Mathf.Atan2(1.64f-delta.y,new Vector2(delta.x,delta.z).magnitude-.085f)*Mathf.Rad2Deg;
            yield return null;
            Physics.SyncTransforms();Preview(false);
        }
        IEnumerator ShelfProof(Furnishing rack,Furnishing box)
        {
            Warp(V(-3,.02f,-7.62f),180);pitch=14;
            selection=0;notice=0;
            yield return null;FindFocus();
            Confirm(focus=="rack","Interaction sur étagère chargée");
            yield return Shot("48-interaction");
            Confirm(promptRoot && promptRoot.gameObject.activeSelf,"Interaction dans le monde");
            Vector3 anchor=promptRoot.position;
            pitch+=4;
            yield return null;yield return null;
            Confirm(Vector3.Distance(promptRoot.position,anchor)<.002f,"Ancrage stable quand la caméra pivote");
            pitch-=4;
            Use();yield return null;
            Confirm(page==Page.Rack,"Accès au contenu");
            yield return Shot("49-etagere");
            yield return Tap(X+474,Y-14);
            Confirm(box.slot>=0 && box.support==0,"Retrait depuis l’étagère");
            yield return Tap(X+474,Y-14);
            Confirm(box.slot==-1 && box.support==rack.id,"Rangement depuis le sac");
            int previous=rack.change;
            yield return Tap(X+474,Y-14,()=>Confirm(Act("take",box.id),"Retrait concurrent simulé"));
            Confirm(box.slot>=0,"Pas de dépôt involontaire au relâchement");
            yield return Tap(X+474,Y-14);
            Confirm(box.support==rack.id && rack.change!=previous,"Caisse revenue à sa place");
            Confirm(!Act("relocate",rack.id,0,previous,point:rack.pos,angle:90),"Refus du déplacement périmé");notice=0;
            Vector3 before=rack.pos,stored=box.pos;
            yield return Tap(X+474,Y+240);
            Confirm(InWorld && movingRack && ghost,"Déplacement du meuble chargé");
            CancelPlace();
            Confirm(rack.pos==before && box.pos==stored && !ghost && decor[rack.id].GetComponent<Renderer>().enabled,"Annulation sans déplacement");
            StartPlace(rack);turn=90;pitch=34;
            world.revision++; // Une action indépendante ne modifie pas les attaches.
            yield return null;Preview(false);
            Confirm(legal&&movingRack,"Position libre à 90 degrés");
            yield return Shot("50-deplacement");
            ConfirmPlacement();
            Confirm(!ghost&&rack.yaw==90 && box.yaw==90 && box.support==rack.id && world.Valid(),"Rotation de l’ensemble");
            yield return null;
            Confirm(Act("relocate",rack.id,0,rack.change,point:before,angle:0) && Distance(stored,box.pos)<.001f,"Retour à l’emplacement initial");
            yield return null;
            Debug.Log("RUA_RACK_OK");
        }
        IEnumerator RouteProof()
        {
            QuitWorld();Confirm(!Running,"Sortie protégée avant trajet");Begin(0);
            FindFocus();
            Confirm(focus=="open","Clé en main");
            Use();
            yield return WalkTo(-6,-8.45f);
            yield return WalkTo(-7.09f,-8.45f);
            FindFocus();
            Confirm(focus=="desk","Interaction QG");
            Use();
            Confirm(page==Page.Org,"Saisie de l’organisation");
            notice=0;
            yield return Shot("14-creation");
            design.Add(new Decal{tint=5,shape=0,scale=48});
            design.Add(new Decal{tint=0,shape=4,scale=47,rotation=315});
            badge=1;layer=1;orgDraft="La Jetée";
            yield return Shot("21-embleme");
            yield return Tap(430,522);
            Confirm(page==Page.Desk&&world.decals.Count==2,"Création au bouton Confirmer");
            design.Clear();
            yield return Shot("15-affaires");
            To(Page.None);
            Confirm(Act("sit")&&Self.seated,"Assise à la table");
            clean=true;pitch=28;
            yield return Shot("41-siege");
            Confirm(Act("sit")&&!Self.seated,"Sortie du siège");
            clean=false;
            yield return WalkTo(-7.09f,-8.45f);
            Confirm(world.org=="La Jetée" && Apply(me,new Request{verb="org",text="Autre",a=0,b=0,c=0})!=null,"Création unique");
            To(Page.None);
            yield return WalkTo(-6,-8.45f);
            yield return WalkTo(-6,-3.22f);
            yield return WalkTo(-.45f,-3.22f);
            yield return WalkTo(-.45f,3.1f);
            yield return WalkTo(6,3.1f);
            destination=2;
            yield return WalkTo(6,9.51f);
            Confirm(destination==0,"Guidage terminé dans le magasin");
            FindFocus();Use();
            Confirm(page==Page.Shop,"Catalogue disponible");
            yield return Tap(X-355,Y+246);
            yield return Tap(X-199,Y+246);
            Confirm(basket[0]==1&&basket[1]==1&&me.cash==100,"Deux articles sans débit");
            yield return Shot("13-catalogue");
            yield return Tap(X+477,Y+282);
            Confirm(basket[0]==0&&basket[1]==0,"Vider le panier");
            yield return Tap(X-355,Y+246);
            yield return Tap(X+477,Y+238);
            yield return Tap(X+477,Y+238);
            Confirm(world.items.Count==1&&me.cash==70,"Double clic à la caisse");
            notice=0;
            world.minute=1320;
            yield return Tap(X-199,Y+246);
            yield return Tap(X+477,Y+238);
            Confirm(page==Page.None && world.items.Count==2 && me.cash==65 && !Act("buy",1),"Deuxième ligne et dernier achat avant sortie");
            notice=0;
            destination=1;
            yield return WalkTo(6,2.3f);
            yield return WalkTo(0,2.3f);
            yield return WalkTo(0,-2.3f);
            yield return WalkTo(-6,-2.3f);
            yield return WalkTo(-6,-8.5f);
            yield return WalkTo(-4.8f,-8.5f);
            Confirm(destination==0,"Guidage terminé dans le logement");
            var rack=world.At(identity,0); var crate=world.At(identity,1);
            To(Page.Inventory);yield return null;
            yield return Tap(BagCell(0).x+34,BagCell(0).y+34);
            Confirm(moving==rack.id,"Sélection dans les poches");
            yield return Tap(BagCell(9).x+34,BagCell(9).y+34);
            Confirm(rack.slot==9&&moving<0,"Poche vers le sac");
            yield return Tap(BagCell(9).x+34,BagCell(9).y+34);
            yield return Shot("69-sac-charge");
            yield return Tap(BagCell(0).x+34,BagCell(0).y+34);
            Confirm(rack.slot==0&&moving<0,"Sac vers la poche");
            Back();
            Warp(V(-7.2f,.05f,-12),90);
            yield return AimPlacement(0,V(-4,0,-12));
            Confirm(!legal && ghost && world.Fits(0,ghost.transform.position,0,0)
                && !Act("place",rack.id,point:ghost.transform.position) && rack.slot==0,"Cloison bloquante pour le joueur et l’hôte");
            CancelPlace();notice=0;
            Warp(V(-4.8f,.05f,-8.5f),135);
            yield return AimPlacement(0,V(-6,0,-8));
            Confirm(!legal&&rack.slot==0,"Cadre de pose et conservation en cas de refus");
            CancelPlace();
            yield return AimPlacement(0,V(-3,0,-10));
            Confirm(legal&&ghost&&Distance(ghost.transform.position,V(-3,0,-10))<.01f,"Prévisualisation sur grille");
            notice=0;
            yield return Shot("34-placement");
            ConfirmPlacement();
            Confirm(rack.slot==-1&&!ghost,"Meuble placé");
            yield return AimPlacement(1,V(-2.69f,.86f,-9.725f));
            Confirm(legal&&ghost&&shelf==rack.id,"Ancrage sur étagère");
            yield return Shot("35-etagere");
            ConfirmPlacement();
            Confirm(crate.slot==-1&&crate.support==rack.id,"Caisse sur le meuble");
            Physics.SyncTransforms();
            cam.transform.LookAt(crate.pos+.17f*Vector3.up);
            Confirm(HitItem(out _)==crate.id,"Caisse récupérable à travers les montants");
            yield return ShelfProof(rack,crate);
            yield return WalkTo(-6,-8.5f);
            yield return WalkTo(-7.25f,-8.5f);
            FindFocus();Use();
            Confirm(page==Page.Desk,"Retour à la table");
            yield return Tap(width-254,207);
            Confirm(world.table==25,"Dépôt de 25");
            yield return Tap(width-150,351);
            Confirm(page==Page.Members,"Accès application Orga");
            yield return Shot("30-orga");
            Back();Back();
            yield return WalkTo(-7.25f,-11.97f);
            FindFocus();Use();
            Confirm(world.day==2&&world.ShopOpen&&world.slept,"Nuit passée");
            Confirm(Save(false),"Enregistrement");
            int id=slot;
            QuitWorld(); Begin(id);
            Confirm(world.decals.Count==2&&me.cash==40&&world.table==25&&world.items.Count==2&&world.org=="La Jetée"&&world.unlocked&&world.slept,"Reprise du parcours");
            Confirm(Save(false),"Second enregistrement");
            QuitWorld();
            yield return Tap(226,Y);
            Confirm(InWorld&&slot==id&&world.items[1].support==world.items[0].id&&world.table==25&&me.cash==40,"Continuer et deuxième reprise");
            Warp(V(-4.57f,.02f,-8.54f),135);pitch=14;
            clean=true;
            yield return Shot("31-rangement");
            clean=false;
            Debug.Log("RUA_ROUTE_OK");
        }
        void Confirm(bool yes,string label)
        {
            if(!yes)
            {
                Debug.LogError("RUA_FAIL "+label);
                Application.Quit(2);
                throw new InvalidOperationException(label);
            }
            Debug.Log("RUA_PASS "+label);
        }
        IEnumerator WaitUntilProof(Func<bool> test,string label)
        {
            var timeout=Time.realtimeSinceStartup+18;
            while(!test() && Time.realtimeSinceStartup<timeout)yield return null;
            Confirm(test(),label);
        }
        // The second process imports a copy and becomes the new host; the first rejoins it.
        // Le second processus importe la copie et ouvre la session au premier patron.
        IEnumerator PassWorld(bool originalHost)
        {
            var args=Environment.GetCommandLineArgs();
            int i=Array.IndexOf(args,"-transfer");
            Guid id=default;
            Confirm(i>=0 && i+1<args.Length && Guid.TryParseExact(args[i+1],"N",out id),
                "Identifiant de transfert commun aux deux processus");
            var dir=Path.Combine(Application.temporaryCachePath,"RuaChecks",id.ToString("N"));
            Directory.CreateDirectory(dir);
            string transfer=Path.Combine(dir,"Transfert.json");
            string ready=Path.Combine(dir,"hote");
            if(originalHost)
            {
                QuitWorld();
                File.Copy(storage.Exchange,transfer);
                File.WriteAllText(transfer+".ok","1");
                yield return WaitUntilProof(()=>File.Exists(ready),"Hôte suivant disponible");
                guestIndex=1;Connect();
                yield return WaitUntilProof(()=>Running&&active.Count==2,"Premier hôte réinvité");
                ConfirmStudioArrival(1);
                Confirm(me.id=="local-1"&&me.cash==75&&world.owner==identity&&world.table==20&&
                    world.At(identity,0)==null&&world.At("local-2",0)?.kind==1,"Personnages séparés après inversion");
                Warp(TabletSpot,270);
                Confirm(ReachTablet(me)&&Act("rights",Member.Funds,text:"local-2"),"Demande du patron à la tablette du studio");
                yield return WaitUntilProof(()=>world.table==15&&world.Person("local-2").cash==5,"Droit transmis au nouvel hôte");
                Confirm(!Waiting("rights"),"Réponse reçue pour le droit de retrait");
                Confirm(!world.Person("local-2").Allows(Member.Furniture),"Autres droits conservés");
                Confirm(storage.Load(1)?.table==20,"Ancien monde intact");
                Confirm(storage.Load(1)?.loft==true&&storage.Load(1)?.interior==782,"Studio d’origine conservé");
                File.WriteAllText(Path.Combine(dir,"vu"),"1");
            }
            else
            {
                QuitWorld();
                yield return WaitUntilProof(()=>File.Exists(transfer+".ok"),"Fichier transféré");
                File.Copy(transfer,storage.Exchange);
                Confirm(profile==2,"Profil invité conservé au retour au menu");
                var slotId=storage.Import();
                Confirm(slotId>0,"Import par le second joueur");
                Begin(slotId);
                Confirm(InWorld && world.owner=="local-1" && me.id=="local-2" && !me.canManage &&
                    world.At(me.id,0)?.kind==1 && me.cash==0,"Identité après import");
                ConfirmStudioArrival(2);
                Warp(Station.Stand,270);
                Confirm(ReachDesk(me),"Le nouvel hôte est à portée de la table");
                Confirm(!Act("cash",-5),"Héberger ne donne pas les droits du patron");
                Confirm(me.cash==0&&world.table==20,"Solde de la copie inchangé après le refus");
                LaunchHost();
                Confirm(party.Hosting,"Nouvel hôte en écoute");
                File.WriteAllText(ready,"1");
                yield return WaitUntilProof(()=>active.Count==2 && me.Allows(Member.Funds),"Retour du patron et droit partiel");
                Confirm(Station.Upstairs(world.Person("local-1").pos),"Le patron a rejoint le studio transféré");
                Confirm(Act("cash",-5)&&me.cash==5&&!me.Allows(Member.Furniture),"Retrait autorisé dans la copie");
                yield return WaitUntilProof(()=>File.Exists(Path.Combine(dir,"vu")),"Contrôle de la copie");
                Confirm(Save(false)&&storage.Load(slot)?.table==15,"Copie indépendante sauvegardée");
                var saved=storage.Load(slot);
                Confirm(saved.loft&&saved.interior==782&&saved.owner=="local-1"&&saved.Valid(),"Copie du studio valide");
            }
            if(!Arg("-three")&&!Arg("-four"))
            {
                yield return DoorCoopProof(originalHost,dir,SiloId);
                yield return DoorCoopProof(originalHost,dir,BagagerieId);
                yield return LampCoopProof(originalHost,dir);
            }
            Debug.Log("RUA_TRANSFER_OK");
        }

        // Sur la copie transférée, P2 tient l'horloge. Les témoins ne servent
        // qu'à attendre les deux constats avant de passer à l'étape suivante.
        IEnumerator DoorCoopProof(bool guest,string dir,int id)
        {
            const string first="local-1",second="local-2";
            var lot=guideLots[id];
            bool night=CityPlan.Evening(id);
            int opening=night?23:7,closing=night?5:22;
            float sign=lot.yaw==180?-1:1;
            float outside=lot.z-sign*1.75f,inside=lot.z+sign*3.4f;
            float x=lot.x+(guest?-.5f:.5f);
            var start=player.position;
            float yaw=player.eulerAngles.y,minute=world.minute;
            bool frozen=artReview;
            int stage=0;
            bool Pair(float z1,float z2)=>Running&&active.Count==2&&
                Distance(world.Person(first).pos,V(lot.x-.5f,0,z1))<.14f&&
                Distance(world.Person(second).pos,V(lot.x+.5f,0,z2))<.14f;
            bool Studio()=>Running&&world.ShopOpen&&active.Count==2&&Station.Upstairs(world.Person(first).pos)&&
                Station.Upstairs(world.Person(second).pos)&&world.Valid();
            bool Stopped(Vector3 point)=>(lot.z-point.z)*sign>.06f&&(lot.z-point.z)*sign<.75f&&!lot.Contains(point);
            IEnumerator Both(Func<bool> check,string label)
            {
                string mark=Path.Combine(dir,"porte-"+id+"-"+(++stage)+"-");
                yield return WaitUntilProof(check,"Duo · "+lot.name+" · "+label);
                File.WriteAllText(mark+profile,"1");
                yield return WaitUntilProof(()=>File.Exists(mark+(guest?2:1)),"Duo · "+lot.name+" · deuxième constat "+stage);
            }

            Confirm((guest?party.Visiting&&identity==first:party.Hosting&&identity==second)&&world.ShopOpen,
                "Duo · ouverture du test dans la copie de P2");
            artReview=true;
            yield return Both(Studio,"copie enregistrée avant le départ");
            if(!guest)world.minute=opening*60-1;
            Warp(V(x,.04f,outside),lot.yaw);
            yield return Both(()=>Pair(outside,outside)&&Street.GateClosed(id),"grille avant ouverture");
            if(!guest)world.minute=opening*60;
            yield return WaitUntilProof(()=>world.minute==opening*60&&world.DoorOpen(id)&&!Street.GateClosed(id),
                "Duo · "+lot.name+" ouvert à "+opening+" h");
            yield return WalkTo(x,inside);
            yield return Both(()=>Pair(inside,inside)&&world.DoorOpen(id),"deux entrées à "+opening+" h");

            if(!guest)world.minute=closing*60;
            yield return Both(()=>Pair(inside,inside)&&world.minute==closing*60&&!world.DoorOpen(id)&&!Street.GateClosed(id),
                "sortie libre à "+closing+" h");
            if(guest)yield return WalkTo(x,outside);
            yield return Both(()=>Pair(outside,inside)&&!world.DoorOpen(id)&&Street.GateClosed(id)==guest,
                "P1 dehors devant sa grille fermée, passage libre pour P2");
            if(!guest)yield return WalkTo(x,outside);
            yield return Both(()=>Pair(outside,outside)&&!world.DoorOpen(id)&&Street.GateClosed(id),
                "les deux grilles sont fermées après la sortie de P2");

            // Pousser les deux capsules contre la grille sans le garde-fou
            // logique du déplacement. Une grille seulement visuelle doit échouer.
            for(int i=0;i<45;i++)motor.Move(V(0,-.035f,.055f*sign));
            me.pos=player.position;
            Confirm(Stopped(player.position),"Duo · collision sur la grille fermée");
            yield return Both(()=>Running&&active.Count==2&&Street.GateClosed(id)&&
                Stopped(world.Person(first).pos)&&Stopped(world.Person(second).pos),"deux capsules bloquées dehors");

            Warp(start,yaw);
            if(!guest)world.minute=minute;
            yield return Both(Studio,"retour des deux profils au studio");
            artReview=frozen;
            Debug.Log((night?"RUA_NIGHT_COOP_OK":"RUA_SUPPLIER_COOP_OK")+" profil="+profile);
        }

        void ConfirmStudioArrival(int number)
        {
            Confirm(InWorld&&world.loft&&Rooms.IsLoft&&world.unlocked&&!Rooms.Door.gameObject.activeSelf&&
                world.interior==782&&shownFinish==782&&world.Valid(),"Studio rénové ouvert pour P"+number);
            Confirm(profile==number&&identity=="local-"+number&&me.id==identity&&
                Vector3.Distance(player.position,Station.Park)<.03f,"Apparition de P"+number+" au parc");
        }

        // Trajet de chaque profil dans son propre lecteur, avec la même capsule qu'en partie.
        IEnumerator ParkToGate()
        {
            yield return WalkTo(-6,-4.7f);
            yield return WalkTo(-9.32f,-4.7f);
            yield return WalkTo(-9.32f,-18);
            yield return WalkTo(Station.Foot.x,-18);
            yield return WalkTo(Station.Foot.x,Station.Foot.z);
            yield return WalkTo(Station.Approach.x,Station.Approach.z);
            player.eulerAngles=V(0,90,0);
            pitch=6;
            Confirm(Station.AtGate(player.position)&&!Home(player.position),"Parc vers porte P"+profile);
        }

        IEnumerator WalkUpstairs(Vector3 goal)
        {
            yield return WalkTo(Station.Landing.x,Station.Landing.z);
            Confirm(Home(player.position)&&SafePoint(player.position),"Montée au palier de P"+profile);
            yield return WalkTo(Station.Landing.x,goal.z);
            yield return WalkTo(goal.x,goal.z);
            Confirm(Station.Upstairs(player.position)&&Distance(player.position,goal)<.14f,"Position dans le 12 de P"+profile);
        }

        IEnumerator CoopProof()
        {
            // Proof garde les autres scénarios sur la sauvegarde historique.
            classicFixture=false;
            int count=Arg("-four")?4:Arg("-three")?3:2;
            var desk=Station.At(-6.32f,Station.Height,-9.13f);
            var bedside=Station.Bedside;
            Vector3 Spot(int index)=>index switch {
                1=>Station.Seat,2=>desk,
                3=>Station.At(-4.18f,Station.Height,-9.11f),
                _=>Station.At(-3.04f,Station.Height,-9.11f)
            };
            bool Together()
            {
                if(!Running||active.Count!=count)return false;
                for(int i=1;i<=count;i++)
                {
                    var member=world.Person("local-"+i);
                    if(member==null||!Station.Upstairs(member.pos)||Vector3.Distance(member.pos,Spot(i))>.15f)return false;
                }
                return true;
            }
            if(Arg("-ruaHost"))
            {
                Begin(0);
                Confirm(InWorld&&world.loft&&Rooms.IsLoft&&Vector3.Distance(player.position,Station.Park)<.03f,
                    "Départ de l’hôte au parc");
                Confirm(!world.unlocked&&!Act("open")&&!SafePoint(desk),"Studio verrouillé depuis le parc");
                yield return ParkToGate();
                FindFocus();
                Confirm(focus=="open"&&Act("open")&&world.unlocked&&!Rooms.Door.gameObject.activeSelf,
                    "Déverrouillage sur le palier extérieur");
                yield return WalkUpstairs(desk);
                Confirm(Act("org",2,1,0,"Equipe Azur"),"Création");
                Warp(TabletSpot,270);
                Confirm(Act("renovate",782,0),"Finitions de l’hôte à la tablette");
                Warp(desk,180);
                Confirm(Act("cash",25),"Dépôt");
                Confirm(Act("sit")&&Self.seated&&Vector3.Distance(me.pos,Station.Seat)<.03f,
                    "Siège occupé avant l’arrivée des invités");
                LaunchHost();Confirm(party.Hosting,"Serveur");
                Debug.Log("RUA_NET_READY");
                yield return WaitUntilProof(()=>active.Count==count,"Arrivée à "+count);
                Confirm(world.people.Count==count&&world.Valid(),"Un personnage distinct par profil connecté");
                yield return WaitUntilProof(Together,"Les "+count+" profils réunis à l’étage chez l’hôte");
                Debug.Log("RUA_ASCENT_OK players="+count+" profil=1");
                yield return WaitUntilProof(()=>world.table==20,"Retrait invité");
                Confirm(Station.Upstairs(world.Person("local-2").pos)&&ReachDesk(world.Person("local-2"))&&
                    Self.seated&&!Here("local-2").seated,"Retrait à l’étage et siège toujours réservé");
                Confirm(!Act("rights",Member.Funds,text:"local-2"),"La table ne gère plus les droits");
                Confirm(Act("sit")&&!Self.seated&&Vector3.Distance(player.position,Station.Stand)<.03f,
                    "L’hôte libère la chaise du studio");
                Warp(TabletSpot,270);
                Confirm(Act("rights",Member.Funds,text:"local-2") && !world.Person("local-2").Allows(Member.Funds)
                    && world.Person("local-2").Allows(Member.Branding),"Droits indépendants");
                Confirm(Act("rights",Member.Funds,text:"local-2") && Act("rights",text:"local-2"),"Restriction activée");
                yield return WaitUntilProof(()=>guestHands.TryGetValue("local-2",out var hand)&&hand.body&&hand.body.enabled&&
                    hand.mesh.sharedMesh==heldAssets.items[1]&&hand.mesh.transform.parent==guests["local-2"].RightWrist&&
                    hand.body.renderingLayerMask==1u,
                    "La caisse de P2 est visible depuis l’hôte");
                yield return WaitUntilProof(()=>!guestHands["local-2"].body.enabled,"P2 change de poche et libère sa main");
                Debug.Log("RUA_HAND_COOP_OK");
                yield return WaitUntilProof(()=>Here("local-2")==null,"Départ du membre");
                Confirm(!shopping.ContainsKey("local-2")&&world.people.Count==count,"Comptoir fermé, profil conservé");
                yield return WaitUntilProof(()=>Here("local-2")!=null,"Reconnexion du membre");
                Confirm(world.Person("local-2").cash==0 && !world.Person("local-2").canManage && world.table==20 &&
                    world.items.Count==1 && world.items[0].holder=="local-2","État invité conservé");
                // Le premier instantané peut encore décrire le comptoir. L'hôte doit
                // recevoir la nouvelle position avant de donner le signal du coucher.
                yield return WaitUntilProof(()=>Vector3.Distance(world.Person("local-2").pos,Station.Park)<.03f,
                    "Retour de l’invité au parc confirmé par l’hôte");
                Confirm(active.Count==count&&world.people.Count==count&&world.At("local-2",0)?.kind==1&&
                    world.Valid(),"Aucun doublon de membre ni d’objet après reconnexion");
                world.minute=1325;
                Warp(bedside,180);
                Confirm(Act("bed",1)&&Self.asleep,"Quorum à deux");
                yield return WaitUntilProof(()=>world.day==2&&world.ShopOpen,"Réveil simultané");
                Confirm(world.slept&&!Self.asleep&&Station.Upstairs(world.Person("local-2").pos),
                    "Les deux dormeurs ont rejoint le studio");
                yield return new WaitForSecondsRealtime(.8f);
                Confirm(Save(false)&&storage.Load(slot).table==20&&storage.Load(slot).interior==782,"Persistance hôte");
                Confirm(storage.Load(slot).loft&&storage.Load(slot).people.Count==count,"Studio et effectif sauvegardés");
                storage.Export(world);
                var copy=storage.Import();
                Confirm(copy>0,"Copie exportée puis importée");
                QuitWorld();
                profile=2;Begin(copy);
                Confirm(Running&&copy>0&&slot==copy&&world.interior==782&&me.id=="local-2"&&world.owner=="local-1"&&me.cash==0&&
                    world.table==20&&world.At(identity,0)?.kind==1&&!me.canManage,"Inversion hôte sans transfert du patron");
                ConfirmStudioArrival(2);
                yield return PassWorld(true);
            }
            else
            {
                guestIndex=Arg("-p4")?4:Arg("-p3")?3:2;
                Connect();
                yield return WaitUntilProof(()=>Running&&world.org=="Equipe Azur","Identité commune");
                yield return WaitUntilProof(()=>active.Count==count,"Membres en ligne");
                Confirm(world.interior==782,"Appartement partagé à l’arrivée");
                ConfirmStudioArrival(guestIndex);
                Confirm(party.Visiting&&world.people.Count==count&&Here("local-1")?.seated==true&&
                    Vector3.Distance(world.Person("local-1").pos,Station.Seat)<.03f,"Siège de l’hôte visible à l’arrivée");
                Confirm(me.cash==0&&me.canManage&&world.unlocked&&profile==guestIndex,"Nouveau membre et profil de cette fenêtre");
                yield return ParkToGate();
                if(guestIndex==2)
                {
                    // Même X/Z que la table. Vérifier la portée à travers la dalle.
                    Warp(V(desk.x,.025f,desk.z),180);
                    Confirm(SafePoint(player.position)&&!Home(player.position)&&Act("cash",-5),"Demande depuis le quai");
                    yield return WaitUntilProof(()=>!Waiting("cash"),"Réponse au retrait depuis le quai");
                    Confirm(toastError&&me.cash==0&&world.table==25,"Retrait depuis le rez-de-chaussée refusé");
                    Warp(Station.Approach,0);
                }
                yield return WalkUpstairs(Spot(guestIndex));
                yield return WaitUntilProof(Together,"Positions des "+count+" profils reçues par P"+guestIndex);
                Debug.Log("RUA_ASCENT_OK players="+count+" profil="+guestIndex);
                if(guestIndex>2)
                {
                    yield return WaitUntilProof(()=>Running&&world.day==2&&world.ShopOpen,"Réveil sans coucher");
                    Confirm(me.cash==0&&me.canManage&&!Self.asleep&&world.table==20&&world.items.Count==1&&
                        Station.Upstairs(me.pos)&&Distance(me.pos,Spot(guestIndex))<.14f,"Invité resté au studio pendant la nuit");
                    Confirm(world.slept&&world.loft&&world.interior==782&&world.people.Count==count&&
                        world.At("local-2",0)?.kind==1&&world.At(identity,0)==null,"Panier et réveil vus par P"+guestIndex);
                    Debug.Log("RUA_STUDIO_COOP_OK players="+count+" profil="+guestIndex);
                    Debug.Log("RUA_NET_OK");
                    Application.Quit();
                    yield break;
                }
                Confirm(Act("sit"),"Demande du siège occupé");
                yield return WaitUntilProof(()=>!Waiting("sit"),"Réponse au second occupant");
                Confirm(toastError&&toast=="Siège indisponible"&&!Self.seated&&Here("local-1").seated,"Une seule personne assise");
                Confirm(Act("cash",-5),"Retrait de l’invité demandé à la table");
                yield return WaitUntilProof(()=>me.cash==5&&!me.canManage,"Droits mis à jour");
                Confirm(!Waiting("cash")&&!me.Allows(Member.Funds)&&!me.Allows(Member.Furniture),
                    "Révocation des droits reçue");
                Confirm(Act("cash",-5),"Nouvelle demande après révocation");
                yield return WaitUntilProof(()=>!Waiting("cash"),"Réponse au retrait sans autorisation");
                Confirm(me.cash==5&&world.table==20,"Retrait non autorisé refusé");
                Confirm(toastError&&toast=="Retrait désactivé par le patron","Motif du refus de retrait");
                Warp(TabletSpot,270);
                Confirm(Act("renovate",2,782),"Essai sans permission de mobilier");
                yield return WaitUntilProof(()=>!Waiting("renovate"),"Réponse décoration");
                Confirm(world.interior==782&&toastError,"Rénovation interdite à l’invité");
                Confirm(toast=="Aménagement non autorisé"&&shownFinish==782,"Finitions visibles inchangées");
                Warp(V(6,0,8.48f),0);FindFocus();Use();
                yield return WaitUntilProof(()=>page==Page.Shop,"Arrivée rapide au vendeur");
                Confirm(shopIndex==0&&!delivering&&basket[1]==0,"Panier F-Market vide");
                ChangeBasketItem(1,1);
                PayBasket();
                int ticket=edition;
                Confirm(CheckoutBusy&&basket[1]==1,"Commande en attente de l’hôte");
                PayBasket();
                Confirm(edition==ticket,"Deuxième paiement bloqué pendant la commande");
                yield return WaitUntilProof(()=>me.cash==0&&world.At(identity,0)?.kind==1,"Achat invité");
                Confirm(!CheckoutBusy&&basket[1]==0&&world.items.Count==1&&world.table==20,"Paiement unique confirmé");
                int crate=world.At(identity,0).id;
                To(Page.None);
                selection=0;
                yield return WaitUntilProof(()=>!Waiting("leave")&&Self.pocket==1,"Sortie du comptoir et objet en main confirmés");
                selection=1;
                yield return WaitUntilProof(()=>Self.pocket==0,"Poche vide confirmée par l’hôte");
                selection=0;
                QuitWorld();yield return new WaitForSecondsRealtime(.55f);
                Connect();yield return WaitUntilProof(()=>Running&&world.Night,"Reconnexion invité");
                ConfirmStudioArrival(2);
                Confirm(me.cash==0&&!me.canManage&&world.At(identity,0)?.kind==1,"Personnage restauré");
                Confirm(world.At(identity,0).id==crate&&world.items.Count==1&&world.people.Count==count&&
                    active.Count==count&&Here("local-1").asleep,"Même caisse et premier dormeur en attente");
                Warp(Station.Bedside+Vector3.left*.68f,180);
                Confirm(Act("bed",1),"Demande du deuxième dormeur");
                yield return WaitUntilProof(()=>world.day==2&&world.ShopOpen&&!Self.asleep,"Réveil invité");
                Confirm(!Waiting("bed")&&world.slept&&world.interior==782,"Coucher confirmé par l’hôte");
                yield return PassWorld(false);
            }
            Debug.Log("RUA_STUDIO_COOP_OK players="+count+" role="+(Arg("-ruaHost")?"hote":"invite"));
            Debug.Log("RUA_NET_OK");
            Application.Quit();
        }

        void CheckMarketAlpha()
        {
            var original=RenderTexture.active;
            var t=new Texture2D(8,8,TextureFormat.RGBA32,false);
            try
            {
                var sign=Rooms.ShopIdentity.logo;
                RenderTexture.active=sign;
                float Coverage(int x,int y)
                {
                    t.ReadPixels(new Rect(x,y,8,8),0,0,false);
                    return t.GetPixel(4,4).a;
                }
                Confirm(Coverage(18,19)<.01f && Coverage(984,987)<.01f && Coverage(465,527)<.01f && Coverage(365,512)>.99f &&
                    Coverage(736,773)>.99f && Coverage(736,251)<.01f, "F-Market • fond transparent, motif opaque et à l’endroit");
            }
            finally { RenderTexture.active=original;Destroy(t); }
        }
        IEnumerator Proof()
        {
            Directory.CreateDirectory(proofDir);
            yield return new WaitForSecondsRealtime(2.5f);
            if(Arg("-ruaVrac") && (Arg("-ruaHost")||Arg("-ruaClient"))){yield return DrumPair();Application.Quit();yield break;}
            if(Arg("-ruaSerres")){yield return CollectionProof();Application.Quit();yield break;}
            if(Arg("-ruaFut")){yield return DrumProof();Application.Quit();yield break;}
            if(Arg("-ruaVille")){yield return CityProof();Application.Quit();yield break;}
            if(Arg("-ruaArt")){yield return ArtReview();yield break;}
            if(Arg("-ruaStation"))
            {
                yield return StationProof();
                Application.Quit();
                yield break;
            }
            if(Arg("-ruaCycle")){yield return Endurance();yield break;}
            if(Arg("-ruaBench")){yield return Bench();yield break;}
            if(Arg("-ruaHost")||Arg("-ruaClient")){ yield return CoopProof(); yield break; }
            classicFixture=true;
            yield return Shot("00-accueil");
            CheckMarketAlpha();
            yield return InterfaceProof();
            clean=true;
            yield return Shot("01-cles");
            Act("open");
            Warp(V(-8,0,-4.9f),53);pitch=-4;
            yield return Shot("02-marche");
            Warp(V(6,.01f,.36f),0);pitch=-8;
            yield return Shot("43-facade");
            Warp(V(11.81f,.01f,4.45f),-80);pitch=-22;
            yield return Shot("44-potence");
            Warp(V(-8,0,-1.2f),-62);pitch=-6;
            yield return Shot("03-rue");
            Warp(V(-6,.02f,1.1f),0);pitch=-2;
            yield return Shot("25-patisserie");
            Warp(V(1,.02f,1.4f),90);pitch=5;
            lastWalk=5.85f;yield return new WaitForSecondsRealtime(.63f);
            yield return Shot("26-course");
            lastWalk=0;
            Warp(V(6,0,7.04f),0);pitch=3;
            yield return Shot("04-interieur");
            Warp(V(6,0,9.5f),0);pitch=6;
            yield return Shot("05-vendeur");
            Warp(V(-5.8f,0,-6.88f),-124);pitch=11;
            yield return Shot("06-appart");
            Warp(V(-7.23f,0,-8.5f),-82);pitch=25;
            yield return Shot("22-table");
            avatar.Reach();yield return new WaitForSecondsRealtime(.15f);
            yield return Shot("27-main");
            Warp(V(-7.3f,0,-11),-130);pitch=16;
            yield return Shot("07-lit");
            Warp(V(-8.87f,0,-11.03f),-109);pitch=7;
            yield return Shot("23-pateres");
            Warp(V(-10.13f,.02f,-11.55f),270);FindFocus();Use();
            Confirm(page==Page.Style,"Vestiaire accessible");
            clean=false;notice=0;
            yield return Shot("28-tenue");
            for(int i=0;i<6;i++)fitting=Wardrobe.Cycle(fitting,i,i+2);
            fittingYaw=20;
            yield return Shot("29-tenue");
            yield return Tap(width-186,468);
            Confirm(page==Page.None&&me.look==fitting,"Tenue choisie");
            int chosen=fitting,roomSlot=slot;
            To(Page.None);QuitWorld();Begin(roomSlot);
            Confirm(me.look==chosen && avatar.Look==chosen,"Tenue rechargée");
            clean=true;
            Warp(V(-6,0,-3.35f),135);pitch=10;screenView=2;
            yield return Shot("08-personnage");
            crouched=true;
            yield return Shot("32-accroupi");crouched=false;
            screenView=1;
            yield return Shot("33-dos");
            world.minute=1324;screenView=0;
            Warp(V(-9,0,-2),55);pitch=-3;
            yield return Shot("09-nuit");
            Warp(V(6,0,2.51f),0);pitch=-6;
            yield return Shot("24-fermeture");
            world.minute=11*60;
            Warp(V(-22,.02f,-1.5f),57);pitch=0;
            yield return Shot("10-quai");
            clean=false;notice=0;
            FindFocus();
            yield return Shot("11-hud");
            To(Page.Inventory);
            yield return Shot("12-inventaire");
            To(Page.None);
            To(Page.Phone);yield return Shot("18-telephone");
            yield return Tap(X-66,Y+295);
            Confirm(app==1,"Quêtes du mobile");
            yield return Shot("36-quetes");
            yield return Tap(X,Y+295);
            Confirm(app==2,"Messages du mobile");
            yield return Shot("37-messages");
            yield return Tap(X+66,Y+295);
            Confirm(app==3,"Contacts du mobile");
            yield return Shot("38-contacts");
            yield return Tap(X+131,Y+295);
            Confirm(app==4,"Catalogue sur le mobile");
            yield return Shot("39-produits");
            yield return Tap(X,Y+208);
            Confirm(destination==2&&app==0,"Guidage vers F-Market");
            yield return Shot("40-guidage");
            To(Page.Pause);yield return Shot("19-pause");
            To(Page.Guide);yield return Shot("20-commandes");
            To(Page.None);
            yield return RouteProof();
            yield return RefusalProof();
            yield return ArchiveProof();
            yield return DecorProof();
            yield return StationProof();
            Debug.Log("RUA_CAPTURE_OK");
            Application.Quit();
        }
    }
}
