using UnityEngine;

namespace Porto
{
    internal sealed partial class CitizenModel
    {
        const int Leather = 0x352E33, Edge = 0x1B1822;

        void Backpack()
        {
            if (bag == 0)
            {
                Sling();
                return;
            }
            bool crab = bag == 3;
            int shell = crab ? 0xD44A33 : 0x224C6C;
            int trim = crab ? 0x863431 : 0xAC6742;
            int badge = crab ? 0xF58C4E : 0xECA54B;
            float rear = top == 6 ? -231 : -189;
            foreach (int s in new[] { -1, 1 })
            {
                float x = s * (Width - 60);
                Ribbon(trim, 29, 9, Vector3.right, new(s*96, 1290, rear), Surface(x, 1414, -16),
                    new(x, 1484, -61), new(x, 1496, 10), new(x, 1473, 72),
                    Surface(x, 1410, 16), Surface(x * .93f, 1325, 18), Surface(x, 1257, 19),
                    Surface(s*(Waist-22), 1151, 19), new(s*(Waist+11), 1080, 3),
                    new(s*(Waist+1), 1044, -79), new(s*105, 1076, rear));
                Ribbon(badge, 17, 10, Vector3.right, Surface(x, 1394, 18), Surface(x * .93f, 1324, 23),
                    Surface(x, 1280, 19));
                Seam(Brass, 5, Surface(x - 17, 1352, 29), Surface(x + 17, 1352, 29));
            }
            if (crab)
            {
                Oval(shell, new(0, 1211, rear), 168, 139, 94, n: 20);
                Oval(badge, new(0, 1183, rear - 69), 113, 77, 32, n: 16);
                for (int s = -1; s <= 1; s += 2)
                {
                    Seam(trim, 18, new(s*125, 1235, rear), new(s*171, 1284, rear - 4), new(s*166, 1328, rear - 8));
                    Oval(shell, new(s*155, 1347, rear - 16), 28, 53, 28, s*21);
                    Oval(shell, new(s*195, 1348, rear - 16), 22, 40, 23, -s*17);
                    for (int i = 0; i < 3; ++i)
                        Seam(trim, 14, new(s*105, 1164 - 24*i, rear), new(s*(163 - 17*i), 1160 - 24*i, rear - 14),
                            new(s*(185 - 17*i), 1121 - 26*i, rear - 12));
                    Oval(Ivory, new(s*53, 1257, rear - 82), 30, 34, 19, n: 14);
                    Oval(Ink, new(s*48, 1256, rear - 98), 13, 20, 7);
                    Oval(Ivory, new(s*48 - 4, 1265, rear - 105), 4, 5, 2);
                }
                Seam(trim, 5, new(-34, 1198, rear - 101), new(-20, 1183, rear - 104),
                    new(0, 1176, rear - 104), new(20, 1183, rear - 104), new(34, 1198, rear - 101));
            }
            else
            {
                Loft(shell, 0, .58f, 2, new(1002, 108, 62, rear), new(1020, 149, 85, rear),
                    new(1368, 145, 80, rear), new(1422, 122, 67, rear));
                Loft(trim, 0, .59f, 0, new(1000, 123, 75, rear), new(1023, 153, 90, rear),
                    new(1055, 154, 88, rear));
                Loft(0x355F7C, 0, .53f, 0, new(1076, 104, 42, rear - 69), new(1096, 119, 53, rear - 69),
                    new(1192, 117, 54, rear - 69), new(1216, 105, 44, rear - 67));
                Seam(Brass, 4, new(-88, 1188, rear - 115), new(0, 1188, rear - 125), new(88, 1188, rear - 115));
                Loft(badge, 0, .46f, 1, new(1338, 157, 87, rear), new(1370, 168, 95, rear), new(1419, 157, 87, rear));
                Ribbon(trim, 24, 8, Vector3.right, new(0, 1273, rear - 82), new(0, 1382, rear - 95),
                    new(0, 1424, rear - 66), new(0, 1427, rear));
                Seam(Brass, 6, new(-23, 1329, rear - 99), new(23, 1329, rear - 99));
            }
        }

        void Sling()
        {
            float side = Waist + 13, shoulder = Width - 47;
            float z = top == 6 ? -177 : -145;
            Ribbon(Leather, 28, 8, Vector3.right, new(-123, 1020, -141), Surface(-38, 1120, -11),
                Surface(41, 1240, -11), new(107, 1351, z), new(shoulder, 1443, z + 17),
                new(shoulder, 1487, -36), new(shoulder, 1486, 36), Surface(127, 1430, 20),
                Surface(65, 1328, 21), Surface(7, 1258, 22), Surface(-32, 1210, 21),
                Surface(-100, 1126, 20), Surface(-Waist+15, 1085, 18), new(-side, 1035, 56),
                new(-side, 1030, -58), new(-152, 1030, -139));
            foreach (int s in new[] { -1, 1 })
            {
                Seam(Steel, 3, new(65 + s * 26, 1282 - s * 16, z + 3),
                    new(84 + s * 26, 1312 - s * 16, z + 3));
                Seam(Steel, 3, new(48 + s * 10, 1313 + s * 15, z + 3),
                    new(101 + s * 10, 1281 + s * 15, z + 3));
            }
            Ribbon(Edge, 22, 8, Vector3.right, Surface(-22, 1227, 28), Surface(38, 1300, 29));
            Seam(Brass, 5, Surface(-14, 1278, 38), Surface(22, 1250, 38));
            Loft(Leather, -111, .50f, 1.8f, new(855, 107, 60, -139), new(870, 136, 79, -139),
                new(1028, 132, 75, -139), new(1068, 104, 63, -139));
            Loft(Edge, -111, .56f, 0, new(1012, 135, 78, -142), new(1023, 134, 77, -142));
            Loft(Edge, -111, .41f, 0, new(891, 90, 22, -215), new(984, 99, 24, -215));
            Seam(Brass, 5, new(-187, 961, -241), new(-141, 961, -241));
            Seam(Steel, 6, new(-56, 1019, -217), new(-67, 982, -241));
        }
    }
}
