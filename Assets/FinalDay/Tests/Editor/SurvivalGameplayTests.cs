using System.Collections;
using FinalDay.Editor;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;

namespace FinalDay.Tests
{
    public sealed class SurvivalGameplayTests
    {
        GameInputTestScope inputScope;
        [TearDown] public void RestoreInput() { inputScope?.Dispose(); inputScope=null; }
        [Test]
        public void RemovingItemsIsAtomicAndFreesSlots()
        {
            var go=new GameObject("Test inventory");
            try
            {
                var bag=go.AddComponent<Backpack>();
                bag.TryAdd("medkit","Botiquín",3,2,ItemRarity.Uncommon);
                Assert.IsFalse(bag.TryRemove("medkit",4));
                Assert.AreEqual(3,bag.Count("medkit"));
                Assert.IsTrue(bag.TryRemove("medkit",3));
                Assert.AreEqual(0,bag.Stacks.Count);
            }
            finally { Object.DestroyImmediate(go); }
        }

        [Test]
        public void DeadActorsCannotHealOrDieTwice()
        {
            var go=new GameObject("Health test");
            try
            {
                var health=go.AddComponent<Vitality>();
                var deaths=0; health.Died+=()=>deaths++;
                health.Damage(1000); health.Damage(1000);
                Assert.AreEqual(1,deaths);
                Assert.IsFalse(health.Heal(50));
                Assert.AreEqual(0,health.Current);
            }
            finally { Object.DestroyImmediate(go); }
        }

        [UnityTest]
        public IEnumerator DemoHasNavigationCombatHealingLootAndVictory()
        {
            EditorSceneManager.OpenScene(SurvivalDemoBuilder.ScenePath);
            yield return new EnterPlayMode();
            inputScope=new GameInputTestScope();
            yield return null; yield return null;
            var session=SurvivalSession.Instance;
            Assert.IsNotNull(session);
            session.progress.CanWrite=false;
            Assert.AreEqual(2,Object.FindObjectsByType<RefugeStation>(FindObjectsSortMode.None).Length);
            Assert.AreEqual(7,session.zombies.Length);
            Assert.IsFalse(session.Started);
            foreach(var zombie in session.zombies) Assert.IsTrue(zombie.GetComponent<NavMeshAgent>().isOnNavMesh);
            var animatedZombie=session.zombies[0];
            var motion=animatedZombie.GetComponentInChildren<ActorMotion>();
            Assert.IsNotNull(motion);
            var armOffset=motion.leftArm.GetComponentInChildren<Renderer>().bounds.center-motion.leftArm.position;
            Assert.Greater(Vector3.Dot(armOffset,animatedZombie.transform.forward),.1f,"The imported arm must reach forward during Play.");
            session.Begin();
            yield return null;
            session.health.Damage(40);
            var medkits=session.backpack.Count("medkit");
            session.UseMedkit();
            Assert.AreEqual(100,session.health.Current);
            Assert.AreEqual(medkits-1,session.backpack.Count("medkit"));

            var zombieTarget=session.zombies[0];
            var agent=zombieTarget.GetComponent<NavMeshAgent>();
            agent.Warp(session.player.transform.position+Vector3.forward*3);
            var mouse=InputSystem.AddDevice<Mouse>();
            var keyboard=InputSystem.AddDevice<Keyboard>();
            yield return null; yield return null;
            var initial=zombieTarget.Health.Current;
            InputSystem.QueueStateEvent(mouse,new MouseState().WithButton(MouseButton.Left));
            yield return null; yield return null;
            InputSystem.QueueStateEvent(mouse,new MouseState());
            yield return null;
            Assert.Less(zombieTarget.Health.Current,initial,"A simulated primary click must hit the zombie in front.");
            Assert.AreEqual(11,session.combat.Magazine);

            // Reload with actual input, then confirm ammunition is conserved.
            InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.R));
            yield return null; yield return null;
            Assert.IsTrue(session.combat.Reloading,"R should start a reload while the editor Test Runner owns focus.");
            InputSystem.QueueStateEvent(keyboard,new KeyboardState());
            // This is an EditMode test that enters Play. Its editor-driven enumerator
            // must wait on the game clock explicitly instead of yielding WaitForSeconds.
            var reloadDeadline=Time.time+1.6f;
            while(Time.time<reloadDeadline) yield return null;
            Assert.IsFalse(session.combat.Reloading);
            Assert.AreEqual(12,session.combat.Magazine);
            Assert.AreEqual(35,session.combat.Reserve);
            InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.Digit3));
            yield return null; yield return null;
            Assert.AreEqual(ViewMode.Tactical,session.view.Mode);
            InputSystem.QueueStateEvent(keyboard,new KeyboardState());
            yield return null;

            var window=Object.FindFirstObjectByType<BreakableWindow>();
            window.Break();
            Assert.IsTrue(window.Broken);
            Assert.IsFalse(window.GetComponent<Collider>().enabled);
            foreach(var pickup in Object.FindObjectsByType<LootPickup>(FindObjectsSortMode.None))
                if(pickup.itemId=="radio") pickup.Use(session.backpack,session.player.transform);
            foreach(var supply in Object.FindObjectsByType<SupplyContainer>(FindObjectsSortMode.None))
                if(supply.itemId=="scrap"||supply.itemId=="bandage") supply.Use(session.backpack,session.player.transform);
            Assert.IsTrue(session.HasSupplies);
            var controller=session.player.GetComponent<CharacterController>();
            controller.enabled=false; session.player.transform.position=session.refuge.position+Vector3.up*.2f; controller.enabled=true;
            var extractionDeadline=Time.realtimeSinceStartup+3;
            while(!session.Won && Time.realtimeSinceStartup<extractionDeadline) yield return null;
            Assert.IsTrue(session.Won);
            Assert.IsFalse(session.IsRunning);
            InputSystem.RemoveDevice(mouse); InputSystem.RemoveDevice(keyboard);
            yield return new ExitPlayMode();
            Assert.AreEqual(1,Time.timeScale);
        }
    }
}
