using UnityEngine;

namespace Porto
{
    // Cotes locales communes au rendu, au placement et aux contrôles de la session.
    internal static class Station
    {
        internal const float Height=4.2f;
        // 96 m² intérieurs, ratio 4:3. La table demeure au centre du plan.
        internal const float Width=11.3137085f, Depth=Width*.75f;
        internal const float West=-6-Width/2, East=-6+Width/2, North=-10+Depth/2, South=-10-Depth/2;
        internal const float BedX=-8.70f, BedZ=South+.90f;
        internal const float StairX=-13, StreetZ=-5.25f, GateZ=-11.7f, StairRun=5.64f;
        internal const float HallWidth=12.2f;
        internal static readonly Vector3 Offset=new(-9,0,-16.75f);
        internal static Vector3 At(float x,float y,float z)=>Offset+new Vector3(x,y,z);
        // Repère des sanitaires conservé lors de l'agrandissement du studio.
        internal static Vector3 Bath(float x,float z)=>At(West+10+x,Height,North+7+z);
        internal static readonly Vector3 Park=new(-6,.06f,9);
        internal static readonly Vector3 Foot=At(StairX,.025f,StreetZ+.5f);
        internal static readonly Vector3 Gate=At(West-.08f,Height,GateZ);
        internal static readonly Vector3 Approach=At(StairX,Height,GateZ);
        internal static readonly Vector3 Landing=At(-10.7f,Height,GateZ);
        internal const float TabletZ=-10.72f;
        internal static readonly Vector3 Tablet=At(West+.059f,Height+1.49f,TabletZ);
        internal static readonly Vector3 Parcel=At(-9.85f,Height,-10.45f);
        internal static readonly Vector3 Seat=At(-6,Height,-11.03f);
        internal static readonly Vector3 Stand=At(-5.12f,Height+.03f,-11.04f);
        internal static readonly Vector3 Bedside=At(BedX+.12f,Height+.02f,BedZ+1.21f);

        internal static bool Upstairs(Vector3 p)=>p.y>=Height-.09f && p.x>Offset.x+West && p.x<Offset.x+East &&
            p.z>Offset.z+South && p.z<Offset.z+North;
        internal static bool Inside(Vector3 p)=>Mathf.Abs(p.x-(Offset.x-6))<HallWidth/2 &&
            p.z<Offset.z+StreetZ && p.z>Offset.z+StreetZ-10.8f;
        internal static bool AtGate(Vector3 p)=>Mathf.Abs(p.z-Gate.z)<.74f && Mathf.Abs(p.y-Height)<.26f &&
            p.x<Gate.x+.03f && p.x>Gate.x-1.86f;

        // Depuis le trottoir, la volée extérieure dessert directement le palier.
        // Seule la dernière traversée, vers l'est, réclame la clé.
        internal static readonly Vector3[] Trail={
            new(-6,0,-4.68f),new(-9.32f,0,-4.68f),new(-9.32f,0,-18),
            new(Foot.x,0,-18),Foot,Approach,Landing
        };
        internal static int Progress(Vector3 p)
        {
            if(p.z> -6)return 0;
            if(p.z> -14)return 1;
            if(Upstairs(p))return 6;
            if(Inside(p) && p.y<1.6f || p.z> -18 || p.z<Approach.z-1.05f ||
                p.x<Foot.x-.9f || p.x>Foot.x+1.86f)return 2;
            if(p.z>Foot.z)return 3;
            return AtGate(p) || p.z<=Approach.z ? 5 : 4;
        }

        internal static bool Walkable(Vector3 p,bool unlocked)
        {
            float travel=Offset.z+StreetZ-p.z;
            // La volée et le palier restent publics. Exclure le dessous de la rampe,
            // y compris pour les positions reçues d'un invité.
            if(Inside(p) && p.y<1.6f)return true;
            if(travel>=-.08f && travel<7.5f && p.x>Foot.x-.9f && p.x<=Offset.x+West)
            {
                if(p.x>Foot.x+.9f && (travel<5.72f || travel>7.18f))return false;
                float floor=Height*Mathf.Clamp01(travel/StairRun);
                return p.y>=floor-.20f && (unlocked || p.x<Gate.x);
            }
            if(Inside(p))return unlocked && Upstairs(p);
            if(p.y>=1.6f)return false;
            return (p.x> -11.7f && p.x< -6.95f && p.z>=-14.1f && p.z< -6) ||
                   (p.x> -26 && p.x<1 && p.z>=-22.1f && p.z<=-13.9f);
        }
    }
}
