using UnityEngine;

namespace Porto
{
    public static partial class Rooms
    {
        // Local pivot on the floor, facing -Z. Each mesh and its single BoxCollider share a root.
        // Each shelf takes two crates at (±.31, y, 0) in rack space. Ignore the rack's own volume
        // for these eight sockets, keep checking neighbours and already occupied sockets.
        static readonly float[] ShelfY = { .18f, .70f, 1.22f, 1.74f };

        public static GameObject Furniture(int type, Transform parent)
        {
            if ((uint)type >= World.Names.Length) throw new System.ArgumentOutOfRangeException(nameof(type));
            Transform item = Child(parent, World.Names[type]);
            Render(item, assets.items[type]);
            item.GetComponent<Renderer>().renderingLayerMask |= InteriorLightMask;
            Solid(item, Vector3.up * (World.Size[type].y / 2), World.Size[type]);
            return item.gameObject;
        }

        static void Catalog()
        {
            // Les sources précédentes appartiennent au décor détruit lors du changement de style.
            System.Array.Clear(portableLights, 0, portableLights.Length);
            for (int type = 0; type < World.Names.Length; type++)
            {
                if(type>=World.GreenStart)
                {
                    if(IsLoft)assets.items[type]=SelectedPot(type-World.GreenStart);
                    continue;
                }
                if(type==3)
                {
                    var imported=AtelierMesh(type,"Lampadaire.ruamesh",0xFFE6A1);
                    if(imported){assets.items[type]=imported;continue;}
                }
                var s = new Shape();
                switch (type)
                {
                    case 0: Rack(s); break;
                    case 1: Crate(s); break;
                    case 2: Chair(s); break;
                    case 3: Lamp(s); break;
                    case 4: Closet(s); break;
                    case 5: Cactus(s); break;
                    case 6: Neon(s); break;
                    case 7: Speaker(s); break;
                    case 8: Sculpture(s); break;
                    case 9: Arcade(s); break;
                }
                if(type>=World.DecorStart)s.FitFootprint(World.Size[type]);
                assets.items[type] = s.Bake(World.Names[type]);
            }
        }

        const int Carbon = 0x181925, Lagoon = Glow | 0x31F6E4, Punch = Glow | 0xFF357A;

        internal static void DecorWindow(Transform shop, Transform shutter)
        {
            foreach (var sample in Street.Samples)
            {
                Display(shop, sample.type, V(sample.x, sample.height, .83f), sample.yaw);
                string tag = $"{World.Names[sample.type]}   {World.Cost[sample.type]} $";
                Lettering(shop, tag, sample.x, sample.height - .142f, .191f, .888f, .116f, Milk);
            }
            Lettering(shop, "COMPTOIR", 0, .592f, -.046f, 1.205f, .212f, Milk);
            Lettering(shop, "7 h  –  22 h", 0, .399f, -.046f, .776f, .107f, 0x7BECD8);
            Lettering(shutter, "FERMÉ", 0, 1.76f, -.012f, 1.08f, .305f, 0xFF8899);
            LightAt(shop, V(0, 2.25f, .074f), 0xFFDCBA, 3.2f, 3.02f);
            LightAt(shop, V(-3.49f, 2.247f, .262f), 0x86FCE9, 4.3f, 3.25f);
            LightAt(shop, V(3.49f, 2.247f, .262f), 0xFF93B5, 4.3f, 3.25f);
        }

