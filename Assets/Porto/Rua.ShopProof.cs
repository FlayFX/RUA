using System.Collections;
using UnityEngine;

namespace Porto
{
    public sealed partial class Rua
    {
        // Parcours de caisse jusqu’au logement sur le seul profil jetable de ruaVille.
        IEnumerator ShopProof()
        {
            To(Page.None);clean=true;notice=0;world.minute=845;selection=16;
            int budget=me.cash;
            foreach(int id in new[]{2,3})
            {
                var lot=guideLots[id];
                var front=lot.Front;
                var inside=front+V(0,.04f,1.4f);
                Warp(inside,180);wish=Vector3.zero;
                yield return null;
                world.minute=1320;
                yield return null;
                yield return WalkTo(front.x,front.z-.16f);
                var threshold=player.position;
                Confirm(world.BlockedVenue(inside,threshold)==0&&world.BlockedVenue(threshold,inside)==id,
                    "Seuil de sortie à 22 h · "+lot.name);
                for(int j=0;j<14;j++)MovePlayer(.02f,Vector3.forward*4,false);
                Confirm(player.position.z<=front.z&&player.position.z>front.z-.31f,
                    "Demi-tour refusé avant descente du rideau · "+lot.name);
                yield return WalkTo(front.x,front.z-1.38f);
                yield return null;
                world.minute=845;
                yield return null;
            }
            Debug.Log("RUA_STORE_THRESHOLDS_OK");
            Warp(V(6,.04f,4),0);pitch=3;
            yield return WalkTo(6,8.15f);
            foreach(float side in new[]{2.61f,9.39f})
            {
                yield return WalkTo(side,8.15f);
                yield return WalkTo(side,11.72f);
                yield return WalkTo(side,8.15f);
                yield return WalkTo(6,8.15f);
            }
            yield return WalkTo(6,9.43f);
            Confirm(Act("shop",0)&&Act("buy",3)&&me.cash==budget-18,"F-Market · acheter le lampadaire");
            int lamp=world.items.FindLast(i=>i.kind==3).id;
            Act("leave");
            Warp(V(-5,.04f,23),0);
            BuildRoute(player.position,3);
            Confirm(Distance(route[route.Count-1],decorCounter)<.04f&&!Act("shop",1),"Décorative · guidage à la caisse, aucun achat dehors");
            yield return WalkTo(-5,28.04f);
            foreach(float side in new[]{-8.91f,-1.09f})
            {
                yield return WalkTo(side,28.04f);
                yield return WalkTo(side,31.41f);
                BuildRoute(player.position,2);
                foreach(var p in route.ToArray())
                {
                    if(p.z<24)break;
                    yield return WalkTo(p.x,p.z);
                }
                Confirm(!Access.InDecor(player.position),"Décorative · sortir en contournant le mobilier");
                yield return WalkTo(-5,28.04f);
            }
            yield return WalkTo(-5,30.43f);
            player.eulerAngles=V(0,0,0);pitch=2;
            FindFocus();
            Confirm(focus=="deco"&&Act("shop",1),"Décorative · vendeur à la caisse");
            world.minute=1321;
            Confirm(!Act("buy",3)&&Act("buy",6)&&me.cash==budget-32&&!Act("buy",6),"Décorative · dernier achat à la fermeture");
            int neon=world.items.FindLast(i=>i.kind==6).id;
            yield return WalkTo(-5,24.5f);
            yield return null;
            for(int j=0;j<65;j++)motor.Move(V(0,-.015f,.04f));
            Confirm(player.position.z<26&&!Act("shop",1),"Décorative · sortie après 22 h puis accès fermé");
            Warp(V(-5,.04f,21.1f),0);pitch=-5;
            yield return Shot("ville-rideau");
            world.minute=420;
            yield return null;yield return null;
            yield return WalkTo(-5,27.2f);
            Confirm(Access.InDecor(player.position),"Décorative · ouverture à 7 h");
            Debug.Log("RUA_STORES_OK");
            int Lamps()
            {
                int n=0;
                foreach(var l in scenery.GetComponentsInChildren<Light>())
                    if(l.name==Rooms.FurnishingLightName && l.enabled && l.intensity>.01f)n++;
                return n;
            }
            var eye=Station.At(-2.51f,4.23f,-10.46f);
            var near=Station.At(-1.35f,Station.Height,-8.4f);
            var north=Station.At(-3.45f,Station.Height,-7.4f);
            Warp(eye,9);pitch=16;world.minute=1380;
            notice=0;
            yield return Shot("ville-avant-lampes");
            Confirm(Lamps()==0 && Act("place",lamp,point:near),"Studio · lampadaire sorti du sac");
            yield return Shot("ville-lampe");
            Confirm(Lamps()==1 && decor[lamp].GetComponent<MeshFilter>().sharedMesh.name.Contains("Blender"),"Studio · luminaire Blender actif");
            Confirm(Act("place",neon,point:north),"Studio · néon posé");
            yield return Shot("ville-apres-lampes");
            Confirm(Lamps()==3&&Save(false),"Studio · trois sources actives");
            int prior=slot;
            QuitWorld();Begin(prior);
            Warp(eye,9);pitch=16;clean=true;selection=16;
            yield return null;yield return null;
            Confirm(Lamps()==3 && world.Valid(),"Studio · éclairage retrouvé après reprise");
            yield return LampSurfaces("studio",near,north);
            Warp(TabletSpot,270);pitch=6;clean=false;notice=0;
            yield return null;yield return null;
            FindFocus();
            Confirm(focus=="tablet","Studio · tablette accessible après rechargement");
            Use();
            TabletLighting(out int lamps,out int tubes);
            Confirm(page==Page.Tablet&&lamps==1&&tubes==1,"Studio · deux luminaires installés pour trois sources");
            for(int k=0;k<UiNames.Length;k++){uiStyle=k;yield return Shot("ville-tablette-"+k);}
            uiStyle=0;Back();clean=true;
            Warp(eye,9);pitch=16;
            yield return null;yield return null;
            Debug.Log("RUA_TABLET_LIGHTS_OK");
            Confirm(Act("take",lamp),"Studio · reprendre le lampadaire");
            yield return Shot("ville-neon");
            Confirm(Lamps()==2,"Studio · extinction du lampadaire");
            var moved=Station.At(-1.01f,Station.Height,-9.14f);
            Confirm(Act("place",lamp,point:moved),"Studio · déplacer le lampadaire");
            yield return null;yield return null;
            bool found=false;
            foreach(var l in scenery.GetComponentsInChildren<Light>())
                if(l.name==Rooms.FurnishingLightName && l.enabled && Distance(l.transform.position,moved)<.02f)found=true;
            Confirm(Lamps()==3&&found,"Studio · éclairage déplacé");
            Warp(Station.At(-2.51f,4.23f,-9.84f),9);
            Confirm(Act("take",neon)&&Act("take",lamp),"Studio · retirer les deux luminaires");
            yield return null;yield return null;
            Confirm(Lamps()==0,"Studio · extinction complète");
            LampBudgetProof();
            Debug.Log("RUA_LIGHTS_OK");
        }

