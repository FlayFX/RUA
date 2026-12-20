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
            bool compact = bag == 3;
            int shell = compact ? 0x352634 : 0x363D42;
            int trim = compact ? Edge : 0x24222A;
            int badge = compact ? 0xAC8360 : 0x78806B;
            float rear = top is 0 or 6 ? -225 : -189;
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
            if (compact)
            {
                Loft(shell, 0, .44f, 2, new(1050, 119, 61, rear), new(1070, 144, 77, rear),
                    new(1281, 144, 78, rear), new(1315, 115, 65, rear));
                Loft(trim, 0, .45f, 0, new(1230, 148, 81, rear), new(1297, 144, 81, rear),
                    new(1316, 117, 68, rear));
                for (int s = -1; s <= 1; s += 2)
                {
                    Loft(Leather, s*65, .38f, 0, new(1080, 54, 21, rear-80),
                        new(1177, 58, 23, rear-80));
                    Seam(badge, 3, new(s*17, 1160, rear-104), new(s*112, 1160, rear-104));
                    Ribbon(Edge, 17, 6, Vector3.right, new(s*65, 1245, rear-81),
                        new(s*65, 1218, rear-81), new(s*65, 1191, rear-94));
                    Seam(Brass, 5, new(s*46, 1221, rear-90), new(s*84, 1221, rear-90));
                }
                Seam(trim, 13, new(-59, 1304, rear), new(-41, 1348, rear), new(41, 1348, rear),
                    new(59, 1304, rear));
            }
            else
            {
                Loft(shell, 0, .58f, 2, new(1002, 108, 62, rear), new(1020, 149, 85, rear),
                    new(1368, 145, 80, rear), new(1422, 122, 67, rear));
                Loft(trim, 0, .59f, 0, new(1000, 123, 75, rear), new(1023, 153, 90, rear),
                    new(1055, 154, 88, rear));
                Loft(0x41454C, 0, .53f, 0, new(1076, 104, 42, rear - 69), new(1096, 119, 53, rear - 69),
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
            float z = top is 0 or 6 ? -186 : -145;
            Ribbon(Edge, 32, 9, Vector3.right, new(-123, 1020, -141), Surface(-38, 1120, -11),
                Surface(41, 1240, -16), new(107, 1351, z), new(shoulder, 1443, z + 17),
                new(shoulder, 1487, -36), new(shoulder, 1486, 36), Surface(127, 1430, 20),
                Surface(65, 1328, 24), Surface(7, 1258, 27), Surface(-32, 1210, 21),
                Surface(-100, 1126, 20), Surface(-Waist+15, 1085, 18), new(-side, 1035, 56),
                new(-side, 1030, -58), new(-152, 1030, -139));
            foreach (int s in new[] { -1, 1 })
            {
                Seam(Steel, 3, new(65 + s * 26, 1282 - s * 16, z + 3),
                    new(84 + s * 26, 1312 - s * 16, z + 3));
                Seam(Steel, 3, new(48 + s * 10, 1313 + s * 15, z + 3),
                    new(101 + s * 10, 1281 + s * 15, z + 3));
            }
            Ribbon(Leather, 22, 8, Vector3.right, Surface(-22, 1227, 31), Surface(38, 1300, 34));
            Seam(Steel, 4, Surface(62, 1366, 32), Surface(101, 1343, 26));
            Seam(Brass, 5, Surface(-14, 1278, 38), Surface(22, 1250, 38));
            Loft(Leather, -111, .50f, 1.8f, new(855, 107, 60, -139), new(870, 136, 79, -139),
                new(1028, 132, 75, -139), new(1068, 104, 63, -139));
            Loft(Edge, -111, .56f, 0, new(1012, 135, 78, -142), new(1023, 134, 77, -142));
            Loft(Edge, -111, .41f, 0, new(891, 90, 22, -215), new(984, 99, 24, -215));
            Seam(Brass, 4, new(-187, 961, -241), new(-39, 961, -241));
            Ribbon(accent, 8, 4, Vector3.right, new(-172, 961, -246), new(-170, 929, -246),
                new(-180, 893, -247));
            Seam(Steel, 3, new(-131, 917, -241), new(-84, 917, -241));
            Seam(Steel, 6, new(-56, 1019, -217), new(-67, 982, -241));
        }
    }
}
