using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Porto.Tests
{
    public sealed class StartupTests
    {
        [Test]
        public void LaunchSceneKeepsItsOnlyController()
        {
            const string path="Assets/Scenes/Quai.unity";
            Assert.That(EditorBuildSettings.scenes.First(s=>s.enabled).path,Is.EqualTo(path));
            var preview=EditorSceneManager.OpenPreviewScene(path);
            try
            {
                var roots=preview.GetRootGameObjects();
                var players=roots.SelectMany(g=>g.GetComponentsInChildren<Rua>(true)).ToList();
                Assert.That(players.Count,Is.EqualTo(1));
                Assert.That(players[0].enabled,Is.True);
                Assert.That(players[0].gameObject.activeSelf,Is.True);
                foreach(var obj in roots)Assert.That(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(obj),Is.Zero);
            }
            finally {EditorSceneManager.ClosePreviewScene(preview);}
        }

        [TestCase("Solid")]
        [TestCase("Glass")]
        [TestCase("Glow")]
        public void SceneUsesAvailableMaterials(string name)
        {
            var material=Resources.Load<Material>(name);
            Assert.That(material,Is.Not.Null);
            Assert.That(material.shader.name,Is.EqualTo("Universal Render Pipeline/Lit"));
            if(name=="Glow")Assert.That(material.IsKeywordEnabled("_EMISSION"),Is.True);
            if(name=="Glass")Assert.That(material.renderQueue,Is.EqualTo((int)RenderQueue.Transparent));
        }

        [TestCase("Regular")]
        [TestCase("Bold")]
        public void CourierPrimeIsIncludedAndSupportsFrench(string weight)
        {
            var font=Resources.Load<Font>("Fonts/CourierPrime-"+weight);
            Assert.That(font,Is.Not.Null);
            foreach(char letter in "Ééèêçàœ")Assert.That(font.HasCharacter(letter),Is.True);
        }

        [TestCase("MenuVeil")]
        [TestCase("RuaCash")]
        [TestCase("Ceu")]
        [TestCase("Enseigne")]
        [TestCase("MarketMask")]
        public void SceneUsesOriginalShaders(string name)
        {
            Assert.That(Resources.Load<Shader>(name),Is.Not.Null);
        }

        [Test]
        public void QuickPurchasesOnlyBlockRepeatingTheSameOrder()
        {
            var guard=new PurchaseGuard();
            Assert.That(guard.Repeats(0,0,0f),Is.False);
            guard.Remember(0,0,3f);
            Assert.That(guard.Repeats(0,0,3.15f),Is.True);
            Assert.That(guard.Repeats(1,0,3.15f),Is.False);
            Assert.That(guard.Repeats(0,1,3.15f),Is.False);
            Assert.That(guard.Repeats(0,0,3.5f),Is.False);
        }

        [Test]
        public void StoreKeepsTheOriginalSquareSilhouette()
        {
            var source=Resources.Load<Texture2D>("FMarket");
            Assert.That(source,Is.Not.Null);
            Assert.That(source.width,Is.EqualTo(source.height));
            Assert.That(source.width,Is.GreaterThanOrEqualTo(1024));
        }

        [Test] public void PortableSavesStayRecoverable()
        {
            Assert.That(StorageChecks.Run(),Is.GreaterThanOrEqualTo(30));
        }
    }
}
