using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace FinalDay.Tests
{
    public sealed class ExplorationTests
    {
        readonly List<GameObject> objects = new List<GameObject>();

        GameObject Create(string name)
        {
            var go = new GameObject(name);
            objects.Add(go);
            return go;
        }

        [TearDown]
        public void Cleanup()
        {
            foreach (var go in objects) if (go != null) Object.DestroyImmediate(go);
            objects.Clear();
        }

        [Test]
        public void PickupTooLargeLeavesBackpackUnchanged()
        {
            var bag = Create("Bag").AddComponent<Backpack>();
            Assert.IsFalse(bag.TryAdd("scrap", "Piezas", 81, 10, ItemRarity.Common));
            Assert.AreEqual(0, bag.Stacks.Count);
            Assert.AreEqual(0, bag.Count("scrap"));
        }

        [Test]
        public void FailedPickupDoesNotPartiallyFillExistingStack()
        {
            var bag = Create("Bag").AddComponent<Backpack>();
            Assert.IsTrue(bag.TryAdd("scrap", "Piezas", 9, 10, ItemRarity.Common));
            for (var i = 0; i < 7; i++)
                Assert.IsTrue(bag.TryAdd("key-" + i, "Llave", 1, 1, ItemRarity.Uncommon));
            Assert.IsFalse(bag.TryAdd("scrap", "Piezas", 2, 10, ItemRarity.Common));
            Assert.AreEqual(9, bag.Count("scrap"));
            Assert.IsTrue(bag.TryAdd("scrap", "Piezas", 1, 10, ItemRarity.Common));
            Assert.AreEqual(10, bag.Count("scrap"));
        }

        [Test]
        public void StackOverflowUsesAnotherSlotWithoutLosingItems()
        {
            var bag = Create("Bag").AddComponent<Backpack>();
            Assert.IsTrue(bag.TryAdd("scrap", "Piezas", 23, 10, ItemRarity.Common));
            Assert.AreEqual(3, bag.Stacks.Count);
            Assert.AreEqual(23, bag.Count("scrap"));
        }

        [Test]
        public void FailedLootPickupStaysInWorld()
        {
            var bag = Create("Bag").AddComponent<Backpack>();
            for (var i = 0; i < bag.Capacity; i++)
                Assert.IsTrue(bag.TryAdd("tool-" + i, "Herramienta", 1, 1, ItemRarity.Common));
            var pickup = Create("Pickup").AddComponent<LootPickup>();
            pickup.Use(bag, bag.transform);
            Assert.IsTrue(pickup.gameObject.activeSelf);
            Assert.AreEqual(0, bag.Count(pickup.itemId));
        }

        [Test]
        public void PickupCannotBeCollectedTwice()
        {
            var bag = Create("Bag").AddComponent<Backpack>();
            var pickup = Create("Pickup").AddComponent<LootPickup>();
            pickup.Use(bag, bag.transform);
            pickup.Use(bag, bag.transform);
            Assert.AreEqual(1, bag.Count(pickup.itemId));
            Assert.IsFalse(pickup.gameObject.activeSelf);
        }

        [Test]
        public void LockedDoorNeedsKeyAndKeepsKeyAfterOpening()
        {
            var bag = Create("Bag").AddComponent<Backpack>();
            var hinge = Create("Hinge");
            hinge.transform.position = Vector3.up * 100;
            var panel = Create("Door");
            panel.transform.SetParent(hinge.transform, false);
            var door = panel.AddComponent<HouseDoor>();
            door.hinge = hinge.transform;
            door.doorCollider = panel.AddComponent<BoxCollider>();
            door.Use(bag, bag.transform);
            Assert.IsFalse(door.IsOpen);
            bag.TryAdd("house-key", "Llave", 1, 1, ItemRarity.Uncommon);
            door.Use(bag, bag.transform);
            Assert.IsTrue(door.IsOpen);
            Assert.AreEqual(1, bag.Count("house-key"));
        }

        [Test]
        public void WallBlocksInteractionEvenWhenTargetIsInRange()
        {
            var eye = new Vector3(100, 100, 100);
            var point = eye + Vector3.forward * 2;
            Assert.IsTrue(ExplorationSession.CanReach(eye, point, 2.5f));
            var wall = Create("Wall");
            wall.transform.position = eye + Vector3.forward;
            wall.AddComponent<BoxCollider>();
            Physics.SyncTransforms();
            Assert.IsFalse(ExplorationSession.CanReach(eye, point, 2.5f));
        }

        [Test]
        public void TacticalCameraDoesNotIncreaseInteractionRange()
        {
            Assert.IsFalse(ExplorationSession.CanReach(Vector3.up * 100,
                Vector3.up * 100 + Vector3.forward * 4, 2.5f));
        }
    }
}
