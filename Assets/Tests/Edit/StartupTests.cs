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

        [TestCase("Ceu")]
        [TestCase("Enseigne")]
        public void SceneUsesOriginalShaders(string name)
        {
            Assert.That(Resources.Load<Shader>(name),Is.Not.Null);
        }

        [Test] public void PortableSavesStayRecoverable()
        {
            Assert.That(StorageChecks.Run(),Is.GreaterThanOrEqualTo(30));
        }
    }
}
