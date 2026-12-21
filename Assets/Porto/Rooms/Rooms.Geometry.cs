using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace Porto
{
    public static partial class Rooms
    {
        internal const int Grain = 1 << 24, Glow = 1 << 25, Rock = 1 << 26, Limewash = 1 << 27, Canvas = 1 << 28;
        const int Oak = Grain | 0xC98952, Ash = Grain | 0xE1B579, Walnut = Grain | 0x814530,
            Rosewood = Grain | 0xA8643D, Ink = 0x23313B, Brass = 0xDBA353, Milk = 0xFFF2D8,
            Aqua = 0x16877C, Pine = 0x10534E, Jade = 0x26746A, Clay = 0xD66543, Sand = 0xEDC48E,
            Bone = 0xEAD7B5, Gold = 0xFFB737, Blue = 0x285592, Deep = 0x1A385B, Pearl = 0xFEFCF5;

        static Vector3 V(float x, float y, float z) => new(x, y, z);
        static int Style => ArtPass.Level;

        // Keep labels, renovation samples and emissive colours independent of the furniture.
        internal static int RoomTone(int key)
        {
            if (Style < 2) return key;
            return key switch
            {
                Walnut => Style == 2 ? 0x483B36 : 0x232B40,
                Rosewood => Style switch { 2 => 0x76574A, 3 => 0x9B5849, 4 => 0x4C4960, _ => 0x303950 },
                Oak => Style switch { 2 => 0xA67E62, 3 => 0xD48F68, 4 => 0xB97861, _ => 0x536482 },
                Ash => Style >= 4 ? 0xA48772 : 0xCDAB87,
                Jade => Style switch { 2 => 0x47736F, 3 => 0x3C8395, 4 => 0x527596, _ => 0x47678B },
                Deep => Style == 2 ? 0x36434F : 0x233757,
                Ink => Style == 2 ? 0x38434C : 0x283451,
                Clay => Style == 2 ? 0xAA6148 : 0xCC6855,
                Milk => Style >= 4 ? 0xBAC9DC : 0xE8DCCB,
                _ => key
            };
        }
        static Quaternion R(float x, float y, float z) => Quaternion.Euler(x, y, z);
        static Transform Child(Transform parent, string title, Vector3 position = default, float yaw = 0)
        {
            var t = new GameObject(title).transform;
            t.SetParent(parent, false);
            t.localPosition = position;
            t.localRotation = R(0, yaw, 0);
            return t;
        }

        static void Solid(Transform parent, Vector3 center, Vector3 size)
        {
            var collider = parent.gameObject.AddComponent<BoxCollider>();
            collider.center = center;
            collider.size = size;
        }

        static void Render(Transform t, Mesh mesh)
        {
            t.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            t.gameObject.AddComponent<MeshRenderer>().sharedMaterial = assets.surface;
        }

        // Bake each group straight into a single mesh. No primitive GameObjects or per-part materials.
        sealed class Shape
        {
            readonly List<Vector3> points = new(), normals = new();
            readonly List<Vector2> tex = new();
            readonly List<int> triangles = new();
            Vector3 origin;
            Quaternion pose = Quaternion.identity;
            Vector2 tone;
            const float UV = .372f / RoomAssets.Side;

            public void At(float x = 0, float y = 0, float z = 0, float yaw = 0, float pitch = 0)
            {
                origin = V(x, y, z);
                pose = R(pitch, yaw, 0);
            }

            void Add(Vector3 point, Vector3 normal, float u = 0, float v = 0)
            {
                points.Add(origin + pose * point);
                normals.Add(pose * normal);
                tex.Add(tone + new Vector2(u * UV, v * UV));
            }

            void Tri(int i, int j, int k)
            {
                triangles.Add(i);
                triangles.Add(j);
                triangles.Add(k);
            }

            void Quad(int a, int b, int c, int d)
            {
                Tri(a, b, c);
                Tri(a, c, d);
            }

            public void Panel(int color, Vector3 a, Vector3 b, Vector3 c, Vector3 d)
            {
                tone = assets.Pigment(color);
                int k = points.Count;
                Vector3 normal = Vector3.Cross(b - a, d - a).normalized;
                Add(a, normal, -1, -1);
                Add(b, normal, 1, -1);
                Add(c, normal, 1, 1);
                Add(d, normal, -1, 1);
                Quad(k, k + 1, k + 2, k + 3);
            }

            // Surfaces cintrées. Les normales aux bords sont communes aux pans voisins.
            public void SmoothPanel(int color,Vector3 a,Vector3 b,Vector3 c,Vector3 d,
                Vector3 na,Vector3 nb,Vector3 nc,Vector3 nd)
            {
                tone=assets.Pigment(color);
                int k=points.Count;
                Add(a,na,-1,-1);
                Add(b,nb,1,-1);
                Add(c,nc,1,1);
                Add(d,nd,-1,1);
                Quad(k,k+1,k+2,k+3);
            }

            // Même projection sur tous les fragments de l’enduit écaillé.
            public void Plaster(int color,Vector3 a,Vector3 b,Vector3 c,Vector3 d,float l,float r,float lo,float hi)
            {
                tone=assets.Pigment(color);
                int k=points.Count;
                void Push(Vector3 p)=>Add(p,Vector3.forward,2*(p.x-l)/(r-l)-1,2*(p.y-lo)/(hi-lo)-1);
                Push(a);Push(b);Push(c);Push(d);
                Quad(k,k+1,k+2,k+3);
            }

            public void Box(int color, float x, float y, float z, float w, float h, float d,
                            float bevel = 0, float pitch = 0, float yaw = 0, float roll = 0)
            {
                tone = assets.Pigment(color);
                Quaternion rot = R(pitch, yaw, roll);
                var center = V(x, y, z);
                float radius = Min(bevel, Min(w, Min(h, d)) * .49f);
                bool wood = (color & Grain) != 0;
                int n = radius > 0 ? 6 : 2;

                void Face(Vector3 u, Vector3 v, Vector3 axis, float a, float b, float depth)
                {
                    int k = points.Count;
                    for (int j = 0; j < n; j++)
                    for (int i = 0; i < n; i++)
                    {
                        float s = i < n / 2 ? -1 : 1, t = j < n / 2 ? -1 : 1;
                        Vector3 p = u * ((a * .5f - radius) * s) + v * ((b * .5f - radius) * t)
                            + axis * (depth * .5f - radius);
                        Vector3 dir = axis;
                        if (radius > 0)
                        {
                            int du=Min(i,n-1-i),dv=Min(j,n-1-j);
                            if (du < 2) dir += u * (s * (du==0?1:.41421356f));
                            if (dv < 2) dir += v * (t * (dv==0?1:.41421356f));
                            dir.Normalize();
                            p += radius * dir;
                        }
                        float tu=Vector3.Dot(p,u)*2/a,tv=Vector3.Dot(p,v)*2/b;
                        // Veines dans la longueur des bastaings, y compris sous les rampants.
                        if(wood && b>a)(tu,tv)=(tv,tu);
                        if(wood && center.x+center.y<0)tu=-tu;
                        Add(center + rot * p, rot * dir, tu, tv);
                        if (i < n - 1 && j < n - 1) Quad(k, k + 1, k + n + 1, k + n);
                        k++;
                    }
                }
                Face(Vector3.right, Vector3.up, Vector3.forward, w, h, d);
                Face(Vector3.left, Vector3.up, Vector3.back, w, h, d);
                Face(Vector3.back, Vector3.up, Vector3.right, d, h, w);
                Face(Vector3.forward, Vector3.up, Vector3.left, d, h, w);
                Face(Vector3.right, Vector3.back, Vector3.up, w, d, h);
                Face(Vector3.right, Vector3.forward, Vector3.down, w, d, h);
            }

            public void Disc(int color, float x, float y, float z, float radius, float height,
                             float top = -1, int sides = 24)
            {
                Rod(color, V(x, y - height * .5f, z), V(x, y + height * .5f, z), radius, top, sides);
            }

            public void Rod(int color, Vector3 start, Vector3 end, float radius, float top = -1, int sides = 12)
            {
                tone = assets.Pigment(color);
                if (radius>.018f) sides=Max(sides,radius>.072f?24:16);
                if (top < 0) top = radius;
                Vector3 axis = (end - start).normalized;
                Quaternion rotation = Quaternion.FromToRotation(Vector3.up, axis);
                float slope = (radius - top) / (end - start).magnitude;
                int first = points.Count;
                Add(start, -axis);
                Add(end, axis);
                for (int i = 0; i <= sides; i++)
                {
                    float a = 2 * PI * i / sides, x = Cos(a), z = Sin(a);
                    Vector3 radial = rotation * V(x, 0, z);
                    Vector3 normal = (radial + slope * axis).normalized;
                    Vector3 lo = start + radial * radius, hi = end + radial * top;
                    int k = points.Count;
                    Add(lo, normal, x, -1);
                    Add(hi, normal, x, 1);
                    Add(lo, -axis, x, z);
                    Add(hi, axis, x, z);
                    if (i > 0)
                    {
                        Quad(k - 4, k - 3, k + 1, k);
                        Tri(first, k - 2, k + 2);
                        Tri(first + 1, k + 3, k - 1);
                    }
                }
            }

            public void Oval(int color, float x, float y, float z, float rx, float ry, float rz,
                float pitch = 0, float yaw = 0, float roll = 0, int steps = 16)
            {
                tone = assets.Pigment(color);
                Quaternion rot = R(pitch, yaw, roll);
                for (int j = 0; j <= steps / 2; j++)
                {
                    float angle = 2 * PI * j / steps - PI / 2;
                    for (int i = 0; i <= steps; i++)
                    {
                        float a = 2 * PI * i / steps;
                        Vector3 p = V(Cos(a) * Cos(angle), Sin(angle), Sin(a) * Cos(angle));
                        Vector3 normal = V(p.x / rx, p.y / ry, p.z / rz).normalized;
                        int k = points.Count;
                        Add(V(x, y, z) + rot * Vector3.Scale(p, V(rx, ry, rz)), rot * normal, p.x, p.y);
                        if (i > 0 && j > 0) Quad(k - steps - 2, k - 1, k, k - steps - 1);
                    }
                }
            }

            // Two elliptical sections of hanging cloth. Keep the folds continuous across stripes.
            public void Fabric(int color, Vector3 lower, float width, float depth,
                               Vector3 upper, float topWidth, float topDepth)
            {
                tone = assets.Pigment(color);
                const int steps = 32;
                for (int i = 0; i <= steps; i++)
                {
                    float angle = i * (2 * PI / steps), x = Cos(angle), z = Sin(angle);
                    float fold = Style >= 2 ? 1 : 1 + .075f * Sin(6 * angle);
                    Vector3 a = lower + V(x * width, 0, z * depth * fold);
                    Vector3 b = upper + V(x * topWidth, 0, z * topDepth * fold);
                    Vector3 tangent = V(-z * width, 0, depth * (Style >= 2 ? x : x * fold + z * .45f * Cos(6 * angle)));
                    Vector3 normal = Vector3.Cross(b - a, tangent).normalized;
                    int k = points.Count;
                    Add(a, normal, x, -1);
                    Add(b, normal, x, 1);
                    if (i != 0) Quad(k - 2, k - 1, k + 1, k);
                }
            }

            // Centre le modèle sur son empreinte de pose, avec la base au sol.
            public void FitFootprint(Vector3 size)
            {
                var bounds=new Bounds(points[0],Vector3.zero);
                foreach(var p in points)bounds.Encapsulate(p);
                var ratio=new Vector3(size.x/bounds.size.x,size.y/bounds.size.y,size.z/bounds.size.z);
                var normalScale=new Vector3(1/ratio.x,1/ratio.y,1/ratio.z);
                for(int i=0;i<points.Count;i++)
                {
                    points[i]=Vector3.Scale(points[i]-bounds.center,ratio)+Vector3.up*(size.y*.5f);
                    normals[i]=Vector3.Scale(normals[i],normalScale).normalized;
                }
            }

            public Mesh Bake(string title, System.Action<Mesh> inspect = null)
            {
                var result = assets.Keep(new Mesh { name = title });
                if (points.Count > 65535) result.indexFormat = IndexFormat.UInt32;
                result.SetVertices(points);
                result.SetNormals(normals);
                result.SetUVs(0, tex);
                result.SetTriangles(triangles, 0);
                inspect?.Invoke(result);
                result.UploadMeshData(true);
                return result;
            }

            public void Finish(Transform t) => Render(t, Bake(t.name));
        }
    }
}
