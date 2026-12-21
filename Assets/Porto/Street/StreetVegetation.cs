using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        // Trees are built at seven metres. Meshes and the one opaque, two-sided
        // material belong to this district and go away with it on a style change.
        readonly Dictionary<(bool bush, int form, bool far), Mesh> nursery = new();
        readonly PlantMesh plant = new();
        Material plantMaterial;

        void Plant(Vector3 foot, float height, float spread, bool bush)
        {
            if (!plantMaterial)
            {
                plantMaterial = owner.Own(new Material(Surface(Clay)) { name = "Écorce et feuillage" });
                plantMaterial.SetTexture("_BaseMap", owner.Own(PlantAtlas()));
                plantMaterial.SetFloat("_Cull", (float)CullMode.Off);
                plantMaterial.SetFloat("_Smoothness", .095f);
            }

            // Key by site rather than construction order, including repeated local
            // origins in the avenue. Don't use the random stream of the street.
            var site = group.TransformPoint(foot);
            int key = unchecked(RoundToInt(site.x * 100) * 73856093 ^ RoundToInt(site.z * 100) * 19349663);
            var rng = new System.Random(key);
            int form = rng.Next(bush ? 4 : 10);
            var obj = new GameObject(bush ? "Massif de troènes" : "Platane");
            var t = obj.transform;
            t.SetParent(group, false);
            t.localPosition = foot;
            t.localRotation = Quaternion.Euler(0, (float)rng.NextDouble() * (bush ? 16 : 360), 0);
            float scale = bush ? height : height / 7;
            t.localScale = V(scale * spread, scale, scale * spread);

            Renderer Model(bool far)
            {
                var id = (bush, form, far);
                if (!nursery.TryGetValue(id, out var mesh))
                {
                    plant.Grow(bush, form, far);
                    mesh = owner.Own(plant.Mesh(obj.name + (far ? " · lointain" : " · détail")));
                    nursery.Add(id, mesh);
                }
                var model = new GameObject(mesh.name);
                model.transform.SetParent(t, false);
                model.AddComponent<MeshFilter>().sharedMesh = mesh;
                var renderer = model.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = plantMaterial;
                return renderer;
            }

            var lod = obj.AddComponent<LODGroup>();
            lod.SetLODs(new[] {
                new LOD(bush ? .16f : .32f, new[] { Model(false) }),
                new LOD(bush ? .02f : 0f, new[] { Model(true) })
            });
            lod.RecalculateBounds();
        }

        // A handful of rushes and dry leaves at the base. These join the parent
        // street mesh so the low ground cover needs no renderer or collider.
        void PlantFoot(float x, float y, float z, bool pot)
        {
            float phase = x * 2.15f + z;
            for (int i = 0; i < 11; ++i)
            {
                var d = Radial(phase + i * 2.4f);
                float r = .32f + .12f * (.5f + .5f * Sin(i * 3.9f + phase));
                var p = V(x + d.x * r, y - .003f, z + d.z * (pot ? .19f : r));
                Tuft(p, i + phase, .09f + .06f * Cos(phase + i * 1.75f));
                if (i % 2 != 0) continue;
                var a = p + Vector3.up * .009f;
                var side = Vector3.Cross(d, Vector3.up);
                Quad(a - d * .035f, a + side * .024f, a + d * .074f, a - side * .035f,
                    i % 4 == 0 ? 0x8e713e : 0x75633c);
            }
        }

        void Tuft(Vector3 p, float phase, float size)
        {
            for (int i = 0; i < 7; ++i)
            {
                var d = Radial(i * 2.4f + phase);
                var a = p + d * (.055f * size);
                var w = Vector3.Cross(d, Vector3.up) * (.055f * size);
                float h = size * (.79f + .25f * Sin(i * 1.46f + phase));
                var b = a + (d * (.24f + i * .13f) + Vector3.up) * h;
                int color = i % 3 == 0 ? 0x8b9050 : i % 3 == 1 ? 0x667839 : 0x536536;
                Tri(a - w, b, a + w, color);
                Tri(a + w, b, a - w, color);
            }
        }

        // Left half is bark. Each of the 4 × 8 cells on the right is a separate
        // leaf tint with a pale vein and a darker petiole. No alpha-test variant.
        static Texture2D PlantAtlas()
        {
            const int size = 512;
            var data = new Color32[size * size];
            var noise = new float[256 * size];
            var random = new System.Random(6271);
            for (int i = 0; i < noise.Length; i++) noise[i] = (float)random.NextDouble();

            float N(int x, int y, int stepX, int stepY)
            {
                int a = x / stepX, b = y / stepY;
                float u = (x % stepX) / (float)stepX, v = (y % stepY) / (float)stepY;
                return Lerp(Lerp(noise[b * 256 + a], noise[b * 256 + a + 1], u),
                    Lerp(noise[(b + 1) * 256 + a], noise[(b + 1) * 256 + a + 1], u), v);
            }

            Color Tint(int hue) => Color.Lerp(RGB(hue), ArtPass.Paint(hue), .72f);
            Color deep = Tint(0x493d31), old = Tint(0x655744), fresh = Tint(0x97896b), pale = Tint(0xada37e);
            int[] greens = { 0x6b8641, 0x859448, 0x5d803f, 0x557949 };
            var leaf = new Color[32];
            for (int i = 0; i < 32; ++i)
                leaf[i] = Tint(Tone(greens[i % 4], .56f + .103f * (i / 4)));

            for (int y = 0; y < size; ++y)
            for (int x = 0; x < 256; ++x)
            {
                float grain = noise[y * 256 + x] - .5f;
                float flake = .51f * N(x, y, 32, 16) + .28f * N(x, y, 16, 8)
                            + .15f * N(x, y, 4, 4) + .06f * N(x, y, 2, 2);
                float streak = N(x, y, 2, 32) * .53f + N(x, y, 8, 64) * .47f;
                Color bark = flake < .42f ? deep : flake < .56f ? old : flake < .67f ? fresh : pale;
                bark *= .82f + .31f * streak + grain * .15f;
                if (Abs(flake - .56f) < .012f || streak < .16f) bark *= .76f;
                bark.a = 1;
                data[y * size + x] = bark;

                float u = Abs((x % 64 - 31.5f) / 32), v = (y % 64) / 64f;
                Color blade = leaf[x / 64 + y / 64 * 4];
                float midrib = u < .038f * (1 - v * .66f) ? .14f : 0;
                float vein = Repeat(5 * v - 1.56f * u, 1) < .095f ? .045f : 0;
                blade *= .74f + v * .40f + midrib + vein + grain * .053f;
                blade.a = 1;
                data[y * size + x + 256] = blade;
            }

            var texture = new Texture2D(size, size, TextureFormat.RGBA32, true) {
                name = "Platanes · écailles et nervures", filterMode = FilterMode.Trilinear,
                wrapMode = TextureWrapMode.Clamp, anisoLevel = 2
            };
            texture.SetPixels32(data);
            texture.Apply(true, true);
            return texture;
        }

        sealed class PlantMesh
        {
            readonly List<Vector3> points = new(), normal = new();
            readonly List<Vector2> uv = new();
            readonly List<int> faces = new();
            System.Random shape, detail;
            bool far;
            int hue, grain;
            static readonly Vector3 up = Vector3.up;

            float Range(float lo, float hi) => Lerp(lo, hi, (float)shape.NextDouble());
            float Fine(float lo, float hi) => Lerp(lo, hi, (float)detail.NextDouble());

            public Mesh Mesh(string name)
            {
                var mesh = new Mesh { name = name };
                mesh.SetVertices(points);
                mesh.SetNormals(normal);
                mesh.SetUVs(0, uv);
                mesh.SetTriangles(faces, 0);
                mesh.UploadMeshData(true);
                return mesh;
            }

            void Vertex(Vector3 p, Vector3 n, float u, float v)
            {
                points.Add(p);
                normal.Add(n);
                uv.Add(new Vector2(u, v));
            }

            void Face(int a, int b, int c)
            {
                faces.Add(a); faces.Add(b); faces.Add(c);
            }

            // Parallel transport through the bends keeps the bark grain continuous.
            // Lobes turn slowly around the trunk, deepening into buttresses at grade.
            void Limb(int sides, params (Vector3 p, float r)[] path)
            {
                Vector3 tangent = (path[1].p - path[0].p).normalized;
                Vector3 u = Vector3.Cross(tangent, Abs(tangent.z) > .9f ? Vector3.right : Vector3.forward).normalized;
                float length = 0, start = Fine(.014f, .31f);
                float width = Min(.47f, 2.35f * path[0].r);
                for (int j = 0; j < path.Length; ++j)
                {
                    var a = path[Max(0, j - 1)];
                    var b = path[Min(j + 1, path.Length - 1)];
                    var (centre, r) = path[j];
                    length += (centre - a.p).magnitude;
                    tangent = (b.p - a.p).normalized;
                    var v = Vector3.Cross(u, tangent).normalized;
                    u = Vector3.Cross(tangent, v);
                    var slope = tangent * ((a.r - b.r) / Max(.01f, (b.p - a.p).magnitude));
                    for (int i = 0; i <= sides; ++i)
                    {
                        float f = i / (float)sides, angle = 2 * PI * f;
                        var ray = u * Cos(angle) + v * Sin(angle);
                        float ridge = Cos(5 * angle + length * .67f);
                        float amplitude = .034f + .15f * Clamp01(1 - centre.y * 1.6f);
                        float radius = r * (1 + amplitude * ridge + .041f * Sin(3 * angle - length * 2.3f));
                        int k = points.Count;
                        var n = (ray + slope + (v * Cos(angle) - u * Sin(angle)) *
                            (amplitude * 2.3f * Sin(5 * angle + length * .67f))).normalized;
                        float h = Min(.984f, .018f + grain * .014f + length * .138f);
                        Vertex(centre + ray * radius, n, Min(start, .489f - width) + width * f,
                            grain % 2 == 0 ? h : 1 - h);
                        if (i == 0 || j == 0) continue;
                        Face(k - sides - 2, k - 1, k);
                        Face(k - sides - 2, k, k - sides - 1);
                    }
                }
            }

            // Every blade grows out of its own point along the twig. The two sides
            // dip away from a raised midrib. Bend normals towards the spray as a
            // whole to avoid speckled lighting on fine, two-sided geometry.
            void Blade(Vector3 p, Vector3 axis, Vector3 outwards, float size, float light, bool broad)
            {
                var side = Vector3.Cross(axis, Abs(axis.y) > .96f ? Vector3.forward : up).normalized;
                var across = Vector3.Cross(side, axis);
                float roll = Fine(-.96f, .96f);
                side = side * Cos(roll) + across * Sin(roll);
                var face = Vector3.Cross(side, axis);
                var n = (up * .67f + outwards * .58f + face * .43f).normalized;
                var tip = p + axis * size;
                var w = side * (size * Fine(.27f, .41f));
                var mid = p + axis * (size * Fine(.37f, .56f)) - face * (size * .119f);
                int row = Clamp(RoundToInt(light + Fine(-1.28f, 1.28f)), 0, 7);
                float u = .5625f + hue * .125f, v = row * .125f + .012f;
                int k = points.Count;
                Vertex(p, n, u, v);
                Vertex(mid + w, (n + side * .21f).normalized, u + .052f, v + .047f);
                Vertex(tip, (n + axis * .21f).normalized, u, v + .101f);
                Vertex(mid - w, (n - side * .21f).normalized, u - .052f, v + .047f);
                if (broad)
                {
                    Vertex(p + (mid - p) * .37f + w * .79f, n, u + .045f, v + .017f);
                    Face(k, k + 4, k + 2);
                    Face(k + 4, k + 1, k + 2);
                }
                else Face(k, k + 1, k + 2);
                if (far)
                {
                    Face(k, k + 2, k + 3);
                    return;
                }
                // A wider, asymmetric shoulder at the base of the blade.
                int shoulder = points.Count;
                Vertex(p + (mid - p) * .41f - w * .82f, n, u - .046f, v + .019f);
                Face(k, k + 2, shoulder);
                Face(shoulder, k + 2, k + 3);
            }

            void Shoot(Vector3 p, Vector3 tip, float size, float light)
            {
                var delta = tip - p;
                var axis = delta.normalized;
                var u = Vector3.Cross(axis, Abs(axis.y) > .95f ? Vector3.forward : up).normalized;
                var v = Vector3.Cross(u, axis);
                if (!far)
                {
                    int k = points.Count;
                    Vertex(p - u * (size * .019f), up, .11f, .32f);
                    Vertex(p + u * (size * .019f), up, .12f, .32f);
                    Vertex(tip, up, .11f, .39f);
                    Face(k, k + 1, k + 2);
                }
                int count = far ? 3 : 8;
                float angle = Fine(0, 2 * PI);
                for (int i = 0; i < count; ++i)
                {
                    angle += Fine(2.46f, 3.12f);
                    float t = (i + Fine(.12f, .77f)) / count;
                    var side = u * Cos(angle) + v * Sin(angle);
                    var dir = (side + axis * (.28f + .8f * t) - up * Fine(.06f, .59f)).normalized;
                    var outward = (side * .55f + axis).normalized;
                    Blade(p + delta * t, dir, outward, size * Fine(.79f, 1.20f) * (far ? 1.64f : 1),
                          light + (t - .55f) * 1.35f, !far && i % 3 == 0);
                }
            }

            void Spray(Vector3 root, Vector3 dir, float light, float size)
            {
                float angle = Range(0, 2 * PI);
                for (int i = 0; i < 5; ++i)
                {
                    angle += 2.4f;
                    var growth = (Radial(angle) + dir * .79f + up * Range(-.87f, 1.23f)).normalized;
                    var end = root + growth * (size * Range(1.65f, 2.58f));
                    Shoot(root, end, size, light + growth.y * 1.08f);
                }
            }

            void Bough(Vector3 a, Vector3 b, Vector3 c, float phase, float light)
            {
                for (int j = 0; j < 5; ++j)
                {
                    float t = j * .25f;
                    var p = Vector3.Lerp(a, b, .66f + t * .34f);
                    if (j > 1) p = Vector3.Lerp(b, c, (j - 1) / 3f);
                    float angle = phase + j * 2.4f + Range(-.3f, .3f);
                    var d = Radial(angle);
                    var fork = p + d * Range(.31f, .57f) + up * Range(.02f, .43f);
                    var elbow = Vector3.Lerp(p, fork, .54f) + Radial(angle + 1.42f) * .068f;
                    if (far) Limb(3, (p, .034f), (fork, .012f));
                    else Limb(5, (p, .035f), (elbow, .022f), (fork, .012f));
                    for (int k = 0; k < 3; ++k)
                    {
                        var side = Radial(angle + (k - 1) * 1.55f);
                        var dir = (side + up * Range(-.53f, 1.38f)).normalized;
                        var origin = k == 0 ? elbow : fork;
                        var end = origin + dir * Range(.26f, .49f);
                        if (!far) Limb(3, (origin, .012f), (end, .004f));
                        Spray(end, dir, light + t * .64f + dir.y * .6f, .211f);
                    }
                }
            }

            void PruningScar(Vector3 centre, Vector3 ray, float size)
            {
                var end = centre + ray * .228f + up * .076f;
                var axis = (ray + up * .31f).normalized;
                var u = Vector3.Cross(axis, up).normalized;
                var v = Vector3.Cross(u, axis);
                Limb(12, (centre + ray * .098f, size * 1.19f),
                    (end - axis * .038f, size), (end, size * .76f));
                int centreIndex = points.Count;
                Vertex(end, axis, .16f, .39f);
                for (int i = 0; i < 12; ++i)
                {
                    float angle = i * PI / 6;
                    var d = u * Cos(angle) + v * Sin(angle);
                    Vertex(end + d * (size * .817f), axis, .16f + .016f * Cos(angle), .39f + .014f * Sin(angle));
                    Face(centreIndex, centreIndex + 1 + (i + 1) % 12, centreIndex + 1 + i);
                }
            }

            void Tree(int form)
            {
                int low = 4 + form % 2;
                float phase = Range(0, 2 * PI);
                bool upright = form == 3 || form == 7;
                float crown = upright ? .32f : form % 3 == 0 ? -.16f : .05f;
                var lean = Radial(phase) * Range(.15f, form == 5 ? .65f : .40f);
                var bend = Radial(phase + 1.45f);
                Vector3 Stem(float y) => up * y + lean * (y * y * .028f) + bend * (.047f * Sin(y * 2.86f));
                Limb(far ? 8 : 18, (Stem(-.067f), .316f), (Stem(.15f), .249f),
                    (Stem(.52f), .205f), (Stem(1.12f), .193f), (Stem(1.72f), .177f),
                    (Stem(2.24f), .185f), (Stem(2.66f), .192f), (Stem(3.17f), .15f),
                    (Stem(3.79f), .122f), (Stem(4.37f), .091f),
                    (Stem(5.12f), .052f), (Stem(5.76f + crown), .022f));

                if (!far)
                {
                    PruningScar(Stem(1.94f), Radial(phase + 1.52f), .069f);
                    if (form % 3 != 0)
                        PruningScar(Stem(1.46f), Radial(phase - 1.38f), .044f);
                }

                if (!far) for (int i = 0; i < 6; ++i)
                {
                    var ray = Radial(phase + i * 1.047f);
                    Limb(7, (Stem(.39f) + ray * .104f, .098f),
                        (ray * .216f + up * .114f, .083f), (ray * .315f + up * .042f, .061f),
                        (ray * Fine(.369f, .45f) - up * .028f, .018f));
                }

                // Scaffold limbs on a loose spiral. Low branches stretch outwards,
                // upper ones compete with the leader for height.
                float spread = Range(.86f, 1.11f) * (upright ? .76f : 1);
                for (int i = 0; i < low + 3; ++i)
                {
                    bool lower = i < low;
                    float level = lower ? 2.33f + .236f * i : 3.59f + .37f * (i - low);
                    float angle = phase + i * 2.4f + Range(-.31f, .31f);
                    var ray = Radial(angle);
                    var side = Vector3.Cross(ray, up);
                    var basePoint = Stem(level);
                    float radius = spread * (lower ? Range(1.15f, 1.51f) : Range(.73f, 1.17f));
                    float height = lower ? Range(3.77f, 4.49f) + .115f * i : Range(5.06f, 5.69f);
                    var c = Stem(height + crown) + ray * radius;
                    var a = Vector3.Lerp(basePoint, c, .26f) + side * Range(-.17f, .17f);
                    var b = Vector3.Lerp(a, c, .51f) + ray * .16f + side * Range(-.19f, .19f);
                    var neck = Vector3.Lerp(basePoint, a, .58f) + up * .036f;
                    float r = lower ? .113f : .082f;
                    Limb(far ? 5 : 9, (basePoint, r * 1.17f), (neck, r),
                        (a, r * .79f), (b, .051f), (c, .022f));
                    Bough(a, b, c, angle + .45f, lower ? Range(1.5f, 3.24f) : Range(3.23f, 4.71f));
                }
                Bough(Stem(4.37f), Stem(5.12f), Stem(5.76f + crown), phase, 4.89f);
            }

            void Bush()
            {
                for (int i = 0; i < 13; ++i)
                {
                    var d = Radial(i * 2.4f);
                    var start = V(d.x * .29f, -.023f, d.z * .14f);
                    float spread = i < 4 ? .35f : i < 8 ? .79f : 1;
                    var tip = V(d.x * .604f * spread, Range(.67f, .85f) - .39f * spread * spread,
                                d.z * .365f * spread);
                    var elbow = Vector3.Lerp(start, tip, .53f) + d * .076f;
                    Limb(far ? 3 : 5, (start, .025f), (elbow, .015f), (tip, .008f));
                    for (int j = 0; j < 4; ++j)
                    {
                        var p = Vector3.Lerp(elbow, tip, j / 3f);
                        var ray = Radial(i + j * 2.4f);
                        var end = p + ray * Range(.088f, .148f) + up * Range(-.057f, .104f);
                        if (!far) Limb(3, (p, .008f), (end, .003f));
                        Spray(end, ray, 1.18f + end.y * 4.38f, .088f);
                    }
                }
            }

            public void Grow(bool bush, int form, bool distant)
            {
                points.Clear(); normal.Clear(); uv.Clear(); faces.Clear();
                far = distant;
                // Leaf simplification must never move a fork between LODs.
                shape = new System.Random(3149 + form * 101);
                detail = new System.Random(317 + form * 11);
                grain = form;
                hue = bush ? 2 + form % 2 : form % 4;
                if (bush) Bush();
                else Tree(form);
            }
        }
    }
}
