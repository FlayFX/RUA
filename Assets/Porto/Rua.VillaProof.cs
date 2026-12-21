using UnityEngine;
using System.Collections;

namespace Porto
{
    public sealed partial class Rua
    {
        // Déplacement au sol avec le contrôleur du jeu, dans le repère de la maison.
        void CrossVilla(int id,float x,float z,float yaw,float tilt=6)
        {
            var target=Rooftop.Origin(id)+V(x,0,z);
            wish=Vector3.zero;
            for(int i=0;i<300;i++)
            {
                var delta=target-player.position;delta.y=0;
                if(delta.magnitude<.04f)break;
                MovePlayer(.02f,delta.normalized*Mathf.Min(3.45f,delta.magnitude*18),false);
            }
            player.rotation=Quaternion.Euler(0,yaw,0);pitch=tilt;
            wish=Vector3.zero;me.pos=player.position;me.yaw=yaw;FindFocus();
            Confirm(Distance(me.pos,target)<.14f && world.InVilla(me.pos)==id && SafePoint(me.pos),
                "Maison "+id+" · vers "+target+" atteint à "+me.pos);
        }
        void WalkToService()
        {
            CrossVilla(1,0,6.8f,270);
            CrossVilla(1,-5.1f,6.8f,0);
            CrossVilla(1,-5.1f,9.4f,0);
            Confirm(focus=="roof","Maison · porte de service accessible depuis le séjour");
        }
        void WalkToStreet()
        {
            CrossVilla(1,-5.1f,6.8f,90);
            CrossVilla(1,0,6.8f,180);
            CrossVilla(1,0,1.65f,180);
            Confirm(focus=="street","Maison · porte côté boulevard");
        }
        IEnumerator VillaProof()
        {
            // Sélection sur le téléphone puis sur la carte depuis le parc.
            To(Page.Phone);app=0;guidePage=guidePages.Length-1;
            yield return null;
            yield return Tap(X+94,Y+174);
            Confirm(destination==RocksId && tripMeters[RocksId]>0,"Les Roches · choix depuis le téléphone");
            yield return Shot("maison-mobile");
            Back();destination=0;guidePage=0;
            OpenOverview();yield return null;yield return null;
            var at=mapIcons[RocksId];
            yield return Tap(at.x,at.y);
            Confirm(destination==RocksId && GuideCount==24,"Les Roches · choix sur la carte");
            BuildRoute(me.pos,RocksId);
            Confirm(route.Count>1 && Distance(route[route.Count-1],Rooftop.RocksDoor)<.08f,
                "Les Roches · guidage du parc au porche");
            Back();
            Warp(Rooftop.RocksDoor+V(0,.045f,-.6f),0);pitch=5;
            FindFocus();
            Confirm(SafePoint(me.pos) && focus=="villa","Les Roches · porte depuis la rue");
            Use();
            Confirm(world.InVilla(me.pos)==2 && SafePoint(me.pos) && world.Valid(),"Les Roches · arrivée au vestibule");
            Confirm(Apply(me,new Request{verb="roof",a=(int)Passage.ToRoof})!=null,"Les Roches · pas d’accès au toit");
            var p=me.pos;
            Apply(me,new Request{verb="walk",point=Rooftop.Vestibule(1)});
            Confirm(p==me.pos,"Les Roches · traversée directe vers une autre villa refusée");
            CrossVilla(2,0,2.2f,-36,8);
            yield return Shot("maison-roches");
            CrossVilla(2,0,4.19f,270);
            CrossVilla(2,-3.8f,4.19f,270);
            BuildRoute(me.pos,RoofId);
            Confirm(streetTransition>0 && route.Contains(Rooftop.RocksDoor),
                "Les Roches · guidage entre la banquette et la table basse");
            CrossVilla(2,0,4.19f,90);
            CrossVilla(2,0,6.8f,-51,6);
            yield return Shot("maison-cheminee");
            CrossVilla(2,0,6.8f,132,11);
            yield return Shot("maison-repas");
            CrossVilla(2,0,6.8f,51,6);
            yield return Shot("maison-bureau");
            CrossVilla(2,6,6.8f,180);
            CrossVilla(2,6,3.5f,270);
            BuildRoute(me.pos,RoofId);
            Confirm(route.Contains(Rooftop.RocksDoor) && streetTransition>0 &&
                Distance(route[route.Count-1],Rooftop.StreetDoor)<.08f,"Les Roches · guidage vers La Passerelle");
            CrossVilla(2,6,6.8f,270);
            CrossVilla(2,0,6.8f,180);
            CrossVilla(2,0,1.65f,180);
            Confirm(focus=="street","Les Roches · sortie");
            Use();
            Confirm(Rooftop.AtStreet(me.pos,2)&&SafePoint(me.pos),"Les Roches · retour sur le trottoir");
            Warp(Station.Park,180);pitch=4;
            destination=0;notice=0;FindFocus();
            Debug.Log("RUA_ROCHES_OK");
        }
        IEnumerator LoftProof()
        {
            Confirm(world.InVilla(me.pos)==1 && SafePoint(me.pos) && world.Valid(),"La Passerelle · entrée depuis le boulevard");
            Confirm(Apply(me,new Request{verb="roof",a=(int)Passage.ToRoof})!=null,
                "La Passerelle · accès distant au toit refusé");
            CrossVilla(1,0,1.65f,23,5);
            yield return Shot("maison-passerelle");
            CrossVilla(1,0,6.8f,128,10);
            yield return Shot("maison-canape");
            CrossVilla(1,0,6.8f,55,6);
            yield return Shot("maison-cuisine");
            CrossVilla(1,0,6.8f,-136,8);
            yield return Shot("maison-atelier");
            CrossVilla(1,0,4.05f,90);
            CrossVilla(1,3.65f,4.05f,180,17);
            BuildRoute(me.pos,RocksId);
            Confirm(streetTransition>0 && route.Contains(Rooftop.StreetDoor),
                "La Passerelle · guidage entre le canapé et la table basse");
            var now=world.minute;
            world.minute=21*60;
            yield return Shot("maison-vinyles");
            world.minute=now;
            BuildRoute(Rooftop.Origin(1)+V(3.65f,.4f,3.3f),RocksId);
            Confirm(streetTransition>0,"La Passerelle · guidage depuis le plateau");
            WalkRoof(Vector3.forward,27);
            Confirm(me.pos.z<Rooftop.Origin(1).z+4.38f,"La Passerelle · le canapé bloque la marche");
            CrossVilla(1,3.65f,4.05f,270);
            CrossVilla(1,0,4.05f,270);
            CrossVilla(1,-3,4.05f,180);
            CrossVilla(1,-3,1.95f,180);
            BuildRoute(me.pos,RocksId);
            Confirm(streetTransition>0 && route.Contains(Rooftop.StreetDoor),
                "La Passerelle · détour derrière la verrière");
            CrossVilla(1,-3,6.8f,0);
            CrossVilla(1,0,6.8f,-56,5);
            yield return Shot("maison-palier");
            WalkToService();
            BuildRoute(me.pos,RocksId);
            Confirm(streetTransition>0 && route.Contains(Rooftop.StreetDoor) &&
                Distance(route[route.Count-1],Rooftop.RocksDoor)<.08f,"La Passerelle · guidage vers Les Roches");
            yield return Shot("maison-acces");
            Confirm(Save(false) && storage.Read(storage.FileAt(slot)) is World saved &&
                saved.InVilla(saved.Person(identity).pos)==1,"La Passerelle · relecture du séjour");
            Use();
            Debug.Log("RUA_PASSERELLE_OK");
        }
    }
}
