using NUnit.Framework;
using UnityEngine;

namespace Porto.Tests
{
    public sealed class RenovationTests : WorldFixture
    {
        [Test]
        public void EveryFinishIsIndependentAndTheDefaultIsZero()
        {
            Assert.That(Game.interior, Is.Zero);
            int[] expected = new int[5];
            for(int style=0; style<World.Interiors; style++)
            {
                int assembled=0, n=style;
                for(int part=0; part<expected.Length; part++,n/=5)
                {
                    expected[part]=n%5;
                    assembled=World.ChangeFinish(assembled,part,expected[part]);
                }
                Assert.That(assembled, Is.EqualTo(style));
                for(int part=0; part<expected.Length; part++)
                    if(World.Finish(assembled,part)!=expected[part])Assert.Fail($"Finition {part} du logement {style}");
            }
        }

        [Test]
        public void SharedRenovationRejectsStaleDraftsAndRevokedAccess()
        {
            Game.unlocked=true;
            var member=Game.Join("B");
            Reject(()=>Game.Renovate(member,0,111));
            Game.org="Les Tilleuls";
            Assert.That(Game.Renovate(member,0,111), Is.Null);
            Reject(()=>Game.Renovate(Host,0,200));
            member.Toggle(Member.Furniture);
            Reject(()=>Game.Renovate(member,111,222));
            Reject(()=>Game.Renovate(Host,111,World.Interiors));
            Reject(()=>Game.Renovate(Host,111,-1));
            Assert.That(Game.Renovate(Host,111,World.Interiors-1),Is.Null);
            Reload();
            Assert.That(Game.interior, Is.EqualTo(World.Interiors-1));
            Assert.That(Game.Person("B").Allows(Member.Furniture),Is.False);
            Game.interior=World.Interiors;
            Assert.That(Game.Valid(),Is.False);
        }

        [Test]
        public void DecorItemsUseTheSameInventoryAndKeepTheirReferences()
        {
            int balance=Host.cash;
            for(int kind=World.DecorStart;kind<World.Names.Length;kind++)
            {
                var order=Purchase(Host,kind,true);
                Assert.That(Game.Take(Host,order),Is.Null);
                Vector3 point=new Vector3(-3,0,-7-(kind-World.DecorStart)*1.35f);
                Assert.That(Game.Place(Host,order,point,15,0),Is.Null);
                balance-=World.Cost[kind];
            }
            Reload();
            Assert.That(Host.cash,Is.EqualTo(balance));
            for(int i=0;i<Game.items.Count;i++)
            {
                Assert.That(Game.items[i].kind,Is.EqualTo(World.DecorStart+i));
                Assert.That(Game.Take(Host,Game.items[i]),Is.Null);
                Assert.That(Game.At(Host.id,i).kind,Is.EqualTo(World.DecorStart+i));
            }
            Reload();
            Assert.That(Game.items.Count,Is.EqualTo(5));
        }
    }
}
