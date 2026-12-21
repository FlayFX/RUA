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
            Warp(V(6,.04f,4),0);pitch=3;
            yield return WalkTo(6,8.15f);
            foreach(float side in new[]{2.61f,9.39f})
            {
                yield return WalkTo(side,8.15f);
                yield return WalkTo(side,10.55f);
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
            Debug.Log("RUA_LIGHTS_OK");
        }
    }
}
