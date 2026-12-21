using UnityEngine;

namespace Porto
{
    internal sealed partial class CitizenModel
    {
        const int Ivory = 0xF3EBDD, Ink = 0x232334, Brass = 0xE1A444, Steel = 0xB4B5BC;
        readonly int face, cut, top, pants, hat, bag;
        readonly int skin, hair, iris, coat, rib, denim, accent;
        readonly bool vendor, apron, advisor, mechanic, headphones;
        internal bool Slim => face is 1 or 4 or 6 or 7;
        internal bool Broad => vendor || face is 2 or 3;
        internal float Shoulder => Slim ? 174 : 203;
        bool Short => top is 1 or 2 or 4 or 7 or 8;
        bool Tank => top == 1;
        float Width => Slim ? 161 : 193;
        float Waist => Slim ? 141 : 172;
        float Hem => top == 0 ? 916 : Slim ? 970 : top == 6 ? 894 : 919;

        internal CitizenModel(int look, Citizen.Uniform uniform = Citizen.Uniform.None)
        {
            headphones = uniform == Citizen.Uniform.DJ;
            mechanic = uniform == Citizen.Uniform.Mechanic;
            bool gardener = uniform == Citizen.Uniform.Gardener;
            apron = uniform is Citizen.Uniform.Bakery or Citizen.Uniform.Brasserie or Citizen.Uniform.Workshop || gardener;
            advisor = uniform is Citizen.Uniform.Advisor or Citizen.Uniform.Mail or Citizen.Uniform.Archivist;
            vendor = look == 1 || apron;
            face = uniform == Citizen.Uniform.Bakery ? 5 : uniform == Citizen.Uniform.Brasserie ? 3 :
                uniform == Citizen.Uniform.Workshop ? 2 : gardener ? 6 : mechanic ? 7 : vendor ? 8 : Wardrobe.Index(look, 0);
            cut = uniform == Citizen.Uniform.Brasserie ? 3 : gardener ? 4 : mechanic ? 2 : vendor ? 1 : Wardrobe.Index(look, 1);
            top = mechanic ? 3 : vendor ? 8 : Wardrobe.Index(look, 2);
            pants = vendor || mechanic ? 4 : Wardrobe.Index(look, 3);
            hat = uniform == Citizen.Uniform.Brasserie || gardener || mechanic ? 0 : vendor ? 6 : Wardrobe.Index(look, 4);
            bag = vendor || mechanic ? 1 : Wardrobe.Index(look, 5);
            if (uniform == Citizen.Uniform.Reception) (face, cut, top, pants, hat, bag) = (2, 2, 3, 3, 0, 1);
            if (uniform == Citizen.Uniform.Archivist) (face, cut, top, pants, hat, bag) = (1, 4, 4, 2, 0, 1);
            if (headphones) (face, cut, top, pants, hat, bag) = (7, 3, 7, 4, 0, 1);
            (skin, hair, iris) = face switch
            {
                1 => (0xBC7451, 0x33202A, 0x684A35),
                2 => (0x89452F, 0x241C23, 0x543128),
                3 => (0xE7A17C, 0x726363, 0x507978),
                4 => (0x743F31, 0x25191D, 0x6F3B28),
                5 => (0xCC7750, 0x472724, 0x61382D),
                6 => (0xECAF8C, 0xA04329, 0x728466),
                7 => (0xCD8259, 0x70432C, 0x9B6C3A),
                8 => (0xBA7151, 0x452924, 0x693722),
                _ => (0xB77859, 0x211D23, 0x684631)
            };
            (coat, rib, accent) = top switch
            {
                1 => (0x312D35, 0x17161E, Brass),
                2 => (0x464757, 0x282938, 0xEB6B3A),
                3 => (0x34455B, 0x1E2838, 0xBD9168),
                4 => (0x722F42, 0x441F31, 0xDBC5AF),
                5 => (0x572033, 0x231B27, 0xBFB8AA),
                6 => (0x554F64, 0x312D41, 0xC7EA6D),
                7 => (0x958674, 0x302B34, 0x322931),
                8 => (0xDACBAD, 0x105345, Brass),
                _ => (0x353743, 0x191922, 0xF56035)
            };
            if (uniform == Citizen.Uniform.Bakery) (coat, rib) = (0xFFF0DA, 0xA05537);
            if (uniform == Citizen.Uniform.Brasserie) (coat, rib) = (0xF5ECE3, 0x462532);
            if (uniform == Citizen.Uniform.Advisor) (coat, rib) = (0xC3D3D6, 0x27445D);
            if (uniform == Citizen.Uniform.Mail) (coat, rib) = (0x2E4E72, 0xE9B647);
            if (uniform == Citizen.Uniform.Workshop) (coat, rib) = (0x243443, 0xB66A29);
            if (gardener) (coat, rib) = (0xD8BF8C, 0x286451);
            if (mechanic) (coat, rib, accent) = (0x254660, 0x172F46, 0xDE6746);
            denim = mechanic ? coat : pants switch
            {
                1 => 0x516075, 2 => 0x826349, 3 => 0x262334, 4 => 0x333542, _ => 0x4D5148
            };
            if (uniform == Citizen.Uniform.Reception) (coat, rib, accent, denim) = (0x1C3048, 0x142337, 0xA4BCD6, 0x182B41);
            if (uniform == Citizen.Uniform.Archivist) (coat, rib, accent) = (0x27615B, 0x183536, 0xE3CB93);
        }

