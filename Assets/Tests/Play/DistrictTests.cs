using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Porto.PlayTests
{
    // Start from an empty PlayMode scene. No Rua.Awake, input, save slot or network.
    public sealed class DistrictTests
    {
        Transform root;
        CharacterController motor;
        GameObject gate;
        World world;
        Vector3 Feet => motor.transform.position;
        const float Step = 3.45f / 60f;

        [SetUp]
        public void Build()
        {
            root = new GameObject("Quartier témoin").transform;
            Street.Build(root);
            Rooms.Build(root);
            world = new World();
            gate = Access.MakeGate();
            gate.transform.SetParent(root, true);
            var player = new GameObject("Piéton");
            player.transform.SetParent(root, false);
            motor = Access.AddMotor(player);
            Physics.SyncTransforms();
        }

        [UnityTearDown]
        public IEnumerator Unload()
        {
            Object.Destroy(root.gameObject);
            yield return null;
        }

        void StartAt(float x, float z)
        {
            motor.enabled = false;
            motor.transform.position = new Vector3(x, .08f, z);
            motor.enabled = true;
            Physics.SyncTransforms();
            motor.Move(Vector3.down * .15f);
            Access.UpdateGate(gate, world.ShopOpen, Feet);
            Assert.That(motor.isGrounded, Is.True, $"Départ {Feet}");
        }

        // Move at a fixed stride, even when the batch player runs without a frame cap.
        void Walk(float x, float z, bool blocked = false)
        {
            var goal = new Vector3(x, 0, z);
            float distance = FlatDistance(Feet, goal);
            int steps = Mathf.CeilToInt(distance / Step) + 4;
            for (int i = 0; i < steps; i++)
            {
                var delta = goal - Feet;
                delta.y = 0;
                if (delta.magnitude < .015f) break;
                motor.Move(Vector3.ClampMagnitude(delta, Step) + Vector3.down * .038f);
                Access.UpdateGate(gate, world.ShopOpen, Feet);
                if (!motor.isGrounded || Mathf.Abs(Feet.y) > .06f)
                    Assert.Fail($"Sol discontinu à {Feet} vers {goal}");
            }
            if (blocked)
                Assert.That(FlatDistance(Feet, goal), Is.GreaterThan(.5f), $"Obstacle traversé vers {goal}");
            else
                Assert.That(FlatDistance(Feet, goal), Is.LessThan(.05f), $"Bloqué à {Feet} vers {goal}");
        }

        static float FlatDistance(Vector3 a, Vector3 b) => Vector2.Distance(new(a.x, a.z), new(b.x, b.z));

        RaycastHit Orbit(Vector3 direction)
        {
            Assert.That(Physics.SphereCast(Feet + Vector3.up * 1.39f, .17f, direction, out var hit,
                3.1f, Physics.DefaultRaycastLayers), Is.True, $"Caméra sans obstacle à {Feet}");
            return hit;
        }

        [UnityTest]
        public IEnumerator ApartmentDoorDeskBedWardrobeAndBack()
        {
            var spawn = new Member().pos;
            StartAt(spawn.x, spawn.z);
            Assert.That(Orbit(Vector3.back).transform, Is.EqualTo(Rooms.Door));
            Walk(-6, -7, blocked: true);
            Assert.That(Feet.z, Is.InRange(-5.9f, -5.6f));
            Assert.That(Access.InHome(Feet), Is.False);

            // The public door models the result of using the key.
            Rooms.Door.gameObject.SetActive(false);
            Walk(-6, -8.45f);
            Walk(-7, -8.45f);
            Assert.That(Access.InHome(Feet), Is.True);
            Assert.That(FlatDistance(Feet, Rooms.Table), Is.LessThan(2.55f));
            Walk(-7, -11);
            Walk(-7.2f, -12);
            Assert.That(FlatDistance(Feet, Rooms.Bed), Is.LessThan(2.2f));
            Assert.That(Orbit(Vector3.right).distance, Is.LessThan(.82f), "Cloison de la chambre");
            Walk(-7.2f, -11);
            Walk(-9.95f, -11);
            Assert.That(FlatDistance(Feet, Rooms.Wardrobe), Is.LessThan(1.34f));
            Walk(-7, -11);
            Walk(-7, -8.45f);
            Walk(-6, -8.45f);
            Walk(-6, -4.8f);
            Assert.That(Access.InHome(Feet), Is.False);
            Walk(-4.6f, -4.8f);
            Walk(-4.6f, -7, blocked: true);
            Assert.That(Access.InHome(Feet), Is.False, "La baie fixe reste fermée");
            yield return null;
        }

        [UnityTest]
        public IEnumerator WaitingOutsideAtClosingCannotEnter()
        {
            world.minute = 1319;
            StartAt(6, 5.8f);
            world.Advance(1);
            Access.UpdateGate(gate, world.ShopOpen, Feet);
            Assert.That(gate.activeSelf, Is.True);
            Walk(6, 7, blocked: true);
            Assert.That(Access.InShop(Feet), Is.False);
            yield return null;
        }

        [UnityTest]
        public IEnumerator MarketLetsLastCustomerLeaveThenLocksUntilSeven()
        {
            var shutter = root.Find("Rez-de-chaussée/F-Market/Boutique/Grille de fermeture");
            Assert.That(shutter, Is.Not.Null);
            world.minute = 21 * 60 + 59;
            StartAt(6, 4.7f);
            Walk(6, 9.5f);
            Assert.That(FlatDistance(Feet, Rooms.Vendor), Is.LessThan(2.9f));
            world.Advance(1);
            Access.UpdateGate(gate, world.ShopOpen, Feet);
            Assert.That(Access.InShop(Feet), Is.True);
            Assert.That(shutter.gameObject.activeInHierarchy, Is.False);
            Walk(6, 4.7f);
            Assert.That(shutter.gameObject.activeInHierarchy, Is.True);
            Assert.That(Orbit(Vector3.forward).collider.gameObject, Is.EqualTo(gate));
            Walk(6, 7.3f, blocked: true);
            Assert.That(Access.InShop(Feet), Is.False);
            world.Advance(9 * 60 - 1);
            Access.UpdateGate(gate, world.ShopOpen, Feet);
            Assert.That(gate.activeInHierarchy, Is.True, "06 h 59");
            world.Advance(1);
            Access.UpdateGate(gate, world.ShopOpen, Feet);
            Assert.That(shutter.gameObject.activeInHierarchy, Is.False, "07 h 00");
            Walk(6, 7.3f);
            Assert.That(Access.InShop(Feet), Is.True);
            yield return null;
        }

        [UnityTest]
        public IEnumerator GardenConnectsTheApartmentAndDecorCounter()
        {
            Street.DressDecorShop(root);
            StartAt(-6, -4.8f);
            Walk(-6, 4.8f);
            Walk(-6, 14);
            Walk(-6, 22);
            Walk(-5, 25);
            Assert.That(FlatDistance(Feet, Street.DecorVendor), Is.LessThan(2.9f));
            Walk(-5, 27.8f, blocked: true);
            Street.SetDecorOpen(false);
            Walk(-6, 21);
            Walk(-6, -4.8f);
            yield return null;
        }

        [UnityTest]
        public IEnumerator BothPavementsStayClearButCarsBlockPlayerAndCamera()
        {
            foreach (int side in new[] { -1, 1 })
            {
                StartAt(-32, side * 4.8f);
                Walk(32, side * 4.8f);
                foreach (float x in new[] { side * 29f, side > 0 ? -31f : 14f })
                {
                    StartAt(x, side * 4.8f);
                    var roof = Orbit(Vector3.back * side);
                    Assert.That(roof.distance, Is.InRange(1.25f, 1.65f), $"Toit à x={x}");
                    Walk(x, 0, blocked: true);
                    Assert.That(side * Feet.z, Is.InRange(3.5f, 3.7f), $"Carrosserie à x={x}");
                }
            }
            yield return null;
        }
    }
}
