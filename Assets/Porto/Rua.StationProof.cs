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
                void Rest(float seconds)
                {
                    for(int i=0;i<Mathf.CeilToInt(seconds*hz);i++)MovePlayer(dt,Vector3.zero,false);
                }
                void RunTo(float z,int direction)
                {
                    // Réserver la distance de freinage, sans utiliser la rambarde comme butoir.
                    for(int i=0;i<4*hz && direction*(z-player.position.z)>.55f;i++)
                        MovePlayer(dt,Vector3.forward*(direction*5.9f),false);
                    Rest(.57f);
                }
                Warp(Station.Foot,180);
                wish=Vector3.zero;
                Rest(.15f);
                RunTo(Station.Approach.z,-1);
                Confirm(Station.AtGate(player.position)&&Distance(player.position,Station.Approach)<.34f &&
                    motor.isGrounded && !Home(player.position),"Montée en courant à "+hz+" Hz "+player.position);
                RunTo(Station.Foot.z,1);
                Confirm(Distance(player.position,Station.Foot)<.34f&&player.position.y<.1f&&motor.isGrounded,
                    "Descente en courant à "+hz+" Hz "+player.position);
                Warp(Station.At(-6,4.23f,-10+4*Station.Depth/17),180);
                Rest(.17f);
                float peak=player.position.y;
                for(int i=0;i<hz/2;i++)
                {
                    MovePlayer(dt,Vector3.zero,i==0);
                    peak=Mathf.Max(peak,player.position.y);
                }
                Confirm(peak>4.72f&&peak+1.64f<6.72f,
                    "Saut sous la poutre à "+hz+" Hz · sommet "+peak);
                Rest(.72f);
                Confirm(motor.isGrounded&&Home(player.position),"Retour au sol du studio");
            }
        }

        void ProveCart()
        {
            var sample=new World{title="Paniers",version=2,loft=true};
            var buyer=sample.Join("test");
            int start=sample.next;
            foreach(string cart in new[]{"1,0,0,0,0,1,0,0,0,0","0,0,0,0,0,0,0,0,0,0",
                "1,0,0,0,2,0,0,0,0,0","1,1","0,-1,0,0,0,0,0,0,0,0"})
                Confirm(sample.Checkout(buyer,0,cart,false)!=null&&sample.next==start&&buyer.cash==100&&sample.items.Count==0,
                    "Panier refusé sans débit partiel");
            buyer.cash=500;
            // Dix-sept caisses et une armoire de deux cases exigent dix-neuf places.
            string lot="0,17,0,0,1,0,0,0,0,0";
            Confirm(sample.Checkout(buyer,0,lot,false)!=null&&sample.items.Count==0&&buyer.cash==500&&sample.next==start,
                "Refus d’une commande trop volumineuse");
            Confirm(sample.Checkout(buyer,0,lot,true)==null&&sample.items.Count==18&&buyer.cash==370
                &&sample.items.TrueForAll(i=>i.slot==Furnishing.Delivery)&&sample.Valid(),
                "Livraison complète des 18 articles");
        }

        void ProveStudioDimensions()
        {
            // Mesurer les véritables faces intérieures au-dessus du mobilier.
            var center=Station.At(-6,Station.Height+1.89f,-10);
            float Wall(Vector3 dir)=>Physics.Raycast(center,dir,out var hit,8,~4)?hit.distance:0;
            float w=Wall(Vector3.right)+Wall(Vector3.left);
            float d=Wall(Vector3.forward)+Wall(Vector3.back);
            Confirm(Mathf.Abs(w*d-96)<.01f&&Mathf.Abs(3*w-4*d)<.01f,
                "Studio de 96 m² au format 4:3, largeur "+w+" et profondeur "+d);
            var passage=Station.At(-9.46f,Station.Height+1.35f,-11.29f);
            Confirm(Physics.Raycast(passage,Vector3.down,out var floor,2,~4)&&
                Mathf.Abs(floor.point.y-Station.Height)<.01f,"Plancher continu sur l’ancienne trémie");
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
            yield return WalkTo(-9.32f,-16.7f);
            yield return WalkTo(-15.9f,-16.7f);
            player.eulerAngles=V(0,180,0);pitch=-13;
            yield return Shot("73-hangar");
            yield return WalkTo(-17,-18);
            yield return WalkTo(-17,-23.13f);
            clean=false;player.eulerAngles=V(0,150,0);pitch=0;
            Confirm(Station.Inside(player.position)&&!Station.AtGate(player.position)&&!Act("open"),"Quai public");
            notice=0;
            yield return Shot("74-quai");
            yield return WalkTo(-17,-20.96f);
            yield return WalkTo(Station.Foot.x,-20.96f);
            yield return WalkTo(Station.Foot.x,Station.Foot.z);
            Confirm(!Station.AtGate(player.position)&&!Act("open"),"La clé exige le palier");
            player.eulerAngles=V(0,180,0);pitch=-31;notice=0;
            yield return WalkTo(Station.Foot.x,-23.18f);
            yield return Shot("76-escalier");
            yield return WalkTo(Station.Approach.x,Station.Approach.z);
            player.eulerAngles=V(0,90,0);pitch=6;
            FindFocus();
            Confirm(focus=="open"&&SafePoint(player.position)&&!Home(player.position),"Porte ouest au palier extérieur");
            yield return Shot("75-porte");
            for(int j=0;j<18;j++)motor.Move(V(.09f,-.031f,0));
            Confirm(player.position.x<Station.Gate.x && !SafePoint(Station.Landing) &&
                Rooms.Door.gameObject.activeSelf,"Le verrou empêche l'entrée dans le studio");
            yield return WalkTo(Station.Approach.x,Station.Approach.z);
            player.eulerAngles=V(0,90,0);
            FindFocus();Use();yield return null;
            Confirm(world.unlocked&&!Rooms.Door.gameObject.activeSelf,"Studio récupéré");
            yield return WalkTo(Station.Landing.x,Station.Landing.z);
            Confirm(Home(player.position)&&SafePoint(player.position),"Seuil à 4,20 m "+player.position);
            pitch=4;clean=true;notice=0;
            player.eulerAngles=V(0,68,0);
            ProveStudioDimensions();
            yield return Shot("77-studio");
            // Revenir depuis la salle d'eau sans longer la table ni monter sur le lit.
            var bathDoor=Station.At(Station.West+1.56f,Station.Height,Station.North-1.84f);
            yield return WalkTo(Station.Landing.x,bathDoor.z-1);
            yield return WalkTo(bathDoor.x,bathDoor.z-1);
            yield return WalkTo(bathDoor.x,bathDoor.z+.19f);
            Confirm(Home(player.position)&&motor.isGrounded,"Passage de la salle d’eau");
            var desk=Station.At(-6.32f,Station.Height,-9.13f);
            yield return WalkTo(bathDoor.x,desk.z);
            yield return WalkTo(desk.x,desk.z);
            player.eulerAngles=V(0,174,0);pitch=-23;
            yield return Shot("78-charpente");
            // Vues de référence sur les matériaux de départ, avant rénovation.
            var viewPosition=player.position;
            Warp(Station.At(-7.12f,4.22f,-11.85f),228);pitch=32;
            yield return Shot("84-literie");
            Warp(Station.At(-5.12f,4.22f,-7.83f),331);pitch=14;
            yield return Shot("85-cuisine");
            Warp(Station.At(-4.43f,4.22f,-10.74f),293);pitch=31;
            yield return Shot("86-bureau");
            Warp(Station.At(Station.East-1.01f,4.22f,Station.North-1.42f),90);pitch=38;
            for(int k=0;k<16;k++)motor.Move(V(.08f,-.01f,0));
            Confirm(player.position.x < Station.Offset.x+Station.East-.33f, "Collision du radiateur près de la fenêtre");
            Warp(Station.At(Station.East-1.11f,4.22f,Station.North-.77f),232);pitch=9;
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
            Warp(Station.At(-5.24f,4.22f,Station.South+1.45f),180);pitch=7;
            FindFocus();Confirm(focus=="style","Vestiaire dans les combles");Use();
            notice=0;
            yield return Shot("82-tenue");
            Back();yield return null;
            Warp(Station.Bedside,180);pitch=23;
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
            var corner=V(-10.50f,Station.Height,-30);
            Confirm(world.Fits(0,corner,0,0)&&!world.Fits(0,corner+Vector3.right,0,0),
                "Nouvelle surface aménageable et refus face au mur est");
            yield return AimPlacement(0,shelfPoint);
            Confirm(legal,"Placement à l’étage");
            notice=0;
            yield return Shot("83-amenager");
            ConfirmPlacement();
            Confirm(world.arranged&&world.Valid(),"Meuble posé à l’étage");
            var placed=world.items.Find(i=>i.slot==Furnishing.Placed);
            StartPlace(placed);
            Confirm(movingRack&&!decor[placed.id].GetComponent<Renderer>().enabled,"Déplacement de l’étagère");
            Warp(Station.Landing,270);
            yield return WalkTo(Station.Approach.x,Station.Approach.z);
            Confirm(Station.AtGate(player.position)&&!Home(player.position),"Franchir le seuil vers l’extérieur");
            yield return WalkTo(Station.Foot.x,Station.Foot.z);
            for(int i=0;i<18;i++)motor.Move(V(0,-.045f,0));
            Confirm(player.position.y<.15f&&!Home(player.position)&&motor.isGrounded,"Descente de l’escalier");
            Preview(false);
            Confirm(!ghost&&!movingRack&&decor[placed.id].GetComponent<Renderer>().enabled,"Sortir rétablit le meuble");
            yield return WalkTo(Station.Foot.x,-19);
            yield return WalkTo(-17,-19);
            ProveStairs();
            int previous=slot;
            QuitWorld();Begin(previous);
            Confirm(Running&&world.loft&&world.unlocked&&!Rooms.Door.gameObject.activeSelf&&world.interior==781&&Distance(player.position,Station.Park)<.03f&&
                world.items.Exists(i=>i.slot==Furnishing.Placed&&Vector3.Distance(i.pos,shelfPoint)<.03f),"Reprise au parc avec studio meublé");
            Debug.Log("RUA_STATION_OK");
        }
    }
}
