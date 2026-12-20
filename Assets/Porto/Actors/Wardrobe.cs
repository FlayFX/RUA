namespace Porto
{
    // The original player/visitor numbers stay readable. In new saves each
    // category has a fixed decimal digit. Append options, never reorder them.
    public static class Wardrobe
    {
        public static readonly string[] Categories = {
            "Visage", "Coiffure", "Haut", "Bas", "Accessoire", "Sac"
        };

        static readonly string[][] Options = {
            new[] { "Nuit blanche", "Amande", "Ébène", "Poivre et sel", "Cacao", "Cuivré", "Fauve", "Noisette" },
            new[] { "Boucles en dégradé", "Raie de côté", "Chignon haut", "Cheveux ras", "Carré ondulé", "Tresses" },
            new[] { "Doudoune bitume", "Marcel noir", "Rugby délavé", "Denim brut", "Polo grenat", "Bomber sang-de-bœuf", "Sweat fumée", "T-shirt Éclipse" },
            new[] { "Cargo de surplus", "Jean déchiré", "Chino tabac", "Jogging à bande", "Jean anthracite" },
            new[] { "Aucun", "Verres fumés", "Casquette à l’envers", "Bonnet côtelé", "Bandana Crocs", "Lunettes rondes" },
            new[] { "Sacoche zippée", "Aucun", "Sac de coursier", "Sac compact" }
        };

        const int Start = 1000;
        static readonly int[] Digit = { 1, 10, 100, 1000, 10000, 100000 };
        static readonly int[] Presets = {
            0,       // 0, charcoal puffer and sling
            0,       // 1 is the shopkeeper, never a player option
            111121,  // 2
            123702,
            152313,
            102424,
            010535,
            104646,
            202215,
            100747,
            333252
        };

        static int Code(int look) => look >= Start ? look - Start : look < 0 ? 0 :
            Presets[look < 2 ? look : 2 + (look - 2) % (Presets.Length - 2)];

        public static bool IsValid(int look)
        {
            if (look < Start) return look == 0 || (look >= 2 && look <= 40);
            int code = look - Start;
            for (int i = 0; i < Options.Length; i++, code /= 10)
                if (code % 10 >= Count(i)) return false;
            return code == 0;
        }

        public static int Count(int category) => Options[category].Length;

        public static int Index(int look, int category) => Code(look) / Digit[category] % 10;

        public static string Label(int look, int category) => Options[category][Index(look, category)];

        public static int Cycle(int look, int category, int delta)
        {
            int n = Count(category), old = Index(look, category);
            int index = (old + delta % n + n) % n;
            if (old == index) return look;
            int code = Code(look) + (index - old) * Digit[category];
            for (int i = 0; i < Presets.Length; ++i)
                if (Presets[i] == code) return i;
            return Start + code;
        }
    }
}
