using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.TestTools;

namespace Porto.PlayTests
{
    public sealed class ModelTests
    {
        Camera view;
        Mesh posed;

        [SetUp]
        public void CreateView()
        {
            view = new GameObject("Vue témoin").AddComponent<Camera>();
            view.enabled = false;
            view.nearClipPlane = .045f;
            view.fieldOfView = 72;
            view.aspect = 16f / 9;
        }

        [UnityTearDown]
        public IEnumerator Unload()
        {
            if (posed) Object.Destroy(posed);
            Object.Destroy(view.gameObject);
            yield return null;
        }

        [UnityTest]
        public IEnumerator FurnitureMatchesMeshAimAndPlacementForAllFiveProducts()
        {
            var room = new GameObject("Logement témoin");
            try
            {
                Rooms.Build(room.transform);
                for (int kind = 0; kind < World.Names.Length; kind++)
                {
                    var world = new World();
                    var buyer = world.Join("essai");
                    Assert.That(world.Buy(buyer, kind, false), Is.Null);
                    var item = world.At(buyer.id, 0);
                    Assert.That(world.Place(buyer, item, new Vector3(-3.3f, 0, -10), 15 * (kind + 1), 0), Is.Null);
                    var obj = Rooms.Furniture(item.kind, room.transform);
                    obj.transform.SetPositionAndRotation(item.pos, Quaternion.Euler(0, item.yaw, 0));
                    Physics.SyncTransforms();

                    var box = obj.GetComponent<BoxCollider>();
                    var mesh = obj.GetComponent<MeshFilter>().sharedMesh.bounds;
                    Assert.That(box.size, Is.EqualTo(World.Size[kind]), obj.name);
                    Assert.That(Vector3.Distance(box.center, mesh.center), Is.LessThan(.02f), obj.name);
                    Assert.That(Vector3.Distance(box.size, mesh.size), Is.LessThan(.03f), obj.name);
                    view.transform.position = item.pos - obj.transform.forward * 1.65f + Vector3.up * 1.64f;
                    view.transform.LookAt(box.bounds.center);
                    var aim = view.ViewportPointToRay(new Vector3(.5f, .5f, 0));
                    Assert.That(Physics.Raycast(aim, out var hit, 4.5f), Is.True, obj.name);
                    Assert.That(hit.collider, Is.EqualTo(box), obj.name);

                    // Slide a crate 3 cm either side of the rotated product's real edge.
                    var half = World.Size[1] / 2;
                    foreach (float clearance in new[] { -.03f, .03f })
                    {
                        var point = item.pos + obj.transform.right * (box.size.x / 2 + half.x + clearance);
                        var collision = Physics.CheckBox(point + Vector3.up * half.y, half - Vector3.up * .005f, obj.transform.rotation);
                        Assert.That(collision, Is.EqualTo(clearance < 0), obj.name);
                        Assert.That(world.Fits(1, point, item.yaw, 0), Is.EqualTo(!collision), obj.name);
                    }
                    obj.SetActive(false);
                }
            }
            finally
            {
                Object.Destroy(room);
            }
            yield return null;
        }

        [UnityTest]
        public IEnumerator PosesKeepFeetOnGroundAndHandsFollowTheFirstPersonCamera()
        {
            var player = new GameObject("Joueur témoin");
            try
            {
                player.transform.SetPositionAndRotation(new Vector3(4, 0, -2), Quaternion.Euler(0, 35, 0));
                posed = new Mesh();
                int look = Wardrobe.Cycle(Wardrobe.Cycle(0, 1, 2), 4, 4); // Tall hair and hat.
                var actor = Citizen.Create(player.transform, look);
                var body = actor.GetComponentsInChildren<SkinnedMeshRenderer>();
                Assert.That(body.Length, Is.EqualTo(2));
                CheckHeight(1.70f, 1.98f);
                actor.Pose(0, false, crouched: true);
                CheckHeight(1.10f, 1.31f);
                actor.Pose(0, false, seated: true);
                CheckHeight(1.32f, 1.62f);
                Assert.That(actor.transform.localPosition, Is.EqualTo(Vector3.zero));
                view.transform.SetPositionAndRotation(new Vector3(4, 1.64f, -2), Quaternion.Euler(18, 35, 0));
                actor.Pose(0, true, camera: view);
                yield return null; // First-person sleeves are positioned in LateUpdate.
                // Looking down shows the legs. Only the head and torso are masked by the first-person view.
                var legs = System.Array.Find(body, part => part.sharedMesh.name == "Jambes");
                var torso = System.Array.Find(body, part => part.sharedMesh.name == "Portrait et tenue");
                Assert.That(legs, Is.Not.Null);
                Assert.That(torso, Is.Not.Null);
                Assert.That(legs.shadowCastingMode, Is.EqualTo(ShadowCastingMode.On));
                Assert.That(torso.shadowCastingMode, Is.EqualTo(ShadowCastingMode.ShadowsOnly));
                var hands = actor.transform.Find("Bras première personne/Repère de vue");
                Assert.That(hands.gameObject.activeInHierarchy, Is.True);
                Assert.That(Vector3.Distance(hands.position, view.transform.position), Is.LessThan(.001f));
                Assert.That(Quaternion.Angle(hands.rotation, view.transform.rotation), Is.LessThan(.1f));
                actor.Pose(0, false);
                Assert.That(hands.gameObject.activeInHierarchy, Is.False);
                foreach (var part in body)
                    Assert.That(part.shadowCastingMode, Is.EqualTo(ShadowCastingMode.On));
                CheckHeight(1.70f, 1.98f);

                void CheckHeight(float low, float high)
                {
                    float floor = float.PositiveInfinity, top = float.NegativeInfinity;
                    foreach (var part in body)
                    {
                        part.BakeMesh(posed);
                        posed.RecalculateBounds();
                        floor = Mathf.Min(floor, part.transform.TransformPoint(posed.bounds.min).y);
                        top = Mathf.Max(top, part.transform.TransformPoint(posed.bounds.max).y);
                    }
                    Assert.That(floor, Is.EqualTo(0).Within(.025f), "Semelles");
                    Assert.That(top, Is.InRange(low, high), "Sommet de la silhouette");
                }
            }
            finally
            {
                Object.Destroy(player);
            }
        }
    }
}
