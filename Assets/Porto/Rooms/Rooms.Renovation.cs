using UnityEngine;
using static UnityEngine.Mathf;

namespace Porto
{
    public static partial class Rooms
    {
        const int Soot = 0x11151D, Steel = 0x242B33, Patina = 0x764534, Tube = Glow | 0xFFFFFF;
        static readonly Mesh[,] finishes = new Mesh[4, 5];
        static readonly MeshFilter[] surfaces = new MeshFilter[6];
        static readonly Light[] apartmentLights = new Light[7];
        static readonly int[] lampColors = { 0x42F5FF, 0xFFAC50, 0xFFF5DF, 0xB489FF, 0x56FFAC };
        static Material coldTubes, warmTubes;
        static int renovationKey;

        // All meshes are baked while the pigment atlas is writable. A network update only
        // selects existing meshes and recolours the two circuits, never touching a collider.
        public static void Renovate(int walls, int floor, int ceiling, int fixture, int light)
        {
            if (!assets) return;
            if (IsLoft) { StudioFinish(walls,floor,ceiling,fixture,light); return; }
            if (!surfaces[0]) return;
            walls = Clamp(walls, 0, 4);
            floor = Clamp(floor, 0, 4);
            ceiling = Clamp(ceiling, 0, 4);
            fixture = Clamp(fixture, 0, 4);
            light = Clamp(light, 0, 4);
            int key = walls + 5 * (floor + 5 * (ceiling + 5 * (fixture + 5 * light)));
            if (renovationKey == key) return;
            renovationKey = key;
            surfaces[0].sharedMesh = finishes[0, walls];
            surfaces[1].sharedMesh = finishes[1, floor];
            surfaces[2].sharedMesh = finishes[2, ceiling];
            for (int i = 3; i < surfaces.Length; ++i) surfaces[i].sharedMesh = finishes[3, fixture];

            Color Tint(int rgb) => new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);
            Color a = Tint(lampColors[light]), b = light == 0 ? Tint(0xFF398D) : a;
            if (light == 0 && Style >= 2)
            {
                a = Tint(Style switch { 2 => 0x90E4E8, 3 => 0x67C8FF, 4 => 0x60DCFA, _ => 0x8CDEFF });
                b = Tint(Style switch { 2 => 0xFFA1BB, 3 => 0xFF8390, 4 => 0xFF729A, _ => 0xFF879C });
            }
            float emission = Style == 0 ? 2.35f : 1.95f - .105f * Style;
            coldTubes.SetColor("_EmissionColor", a.linear * emission);
            warmTubes.SetColor("_EmissionColor", b.linear * emission);
            for (int i = 0; i < apartmentLights.Length; ++i)
                apartmentLights[i].color = i == 2 || i == 4 || i == 6 ? b : a;
        }

        static void PrepareRenovation(Transform home)
        {
            renovationKey = -1;
            var root = Child(home, "Aménagement du 12");
            Material Circuit(string name)
            {
                var m = assets.Keep(new Material(assets.surface) { name = name });
                m.SetColor("_BaseColor", new Color(.32f, .32f, .32f));
                return m;
            }
            coldTubes = Circuit("12 · tubes du séjour");
            warmTubes = Circuit("12 · tubes de la chambre");
            for (int i = 0; i < 5; ++i)
            {
                finishes[0, i] = WallFinish(i);
                finishes[1, i] = FloorFinish(i);
                finishes[2, i] = CeilingFinish(i);
                finishes[3, i] = LampFinish(i);
            }

            void Install(int slot, string name, Vector3 position = default, Material mat = null)
            {
                Transform t = Child(root, name, position);
                Render(t, finishes[Min(slot, 3), 0]);
                surfaces[slot] = t.GetComponent<MeshFilter>();
                if (mat) t.GetComponent<MeshRenderer>().sharedMaterial = mat;
            }
            Install(0, "Enduit et cloisons");
            Install(1, "Revêtement de sol");
            Install(2, "Plafond");
            Install(3, "Suspension du bureau", V(-8.65f, 2.47f, -8.35f), coldTubes);
            Install(4, "Suspension de l'atelier", V(-4.20f, 2.60f, -10.66f), coldTubes);
            Install(5, "Suspension de l'alcôve", V(-8.82f, 2.60f, -11.91f), warmTubes);
            apartmentLights[0] = LightAt(root, V(-8.65f, 2.19f, -8.35f), Pearl, 4.7f, 4.3f);
            apartmentLights[1] = LightAt(root, V(-4.20f, 2.35f, -10.66f), Pearl, 6.7f, 5.7f);
            apartmentLights[2] = LightAt(root, V(-8.82f, 2.35f, -11.91f), Pearl, 4.3f, 3.65f);
            apartmentLights[3] = LightAt(root, V(-10.235f, 1.373f, -13.377f), Pearl, .85f, 1.72f);
            apartmentLights[4] = LightAt(root, V(-3.85f, 2.09f, -13.29f), Pearl, 6.4f, 2.95f);
            apartmentLights[5] = LightAt(root, V(-1.72f, 2.76f, -10), Pearl, 3.1f, 2.35f);
            apartmentLights[6] = LightAt(root, V(-7.29f, 2.49f, -9.98f), Pearl, 2.5f, 1.8f);
            NeonHarbour(root);
        }

