using NUnit.Framework;

namespace Porto.Tests
{
    public sealed class SessionTests : WorldFixture
    {
        [TestCase(1, 1)]
        [TestCase(2, 2)]
        [TestCase(3, 2)]
        [TestCase(4, 2)]
        public void ReverseRejoinPreservesEachMembersPropertyAndTheCommonBalance(int count, int quorum)
        {
            Game.unlocked = true;
            Game.org = "Les marées";
            int budget = Host.cash;
            Assert.That(Game.Transfer(Host, budget), Is.Null);
            var members = new[] { "A", "B", "C", "D" };
            var permissions = new[] { 0, Member.Funds, Member.Furniture, Member.Branding };
            var purchases = new Furnishing[count];
            var looks = new int[count];
            for (int i = 0; i < count; ++i)
            {
                var m = Game.Join(members[i]);
                Assert.That(m.Allows(Member.All), Is.True);
                Assert.That(m.cash, Is.Zero);
                Assert.That(Game.Transfer(m, -(World.Cost[i] + i + 1)), Is.Null);
                purchases[i] = Purchase(m, i);
                m.look = looks[i] = Wardrobe.Cycle(m.look, 0, 1);
                if (i > 0) m.Toggle(permissions[i]);
            }
            Reload();
            Reload();

            int accounted = Game.table;
            for (int i = count - 1; i >= 0; --i)
            {
                var m = Game.Join(members[i]);
                Assert.That(m, Is.SameAs(Game.Person(members[i])));
                Assert.That(m.cash, Is.EqualTo(i + 1));
                Assert.That(m.denied, Is.EqualTo(permissions[i]));
                Assert.That(m.look, Is.EqualTo(looks[i]));
                var own = Game.At(m.id, 0);
                Assert.That(own.id, Is.EqualTo(purchases[i].id));
                Assert.That(own.kind, Is.EqualTo(i));
                accounted += m.cash + World.Cost[own.kind];
            }
            Assert.That(accounted, Is.EqualTo(budget));
            Assert.That(Game.owner, Is.EqualTo("A"));
            Assert.That(Game.org, Is.EqualTo("Les marées"));
            Assert.That(Game.unlocked, Is.True);
            Assert.That(Game.people.Count, Is.EqualTo(count));
            Assert.That(Game.items.Count, Is.EqualTo(count));
            Assert.That(World.Quorum(Game.people.Count), Is.EqualTo(quorum));
        }

        [Test]
        public void TheOwnerMustExistAndEveryIdentityMustBeUnique()
        {
            var guest = Game.Join("B");
            guest.id = Host.id;
            Assert.That(Game.Valid(), Is.False);
            guest.id = "B";
            Game.owner = "C";
            Assert.That(Game.Valid(), Is.False);
        }

        [Test]
        public void RestoringOnePermissionOnALegacyMemberDoesNotRestoreTheOthers()
        {
            var guest = Game.Join("B");
            guest.canManage = false;
            var chair = Purchase(Host, Chair);
            Assert.That(Game.Place(Host, chair, Floor, 0, 0), Is.Null);
            Reject(() => Game.Take(guest, chair));
            guest.Toggle(Member.Furniture);
            Assert.That(Game.Take(guest, chair), Is.Null);
            guest.Toggle(Member.Furniture);
            Reject(() => Game.Place(guest, chair, Floor, 0, 0));
            guest.Toggle(Member.Branding);
            Reload();
            guest = Game.Person("B");
            Assert.That(guest.Allows(Member.Branding), Is.True);
            Assert.That(guest.Allows(Member.Furniture), Is.False);
            Assert.That(guest.Allows(Member.Funds), Is.False);
            guest.Toggle(0);
            Assert.That(guest.Allows(Member.All), Is.True);
            guest.Toggle(0);
            Assert.That(guest.canManage, Is.False);
            Assert.That(Host.Allows(Member.All), Is.True);
        }

        [Test]
        public void WardrobeCyclesBackwardsWithoutChangingOtherCategories()
        {
            int look = Game.Join("B").look;
            for (int category = 0; category < Wardrobe.Categories.Length; ++category)
            {
                int changed = Wardrobe.Cycle(look, category, -1);
                Assert.That(Wardrobe.IsValid(changed), Is.True);
                for (int j = 0; j < Wardrobe.Categories.Length; ++j)
                {
                    int expected = Wardrobe.Index(look, j);
                    if (j == category) expected = (expected + Wardrobe.Count(j) - 1) % Wardrobe.Count(j);
                    Assert.That(Wardrobe.Index(changed, j), Is.EqualTo(expected));
                }
                look = changed;
            }
            Game.Person("B").look = look;
            Reload();
            Assert.That(Game.Join("B").look, Is.EqualTo(look));
        }

        [Test]
        public void EmblemLayersKeepOrderAndOpacityAtTheEditingLimits()
        {
            Game.emblem = 3;
            Game.ink = 4;
            for (int i = 0; i < 8; ++i)
                Game.decals.Add(new Decal { shape = i % 6, tint = i % 7, x = -35 + i * 10, y = 35 - i * 10,
                    scale = i == 0 ? 8 : 60, rotation = 345 - i * 15, fade = i == 0 ? 0 : 90 });
            var expected = Game.decals.ToArray();
            Reload();
            Assert.That(Game.emblem, Is.EqualTo(3));
            Assert.That(Game.ink, Is.EqualTo(4));
            Assert.That(Game.decals, Is.EqualTo(expected));
            Game.decals.Add(expected[0]);
            Assert.That(Game.Valid(), Is.False, "Ninth layer");
            Game.decals.RemoveAt(8);
            var invalid = expected[0];
            invalid.fade = 91;
            Game.decals[0] = invalid;
            Assert.That(Game.Valid(), Is.False, "Opacity below the minimum");
        }

        [Test]
        public void MidnightKeepsTimeRunningAtTheLastSupportedDay()
        {
            Game.day = World.MaxDay;
            Game.minute = 1439;
            Game.Advance(2);
            Reload();
            Assert.That(Game.day, Is.EqualTo(World.MaxDay));
            Assert.That(Game.minute, Is.EqualTo(1));
        }

        [TestCase(419, false, "07:00", 1)]
        [TestCase(1319, true, "22:00", 1)]
        [TestCase(1439, false, "00:00", 2)]
        public void FractionalTimeSurvivesReloadJustBeforeATransition(int minute, bool open, string clock, int day)
        {
            Game.minute = minute + .75f;
            Reload();
            Assert.That(Game.ShopOpen, Is.EqualTo(open));
            Assert.That(Game.Night, Is.EqualTo(!open));
            Game.Advance(.25f);
            Assert.That(Game.Clock, Is.EqualTo(clock));
            Assert.That(Game.day, Is.EqualTo(day));
            Assert.That(Game.ShopOpen, Is.EqualTo(clock == "07:00"));
            Assert.That(Game.Night, Is.EqualTo(clock != "07:00"));
            Game.Advance(2 * 24 * 60);
            Assert.That(Game.day, Is.EqualTo(day + 2));
            Assert.That(Game.Clock, Is.EqualTo(clock));
        }
    }
}
