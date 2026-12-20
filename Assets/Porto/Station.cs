using UnityEngine;

namespace Porto
{
    // Repère de la parcelle. Le hangar et le studio utilisent les mêmes cotes locales.
    internal static class Station
    {
        internal const float Height=4.2f;
        internal static readonly Vector3 Offset=new(-9,0,-16);
        internal static Vector3 At(float x,float y,float z)=>Offset+new Vector3(x,y,z);
        internal static readonly Vector3 Park=new(-6,.06f,9);
        internal static readonly Vector3 Gate=At(-9.47f,0,-15.08f);
        internal static readonly Vector3 Approach=At(-9.47f,.025f,-15.86f);
        internal static readonly Vector3 Landing=At(-9.47f,Height,-9.29f);
        internal static readonly Vector3 Parcel=At(-8.42f,Height,-9.91f);
        internal static readonly Vector3 Seat=At(-6,Height,-11.03f);
        internal static readonly Vector3 Stand=At(-5.12f,Height+.03f,-11.04f);
        internal static bool Upstairs(Vector3 p)=>p.y>=Height-.09f && p.x>-19 && p.x< -11 && p.z> -29 && p.z< -23;
        internal static bool Inside(Vector3 p)=>p.x> -20 && p.x< -10 && p.z< -22 && p.z> -32.8f;
        internal static bool AtGate(Vector3 p)=>Mathf.Abs(p.x-Gate.x)<.81f && p.y<1.4f &&
            p.z<Gate.z+.1f && p.z>Gate.z-1.73f;
        // De la sortie du jardin jusqu'au palier. Seuls les deux derniers tronçons
        // se superposent en plan, on les distingue par l'altitude du personnage.
        internal static readonly Vector3[] Trail={
            new(-6,0,-4.68f),new(-9.32f,0,-4.68f),new(-9.32f,0,-18),
            new(-17,0,-18),new(-17,0,-31.86f),Approach,Landing
        };
        internal static int Progress(Vector3 p)
        {
            if(p.z> -6)return 0;
            if(p.z> -14)return 1;
            if(p.z> -22)return 2;
            if(Upstairs(p)||p.x< -18 && p.z> -31.1f && p.y>.03f)return 5;
            return p.z> -31.37f ? 3 : 4;
        }

        internal static bool Walkable(Vector3 p,bool unlocked)
        {
            if(Inside(p))return p.y<1.6f || unlocked;
            if(p.y>=1.6f)return false;
            // Continuité de la chaussée, y compris les deux joints de la ruelle.
            return (p.x> -11.7f && p.x< -6.95f && p.z>=-14.1f && p.z< -6) ||
                   (p.x> -26 && p.x<1 && p.z>=-22.1f && p.z<=-13.9f);
        }
    }
}