        static Mesh WallFinish(int option)
        {
            var s = new Shape();
            var rng = new System.Random(9021);
            int[] brick = { 0x813F36, 0x964C39, 0x68312B, 0x8C4539 };
            int[] timber = { Grain | 0x724333, Grain | 0x64392A, Grain | 0x81503C };
            void Wall(float x, float z, float yaw, float width, float height = 3.39f, float sill = 0)
            {
                s.At(x, sill, z, yaw);
                void Face(int tint, float x0, float y0, float x1, float y1, float depth) =>
                    s.Panel(tint, V(x0, y0, depth), V(x1, y0, depth), V(x1, y1, depth), V(x0, y1, depth));

                // Facing towards local +Z. The original structure forms a dark mortar joint.
                if (option == 0)
                {
                    int upper = Style switch { 2 => 0x3D4952, 3 => 0x283E61, 4 => 0x33405B, 5 => 0x233554, _ => 0x284044 };
                    int lower = Style switch { 2 => 0x243039, 3 => 0x17263E, _ => 0x15282D };
                    float edge = Style >= 4 ? 0 : Clamp(1.09f - sill, 0, height);
                    if (edge > 0) Face(lower, 0, 0, width, edge, .004f);
                    if (edge < height) Face(upper, 0, edge, width, height, .004f);
                    if (Style <= 1 && edge > .04f && edge < height)
                    {
                        Face(Patina, 0, edge - .04f, width, edge, .006f);
                        Face(0xBF8B5F, 0, edge - .016f, width, edge - .009f, .007f);
                    }
                    if (Style == 0 && height > 2) WornPlaster(s, rng, width);
                    return;
                }
                if (option == 4)
                {
                    Face(0xD1C5B0, 0, 0, width, height, .004f);
                    return;
                }
                float row = option == 1 ? .133f : option == 2 ? 1.13f : height;
                float span = option == 1 ? .35f : option == 2 ? 1.48f : .145f;
                if (Style >= 2)
                {
                    float scale = 1 + .42f * (Style - 1);
                    if (option != 3) row *= scale;
                    span *= scale;
                }
                for (int j = 0; j * row < height - .01f; j++)
                for (float u = option == 1 && j % 2 == 1 ? -span * .5f : 0; u < width - .01f; u += span)
                {
                    int tint = option == 1 ? brick[rng.Next(brick.Length)] :
                        option == 3 ? timber[rng.Next(timber.Length)] : rng.Next(2) == 1 ? 0x7C7D79 : 0x82817C;
                    float left = Max(0, u), right = Min(width, u + span);
                    Face(tint, left + .003f, j * row + .003f, right - .003f, Min(height, (j + 1) * row) - .003f, .005f);
                    if (Style > 0 || option != 2 || right - left < .26f || height - j * row < .27f) continue;
                    for (int k = 0; k < 4; k++)
                    {
                        float px = (k % 2 == 0 ? left + .095f : right - .095f);
                        float py = k < 2 ? j * row + .095f : Min(height, (j + 1) * row) - .095f;
                        s.Rod(Steel, V(px, py, .005f), V(px, py, .007f), .015f, sides: 8);
                    }
                }
            }

            Wall(-10.8f, -13.8f, 0, 9.6f);
            Wall(-1.2f, -13.8f, -90, 7.6f);
            Wall(-10.8f, -6.2f, 90, 7.6f);
            for (int k = -1; k <= 1; k += 2)
            {
                float center = -6 + k * 2.94f;
                Wall(center + .96f, -6.2f, 180, 1.92f, .838f);
                Wall(center + .96f, -6.2f, 180, 1.92f, .652f, 2.738f);
                Wall(-6 + k * 1.39f + .59f, -6.2f, 180, 1.18f);
                Wall(-6 + k * 4.35f + .45f, -6.2f, 180, .9f);
            }
            Wall(-5.2f, -6.2f, 180, 1.6f, .81f, 2.58f);
            Wall(-10.8f, -10.365f, 0, 2.68f);
            Wall(-8.12f, -10.545f, 180, 2.68f);
            Wall(-6.3f, -13.8f, -90, 3.346f);
            Wall(-6.48f, -10.545f, 90, 3.255f);
            return s.Bake("12 · murs " + option);
        }

