using UnityEngine;

namespace Porto
{
    internal sealed partial class CitizenModel
    {
        const int Lash = 0x21171C;

        static readonly Ring[] Skull = {
            new(1532, 19, 26, 70), new(1537, 32, 45, 64), new(1547, 48, 62, 51),
            new(1559, 59, 77, 35), new(1571, 67, 79, 32), new(1581, 70, 81, 33),
            new(1592, 73, 88, 26), new(1603, 77, 91, 23), new(1609, 80, 92, 20), new(1615, 82, 94, 18),
            new(1619, 84, 96, 17),
            new(1625, 86, 98, 16), new(1636, 87, 99, 13), new(1643, 86, 98, 12),
            new(1650, 85, 99, 11), new(1659, 85, 100, 11), new(1668, 86, 103, 12),
            new(1675, 87, 104, 12), new(1694, 89, 106, 9), new(1716, 87, 101, 8),
            new(1744, 77, 90, 8), new(1769, 49, 59, 9), new(1779, 15, 17, 9)
        };

        internal void Portrait(Transform head, Transform eyes, Transform gaze)
        {
            Skin(head);
            float jaw = Slim ? .9f : face is 2 or 3 ? 1.1f : 1;
            float stubble = face switch { 0 => .70f, 3 => .48f, 5 => .59f, 8 => .12f, _ => 0 };
            float nose = face is 2 or 4 ? 1.19f : Slim ? .85f : 1;
            Dye(skin);
            const int n = 56;
            foreach (var ring in Skull)
                for (int i = 0; i < n; ++i)
                {
                    float a = i * 2 * Mathf.PI / n;
                    a -= .35f * Mathf.Sin(a);
                    float x = ring.w * Mathf.Sin(a);
                    float y = ring.y;
                    float z = ring.z + ring.d * Shape(Mathf.Cos(a), .69f);
                    float front = Mathf.Clamp01(z / 80);
                    float socket = Mathf.Exp(-Mathf.Pow((Mathf.Abs(x) - 35) / 20, 2)
                        - Mathf.Pow((y - 1650) / 14, 2)) * front;
                    float cheek = Mathf.Exp(-Mathf.Pow((Mathf.Abs(x) - 46) / 23, 2)
                        - Mathf.Pow((y - 1620) / 16, 2)) * front;
                    float hollows = Mathf.Exp(-Mathf.Pow((Mathf.Abs(x) - 36) / 24, 2)
                        - Mathf.Pow((y - 1637) / 8, 2)) * front;
                    float beard = Mathf.Clamp01((1573 + Mathf.Abs(x) * .78f - y) / 16) * Mathf.Clamp01((z+6) / 24);
                    float bridge = Mathf.Exp(-Mathf.Pow(x / 10, 2) - Mathf.Pow((y - 1636) / 25, 2));
                    float tip = Mathf.Exp(-Mathf.Pow(x / (13*nose), 2) - Mathf.Pow((y - 1615) / 10, 2));
                    float height = Slim ? 18 : 21;
                    x *= Mathf.Lerp(jaw, 1, Mathf.InverseLerp(1565, 1630, y));
                    Vertex(new(x, y, z - 7 * socket + 4 * cheek + (14 * bridge + height * tip) * front),
                        1 - .23f * socket - stubble * beard + .03f * cheek - .15f * (1 - front)
                        - (vendor ? .04f : face == 0 ? .38f : .23f) * hollows);
                }
            Close(n, Skull.Length);
            for (int s = -1; s <= 1; s += 2)
            {
                Oval(skin, new(s*11*nose, 1612, 117), 7*nose, 6, 8);
                Oval(Mix(skin, Lash, .56f), new(s*10*nose, 1608, 123), 3.6f, 1.8f, 2);
                Oval(skin, new(s*86, 1628, 4), 13, 29, 16, -s*10, 0, 14);
                Oval(Mix(skin, 0x853C34, .61f), new(s*95, 1627, 12), 6, 17, 8, -s*11);
                Oval(skin, new(s*94, 1620, 15), 6, 8, 5);
                if (Slim || face == 0)
                    Oval(Brass, new(s*90, 1604, 14), 5, 5, 5);
                if (face is 1 or 6 or 8)
                    for (int i = 0; i < 6; ++i)
                    {
                        float x = 28 + i * 5.3f;
                        Oval(Mix(skin, 0x703826, .39f), new(s*x, 1624 + 4*Mathf.Sin(i*9+s),
                            118 - x*x * .0063f), 1.5f, 1.3f, 1.5f, n: 6);
                    }
                int brow = Mix(hair, Lash, .21f);
                float h = s > 0 && face != 3 ? 1 : 0;
                float low = vendor ? 0 : face == 0 ? 9 : 5;
                Sweep(brow, Slim ? 3.5f : 5.3f, 4.5f, Vector3.up, new Vector3[] {
                    new(s*12, 1673-low, 115), new(s*21, 1673-low*.8f, 115), new(s*35, 1675+h-low*.4f, 112),
                    new(s*48, 1676+2*h, 105), new(s*61, 1671+h, 94), new(s*66, 1668, 87)
                }, new[] {.42f, 1, 1, .85f, .52f, .12f});
                if (!vendor)
                    Sweep(Mix(skin, 0x50263C, .44f), 1.8f, 1.9f, Vector3.up,
                        new Vector3[] { new(s*17, 1639, 111), new(s*32, 1634, 108),
                            new(s*47, 1635, 102), new(s*58, 1640, 94) },
                        new[] { .2f, 1, .8f, .1f });
                Skin(eyes);
                Eye(s, gaze);
                Skin(head);
            }
            if (face == 0)
            {
                // Healed cut through the brow and a single brass hoop.
                Sweep(Mix(skin, Ivory, .34f), 2.4f, 2.4f, Vector3.right,
                    new Vector3[] { new(-53, 1695, 101), new(-47, 1677, 110),
                        new(-39, 1663, 109) }, new[] { .15f, 1, .14f });
                var hoop = new Vector3[13];
                for (int i = 0; i < hoop.Length; ++i)
                {
                    float a = i * Mathf.PI / 6;
                    hoop[i] = new(94 + 10 * Mathf.Sin(a), 1595 + 12 * Mathf.Cos(a), 13);
                }
                Seam(Brass, 2.6f, hoop);
                Seam(Ink, 2.1f, new(50, 1622, 104), new(57, 1627, 99), new(63, 1622, 94),
                    new(57, 1615, 99), new(50, 1622, 104));
            }
            Mouth();
            Hair();
            if(headphones)
            {
                var band=new Vector3[21];
                for(int i=0;i<band.Length;i++)
                {
                    float angle=i*Mathf.PI/20;
                    band[i]=new Vector3(111*Mathf.Cos(angle),1642+151*Mathf.Sin(angle),0);
                }
                Ribbon(0x201e26,16,8,Vector3.forward,band);
                foreach(int s in new[]{-1,1})
                {
                    Oval(0x29272e,new(s*96,1637,0),20,54,48,0,0,20);
                    Oval(0xc58244,new(s*114,1637,0),14,47,43,0,0,20);
                    Oval(0x20232a,new(s*122,1637,0),10,40,38,0,0,20);
                }
            }
            if (hat is 1 or 5) Glasses();
            if (hat == 4) Bandana();
        }

