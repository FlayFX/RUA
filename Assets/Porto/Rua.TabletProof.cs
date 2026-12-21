using System.Collections;
using UnityEngine;

namespace Porto
{
    public sealed partial class Rua
    {
        static Vector3 TabletSpot=>Station.At(Station.West+1.09f,Station.Height,Station.TabletZ);

        IEnumerator TabletProof()
        {
            int before=me.cash;
            yield return Tap(X-347,Y+10);
            Confirm(world.table==5&&me.cash==before-5,"Dépôt à la table");
            yield return Shot("studio-caisse");
            yield return Tap(X-347,Y+57);
            Confirm(world.table==0&&me.cash==before,"Retrait à la table");
            Confirm(!Act("renovate",1,0)&&!Act("org",1,0,1,"Refus")&&world.org=="Les Combles",
                "Pas de rénovation ni de modification depuis le bureau");
            yield return Tap(X+297,Y+170);
            Confirm(page==Page.None,"Quitter le bureau");
            var high=Station.At(Station.West+.33f,Station.Height,Station.TabletZ);
            Confirm(world.Fits(3,high,0,0)&&!world.KeepsAccess(3,high,0,0)&&
                world.Fits(1,high,0,0)&&world.KeepsAccess(1,high,0,0),
                "Protection de l’écran sans condamner le sol ni une ancienne pose");
            float aisle=Station.Landing.z-.12f;
            yield return WalkTo(player.position.x,aisle);
            yield return WalkTo(TabletSpot.x,aisle);
            Confirm(ReachTablet(me),"Écran accessible depuis le seuil");
            yield return WalkTo(TabletSpot.x,TabletSpot.z);
            player.forward=Vector3.left;pitch=6;notice=0;
            yield return null;
            yield return null;
            FindFocus();
            Confirm(focus=="tablet","Interaction murale en arrivant à pied · "+focus);
            yield return Shot("studio-tablette-mur");
            Use();
            Confirm(page==Page.Tablet&&!Act("cash",5)&&!Act("sit")&&world.table==0,
                "Pas d’espèces ni d’assise à la tablette");
            notice=0;
            yield return Shot("studio-tablette");
            yield return Tap(X-258,Y+22);
            Confirm(page==Page.Members,"Consulter les membres");
            Back();
            Confirm(page==Page.Tablet,"Retour des permissions");
            yield return Tap(X-258,Y-80);
            Confirm(page==Page.Org&&!creating&&orgDraft==world.org,"Accès à l’identité");
            yield return Tap(100,520);
            Confirm(page==Page.Tablet,"Annuler l’édition");
            yield return Tap(X-258,Y-80);
            yield return Tap(356,520);
            Confirm(page==Page.Tablet&&world.org=="Les Combles","Confirmer l’identité");
            yield return Tap(X-258,Y+124);
            Confirm(page==Page.Renovation,"Aménagement depuis la tablette");
            Back();
            Confirm(page==Page.Tablet,"Annuler les travaux");
            yield return Tap(X-258,Y+124);
            Confirm(page==Page.Renovation,"Ouvrir à nouveau les travaux");
            Debug.Log("RUA_TABLET_OK");
        }
    }
}
