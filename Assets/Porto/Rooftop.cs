using UnityEngine;

namespace Porto
{
    // La Passerelle accueille la visite D108 dans le profil d’essai uniquement.
    internal static class Rooftop
    {
        internal static readonly Vector3 StreetDoor=new(26,0,52);
        internal static Vector3 Exit=>Rooms.RoofOrigin+new Vector3(-8.25f,-3.02f,0);
        internal static readonly Vector3 RocksDoor=new(0,0,53);
        internal static Vector3 Door(int villa)=>villa==1?StreetDoor:RocksDoor;
        internal static Vector3 Origin(int villa)=>Door(villa)+new Vector3(0,.13f,1);
        internal static Vector3 Vestibule(int villa)=>Origin(villa)+new Vector3(0,.04f,1.65f);
        internal static Vector3 Service=>Origin(1)+new Vector3(-5.1f,.04f,9.4f);

        internal static bool AtStreet(Vector3 p,int villa=1)
        {
            var d=p-Door(villa);
            return Mathf.Abs(d.x)<1.18f && d.z> -1.57f && d.z<1 && d.y>-.1f && d.y<.55f;
        }
        internal static bool AtInsideDoor(Vector3 p,int villa)
        {
            var d=p-Vestibule(villa);
            return Mathf.Abs(d.x)<1.06f && d.z>=-1 && d.z<=.83f && Mathf.Abs(d.y)<.52f;
        }
        internal static bool AtService(Vector3 p)
        {
            var d=p-Service;
            return Mathf.Abs(d.x)<.95f && d.z>=-.91f && d.z<1 && Mathf.Abs(d.y)<.52f;
        }
        internal static bool AtExit(Vector3 p)
        {
            var d=p-Exit;
            return Mathf.Abs(d.x)<.59f && d.z>=-1.18f && d.z<.61f && Mathf.Abs(d.y)<.41f;
        }

        // Volume des pieds du personnage. On ne relève pas la limite de toute la ville.
        internal static bool Contains(Vector3 p)
        {
            var q=p-Rooms.RoofOrigin;
            if(q.x < -8.82f || q.x>3 || Mathf.Abs(q.z)>2.5f)return false;
            if(q.x < -3 && (q.z>.63f || q.z<(q.x < -7.68f ? -1.24f : -.63f)))return false;
            float y=Mathf.Lerp(-3.06f,0,(q.x+7.68f)/4.68f);
            // En sautant vers le bas, l’escalier descend plus vite que les pieds.
            // Borner la trajectoire par rapport au plateau et non à la marche suivante.
            return q.y>=y-.18f && q.y<=1.61f && q.y<=y+3.08f;
        }
    }

    public sealed partial class World
    {
        internal bool OnRoof(Vector3 p)=>DrumTrial && p.y>6 && Rooftop.Contains(p);

        // Le porche reste à l’extérieur. Aucun passage entre ces volumes par « walk ».
        internal int InVilla(Vector3 p)
        {
            if(!DrumTrial || p.z<53 || p.y<.09f || p.y>1.80f)return 0;
            int villa=p.x>13?1:2;
            var local=p-Rooftop.Origin(villa);
            return Mathf.Abs(local.x)<(villa==1?6:6.5f) && local.z>.5f && local.z<10.5f?villa:0;
        }
        internal int VisitZone(Vector3 p)=>OnRoof(p)?3:InVilla(p);
    }

    public sealed partial class Rua
    {
        enum Passage { FromRoof, ToRoof, FrontDoor, ToStreet }

        // L’hôte déduit lui-même la maison et le point d’arrivée.
        bool TakePassage(Member m,Passage step)
        {
            if(!world.DrumTrial)return false;
            int villa=world.InVilla(m.pos);
            switch(step)
            {
                case Passage.FrontDoor:
                    int id=Rooftop.AtStreet(m.pos)?1:Rooftop.AtStreet(m.pos,2)?2:0;
                    if(id==0)return false;
                    m.pos=Rooftop.Vestibule(id);m.yaw=0;
                    break;
                case Passage.ToStreet:
                    if(villa==0 || !Rooftop.AtInsideDoor(m.pos,villa))return false;
                    m.pos=Rooftop.Door(villa)+Vector3.up*.045f;m.yaw=180;
                    break;
                case Passage.ToRoof:
                    if(villa!=1 || !Rooftop.AtService(m.pos))return false;
                    m.pos=Rooftop.Exit;m.yaw=90;
                    break;
                case Passage.FromRoof:
                    if(!Rooftop.AtExit(m.pos))return false;
                    m.pos=Rooftop.Service;m.yaw=180;
                    break;
                default:return false;
            }
            if(m==me)ArriveRoof();
            return true;
        }

        void ArriveRoof()
        {
            int id=world.InVilla(me.pos);
            Rooms.ShowVilla(id);
            Warp(me.pos,me.yaw);
            wish=Vector3.zero;
            pitch=world.OnRoof(me.pos)?-15:4;
            if(destination==(id==2?RocksId:RoofId) && (id!=0 || world.OnRoof(me.pos)))destination=0;
            FindFocus();
        }

        bool FindPassage(Vector3 pos)
        {
            if(!world.DrumTrial)return false;
            if(player.forward.z>.3f)
            {
                if(Rooftop.AtStreet(pos)||Rooftop.AtStreet(pos,2))
                {focus="villa";tip=Rooftop.AtStreet(pos)?"Entrer · La Passerelle":"Entrer · Les Roches";return true;}
                if(Rooftop.AtService(pos))
                {focus="roof";tip="Accéder au toit";return true;}
            }
            if(player.forward.z<-.25f)
            {
                if(Rooftop.AtExit(pos))
                {focus="downstairs";tip="Retour au séjour";return true;}
                int villa=world.InVilla(pos);
                if(villa!=0 && Rooftop.AtInsideDoor(pos,villa))
                {focus="street";tip="Retour à la rue";return true;}
            }
            return false;
        }
    }
}