        void Bandana()
        {
            Loft(Edge, 0, .85f, .9f, new(1516, 57, 74, 39), new(1540, 78, 89, 38),
                new(1573, 83, 98, 38), new(1600, 88, 107, 29), new(1625, 92, 116, 23));
            for (int s = -1; s <= 1; s += 2)
            {
                Seam(0x635A65, 3, new(0, 1620, 141), new(s*42, 1620, 132),
                    new(s*76, 1620, 101), new(s*91, 1620, 35));
                for (int i = 0; i < 3; ++i)
                {
                    float x = 11 + 19*i;
                    float z = 139 - i*i*2.5f;
                    Sweep(Ivory, 8, 3.5f, Vector3.right,
                        new Vector3[] { new(s*x, 1601, z), new(s*x, 1587, z),
                            new(s*(x-3), i == 2 ? 1552 : 1569, z - (i == 2 ? 5 : 1)) },
                        new[] { 1f, .82f, .04f });
                }
            }
        }

        static Vector3 Cornea(int s, float x, float y, float offset = 0)
        {
            return new Vector3(s * (34 + x), 1650 + y, 110 - .27f*x - .009f*x*x - .029f*y*y + offset);
        }

        void Eye(int s, Transform gaze)
        {
            // Almond-shaped sclera follows the cheek instead of a separate eyeball.
            Dye(vendor ? 0xD9CEC6 : 0xDCB4A7);
            const int n = 12;
            float height = vendor ? 8f : face == 0 ? 6.1f : Slim ? 8f : 7f;
            var lid = new Vector3[n+1];
            var rim = new Vector3[n+1];
            for (int i = 0; i <= n; ++i)
            {
                float t = 2f*i/n - 1, x = t * 19;
                float y = height * (1 - t * t) + .4f;
                lid[i] = Cornea(s, x, y + t, .8f);
                rim[i] = Cornea(s, x, -.78f*y + t, .6f);
                for (int j = 0; j < 4; ++j)
                {
                    int a = points.Count;
                    Vertex(Cornea(s, x, y * (j * .59f - .78f) + t), j == 3 ? .86f : 1);
                    if (i==0 || j==0) continue;
                    if (s > 0) { Face(a-5,a-1,a); Face(a-5,a,a-4); }
                    else { Face(a-5,a,a-1); Face(a-5,a-4,a); }
                }
            }
            Seam(Lash, Slim ? 2.1f : 1.7f, lid);
            Seam(Mix(skin, Lash, .23f), 1.15f, rim);
            Skin(gaze);
            Oval(Lash, Cornea(s, -.7f, .9f), 7.9f, height*.96f, 2, 0, s*14, 14);
            Oval(iris, Cornea(s, -.7f, .5f, 1.2f), 6.6f, height*.81f, 2, 0, s*14, 12);
            Oval(Lash, Cornea(s, -.7f, .7f, 2.6f), 4, 5, 1.6f, 0, s*14);
            Oval(Ivory, Cornea(s, -2*s, 3.4f, 4.4f), 1.65f, 1.65f, .85f, n: 8);
        }