        internal void Trousers(Transform hips)
        {
            Skin(hips);

            Loft(Ink, 0, .79f, 0, new(930, 179, 118, -4), new(967, 165, 110, -4));
            Loft(Brass, 0, .24f, 0, new(935, 25, 6, 112), new(958, 25, 6, 112));
        }

        // The two leg tubes meet in the middle and open out into one waist.
        // Keeping the last row shared also keeps the normals smooth as the hip bends.
        void Waistband(int first, int n, int s)
        {
            int inside = s > 0 ? 3 * n / 4 : n / 4;
            int prev = first;
            for (int row = 0; row < 5; ++row)
            {
                int current = points.Count;
                float blend = Mathf.SmoothStep(0, 1, (row+1) / 3.2f);
                float width = row switch { 0 => 189, 1 => 185, 2 => 179, 3 => 168, _ => 143 };
                float depth = row switch { 0 => 111, 1 => 119, 2 => 115, 3 => 106, _ => 91 };
                for (int i = 0; i <= n; ++i)
                {
                    float a = Mathf.PI * i / n;
                    int k = (inside + i) % n;
                    Vector3 previous = points[first + k] * 1000;
                    var target = new Vector3(s * width * Shape(Mathf.Sin(a), .88f), previous.y,
                        -6 + s * depth * Shape(Mathf.Cos(a), .88f));
                    var p = Vector3.Lerp(previous, target, blend);
                    p.y = 846 + 36 * row;
                    if (i == 0 || i == n) p.x = 0;
                    Vertex(p, .92f + .08f * blend);
                    if (i == 0) continue;
                    int left = prev + (row == 0 ? (inside + i - 1) % n : i - 1);
                    int right = prev + (row == 0 ? k : i);
                    Face(left, right, current+i-1);
                    Face(right, current+i, current+i-1);
                }
                prev = current;
            }
            // In first person the shirt is hidden, so finish the top of the trousers.
            Cap(prev, n + 1, true);
        }

