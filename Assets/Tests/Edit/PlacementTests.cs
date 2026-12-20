using NUnit.Framework;
using UnityEngine;

namespace Porto.Tests
{
    public sealed class PlacementTests : WorldFixture
    {
        // The two columns and four shelf heights are measured in rack space.
        static Vector3 Socket(Furnishing rack, int index)
        {
            float x = index % 2 == 0 ? -.31f : .31f;
            float y = .18f + .52f * (index / 2);
            return rack.pos + Quaternion.Euler(0, rack.yaw, 0) * new Vector3(x, y, 0);
        }

        [TestCase(0, false)]
        [TestCase(90, true)]
        [TestCase(225, false)]
        [TestCase(345, true)]
        public void EightCratesSurviveTwoReloadsInEitherPurchaseOrder(int angle, bool cratesFirst)
        {
            var rack = cratesFirst ? null : Purchase(Host, Rack);
            var crates = new Furnishing[8];
            for (int i = 0; i < crates.Length; ++i) crates[i] = Purchase(Host, Crate);
            if (cratesFirst) rack = Purchase(Host, Rack);

            Assert.That(Game.Place(Host, rack, Floor, angle, 0), Is.Null);
            for (int i = 0; i < crates.Length; ++i)
                Assert.That(Game.Place(Host, crates[i], Socket(rack, i), angle, rack.id), Is.Null);
            Reload();
            Reload();

            int rackId = rack.id;
            rack = Game.items.Find(item => item.id == rackId);
            Assert.That(rack.pos, Is.EqualTo(Floor));
            Assert.That(rack.yaw, Is.EqualTo(angle));
            var guest = Game.Join("B");
            for (int i = crates.Length - 1; i >= 0; --i)
            {
                var crate = Game.items.Find(item => item.id == crates[i].id);
                Assert.That(crate.support, Is.EqualTo(rackId));
                Assert.That(Vector3.Distance(crate.pos, Socket(rack, i)), Is.LessThan(.0001f));
                Assert.That(crate.yaw, Is.EqualTo(angle));
                Assert.That(Game.CanMove(rack), Is.False);
                Assert.That(Game.Take(guest, crate), Is.Null);
                Assert.That(crate.support, Is.Zero);
                Assert.That(Game.At(guest.id, crate.slot), Is.SameAs(crate));
                Reject(() => Game.Take(Host, crate));
            }
            Assert.That(Game.Take(Host, rack), Is.Null);
            Assert.That(Game.items.Count, Is.EqualTo(9));
            Assert.That(Game.Valid(), Is.True);
        }

        [Test]
        public void OnlyAnAlignedCrateCanOccupyAnEmptyRackSocket()
        {
            var rack = Purchase(Host, Rack);
            var box = Purchase(Host, Crate);
            var chair = Purchase(Host, Chair);
            Assert.That(Game.Place(Host, rack, Floor, 45, 0), Is.Null);
            var p = Socket(rack, 3);
            Reject(() => Game.Place(Host, box, p, 45, 0));
            Reject(() => Game.Place(Host, box, p, 45, chair.id));
            Reject(() => Game.Place(Host, chair, p, 45, rack.id));
            Reject(() => Game.Place(Host, box, p, 60, rack.id));
            foreach (var offset in new[] { Vector3.up, Vector3.right, Vector3.forward })
                Reject(() => Game.Place(Host, box, p + offset * .1f, 45, rack.id));

            Assert.That(Game.Place(Host, box, p, -315, rack.id), Is.Null);
            var second = Purchase(Host, Crate);
            Reject(() => Game.Place(Host, second, p, 45, rack.id));
            Assert.That(Game.Place(Host, second, Socket(rack, 5), 45, rack.id), Is.Null);
            Assert.That(Game.Valid(), Is.True);
            second.pos = p;
            Assert.That(Game.Valid(), Is.False, "Duplicate socket after import");
        }

        [TestCase(30, false)]
        [TestCase(30, true)]
        [TestCase(135, false)]
        [TestCase(135, true)]
        public void RotatedNeighboursCanTouchButCannotIntersect(int angle, bool reverse)
        {
            var rack = Purchase(Host, Rack);
            var closet = Purchase(Host, Closet);
            var first = reverse ? closet : rack;
            var second = reverse ? rack : closet;
            var normal = Quaternion.Euler(0, angle, 0) * Vector3.forward;
            // The closet stays axis-aligned. Its nearest corner touches the rotated rack's long side.
            float contact = (World.Size[Rack].z + Mathf.Abs(normal.x) * World.Size[Closet].x
                + Mathf.Abs(normal.z) * World.Size[Closet].z) * .5f;
            var offset = normal * contact;
            Assert.That(Game.Place(Host, first, reverse ? Floor + offset : Floor, reverse ? 0 : angle, 0), Is.Null);
            var target = reverse ? Floor : Floor + offset;
            int secondAngle = reverse ? angle : 0;
            Reject(() => Game.Place(Host, second, target + normal * (reverse ? .01f : -.01f), secondAngle, 0));
            Assert.That(Game.Place(Host, second, target, secondAngle, 0), Is.Null);
            Assert.That(Game.Valid(), Is.True);
        }

        [Test]
        public void WallClearanceUsesTheRotatedFootprint()
        {
            var rack = Purchase(Host, Rack);
            foreach (var x in new[] { World.Left + .5f, World.Right - .5f })
            {
                var p = new Vector3(x, 0, Floor.z);
                Reject(() => Game.Place(Host, rack, p, 0, 0));
                Assert.That(Game.Place(Host, rack, p, 90, 0), Is.Null);
                Assert.That(Game.Take(Host, rack), Is.Null);
            }
            foreach (var z in new[] { World.Bottom + .5f, World.Top - .5f })
            {
                var p = new Vector3(Floor.x, 0, z);
                Reject(() => Game.Place(Host, rack, p, 90, 0));
                Assert.That(Game.Place(Host, rack, p, 0, 0), Is.Null);
                Assert.That(Game.Take(Host, rack), Is.Null);
            }
            Reject(() => Game.Place(Host, rack, Floor, float.NaN, 0));
            Reject(() => Game.Place(Host, rack, new Vector3(float.PositiveInfinity, 0, Floor.z), 0, 0));
        }
    }
}