        // Irregular chips with exposed aggregate, damp runs and branching hairlines.
        static void WornPlaster(Shape s, System.Random rng, float width)
        {
            float Rand() => (float)rng.NextDouble();
            for (int i = 0; i < width * 6; i++)
            {
                float x = .31f + Rand() * (width - .62f);
                float y = i % 3 == 0 ? 3.11f : i % 3 == 1 ? .27f : .56f + Rand() * 2.45f;
                float w = .04f + Rand() * .23f, h = .035f + Rand() * .16f;
                int color = i % 3 == 0 ? 0x1C3034 : i % 5 == 0 ? 0x726A5D : 0x383F40;
                float depth = .008f + i * .00005f;
                Vector3 peak = V(x - w, y + .003f, depth), foot = V(x - w, y - .003f, depth);
                for (int j = 1; j <= 10; ++j)
                {
                    float u = x + (j * .2f - 1) * w;
                    float a = Max(.003f, Sin(PI * j * .1f) * h);
                    Vector3 top = V(u, y + a * (.3f + Rand()), depth);
                    Vector3 bottom = V(u, y - a * (.4f + Rand()), depth);
                    s.Panel(color, foot, bottom, top, peak);
                    peak = top;
                    foot = bottom;
                    if (i % 3 != 0 || Rand() > .6f) continue;
                    float fall = .21f + Rand() * .87f;
                    s.Panel(color, V(u, y - fall, depth), V(u + .006f, y - fall, depth),
                        V(u + .018f, y, depth), V(u, y, depth));
                }
            }
            for (int i = 0; i < width * .75f; ++i)
            {
                var point = V(.3f + Rand() * (width - .6f), 1.36f + Rand() * 1.75f, .013f);
                for (int j = 0; j < 10; ++j)
                {
                    var next = point + V((Rand() - .5f) * .153f, -.036f - Rand() * .09f, 0);
                    next.x = Clamp(next.x, .02f, width - .02f);
                    var thickness = Vector3.right * (.012f - .001f * j);
                    s.Panel(Soot, next, next + thickness, point + thickness, point);
                    if (j == 3 && next.x > .18f)
                        s.Panel(Soot, next + V(-.16f, -.08f, 0), next, next + V(0, .012f, 0), next + V(-.16f, -.078f, 0));
                    point = next;
                }
            }
        }

