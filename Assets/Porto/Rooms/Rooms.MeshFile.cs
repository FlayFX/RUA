using System.IO;
using UnityEngine;

namespace Porto
{
    public static partial class Rooms
    {
        // Les modèles Blender partagent le nuancier, les instances et le cycle
        // de vie des autres meubles, y compris en main et dans le catalogue.
        static Mesh AtelierMesh(int kind, string file, int glass)
        {
            string path = Path.Combine(Application.streamingAssetsPath, file);
            if (!File.Exists(path)) return null;
            try
            {
                using var data = new BinaryReader(File.OpenRead(path));
                if (data.ReadUInt32() != 0x31415552) throw new InvalidDataException(file);
                int count = data.ReadInt32();
                if (count < 3 || count > 60000 || count % 3 != 0 || data.BaseStream.Length != 8L + 28L*count)
                    throw new InvalidDataException(file);
                var pos = new Vector3[count];
                var normals = new Vector3[count];
                var uv = new Vector2[count];
                var indices = new int[count];
                Vector3 extent = World.Size[kind];
                Vector3 ReadPoint() => V(data.ReadSingle(), data.ReadSingle(), data.ReadSingle());
                for (int i=0; i<count; i++)
                {
                    Vector3 p = pos[i] = ReadPoint();
                    Vector3 n = normals[i] = ReadPoint();
                    if (!World.Finite(p) || !World.Finite(n) || Mathf.Abs(n.sqrMagnitude-1)>.01f ||
                        Mathf.Abs(p.x)>extent.x*.5f+.002f || Mathf.Abs(p.z)>extent.z*.5f+.002f ||
                        p.y<-.002f || p.y>extent.y+.002f) throw new InvalidDataException(file);
                    int rgb = (data.ReadByte()<<16) | (data.ReadByte()<<8) | data.ReadByte();
                    data.ReadByte();
                    uv[i] = assets.Pigment(rgb == glass ? Glow|rgb : rgb);
                    indices[i] = i;
                }
                var mesh = assets.Keep(new Mesh { name = World.Names[kind]+" · Blender",
                    vertices=pos, normals=normals, uv=uv, triangles=indices });
                mesh.RecalculateBounds();
                return mesh;
            }
            catch (System.Exception e) when (e is IOException || e is InvalidDataException || e is System.UnauthorizedAccessException)
            {
                Debug.LogWarning("Objet de secours pour "+file+" · "+e.Message);
                return null;
            }
        }
    }
}
