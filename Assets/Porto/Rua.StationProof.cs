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

        // Le volume de collision reste volontairement plein. Sonder les vrais triangles
        // du décor avant envoi au GPU pour détecter une planche qui reboucherait le bac.
        void ProveSinkMesh(Mesh mesh,bool bath=false)
        {
            var p=mesh.vertices;
            var t=mesh.triangles;
            float Surface(float x,float z)
            {
                float top=float.NegativeInfinity;
                for(int i=0;i<t.Length;i+=3)
                {
                    var a=p[t[i]];
                    var b=p[t[i+1]]-a;
                    var c=p[t[i+2]]-a;
                    float det=b.x*c.z-b.z*c.x;
                    if(Mathf.Abs(det)<1e-9f)continue;
                    float u=((x-a.x)*c.z-(z-a.z)*c.x)/det;
                    float v=(b.x*(z-a.z)-b.z*(x-a.x))/det;
                    if(u<-.0001f||v<-.0001f||u+v>1.0001f)continue;
                    float y=a.y+u*b.y+v*c.y;
                    if(y<.95f)top=Mathf.Max(top,y);
                }
                return top;
            }
            if(bath)
            {
                Confirm(Mathf.Abs(Surface(-9.58f,-8.412f)-.90f)<.003f,"Bord de la vasque à 90 cm");
                Confirm(Mathf.Abs(Surface(-9.725f,-8.412f)-.769f)<.003f,"Bonde de la vasque");
                foreach(float z in new[]{-8.482f,-8.342f})
                    Confirm(Mathf.Abs(Surface(-9.725f,z)-.765f)<.003f,"Cuve en céramique libre");
                Debug.Log("RUA_VASQUE_OK sommets="+mesh.vertexCount+" triangles="+t.Length/3);
                return;
            }
            for(int i=-1;i<=1;i++)
                Confirm(Mathf.Abs(Surface(-6.21f+i*.17f,-7.403f)-.74f)<.004f,"Fond de cuve libre "+i);
            Confirm(Mathf.Abs(Surface(-6.64f,-7.403f)-.9005f)<.002f,"Plan de travail à gauche de la découpe");
            Confirm(Surface(-5.73f,-7.403f)>.908f,"Égouttoir en saillie");
            Debug.Log("RUA_CUVE_OK sommets="+mesh.vertexCount+" triangles="+t.Length/3);
        }

        void ProveKitchen()
        {
            void Check(float x,float height)
            {
                var from=Station.At(x,Station.Height+height+.23f,Station.North-.36f);
                Confirm(Physics.Raycast(from,Vector3.down,out var hit,.45f,~4)&&
                    hit.collider.name=="Cuisine du fond"&&Mathf.Abs(hit.distance-.23f)<.005f,
                    "Hauteur du bloc cuisine à "+x);
                Warp(Station.At(x,Station.Height+.02f,Station.North-1.53f),0);
                for(int i=0;i<20;i++)motor.Move(V(0,-.01f,.065f));
                float d=Station.Offset.z+Station.North-player.position.z;
                Confirm(Home(player.position)&&motor.isGrounded&&d>.81f&&d<1.16f,
                    "Approche frontale du meuble à "+x+" distance "+d);
            }
            Check(-7.395f,1.78f);
            Check(-6.21f,.9f);
            Check(-4.944f,.9f);
            Debug.Log("RUA_CUISINE_OK · réfrigérateur, évier et four · hauteurs et accès");
        }

        static Vector3 BathPoint(float x,float z) =>
            Station.Bath(x,z)+Vector3.up*.02f;

        IEnumerator BathViews()
        {
            Warp(BathPoint(-8.44f,-9.16f),350);pitch=17;
            yield return Shot("bains-entree");
            Warp(BathPoint(-8.48f,-8.30f),264);pitch=19;
            yield return Shot("bains-vasque");
            Warp(BathPoint(-8.88f,-8.12f),252);pitch=42;
            yield return Shot("bains-lavabo");
            Warp(BathPoint(-8.52f,-8.47f),316);pitch=10;
            yield return Shot("bains-douche");
            Warp(BathPoint(-9.04f,-8.19f),102);pitch=26;
            yield return Shot("bains-linge");
            Warp(BathPoint(-8.62f,-8.56f),16);pitch=48;
            yield return Shot("bains-sanitaire");
            Warp(BathPoint(-9.55f,-7.77f),0);pitch=-14;
            yield return Shot("bains-colonne");
        }

        // Vérifier en altitude, sans confondre le quai et l’étage.
        void AuditStudioExit()
        {
            int spots=0,gaps=0;
            for(float z=Station.South+.33f;z<Station.North-.28f;z+=.21f)
            for(float x=Station.West+.33f;x<Station.East-.28f;x+=.21f)
            {
                var from=Station.At(x,Station.Height,z);
                if(Physics.CheckCapsule(from+Vector3.up*.426f,from+Vector3.up*1.399f,motor.radius,~4,QueryTriggerInteraction.Ignore))continue;
                spots++;
                BuildRoute(from,2);
                int end=route.IndexOf(Station.Landing);
                bool ok=end>0;
                for(int i=1;i<=end&&ok;i++)
                {
                    var p=route[i];
                    var d=route[i-1]-p;
                    if(d.sqrMagnitude<.00001f)continue;
                    ok=!Physics.CapsuleCast(p+Vector3.up*.426f,p+Vector3.up*1.399f,motor.radius,
                        d.normalized,d.magnitude,~4,QueryTriggerInteraction.Ignore);
                }
                if(!ok&&++gaps<=6)Debug.Log("RUA_STUDIO_GAP "+(from-Station.Offset));
            }
            Debug.Log("RUA_STUDIO_SORTIES départs="+spots+" bloqués="+gaps);
            Confirm(spots>800&&gaps==0,"Sorties du studio par le palier");
        }

        IEnumerator WalkBath(bool renovated)
        {
            var door=Station.Bath(-8.44f,-9.36f);
            Warp(door+Vector3.up*.025f,0);wish=Vector3.zero;
            IEnumerator Go(float x,float z)
            {
                var goal=Station.Bath(x,z);
                yield return WalkTo(goal.x,goal.z);
                Confirm(Home(player.position)&&motor.isGrounded,"Salle d’eau · marche au sol");
            }
            yield return Go(-8.44f,-8.39f);
            yield return Go(-9.08f,-8.39f);
            yield return Go(-8.87f,-7.79f);
            yield return Go(-9.54f,-7.79f);
            yield return Go(-9.54f,-7.41f);
            player.eulerAngles=V(0,180,0);pitch=0;
            if(renovated)
            {
                var startFov=fov;
                screenView=1;
                foreach(var angle in new[]{55,110})
                {
                    fov=angle;yield return null;yield return null;
                    Confirm(Mathf.Abs(cam.fieldOfView-fov)<.01f,"Repli de caméra dans la douche à "+angle);
                }
                screenView=0;fov=startFov;
            }
            else
            {
                clean=false;destination=2;
                yield return Shot("bains-radar");
                Confirm(symbolIds[1]==2,"Guidage vers F-Market depuis la douche");
                OpenOverview();yield return null;yield return null;
                yield return Shot("bains-carte");
                Back();yield return null;
                clean=true;destination=0;
            }
            BuildRoute(player.position,2);
            int end=route.IndexOf(Station.Landing);
            var path=route.ToArray();
            Confirm(end>=3&&Distance(path[path.Length-1],MapGoal(2))<.035f,"Sortie de douche vers le marché");
            for(int j=1;j<=end;j++)yield return WalkTo(path[j].x,path[j].z);
            Confirm(Distance(player.position,Station.Landing)<.13f,"Guidage à pied vers le palier");
            yield return WalkTo(door.x,door.z);
            yield return Go(-8.44f,-8.40f);
            yield return Go(-8.44f,-9.36f);
            var office=Station.At(-6.32f,Station.Height,-9.13f);
            yield return WalkTo(office.x,office.z);
            Confirm(Home(player.position)&&motor.isGrounded,"Retour à la table depuis la salle d’eau");
            Debug.Log("RUA_BAINS_OK rénovation="+renovated+" segments="+end);
        }

        IEnumerator StationProof()
        {
            ProveCart();
            classicFixture=false;
            if(Running){To(Page.None);QuitWorld();}
            Begin(0);
            // Le menu a déjà construit le décor initial. Vérifier aussi sa reconstruction.
            bool inspected=false,bathInspected=false;
            Rooms.inspectBath=m=>{ProveSinkMesh(m,true);bathInspected=true;};
            Rooms.inspectKitchen=m=>{ProveSinkMesh(m);inspected=true;};
            try{RebuildDistrict();}
            finally{Rooms.inspectKitchen=Rooms.inspectBath=null;}
            Confirm(bathInspected,"Maillage de la salle d’eau inspecté");
            Confirm(inspected,"Maillage de la cuisine inspecté");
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
            yield return BathViews();
            AuditStudioExit();
            yield return WalkBath(false);
            ProveKitchen();
            Warp(Station.At(-6.21f,4.22f,Station.North-1.21f),0);pitch=46;
            yield return Shot("cuisine-evier");
            Warp(Station.At(-6.47f,4.22f,Station.North-1.09f),331);pitch=43;
            yield return Shot("cuisine-moka");
            Warp(Station.At(-5.26f,4.22f,Station.North-1.05f),0);pitch=-13;
            yield return Shot("cuisine-tasses");
            Warp(Station.At(-4.944f,4.22f,Station.North-1.79f),0);pitch=41;
            yield return Shot("cuisine-four");
            Warp(Station.At(-4.43f,4.22f,-10.74f),293);pitch=31;
            yield return Shot("86-bureau");
            Warp(Station.At(Station.East-1.01f,4.22f,Station.North-1.42f),90);pitch=38;
            for(int k=0;k<16;k++)motor.Move(V(.08f,-.01f,0));
            Confirm(player.position.x < Station.Offset.x+Station.East-.33f, "Collision du radiateur près de la fenêtre");
            Warp(Station.At(Station.East-1.11f,4.22f,Station.North-.77f),232);pitch=9;
            var beforeNight=world.minute;
            world.minute=1370;
            yield return Shot("87-nuit-studio");
            Warp(Station.At(-6.71f,4.22f,Station.North-2.35f),23);pitch=19;
            yield return Shot("cuisine-nuit");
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
            yield return TabletProof();
            yield return Shot("80-travaux");
            for(int i=1;i<=4;i++)
            {
                roomAngle=i%3;draftFinish=781*i;
                yield return null;
                yield return Shot("81-choix-"+i);
            }
            draftFinish=781;
            yield return Tap(width-207,536);
            Confirm(page==Page.Tablet&&world.interior==781,"Rénover les cinq surfaces et retrouver la tablette");
            To(Page.None);
            ProveKitchen();
            Warp(Station.At(-5.12f,4.22f,-7.83f),331);pitch=14;
            yield return Shot("cuisine-renovee");
            clean=true;
            Warp(BathPoint(-8.48f,-8.30f),264);pitch=19;
            yield return Shot("bains-renoves");
            yield return WalkBath(true);
            clean=false;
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
            yield return StudioPlacementProof();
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
