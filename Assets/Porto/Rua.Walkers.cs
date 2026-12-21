using UnityEngine;

namespace Porto
{
    public sealed partial class Rua
    {
        // Les neuf silhouettes du centre, sur les deux trottoirs et le mail du jardin.
        // Les deux sens de marche ont leur propre file pour éviter les face-à-face.
        static readonly Walk MarketWalk=new(0,24,15,(-26,4.68f),(30,4.68f),(30,3.36f),(-26,3.36f),(-26,4.68f));
        static readonly Walk ArchivesWalk=new(0,24,15,(30,-4.56f),(-26,-4.56f),(-26,-3.65f),(30,-3.65f),(30,-4.56f));
        static readonly Walk GardenWalk=new(0,24,30,(-6.56f,-2.5f),(-6.56f,24),(-5.52f,24),(-5.52f,-2.5f),(-6.56f,-2.5f));
        static readonly float[] CentrePhases={10,23,13,54,34,87,58,37,82};

        // Début, fin (heures), nombre de trajets dans ce créneau, puis les seuils et
        // virages (x,z). Les arrêts au bout d'une rue s'effectuent devant une entrée.
        static readonly Walk[] Walks={
            MarketWalk,ArchivesWalk,GardenWalk,ArchivesWalk,MarketWalk,ArchivesWalk,MarketWalk,GardenWalk,MarketWalk,
            // Les Forges, maison de quartier et vitrines des Serres.
            new(6.25f,22.5f,48,(-79.5f,5.85f),(-79.5f,5),(-60,5),(-60,6.85f)),
            new(8,20.5f,32,(-70,27.85f),(-70,27.1f),(-61,27.1f),(-61,26),(-55,26),(-55,27.1f),(-49,27.1f),(-49,27.85f)),
            new(7,21.5f,46,(-62,-5.1f),(-62,-4.08f),(-43,-4.08f),(-43,-5.1f)),
            // Équipes du garage et des entrepôts, tôt le matin.
            new(5.5f,19,26,(-80.1f,-31.77f),(-80.1f,-23.92f),(-43,-23.92f),(-43,-25)),
            new(5,17.5f,17,(-77,-51),(-77,-49.41f),(-21,-49.41f),(-21,-51)),
            // Les murets des villas et des maisons du sud descendent jusqu'à la bordure.
            // Traverser face aux portails et marcher sur les trottoirs d'en face.
            new(7.5f,19.75f,16,(-74,51.8f),(-74,40.6f),(-49,40.6f),(-49,53.8f)),
            new(6.75f,21,20,(-23,50.8f),(-23,40.6f),(0,40.6f),(0,52.8f)),
            new(9,19,15,(26,51.8f),(26,41.45f),(49,41.45f),(49,51.8f)),
            new(6,23,14,(1,-51.8f),(1,-42),(76,-42),(76,-51.8f)),
            new(7.5f,21.25f,18,(37,-28.8f),(37,-26.85f),(40.6f,-26.85f),(40.6f,-20.3f),(74,-20.3f),(74,-28.8f)),
            new(7,23.75f,42,(54,28.8f),(54,28),(73,28),(73,29.8f)),
            // Traversée protégée de la gare.
            new(5.75f,23.25f,60,(-10.45f,-10),(-9.3f,-10),(-9.3f,-21.05f),(-15,-21.05f)),
            // Sorties de nuit. Le troisième trajet emprunte le passage piéton à l'ouest du Silo.
            new(17,5,32,(50,5.12f),(50,3.51f),(71,3.51f),(71,5.12f)),
            new(19.25f,4,24,(51,-5.12f),(51,-3.55f),(72,-3.55f),(72,-5.12f)),
            new(21.5f,3.25f,21,(44,-4.92f),(44,-3.55f),(40.27f,-3.55f),(40.27f,3.51f),(46,3.51f),(46,4.92f)),
            // Quatre promenades entre deux accès voisins sans couper la rocade.
            QuayWalk(0,7.5f,19,11),QuayWalk(2,8,22,11),
            QuayWalk(4,6.25f,18,14),QuayWalk(6,8.75f,21.25f,10)
        };

        static Walk QuayWalk(int index,float from,float until,int trips)
        {
            var a=CityPlan.QuayPaths[index];
            var b=CityPlan.QuayPaths[index+1];
            float bank=a.y>0?CityPlan.Towpath+.7f:-CityPlan.Towpath-.7f;
            float start=a.y>0?a.y+4.16f:a.z-4.16f;
            return new Walk(from,until,trips,(a.x,start),(a.x,bank),(b.x,bank),(b.x,start));
        }

        sealed class Walk
        {
            readonly Vector3[] path;
            readonly float[] meters;
            readonly float start,span,leg,pace,length;
            readonly bool loop;

