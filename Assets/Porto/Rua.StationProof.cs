using System.Collections;
using UnityEngine;

namespace Porto
{
    public sealed partial class Rua
    {
        // Même accélération, saut, freinage et contrôleur que les commandes du clavier.
        void ProveStairs()
        {
            foreach(int hz in new[]{30,60,120})
            {
                float dt=1f/hz;
                void Steps(float speed,float seconds,bool jump=false)
                {
                    int n=Mathf.RoundToInt(seconds*hz);
                    for(int i=0;i<n;i++)MovePlayer(dt,Vector3.forward*speed,jump&&i==0);
                }
                Warp(Station.Approach,0);
                wish=Vector3.zero;
                Steps(0,.15f);
                Steps(5.9f,2.4f);
                Steps(0,.27f);
                Confirm(Home(player.position)&&Distance(player.position,Station.Landing)<.32f,
                    "Montée en courant à "+hz+" Hz "+player.position);
                Steps(-5.9f,2.4f);
                Steps(0,.55f);
                Confirm(Station.AtGate(player.position)&&player.position.y<.1f,
                    "Descente en courant à "+hz+" Hz "+player.position);
                Warp(Station.At(-6,4.23f,-8.56f),180);
                Steps(0,.17f);
                float peak=player.position.y;
                for(int i=0;i<hz/2;i++)
                {
                    MovePlayer(dt,Vector3.zero,i==0);
                    peak=Mathf.Max(peak,player.position.y);
                }
                Confirm(peak>4.72f&&peak+1.64f<6.72f,
                    "Saut sous la poutre à "+hz+" Hz · sommet "+peak);
                Steps(0,.72f);
                Confirm(motor.isGrounded&&Home(player.position),"Retour au sol du studio");
            }
        }

        void ProveCart()
        {
            var sample=new World{title="Paniers",loft=true};
            var buyer=sample.Join("test");
            int start=sample.next;
            foreach(string cart in new[]{"1,0,0,0,0,1,0,0,0,0","0,0,0,0,0,0,0,0,0,0",
                "1,0,0,0,2,0,0,0,0,0","1,1","0,-1,0,0,0,0,0,0,0,0"})
                Confirm(sample.Checkout(buyer,0,cart,false)!=null&&sample.next==start&&buyer.cash==100&&sample.items.Count==0,
                    "Panier refusé sans débit partiel");
            buyer.cash=500;
            string lot="0,35,0,0,1,0,0,0,0,0";
            Confirm(sample.Checkout(buyer,0,lot,false)!=null&&sample.items.Count==0&&buyer.cash==500,
                "Refus d’une commande trop volumineuse");
            Confirm(sample.Checkout(buyer,0,lot,true)==null&&sample.items.Count==36&&buyer.cash==280
                &&sample.items.TrueForAll(i=>i.slot==Furnishing.Delivery)&&sample.Valid(),
                "Livraison complète des 36 articles");
        }