        static void Cactus(Shape s)
        {
            // Pot de terre émaillé au col, avec une reprise sur le flanc.
            s.Disc(Oxide, 0, .022f, 0, .169f, .044f);
            s.Disc(Rock | 0xB96847, 0, .173f, 0, .156f, .28f, .228f, 32);
            s.Disc(Pine, 0, .301f, 0, .229f, .058f, .235f, 32);
            s.Disc(0xA67A4A, 0, .276f, 0, .231f, .01f, sides: 32);
            s.Disc(0x35292C, 0, .328f, 0, .207f, .013f);
            // Les éclats épousent les facettes du cône. La fissure s'amincit vers le fond.
            Vector3 Pot(float u, float y, bool lip = false)
            {
                int i = Mathf.FloorToInt(u);
                float r = lip ? .229f + (y - .272f) * (.006f / .058f)
                              : .156f + (y - .033f) * (.072f / .28f);
                Vector3 Point(int k) => V(Mathf.Sin(k * Mathf.PI / 16), 0, -Mathf.Cos(k * Mathf.PI / 16));
                return (Point(i) * (i + 1 - u) + Point(i + 1) * (u - i)) * (r + .0007f) + Vector3.up * y;
            }
            s.Panel(WoodWear, Pot(-2, .328f, true), Pot(-1.94f, .329f, true),
                Pot(-1.19f, .328f, true), Pot(-1.68f, .308f, true));
            s.Panel(Oxide, Pot(-1.95f, .317f, true), Pot(-1.94f, .317f, true),
                Pot(-1.67f, .305f, true), Pot(-1.72f, .3f, true));
            void Crack(float a, float h, float b, float high, float width) =>
                s.Panel(Heartwood, Pot(a, h), Pot(b, high), Pot(b + width, high), Pot(a + .7f * width, h));
            Crack(-1.42f, .17f, -1.64f, .211f, .049f);
            Crack(-1.64f, .211f, -1.42f, .231f, .066f);
            Crack(-1.42f, .231f, -1.69f, .272f, .088f);
            Crack(-1.42f, .231f, -1.07f, .246f, .042f);
            s.Panel(WoodWear, Pot(.08f, .078f), Pot(.37f, .086f), Pot(.96f, .083f), Pot(.44f, .081f));
            s.Panel(WoodWear, Pot(1, .08f), Pot(1, .083f), Pot(1.73f, .078f), Pot(1.12f, .079f));
            for (int i = 0; i < 13; i++)
            {
                var p = R(0, 137 * i, 0) * Vector3.right * (.103f + .023f * (i % 4));
                s.Oval(i % 2 == 0 ? Sand : Rosewood, p.x, .337f, p.z, .024f, .014f, .018f, steps: 8);
            }
            void Stem(float x, float y, float tip, float radius)
            {
                s.Rod(Jade, V(x, y, 0), V(x, tip, 0), radius);
                s.Oval(Jade, x, tip, 0, radius, radius, radius);
                for (int j = 0; j < 8; j++)
                {
                    var r = R(0, j * 45, 0) * Vector3.right * radius;
                    s.Rod(0x6FA96A, V(x, y, 0) + r, V(x, tip, 0) + r, .006f, sides: 6);
                }
            }
            Stem(0, .33f, .838f, .082f);
            for (int side = -1; side <= 1; side += 2)
            {
                float x = side * .196f, y = side > 0 ? .466f : .563f;
                s.Rod(Jade, V(0, y, 0), V(x, y + .049f, 0), .06f, .053f);
                s.Oval(Jade, x, y + .049f, 0, .054f, .054f, .054f);
                Stem(x, y + .05f, y + .204f, .053f);
                for (int j = -1; j <= 1; j++)
                    s.Oval(0xF45065, x + j * .02f, y + .268f, 0, .014f, .03f, .017f, roll: -32 * j, steps: 10);
                s.Oval(Gold, x, y + .288f, -.012f, .012f, .011f, .012f);
            }
        }

