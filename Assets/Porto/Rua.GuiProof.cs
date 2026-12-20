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
        IEnumerator InterfaceProof()
        {
            yield return Tap(219,Y+130);
            Confirm(page==Page.Options,"Clic sur Options");
            yield return Shot("16-options");
            yield return Tap(X-225,Y+91);
            Confirm(!markers,"Repères désactivés");
            yield return Tap(X+114,Y+231);
            markers=true;LoadUserSettings();
            Confirm(page==Page.Home&&!markers,"Préférence conservée après lecture");
            markers=true;OptionsSave();
            yield return Tap(215,Y+38);
            Confirm(page==Page.Worlds,"Clic sur Mes mondes");
            yield return Shot("17-mondes");
            yield return Tap(X+426,Y-305);
            Confirm(page==Page.Home,"Retour au menu");
            yield return Tap(215,Y);
            Confirm(Running&&InWorld,"Nouvelle partie depuis le menu");
        }
    }
}
