using UnityEngine;

namespace Porto
{
    internal static class GameType
    {
        static Font normal,heavy;
        public static Font Regular => normal?normal:normal=Read("CourierPrime-Regular");
        public static Font Bold => heavy?heavy:heavy=Read("CourierPrime-Bold");
        static Font Read(string name)
        {
            var embedded=Resources.Load<Font>("Fonts/"+name);
            if(embedded)return embedded;
            // Les deux emplacements de police du premier lecteur Preview sont conservés.
            return Resources.Load<Font>("Fonts/"+name.Replace("CourierPrime-", "Inter-"));
        }
    }
}
