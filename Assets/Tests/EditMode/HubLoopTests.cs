using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using EternalEchoes.Story;
using EternalEchoes.UI;

namespace EternalEchoes.Tests.EditMode
{
    public class HubLoopTests
    {
        [Test]
        public void LastHavenHub_HasDialogueUI_QuestBanner_TouchHUD_AndPortalTrigger()
        {
            var scene = EditorSceneManager.OpenScene("Assets/Scenes/LastHavenHub.unity", OpenSceneMode.Single);
            Assert.IsTrue(scene.IsValid());

            Assert.NotNull(Object.FindFirstObjectByType<DialogueUIView>(), "Hub should have DialogueUIView.");
            Assert.NotNull(Object.FindFirstObjectByType<QuestObjectiveBannerUI>(), "Hub should have QuestObjectiveBannerUI.");
            Assert.NotNull(GameObject.Find("PlayerHUDCanvas"), "Hub should have touch controls HUD.");

            var portal = GameObject.Find("ExpeditionPortal");
            Assert.NotNull(portal);
            var trigger = portal.GetComponent<ExpeditionPortalTrigger>();
            Assert.NotNull(trigger, "ExpeditionPortal should have ExpeditionPortalTrigger.");
            Assert.AreEqual("GameScene", trigger.TargetSceneName);

            var col = portal.GetComponent<CircleCollider2D>();
            Assert.NotNull(col);
            Assert.IsTrue(col.isTrigger);
            Assert.AreEqual(1f, col.radius, 0.001f);
        }

        [Test]
        public void QuestObjectiveBannerUI_UpdatesTextWhenQuestStageAdvances()
        {
            var go = new GameObject("QuestBannerTest");
            var tracker = go.AddComponent<StoryStateTracker>();
            var title = new GameObject("Title").AddComponent<Text>();
            var obj = new GameObject("Obj").AddComponent<Text>();
            var banner = go.AddComponent<QuestObjectiveBannerUI>();
            var quest = ScriptableObject.CreateInstance<QuestDefinitionSO>();
            quest.Configure("q_test", "Fallen Crown", new List<string> { "Step 0", "Step 1" });

            try
            {
                banner.Configure(tracker, quest, title, obj);
                Assert.AreEqual("Fallen Crown", title.text);
                Assert.AreEqual("Step 0", obj.text);

                tracker.AdvanceQuest("q_test", 1);
                banner.Refresh();
                Assert.AreEqual("Step 1", obj.text);
            }
            finally
            {
                Object.DestroyImmediate(quest);
                Object.DestroyImmediate(go);
                Object.DestroyImmediate(title.gameObject);
                Object.DestroyImmediate(obj.gameObject);
            }
        }
    }
}
