using System;
using System.Collections;
using System.IO;
using System.Text.RegularExpressions;
using FinalDay.Editor;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace FinalDay.Tests
{
    public sealed class ReleaseFlowTests
    {
        GameInputTestScope input;
        string blockedPath;

        [TearDown]
        public void Cleanup()
        {
            input?.Dispose(); input = null;
            if (blockedPath == null) return;
            if (File.Exists(blockedPath + ".tmp")) File.Delete(blockedPath + ".tmp");
            if (Directory.Exists(blockedPath)) Directory.Delete(blockedPath);
        }

        [Test]
        public void AmmunitionTransferCannotOverflowAndRetainsExcessInBackpack()
        {
            var actor = new GameObject("Ammo conservation");
            try
            {
                var bag = actor.AddComponent<Backpack>();
                var combat = actor.AddComponent<PlayerCombat>();
                combat.AddAmmo(int.MaxValue);
                Assert.AreEqual(120, combat.Reserve);
                bag.TryAdd("ammo", "Munición", 24, 60, ItemRarity.Common);
                var transfer = Mathf.Min(bag.Count("ammo"), combat.ReserveSpace);
                Assert.AreEqual(0, transfer);
                Assert.AreEqual(24, bag.Count("ammo"));
                combat.AddAmmo(-50);
                Assert.AreEqual(120, combat.Reserve);
            }
            finally { Object.DestroyImmediate(actor); }
        }

        [Test]
        public void OriginalMusicLoopsWithoutInvalidSamplesOrClipping()
        {
            var samples = OriginalSoundtrack.Compose();
            Assert.AreEqual(OriginalSoundtrack.Seconds * OriginalSoundtrack.SampleRate, samples.Length);
            double energy = 0;
            foreach (var sample in samples)
            {
                Assert.IsFalse(float.IsNaN(sample) || float.IsInfinity(sample));
                Assert.LessOrEqual(Mathf.Abs(sample), 1);
                energy += sample * sample;
            }
            Assert.Greater(energy / samples.Length, .001);
            Assert.Less(Mathf.Abs(samples[0] - samples[samples.Length - 1]), .001);
            Assert.AreEqual(0, GameAudio.ValidVolume(float.NaN));
            Assert.AreEqual(0, GameAudio.ValidVolume(-1));
            Assert.AreEqual(1, GameAudio.ValidVolume(2));
        }

        [UnityTest]
        public IEnumerator StatesBlockInvalidActionsAndFailedExtractionPreservesCargo()
        {
            EditorSceneManager.OpenScene(SurvivalDemoBuilder.ScenePath);
            yield return new EnterPlayMode();
            input = new GameInputTestScope();
            yield return null; yield return null;
            var session = SurvivalSession.Instance;
            session.progress.CanWrite = false;
            foreach (var zombie in session.zombies) zombie.enabled = false;
            Assert.AreEqual(ExpeditionState.Title, session.State);
            session.Resume(); session.ToggleInventory();
            Assert.AreEqual(ExpeditionState.Title, session.State);
            session.Begin();
            Assert.IsTrue(session.IsRunning);
            session.Pause();
            var medkits = session.backpack.Count("medkit");
            session.UseMedkit(); session.ToggleInventory(); session.Begin();
            Assert.AreEqual(ExpeditionState.Paused, session.State);
            Assert.AreEqual(medkits, session.backpack.Count("medkit"));
            Assert.IsTrue(session.player.ControlsBlocked);
            Assert.AreEqual(0, Time.timeScale);
            session.Resume(); session.ToggleInventory();
            Assert.AreEqual(ExpeditionState.Inventory, session.State);
            session.ToggleInventory();
            Assert.IsTrue(session.IsRunning);

            var prop = GameObject.CreatePrimitive(PrimitiveType.Cube);
            prop.transform.position = session.refuge.position + Vector3.up;
            prop.AddComponent<Rigidbody>().isKinematic = true;
            var until = Time.realtimeSinceStartup + .08f;
            while (Time.realtimeSinceStartup < until) yield return null;
            Assert.IsFalse(session.extractionZone.ContainsPlayer, "Other colliders must not count as the player.");
            Object.Destroy(prop);
            var controller = session.player.GetComponent<CharacterController>();
            controller.enabled = false;
            session.player.transform.position = session.refuge.position + Vector3.up * .2f;
            controller.enabled = true;
            Physics.SyncTransforms();
            until = Time.realtimeSinceStartup + 3;
            while (!session.extractionZone.ContainsPlayer && Time.realtimeSinceStartup < until) yield return null;
            Assert.IsTrue(session.extractionZone.ContainsPlayer, "The real player must enter the physics trigger.");
            Assert.IsFalse(session.Won, "Entering without supplies cannot win.");
            session.Pause();
            session.backpack.TryAdd("scrap", "Piezas", 4, 10, ItemRarity.Common);
            session.backpack.TryAdd("bandage", "Vendas", 2, 10, ItemRarity.Common);
            session.backpack.TryAdd("radio", "Radio", 1, 10, ItemRarity.Rare);
            Assert.IsFalse(session.TryCompleteExpedition(), "No extraction while paused.");
            blockedPath = Path.Combine(Path.GetTempPath(), "FinalDayBlocked-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(blockedPath);
            session.progress.Initialize(new RefugeStore(blockedPath));
            session.progress.CanWrite = true;
            session.Resume();
            LogAssert.Expect(LogType.Warning, new Regex("Final Day save write:"));
            Assert.IsFalse(session.TryCompleteExpedition());
            Assert.AreEqual(ExpeditionState.Playing, session.State);
            Assert.AreEqual(4, session.backpack.Count("scrap"));
            Assert.AreEqual(0, session.progress.Data.expeditions);
            Assert.IsNotEmpty(session.ProgressNotice);
            session.health.Damage(1000);
            Assert.AreEqual(ExpeditionState.Defeat, session.State);
            session.Resume(); session.Begin(); session.ToggleInventory();
            Assert.AreEqual(ExpeditionState.Defeat, session.State);
            yield return new ExitPlayMode();
            Assert.AreEqual(1, Time.timeScale);
        }
    }
}