        void Mouth()
        {
            int lip = Mix(skin, Slim ? 0x972D3E : 0x854337, .62f);
            float size = face is 2 or 4 ? 1.18f : 1;
            float smile = vendor ? 5.5f : face == 0 ? -3.5f : Slim ? 1 : -1.5f;
            Sweep(lip, 3.2f * size, 3.5f, Vector3.up, new Vector3[] {
                new(-24, 1583+smile, 111), new(-12, 1586, 115), new(-6, 1587, 116),
                new(0, 1585, 116), new(6, 1587, 116), new(12, 1586, 115), new(24, 1584+smile, 111)
            }, new[] {.2f, .81f, 1, .8f, 1, .81f, .2f});
            Oval(Mix(lip, skin, .28f), new(0, 1579, 112), 18, 4*size, 5, n: 14);
            Seam(Mix(lip, Lash, .74f), 1.75f, new(-25, 1583+smile, 111), new(-15, 1583, 116),
                new(0, 1582, 118), new(15, 1583, 116), new(25, 1584+smile, 111));
            if (face is 0 or 3 or 5)
                for (int s = -1; s <= 1; s += 2)
                    Sweep(Mix(hair, skin, .14f), face == 3 ? 5 : 3.6f, 3.5f, Vector3.up,
                        new Vector3[] {new(s*2, 1595, 115), new(s*11, 1596, 115),
                            new(s*21, 1593, 113), new(s*29, 1587, 109)},
                        new[] {.61f, 1, .83f, .28f});
        }

        void Glasses()
        {
            for (int s = -1; s <= 1; s += 2)
            {
                if (hat == 1)
                {
                    Oval(Ink, new(s*38, 1650, 123), 34, 24, 6, s*7, s*14, 18);
                    Oval(0x2E4152, new(s*38, 1650, 128), 30, 20, 4, s*7, s*14, 16);
                    Seam(0x638089, 2, new(s*27, 1662, 134), new(s*38, 1665, 133), new(s*49, 1664, 129));
                }
                else
                {
                    var rim = new Vector3[25];
                    for (int j = 0; j < rim.Length; ++j)
                    {
                        float a = 2*Mathf.PI*j / (rim.Length - 1);
                        rim[j] = new(s*(37 + 28*Mathf.Sin(a)), 1650 + 24*Mathf.Cos(a), 120 - 7*Mathf.Sin(a));
                    }
                    Seam(Ink, 3.2f, rim);
                }
                Seam(Brass, 3, new(s*64, 1658, 114), new(s*87, 1651, 53), new(s*89, 1651, 3));
            }
            Seam(Brass, 3, new(-11, 1657, 127), new(0, 1660, 130), new(11, 1657, 127));
        }
    }
}
