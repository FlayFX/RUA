using UnityEngine;
using System.Collections;

namespace Porto
{
    public sealed partial class Rua
    {
        // Automated on the isolated test player. No Windows input or movement of the user's cursor.
        Event pointer;
        Vector2 pointerPos;

        IEnumerator Tap(float x,float y)
        {
            int limit=10;
            foreach(var action in new[]{EventType.MouseDown,EventType.MouseUp})
            {
                pointerPos=new Vector2(x*unit,y*unit);
                pointer=new Event{type=action,button=0,clickCount=1};
                while(pointer!=null && limit-->0) yield return null;
                Confirm(pointer==null,"Événement interface "+action);
            }
            yield return null;
        }
        IEnumerator InterfaceProof()
        {
            yield return Tap(219,Y-31+220);
            Confirm(page==Page.Options,"Clic sur Options");
            yield return Shot("16-options");
            yield return Tap(X-225,Y+91);
            Confirm(!markers,"Repères désactivés");
            yield return Tap(X+250,Y+275);
            markers=true;LoadUserSettings();
            Confirm(page==Page.Home&&!markers,"Préférence conservée après lecture");
            markers=true;OptionsSave();
            yield return Tap(250,Y-31+97);
            Confirm(page==Page.Worlds,"Clic sur Mes mondes");
            yield return Shot("17-mondes");
            yield return Tap(X+356,Y-294);
            Confirm(page==Page.Home,"Retour au menu");
            yield return Tap(215,Y);
            Confirm(Running&&InWorld,"Nouvelle partie depuis le menu");
        }
    }
}