        static void Neon(Shape s)
        {
            s.Disc(Rock | 0x292D34, 0, .034f, 0, .16f, .068f, .148f, 36);
            s.Disc(Punch, 0, .058f, 0, .152f, .008f, sides: 36);
            s.Disc(0x9A7449, 0, .074f, 0, .123f, .014f);
            // Petit interrupteur à bascule dans une platine de laiton terni.
            s.Box(Zinc, 0, .083f, -.076f, .069f, .008f, .049f);
            s.Box(Soot, 0, .087f, -.076f, .036f, .004f, .039f);
            s.Box(Chalk, 0, .091f, -.076f, .029f, .012f, .032f, pitch: 13);
            s.Panel(Oxide, V(-.091f, .0817f, -.063f), V(-.068f, .0817f, -.059f),
                V(-.045f, .0817f, -.079f), V(-.064f, .0817f, -.079f));
            // Deux douilles en bakélite cerclées, cathode chaude et cathode froide.
            for (int side = -1; side <= 1; side += 2)
            {
                float x = .077f * side;
                s.Disc(Carbon, x, .127f, 0, .038f, .10f);
                s.Disc(Zinc, x, .09f, 0, .043f, .013f, .039f, 16);
                s.Disc(Zinc, x, .145f, 0, .04f, .009f, sides: 16);
                s.Rod(side < 0 ? Oxide : WornSteel, V(x, .122f, -.036f), V(x, .122f, -.041f), .006f, sides: 6);
                s.Disc(WornSteel, side * .026f, .087f, -.076f, .004f, .003f, sides: 6);
                s.Disc(Brass, x, .173f, 0, .039f, .017f);
                s.Disc(side < 0 ? Lagoon : Punch, x, .779f, 0, .022f, 1.204f);
            }
            Vector3 Arc(int j) => V(-.077f * Mathf.Cos(j * Mathf.PI / 16), 1.381f + .077f * Mathf.Sin(j * Mathf.PI / 16), 0);
            for (int i = 0; i < 16; i++)
            {
                int tint = i < 6 ? Lagoon : i > 9 ? Punch : Glow | Milk;
                s.Rod(tint, Arc(i), Arc(i+1), .022f);
                var p = Arc(i+1);
                s.Oval(tint, p.x, p.y, 0, .022f, .022f, .022f, steps: 10);
            }
        }

        static void Speaker(Shape s)
        {
            s.Box(Carbon, 0, .026f, 0, .512f, .052f, .38f, .012f);
            s.Box(Grain | 0x844432, 0, .45f, .023f, .576f, .82f, .434f, .02f);
            s.Box(Carbon, 0, .45f, -.193f, .534f, .772f, .032f, .014f);
            // Coins en tôle rapportés. Chaque patte est repliée sur le retour du placage.
            for (int side = -1; side <= 1; side += 2)
            for (int end = -1; end <= 1; end += 2)
            {
                float x = .253f * side, y = .45f + end * .352f;
                s.Box(IronCast, x, y, -.204f, .052f, .054f, .018f);
                s.Box(Zinc, .281f * side, y, -.182f, .018f, .054f, .046f);
                s.Rod(side == end ? WornSteel : Oxide, V(x, y, -.211f), V(x, y, -.217f), .007f, sides: 6);
                WearMark(s, WornSteel, x, y + end * .02f, -.2137f, .029f, .003f, end * .003f);
            }
            s.Panel(WoodWear, V(.2886f, .287f, -.151f), V(.2886f, .313f, .021f),
                V(.2886f, .309f, .003f), V(.2886f, .282f, -.158f));
            s.Panel(Heartwood, V(-.2886f, .746f, -.121f), V(-.2886f, .721f, .041f),
                V(-.2886f, .726f, .052f), V(-.2886f, .752f, -.11f));
            WearMark(s, Zinc, -.148f, .787f, -.2096f, .093f, .003f, -.014f);
            void Cone(float y, float r)
            {
                void Rim(int c, float a, float b, float radius, float end)
                    => s.Rod(c, V(0, y, a), V(0, y, b), r * radius, r * end, 36);
                Rim(0xAF8453, -.206f, -.218f, 1, .99f);
                Rim(Ink, -.218f, -.233f, .944f, .90f);
                Rim(Canvas | 0x22242B, -.233f, -.235f, .8f, .80f);
                s.Oval(0x586376, 0, y, -.232f, .422f * r, .422f * r, .008f, steps: 24);
                for (int i = 0; i < 6; i++)
                {
                    var pos = R(0, 0, i * 60) * Vector3.up * (r * .914f);
                    s.Rod(i == 3 ? Oxide : WornSteel, V(pos.x, y + pos.y, -.222f), V(pos.x, y + pos.y, -.236f), .006f, sides: 8);
                    s.Box(Steel, pos.x, y + pos.y, -.2365f, .009f, .0015f, .001f, roll: i * 47);
                }
            }
            Cone(.327f, .216f);
            Cone(.686f, .109f);
            for (int i = 0; i < 4; i++)
                s.Box(i == 3 ? Punch : Lagoon, .172f, .63f + .018f * i, -.211f, .064f, .008f, .006f);
        }

