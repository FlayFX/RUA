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
            Solid(item, Vector3.up * (World.Size[type].y / 2), World.Size[type]);
            return item.gameObject;
        }

        static void Catalog()
        {
            for (int type = 0; type < World.Names.Length; type++)
            {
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
            // Patinated clay pot, glazed lip, pebbles and a ribbed saguaro.
            s.Disc(Walnut, 0, .022f, 0, .169f, .044f);
            s.Disc(Clay, 0, .173f, 0, .156f, .28f, .228f, 32);
            s.Disc(Pine, 0, .301f, 0, .229f, .058f, .235f, 32);
            s.Disc(Brass, 0, .276f, 0, .231f, .01f, sides: 32);
            s.Disc(0x35292C, 0, .328f, 0, .207f, .013f);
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
            s.Disc(Carbon, 0, .034f, 0, .16f, .068f, .148f, 36);
            s.Disc(Punch, 0, .058f, 0, .152f, .008f, sides: 36);
            s.Disc(Brass, 0, .074f, 0, .123f, .014f);
            // Bent tube with a cold and a warm cathode.
            for (int side = -1; side <= 1; side += 2)
            {
                float x = .077f * side;
                s.Disc(Carbon, x, .127f, 0, .038f, .10f);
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
            s.Box(Grain | 0x844432, 0, .45f, .023f, .58f, .82f, .434f, .02f);
            s.Box(Carbon, 0, .45f, -.193f, .534f, .772f, .032f, .014f);
            void Cone(float y, float r)
            {
                void Rim(int c, float a, float b, float radius, float end)
                    => s.Rod(c, V(0, y, a), V(0, y, b), r * radius, r * end, 36);
                Rim(Brass, -.206f, -.218f, 1, .99f);
                Rim(Ink, -.218f, -.233f, .944f, .90f);
                Rim(Carbon, -.233f, -.235f, .8f, .80f);
                s.Oval(0x586376, 0, y, -.232f, .422f * r, .422f * r, .008f, steps: 24);
                for (int i = 0; i < 6; i++)
                {
                    var pos = R(0, 0, i * 60) * Vector3.up * (r * .914f);
                    s.Oval(Brass, pos.x, y + pos.y, -.23f, .006f, .006f, .006f, steps: 8);
                }
            }
            Cone(.327f, .216f);
            Cone(.686f, .109f);
            for (int i = 0; i < 4; i++)
                s.Box(i == 3 ? Punch : Lagoon, .172f, .63f + .018f * i, -.211f, .064f, .008f, .006f);
        }

        static void Sculpture(Shape s)
        {
            // A red sun suspended in two intersecting, tilted brass orbits.
            s.Disc(Carbon, 0, .042f, 0, .252f, .084f, .221f, 32);
            s.Disc(Brass, 0, .088f, 0, .221f, .012f, .203f, 32);
            s.Disc(Ink, 0, .16f, 0, .116f, .132f, .051f);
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
                }
            }
            s.Oval(Glow | Gold, .211f, .62f, -.167f, .047f, .047f, .047f);
        }

        static void Arcade(Shape s)
        {
            s.Box(Ink, 0, .042f, .002f, .681f, .084f, .538f, .014f);
            s.Box(Carbon, 0, .478f, .018f, .723f, .82f, .62f, .022f);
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
            s.Disc(Carbon, -.162f, .946f, -.245f, .059f, .022f);
            s.Disc(Brass, -.162f, .99f, -.245f, .009f, .089f);
            s.Oval(0xEF275F, -.162f, 1.059f, -.245f, .036f, .036f, .036f);
            for (int j = 0; j < 3; j++)
                s.Disc(j == 2 ? Punch : Lagoon, .065f + j * .078f, .949f, -.27f + j * .022f, .029f, .026f);
            // Recessed screen, striped sun over a receding perspective grid.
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

        static void Rack(Shape s)
        {
            const int metal = 0x3D5155;
            for (int side = -1; side <= 1; side += 2)
            {
                for (int back = -1; back <= 1; back += 2)
                {
                    s.Box(metal, side * .667f, .9f, back * .24f, .049f, 1.8f, .051f, .005f);
                    s.Box(Ink, side * .667f, .02f, back * .24f, .066f, .04f, .07f, .005f);
                }
                s.Rod(metal, V(-.64f * side, .18f, .243f + .01f * side), V(.64f * side, 1.69f, .243f + .01f * side), .012f);

                foreach (float y in ShelfY)
                {
                    s.Box(metal, .667f * side, y - .036f, 0, .05f, .072f, .46f, .004f);
                    s.Oval(Brass, .667f * side, y - .031f, -.265f, .011f, .011f, .008f, steps: 8);
                }
            }
            foreach (float y in ShelfY)
            {
                s.Box(Oak, 0, y - .028f, 0, 1.29f, .056f, .526f, .007f);
                s.Box(Ash, 0, y - .020f, -.263f, 1.29f, .022f, .004f);
                s.Box(Ink, 0, y - .066f, .235f, 1.29f, .027f, .029f);
            }
        }

        static void Crate(Shape s)
        {
            s.Box(Walnut, 0, .013f, 0, .44f, .026f, .39f, .004f);
            for (int sign = -1; sign <= 1; sign += 2)
            {
                for (int t = -1; t <= 1; t += 2)
                {
                    s.Box(Rosewood, .181f * sign, .181f, .153f * t, .044f, .338f, .049f, .004f);
                    s.Box(Ash, .141f * sign, .264f, .19f * t, .168f, .071f, .02f, .004f);
                    for (int j = 0; j < 3; j++)
                        s.Oval(Ink, .181f * sign, .075f + .097f * j, .198f * t, .007f, .007f, .002f, steps: 8);
                }
                s.Box(Ash, 0, .325f, .19f * sign, .45f, .05f, .02f, .004f);
                for (int j = 0; j < 3; j++)
                {
                    s.Box(j == 1 ? Oak : Ash, .215f * sign, .079f + j * .109f, 0, .02f, .101f, .36f, .004f);
                    if (j < 2) s.Box(j == 0 ? Ash : Oak, 0, .075f + j * .103f, .19f * sign, .45f, .098f, .02f, .004f);
                }
            }
        }

        static void Chair(Shape s)
        {
            for (int side = -1; side <= 1; side += 2)
            {
                for (int end = -1; end <= 1; end += 2)
                {
                    s.Rod(Walnut, V(.234f * side, .015f, .224f * end), V(.19f * side, .412f, .178f * end), .02f, .033f);
                    s.Disc(Brass, side * .234f, .019f, end * .224f, .022f, .038f);
                }
                s.Rod(Rosewood, V(.19f * side, .395f, .19f), V(.218f * side, .96f, .235f), .027f, .02f);
                s.Rod(Rosewood, V(.217f * side, .183f, -.2f), V(.217f * side, .183f, .2f), .014f);
            }
            s.Box(Walnut, 0, .393f, 0, .51f, .068f, .492f, .031f);
            s.Box(Jade, 0, .449f, -.022f, .534f, .062f, .499f, .03f);
            s.Box(Pine, 0, .431f, -.022f, .535f, .009f, .5f, .004f);
            s.Box(Rosewood, 0, .849f, .233f, .55f, .295f, .059f, .027f, pitch: 5);
            s.Box(Jade, 0, .847f, .197f, .49f, .233f, .052f, .025f, pitch: 5);
            for (int i = -1; i <= 1; i++) s.Oval(Brass, i * .122f, .846f, .172f, .008f, .008f, .005f, steps: 8);
        }

        static void Lamp(Shape s)
        {
            s.Disc(Ink, 0, .022f, 0, .20f, .044f, .19f, 40);
            s.Disc(Brass, 0, .047f, 0, .19f, .014f, .13f, 40);
            s.Disc(Ink, 0, .686f, 0, .019f, 1.27f);
            s.Disc(Brass, 0, .146f, 0, .035f, .184f, .025f);
            s.Disc(Brass, 0, 1.227f, 0, .021f, .122f, .048f);
            s.Disc(Glow | 0xFFE6A1, 0, 1.427f, 0, .224f, .337f, .152f, 48);
            s.Disc(Sand, 0, 1.263f, 0, .225f, .014f, .224f, 48);
            s.Disc(Sand, 0, 1.59f, 0, .155f, .02f, .153f, 48);
            for (int i = 0; i < 4; i++)
            {
                Vector3 ray = R(0, i * 90, 0) * Vector3.right;
                s.Rod(0xF2CC84, ray * .222f + Vector3.up * 1.265f, ray * .154f + Vector3.up * 1.582f, .003f);
            }
            s.Rod(Brass, V(.091f, 1.08f, 0), V(.091f, 1.26f, 0), .003f);
            s.Oval(Brass, .091f, 1.08f, 0, .013f, .02f, .013f);
        }

        static void Closet(Shape s)
        {
            s.Box(Walnut, 0, .084f, 0, 1.66f, .168f, .52f, .009f);
            s.Box(Rosewood, 0, 1.065f, .035f, 1.786f, 1.836f, .58f, .016f);
            s.Box(Oak, 0, 1.966f, .016f, 1.80f, .068f, .618f, .014f);
            s.Box(Oak, 0, .178f, .016f, 1.80f, .062f, .618f, .014f);
            for (int side = -1; side <= 1; side += 2)
            {
                s.Box(Ash, .427f * side, 1.07f, -.278f, .842f, 1.697f, .055f, .011f);
                s.Box(Oak, .483f * side, 1.07f, -.306f, .609f, 1.562f, .009f);
                for (int i = 0; i < 17; i++)
                    s.Box(Ash, (.207f + .0345f * i) * side, 1.07f, -.313f, .023f, 1.562f, .016f, .006f);
                s.Disc(Brass, .09f * side, 1.06f, -.31f, .015f, .232f, sides: 12);
            }
        }
    }
}
