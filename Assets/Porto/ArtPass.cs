using UnityEngine;

namespace Porto
{
    // Préférence visuelle locale, indépendante du monde et du réseau.
    internal static class ArtPass
    {
        internal const int Default = 3, Count = 5;
        internal static int Level { get; private set; } = Default;
        internal static readonly string[] Names =
            { "Origine", "Faubourg", "Ardoise", "Heure bleue", "Mauve", "Encre" };
        internal static void Select(int n) => Level = n >= 0 && n <= Count ? n : Default;
        internal static int Next(int step) => (Level + Count + 1 + step) % (Count + 1);
        internal static Color ColorOf(int hex) =>
            new Color32((byte)(hex >> 16), (byte)(hex >> 8), (byte)hex, 255);

        // Teinter les albédo par luminance avant éclairage. Les émissions restent indépendantes.
        internal static Color32 Paint(int hex)
        {
            Color c = ColorOf(hex);
            int style = Level;
            if (style == 0) return c;
            float light = .27f*c.r + .60f*c.g + .13f*c.b;
            bool leaves = c.g > c.r*1.04f && c.g > c.b*1.12f;
            Color ink = ColorOf(style switch {
                1=>0x211e24, 2=>0x132126, 3=>0x10192d, 4=>0x21172e, _=>0x0a1123
            });
            Color stone = ColorOf(style switch {
                1=>0xc1957b, 2=>0x93a3a0, 3=>0x829cb6, 4=>0xb18496, _=>0x718da7
            });
            Color paper = ColorOf(style switch {
                1=>0xf0ddba, 2=>0xe4d7bf, 3=>0xfce1bc, 4=>0xf6c8a7, _=>0xcddce0
            });
            if (leaves) stone = ColorOf(style switch {
                1=>0x828755, 2=>0x547c65, 3=>0x347573, 4=>0x44696a, _=>0x3d6477
            });
            float value = Mathf.InverseLerp(.055f,.98f,light);
            if (style==5) value = Mathf.Round(value * 8f) / 8f;
            var tint = value < .62f ? Color.Lerp(ink,stone,value/.62f)
                                    : Color.Lerp(stone,paper,(value-.62f)/.38f);
            return Color.Lerp(c,tint,style switch {1=>.36f,2=>.61f,3=>.28f,4=>.82f,_=>.97f});
        }
    }
}
