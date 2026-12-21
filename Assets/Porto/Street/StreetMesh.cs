using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace Porto
{
    internal sealed partial class StreetBuilder
    {
        enum FinishType { Clay, Metal, Lacquer, Luminous, Apartment, Display, CoachPaint, Asphalt, Limestone, Porcelain, Lime, Ochre, Brick, Graphite, Moss, GravelPath, Turf, StoreGlass, RidgeGlass, Contact }
        const int SurfaceCount = (int)FinishType.Contact+1;
        const FinishType Clay = FinishType.Clay, Metal = FinishType.Metal, Gloss = FinishType.Lacquer,
                         Glow = FinishType.Luminous, Apartment = FinishType.Apartment, Display = FinishType.Display;

        readonly StreetContent owner;
        readonly Material[] surfaces = new Material[SurfaceCount];
        readonly Material shopGlass = Resources.Load<Material>("Glass");
        readonly Texture2D palette;
        readonly Dictionary<(int,int), Vector2> swatches = new();
        readonly Color32[] colors = new Color32[256 * 256];
        readonly List<int>[] indices = new List<int>[SurfaceCount];
        readonly List<Vector3> vertices = new(), normals = new();
        readonly List<Vector2> uvs = new();
        readonly System.Random seed = new(83491);
        Transform group;

        internal StreetBuilder(StreetContent owner)
        {
            this.owner = owner;
            for (int k = 0; k < indices.Length; k++) indices[k] = new List<int>();
            palette = owner.Own(new Texture2D(256, 256, TextureFormat.RGBA32, false) {
                name = "Nuancier", filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp
            });
        }

        float R(float a, float b) => Lerp(a, b, (float)seed.NextDouble());
        static Vector3 V(float x, float y, float z) => new(x,y,z);
        static Vector3 Radial(float angle) => V(Cos(angle),0,Sin(angle));
        static int Tone(int rgb, float value) =>
            (Clamp(RoundToInt((rgb >> 16)*value),0,255)<<16) |
            (Clamp(RoundToInt((rgb >> 8 & 255)*value),0,255)<<8) |
            Clamp(RoundToInt((rgb & 255)*value),0,255);

        static Color32 RGB(int rgb) => new((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);

        // Each pair of texels stores a vertical colour ramp. Hundreds of paint
        // colours share the same URP materials, without a project-specific shader.
        Vector2 Swatch(int bottom, int top)
        {
            if (top == -1) top = bottom;
            if (swatches.TryGetValue((bottom,top), out var uv)) return uv;
            int i = swatches.Count, x = i & 255, y = (i >> 8)*2;
            if (y >= 256) throw new System.InvalidOperationException("Nuancier de la rue plein.");
            colors[256*y+x] = ArtPass.Paint(bottom);
            colors[256*y+x+256] = ArtPass.Paint(top);
            uv = new Vector2(x+.5f, y+.5f) / 256f;
            swatches.Add((bottom,top), uv);
            return uv;
        }

        Material Surface(FinishType type)
        {
            if (surfaces[(int)type]) return surfaces[(int)type];
            if (type == FinishType.Contact) return surfaces[(int)type] = ContactMaterial();
            if (type == FinishType.StoreGlass || type == FinishType.RidgeGlass)
            {
                bool smoked = type == FinishType.RidgeGlass;
                var glass = owner.Own(new Material(shopGlass) {name = smoked ? "Vitrage fumé" : "Vitrines du quai"});
                glass.SetColor("_BaseColor",smoked ? new Color(.091f,.17f,.211f,.455f) : new Color(.19f,.34f,.423f,.083f));
                glass.SetFloat("_Smoothness",.9f);
                surfaces[(int)type] = glass;
                return glass;
            }
            var m = owner.Own(new Material(Shader.Find("Universal Render Pipeline/Lit")) {name = "Quai · "+type});
            m.SetTexture("_BaseMap", type < FinishType.Asphalt ? palette : Grain(type));
            m.SetFloat("_Smoothness", type switch {
                FinishType.CoachPaint => .86f, Gloss => .82f, Apartment => .77f, Metal => .46f, FinishType.Porcelain => .34f, _ => .13f
            });
            m.SetFloat("_Metallic", type == Metal ? .4f : type == Gloss || type == FinishType.CoachPaint ? .28f : 0);
            if (ArtPass.Level>0)
            {
                // Le vernis des voitures exposées doit continuer à refléter les
                // bandes de la vitrine, même quand les murs sont très mats.
                float matte=ArtPass.Level/5f*(type==FinishType.CoachPaint?.23f:1f);
                m.SetFloat("_Smoothness",m.GetFloat("_Smoothness")*(1-.86f*matte));
                m.SetFloat("_Metallic",m.GetFloat("_Metallic")*(1-matte));
            }
            if (type == Glow || type == Apartment || type == Display)
            {
                m.EnableKeyword("_EMISSION");
                m.SetTexture("_EmissionMap", palette);
                if (type==Apartment) m.SetColor("_BaseColor",new Color(.54f,.59f,.73f));
            }
            surfaces[(int)type] = m;
            return m;
        }

        void Finish()
        {
            Flush();
            palette.SetPixels32(colors);
            palette.Apply(false, true);
            owner.Lights.Configure(owner.transform, surfaces[(int)Glow], surfaces[(int)Apartment],
                                   surfaces[(int)Display], QuayReflection(), motorProbe);
        }

        void Group(string label, float x = 0, float z = 0, float yaw = 0)
        {
            Flush();
            group = new GameObject(label).transform;
            group.SetParent(owner.transform, false);
            group.localPosition = V(x,0,z);
            group.localRotation = Quaternion.Euler(0,yaw,0);
        }

        // One static mesh per street section, façade or vehicle for frustum culling.
        void Flush(bool showcase=false)
        {
            if (vertices.Count == 0) return;
            var mesh = owner.Own(new Mesh {name = group.name});
            if (vertices.Count > 65535) mesh.indexFormat = IndexFormat.UInt32;
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            var materials = new List<Material>();
            int count = 0;
            foreach (var list in indices) if (list.Count > 0) ++count;
            mesh.subMeshCount = count;
            for (int k = 0; k < indices.Length; k++)
            {
                if (indices[k].Count == 0) continue;
                mesh.SetTriangles(indices[k], materials.Count, false);
                materials.Add(Surface(showcase && k==(int)Gloss?FinishType.CoachPaint:(FinishType)k));
                indices[k].Clear();
            }
            mesh.RecalculateBounds();
            mesh.UploadMeshData(true);
            group.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            group.gameObject.AddComponent<MeshRenderer>().sharedMaterials = materials.ToArray();
            vertices.Clear();
            normals.Clear();
            uvs.Clear();
        }

        void Solid(float x,float y,float z,float width,float height,float depth)
        {
            var hit = group.gameObject.AddComponent<BoxCollider>();
            hit.center = V(x,y,z);
            hit.size = V(width,height,depth);
        }

        void Vertex(Vector3 p, Vector3 normal, Vector2 uv)
        {
            vertices.Add(p);
            normals.Add(normal);
            uvs.Add(uv);
        }

        void FaceIndices(FinishType mat)
        {
            int i = vertices.Count-4;
            var list = indices[(int)mat];
            list.Add(i); list.Add(i+1); list.Add(i+2);
            list.Add(i); list.Add(i+2); list.Add(i+3);
        }

        void Quad(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int rgb, FinishType mat = Clay,int top = -1)
        {
            var n = Vector3.Cross(b-a,d-a).normalized;
            Smooth(a,b,c,d,n,n,n,n,rgb,mat,top);
        }

        void Smooth(Vector3 a, Vector3 b, Vector3 c, Vector3 d,
                    Vector3 na, Vector3 nb, Vector3 nc, Vector3 nd, int rgb, FinishType mat, int top = -1)
        {
            var u = Swatch(rgb,top);
            var t = u + Vector2.up/256;
            Vertex(a,na,u); Vertex(b,nb,t); Vertex(c,nc,t); Vertex(d,nd,u);
            FaceIndices(mat);
        }

        void Tri(Vector3 a,Vector3 b,Vector3 c,int rgb,FinishType mat = Clay)
        {
            var n = Vector3.Cross(b-a,c-a).normalized;
            var uv = Swatch(rgb,rgb);
            var list = indices[(int)mat];
            int i = vertices.Count;
            Vertex(a,n,uv); Vertex(b,n,uv); Vertex(c,n,uv);
            list.Add(i); list.Add(i+1); list.Add(i+2);
        }

        void B(float x,float y,float z,float width,float height,float depth,int rgb,FinishType mat = Clay)
        {
            float l = x-width/2, r = x+width/2, b = y-height/2, t = y+height/2, f = z-depth/2, h = z+depth/2;
            Quad(V(l,b,f),V(l,t,f),V(r,t,f),V(r,b,f),rgb,mat);
            Quad(V(r,b,h),V(r,t,h),V(l,t,h),V(l,b,h),rgb,mat);
            Quad(V(l,b,h),V(l,t,h),V(l,t,f),V(l,b,f),rgb,mat);
            Quad(V(r,b,f),V(r,t,f),V(r,t,h),V(r,b,h),rgb,mat);
            Quad(V(l,t,f),V(l,t,h),V(r,t,h),V(r,t,f),rgb,mat);
            Quad(V(l,b,h),V(l,b,f),V(r,b,f),V(r,b,h),rgb,mat);
        }

        void Tube(Vector3 a,Vector3 b,float radius,float end,int rgb,FinishType mat = Clay,int count=10,bool caps = true)
        {
            var axis = (b-a).normalized;
            var u = Vector3.Cross(Abs(axis.y)>.95f ? Vector3.forward : Vector3.up, axis).normalized;
            var v = Vector3.Cross(u,axis);
            var slope = axis*((radius-end)/(b-a).magnitude);
            var uv = Swatch(rgb,rgb);
            var faces = indices[(int)mat];
            int lower = vertices.Count;
            if (caps)
            {
                Vertex(a,-axis,uv);
                Vertex(b,axis,uv);
            }
            int start = vertices.Count, stride = caps ? 4 : 2;
            for (int i=0; i<count; i++)
            {
                float angle = i*2*PI/count;
                var ray = u*Cos(angle)+v*Sin(angle);
                var n = (ray+slope).normalized;
                var p = a+radius*ray; var q = b+end*ray;
                int j = start+i*stride, k = start+((i+1)%count)*stride;
                Vertex(p,n,uv); Vertex(q,n,uv);
                faces.Add(j); faces.Add(j+1); faces.Add(k+1);
                faces.Add(j); faces.Add(k+1); faces.Add(k);
                if (caps)
                {
                    Vertex(p,-axis,uv); Vertex(q,axis,uv);
                    faces.Add(lower); faces.Add(j+2); faces.Add(k+2);
                    faces.Add(lower+1); faces.Add(k+3); faces.Add(j+3);
                }
            }
        }

        void Shaft(float x,float bottom,float z,float height,float r,float end,int rgb,FinishType mat=Clay,int sides=14)
            => Tube(V(x,bottom,z),V(x,bottom+height,z),r,end,rgb,mat,sides);

        // Share each latitude and the two poles, including on the smallest flowers.
        void Oval(Vector3 origin, Vector3 size,int color,FinishType mat=Clay,int count=12)
        {
            int rings = count/2;
            int south = vertices.Count, north=south+1;
            var uv = Swatch(color,color);
            var list = indices[(int)mat];
            Vertex(origin-Vector3.up*size.y,Vector3.down,uv);
            Vertex(origin+Vector3.up*size.y,Vector3.up,uv);
            for(int j=1; j<rings; ++j)
            {
                float a=PI*(j/(float)rings-.5f);
                int start=vertices.Count;
                for(int i=0; i<count; ++i)
                {
                    var dir = Radial(2*PI*i/count)*Cos(a)+Vector3.up*Sin(a);
                    var n = V(dir.x/size.x,dir.y/size.y,dir.z/size.z).normalized;
                    Vertex(origin+Vector3.Scale(size,dir),n,uv);
                    int p=start+i,q=start+(i+1)%count;
                    if(j==1) { list.Add(south); list.Add(p); list.Add(q); }
                    else
                    {
                        list.Add(p-count); list.Add(p); list.Add(q);
                        list.Add(p-count); list.Add(q); list.Add(q-count);
                    }
                    if(j==rings-1) { list.Add(p); list.Add(north); list.Add(q); }
                }
            }
        }
    }
}
