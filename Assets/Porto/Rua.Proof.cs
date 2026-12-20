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
            Use();yield return null;
            Confirm(page==Page.Rack,"Accès au contenu");
            yield return Shot("49-etagere");
            yield return Tap(width-127,263);
            Confirm(box.slot>=0 && box.support==0,"Retrait depuis l’étagère");
            yield return Tap(width-127,263);
            Confirm(box.slot==-1 && box.support==rack.id,"Rangement depuis le sac");
            int previous=rack.change;
            yield return Tap(width-127,263,()=>Confirm(Act("take",box.id),"Retrait concurrent simulé"));
            Confirm(box.slot>=0,"Pas de dépôt involontaire au relâchement");
            yield return Tap(width-127,263);
            Confirm(box.support==rack.id && rack.change!=previous,"Caisse revenue à sa place");
            Confirm(!Act("relocate",rack.id,0,previous,point:rack.pos,angle:90),"Refus du déplacement périmé");notice=0;
            Vector3 before=rack.pos,stored=box.pos;
            yield return Tap(width-127,420);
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
            yield return Tap(X+232,Y-144);
            yield return Tap(X+232,Y-144);
            Confirm(world.items.Count==1&&me.cash==70,"Double clic à la caisse");
            notice=0;
            yield return Shot("13-catalogue");
            world.minute=1320;
            yield return Tap(X+232,Y-82);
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
        IEnumerator PassWorld(bool originalHost)
        {
            var args=Environment.GetCommandLineArgs();
            int i=Array.IndexOf(args,"-transfer");
            if(i<0 || i+1>=args.Length || !Guid.TryParseExact(args[i+1],"N",out var id)) yield break;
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
                Confirm(me.id=="local-1"&&me.cash==75&&world.owner==identity&&world.table==20&&
                    world.At(identity,0)==null&&world.At("local-2",0)?.kind==1,"Personnages séparés après inversion");
                Warp(V(-7.25f,.02f,-8.45f),270);
                Act("rights",Member.Funds,text:"local-2");
                yield return WaitUntilProof(()=>world.table==15&&world.Person("local-2").cash==5,"Droit transmis au nouvel hôte");
                Confirm(!world.Person("local-2").Allows(Member.Furniture),"Autres droits conservés");
                Confirm(storage.Load(1)?.table==20,"Ancien monde intact");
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
                Warp(V(-7.25f,.02f,-8.45f),270);
                Confirm(!Act("cash",-5),"Héberger ne donne pas les droits du patron");
                LaunchHost();
                Confirm(party.Hosting,"Nouvel hôte en écoute");
                File.WriteAllText(ready,"1");
                yield return WaitUntilProof(()=>active.Count==2 && me.Allows(Member.Funds),"Retour du patron et droit partiel");
                Confirm(Act("cash",-5)&&me.cash==5&&!me.Allows(Member.Furniture),"Retrait autorisé dans la copie");
                yield return WaitUntilProof(()=>File.Exists(Path.Combine(dir,"vu")),"Contrôle de la copie");
                Confirm(Save(false)&&storage.Load(slot)?.table==15,"Copie indépendante sauvegardée");
            }
            Debug.Log("RUA_TRANSFER_OK");
        }

        IEnumerator CoopProof()
        {
            int count=Arg("-four")?4:Arg("-three")?3:2;
            if(Arg("-ruaHost"))
            {
                Begin(0);
                Act("open");
                Warp(V(-7.16f,.05f,-8.38f),270);
                Confirm(Act("org",2,1,0,"Equipe Azur"),"Création");
                Confirm(Act("renovate",782,0),"Finitions de l’hôte");
                Confirm(Act("cash",25),"Dépôt");
                LaunchHost();Confirm(party.Hosting,"Serveur");
                Debug.Log("RUA_NET_READY");
                yield return WaitUntilProof(()=>active.Count==count,"Arrivée à "+count);
                yield return WaitUntilProof(()=>world.table==20,"Retrait invité");
                Confirm(Act("rights",Member.Funds,text:"local-2") && !world.Person("local-2").Allows(Member.Funds)
                    && world.Person("local-2").Allows(Member.Branding),"Droits indépendants");
                Confirm(Act("rights",Member.Funds,text:"local-2") && Act("rights",text:"local-2"),"Restriction activée");
                yield return WaitUntilProof(()=>Here("local-2")==null,"Départ du membre");
                yield return WaitUntilProof(()=>Here("local-2")!=null,"Reconnexion du membre");
                Confirm(world.Person("local-2").cash==0 && !world.Person("local-2").canManage && world.table==20 &&
                    world.items.Count==1 && world.items[0].holder=="local-2","État invité conservé");
                world.minute=1325;
                Warp(V(-7.21f,.03f,-12.1f),265);
                Confirm(Act("bed",1)&&Self.asleep,"Quorum à deux");
                yield return WaitUntilProof(()=>world.day==2&&world.ShopOpen,"Réveil simultané");
                yield return new WaitForSecondsRealtime(.8f);
                Confirm(Save(false)&&storage.Load(slot).table==20&&storage.Load(slot).interior==782,"Persistance hôte");
                storage.Export(world);
                var copy=storage.Import();
                QuitWorld();
                profile=2;Begin(copy);
                Confirm(Running&&copy>0&&slot==copy&&world.interior==782&&me.id=="local-2"&&world.owner=="local-1"&&me.cash==0&&
                    world.table==20&&world.At(identity,0)?.kind==1&&!me.canManage,"Inversion hôte sans transfert du patron");
                yield return PassWorld(true);
            }
            else
            {
                guestIndex=Arg("-p4")?4:Arg("-p3")?3:2;
                Connect();
                yield return WaitUntilProof(()=>Running&&world.org=="Equipe Azur","Identité commune");
                yield return WaitUntilProof(()=>active.Count==count,"Membres en ligne");
                Confirm(world.interior==782,"Appartement partagé à l’arrivée");
                if(guestIndex>2)
                {
                    yield return WaitUntilProof(()=>Running&&world.day==2&&world.ShopOpen,"Réveil sans coucher");
                    Confirm(me.cash==0&&me.canManage&&!Self.asleep&&world.table==20&&world.items.Count==1,"Profil spectateur");
                    Debug.Log("RUA_NET_OK");
                    Application.Quit();
                    yield break;
                }
                Confirm(me.cash==0&&me.canManage&&world.unlocked&&profile==guestIndex,"Nouveau membre et profil de cette fenêtre");
                Warp(V(-7.16f,.05f,-8.38f),270);
                yield return new WaitForSecondsRealtime(.35f);
                Act("cash",-5);
                yield return WaitUntilProof(()=>me.cash==5&&!me.canManage,"Droits mis à jour");
                Act("cash",-5);
                yield return new WaitForSecondsRealtime(.5f);
                Confirm(me.cash==5&&world.table==20,"Retrait non autorisé refusé");
                Confirm(Act("renovate",2,782),"Essai sans permission de mobilier");
                yield return WaitUntilProof(()=>!Waiting("renovate"),"Réponse décoration");
                Confirm(world.interior==782&&toastError,"Rénovation interdite à l’invité");
                Warp(V(6,0,8.48f),0);FindFocus();Use();
                yield return WaitUntilProof(()=>page==Page.Shop,"Arrivée rapide au vendeur");
                Act("buy",1);
                yield return WaitUntilProof(()=>me.cash==0&&world.At(identity,0)?.kind==1,"Achat invité");
                To(Page.None);
                QuitWorld();yield return new WaitForSecondsRealtime(.55f);
                Connect();yield return WaitUntilProof(()=>Running&&world.Night,"Reconnexion invité");
                Confirm(me.cash==0&&!me.canManage&&world.At(identity,0)?.kind==1,"Personnage restauré");
                Warp(V(-7.21f,.03f,-12.1f),265);
                yield return new WaitForSecondsRealtime(.3f);
                Act("bed",1);
                yield return WaitUntilProof(()=>world.day==2&&world.ShopOpen&&!Self.asleep,"Réveil invité");
                yield return PassWorld(false);
            }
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
            if(Arg("-ruaCycle")){yield return Endurance();yield break;}
            if(Arg("-ruaBench")){yield return Bench();yield break;}
            if(Arg("-ruaHost")||Arg("-ruaClient")){ yield return CoopProof(); yield break; }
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
            Debug.Log("RUA_CAPTURE_OK");
            Application.Quit();
        }
    }
}