        internal void Leg(int s, Citizen.Side side)
        {
            float x = s * 99;
            int w = Slim ? 0 : 4;
            int shoe = pants is 2 or 4 ? 0x483535 : pants == 3 ? 0x882F3A : pants == 0 ? Ink : 0xA39D93;
            float slack = pants == 0 ? 13 : 0;
            Skin(side.thigh, side.shin, 592, 453);
            pelvis = bones.IndexOf(side.thigh.parent);
            Sections(denim, x, .91f, 2.3f, s,
                new(113, 46, 53, -1, 0, .73f), new(136, 55, 60, -1, 0, .75f), new(154, 58, 66), new(168, 63 + slack, 70 + slack, -3),
                new(180, 54, 60, -4, 0, .81f), new(204, 58 + slack, 69 + slack), new(246, 56 + slack, 65 + slack, -4),
                new(362, 62 + slack, 78 + slack, -11), new(418, 61 + slack, 75 + slack, -7), new(456, 59 + slack, 69 + slack, -5),
                new(480, 68 + slack, 77 + slack, 0), new(499, 61 + slack, 70 + slack, 3, 0, .86f), new(531, 70 + slack, 79 + slack, 10),
                new(581, 71 + slack, 80 + slack, 12), new(709, 86 + w, 97, 12), new(770, 93, 103, 7), new(810, 99, 109));
            if (pants == 0)
            {
                Loft(Mix(denim, Ink, .22f), x + s * 87, .37f, 0,
                    new(592, 15, 62), new(613, 26, 73), new(751, 28, 76));
                Loft(Ink, x + s * 105, .32f, 0,
                    new(694, 14, 76), new(754, 15, 76));
                for (int i = -1; i <= 1; i += 2)
                {
                    float z = i * 42;
                    Ribbon(Edge, 10, 4, Vector3.forward, new(x+s*115, 630, z),
                        new(x+s*116, 687, z), new(x+s*121, 705, z), new(x+s*121, 752, z));
                    Oval(Steel, new(x+s*124, 711, z), 3, 6, 6);
                }
                // Asymmetric knee reinforcement with a torn strip of reflective tape.
                if (s < 0)
                {
                    Loft(Mix(denim, Ink, .51f), x, .65f, 0, new(440, 43, 16, 62),
                        new(470, 63, 21, 75), new(550, 62, 20, 88), new(574, 47, 14, 86));
                    Seam(Edge, 6, new(x-48, 493, 92), new(x-8, 502, 102), new(x+39, 508, 99));
                    Seam(Steel, 3, new(x-37, 522, 105), new(x+2, 529, 110));
                    Seam(Steel, 3, new(x+10, 530, 110), new(x+23, 532, 108));
                }
                Loft(Ink, x, .97f, 0, new(127, 57, 65), new(153, 63, 71));
            }
            if (pants == 1)
            {
                int fray = Mix(denim, Ivory, .5f);
                for (int i = 0; i < (s == 1 ? 3 : 2); ++i)
                {
                    float y = 513 + 15*i + 29*s;
                    float z = s == 1 ? 92 : 81;
                    float span = 49-i*9;
                    Seam(Ink, 5, new(x-span, y, z-13), new(x, y+3, z), new(x+span, y+9, z-13));
                    Seam(fray, 2, new(x-span, y+4, z-10), new(x, y+9, z+2), new(x+span, y+12, z-13));
                }
            }

            if (pants == 3)
                Ribbon(Ivory, 9, 6, Vector3.forward, new(x+60*s, 168, -3), new(x+55*s, 185, -4),
                    new(x+55*s, 243, -4), new(x+61*s, 362, -11), new(x+59*s, 456, -5),
                    new(x+64*s, 480, 0), new(x+62*s, 499, 3), new(x+68*s, 531, 10),
                    new(x+70*s, 581, 12), new(x+(85+w)*s, 709, 12), new(x+92*s, 770, 7),
                    new(x+98*s, 810, 0), new(x+92*s, 850, -2), new(x+77*s, 882, -4), new(x+71*s, 929, -6));
            if (pants is 1 or 2)
            {
                Loft(Mix(denim, Ivory, .21f), x, .95f, 0, new(137, 58, 65), new(145, 63, 70),
                    new(167, 64, 71), new(180, 58, 66));
            }
            Skin(side.shoe);
            Loft(shoe, x, .75f, 0, new(35, 58, 143, 49), new(56, 59, 140, 49),
                new(78, 57, 136, 45), new(89, 54, 120, 38), new(113, 52, 87, 9),
                new(139, 55, 78, -3), new(149, 52, 71, -3));
            Loft(Ivory, x, .72f, 0, new(9, 61, 143, 50), new(16, 63, 147, 49),
                new(39, 63, 147, 49), new(44, 60, 143, 49));
            Loft(Ink, x, .71f, 0, new(0, 55, 124, 47), new(8, 61, 142, 49),
                new(13, 62, 144, 49));
            if (pants == 0)
            {
                Loft(Edge, x, .89f, 0, new(87, 57, 92, 5), new(125, 57, 82), new(140, 57, 78));
                Seam(Steel, 6, new(x + s*58, 78, -31), new(x + s*60, 69, 7),
                    new(x + s*59, 84, 52));
                Seam(accent, 7, new(x - 17, 127, -81), new(x, 159, -87), new(x + 17, 127, -81));
            }
            Seam(rib, 8, new(x + s * 46, 110, -58), new(x + s * 57, 70, 23), new(x + s * 57, 74, 85));
            Seam(rib, 8, new(x - 25, 104, -74), new(x, 109, -79), new(x + 25, 104, -74));
            Loft(Mix(shoe, Ink, .28f), x, .74f, 0, new(83, 38, 43, 117), new(92, 39, 37, 101),
                new(119, 38, 14, 84), new(144, 36, 12, 64));
            for (int i = 0; i < 4; ++i)
            {
                float z = 83 + i * 18, y = 135 - i * 12;
                Seam(Ivory, 3, new(x - 36, y - 10, z), new(x, y + 3, z), new(x + 36, y - 10, z));
            }
        }

