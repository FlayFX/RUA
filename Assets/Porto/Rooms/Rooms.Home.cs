using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    public static partial class Rooms
    {
        static void Apartment(Transform root)
        {
            // Keep x[-5.25,-1.35], z[-13.65,-6.4] unobstructed at all four rack levels.
            // Delivery spot (-6.98, 0, -6.78). Clear wake-up position (-7.20, 0, -12).
            var s = new Shape();
            var trim = Child(root, "Alcôve et passage");
            s.Box(Soot, -6.39f, 1.704f, -12.127f, .18f, 3.408f, 3.346f);
            s.Box(Soot, -9.46f, 1.704f, -10.455f, 2.68f, 3.408f, .18f);
            s.Box(Soot, -7.21f, 3.162f, -10.455f, 1.82f, .504f, .18f);
            Solid(trim, V(-6.39f, 1.71f, -12.127f), V(.18f, 3.42f, 3.346f));
            Solid(trim, V(-9.46f, 1.71f, -10.455f), V(2.68f, 3.42f, .18f));
            Solid(trim, V(-7.21f, 2.983f, -10.455f), V(1.82f, .861f, .18f));
            s.Box(Steel, -9.48f, .079f, -10.354f, 2.64f, .158f, .047f);
            s.Box(Steel, -6.286f, .079f, -12.145f, .038f, .158f, 3.31f);
            s.Box(Steel, -9.46f, .079f, -10.56f, 2.68f, .158f, .042f);

            // Curved plaster reveal with a metal lining, seen from either side.
            Vector3 Curve(int i, float radius, float z) =>
                V(-7.29f + radius * Cos(i * PI / 24), 2.08f + radius * Sin(i * PI / 24), z);
            for (int i = 0; i < 24; i++)
            {
                Vector3 a = Curve(i, .83f, -10.365f), b = Curve(i + 1, .83f, -10.365f);
                Vector3 c = V(b.x, 2.91f, b.z), d = V(a.x, 2.91f, a.z);
                Vector3 offset = V(0, 0, -.18f);
                s.Panel(Soot, b, a, d, c);
                s.Panel(Soot, a + offset, b + offset, c + offset, d + offset);
                s.Panel(Patina, b, b + offset, a + offset, a);
                s.Panel(Steel, Curve(i, .919f, -10.35f), Curve(i + 1, .919f, -10.35f),
                    Curve(i + 1, .816f, -10.35f), Curve(i, .816f, -10.35f));
            }
            for (int k = -1; k <= 1; k += 2)
            {
                s.Box(Steel, -7.29f + .864f * k, 1.04f, -10.45f, .103f, 2.08f, .203f, .008f);
                if (Style <= 1) s.Box(Patina, -7.29f + .864f * k, 2.058f, -10.45f, .149f, .122f, .239f, .009f);
            }
            s.Box(Steel, -8.619f, 3.292f, -10.472f, 4.372f, .22f, .302f, .012f);
            if (Style < 3)
            {
                s.Box(Steel, -6.409f, 3.292f, -10.007f, .229f, .217f, 7.597f, .011f);
                s.Box(Steel, -3.089f, 3.292f, -10.007f, .229f, .217f, 7.597f, .011f);
                s.Box(Steel, -9.332f, 3.292f, -10.007f, .229f, .217f, 7.597f, .011f);
            }
            s.Finish(trim);

            var room = new Shape();
            Plant(room, -10.37f, 0, -6.683f, 1.49f, Clay);
            Solid(root, V(-10.37f, .48f, -6.683f), V(.47f, .96f, .47f));
            // Small woven entry mat.
            room.Box(Soot, -6.026f, .008f, -6.707f, 1.418f, .016f, .837f);
            for (int i = -1; i <= 1; i += 2)
                room.Box(Steel, -6.026f, .017f, -6.707f + i * .344f, 1.418f, .003f, .031f);
            room.Finish(Child(root, "Entrée"));

            if (Style < 5) Seascape(root, V(-10.772f, 1.927f, -8.631f), 90, .933f);
            Bedroom(root);
            CoatRail(root);
            if (Style <= 1) Pinboard(root);
            Office(root);
        }

        static void Seascape(Transform root, Vector3 position, float yaw, float size)
        {
            var art = Child(root, "Estampe de la baie", position, yaw);
            art.localScale = Vector3.one * size;
            var s = new Shape();
            s.Box(Walnut, 0, 0, 0, 1.57f, .99f, .034f, .012f);
            s.Box(Style >= 3 ? Ink : Milk, 0, 0, .018f, 1.498f, .91f, .008f);
            s.Box(Style >= 3 ? 0xBC6353 : 0xF8B481, 0, 0, .023f, 1.366f, .809f, .005f);
            s.Rod(0xFFF4A9, V(-.232f, .106f, .025f), V(-.232f, .106f, .032f), .213f, sides: 48);
            s.Box(0x4D9FA1, 0, -.224f, .033f, 1.366f, .36f, .006f);
            s.Panel(0x4E737A, V(-.682f, -.09f, .04f), V(.132f, -.09f, .04f), V(-.39f, .11f, .04f), V(-.682f, .284f, .04f));
            s.Panel(Deep, V(-.054f, -.186f, .044f), V(.682f, -.186f, .044f), V(.682f, .166f, .044f), V(.319f, .039f, .044f));
            if (Style >= 3)
            {
                s.Finish(art);
                return;
            }
            for (int i = 0; Style < 2 && i < 12; i++)
            {
                float x = .263f + i % 4 * .095f + (i / 4) * .028f;
                float h = -.076f + .033f * (i % 4) + .076f * (i / 4);
                s.Box(i % 2 == 0 ? Milk : Sand, x, h, .046f, .082f, .093f, .003f);
                s.Box(Clay, x, h + .052f, .047f, .091f, .022f, .004f);
                s.Box(Deep, x - .022f, h + .011f, .05f, .013f, .027f, .004f);
            }
            s.Panel(Pearl, V(-.422f, -.264f, .042f), V(-.217f, -.264f, .042f), V(-.217f, .03f, .042f), V(-.221f, .03f, .042f));
            s.Panel(Gold, V(-.191f, -.264f, .042f), V(-.064f, -.264f, .042f), V(-.187f, -.032f, .042f), V(-.191f, -.032f, .042f));
            s.Box(Deep, -.236f, -.296f, .043f, .37f, .038f, .005f);
            s.Box(0x9ACCCC, -.161f, -.35f, .043f, .397f, .014f, .004f);
            s.Finish(art);
        }

        static void Bedroom(Transform root)
        {
            var bed = Child(root, "Lit double", V(Bed.x, 0, Bed.z));
            Solid(bed, V(0, .29f, 0), V(1.866f, .58f, 2.148f));
            Solid(bed, V(0, .611f, -1.092f), V(2.03f, 1.222f, .121f));
            var s = new Shape();
            if (Style < 4) s.Box(Soot, 0, .008f, .127f, 2.764f, .016f, 2.273f);
            if (Style < 2) s.Box(Milk, 0, .017f, 1.166f, 2.764f, .004f, .05f);
            s.Box(Walnut, 0, .179f, 0, 1.685f, .326f, 2.039f, .034f);
            s.Box(Oak, 0, .298f, 0, 1.89f, .17f, 2.141f, .034f);
            s.Box(Rosewood, 0, .732f, -1.101f, 2.03f, 1.009f, .13f, .059f);
            if (Style < 5) s.Box(Steel, 0, .836f, -1.037f, 1.895f, .648f, .076f, .036f);
            for (int j = -5; Style < 2 && j <= 5; j++)
                s.Box(Ink, .157f * j, .864f, -.985f, .15f, .571f, .094f, .043f);
            s.Box(Milk, 0, .457f, 0, 1.81f, .227f, 2.016f, .097f);
            s.Box(Ink, 0, .511f, .323f, 1.876f, .156f, 1.497f, .076f);
            if (Style < 4) s.Box(0x385365, 0, .592f, -.338f, 1.856f, .062f, .227f, .03f);
            int throwTint = Style == 3 ? Clay : Patina;
            if (Style < 4) s.Box(throwTint, 0, .591f, .688f, 1.917f, .052f, .414f, .024f);
            for (int j = -6; Style == 0 && j <= 6; j++)
            {
                s.Box(Milk, .137f * j, .619f, .688f, .092f, .004f, .092f, yaw: 45);
                s.Box(j % 2 == 0 ? Clay : Patina, .137f * j, .621f, .688f, .056f, .004f, .056f, yaw: 45);
            }
            for (int k = -1; k <= 1; k += 2)
            {
                s.Oval(Milk, .454f * k, .658f, -.698f, .43f, .128f, .296f, 12, k * 6, 1, 24);
                if (Style <= 1) s.Box(Sand, 0, .618f, .688f + k * .146f, 1.867f, .005f, .034f);
                if (Style < 4) s.Box(throwTint, .942f * k, .463f, .688f, .031f, .271f, .411f, .011f);
                if (Style < 2) s.Box(Deep, k * .441f, .722f, -.46f, .346f, .264f, .14f, .067f, pitch: 21, yaw: k * 11);
            }
            s.Box(Rosewood, -1.383f, .247f, -.712f, .622f, .474f, .537f, .028f);
            s.Box(Oak, -1.383f, .51f, -.712f, .65f, .071f, .559f, .014f);
            s.Box(Ash, -1.383f, .341f, -.442f, .563f, .21f, .03f, .013f);
            s.Oval(Brass, -1.383f, .341f, -.399f, .032f, .032f, .031f);
            if (Style < 3) Plant(s, -1.383f, .55f, -.79f, .572f, Milk);
            // Adjustable brass reading lamp anchored over the bedside cabinet.
            s.Rod(Brass, V(-1.383f, 1.734f, -1.28f), V(-1.383f, 1.734f, -1.23f), .113f, sides: 24);
            s.Rod(Ink, V(-1.383f, 1.734f, -1.23f), V(-1.383f, 1.734f, -.943f), .017f);
            s.Disc(Brass, -1.383f, 1.707f, -.943f, .049f, .105f);
            s.Disc(Pine, -1.383f, 1.607f, -.943f, .155f, .143f, .062f, 32);
            s.Disc(Brass, -1.383f, 1.538f, -.943f, .157f, .018f, sides: 32);
            Solid(bed, V(-1.383f, .274f, -.712f), V(.65f, .548f, .56f));
            s.Finish(bed);

            // Simple sunburst wall decoration above the headboard.
            if (Style == 5) return;
            var sun = new Shape();
            sun.Rod(Style == 4 ? Clay : Brass, V(0, 2.151f, -1.271f), V(0, 2.151f, -1.211f), .386f, sides: 48);
            if (Style < 4) sun.Rod(Style == 3 ? Deep : 0x9FC2BA, V(0, 2.151f, -1.21f), V(0, 2.151f, -1.197f), .327f, sides: 48);
            int rays = Style == 0 ? 28 : Style == 1 ? 12 : 0;
            for (int i = 0; i < rays; i++)
            {
                Vector3 dir = R(0, 0, 360f * i / rays) * Vector3.up;
                var center = V(0, 2.151f, -1.24f);
                sun.Rod(Brass, center + dir * .373f, center + dir * (i % 2 == 0 ? .679f : .55f), .028f, .009f);
            }
            sun.Finish(Child(bed, "Miroir soleil"));
        }

        static void CoatRail(Transform root)
        {
            // The player approaches through the aisle at the foot of the bed. All the hardware
            // stays within 22 cm of the west wall, clear of the bedside and the wake-up point.
            var rail = Child(root, "Patères de la chambre", V(-10.8f, 0, Wardrobe.z), 90);
            Solid(rail, V(0, 1.675f, .11f), V(1.8f, 1.334f, .22f));
            var s = new Shape();
            s.Box(Rosewood, 0, 1.915f, .032f, 1.725f, .258f, .064f, .018f);
            s.Box(Oak, 0, 2.064f, .108f, 1.8f, .056f, .216f, .012f);
            s.Box(Brass, 0, 2.062f, .216f, 1.77f, .01f, .005f);
            for (int side = -1; side <= 1; side += 2)
                s.Rod(Brass, V(.812f * side, 1.827f, .043f), V(.812f * side, 2.043f, .188f), .014f);
            foreach (float x in new[] { -.474f, .141f, .638f })
            {
                s.Rod(Brass, V(x, 1.92f, .058f), V(x, 1.92f, .164f), .017f);
                s.Oval(Brass, x, 1.92f, .169f, .031f, .031f, .025f);
            }
            Jacket(s, -.474f, true);
            Jacket(s, .141f, false);
            s.At();
            if (Style >= 4)
            {
                s.Box(Pine, .366f, 2.199f, .103f, .488f, .214f, .194f, .018f);
                s.Finish(rail);
                return;
            }
            // A summer hat with a bound brim and a navy ribbon.
            s.Rod(Sand, V(.638f, 1.794f, .071f), V(.638f, 1.794f, .092f), .206f, .20f, 40);
            s.Rod(Deep, V(.638f, 1.794f, .091f), V(.638f, 1.794f, .13f), .124f, .115f, 32);
            s.Rod(Sand, V(.638f, 1.794f, .128f), V(.638f, 1.794f, .198f), .115f, .099f, 32);
            s.Oval(Sand, .638f, 1.794f, .195f, .1f, .1f, .018f, steps: 24);
            // Folded linen and a cloth-covered keepsake box.
            for (int i = 0; Style < 3 && i < 3; i++)
            {
                float x = -.463f + .015f * i, y = 2.131f + .076f * i;
                s.Box(i == 1 ? Jade : Milk, x, y, .113f, .51f, .079f, .201f, .033f);
                s.Box(i == 1 ? Milk : Aqua, x - .155f, y, .214f, .031f, .048f, .004f);
            }
            s.Box(Pine, .366f, 2.188f, .103f, .488f, .192f, .194f, .012f);
            s.Box(Jade, .366f, 2.289f, .103f, .505f, .041f, .205f, .009f);
            s.Box(Brass, .366f, 2.192f, .202f, .119f, .059f, .007f);
            s.Box(Bone, .366f, 2.192f, .207f, .096f, .036f, .005f);
            s.Finish(rail);
        }

        static void Jacket(Shape s, float x, bool striped)
        {
            int cloth = striped ? Deep : Clay, rib = striped ? Deep : 0x9A3F2E;
            s.At(x, 0, .12f);
            s.Rod(Brass, V(0, 1.76f, 0), V(0, 1.924f, 0), .009f);
            for (int side = -1; side <= 1; side += 2)
            {
                float a = side * .194f, b = side * .238f;
                s.Rod(Ash, V(0, 1.812f, 0), V(a, 1.694f, 0), .014f);
                s.Fabric(cloth, V(b, 1.178f, 0), .043f, .041f, V(a, 1.645f, 0), .064f, .053f);
                s.Oval(cloth, a, 1.644f, 0, .064f, .054f, .053f);
                s.Fabric(rib, V(b, 1.12f, 0), .037f, .035f, V(b, 1.18f, 0), .043f, .041f);
            }
            s.Fabric(rib, V(0, 1.036f, 0), .19f, .05f, V(0, 1.095f, 0), .196f, .057f);
            int bands = striped ? Style switch { 0 => 12, 1 => 6, 2 => 3, _ => 1 } : 1;
            float band = .552f / bands;
            for (int row = 0; row < bands; row++)
            {
                float y = 1.095f + row * band;
                s.Fabric(striped && row % 2 != 0 ? Milk : cloth,
                    V(0, y, 0), .196f, .057f, V(0, y + band, 0), .196f, .057f);
            }
            s.Fabric(cloth, V(0, 1.647f, 0), .196f, .057f, V(0, 1.71f, 0), .188f, .061f);
            s.Fabric(cloth, V(0, 1.71f, 0), .188f, .061f, V(0, 1.772f, 0), .082f, .041f);
            s.Fabric(rib, V(0, 1.772f, 0), .082f, .041f, V(0, 1.79f, 0), .084f, .04f);
            if (striped || Style >= 4) return;
            s.Box(rib, 0, 1.402f, .06f, .029f, .696f, .015f);
            if (Style >= 2) return;
            for (int j = 0; j < 6; j++)
                s.Oval(Brass, 0, 1.13f + j * .111f, .071f, .011f, .011f, .007f, steps: 8);
            for (int side = -1; side <= 1; side += 2)
            {
                s.Box(Bone, .065f * side, 1.714f, .061f, .065f, .135f, .019f, .006f, pitch: -12, roll: -32 * side);
                s.Box(rib, .113f * side, 1.276f, .053f, .02f, .126f, .016f, .004f, yaw: 10 * side, roll: -29 * side);
            }
        }

        static void Pinboard(Transform root)
        {
            // A hand-drawn harbour sketch, pinned snapshots and a spare key by the dining table.
            var board = Child(root, "Souvenirs des quais", V(Style == 0 ? -9.46f : -9.35f, 1.91f, -10.342f));
            if (Style > 0) board.localScale = Vector3.one * .86f;
            var s = new Shape();
            s.Box(Rosewood, 0, 0, 0, 1.784f, 1.073f, .049f, .016f);
            s.Box(0xAF744D, 0, 0, .024f, 1.703f, .993f, .016f);
            s.Box(Bone, .193f, .027f, .034f, 1.095f, .779f, .008f, roll: 3);
            s.Box(0xAAD4C9, .193f, .027f, .04f, .999f, .696f, .005f);
            for (int i = 0; i < 6; i++)
            for (int j = 0; j < 4; j++)
            {
                if (i == 2 && j == 0 || i == 1 && j == 1) continue;
                int color = (i + j * 2) % 5 == 0 ? 0x88AB73 : Milk;
                s.Box(color, -.209f + .159f * i, -.221f + j * .164f, .045f, .14f, .144f, .006f);
            }
            s.Box(0x4D9FA1, .175f, .014f, .05f, 1.023f, .069f, .006f, roll: -24);
            s.Box(0x4D9FA1, .09f, -.115f, .052f, .413f, .061f, .006f, roll: -60);
            for (int i = 0; i < 3; i++)
            {
                float x = -.122f + i * .292f, y = -.21f + i * .213f;
                s.Oval(i == 1 ? Clay : Blue, x, y, .069f, .026f, .026f, .022f, steps: 10);
            }
            for (int i = 0; i < 2; i++)
            {
                float x = -.59f + .07f * i, y = .241f - i * .365f;
                s.Box(Milk, x, y, .043f, .311f, .313f, .009f, roll: i == 0 ? -6 : 8);
                s.Box(i == 0 ? 0xF8B481 : 0xAAD4C9, x, y + .018f, .049f, .239f, .211f, .006f);
                s.Rod(Gold, V(x + .037f, y + .058f, .052f), V(x + .037f, y + .058f, .057f), .044f, sides: 20);
                s.Box(i == 0 ? Deep : Aqua, x, y - .043f, .057f, .239f, .089f, .007f);
                s.Oval(Clay, x - .014f, y + .13f, .052f, .025f, .025f, .023f, steps: 10);
            }
            s.Rod(Ink, V(-.747f, -.212f, .022f), V(-.747f, -.212f, .074f), .015f);
            s.Oval(Brass, -.747f, -.244f, .059f, .038f, .04f, .009f);
            s.Box(Brass, -.747f, -.326f, .059f, .019f, .12f, .009f);
            s.Box(Brass, -.731f, -.371f, .059f, .037f, .024f, .009f);
            s.Finish(board);
        }

        static void Office(Transform root)
        {
            var table = Child(root, "Table des affaires", V(Table.x, 0, Table.z));
            var s = new Shape();
            // Reserve the central Ø .8 m of the tabletop for the cash pile.
            if (Style < 2) InlaidTable(s);
            else
            {
                if (Style < 5) s.Disc(Deep, 0, .009f, 0, 1.646f, .018f, sides: 80);
                if (Style == 2) s.Disc(Steel, 0, .019f, 0, 1.49f, .004f, sides: 80);
                s.Disc(Walnut, 0, .056f, 0, .455f, .112f, .405f, 48);
                s.Disc(Rosewood, 0, .389f, 0, .232f, .59f, .183f, 48);
                s.Disc(Walnut, 0, .704f, 0, .895f, .106f, .92f, 80);
                s.Disc(Oak, 0, .767f, 0, .92f, .042f, .906f, 80);
                if (Style < 4) s.Disc(Pine, 0, .789f, 0, .422f, .002f, sides: 64);
            }
            // Two overlapping boxes keep the corners clear when walking around this round table.
            Solid(table, V(0, .398f, 0), V(1.734f, .796f, 1.122f));
            Solid(table, V(0, .398f, 0), V(1.122f, .796f, 1.734f));

            DeskPhone(s);
            Tablet(s);
            if (Style < 3) Coffee(s);
            s.Finish(table);

            // Six seats. The chair by the arch faces north, seat centre (-8.65, .48, -9.44).
            for (int i = 0; i < 6; i++)
            {
                Vector3 dir = R(0, i * 60, 0) * Vector3.forward;
                var seat = Child(table, "Chaise", dir * 1.09f, i * 60);
                Render(seat, assets.items[2]);
                Solid(seat, V(0, .237f, 0), V(.503f, .474f, .488f));
                Solid(seat, V(0, .735f, .208f), V(.495f, .53f, .057f));
            }
        }

        static void InlaidTable(Shape s)
        {
            s.Disc(Deep, 0, .005f, 0, 1.646f, .01f, sides: 80);
            s.Disc(Patina, 0, .012f, 0, 1.587f, .006f, sides: 80);
            s.Disc(Sand, 0, .017f, 0, 1.457f, .005f, sides: 80);
            s.Disc(Deep, 0, .022f, 0, 1.411f, .006f, sides: 80);
            for (int i = 0; Style == 0 && i < 60; i++)
            {
                float a = i * PI / 30;
                s.Box(Milk, 1.518f * Sin(a), .019f, 1.518f * Cos(a), .069f, .005f, .068f, yaw: 45 + i * 6);
            }
            s.Disc(Walnut, 0, .062f, 0, .455f, .09f, .405f, 48);
            s.Disc(Brass, 0, .115f, 0, .406f, .016f, sides: 48);
            s.Disc(Rosewood, 0, .211f, 0, .401f, .178f, .168f, 48);
            s.Disc(Rosewood, 0, .444f, 0, .167f, .316f, .218f, 48);
            s.Disc(Walnut, 0, .643f, 0, .218f, .117f, .497f, 48);
            s.Disc(Walnut, 0, .727f, 0, .861f, .079f, .921f, 80);
            s.Disc(Brass, 0, .758f, 0, .919f, .012f, sides: 80);
            s.Disc(Oak, 0, .774f, 0, .919f, .022f, .905f, 80);
            s.Disc(Sand, 0, .785f, 0, .812f, .002f, sides: 80);
            s.Disc(Rosewood, 0, .787f, 0, .796f, .002f, sides: 80);
            s.Disc(Brass, 0, .788f, 0, .439f, .002f, sides: 64);
            s.Disc(Pine, 0, .789f, 0, .422f, .002f, sides: 64);
            for (int i = 0; Style == 0 && i < 48; i++)
            {
                float a = i * PI / 24;
                s.Box(i % 8 == 0 ? Sand : 0x63A498, .397f * Sin(a), .791f, .397f * Cos(a),
                    .023f, .003f, .007f, yaw: 7.5f * i);
            }
        }

        static void Coffee(Shape s)
        {
            // A demitasse on the far side of the desk. Leave the centre for visible deposits.
            s.At(-.39f, .788f, -.489f, 22);
            s.Disc(Blue, 0, .01f, 0, .072f, .02f, .103f);
            s.Disc(Milk, 0, .02f, 0, .092f, .004f);
            s.Disc(Milk, 0, .064f, 0, .038f, .086f, .06f);
            s.Disc(Blue, 0, .098f, 0, .058f, .006f, .06f);
            s.Disc(0xAE673D, 0, .108f, 0, .054f, .003f);
            s.Disc(0x633626, 0, .11f, 0, .047f, .003f);
            s.Rod(Milk, V(.034f, .045f, 0), V(.083f, .065f, 0), .008f);
            s.Rod(Milk, V(.083f, .065f, 0), V(.078f, .088f, 0), .008f);
            s.Rod(Milk, V(.078f, .088f, 0), V(.051f, .089f, 0), .008f);
        }

        static void DeskPhone(Shape s)
        {
            // Turn the keypad and the handset towards the entrance.
            const int Red = 0xCB3E2B;
            s.At(-.618f, .788f, .156f, -108);
            s.Box(0x7D281F, 0, .039f, 0, .314f, .078f, .284f, .031f);
            s.Box(Red, 0, .077f, 0, .313f, .088f, .282f, .035f, pitch: -14);
            s.Box(Ink, 0, .116f, -.037f, .178f, .012f, .159f, .005f, pitch: -14);
            for (int row = 0; row < 4; row++)
            for (int col = -1; col <= 1; col++)
                s.Box(row == 0 && col == 1 ? Gold : Milk, col * .051f, .115f + row * .009f,
                    -.091f + row * .036f, .041f, .014f, .027f, .005f, pitch: -14);
            s.Oval(Glow | 0x55EBB6, .116f, .131f, .013f, .011f, .006f, .011f, steps: 10);
            s.Box(Red, 0, .222f, .086f, .312f, .059f, .078f, .028f);
            for (int k = -1; k <= 1; k += 2)
            {
                s.Box(0x7D281F, k * .113f, .152f, .084f, .055f, .082f, .083f, .022f);
                s.Oval(Red, k * .149f, .202f, .086f, .063f, .058f, .058f);
                s.Disc(Brass, k * .15f, .167f, .086f, .05f, .01f, .052f);
                s.Disc(0x7D281F, k * .15f, .156f, .086f, .044f, .014f, .048f);
            }
            Vector3 end = V(-.191f, .182f, .091f);
            if (Style >= 2) return;
            for (int i = 0; i <= 48; i++)
            {
                float f = i / 48f, a = i * PI / 3;
                var point = V(-.204f - .012f * Cos(a), .177f - .14f * f, .081f + .012f * Sin(a));
                s.Rod(Ink, end, point, .0045f, sides: 6);
                end = point;
            }
            s.Rod(Ink, end, V(-.128f, .038f, .081f), .005f);
        }

        static void Tablet(Shape s)
        {
            // A folded folio props up the two application icons from a seated or standing view.
            s.At(.617f, .788f, -.165f, -70);
            s.Box(Walnut, 0, .009f, 0, .357f, .018f, .249f, .008f);
            s.Box(Walnut, 0, .077f, .081f, .315f, .012f, .152f, .005f, pitch: 65);
            s.At(.617f, .891f, -.165f, -70, -38);
            s.Box(Ink, 0, 0, 0, .358f, .031f, .232f, .014f);
            s.Box(0x123148, 0, .016f, 0, .33f, .005f, .202f, .002f);
            s.Box(Glow | Milk, -.083f, .02f, .078f, .118f, .004f, .011f);
            s.Box(Glow | 0x54D4AD, .125f, .02f, .078f, .043f, .004f, .011f);
            s.Box(Glow | Aqua, -.076f, .02f, -.009f, .134f, .005f, .117f, .002f);
            s.Box(Glow | Gold, .076f, .02f, -.009f, .134f, .005f, .117f, .002f);
            for (int i = 0; i < 4; i++)
            {
                float h = .026f + .016f * i;
                s.Box(Glow | Pearl, -.115f + i * .026f, .024f, -.046f + h / 2, .016f, .004f, h);
            }
            s.Box(Ink, .076f, .024f, .015f, .045f, .004f, .038f);
            s.Box(Glow | Gold, .076f, .027f, .012f, .025f, .004f, .023f);
            s.Box(Ink, .076f, .03f, -.019f, .095f, .005f, .055f);
            s.Box(Glow | Milk, .076f, .033f, -.015f, .021f, .003f, .01f);
            s.Box(Milk, 0, .02f, -.087f, .07f, .004f, .006f);
        }
    }
}