        // Monde en mémoire, sans achat ni sauvegarde. Les lumières du lecteur sont
        // partagées avec la scène, donc toute la vérification tient dans une image.
        void LampBudgetProof()
        {
            const int limit=6;
            var trial=new World{version=2,loft=true};
            var start=Station.At(-2.8f,Station.Height,-7.65f);
            for(int i=0;i<9;i++)
                trial.items.Add(new Furnishing{id=i+1,kind=3,slot=Furnishing.Placed,pos=start+Vector3.back*(.66f*i)});

            // Vérifier les six positions distinctes des ampoules, quel que soit
            // l’ordre des composants Unity. Une source doublée est une erreur.
            int allocated=-1;
            bool Match(int first)
            {
                int active=0,found=0,total=0;
                foreach(var light in scenery.GetComponentsInChildren<Light>(true))
                {
                    if(light.name!=Rooms.FurnishingLightName)continue;
                    total++;
                    if(!light.enabled)continue;
                    if(first<0||!light.isActiveAndEnabled||light.intensity<=.01f)return false;
                    active++;
                    for(int j=0;j<limit;j++)
                    {
                        var bulb=trial.items[first+j].pos+Vector3.up*1.368f;
                        if((light.transform.position-bulb).sqrMagnitude<.0001f)found|=1<<j;
                    }
                }
                if(allocated<0)allocated=total;
                return total==allocated&&(first<0?active==0:active==limit&&found==(1<<limit)-1);
            }

            try
            {
                var side=Vector3.right*.8f;
                Rooms.SetFurnishingLights(trial,start+side,1,1);
                Confirm(Match(0),"Studio · les six premiers lampadaires sur neuf éclairent");
                float PowerAt(int index)
                {
                    var point=trial.items[index].pos+Vector3.up*1.368f;
                    foreach(var l in scenery.GetComponentsInChildren<Light>())
                        if(l.name==Rooms.FurnishingLightName&&l.enabled&&(point-l.transform.position).sqrMagnitude<.0001f)
                            return l.intensity;
                    return 0;
                }
                // À 2,14 m, la septième lampe dépasse la première au classement.
                var edge=start+side+Vector3.back*2.14f;
                float full=PowerAt(0);
                Rooms.SetFurnishingLights(trial,edge,1,.06f);
                Confirm(Mathf.Abs(PowerAt(0)-full*.5f)<.01f&&PowerAt(6)==0&&Match(0),
                    "Studio · fondu sortant sans dépasser le budget");
                Rooms.SetFurnishingLights(trial,edge,1,.06f);
                Confirm(PowerAt(0)==0&&Mathf.Abs(PowerAt(6)-full*.5f)<.01f&&Match(1),
                    "Studio · passage de relais entre sixième et septième appareils");
                Rooms.SetFurnishingLights(trial,edge,1,.06f);
                Confirm(Mathf.Abs(PowerAt(6)-full)<.01f&&Match(1),"Studio · fondu entrant terminé");
                Rooms.SetFurnishingLights(trial,trial.items[8].pos+side,1,1);
                Confirm(Match(3),"Studio · priorité inversée à l’autre bout de la rangée");
                Rooms.SetFurnishingLights(trial,start+Vector3.right*25,1,1);
                Confirm(Match(-1),"Studio · neuf lampadaires éteints hors de portée");
                Rooms.SetFurnishingLights(trial,start+side,1,1);
                Confirm(Match(0),"Studio · retour sans nouvelle source");
                // Reprendre le sortant pendant le fondu ne doit pas allumer
                // brutalement son remplaçant quand il reste six appareils.
                trial.items[7].slot=1;trial.items[8].slot=2;
                Rooms.SetFurnishingLights(trial,edge,1,.06f);
                trial.items[0].slot=3;
                Rooms.SetFurnishingLights(trial,edge,1,.06f);
                Confirm(Match(1)&&Mathf.Abs(PowerAt(6)-full*.5f)<.01f,
                    "Studio · reprise du sortant pendant un fondu");
                Rooms.SetFurnishingLights(trial,edge,1,.06f);
                Confirm(Match(1)&&Mathf.Abs(PowerAt(6)-full)<.01f,
                    "Studio · pleine puissance après reprise du sortant");
            }
            finally
            {
                Rooms.SetFurnishingLights(world,player.position,1,1);
            }
            Confirm(Match(-1),"Studio · aucune source du monde d’essai ne reste allumée");
            Debug.Log("RUA_LIGHT_BUDGET_OK");
        }
    }
}
