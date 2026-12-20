using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Porto
{
    public sealed partial class Rua
    {
        ContactLayer contacts;

        void UpdateContacts()
        {
            Rooms.ContactSetting(useContacts);
            if (ArtPass.Level == 0 || !useContacts)
            {
                if (contacts != null) contacts.root.SetActive(false);
                return;
            }
            contacts ??= new ContactLayer(map);
            contacts.Begin();
            if (InWorld)
                foreach (var item in world.items)
                    if (item.slot == Furnishing.Placed && item.support == 0) contacts.Item(item);
            contacts.Actor(vendor);
            foreach (var person in walkers) contacts.Actor(person);
            foreach (var pair in guests) contacts.Actor(pair.Value);
            if (Running && screenView != 0 && page != Page.Style) contacts.Actor(avatar);
            if (page == Page.Style) contacts.Actor(model);
            contacts.Submit();
        }

        void ReleaseContacts()
        {
            if (contacts == null) return;
            Destroy(contacts.root);
            Destroy(contacts.mesh);
            Destroy(contacts.ink);
            Destroy(contacts.mask);
            contacts = null;
        }

        // One transparent mesh for the entire scene. The sign shader samples alpha
        // only, applies fog and never writes depth. No change to the lit surfaces.
        sealed class ContactLayer
        {
            internal readonly GameObject root = new("Contacts au sol • silhouettes et salon");
            internal readonly Mesh mesh = new() { name = "Ombres douces" };
            internal readonly Texture2D mask = new(128, 128, TextureFormat.RGBA32, false);
            internal readonly Material ink = new(Resources.Load<Shader>("Enseigne"));
            readonly List<Vector3> points = new(384);
            readonly List<Vector2> uv = new(384);
            readonly List<int> indices = new(576);
            readonly List<(Citizen actor, Transform a, Transform b)> feet = new(16);
            readonly List<Transform> joints = new(40);

            internal ContactLayer(Transform map)
            {
                // Sixteen strengths in one atlas. Each tile fades to zero at its edges.
                var pixels = new Color32[128 * 128];
                for (int y = 0; y < 128; ++y)
                for (int x = 0; x < 128; ++x)
                {
                    float u = (x % 32 - 15.5f) / 15.5f, v = (y % 32 - 15.5f) / 15.5f;
                    float w = Mathf.Max(0, 1 - u * u - v * v);
                    int strength = x / 32 + 4 * (y / 32);
                    pixels[y * 128 + x] = new Color32(0, 0, 0, (byte)(10 * strength * w * w * w));
                }
                mask.SetPixels32(pixels);
                mask.Apply(false, true);
                ink.SetTexture("_MainTex", mask);
                ink.SetColor("_Ink", Color.black);
                ink.renderQueue = (int)RenderQueue.Transparent - 1;
                root.transform.SetParent(map, false);
                mesh.MarkDynamic();
                root.AddComponent<MeshFilter>().sharedMesh = mesh;
                var renderer = root.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = ink;
                renderer.shadowCastingMode = ShadowCastingMode.Off;
                renderer.receiveShadows = false;
                renderer.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion;
            }

            void Patch(Vector3 center, float width, float depth, int strength, Vector3 forward)
            {
                if (strength <= 0) return;
                int n = points.Count;
                Vector3 x = Vector3.Cross(Vector3.up, forward) * width, z = forward * depth;
                points.Add(center - x - z); points.Add(center - x + z);
                points.Add(center + x + z); points.Add(center + x - z);
                float u = .25f * (strength % 4), v = .25f * (strength / 4);
                uv.Add(new(u, v)); uv.Add(new(u, v + .25f));
                uv.Add(new(u + .25f, v + .25f)); uv.Add(new(u + .25f, v));
                indices.Add(n); indices.Add(n + 1); indices.Add(n + 2);
                indices.Add(n); indices.Add(n + 2); indices.Add(n + 3);
            }

            internal void Begin()
            {
                if (!root.activeSelf) root.SetActive(true);
                points.Clear(); uv.Clear(); indices.Clear();
                for (int i = feet.Count - 1; i >= 0; --i)
                    if (!feet[i].actor) feet.RemoveAt(i);

                // Rooms.Office, including the thinner rugs and bare floor in style 5.
                var table = Rooms.Table;
                table.y = ArtPass.Level switch { 1 => .029f, 2 => .025f, 5 => .005f, _ => .022f };
                if(Rooms.IsLoft)
                {
                    table.y=Station.Height+.016f;
                    Patch(table,1.82f,1.12f,5,Vector3.forward);
                    Patch(Station.Seat+Vector3.up*.016f,.63f,.60f,3,Vector3.forward);
                    return;
                }
                Patch(table, 1.46f, 1.46f, 12, Vector3.forward);
                Patch(table, .84f, .84f, 15, Vector3.forward);
                for (int i = 0; i < 6; ++i)
                {
                    Vector3 axis = Quaternion.Euler(0, 60 * i, 0) * Vector3.forward;
                    Vector3 seat = table + 1.09f * axis;
                    Patch(seat, .62f, .60f, 7, axis);
                    for (int side = -1; side <= 1; side += 2)
                    for (int end = -1; end <= 1; end += 2)
                    {
                        var leg = seat + Vector3.Cross(Vector3.up, axis) * (.234f * side) + axis * (.224f * end);
                        Patch(leg, .145f, .145f, 13, axis);
                    }
                }
            }

            internal void Item(Furnishing item)
            {
                var size = World.Size[item.kind];
                var center = item.pos + Vector3.up * .009f;
                Patch(center, size.x * .86f, size.z * .90f, 11,
                    Quaternion.Euler(0, item.yaw, 0) * Vector3.forward);
            }

            internal void Actor(Citizen actor)
            {
                if (!actor || !actor.gameObject.activeInHierarchy) return;
                var body = actor.transform;
                var p = body.position;
                // StreetPark gravel and the apartment rugs are slightly above the paving.
                float ground = p.x > -23 && p.x < -1 && p.z > -3.35f && p.z < 20.6f ? .032f :
                    p.z < -6 ? .029f : .012f;
                if(Rooms.IsLoft && Station.Upstairs(p))ground=Station.Height+.016f;
                float height = Mathf.Max(0, p.y - ground);
                if (height > .55f) return;
                p.y = ground;
                Patch(p, .63f, .61f, Mathf.RoundToInt(6 * (1 - height / .55f)), body.forward);
                foreach (var pair in feet)
                    if (ReferenceEquals(pair.actor, actor))
                    {
                        Shoe(pair.a, ground);
                        Shoe(pair.b, ground);
                        return;
                    }
                // Bind once per appearance, independent of the order of the rig bones.
                actor.GetComponentsInChildren(true, joints);
                Transform a = null, b = null;
                foreach (var joint in joints)
                    if (joint.name == "Cheville")
                    {
                        if (!a) a = joint;
                        else { b = joint; break; }
                    }
                joints.Clear();
                feet.Add((actor, a, b));
                Shoe(a, ground);
                Shoe(b, ground);
            }

            void Shoe(Transform ankle, float ground)
            {
                if (!ankle) return;
                var sole = ankle.TransformPoint(V(0, -.098f, .049f));
                float lift = Mathf.InverseLerp(.015f, .175f, sole.y - ground);
                sole.y = ground;
                var axis = Vector3.ProjectOnPlane(ankle.forward, Vector3.up).normalized;
                Patch(sole, .19f + .07f * lift, .305f, Mathf.RoundToInt(12 * (1 - lift)), axis);
            }

            internal void Submit()
            {
                mesh.Clear();
                mesh.SetVertices(points);
                mesh.SetUVs(0, uv);
                mesh.SetTriangles(indices, 0);
            }
        }
    }
}