        static Mesh FloorFinish(int option)
        {
            var s = new Shape();
            var rng = new System.Random(1819);
            int[][] colors =
            {
                new[] { 0x30333A, 0x292F37, 0x34383D, 0x282C31 },
                new[] { Grain | 0x493127, Grain | 0x563932, Grain | 0x392825 },
                new[] { Steel, Bone },
                new[] { 0xAE563E, 0xB26040, 0xAD5E47, 0x9B4A37 },
                new[] { Grain | 0xCE905E, Grain | 0xC78556, Grain | 0xB97950, Grain | 0xDFAB76 }
            };
            int[] palette = colors[option];
            bool wood = option == 1 || option == 4;
            int rows = wood ? 38 : option == 0 ? 10 : option == 2 ? 13 : 26;
            float step = wood ? 2.22f : option == 0 ? .8f : option == 2 ? .6f : .3f;
            if (Style >= 2 && option == 0)
            {
                rows = Style switch { 2 => 7, 3 => 4, _ => 1 };
                step = 9.6f / (Style == 2 ? 8 : Style == 3 ? 5 : 1);
                int slate = Style switch { 2 => 0x383E44, 3 => 0x2E3B54, 4 => 0x28324A, _ => 0x1A243B };
                palette = new[] { slate };
            }
            else if (Style >= 3)
            {
                rows = Max(5, rows * 2 / (Style + 1));
                step = wood ? 3.2f : 9.6f / Round(rows * 9.6f / 7.8f);
            }
            float d = 7.8f / rows;
            float RandomUnit() => (float)rng.NextDouble();
            for (int j = 0; j < rows; ++j)
            {
                float u = -10.8f;
                for (int i = 0; u < -1.201f; ++i)
                {
                    float end = Min(u + (wood && i == 0 ? .6f + j % 4 * .5f : step), -1.2f);
                    int color = palette[option == 2 ? (i + j) % 2 : rng.Next(palette.Length)];
                    float a = u + .003f, b = end - .003f, z = -6 - j * d - .003f, far = z - d + .006f;
                    s.Panel(color, V(a, 0, z), V(b, 0, z), V(b, 0, far), V(a, 0, far));
                    if (Style == 0 && option == 0)
                    {
                        // Frayed grout, scuffs in the direction of travel and chipped corners.
                        for (int k = 0; k < 11; ++k)
                        {
                            float x = a + .11f + RandomUnit() * .55f, y = z - .11f - RandomUnit() * .48f;
                            float len = .02f + RandomUnit() * .1f, w = .002f + RandomUnit() * .007f;
                            float pad = .0008f + .00005f * k;
                            s.Panel(k % 4 == 0 ? 0x545354 : Steel, V(x, pad, y), V(x + w, pad, y),
                                V(x + len * .45f + w, pad, y - len), V(x + len * .45f, pad, y - len));
                        }
                        if (rng.Next(3) == 0)
                        {
                            float m = .03f + RandomUnit() * .12f;
                            s.Panel(Soot, V(a, .001f, z), V(a + m, .001f, z),
                                V(a + .45f * m, .001f, z - .36f * m), V(a, .001f, z - .9f * m));
                        }
                    }
                    u = end;
                }
            }
            return s.Bake("12 · sol " + option);
        }

        static Mesh CeilingFinish(int option)
        {
            var s = new Shape();
            int columns = option switch { 0 => 16, 1 => 6, 2 => 56, 3 => 8, _ => 1 };
            int rows = option switch { 0 => 3, 1 => 5, 3 => 6, _ => 1 };
            if (Style > 0)
            {
                columns = Max(1, columns / (Style + 1));
                rows = Max(1, rows / (Style + 1));
                if (option == 0 && Style >= 4) columns = 1;
            }
            float w = 9.6f / columns, d = 7.6f / rows;
            for (int i = 0; i < columns; ++i)
            for (int j = 0; j < rows; ++j)
            {
                float x = -10.8f + (i + .5f) * w, z = -13.8f + (j + .5f) * d;
                int tint = option switch
                {
                    0 => i % 3 == 0 ? Steel : 0x1B2028,
                    1 => 0x747675,
                    2 => Grain | (i % 4 == 0 ? 0x734F35 : 0x966646),
                    3 => 0x455969,
                    _ => 0xE8E2D6
                };
                s.Box(tint, x, 3.4f, z, w - .008f, .023f, d - .008f);
                if (option == 0 && Style == 0)
                {
                    for (int k = -1; k <= 1; k++)
                        s.Box(0x30333A, x + k * .186f, 3.372f, z, .035f, .04f, d - .008f, .008f);
                    s.Box(Patina, x, 3.344f, z + d * .48f, w - .002f, .023f, .055f);
                }
                if (option == 3)
                {
                    s.Box(0x28323B, x, 3.332f, z - d * .5f, w, .124f, .074f);
                    s.Box(0x28323B, x - w * .5f, 3.332f, z, .075f, .125f, d);
                    s.Box(Brass, x, 3.381f, z, w - .224f, .019f, d - .224f);
                    s.Box(0x455969, x, 3.376f, z, w - .246f, .02f, d - .246f);
                }
            }
            return s.Bake("12 · plafond " + option);
        }

