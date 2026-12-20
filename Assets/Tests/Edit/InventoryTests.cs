using NUnit.Framework;

namespace Porto.Tests
{
    public sealed class InventoryTests : WorldFixture
    {
        [Test]
        public void DoubleItemCanSlideAndExchangeRowsThroughAFreePair()
        {
            var closet = Purchase(Host, Closet);
            var crate = Purchase(Host, Crate);
            Assert.That(Game.Move(Host, crate, 8), Is.Null);
            Assert.That(Game.Move(Host, closet, 1), Is.Null);
            Assert.That(Game.At(Host.id, 0), Is.Null);
            Assert.That(Game.At(Host.id, 2), Is.SameAs(closet));

            Reject(() => Game.Move(Host, closet, 7)); // Second half blocked.
            foreach (int edge in new[] { -1, 8, 17, 26, 35, 36 })
                Reject(() => Game.Move(Host, closet, edge));

            Assert.That(Game.Move(Host, closet, 34), Is.Null);
            Assert.That(Game.Move(Host, crate, 1), Is.Null);
            Assert.That(Game.Move(Host, closet, 6), Is.Null);
            Reload();
            Assert.That(Game.At(Host.id, 1).id, Is.EqualTo(crate.id));
            Assert.That(Game.At(Host.id, 6).id, Is.EqualTo(closet.id));
            Assert.That(Game.At(Host.id, 7), Is.SameAs(Game.At(Host.id, 6)));
            Assert.That(Game.At(Host.id, 35), Is.Null);
            Assert.That(Game.items.Count, Is.EqualTo(2));
        }

        [Test]
        public void ShufflingBetweenTheQuickBarAndTheReserveLeavesOneFreeSlot()
        {
            var random = new System.Random(731);
            int[] ids = new int[36];
            int empty = ids.Length - 1;
            for (int i = 0; i < empty; ++i)
                ids[i] = Purchase(Host, i % 2 == 0 ? Crate : Chair).id;

            for (int step = 1; step <= 72; ++step)
            {
                int source = empty < 9 ? random.Next(9, 36) : random.Next(9);
                var item = Game.At(Host.id, source);
                Assert.That(item.id, Is.EqualTo(ids[source]), $"Move {step}");
                Assert.That(Game.Move(Host, item, empty), Is.Null);
                ids[empty] = ids[source];
                ids[source] = 0;
                empty = source;
                if (step % 24 == 0) Reload();
            }
            for (int i = 0; i < ids.Length; ++i)
                Assert.That(Game.At(Host.id, i)?.id ?? 0, Is.EqualTo(ids[i]), $"Slot {i}");
            Assert.That(Game.items.Count, Is.EqualTo(35));
            Assert.That(Game.Space(Host.id, 1), Is.EqualTo(empty));
        }

        [Test]
        public void DeliveryWaitsForTwoAdjacentSpacesInTheBuyersBag()
        {
            var guest = Game.Join("B");
            for (int row = 0; row < 4; ++row)
                for (int col = 0; col < 9; col += 2)
                {
                    var item = Purchase(Host, Crate);
                    Assert.That(Game.Move(Host, item, row * 9 + col), Is.Null);
                }

            Assert.That(Game.Space(Host.id, 1), Is.EqualTo(1));
            Reject(() => Game.Buy(Host, Closet, false));
            var parcel = Purchase(Host, Closet, true);
            Reject(() => Game.Take(guest, parcel));
            Reject(() => Game.Take(Host, parcel));
            Reject(() => Game.Place(Host, parcel, Floor, 0, 0));
            int balance = Host.cash;
            Assert.That(Game.Move(Host, Game.At(Host.id, 2), 5), Is.Null);
            Assert.That(Game.Take(Host, parcel), Is.Null);
            Assert.That(Game.At(Host.id, 1), Is.SameAs(parcel));
            Assert.That(Game.At(Host.id, 2), Is.SameAs(parcel));
            Assert.That(Host.cash, Is.EqualTo(balance));
            Reject(() => Game.Take(Host, parcel));
            Reject(() => Game.Move(guest, parcel, 0));
            Reject(() => Game.Place(guest, parcel, Floor, 0, 0));
            Assert.That(Game.Valid(), Is.True);
        }

        [Test]
        public void SharedTableCanBeEmptiedOnceAndOnlyByAnAuthorisedMember()
        {
            var b = Game.Join("B");
            var c = Game.Join("C");
            int total = Host.cash;
            foreach (int amount in new[] { 0, total + 1, -1, int.MinValue, int.MaxValue })
                Reject(() => Game.Transfer(Host, amount));
            Assert.That(Game.Transfer(Host, total), Is.Null);
            Assert.That(Game.Transfer(b, -total), Is.Null);
            Reject(() => Game.Transfer(c, -total));
            b.Toggle(Member.Funds);
            Assert.That(Game.Transfer(b, total), Is.Null);
            Reject(() => Game.Transfer(b, -1));
            Assert.That(Game.Transfer(c, -total), Is.Null);
            Assert.That(c.cash, Is.EqualTo(total));
            Assert.That(Host.cash + b.cash + Game.table, Is.Zero);
            Assert.That(Game.Valid(), Is.True);
        }

        [TestCase(World.MaxFunds, 1, 1)]
        [TestCase(1, World.MaxFunds, -1)]
        public void TransferCannotExceedTheSaveLimit(int table, int wallet, int amount)
        {
            Game.table = table;
            Host.cash = wallet;
            Assert.That(Game.Valid(), Is.True);
            Reject(() => Game.Transfer(Host, amount));
        }

        [Test]
        public void PurchaseCannotExhaustTheSavedIdRange()
        {
            Game.next = World.MaxSequence - 1;
            Purchase(Host, Crate);
            Assert.That(Game.next, Is.EqualTo(World.MaxSequence));
            Assert.That(Game.Valid(), Is.True);
            Reject(() => Game.Buy(Host, Crate, false));
            Reject(() => Game.Buy(Host, Crate, true));
        }

        [Test]
        public void RejectOverlappingSlotsOrAnUnknownHolderWhenLoading()
        {
            var closet = Purchase(Host, Closet);
            var crate = Purchase(Host, Crate);
            crate.slot = closet.slot + 1;
            Assert.That(Game.Valid(), Is.False);
            crate.holder = "B";
            Assert.That(Game.Valid(), Is.False);
            Game.Join("B");
            Assert.That(Game.Valid(), Is.True, "Slots are personal to each member");
        }
    }
}
