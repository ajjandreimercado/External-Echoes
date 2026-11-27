using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using EternalEchoes.Story;

namespace EternalEchoes.Tests.EditMode
{
    public class LastHavenHubTests
    {
        [Test]
        public void LastHavenHubScene_LoadsCleanly_AndElderDialogueWorks()
        {
            var scene = EditorSceneManager.OpenScene("Assets/Scenes/LastHavenHub.unity", OpenSceneMode.Single);
            Assert.IsTrue(scene.IsValid());

            var roots = scene.GetRootGameObjects();
            Assert.IsTrue(roots.Any(g => g.name == "Main Camera"));
            Assert.IsTrue(roots.Any(g => g.name == "Player"));
            Assert.IsTrue(roots.Any(g => g.name == "ExpeditionPortal"));

            var elderGo = roots.FirstOrDefault(g => g.name == "ElderVeylan");
            Assert.NotNull(elderGo);

            var interactable = elderGo.GetComponent<DialogueInteractable>();
            Assert.NotNull(interactable);

            var runner = Object.FindFirstObjectByType<DialogueRunner>();
            Assert.NotNull(runner);

            Assert.IsTrue(interactable.Interact());
            Assert.IsTrue(runner.IsActive);
            Assert.AreEqual("Elder Veylan", runner.CurrentLine.Speaker);
        }
    }
}
