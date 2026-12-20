using UnityEngine;

namespace Porto
{
    internal sealed partial class CitizenModel
    {
        const int Ivory = 0xF3EBDD, Ink = 0x232334, Brass = 0xE1A444, Steel = 0xB4B5BC;
        readonly int face, cut, top, pants, hat, bag;
        readonly int skin, hair, iris, coat, rib, denim, accent;
        readonly bool vendor;
        internal bool Slim => face is 1 or 4 or 6 or 7;
        internal bool Broad => vendor || face is 2 or 3;
        internal float Shoulder => Slim ? 174 : 203;
        bool Short => top is 1 or 2 or 4 or 7 or 8;
        bool Tank => top == 1;
        float Width => Slim ? 161 : 193;
        float Waist => Slim ? 141 : 172;
        float Hem => Slim ? 970 : top == 6 ? 894 : 919;

        internal CitizenModel(int look)
        {
            vendor = look == 1;
            face = vendor ? 8 : Wardrobe.Index(look, 0);
            cut = vendor ? 1 : Wardrobe.Index(look, 1);
            top = vendor ? 8 : Wardrobe.Index(look, 2);
            pants = vendor ? 4 : Wardrobe.Index(look, 3);
            hat = vendor ? 6 : Wardrobe.Index(look, 4);
            bag = vendor ? 1 : Wardrobe.Index(look, 5);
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
                _ => (0xBC714E, 0x241F24, 0x674034)
            };
            (coat, rib, accent) = top switch
            {
                1 => (0x2B2533, 0x161925, Brass),
                2 => (0xEBDDC4, 0x1D395C, 0xD65244),
                3 => (0x39587B, 0x233850, 0xC18549),
                4 => (0xDB564E, 0x9D3141, Ivory),
                5 => (0xAE392D, 0x622330, 0xDDD2B5),
                6 => (0x88678C, 0x593D61, 0xFAC576),
                7 => (0xE9A434, 0xA85A25, 0x3C374A),
                8 => (0xDACBAD, 0x105345, Brass),
                _ => (0x185959, 0x103C42, 0xE9A147)
            };
            denim = pants switch
            {
                1 => 0x557B9E, 2 => 0xAB8963, 3 => 0x363445, 4 => 0x2F3441, _ => 0x233040
            };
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
            int shoe = pants is 2 or 4 ? 0x533B36 : pants == 3 ? 0x882F3A : 0xCFC8B9;
            Skin(side.thigh, side.shin, 592, 453);
            pelvis = bones.IndexOf(side.thigh.parent);
            Sections(denim, x, .91f, 2.3f, s,
                new(113, 46, 53, -1, 0, .73f), new(136, 55, 60, -1, 0, .75f), new(154, 58, 66), new(168, 63, 70, -3),
                new(180, 54, 60, -4, 0, .81f), new(204, 58, 69), new(246, 56, 65, -4),
                new(362, 62, 78, -11), new(418, 61, 75, -7), new(456, 59, 69, -5),
                new(480, 68, 77, 0), new(499, 61, 70, 3, 0, .86f), new(531, 70, 79, 10),
                new(581, 71, 80, 12), new(709, 86 + w, 97, 12), new(770, 93, 103, 7), new(810, 99, 109));
            if (pants == 0)
            {
                Loft(denim, x + s * 85, .37f, 0,
                    new(608, 12, 59), new(622, 19, 68), new(763, 23, 68));
                Loft(Ink, x + s * 102, .32f, 0,
                    new(713, 10, 69), new(759, 12, 69));
                Seam(Brass, 4, new(x + s * 115, 731, -17), new(x + s * 115, 731, 17));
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
            Loft(0x173F3D, 0, .85f, 0, new(1169, 188, 123), new(1205, 190, 124));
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
            Loft(0x1B423C, 0, .38f, 0, new(993, 88, 19, 123), new(1100, 92, 17, 118));
            Seam(Brass, 3, new(-86, 1090, 135), new(86, 1090, 135));
            Seam(Ivory, 8, new(19, 1246, 148), new(19, 1323, 153), new(-30, 1323, 153));
            Seam(Ivory, 7, new(19, 1289, 152), new(-15, 1289, 152));
            Seam(Brass, 4, new(-32, 1246, 148), new(-10, 1246, 148));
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
            if (Tank)
            {
                Seam(Brass, 2.6f, new(-67, 1493, 51), Surface(-46, 1441),
                    Surface(0, 1401), Surface(46, 1441), new(67, 1493, 51));
                Oval(Brass, Surface(0, 1390), 10, 13, 4);
            }
            else if (top == 2)
            {
                for (int i = 0; i < 6; ++i) Trim(1048 + i * 58, 28, rib);
                Trim(1390, 10, accent);
            }
            else if (top == 7)
            {
                Oval(accent, Surface(0, 1315, 1), 72, 71, 8, n: 24);
                Oval(0xDB6144, Surface(0, 1330, 9), 43, 44, 5, n: 16);
                for (int i = 0; i < 3; i++)
                {
                    int y = 1318 - i * 17;
                    Seam(Ivory, 4, Surface(-60, y, 16), Surface(-29, y - 6, 16),
                        Surface(3, y + 4, 16), Surface(33, y - 4, 16), Surface(60, y + 3, 16));
                }
            }
            else if (bag < 2)
                Seam(accent, 4, Surface(-118, 1348), Surface(-100, 1336), Surface(-82, 1348));
        }

        void Outerwear()
        {
            if (top == 0)
            {
                Loft(rib, 0, .84f, 1, new(1469, 110, 98, -6), new(1505, 102, 88, -6),
                    new(1540, 110, 91, -7), new(1547, 108, 87, -8));
                Loft(coat, 0, .82f, 1, new(1462, 116, 100, -5), new(1503, 105, 92, -6),
                    new(1538, 116, 96, -7));
                Seam(accent, 5, Surface(-114, 1365), Surface(-98, 1355), Surface(-82, 1365));
            }
            else if (top == 3)
            {
                Polo();
                Trim(1360, 6, accent);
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
                    new(0, 1472, top == 0 ? 98 : 86), new(0, top == 0 ? 1534 : 1509, top == 0 ? 94 : 75) };
                Ribbon(rib, 13, 5, Vector3.right, zip);
                if (top == 0)
                {
                    for (int i = 0; i < zip.Length; ++i) zip[i] += Vector3.forward * 5;
                    Seam(Steel, 3.5f, zip);
                    Oval(Steel, new(1, 1502, 98), 8, 26, 6, -12);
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
            Skin(side.arm, side.elbow, 1200, 1068);
            if (Short)
            {
                Loft(skin, x, 1, 0, new(854, 22, 28), new(878, 26, 31), new(942, 32, 39), new(1043, 45, 53, 1),
                    new(1084, 46, 52), new(1130, 41, 47, -3), new(1200, w * .78f, w * .9f, 6),
                    new(1280, w * .9f, w * 1.07f, 4), new(1365, w, w + 8),
                    new(1414, w, w+7, 0, -s*4), new(1452, w-9, w-4, 0, -s*14),
                    new(1468, w-28, w-19, 0, -s*27));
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

        int SleeveColor => top == 5 ? accent : coat;
    }
}