        static void Sculpture(Shape s)
        {
            // Soleil rouge et orbites brasées, remontés sur un socle en fonte.
            s.Disc(IronCast, 0, .042f, 0, .252f, .084f, .221f, 32);
            s.Disc(0xAF8453, 0, .088f, 0, .221f, .012f, .203f, 32);
            s.Disc(Ink, 0, .16f, 0, .116f, .132f, .051f);
            // Cartouche riveté suivant la pente du piédestal.
            s.Box(Zinc, 0, .043f, -.232f, .146f, .049f, .022f, pitch: 20);
            s.Box(0xAF8453, 0, .046f, -.243f, .132f, .041f, .003f, pitch: 20);
            s.Box(IronCast, 0, .051f, -.244f, .077f, .004f, .003f, pitch: 20);
            s.Box(IronCast, 0, .042f, -.247f, .051f, .003f, .003f, pitch: 20);
            for (int side = -1; side <= 1; side += 2)
            {
                s.Rod(side < 0 ? Oxide : WornSteel, V(.055f * side, .046f, -.242f),
                    V(.055f * side, .048f, -.249f), .004f, sides: 8);
                s.Disc(Enamel, .149f * side, .095f, 0, .009f, .008f, sides: 6);
            }
            s.Disc(Enamel, 0, .231f, 0, .046f, .017f, .025f, 16);
            s.Rod(Brass, V(0, .22f, 0), V(0, .613f, 0), .014f);
            s.Oval(0xE05538, 0, .62f, 0, .126f, .126f, .126f, steps: 28);
            for (int k = -1; k <= 1; k += 2)
            {
                Vector3 Orbit(int i)
                {
                    float a = i * Mathf.PI / 20;
                    return V(.211f * Mathf.Cos(a), .62f + .383f * Mathf.Sin(a), k * .167f * Mathf.Cos(a));
                }
                for (int j = 0; j < 40; j++)
                {
                    Vector3 a = Orbit(j), b = Orbit(j+1), d = (b - a).normalized * .002f;
                    s.Rod(k == 1 ? Brass : Jade, a - d, b + d, .016f, sides: 8);
                    if (j == (k > 0 ? 22 : 36))
                        s.Rod(k > 0 ? Enamel : 0xAF8453, a, b, .0179f, sides: 10);
                }
            }
            s.Oval(Glow | Gold, .211f, .62f, -.167f, .047f, .047f, .047f);
        }

