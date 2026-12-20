using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace Porto.Tests
{
    public sealed class ContinuityTests : WorldFixture
    {
        [TestCase(1)]
        [TestCase(2)]
        [TestCase(3)]
        [TestCase(4)]
        public void PassingOneRackAroundPreservesEveryPurchaseAndWallet(int count)
        {
            var ids = new[] { "A", "B", "C", "D" };
            int budget = Host.cash;
            var rack = Purchase(Host, Rack);
            int rackId = rack.id;
            Assert.That(Game.Move(Host, rack, 8), Is.Null);
            Assert.That(Game.Transfer(Host, budget - World.Cost[Rack]), Is.Null);

            // Each member keeps a different balance and a permanent two-slot item.
            var expected = new List<(int id, int kind, string holder, int slot)>();
            expected.Add((rackId, Rack, ids[0], 8));
            for (int i = 0; i < count; ++i)
            {
                var member = Game.Join(ids[i]);
                Assert.That(Game.Transfer(member, -(World.Cost[Closet] + 5 * (i + 1))), Is.Null);
                var closet = Purchase(member, Closet);
                Assert.That(Game.Move(member, closet, 34), Is.Null);
                expected.Add((closet.id, Closet, ids[i], 34));
            }

            // The recipient keeps the crate and supplies the same rack for the next order.
            for (int turn = 0; turn < 24; ++turn)
            {
                string from = ids[turn % count], to = ids[(turn + 1) % count];
                string step = $"Order {turn + 1}, {from} to {to}";
                var buyer = Game.Join(from);
                Assert.That(Game.Transfer(buyer, -(World.Cost[Crate] + 5)), Is.Null, step);
                int crateId = Purchase(buyer, Crate, true).id;
                if (buyer != Host) buyer.Toggle(Member.Funds);
                Reload();

                buyer = Game.Join(from);
                var recipient = Game.Join(to);
                var crate = Game.items.Single(i => i.id == crateId);
                Assert.That(crate.slot, Is.EqualTo(Furnishing.Delivery), step);
                if (recipient != buyer) Reject(() => Game.Take(recipient, crate));
                if (buyer != Host) Reject(() => Game.Transfer(buyer, -5));
                Assert.That(Game.Transfer(buyer, 5), Is.Null, step);
                if (buyer != Host) buyer.Toggle(Member.Funds);
                Assert.That(Game.Take(buyer, crate), Is.Null, step);

                rack = Game.At(from, 8);
                Assert.That(rack?.id, Is.EqualTo(rackId), step);
                var offset = new Vector3(-.31f, .70f, 0);
                Assert.That(Game.Place(buyer, rack, Floor, 0, 0), Is.Null, step);
                Assert.That(Game.Place(buyer, crate, Floor + offset, 0, rackId), Is.Null, step);
                Reject(() => Game.Take(recipient, rack));
                int angle = turn * 15;
                var target = Floor + Vector3.forward;
                Assert.That(Game.MoveRack(recipient, rack, target, angle), Is.Null, step);
                Reload();

                recipient = Game.Join(to);
                rack = Game.items.Single(i => i.id == rackId);
                crate = Game.items.Single(i => i.id == crateId);
                Assert.That(crate.support, Is.EqualTo(rackId), step);
                var socket = target + Quaternion.Euler(0, angle, 0) * offset;
                Assert.That(Vector3.Distance(crate.pos, socket), Is.LessThan(.001f), step);
                Assert.That(Game.Take(recipient, crate), Is.Null, step);
                Assert.That(Game.Move(recipient, crate, 9 + turn), Is.Null, step);
                Assert.That(Game.Take(recipient, rack), Is.Null, step);
                Assert.That(Game.Move(recipient, rack, 8), Is.Null, step);
                Reload();

                // Reconcile the order history, independently of the restored world's item list.
                expected[0] = (rackId, Rack, to, 8);
                expected.Add((crateId, Crate, to, 9 + turn));
                Assert.That(Game.items.Select(i => (i.id, i.kind, i.holder, i.slot)), Is.EquivalentTo(expected), step);
                Assert.That(Game.people.Count, Is.EqualTo(count), step);
                for (int i = 0; i < count; ++i)
                {
                    Assert.That(Game.Person(ids[i]).cash, Is.EqualTo(5 * (i + 1)), step);
                    Assert.That(Game.At(ids[i], 35)?.id, Is.EqualTo(expected[i + 1].id), step);
                }
                int spent = World.Cost[Rack] + count * World.Cost[Closet] + (turn + 1) * World.Cost[Crate];
                Assert.That(Game.table + Game.people.Sum(m => m.cash) + spent, Is.EqualTo(budget), step);
            }
        }
    }
}
