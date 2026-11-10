using System.Collections;
using FinalDay.Editor;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;

namespace FinalDay.Tests
{
    public sealed class RuntimeSmokeTests
    {
        GameInputTestScope inputScope;
        [TearDown] public void RestoreInput() { inputScope?.Dispose(); inputScope=null; }
        [UnityTest]
        public IEnumerator ExpeditionStartsMovesSwitchesViewsAndCompletes()
        {
            EditorSceneManager.OpenScene(PrototypeSceneBuilder.ScenePath);
            yield return new EnterPlayMode();
            inputScope=new GameInputTestScope();
            yield return null;
            yield return null;
            var session = Object.FindFirstObjectByType<ExplorationSession>();
            Assert.IsNotNull(session);
            Assert.IsNotNull(session.view.ViewCamera);
            Assert.AreEqual(ViewMode.FirstPerson, session.view.Mode);
            Assert.IsFalse(session.view.body.enabled);
            Assert.IsFalse(session.view.TorchOn);
            Assert.IsNotNull(Object.FindFirstObjectByType<PrototypeHud>());

            var keyboard = InputSystem.AddDevice<Keyboard>();
            var mouse = InputSystem.AddDevice<Mouse>();
            mouse.MakeCurrent();
            InputSystem.QueueStateEvent(mouse,new MouseState());
            yield return null;
            var start = session.player.transform.position;
            var forward=Quaternion.Euler(0,session.view.Yaw,0)*Vector3.forward;
            var walkUntil=Time.time+1.5f;
            while(Time.time<walkUntil && Vector3.Dot(session.player.transform.position-start,forward)<=.25f)
            {
                keyboard.MakeCurrent();
                mouse.MakeCurrent();
                InputSystem.QueueStateEvent(mouse,new MouseState());
                InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.W));
                yield return null;
            }
            InputSystem.QueueStateEvent(keyboard, new KeyboardState());
            yield return null;
            Assert.Greater(Vector3.Dot(session.player.transform.position-start,forward),.25f,"W should move forward relative to the camera.");
            Assert.Greater(session.player.transform.position.y, -.2f, "Player should stay above the ground.");

            InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.F));
            yield return null;
            yield return null;
            Assert.IsTrue(session.view.TorchOn);
            InputSystem.QueueStateEvent(keyboard, new KeyboardState());
            yield return null;

            foreach (var mode in new[] { ViewMode.ThirdPerson, ViewMode.Tactical, ViewMode.FirstPerson })
            {
                var key = mode == ViewMode.ThirdPerson ? Key.Digit2 : mode == ViewMode.Tactical ? Key.Digit3 : Key.Digit1;
                InputSystem.QueueStateEvent(keyboard, new KeyboardState(key));
                yield return null;
                yield return null;
                Assert.AreEqual(mode, session.view.Mode);
                Assert.AreEqual(mode != ViewMode.FirstPerson, session.view.body.enabled);
                InputSystem.QueueStateEvent(keyboard, new KeyboardState());
                yield return null;
            }

            InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.I));
            yield return null;
            yield return null;
            Assert.IsTrue(session.InventoryOpen);
            Assert.IsTrue(session.player.ControlsBlocked);
            InputSystem.QueueStateEvent(keyboard, new KeyboardState());
            yield return null;
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.I));
            yield return null;
            yield return null;
            Assert.IsFalse(session.InventoryOpen);
            InputSystem.QueueStateEvent(keyboard, new KeyboardState());
            yield return null;

            var pickups = Object.FindObjectsByType<LootPickup>(FindObjectsSortMode.None);
            foreach (var pickup in pickups)
                if (pickup.itemId == "house-key" || pickup.itemId == "scrap" || pickup.itemId == "bandage")
                    pickup.Use(session.backpack, session.player.transform);
            var door = Object.FindFirstObjectByType<HouseDoor>();
            door.Use(session.backpack, session.player.transform);
            Assert.IsTrue(door.IsOpen);

            var controller = session.player.GetComponent<CharacterController>();
            controller.enabled = false;
            session.player.transform.position = session.refuge.position + Vector3.up * .15f;
            controller.enabled = true;
            yield return null;
            yield return null;
            Assert.IsTrue(session.Complete, "Returning with all required supplies should finish the expedition.");
            InputSystem.RemoveDevice(keyboard);
            InputSystem.RemoveDevice(mouse);
            yield return new ExitPlayMode();
        }
    }
}
