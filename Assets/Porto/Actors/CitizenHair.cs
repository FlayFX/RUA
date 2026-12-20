using UnityEngine;

namespace Porto
{
    internal sealed partial class CitizenModel
    {
        internal float TopHeight => hat switch
        {
            2 or 3 => 1.83f,
            4 => cut == 2 ? 1.94f : 1.90f,
            _ => cut == 2 ? 1.86f : 1.82f
        };

        void Hair()
        {
            // A single close-fitting cap under the locks. The hairline wraps
            // around the ears and fades at the nape on shorter cuts.
            // Reserve one gradient from the skin tone into the cropped sides.
            // The upper bits give this row its own identity in the colour atlas.
            Dye(hair | 0x1000000);
            fadeRow = swatch;
            const int n = 40;
            bool hidden = hat is 2 or 3 or 6;
            bool shortCut = cut is 0 or 1 or 3;
            for (int j = 0; j <= 10; ++j)
                for (int i = 0; i < n; ++i)
                {
                    float a = i * 2 * Mathf.PI / n;
                    float f = Mathf.Cos(a), side = Mathf.Sin(a);
                    float y0 = 1655 + 58*f - 20*side*side + 4*Mathf.Sin(a*3)*f;
                    if (face == 3 && f > 0) y0 += 9 * Mathf.Sin(a*3) * Mathf.Sin(a*3);
                    float y = Mathf.Lerp(y0, 1779, j / 10f);
                    int p = 1;
                    while (p < Skull.Length-1 && Skull[p].y < y) ++p;
                    Ring lo = Skull[p-1], hi = Skull[p];
                    float t = Mathf.InverseLerp(lo.y, hi.y, y);
                    float margin = j == 0 ? -1 : shortCut || hidden ? 4 : 7;
                    float width = Mathf.Lerp(lo.w, hi.w, t) + margin;
                    float depth = Mathf.Lerp(lo.d, hi.d, t) + margin;
                    float z = Mathf.Lerp(lo.z, hi.z, t);
                    float coverage = shortCut ? Mathf.Lerp(.31f, 1f, j / 3f + Mathf.Max(0, f)*.5f) : 1;
                    Vertex(new(width*side, y + margin*Mathf.Clamp01((y - 1716) / 55), z + depth*Shape(f, .69f)), coverage);
                }
            Close(n, 11, false);
            if (hidden)
            {
                Headwear();
                return;
            }

            if (cut == 0) Curls();
            if (cut is 1 or 4) SweepBack();
            if (cut == 4) Bob();
            if (cut is 2 or 5) Plait();
        }

        // Round the ridge between the guide points with midpoint samples of
        // a Catmull–Rom curve. A lock keeps the same cross-section throughout.
        void Lock(int color, float width, float depth, Vector3 axis, Vector3[] path, float[] radius)
        {
            int count = path.Length;
            var curve = new Vector3[2*count - 1];
            var size = new float[curve.Length];
            for (int i = 0; i < count; ++i)
            {
                curve[2*i] = path[i];
                size[2*i] = radius[i];
                if (i == 0) continue;
                curve[2*i - 1] = (9*(path[i-1] + path[i]) - path[Mathf.Max(0, i-2)] -
                    path[Mathf.Min(count-1, i+1)]) / 16;
                size[2*i - 1] = .5f * (radius[i-1] + radius[i]);
            }
            Sweep(color, width, depth, axis, curve, size);
        }

        void Curls()
        {
            // Swept sections overlap at the roots. Each breaks away at a
            // different angle so the silhouette doesn't form a chain of spheres.
            for (int j = 0; j < 2; ++j)
                for (int i = 0; i < 16 - 6*j; ++i)
                {
                    float a = 2 * Mathf.PI * (i + .35f*j) / (16 - 6*j);
                    float x = Mathf.Sin(a), z = Mathf.Cos(a);
                    float h = 1707 + z * 12 + 7*Mathf.Sin(7*a) + 32*j;
                    float r = 86 - j*35;
                    float twist = 19*Mathf.Sin(i*41 + j) + 15;
                    Vector3 P(float radius, float y, float turn) =>
                        new(x*radius + z*turn, h+y, 9 + 1.19f*z*radius - x*turn);
                    int tint = Mix(hair, 0xA97E62, .038f*(i%3));
                    Lock(tint, 22-j*3, 18, new Vector3(z, 0, -x), new Vector3[] {
                        P(r-9, -10, 0), P(r+1, 8, 1), P(r+2, 24, twist*.6f),
                        P(r-9, 40, twist), P(r-33, 46, twist-4), P(r-45, 28, twist-17)
                    }, new[] { .24f, .82f, 1, 1.08f, .79f, .14f });
                }
        }

        void SweepBack()
        {
            // Offset part, swept volume and tapered strands running around
            // the temple. The edges touch the cap before the ends of the locks.
            for (int i = 0; i < 8; ++i)
            {
                float t = i/7f;
                float x = -74 + 123 * t;
                float h = 1774 + 14*Mathf.Sin(t*Mathf.PI);
                int tint = Mix(hair, 0xE1B390, i%3*.029f);
                Lock(tint, 17, 18, Vector3.right, new Vector3[] {
                    new(x + 24, 1700 + t*17, 93 - Mathf.Abs(x)*.20f),
                    new(x + 22, 1720 + 12*t, 104 - Mathf.Abs(x)*.19f),
                    new(x + 1, 1750 + 13*t, 98 - Mathf.Abs(x)*.38f),
                    new(x - 12, h-5, 61 - t * 25), new(x + 5, h, 12 - 38 * t),
                    new(x + 13, h-21, -44), new(x + 22, h-41, -65)
                }, new[] { .17f, .67f, .98f, 1, 1, .67f, .21f });
            }
            for (int s = -1; s <= 1; s += 2)
                Lock(hair, 15, 20, Vector3.right, new Vector3[] {
                    new(s*72, 1694, 57), new(s*83, 1720, 63), new(s*76, 1740, 28),
                    new(s*79, 1731, -34), new(s*67, 1707, -61)
                }, new[] { .15f, .58f, 1, .74f, .24f });
        }