        IEnumerator StationProof()
        {
            ProveCart();
            classicFixture=false;
            if(Running){To(Page.None);QuitWorld();}
            Begin(0);
            Confirm(Running&&world.loft&&Rooms.IsLoft&&Distance(player.position,Station.Park)<.03f,"Départ au jardin");
            Confirm(!world.unlocked&&!Act("open")&&!SafePoint(Station.Seat),"Le parc et le studio sont séparés");
            clean=false;notice=0;pitch=2;
            world.minute=970;
            yield return Shot("70-parc");
            yield return WalkTo(-6,-1.4f);
            player.eulerAngles=V(0,211,0);pitch=-9;
            yield return Shot("71-ruelle");
            yield return WalkTo(-6,-4.7f);
            yield return WalkTo(-9.32f,-4.7f);
            yield return WalkTo(-9.32f,-15.26f);
            clean=true;pitch=-12;player.eulerAngles=V(0,215,0);
            yield return Shot("72-gare");
            yield return WalkTo(-9.32f,-18);
            yield return WalkTo(-17,-18);
            player.eulerAngles=V(0,164,0);pitch=-9;
            yield return Shot("73-hangar");
            yield return WalkTo(-17,-23.13f);
            clean=false;player.eulerAngles=V(0,150,0);pitch=0;
            yield return Shot("74-quai");
            yield return WalkTo(-17,-31.86f);
            yield return WalkTo(-18.47f,-31.86f);
            player.eulerAngles=Vector3.zero;pitch=6;
            FindFocus();
            Confirm(focus=="open"&&!Home(player.position),"Porte au fond du quai");
            yield return Shot("75-porte");
            for(int j=0;j<15;j++)motor.Move(V(0,-.031f,.09f));
            Confirm(player.position.z<-31&&Rooms.Door.gameObject.activeSelf,"Escalier verrouillé");
            yield return WalkTo(-18.47f,-31.86f);
            player.eulerAngles=Vector3.zero;
            FindFocus();Use();yield return null;
            Confirm(world.unlocked&&!Rooms.Door.gameObject.activeSelf,"Studio récupéré");
            pitch=-35;notice=0;
            yield return WalkTo(-18.47f,-30.15f);
            yield return Shot("76-escalier");
            yield return WalkTo(-18.47f,-25.31f);
            Confirm(Home(player.position)&&SafePoint(player.position),"Palier à 4,20 m "+player.position);
            pitch=4;clean=true;
            yield return WalkTo(-17.41f,-25.31f);
            player.eulerAngles=V(0,113,0);
            yield return Shot("77-studio");
            yield return WalkTo(-15.32f,-25.13f);
            player.eulerAngles=V(0,174,0);pitch=-23;
            yield return Shot("78-charpente");
            // Vues de référence sur les matériaux de départ, avant rénovation.
            var viewPosition=player.position;
            Warp(Station.At(-6.32f,4.22f,-10.91f),228);pitch=32;
            yield return Shot("84-literie");
            Warp(Station.At(-5.12f,4.22f,-9.04f),331);pitch=14;
            yield return Shot("85-cuisine");
            Warp(Station.At(-4.43f,4.22f,-10.74f),293);pitch=31;
            yield return Shot("86-bureau");
            Warp(Station.At(-3.01f,4.22f,-8.42f),90);pitch=38;
            for(int k=0;k<16;k++)motor.Move(V(.08f,-.01f,0));
            Confirm(player.position.x < -11.33f, "Collision du radiateur près de la fenêtre");
            Warp(Station.At(-3.11f,4.22f,-7.77f),217);pitch=9;
            var beforeNight=world.minute;
            world.minute=1370;
            yield return Shot("87-nuit-studio");
            world.minute=beforeNight;
            Warp(viewPosition,174);
            pitch=31;FindFocus();
            Confirm(focus=="desk","Table accessible à pied");
            Use();
            Confirm(page==Page.Org,"Première création sous les combles");
            To(Page.None);
            Confirm(Act("org",2,1,0,"Les Combles")&&Act("sit")&&Self.seated,"S’asseoir dans le studio");
            pitch=20;
            yield return Shot("79-table");
            Confirm(Act("sit")&&!Self.seated,"Libérer la table");
            clean=false;FindFocus();Use();
            Confirm(page==Page.Desk,"Retour à la table");
            BeginRenovation();
            yield return Shot("80-travaux");
            for(int i=1;i<=4;i++)
            {
                roomAngle=i%3;draftFinish=781*i;
                yield return null;
                yield return Shot("81-choix-"+i);
            }
            draftFinish=781;
            yield return Tap(width-207,536);
            Confirm(world.interior==781,"Rénover les cinq surfaces du studio");
            To(Page.None);
            Warp(Station.At(-5.24f,4.22f,-11.55f),180);pitch=7;
            FindFocus();Confirm(focus=="style","Vestiaire dans les combles");Use();
            yield return Shot("82-tenue");
            Back();yield return null;
            Warp(Station.At(-7.5f,4.22f,-10.89f),180);pitch=23;
            world.minute=1330;
            FindFocus();Confirm(focus=="bed","Accès au lit du studio");Use();
            Confirm(world.slept&&world.ShopOpen,"Réveil au studio");
            clean=true;
            yield return new WaitForSecondsRealtime(.52f);
            Warp(V(3.04f,.03f,10.51f),347);pitch=10;
            yield return Shot("88-armoire");
            Warp(V(8.68f,.03f,10.26f),15);pitch=11;
            yield return Shot("89-etageres");
            Warp(V(6,.03f,8.25f),0);pitch=7;
            yield return Shot("90-caisse");
            clean=false;
            Warp(V(6,.03f,9),0);
            Confirm(Act("shop",0)&&Act("basket",0,0,text:"1,1,0,0,0,0,0,0,0,0"),"Panier pour le studio");
            Act("leave");
            Warp(Station.Stand,90);
            var below=world.Join("local-4");
            below.pos=Station.At(-2.3f,.03f,-11);
            active.Add(new Presence{id=below.id});
            var shelfPoint=Station.At(-3,Station.Height,-11);
            Confirm(!OverlapsPlayer(shelfPoint,0,0),"Le quai ne bloque pas le studio");
            below.pos+=Vector3.up*Station.Height;
            Confirm(OverlapsPlayer(shelfPoint,0,0),"Invité à l’étage détecté");
            active.RemoveAt(active.Count-1);
            world.people.Remove(below);
            Confirm(!world.Fits(0,shelfPoint-Vector3.up*Station.Height,0,0),"Pas de pose dans le hall");
            yield return AimPlacement(0,shelfPoint);
            Confirm(legal,"Placement à l’étage");
            yield return Shot("83-amenager");
            ConfirmPlacement();
            Confirm(world.arranged&&world.Valid(),"Meuble posé à l’étage");
            var placed=world.items.Find(i=>i.slot==Furnishing.Placed);
            StartPlace(placed);
            Confirm(movingRack&&!decor[placed.id].GetComponent<Renderer>().enabled,"Déplacement de l’étagère");
            Warp(Station.At(-8.39f,4.23f,-9.32f),270);
            yield return WalkTo(-18.47f,-25.31f);
            yield return WalkTo(-18.47f,-31.82f);
            Confirm(player.position.y<.15f&&!Home(player.position),"Descente de l’escalier");
            Preview(false);
            Confirm(!ghost&&!movingRack&&decor[placed.id].GetComponent<Renderer>().enabled,"Sortir rétablit le meuble");
            yield return WalkTo(-17,-31.82f);
            yield return WalkTo(-17,-19);
            ProveStairs();
            int previous=slot;
            QuitWorld();Begin(previous);
            Confirm(Running&&world.loft&&world.unlocked&&world.interior==781&&Distance(player.position,Station.Park)<.03f&&
                world.items.Exists(i=>i.slot==Furnishing.Placed&&Vector3.Distance(i.pos,shelfPoint)<.03f),"Reprise au parc avec studio meublé");
            Debug.Log("RUA_STATION_OK");
        }
    }
}