        static Mesh LampFinish(int option)
        {
            // Local zero is the bottom of the shade. The cable disappears inside the slab.
            var s = new Shape();
            if (option == 0 || option == 3)
            {
                for (int i = -1; i <= 1; i += 2)
                {
                    s.Disc(Steel, i * .39f, .59f, 0, .011f, .78f);
                    s.Box(Steel, i * .585f, .093f, 0, .066f, .186f, .342f, .012f);
                }
                s.Box(Steel, 0, .177f, 0, 1.246f, .078f, .366f, .018f);
                if (option == 0)
                {
                    for (int j = -1; j <= 1; j += 2)
                    {
                        s.Rod(Tube, V(-.55f, .061f, .078f * j), V(.55f, .061f, .078f * j), .035f);
                        s.Rod(Patina, V(-.577f, .061f, .078f * j), V(-.521f, .061f, .078f * j), .04f);
                        s.Rod(Patina, V(.521f, .061f, .078f * j), V(.577f, .061f, .078f * j), .04f);
                    }
                }
                else
                {
                    s.Box(Tube, 0, .075f, 0, 1.112f, .127f, .314f, .014f);
                    for (int j = -5; j <= 5; ++j)
                        s.Box(Steel, j * .098f, .072f, 0, .022f, .16f, .35f);
                    for (int j = -1; j <= 1; ++j)
                        s.Box(Steel, 0, .001f, j * .151f, 1.143f, .025f, .017f);
                }
            }
            else if (option == 1)
            {
                Vector3 RingPoint(int i) => V(.46f * Cos(i * PI / 24), .049f, .46f * Sin(i * PI / 24));
                for (int i = 0; i < 48; i++)
                {
                    s.Rod(Tube, RingPoint(i), RingPoint(i + 1), .035f, sides: 8);
                    s.Rod(Steel, RingPoint(i) + Vector3.up * .057f, RingPoint(i + 1) + Vector3.up * .057f, .036f, sides: 8);
                    if (i % 16 == 0) s.Rod(Steel, RingPoint(i), V(0, .52f, 0), .01f);
                }
                s.Disc(Steel, 0, .74f, 0, .012f, .49f);
            }
            else
            {
                s.Disc(Steel, 0, .65f, 0, .017f, .67f);
                s.Disc(Patina, 0, .362f, 0, .086f, .178f);
                if (option == 2)
                {
                    s.Disc(Ink, 0, .213f, 0, .436f, .278f, .126f, 40);
                    s.Disc(Brass, 0, .076f, 0, .44f, .039f, sides: 40);
                    s.Disc(Tube, 0, .047f, 0, .412f, .022f, sides: 40);
                }
                else
                {
                    s.Oval(Tube, 0, .203f, 0, .24f, .208f, .24f, steps: 32);
                    s.Disc(Brass, 0, .404f, 0, .119f, .046f);
                    s.Disc(Steel, 0, .201f, 0, .244f, .019f, sides: 32);
                }
            }
            return s.Bake("12 · suspension " + option);
        }

