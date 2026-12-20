using System;
using NUnit.Framework;
using UnityEngine;

namespace Porto.Tests
{
    // Each test owns its world. Reloading here exercises the data model without opening a save slot.
    public abstract class WorldFixture
    {
        protected const int Rack = 0, Crate = 1, Chair = 2, Closet = 4;
        protected static readonly Vector3 Floor = new Vector3(-3.25f, 0, -10);
        protected World Game;
        protected Member Host => Game.Person("A");

        [SetUp]
        public void NewWorld()
        {
            Game = new World { title = "La jetée" };
            Game.Join("A").cash = 500; // Test budget, independent of the provisional starting balance.
        }

        protected Furnishing Purchase(Member buyer, int kind, bool delivery = false)
        {
            int id = Game.next;
            Assert.That(Game.Buy(buyer, kind, delivery), Is.Null);
            var item = Game.items.Find(i => i.id == id);
            Assert.That(item, Is.Not.Null);
            return item;
        }

        protected void Reject(Func<string> action)
        {
            string before = JsonUtility.ToJson(Game);
            Assert.That(action(), Is.Not.Null.And.Not.Empty, "Expected a refusal");
            Assert.That(JsonUtility.ToJson(Game), Is.EqualTo(before), "A refused action mutated the world");
        }

        protected void Reload()
        {
            Assert.That(Game.Valid(), Is.True, "Invalid model before serialisation");
            Game = JsonUtility.FromJson<World>(JsonUtility.ToJson(Game));
            Assert.That(Game.Valid(), Is.True, "Invalid model after deserialisation");
        }
    }
}
