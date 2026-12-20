using System.Collections.Generic;
using UnityEngine;

namespace Porto
{
    // All tailoring measurements and bind-pose coordinates are in millimetres.
    // Each coloured section samples a row in a small gradient atlas.
    internal sealed partial class CitizenModel
    {
        readonly List<Vector3> points = new(8192);
        readonly List<Vector2> texels = new(8192);
        readonly List<BoneWeight> weights = new(8192);
        readonly List<int> indices = new(49152);
        readonly List<Transform> bones = new();
        readonly List<Matrix4x4> bind = new();
        readonly Dictionary<int, int> rows = new();
        int bone, next, swatch, tips = -1, pelvis = -1;
        int fadeRow = -1;
        float start, end;
        const int AtlasSize = 64;

        internal Transform Joint(Transform parent, string name, float x, float y, float z)
        {
            var joint = new GameObject(name).transform;
            joint.SetParent(parent, false);
            Vector3 p = new Vector3(x, y, z) * .001f;
            int index = bones.IndexOf(parent);
            joint.localPosition = index < 0 ? p : bind[index].MultiplyPoint3x4(p);
            bones.Add(joint);
            bind.Add(Matrix4x4.Translate(-p));
            return joint;
        }

        internal SkinnedMeshRenderer Finish(Transform root, string name)
        {
            var mesh = new Mesh { name = name };
            if (points.Count > 65535) mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            mesh.SetVertices(points);
            mesh.SetTriangles(indices, 0);
            mesh.SetUVs(0, texels);
            mesh.bindposes = bind.ToArray();
            mesh.boneWeights = weights.ToArray();
            mesh.RecalculateNormals();
            var node = new GameObject(name);
            node.transform.SetParent(root, false);
            var render = node.AddComponent<SkinnedMeshRenderer>();
            render.sharedMesh = mesh;
            render.bones = bones.ToArray();
            render.rootBone = bones[0];
            render.localBounds = new Bounds(Vector3.zero, new Vector3(1.4f, 2.3f, 2.4f));
            render.quality = SkinQuality.Bone2;
            points.Clear();
            texels.Clear();
            indices.Clear();
            weights.Clear();
            return render;
        }

        internal Material Material(out Texture2D palette)
        {
            palette = new Texture2D(AtlasSize, AtlasSize, TextureFormat.RGBA32, false)
                { name = "Nuancier", wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color32[AtlasSize * AtlasSize];
            foreach (var entry in rows)
            {
                int rgb = entry.Key;
                Color c = new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);
                for (int j = 0; j < AtlasSize; ++j)
                {
                    Color shade = c * (j / 40f);
                    if (entry.Value == fadeRow)
                    {
                        var scalp = (Color)new Color32((byte)(skin >> 16), (byte)(skin >> 8), (byte)skin, 255);
                        shade = Color.Lerp(scalp, c, j / 40f);
                    }
                    shade.a = 1;
                    pixels[AtlasSize * entry.Value + j] = shade;
                }
            }
            palette.SetPixels32(pixels);
            palette.Apply(false, true);
            var cloth = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "Tenue" };
            cloth.SetTexture("_BaseMap", palette);
            cloth.SetFloat("_Smoothness", .24f);
            return cloth;
        }

        void Skin(Transform primary, Transform secondary = null, float fromY = 0, float toY = 0)
        {
            tips = pelvis = -1;
            bone = bones.IndexOf(primary);
            next = secondary ? bones.IndexOf(secondary) : bone;
            start = fromY;
            end = toY;
        }

        void Dye(int rgb)
        {
            if (!rows.TryGetValue(rgb, out swatch)) rows.Add(rgb, swatch = rows.Count);
        }