        // A bent tube sunset over the harbour, with the arch leading back to the bedroom.
        static void NeonHarbour(Transform root)
        {
            var metal = new Shape();
            var cool = new Shape();
            var warm = new Shape();
            foreach (var s in new[] { metal, cool, warm }) s.At(-3.85f, 2.04f, -13.765f);

            if (Style <= 1)
            {
                for (int j = -1; j <= 1; ++j)
                {
                    metal.Box(Soot, 0, .37f * j, 0, 2.46f, .038f, .052f);
                    for (int k = -1; k <= 1; k += 2)
                        metal.Rod(Patina, V(1.17f * k, .37f * j, 0), V(1.17f * k, .37f * j, .045f), .025f);
                }
                for (int j = -1; j <= 1; j += 2)
                    metal.Box(Steel, .44f * j, .093f, .022f, .03f, 1.01f, .02f);
            }

            Vector3 Sun(int j) => V(.62f * Cos(j * PI / 36), .62f * Sin(j * PI / 36) + .046f, .066f);
            for (int j = 0; j < 36; ++j) warm.Rod(Tube, Sun(j), Sun(j + 1), .023f);
            for (int j = 1; j < 5 - Style; ++j)
            {
                float y = .113f * j, x = Sqrt(.56f * .56f - y * y);
                warm.Rod(Tube, V(-x, y + .036f, .066f), V(x, y + .036f, .066f), .014f);
            }
            for (int j = 0; j < Clamp(6 - Style, 1, 4); ++j)
            {
                float half = 1.16f - j * .196f, y = -.047f - .128f * j;
                cool.Rod(Tube, V(-half, y, .068f), V(half, y, .068f), .021f);
            }
            for (int j = -1; Style <= 1 && j <= 1; j += 2)
            {
                float x = j * .89f, y = j == -1 ? .337f : .47f;
                warm.Rod(Tube, V(x - .124f, y + .073f, .065f), V(x, y, .065f), .014f);
                warm.Rod(Tube, V(x, y, .065f), V(x + .143f, y + .105f, .065f), .014f);
            }

            cool.At(Bed.x, 0, Bed.z);
            cool.Disc(Tube, -1.383f, 1.525f, -.943f, .144f, .014f, sides: 32);
            cool.Oval(Tube, -1.383f, 1.518f, -.943f, .05f, .043f, .05f);
            metal.At();
            cool.At();
            warm.At();
            Vector3 Arch(int j) => V(-7.29f + .866f * Cos(j * PI / 36), 2.08f + .866f * Sin(j * PI / 36), -10.321f);
            for (int j = 0; j < 36; ++j)
                warm.Rod(Tube, Arch(j), Arch(j + 1), .016f, sides: 8);
            for (int j = -1; j <= 1; j += 2)
            {
                float x = -7.29f + j * .866f;
                warm.Disc(Tube, x, 1.317f, -10.321f, .016f, 1.526f);
                for (int k = 0; Style <= 1 && k < 3; ++k)
                    metal.Box(Patina, x, .566f + k * .716f, -10.329f, .049f, .039f, .059f);
            }

            if (Style == 0) Conduits(metal);
            if (Style >= 2)
            {
                metal.Box(Steel, -1.266f, 2.783f, -10, .116f, .11f, 5.076f);
                cool.Rod(Tube, V(-1.348f, 2.78f, -12.48f), V(-1.348f, 2.78f, -7.52f), .026f);
            }
            else
            {
                metal.Box(Steel, -1.266f, 2.783f, -10, .116f, .144f, 5.076f, .015f);
                for (int j = 0; j < 3; ++j)
                {
                    float z = -12.48f + j * 1.677f;
                    cool.Rod(Tube, V(-1.348f, 2.78f, z), V(-1.348f, 2.78f, z + 1.592f), .026f);
                }
            }
            metal.Finish(Child(root, "Conduites et ferrures"));
            var water = Child(root, "Néon · baie");
            var sunset = Child(root, "Néon · soleil et arche");
            cool.Finish(water);
            warm.Finish(sunset);
            water.GetComponent<MeshRenderer>().sharedMaterial = coldTubes;
            sunset.GetComponent<MeshRenderer>().sharedMaterial = warmTubes;
        }

        static void Conduits(Shape metal)
        {
            // Exposed conduits, rusted straps and a slack wire back to the junction box.
            for (int j = 0; j < 2; ++j)
            {
                float y = 3.012f + j * .103f;
                metal.Rod(j == 0 ? Steel : Patina, V(-6.30f, y, -13.716f), V(-1.24f, y, -13.716f), .036f);
                metal.Rod(Steel, V(-1.279f, y, -13.732f), V(-1.279f, y, -6.20f), .036f);
                for (int i = 0; i < 6; ++i)
                {
                    float x = -1.47f - i * .906f;
                    metal.Rod(Patina, V(x, y, -13.716f), V(x + .061f, y, -13.716f), .048f);
                    metal.Box(Steel, -1.253f, y, -6.69f - 1.287f * i, .157f, .125f, .055f, .012f);
                }
            }
            metal.Box(Steel, -2.03f, 2.855f, -13.723f, .283f, .378f, .143f, .017f);
            metal.Box(Patina, -2.03f, 2.855f, -13.642f, .214f, .291f, .034f, .008f);
            Vector3 Wire(float t) => V(-2.03f - .66f * t, 2.75f - .71f * t - .306f * Sin(PI * t), -13.684f);
            for (int j = 0; j < 15; ++j) metal.Rod(Soot, Wire(j / 15f), Wire((j + 1) / 15f), .012f, sides: 8);

        }
    }
}
