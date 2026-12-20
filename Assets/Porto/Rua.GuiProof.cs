using UnityEngine;
using System.Collections;

namespace Porto
{
    public sealed partial class Rua
    {
        // Automated on the isolated test player. No Windows input or movement of the user's cursor.
        Event pointer;
        Vector2 pointerPos;

        IEnumerator Tap(float x,float y,System.Action afterPress=null)
        {
            int limit=10;
            foreach(var action in new[]{EventType.MouseDown,EventType.MouseUp})
            {
                pointerPos=new Vector2(x*unit,y*unit);
                pointer=new Event{type=action,button=0,clickCount=1};
                while(pointer!=null && limit-->0) yield return null;
                Confirm(pointer==null,"Événement interface "+action);
                if(action==EventType.MouseDown)afterPress?.Invoke();
            }
            yield return null;
        }
        IEnumerator ArchiveProof()
        {
            if(Running)QuitWorld();
            To(Page.Worlds);
            int n=latest;
            Confirm(n>0 && slots[n-1].table==25,"Choix du monde à ranger");
            float row=Y-184+73*(n-1);
            notice=0;
            yield return Shot("45-mondes");
            yield return Tap(X+116,row);
            Confirm(page==Page.ArchiveConfirm && archiveSlot==n,"Confirmer avant archivage");
            yield return Shot("46-archiver");
            yield return Tap(X-162,Y+134);
            Confirm(page==Page.Worlds && storage.Exists(n),"L’annulation conserve le monde");
            yield return Tap(X+116,row);
            yield return Tap(X+108,Y+134);
            Confirm(page==Page.Worlds && !storage.Exists(n),"Place libérée");
            yield return Tap(X+50,Y-286);
            Confirm(page==Page.Archives && archiveList.Length==1,"Monde archivé");
            notice=0;
            yield return Shot("47-archives");
            yield return Tap(X+339,Y-128);
            Confirm(page==Page.Worlds && slots[n-1]!=null && storage.Archives().Length==1,"Restauration sans perte");
            yield return Tap(X+367,row);
            Confirm(InWorld && world.table==25 && me.cash==40 && world.items[1].support==world.items[0].id,"Rejouer après archivage");
            Debug.Log("RUA_ARCHIVE_OK");
        }
        IEnumerator DecorProof()
        {
            world.minute=870;screenView=0;notice=0;
            Warp(V(-7.24f,.04f,-8.45f),260);pitch=12;
            FindFocus();Use();
            Confirm(page==Page.Desk,"Table pour la rénovation");
            yield return Tap(width-214,496);
            Confirm(page==Page.Renovation,"Ouvrir la rénovation");
            yield return Shot("51-renovation");
            for(int row=0;row<5;row++)yield return Tap(width-72,187+row*65);
            Confirm(draftFinish==781&&world.interior==0,"Chaque finition est indépendante et privée");
            yield return Shot("52-apercu");
            Back();Confirm(world.interior==0&&shownFinish==0,"Retour sans travaux");
            BeginRenovation();
            for(int row=0;row<5;row++)yield return Tap(width-72,187+row*65);
            yield return Tap(width-207,536);
            Confirm(page==Page.Desk&&world.interior==781&&storage.Load(slot).interior==781,"Rénovation en mémoire et sur disque");
            Confirm(!Act("renovate",1,0)&&world.interior==781,"Ancien aperçu refusé");
            To(Page.None);notice=0;clean=true;
            Warp(V(-6,.04f,-5.4f),-21);pitch=-5;
            yield return Shot("53-jardin");
            yield return WalkTo(-6,4.8f);
            Warp(V(-6,.03f,7.9f),-88);pitch=-3;
            yield return Shot("59-fontaine");
            yield return WalkTo(-6,14);
            yield return WalkTo(-6,22.2f);
            Warp(V(-5.35f,.04f,19.4f),3);pitch=-5;
            yield return Shot("54-decorative");
            clean=false;
            yield return WalkTo(-5,25.08f);
            FindFocus();Use();
            Confirm(page==Page.Shop&&shopIndex==1&&!Act("buy",1),"Comptoir et séparation des catalogues");
            notice=0;
            yield return Tap(X-199,Y+246);
            Confirm(basket[6]==1 && me.cash==40,"Panier de Décorative");
            yield return Shot("55-objets");
            yield return Tap(X+477,Y+238);
            Confirm(me.cash==26&&world.At(identity,0)?.kind==6,"Achat du tube néon");
            To(Page.None);world.minute=1321;FindFocus();
            Confirm(focus==""&&!Act("shop",1),"Fermeture de Décorative");
            notice=0;clean=true;
            Warp(V(16.5f,.03f,0),90);pitch=-9;
            yield return Shot("56-fete");
            world.minute=1060;
            Warp(V(-20,.02f,4.8f),-52);pitch=-7;
            yield return Shot("57-blocs");
            Warp(V(-14.6f,.03f,10.9f),-56);pitch=-7;
            yield return Shot("60-kiosque");
            Warp(V(-5,.02f,20),90);pitch=-5;
            yield return Shot("58-demeures");
            Warp(V(-18,.02f,3.2f),198);pitch=-9;
            yield return Shot("61-residentiel");
            Warp(V(-6,.02f,-5.4f),-21);pitch=-5;
            world.minute=1242;
            yield return Shot("62-crepuscule");
            Warp(V(-4.4f,.02f,-8.48f),145);pitch=20;
            var tube=world.At(identity,0);
            Confirm(Act("place",tube.id,point:V(-4.5f,0,-11.5f)),"Décoration posée");
            int oldSlot=slot;
            QuitWorld();Begin(oldSlot);
            Confirm(world.interior==781&&world.items.Exists(i=>i.kind==6&&i.slot==Furnishing.Placed)&&me.cash==26,"Décoration et travaux après reprise");
            Debug.Log("RUA_DECOR_OK");
        }