            internal Walk(float from,float until,int trips,params (float x,float z)[] points)
            {
                start=from*60;
                span=(until>from?until-from:24+until-from)*60;
                leg=span/trips;
                path=new Vector3[points.Length];
                meters=new float[points.Length];
                for(int i=0;i<points.Length;i++)
                {
                    path[i]=V(points[i].x,0,points[i].z);
                    if(i>0)meters[i]=meters[i-1]+Vector3.Distance(path[i-1],path[i]);
                }
                loop=path[0]==path[path.Length-1];
                length=meters[meters.Length-1];
                pace=length/(loop?leg:leg-3);
            }

            // Vérification continue de chaque tronçon rectiligne contre le décor construit,
            // y compris les vitrines, garde-corps, arbres et voitures. Le joueur est en couche 2.
            internal bool Clear()
            {
                for(int i=1;i<path.Length;i++)
                {
                    Vector3 a=path[i-1],b=path[i];
                    var half=V(.34f+Mathf.Abs(b.x-a.x)*.5f,.9f,.34f+Mathf.Abs(b.z-a.z)*.5f);
                    if(!Physics.CheckBox((a+b)*.5f+Vector3.up,half,Quaternion.identity,~4,QueryTriggerInteraction.Ignore))continue;
                    Debug.LogWarning($"RUA_WALK_BLOCKED {a} -> {b}");
                    return false;
                }
                return true;
            }

            Vector3 Point(float d)
            {
                d=loop?Mathf.Repeat(d,length):Mathf.Clamp(d,0,length);
                int i=1;
                while(i<meters.Length-1 && meters[i]<d)i++;
                return Vector3.Lerp(path[i-1],path[i],Mathf.InverseLerp(meters[i-1],meters[i],d));
            }

            internal bool At(float minute,out Vector3 p,out float yaw,out float speed)
            {
                float elapsed=Mathf.Repeat(minute-start,1440);
                p=default;yaw=speed=0;
                if(elapsed>=span)return false;
                float t=Mathf.Repeat(elapsed,leg*2);
                bool back=!loop && t>=leg;
                if(t>=leg)t-=leg;
                float d=Mathf.Min(length,t*pace);
                speed=d<length?pace:0;
                if(back)d=length-d;
                p=Point(d);
                // Tourner progressivement en approchant du coin puis avant de repartir.
                var facing=Point(d+.42f)-Point(d-.42f);
                yaw=Mathf.Atan2(facing.x,facing.z)*Mathf.Rad2Deg;
                if(back)yaw+=180;
                if(!loop && span-elapsed>.85f)yaw+=Mathf.SmoothStep(0,180,(t-leg+.85f)/.85f);
                return true;
            }
        }

        readonly bool[] walkClear=new bool[Walks.Length];
        Transform checkedScenery;
        float walkMinute;

        void MoveWalkers(float dt)
        {
            // BuildScenery a déjà synchronisé les colliders. Refaire le contrôle après F7.
            if(checkedScenery!=scenery)
            {
                checkedScenery=scenery;
                if(Rooms.IsLoft)
                    for(int i=0;i<Walks.Length;i++)walkClear[i]=Walks[i].Clear();
            }
            // Une minute de jeu par seconde. Lisser les instantanés de l'hôte entre deux envois.
            float minute=Running?world.minute:simTime;
            if(Running && party.Visiting)
            {
                float lag=Mathf.Repeat(minute-walkMinute-dt+720,1440)-720;
                if(Mathf.Abs(lag)<.5f)minute=Mathf.Repeat(walkMinute+dt+lag*Mathf.Clamp01(dt*6),1440);
            }
            walkMinute=minute;
            for(int i=0;i<walkers.Length;i++)
            {
                var rig=walkers[i];
                bool centre=i<CentrePhases.Length;
                if(!Rooms.IsLoft && centre)
                {
                    if(!rig.gameObject.activeSelf)rig.gameObject.SetActive(true);
                    continue;
                }
                if(!Rooms.IsLoft || !walkClear[i] || (!Running&&!centre) ||
                    !Walks[i].At(minute+(centre?CentrePhases[i]:0),out var p,out float yaw,out float speed) ||
                    (!centre && (player.position-p).sqrMagnitude>84*84))
                {
                    if(rig && rig.gameObject.activeSelf)rig.gameObject.SetActive(false);
                    continue;
                }
                if(!rig)walkers[i]=rig=Citizen.Create(map,Wardrobe.Cycle(i+2,2,i/9+1));
                if(!rig.gameObject.activeSelf)rig.gameObject.SetActive(true);
                bool garden=p.x> -23 && p.x< -1 && p.z> -3.35f && p.z<20.6f;
                bool station=p.z< -6 && p.z>=-22 && p.x>=-26 && p.x<=1;
                p.y=garden?.022f:Mathf.Abs(p.z)>68?-.006f:
                    station||Mathf.Abs(p.z)<3.4f||Mathf.Abs(p.z)>49?.004f:-.014f;
                rig.transform.SetPositionAndRotation(p,Quaternion.Euler(0,yaw,0));
                rig.Pose(Paused?0:speed,false);
            }
        }
    }
}