        Ring[] body;

        Ring AtHeight(float y)
        {
            for (int i = 1; i < body.Length; ++i)
            {
                var a = body[i - 1];
                var b = body[i];
                if (y > b.y) continue;
                float f = Mathf.InverseLerp(a.y, b.y, y);
                return new Ring(y, Mathf.Lerp(a.w, b.w, f), Mathf.Lerp(a.d, b.d, f), Mathf.Lerp(a.z, b.z, f));
            }
            return body[body.Length - 1];
        }

        // Anchor seams and jacket details to the same pattern on both body shapes.
        Vector3 Surface(float x, float y, float bias = 6)
        {
            var r = AtHeight(y);
            const float exponent = .85f;
            float u = Mathf.Clamp01(Mathf.Abs(x) / r.w);
            float depth = Mathf.Pow(1 - Mathf.Pow(u, 2 / exponent), exponent * .5f);
            return new Vector3(x, y, r.z + Mathf.Sign(bias) * r.d * depth + bias);
        }

        void Trim(float y, float width, int color)
        {
            Ring Outer(float h)
            {
                var r = AtHeight(h);
                return new Ring(h, r.w + 4, r.d + 4, r.z);
            }
            Loft(color, 0, .85f, 0, Outer(y), Outer(y + width / 2), Outer(y + width));
        }

        internal void Jacket(Transform chest)
        {
            Skin(chest, chest.parent, 1150, 980);
            Loft(skin, 0, 1, 0, new(1425, 89, 74, 0, 0, .80f), new(1496, 62, 60),
                new(1533, 57, 59, 8, 0, .84f), new(1599, 57, 60, 16, 0, .7f));
            float w = Width, waist = Waist, hem = Hem;
            body = new Ring[] {
                new(hem + 8, waist + 7, 113), new(hem + 28, waist + 10, 121),
                new(hem + 52, waist + 17, 126), new(hem + 66, waist + 12, 118, 0, 0, .91f),
                new(hem + 92, waist + 15, 124), new(1115, waist, 110), new(1210, w - 16, 115, 1),
                new(1272, w - 4, 123, Slim ? 12 : 3), new(1316, w, 130, Slim ? 16 : 4),
                new(1375, w + 5, 125), new(1412, w + 10, 115, -3),
                new(1442, w + 5, 101, -7), new(1470, w - 16, 85, -7),
                new(1487, 121, 73, -5), new(1502, 76, 66)
            };
            if (top is 0 or 6)
            {
                // Drop the shoulder and ease the waist. The satchel and the piping
                // share this pattern, including the channels of the down jacket.
                for (int i = 2; i < 13; ++i)
                {
                    var r = body[i];
                    float puff = top == 0 ? 16 : 11;
                    if (i == 3 || i == 12) puff *= .45f;
                    body[i] = new Ring(r.y, r.w + puff, r.d + puff, r.z, light: r.light);
                }
                if (top == 0)
                {
                    var padded = new System.Collections.Generic.List<Ring>(body);
                    foreach (float y in new[] { 1070f, 1172f, 1275f, 1378f })
                    {
                        var r = AtHeight(y);
                        int i = padded.FindIndex(ring => ring.y > y);
                        // Remove a nearby guide before rounding both sides of the stitch.
                        if (y - padded[i-1].y < 19) padded.RemoveAt(--i);
                        if (padded[i].y - y < 19) padded.RemoveAt(i);
                        padded.Insert(i, new Ring(y-17, r.w, r.d, r.z));
                        padded.Insert(i+1, new Ring(y, r.w-9, r.d-8, r.z, light:.65f));
                        padded.Insert(i+2, new Ring(y+17, r.w, r.d, r.z));
                    }
                    body = padded.ToArray();
                }
            }
            Loft(coat, 0, .85f, Short ? 1 : 2.8f, body);
            Loft(Short ? coat : rib, 0, .88f, 0, new(hem - 8, waist + 12, 126), new(hem, waist + 16, 129),
                new(hem + 31, waist + 16, 128), new(hem + 36, waist + 12, 123));
            if (vendor) Apron();
            else if (Short) Tee();
            else Outerwear();
            if (bag != 1) Backpack();
        }

