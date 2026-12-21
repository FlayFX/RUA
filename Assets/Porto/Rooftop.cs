using UnityEngine;

namespace Porto
{
    // La Passerelle accueille la visite D108 dans le profil d’essai uniquement.
    internal static class Rooftop
    {
        internal static readonly Vector3 StreetDoor=new(26,0,52);
        internal static Vector3 Exit=>Rooms.RoofOrigin+new Vector3(-8.25f,-3.02f,0);
        internal static bool AtStreet(Vector3 p)=>Mathf.Abs(p.x-StreetDoor.x)<1.18f &&
            p.z>50.43f && p.z<53 && p.y>-.1f && p.y<.55f;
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
    }

    public sealed partial class Rua
    {
        bool EnterRoof(Member m,bool up)
        {
            if(!world.DrumTrial || !(up?Rooftop.AtStreet(m.pos):Rooftop.AtExit(m.pos)))return false;
            m.pos=up?Rooftop.Exit:Rooftop.StreetDoor+Vector3.up*.045f;
            m.yaw=up?90:180;
            if(m==me)ArriveRoof();
            return true;
        }

        void ArriveRoof()
        {
            Warp(me.pos,me.yaw);
            wish=Vector3.zero;
            pitch=world.OnRoof(me.pos)?-15:4;
            if(destination==RoofId)destination=0;
            FindFocus();
        }
    }
}
