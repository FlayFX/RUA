using UnityEngine;

namespace Porto
{
    public static class Street
    {
        static StreetContent current;

        public static void Build(Transform parent)
        {
            var district = new GameObject("Les quais");
            district.transform.SetParent(parent, false);
            var content = district.AddComponent<StreetContent>();
            new StreetBuilder(content).Construct();
            current = content;
        }

        public static void SetNight(float intensity)
        {
            if (current) current.Lights.SetNight(intensity);
        }
    }

    internal sealed partial class StreetBuilder
    {
        const int Ink = 0x233238, Iron = 0x344348, Brass = 0xc48e4e, Chalk = 0xffefd9,
                  Cream = 0xe7d5b7, Soil = 0x4e382f, Warm = 0xffd690;

        public void Construct()
        {
            Paving();
            Frontages();
            Avenue();
            Coupe(-16, 2.42f, 0xe66626, false);
            Coupe(14, -2.42f, 0x147785, true);
            Coupe(29, 2.42f, 0xe7e2cb, false);
            Coupe(-29, -2.42f, 0x98302c, true);
            Waterfront(1);
            Waterfront(-1);
            Grounding();
            Finish();
        }
    }
}
