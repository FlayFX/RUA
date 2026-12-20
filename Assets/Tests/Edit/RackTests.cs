using NUnit.Framework;
using UnityEngine;

namespace Porto.Tests
{
    public sealed class RackTests : WorldFixture
    {
        Furnishing FullRack()
        {
            var rack=Purchase(Host,Rack);
            Assert.That(Game.Place(Host,rack,Floor,0,0),Is.Null);
            for(int j=0;j<8;j++)
            {
                var offset=new Vector3(j%2==0?-.31f:.31f,.18f+.52f*(j/2),0);
                Assert.That(Game.Place(Host,Purchase(Host,Crate),Floor+offset,0,rack.id),Is.Null);
            }
            return rack;
        }
        [Test]
        public void RotationKeepsAllEightCratesOnTheirOwnShelf()
        {
            var rack=FullRack();
            int cash=Host.cash;
            var target=Floor+Vector3.forward;
            for(int k=0;k<96;k++)
                Assert.That(Game.MoveRack(Host,rack,k%2==0?Floor:target,k%24*15),Is.Null);
            Reload();Reload();
            Assert.That(Host.cash,Is.EqualTo(cash));
            Assert.That(Game.items.Count,Is.EqualTo(9));
            Assert.That(Game.items[0].pos,Is.EqualTo(target));
            for(int j=0;j<8;j++)
            {
                var box=Game.items[j+1];
                var offset=new Vector3(j%2==0?-.31f:.31f,.18f+.52f*(j/2),0);
                Assert.That(box.support,Is.EqualTo(Game.items[0].id));
                Assert.That(Vector3.Distance(box.pos,target+Quaternion.Euler(0,345,0)*offset),Is.LessThan(.001f));
            }
        }
        [Test]
        public void RejectedMovesDoNotSeparateOrDuplicateCrates()
        {
            var rack=FullRack();
            var other=Game.Join("B");other.Toggle(Member.Furniture);
            var target=Floor+Vector3.forward*2;
            Reject(()=>Game.MoveRack(other,rack,target,0));
            Reject(()=>Game.MoveRack(Host,rack,Vector3.zero,0));
            Reject(()=>Game.MoveRack(Host,rack,target,float.NaN));
            Assert.That(Game.Place(Host,Purchase(Host,Chair),target,0,0),Is.Null);
            Reject(()=>Game.MoveRack(Host,rack,target,45));
            Reject(()=>Game.MoveRack(Host,Game.items[1],Floor,0));
            Reload();
        }
    }
}