        void Apron()
        {
            // Bib continuous to the hem. Positive local X is the customer's left.
            Loft(rib, 0, .85f, 1, new(876, 184, 112), new(894, 193, 132), new(986, 196, 136),
                new(1031, 193, 134), new(1114, 182, 122), new(1196, 186, 122));
            Loft(apron ? rib : 0x173F3D, 0, .85f, 0, new(1169, 188, 123), new(1205, 190, 124));
            Loft(rib, 0, .44f, 0, new(1170, 132, 40, 91), new(1210, 114, 44, 91),
                new(1316, 104, 36, 112), new(1377, 99, 32, 112));
            foreach (int s in new[] { -1, 1 })
            {
                Ribbon(rib, 16, 6, Vector3.right, new(s*77, 1350, 136), Surface(s*85, 1407),
                    Surface(s*92, 1452), new(s*91, 1491, 59), new(s*91, 1503, 5),
                    new(s*91, 1483, -71), Surface(s*84, 1400, -7), Surface(s*75, 1340, -7),
                    Surface(s*60, 1195, -7));
                Oval(Brass, new(s*78, 1358, 144), 8, 8, 4);
            }
            Loft(apron ? rib : 0x1B423C, 0, .38f, 0, new(993, 88, 19, 123), new(1100, 92, 17, 118));
            Seam(Brass, 3, new(-86, 1090, 135), new(86, 1090, 135));
            Polo();
        }

        void Polo()
        {
            Loft(rib, 0, .91f, 0, new(1482, 96, 81), new(1515, 82, 70), new(1520, 72, 66));
            foreach (int s in new[] { -1, 1 })
                Sweep(rib, 32, 6, Vector3.right, new Vector3[] {
                    new(s * 50, 1432, 98), new(s * 53, 1472, 79), new(s * 56, 1504, 58)
                }, new[] { .09f, 1f, .74f });
            Oval(Ivory, Surface(0, 1448, 5), 5, 5, 5);
            Oval(Ivory, Surface(0, 1412, 5), 5, 5, 5);
        }