        IEnumerator InterfaceProof()
        {
            yield return Tap(219,Y+130);
            Confirm(page==Page.Options,"Clic sur Options");
            yield return Shot("16-options");
            yield return Tap(346,301);
            Confirm(!useContacts && detail==4,"Réglage personnalisé");
            yield return Tap(340,177);
            Confirm(useContacts && detail==2,"Préréglage Beau");
            yield return Tap(370,125);
            Confirm(settingsTab==3,"Son");
            yield return Shot("64-son");
            yield return Tap(445,125);
            Confirm(settingsTab==4,"Touches");
            yield return Shot("65-touches");
            yield return Tap(160,125);
            Confirm(settingsTab==1,"Affichage");
            yield return Tap(313,259);
            yield return Shot("67-affichage");
            Confirm(fov>95,"Augmenter le champ de vision · "+fov);
            yield return Tap(75,125);
            Confirm(settingsTab==0,"Jeu");
            yield return Shot("63-jeu");
            yield return Tap(350,295);
            Confirm(!markers,"Repères désactivés");
            yield return Tap(width-115,height-53);
            markers=true;fov=72;LoadUserSettings();
            Confirm(page==Page.Home&&!markers&&fov>95,"Préférences conservées après lecture");
            markers=true;fov=72;OptionsSave();
            yield return Tap(210,Y+186);
            Confirm(page==Page.Credits,"Crédits");
            Back();
            yield return Tap(215,Y+38);
            Confirm(page==Page.Worlds,"Clic sur Mes mondes");
            yield return Shot("17-mondes");
            yield return Tap(X+426,Y-305);
            Confirm(page==Page.Home,"Retour au menu");
            yield return Tap(215,Y);
            Confirm(Running&&InWorld,"Nouvelle partie depuis le menu");
            Back();yield return Shot("68-pause");
            yield return Tap(205,289);
            Confirm(page==Page.Options,"Options en partie");
            yield return Shot("66-parametres");
            yield return Tap(160,125);
            yield return Tap(316,259);
            Confirm(cam.fieldOfView>95,"Champ de vision en direct");
            Back();
            yield return null;
            Confirm(page==Page.Pause&&fov==72,"Annuler restaure la caméra");
            Back();
        }
    }
}