        void Vertex(Vector3 p, float shade)
        {
            bool tip = tips >= 0 && p.y < 767;
            int a = tip ? next : bone, b = tip ? tips : next;
            float w = a == b ? 0 : Mathf.SmoothStep(0, 1,
                tip ? Mathf.InverseLerp(767, 748, p.y) : Mathf.InverseLerp(start, end, p.y));
            if (pelvis >= 0 && p.y >= 760)
            {
                b = pelvis;
                w = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(770, 938, p.y));
                // Both halves of the inside seam follow the pelvis at their join.
                float center = 1 - Mathf.SmoothStep(0, 1, Mathf.Abs(p.x) / 83);
                w = Mathf.Lerp(w, 1, center * Mathf.InverseLerp(755, 806, p.y));
            }
            points.Add(p * .001f);
            weights.Add(new BoneWeight {
                boneIndex0 = w > .5f ? b : a, weight0 = Mathf.Max(w, 1 - w),
                boneIndex1 = w > .5f ? a : b, weight1 = Mathf.Min(w, 1 - w)
            });
            texels.Add(new Vector2((.5f + 40 * shade) / AtlasSize, (swatch + .5f) / AtlasSize));
        }

        void Face(int a, int b, int c)
        {
            indices.Add(a);
            indices.Add(b);
            indices.Add(c);
        }

        void Close(int n, int count, bool bottom = true, bool top = true)
        {
            int first = points.Count - n * count;
            int last = points.Count - n;
            for (int k = first; k < last; k += n)
                for (int i = 0; i < n; i++)
                {
                    int a = k + i, b = k + (i + 1) % n;
                    Face(a, b, a + n);
                    Face(b, b + n, a + n);
                }
            if (bottom) Cap(first, n, false);
            if (top) Cap(last, n, true);
        }

        // A fan around the centre gives an even bevel at the hem, instead of
        // biasing the first normal with the entire area of the cap.
        void Cap(int startIndex, int count, bool top)
        {
            int center = points.Count;
            var centroid = Vector3.zero;
            for (int i = 0; i < count; ++i) centroid += points[startIndex + i];
            points.Add(centroid / count);
            weights.Add(weights[startIndex]);
            texels.Add(texels[startIndex]);
            for (int i = 0; i < count; ++i)
            {
                int a = startIndex + i, b = startIndex + (i + 1) % count;
                if (top) Face(center, a, b);
                else Face(center, b, a);
            }
        }

        readonly struct Ring
        {
            internal readonly float y, w, d, z, x, light;
            internal Ring(float y, float width, float depth, float z = 0, float x = 0, float light = 1)
            {
                this.y = y;
                this.z = z;
                this.x = x;
                this.light = light;
                w = width;
                d = depth;
            }
        }

        static float Shape(float x, float power) => Mathf.Sign(x) * Mathf.Pow(Mathf.Abs(x), power);

        // Optional cloth creases change both the surface and its ambient shading.
        void Loft(int color, float x, float power, float fold, params Ring[] rings)
            => Sections(color, x, power, fold, 0, rings);

        void Sections(int color, float x, float power, float fold, int leg, params Ring[] rings)
        {
            Dye(color);
            int n = fold == 0 ? 20 : 28;
            foreach (var ring in rings)
                for (int i = 0; i < n; ++i)
                {
                    float theta = 2 * Mathf.PI * i / n;
                    float crease = fold * (.62f * Mathf.Sin(5 * theta + ring.y * .047f)
                        + .38f * Mathf.Cos(8 * theta - ring.y * .026f));
                    if (leg != 0 && ring.y == rings[rings.Length - 1].y) crease = 0;
                    float a = Shape(Mathf.Sin(theta), power);
                    float b = Shape(Mathf.Cos(theta), power);
                    Vertex(new Vector3(x + ring.x + a * (ring.w + crease), ring.y + crease,
                        ring.z + b * (ring.d + crease)), ring.light + crease * .01f);
                }
            int endRing = points.Count - n;
            Close(n, rings.Length, true, leg == 0);
            if (leg != 0) Waistband(endRing, n, leg);
        }

        void Oval(int color, Vector3 centre, float w, float h, float d, float roll = 0, float yaw = 0, int n = 10)
        {
            Dye(color);
            var q = Quaternion.Euler(0, yaw, roll);
            int stacks = n / 2 + 2;
            for (int j = 0; j < stacks; j++)
            {
                float lat = 3.02f * (j / (stacks - 1f) - .5f);
                for (int i = 0; i < n; ++i)
                {
                    float a = 2 * Mathf.PI * i / n;
                    Vertex(centre + q * new Vector3(w * Mathf.Sin(a) * Mathf.Cos(lat),
                        h * Mathf.Sin(lat), d * Mathf.Cos(a) * Mathf.Cos(lat)), .96f + .07f * Mathf.Sin(lat));
                }
            }
            Close(n, stacks);
        }

        // A narrow piping or a flat ribbon follows a 3D seam. Its width axis
        // is transported along the path so a strap can bend over the shoulder.
        void Ribbon(int color, float halfWidth, float depth, Vector3 axis, params Vector3[] path)
            => Sweep(color, halfWidth, depth, axis, path, null);

        void Sweep(int color, float halfWidth, float depth, Vector3 axis, Vector3[] path, float[] sizes)
        {
            Dye(color);
            const int n = 8;
            for (int j = 0; j < path.Length; ++j)
            {
                var tangent = (path[Mathf.Min(path.Length - 1, j + 1)] - path[Mathf.Max(0, j - 1)]).normalized;
                if (Mathf.Abs(Vector3.Dot(axis, tangent)) > .99f)
                    axis = Mathf.Abs(tangent.y) < .8f ? Vector3.up : Vector3.right;
                var front = Vector3.Cross(axis, tangent).normalized;
                axis = Vector3.Cross(tangent, front);
                for (int i = 0; i < n; ++i)
                {
                    float a = 2 * Mathf.PI * i / n;
                    float size = sizes == null ? 1 : sizes[j];
                    Vertex(path[j] + axis * (size * halfWidth * Mathf.Sin(a))
                        + front * (size * depth * Mathf.Cos(a)), .95f + .05f * Mathf.Cos(a));
                }
            }
            Close(n, path.Length);
        }

        static int Mix(int a, int b, float amount)
        {
            int Channel(int shift) => Mathf.RoundToInt(Mathf.Lerp((a >> shift) & 255, (b >> shift) & 255, amount));
            return (Channel(16) << 16) | (Channel(8) << 8) | Channel(0);
        }

        void Seam(int color, float r, params Vector3[] path) => Ribbon(color, r, r, Vector3.right, path);
    }
}