        void Tee()
        {
            if (top == 4) Polo();
            else Loft(rib, 0, .95f, 0, new(1489, 108, 82), new(1499, 86, 74), new(1511, 74, 68));
            if (advisor)
            {
                foreach (int s in new[] { -1, 1 })
                    Ribbon(0x2D626C, 14, 4, Vector3.right, Surface(s*91, 1485, 8),
                        Surface(s*70, 1440, 12), Surface(s*49, 1378, 10), Surface(s*6, 1270, 12));
                var p = Surface(0, 1238, 15);
                Loft(Ivory, 0, .15f, 0, new(1208, 45, 5, p.z), new(1268, 45, 5, p.z));
                Loft(rib, 0, .15f, 0, new(1252, 45, 6, p.z), new(1268, 45, 6, p.z));
                Oval(Brass, Surface(0, 1270, 22), 6, 6, 5);
            }
            else if (Tank) Necklace();
            else if (top == 2)
            {
                for (int i = 0; i < 4; ++i) Trim(1058 + i * 83, 40, rib);
                Trim(1380, 8, accent);
                Trim(1395, 4, Ivory);
            }
            else if (top == 7)
            {
                // A chipped eclipse screenprint.
                Oval(accent, Surface(0, 1310, 1), 80, 80, 9, n: 24);
                Oval(0xBD472A, Surface(13, 1321, 10), 58, 58, 5, n: 18);
                Oval(accent, Surface(24, 1334, 15), 43, 41, 3, n: 16);
                for (int i = 0; i < 3; i++)
                {
                    float x = -38 + i * 24;
                    Seam(coat, 3, Surface(x-17, 1247, 14), Surface(x+7, 1308, 21),
                        Surface(x+25, 1355, 21));
                }
            }
            else if (bag < 2)
                Seam(accent, 4, Surface(-118, 1348), Surface(-100, 1336), Surface(-82, 1348));
        }

        void Necklace()
        {
            // Two different drops, a thick curb chain and a longer pendant.
            for (int s = -1; s <= 1; s += 2)
            {
                Seam(Brass, 6, new(s*80, 1493, top == 0 ? 82 : 45), Surface(s*59, 1441, 18),
                    Surface(s*32, 1409, 19), Surface(0, 1396, 20));
                Seam(Brass, 3, new(s*86, 1490, top == 0 ? 78 : 44), Surface(s*67, 1431, 18),
                    Surface(s*44, 1384, 22), Surface(0, 1347, 27));
                for (int i = 1; i < 5; ++i)
                {
                    float x = i*13;
                    float y = 1396 + x*x*.013f;
                    Seam(0xFFE4A5, 2, Surface(s*x-3, y+4, 25), Surface(s*x+3, y-4, 25));
                }
            }
            Oval(Brass, Surface(0, 1325, 28), 18, 22, 6, n: 12);
            Oval(Edge, Surface(0, 1325, 33), 12, 16, 3);
            Seam(Brass, 3, Surface(-3, 1318, 37), Surface(4, 1333, 37));
        }