        void Bob()
        {
            Loft(hair, 0, .85f, 2, new(1512, 99, 41, -68), new(1560, 104, 62, -56),
                new(1665, 102, 77, -38), new(1735, 85, 67, -36));
            for (int i = 0; i < 15; ++i)
            {
                float a = Mathf.Lerp(1, 2*Mathf.PI-1, i/14f);
                Vector3 P(float r, float y) => new(Mathf.Sin(a)*r, y, Mathf.Cos(a)*r*1.1f - 9);
                Lock(Mix(hair, 0xE6B08F, .04f*(i%4)), 21, 19, Vector3.right,
                    new Vector3[] { P(54, 1755), P(91, 1714), P(94, 1657), P(99, 1591),
                        P(103, 1558), P(92, 1511+13*Mathf.Sin(i*33)) }, new[] { .3f, .7f, 1, .9f, .85f, .23f });
            }
        }

        void Plait()
        {
            bool bun = cut == 2;
            for (int i = -5; i <= 5; i++)
            {
                float x = i*16, y = 1783-i*i*1.93f;
                var strand = new Vector3[] {
                    new(x, 1712-1.1f*i*i, 104-1.8f*i*i), new(x, y-30, 89-i*i), new(x, y, 30),
                    new(x*.9f, y-5, -38), new(x*.82f, y-34, -76+i*i),
                    new(x, 1675, -102+i*i), new(x*1.2f, 1561, -103+i*i),
                    new(x*1.25f, 1480 + 19*Mathf.Sin(i*32), -125+i*i)
                };
                if (bun)
                {
                    strand[3] = new(x*.47f, 1787, -48);
                    strand[4] = new(x*.47f, 1752, -84);
                    strand[5] = new(x*.51f, 1702, -97);
                    strand[6] = new(x*.7f, 1634, -96);
                    strand[7] = new(x*.79f, 1611, -68);
                }
                Lock(Mix(hair, 0xC28C6B, .035f * ((i+5)%3)), 12, 14, Vector3.right, strand,
                    new[] { .2f, .89f, 1, 1, .94f, .91f, .88f, .5f });
                if (!bun && (i&1)==0)
                    Oval(Brass, Vector3.Lerp(strand[6], strand[7], .66f), 10, 7, 12);
            }
            if (!bun) return;
            Oval(hair, new(0, 1797, -57), 67, 57, 65, 5, 8, 18);
            for (int i = 0; i < 3; ++i)
                Oval(Mix(hair, 0x916342, .07f*i), new(0, 1777 + i * 21, -58),
                    68 - 5*i, 20, 71 - i*5, i*23, 0, 16);
            Loft(accent, 0, .95f, 0, new(1744, 46, 50, -55), new(1752, 55, 56, -55));
        }

        void Headwear()
        {
            if (hat == 3)
            {
                const int wool = 0xCE652B;
                Loft(wool, 0, .92f, 0, new(1676, 101, 124, 9), new(1724, 104, 118, 8),
                    new(1775, 93, 104, -2), new(1815, 58, 67, -16), new(1824, 21, 28, -20));
                Loft(0xE87C32, 0, .9f, 0, new(1677, 106, 123, 8), new(1687, 110, 127, 8),
                    new(1728, 108, 124, 8), new(1733, 104, 120, 8));
                Loft(Ivory, -22, .43f, 0, new(1686, 17, 5, 131), new(1721, 17, 6, 131));
                Seam(Ink, 3, new(-32, 1702, 137), new(-22, 1695, 137), new(-12, 1711, 137));
                return;
            }
            int cloth = vendor ? rib : 0x27283A;
            Loft(cloth, 0, .92f, 0, new(1688, 102, 121, 9), new(1712, 104, 123, 9),
                new(1765, 90, 107, 7), new(1792, 55, 71, 7), new(1803, 11, 12, 7));
            Loft(Mix(cloth, Ink, .31f), 0, .92f, 0, new(1686, 104, 123, 9), new(1699, 106, 125, 9));
            int s = vendor ? 1 : -1;
            Oval(cloth, new(0, 1693, 7+s*132), 104, 8, 69, 0, 0, 20);
            Oval(Brass, new(0, 1741, 6+s*117), 24, 22, 6, n: 14);
            Seam(cloth, 4, new(-11, 1743, 6+s*129), new(0, 1732, 6+s*129), new(11, 1749, 6+s*129));
            Oval(Brass, new(0, 1804, 8), 11, 6, 11);
            if (!vendor)
                Seam(Brass, 5, new(-33, 1694, 132), new(33, 1694, 132));
        }

        void Gull()
        {
            int h = cut == 2 ? 1864 : cut == 3 ? 1802 : 1823;
            float z = cut == 2 ? -43 : 13;
            Oval(Ivory, new(0, h, z), 50, 36, 76, n: 14);
            Oval(Ivory, new(-8, h+38, z+39), 34, 34, 34, n: 14);
            Oval(0xF1A52D, new(-10, h+34, z+78), 15, 10, 27, yaw: -8);
            for (int s = -1; s <= 1; s += 2)
            {
                Oval(0x839BA3, new(s*40, h+7, z-17), 17, 23, 64, yaw:s*10);
                Oval(Ink, new(-8+s*23, h+46, z+59), 5, 6, 6);
                Oval(Ink, new(s*25, h+12, z-80), 10, 9, 25, yaw:s*13);
            }
        }
    }
}