        static void Arcade(Shape s)
        {
            s.Box(Ink, 0, .042f, .002f, .681f, .084f, .538f, .014f);
            s.Box(Rock | 0x21222D, 0, .478f, .018f, .723f, .82f, .62f, .022f);
            s.Box(0x32304B, 0, 1.303f, .127f, .717f, .917f, .455f, .024f);
            s.Box(Ink, 0, .89f, -.015f, .76f, .097f, .69f, .024f);
            s.Box(Lagoon, 0, .891f, -.354f, .704f, .014f, .009f);
            s.Box(Carbon, 0, 1.701f, .039f, .76f, .198f, .639f, .024f);
            s.Box(Punch, 0, 1.704f, -.28f, .682f, .112f, .012f, .005f);
            for (int k = -1; k <= 1; k += 2)
            {
                s.Box(0x493967, k * .355f, 1.284f, .057f, .048f, .726f, .576f, .018f);
                s.Box(Punch, k * .355f, 1.282f, -.231f, .015f, .692f, .009f);
                s.Box(Punch, k * .309f, .454f, -.294f, .012f, .77f, .006f);
                for (int j = 0; j < 3; j++)
                    s.Box(Carbon, k * (.157f + j * .053f), 1.704f, -.288f, .024f, .106f, .007f, roll: -29);
                s.Box(Brass, .076f * k, .642f, -.301f, .084f, .112f, .026f, .009f);
                s.Box(Carbon, .076f * k, .647f, -.315f, .051f, .013f, .006f);
            }
            // Trappe de caisse, deux retours de monnaie et plinthe marquée par les chaussures.
            s.Box(Soot, 0, .524f, -.294f, .383f, .49f, .008f);
            s.Box(IronCast, 0, .524f, -.298f, .362f, .471f, .006f);
            s.Box(Zinc, 0, .152f, -.294f, .562f, .103f, .01f);
            s.Rod(WornSteel, V(0, .53f, -.299f), V(0, .53f, -.31f), .016f);
            s.Box(Soot, 0, .53f, -.311f, .004f, .018f, .003f);
            for (int side = -1; side <= 1; side += 2)
            {
                float x = side * .076f;
                s.Box(Zinc, x, .391f, -.304f, .109f, .091f, .013f);
                s.Box(Soot, x, .394f, -.312f, .088f, .066f, .006f);
                s.Box(WornSteel, x, .412f, -.315f, .086f, .031f, .006f, pitch: -14);
                s.Box(Zinc, side * .347f, .157f, -.28f, .036f, .123f, .034f);
                for (int end = -1; end <= 1; end += 2)
                    s.Rod(end < 0 ? Oxide : WornSteel, V(side * .159f, .524f + end * .21f, -.299f),
                        V(side * .159f, .524f + end * .21f, -.305f), .006f, sides: 6);
                WearMark(s, WornSteel, side * .27f, .923f, -.3595f, .096f, .004f, -.002f);
                WearMark(s, Oxide, side * .347f, .114f, -.2976f, .027f, .008f, side * .005f);
            }
            WearMark(s, WornSteel, -.134f, .142f, -.2996f, .178f, .006f, .019f);
            WearMark(s, IronCast, -.158f, .136f, -.2996f, .111f, .005f, .012f);
            WearMark(s, Oxide, .186f, .122f, -.2996f, .094f, .004f, -.006f);
            WearMark(s, Zinc, -.227f, .648f, -.2926f, .057f, .004f, -.041f);
            s.Disc(Zinc, -.162f, .94f, -.245f, .068f, .008f);
            s.Disc(Carbon, -.162f, .946f, -.245f, .059f, .022f);
            s.Disc(Brass, -.162f, .99f, -.245f, .009f, .089f);
            s.Oval(0xEF275F, -.162f, 1.059f, -.245f, .036f, .036f, .036f);
            for (int j = 0; j < 3; j++)
                s.Disc(j == 2 ? Punch : Lagoon, .065f + j * .078f, .949f, -.27f + j * .022f, .029f, .026f);
            // Écran encastré et soleil rayé au-dessus de la grille en perspective.
            s.Box(Carbon, 0, 1.283f, -.116f, .661f, .624f, .079f, .034f);
            s.Box(Glow | 0x211332, 0, 1.288f, -.156f, .566f, .45f, .014f, .006f);
            s.Oval(Glow | Gold, 0, 1.351f, -.164f, .126f, .126f, .004f, steps: 32);
            for (int j = 0; j < 5; j++)
            {
                s.Box(Glow | 0x211332, 0, 1.24f + .024f * j, -.17f, .257f, .018f - j * .003f, .005f);
                s.Box(Punch, 0, 1.226f - .009f * j * j, -.175f, .56f, .005f, .004f);
            }
            for (int j = -3; j <= 3; j++)
                s.Rod(Lagoon, V(.018f * j, 1.225f, -.177f), V(.093f * j, 1.07f, -.177f), .0024f, sides: 6);
        }
    }
}