        void Outerwear()
        {
            if (top == 0)
            {
                // The hood sits behind the ears. A washed lining shows at the neck.
                Loft(rib, 0, .83f, 3, new(1335, 78, 50, -118), new(1370, 138, 64, -128),
                    new(1441, 162, 78, -111), new(1506, 143, 80, -84), new(1558, 113, 61, -76));
                Loft(Mix(coat, Ivory, .16f), 0, .88f, 1, new(1466, 115, 92, -4),
                    new(1506, 111, 87, -6), new(1531, 103, 80, -7));
                Loft(rib, 0, .82f, 1, new(1458, 123, 105, -5), new(1485, 128, 104, -6),
                    new(1515, 111, 96, -7));
                Necklace();
                for (int s = -1; s <= 1; s += 2)
                {
                    // Contrasting chevron across the yoke and the outer sleeves.
                    Ribbon(Steel, 10, 5, Vector3.up, Surface(s*68, 1408, 9),
                        Surface(s*116, 1416, 9), Surface(s*(Width-24), 1442, 8));
                    Seam(accent, 4, Surface(s*86, 1392, 9), Surface(s*125, 1400, 9),
                        Surface(s*(Width-19), 1424, 8));
                    Seam(Edge, 5, Surface(s*95, 1271, 13), Surface(s*107, 1315, 11),
                        Surface(s*114, 1353, 11));
                    Oval(Steel, Surface(s*114, 1341, 16), 5, 12, 4);
                }
                // Broken diamond, repeated on the hand and the back panel.
                for (int s = -1; s <= 1; s += 2)
                {
                    Ribbon(Steel, 10, 6, Vector3.right, Surface(s*9, 1307, -10),
                        Surface(s*75, 1222, -13), Surface(s*13, 1125, -12));
                    Seam(accent, 5, Surface(s*83, 1248, -12), Surface(s*105, 1222, -12),
                        Surface(s*56, 1155, -14));
                }
                Ribbon(accent, 14, 5, Vector3.right, Surface(-26, 1157, -15), Surface(23, 1285, -15));
            }
            else if (top == 3)
            {
                Polo();
                Trim(1360, 6, accent);
                if (mechanic)
                {
                    // Deux poches de poitrine à rabat et une pression en inox.
                    foreach (int side in new[]{-1,1})
                    {
                        float x=side*85;
                        Ribbon(rib, 34, 4, Vector3.up, Surface(x-37,1288,5), Surface(x,1288,5), Surface(x+37,1288,5));
                        Ribbon(coat, 11, 6, Vector3.up, Surface(x-39,1324,8), Surface(x,1324,8), Surface(x+39,1324,8));
                        Oval(Steel, Surface(x,1321,14), 4, 4, 3);
                    }
                }
            }
            else if (top == 5)
            {
                Loft(rib, 0, .93f, 0, new(1485, 105, 85), new(1510, 87, 75), new(1519, 74, 70));
                Trim(Hem + 37, 11, accent);
                for (int i = 0; i < 7; ++i)
                    Oval(Steel, Surface(0, 995 + 75 * i, 13), 8, 8, 4);
                Oval(accent, Surface(-98, 1344, 4), 35, 35, 19, yaw: -23, n: 16);
                Seam(rib, 7, Surface(-115, 1350, 23), Surface(-98, 1327, 23), Surface(-77, 1361, 23));
            }
            else
            {
                // Soft folded hood and drawcords.
                Loft(coat, 0, .83f, 4, new(1346, 78, 48, -108), new(1375, 127, 60, -116),
                    new(1440, 148, 72, -103), new(1501, 133, 73, -83), new(1533, 102, 53, -74));
                Loft(rib, 0, .90f, 0, new(1460, 119, 99), new(1484, 132, 97), new(1514, 95, 84));
                foreach (int s in new[] { -1, 1 })
                {
                    Seam(Ivory, 4, new(s*45, 1480, 96), Surface(s*39, 1414),
                        Surface(s*50, 1360), Surface(s*52, 1309 + s*19));
                    Oval(accent, Surface(s*52, 1302 + s*19), 5, 12, 5);
                }
            }

            if (top != 6)
            {
                Vector3[] zip = { new(0, Hem, 129), new(0, Hem+36, 131), Surface(0, Hem+93),
                    Surface(0, 1115), Surface(0, 1210), Surface(0, 1272), Surface(0, 1316),
                    Surface(0, 1375), Surface(0, 1412), Surface(0, 1442),
                    new(0, 1472, top == 0 ? 98 : 86), new(0, top == 0 ? 1510 : 1509, top == 0 ? 94 : 75) };
                Ribbon(rib, 13, 5, Vector3.right, zip);
                if (top == 0)
                {
                    for (int i = 0; i < zip.Length; ++i) zip[i] += Vector3.forward * 5;
                    Seam(Steel, 3.5f, zip);
                    Oval(accent, new(1, 1476, 108), 8, 27, 6, -12);
                }
            }
            foreach (int s in new[] { -1, 1 })
            {
                Seam(rib, 4, Surface(0, 1380, -5), Surface(s*72, 1381, -6), Surface(s*138, 1395, -6),
                    Surface(s*(Width-16), 1414, -6), new(s*(Width-14), 1464, 0));
                float px = Waist - 91;
                Ribbon(rib, 11, 5, Vector3.right, Surface(s * px, Hem + 62, 5),
                    Surface(s * (px + 30), Hem + 111, 7), Surface(s * (px + 57), Hem + 164, 5));
                if (top == 3)
                {
                    Seam(rib, 4, Surface(s*57, 1344), Surface(s*97, 1322), Surface(s*138, 1344));
                    Oval(Brass, Surface(s*97, 1334), 6, 6, 4);
                }
            }
        }

