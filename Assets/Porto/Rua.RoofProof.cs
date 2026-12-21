using UnityEngine;
using System.Collections;

namespace Porto
{
    public sealed partial class Rua
    {
        void AtRoofDoor()
        {
            Warp(Rooftop.StreetDoor+V(0,.045f,-.69f),0);
            pitch=5;
            FindFocus();
            Confirm(focus=="villa" && SafePoint(me.pos),"La Passerelle · seuil dans la rue");
        }

        // Le même moteur, la même gravité et les mêmes contrôles que pendant la partie.
        void WalkRoof(Vector3 direction,int count,float dt=1f/60)
        {
            wish=Vector3.zero;
            player.forward=direction;
            for(int i=0;i<count;i++)MovePlayer(dt,3.45f*direction,false);
            wish=Vector3.zero;
            me.pos=player.position;me.yaw=player.eulerAngles.y;
            FindFocus();
        }

        IEnumerator RoofProof(World legacy)
        {
            clean=false;
            Confirm(Rooms.RoofProp.activeInHierarchy && !legacy.OnRoof(Rooftop.Exit) &&
                !SafePoint(Rooms.RoofOrigin+Vector3.right*4) && !SafePoint(Rooftop.Exit+Vector3.up*4),
                "La Passerelle · visite isolée et bornée");
            Confirm(legacy.InVilla(Rooftop.Vestibule(1))==0 && legacy.InVilla(Rooftop.Vestibule(2))==0 &&
                Apply(me,new Request{verb="roof",a=(int)Passage.FrontDoor})!=null,"Maisons · profil et distance contrôlés");
            yield return VillaProof();
            var park=me.pos;
            Confirm(Apply(me,new Request{verb="roof",a=1})!=null && me.pos==park,"Toit · entrée distante refusée");
            Apply(me,new Request{verb="walk",point=Rooftop.Exit});
            Confirm(me.pos==park,"Toit · mouvement direct vers le palier refusé");
            To(Page.Phone);app=0;guidePage=guidePages.Length-1;
            yield return null;
            yield return Tap(X+94,Y+118);
            Confirm(destination==RoofId && tripMeters[RoofId]>0,"Toit · choix depuis le téléphone");
            Back();destination=0;guidePage=0;
            OpenOverview();
            yield return null;yield return null;
            var point=mapIcons[RoofId];
            Confirm(point!=Vector2.zero && GuideId(GuideCount-1)==RoofId && GuideId(GuideCount)==RocksId,"Toit · repère au nord");
            yield return Tap(point.x,point.y);
            Confirm(destination==RoofId,"Toit · sélection sur la carte");
            BuildRoute(park,RoofId);
            Confirm(route.Count>1 && Distance(route[route.Count-1],Rooftop.StreetDoor)<.08f,"Toit · guidage du parc à la porte");
            var path=route.ToArray();
            yield return Shot("toit-carte");
            Back();
            Confirm(StreetNetwork.AuditSpans()==0,"Toit · accès piétons sans obstacle");
            // Le guidage doit mener au porche à pied, sans saut ni raccourci de test.
            for(int i=1;i<path.Length;i++)
            {
                var pointOnStreet=path[i];
                if(i==path.Length-1)pointOnStreet.z-=.69f;
                int budget=48+Mathf.CeilToInt(Distance(player.position,pointOnStreet)*14);
                for(int j=0;j<budget;j++)
                {
                    var delta=pointOnStreet-player.position;delta.y=0;
                    if(delta.magnitude<.09f)break;
                    MovePlayer(.02f,delta.normalized*Mathf.Min(5.9f,Mathf.Sqrt(32*delta.magnitude)),false);
                }
                for(int j=0;j<14;j++)MovePlayer(.02f,Vector3.zero,false);
                Confirm(SafePoint(player.position) && Distance(player.position,pointOnStreet)<.27f,
                    "Toit · à pied vers "+pointOnStreet+" atteint à "+player.position);
                if(i==path.Length-2)
                {
                    player.forward=Vector3.forward;pitch=-13;
                    me.pos=player.position;me.yaw=0;
                    yield return Shot("toit-maison");
                }
            }
            player.forward=Vector3.forward;pitch=5;
            me.pos=player.position;me.yaw=0;
            FindFocus();
            Confirm(focus=="villa","Toit · du parc au porche sans téléportation");
            yield return Shot("toit-acces");
            WalkRoof(Vector3.forward,42);
            yield return null;yield return null;
            Confirm(focus=="villa" && promptRoot.gameObject.activeInHierarchy &&
                cam.WorldToViewportPoint(promptRoot.position).z>.17f,"Toit · invite devant la caméra en butée dans la rue "+me.pos);
            Use();
            yield return LoftProof();
            Confirm(world.OnRoof(me.pos) && SafePoint(me.pos) && focus!="downstairs" && destination==0,
                "Toit · entrée sur le palier sans rebond");
            yield return Shot("toit-montee");
            var origin=Rooms.RoofOrigin;
            WalkRoof(Vector3.right,105);
            Confirm(world.OnRoof(me.pos) && Mathf.Abs(me.pos.y-origin.y)<.1f && me.pos.x>origin.x-2.74f,
                "Toit · montée des marches "+me.pos);
            pitch=18;
            yield return Shot("toit-joueur");
            WalkRoof(Vector3.right,120);
            Confirm(me.pos.x>origin.x+2.4f && me.pos.x<origin.x+2.93f && world.Valid(),"Toit · butée est "+me.pos);
            BuildRoute(me.pos,2);
            Confirm(route.Contains(Rooftop.Exit) && route.Contains(Rooftop.Service) &&
                route.Contains(Rooftop.Vestibule(1)) && route.Contains(Rooftop.StreetDoor) && Distance(route[route.Count-1],MapGoal(2))<.08f,
                "Toit · guidage par le palier vers le magasin");
            Confirm(Save(false) && storage.Read(storage.FileAt(slot)) is World saved &&
                saved.OnRoof(saved.Person(identity).pos),"Toit · relecture après sauvegarde sur la terrasse");
            Confirm(Apply(me,new Request{verb="roof",a=0})!=null,"Toit · sortie distante refusée");
            WalkRoof(Vector3.left,18);
            WalkRoof(Vector3.forward,37);
            Confirm(me.pos.z>origin.z+.41f && me.pos.z<origin.z+1.03f,"Toit · collision du premier rang de bacs "+me.pos);
            WalkRoof(Vector3.back,66);
            Confirm(me.pos.z<origin.z-.41f && me.pos.z>origin.z-1.03f,"Toit · collision du second rang de bacs "+me.pos);
            for(int i=0;i<36 && player.position.z<origin.z-.028f;i++)
                MovePlayer(1f/60,Vector3.forward*2,false);
            WalkRoof(Vector3.left,244);
            Confirm(Rooftop.AtExit(player.position),"Toit · descente et protection du palier "+player.position);
            WalkRoof(Vector3.right,104);
            bool jumped=false;
            for(int k=0;k<130;k++)
            {
                bool leap=!jumped && player.position.x<=origin.x-2.8f && motor.isGrounded;
                MovePlayer(1f/60,Vector3.left*5.9f,leap);
                jumped|=leap;
            }
            Confirm(jumped && Rooftop.AtExit(player.position),"Toit · saut en courant dans la descente "+player.position);
            WalkRoof(Vector3.back,4);
            pitch=8;
            Confirm(focus=="downstairs","Toit · porte de retour");
            yield return Shot("toit-retour");
            WalkRoof(Vector3.back,30);
            yield return null;yield return null;
            Confirm(focus=="downstairs" && promptRoot.gameObject.activeInHierarchy &&
                cam.WorldToViewportPoint(promptRoot.position).z>.17f,"Toit · invite devant la caméra en butée de sortie "+me.pos);
            Use();
            Confirm(world.InVilla(me.pos)==1 && focus!="roof","Toit · retour au séjour par la porte de service");
            WalkToStreet();Use();
            Confirm(SafePoint(me.pos) && Rooftop.AtStreet(me.pos) && focus!="villa" && world.Valid(),"Toit · retour au trottoir");
            AtRoofDoor();Use();WalkToService();Use();
            WalkRoof(Vector3.right,68,1f/30);
            int slotForRoof=slot;
            Confirm(world.OnRoof(me.pos) && me.pos.y>9.9f,"Toit · retour sur la terrasse à 30 images par seconde");
            QuitWorld();
            Confirm(!Running && storage.Read(storage.FileAt(slotForRoof)) is World closed &&
                closed.OnRoof(closed.Person(identity).pos),"Toit · dernière position enregistrée en hauteur");
            Begin(slotForRoof);
            Confirm(Running && me.pos==Station.Park && Rooms.RoofProp.activeInHierarchy && world.Valid(),"Toit · reprise au parc");
            clean=true;
            notice=0;
            Debug.Log("RUA_ROOF_OK");
        }
    }
}