        internal void Sleeve(int s, Citizen.Side side)
        {
            float x = s * Shoulder, w = Slim ? 55 : 68;
            if (top == 0) w += 12;
            Skin(side.arm, side.elbow, 1200, 1068);
            if (Short)
            {
                Loft(skin, x, 1, 0, new(854, 22, 28), new(878, 26, 31), new(942, 32, 39), new(1043, 45, 53, 1),
                    new(1084, 46, 52), new(1130, 41, 47, -3), new(1200, w * .78f, w * .9f, 6),
                    new(1280, w * .9f, w * 1.07f, 4), new(1365, w, w + 8),
                    new(1414, w, w+7, 0, -s*4), new(1452, w-9, w-4, 0, -s*14),
                    new(1468, w-28, w-19, 0, -s*27));
                ForearmInk(s, x);
                if (!Tank)
                {
                    Loft(coat, x, .97f, 1.8f, new(1230, w, w + 9), new(1260, w + 5, w + 11),
                        new(1335, w + 4, w + 13), new(1406, w + 7, w + 18),
                        new(1434, w, w+11, 0, -s*5), new(1461, w - 9, w + 5, 0, -s*16),
                        new(1478, w - 25, w - 20, 0, -s*32));
                    Loft(rib, x, .97f, 0, new(1225, w + 2, w + 13), new(1244, w + 5, w + 16));
                    if (top == 2)
                        Loft(rib, x, .97f, 0, new(1278, w+8, w+15), new(1306, w+8, w+16));
                }
            }
            else
            {
                Loft(SleeveColor, x, .94f, 3.8f, new(919, 40, 45), new(931, 54, 60), new(949, 60, 67),
                    new(967, 52, 58, 0, 0, .83f), new(990, 61, 67), new(1013, 56, 64),
                    new(1086, 65, 76), new(1114, 57, 66, -3, 0, .85f), new(1142, 66, 76, -6),
                    new(1163, 60, 71, -4, 0, .89f), new(1204, w + 3, w + 15), new(1241, w, w + 16),
                    new(1305, w + 3, w + 18), new(1390, w + 6, w + 22),
                    new(1430, w, w + 13, 0, -s * 5), new(1454, w - 10, w + 3, 0, -s * 15),
                    new(1471, w - 18, w - 12, 0, -s * 30), new(1481, w - 39, w - 32, 0, -s * 49));
                Loft(rib, x, .97f, 0, new(876, 40, 43), new(915, 47, 52), new(926, 46, 51));
                if (top == 0)
                {
                    for (int j = 0; j < 3; ++j)
                    {
                        float h = 1104 + 113*j;
                        float radius = j == 0 ? 63 : w + 7;
                        Loft(rib, x, .93f, 1, new(h-6, radius, radius+10),
                            new(h+5, radius+1, radius+11));
                    }
                    Seam(Steel, 9, new(x - s*25, 1428, w+17), new(x + s*34, 1411, w+11),
                        new(x + s*(w+8), 1380, 6), new(x + s*36, 1394, -w-13),
                        new(x - s*36, 1417, -w-16));
                    Loft(accent, x, .94f, 0, new(889, 44, 48), new(896, 46, 50));
                }
                if (top == 5)
                    Loft(accent, x, .97f, 0, new(894, 45, 49), new(904, 46, 51));
                if (s > 0)
                {
                    Oval(rib, new(x + w + 2, 1323, 0), 9, 39, 35);
                    Oval(accent, new(x + w + 8, 1323, 0), 6, 27, 25);
                    Seam(rib, 5, new(x + w + 15, 1331, 13), new(x + w + 15, 1316, 0),
                        new(x + w + 15, 1331, -13));
                }
            }
            Skin(side.hand, side.fingers, 793, 766);
            Hand(s, x);
        }

        void ForearmInk(int s, float x)
        {
            if (vendor) return;
            Loft(Ink, x, 1, 0, new(939, 35, 42), new(948, 36, 43));
            Loft(Ink, x, 1, 0, new(955, 37, 44), new(979, 40, 47));
            if (s < 0) return;
            Seam(Ink, 4, new(x, 1101, 52), new(x+26, 1055, 47), new(x, 995, 50),
                new(x-26, 1055, 47), new(x, 1101, 52));
            Seam(Ink, 4, new(x-9, 1010, 52), new(x+9, 1083, 54));
        }

        int SleeveColor => top == 5 ? accent : coat;
    }
}
