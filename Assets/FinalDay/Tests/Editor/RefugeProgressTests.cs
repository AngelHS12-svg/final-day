using System;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace FinalDay.Tests
{
    public sealed class RefugeProgressTests
    {
        string directory;
        GameObject actor;
        RefugeStore store;
        [SetUp] public void Prepare()
        {
            directory=Path.Combine(Path.GetTempPath(),"FinalDayProgress-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
            store=new RefugeStore(Path.Combine(directory,"profile.json"));
            actor=new GameObject("Isolated refuge progress test");
        }
        [TearDown] public void Cleanup()
        {
            UnityEngine.Object.DestroyImmediate(actor);
            foreach(var file in Directory.GetFiles(directory)) File.Delete(file);
            foreach(var folder in Directory.GetDirectories(directory)) Directory.Delete(folder);
            Directory.Delete(directory);
        }
        RefugeProgress Progress(RefugeData initial)
        {
            Assert.IsTrue(store.TrySave(initial,out _));
            var service=actor.AddComponent<RefugeProgress>(); service.Initialize(store); return service;
        }

        [Test] public void SaveRoundTripAndCorruptPrimaryRecoversBackup()
        {
            Assert.IsTrue(store.TrySave(new RefugeData {scrap=4},out _));
            Assert.IsTrue(store.TrySave(new RefugeData {scrap=9},out _));
            Assert.IsTrue(store.TryLoad(out var saved,out _)); Assert.AreEqual(9,saved.scrap);
            File.WriteAllText(store.Path,"corrupt save");
            Assert.IsTrue(store.TryLoad(out var recovered,out var notice));
            Assert.AreEqual(4,recovered.scrap); Assert.IsNotEmpty(notice);
        }

        [Test] public void DuplicateExtractionDoesNotCreditSuppliesTwice()
        {
            var progress=Progress(new RefugeData()); var bag=actor.AddComponent<Backpack>();
            bag.TryAdd("scrap","Piezas",4,10,ItemRarity.Common);
            bag.TryAdd("bandage","Vendas",2,10,ItemRarity.Common);
            bag.TryAdd("radio","Radio",1,10,ItemRarity.Rare);
            Assert.IsTrue(progress.RecordExtraction("run-1",bag,3,120,out _));
            Assert.IsTrue(progress.RecordExtraction("run-1",bag,3,120,out _));
            Assert.AreEqual(1,progress.Data.expeditions); Assert.AreEqual(4,progress.Data.scrap);
            Assert.AreEqual(3,progress.Data.kills); Assert.AreEqual(120,progress.Data.bestSeconds);
            Assert.IsTrue(store.TryLoad(out var loaded,out _)); Assert.AreEqual(1,loaded.radios);
        }

        [Test] public void CraftAndWithdrawConserveStoredResources()
        {
            var progress=Progress(new RefugeData {scrap=4,bandages=2});
            progress.CraftMedkit();
            Assert.AreEqual(2,progress.Data.scrap); Assert.AreEqual(0,progress.Data.bandages);
            Assert.AreEqual(1,progress.Data.medkits);
            var bag=actor.AddComponent<Backpack>(); progress.TakeMedkit(bag);
            Assert.AreEqual(1,bag.Count("medkit")); Assert.AreEqual(0,progress.Data.medkits);
            Assert.IsTrue(store.TryLoad(out var loaded,out _)); Assert.AreEqual(0,loaded.medkits);
        }

        [Test] public void FullBackpackDoesNotWithdrawStoredMedkit()
        {
            var progress=Progress(new RefugeData {medkits=1}); var bag=actor.AddComponent<Backpack>();
            for(var i=0;i<8;i++) bag.TryAdd("item-"+i,"Test item",1,1,ItemRarity.Common);
            progress.TakeMedkit(bag);
            Assert.AreEqual(1,progress.Data.medkits); Assert.AreEqual(0,bag.Count("medkit"));
        }

        [Test] public void ReadOnlySessionDoesNotConsumeMaterialsOrAddLoot()
        {
            var progress=Progress(new RefugeData {scrap=2,bandages=2,medkits=1}); progress.CanWrite=false;
            progress.CraftMedkit(); var bag=actor.AddComponent<Backpack>(); progress.TakeMedkit(bag);
            Assert.AreEqual(2,progress.Data.scrap); Assert.AreEqual(2,progress.Data.bandages);
            Assert.AreEqual(1,progress.Data.medkits); Assert.AreEqual(0,bag.Count("medkit"));
            Assert.IsTrue(store.TryLoad(out var loaded,out _)); Assert.AreEqual(2,loaded.scrap);
        }

        [Test] public void CorruptAndUnversionedSavesArePreserved()
        {
            File.WriteAllText(store.Path,"{}");
            var progress=actor.AddComponent<RefugeProgress>(); progress.Initialize(store);
            var bag=actor.AddComponent<Backpack>(); bag.TryAdd("scrap","Piezas",4,10,ItemRarity.Common);
            Assert.IsFalse(progress.RecordExtraction("run",bag,0,10,out _));
            Assert.AreEqual("{}",File.ReadAllText(store.Path));
        }

        [Test] public void FailedDiskWriteRollsBackBackpackWithdrawal()
        {
            var blocked=Path.Combine(directory,"blocked"); Directory.CreateDirectory(blocked);
            var progress=actor.AddComponent<RefugeProgress>(); progress.Initialize(new RefugeStore(blocked));
            progress.Data.medkits=1;
            var bag=actor.AddComponent<Backpack>();
            LogAssert.Expect(LogType.Warning,new System.Text.RegularExpressions.Regex("Final Day save write:"));
            progress.TakeMedkit(bag);
            Assert.AreEqual(0,bag.Count("medkit")); Assert.AreEqual(1,progress.Data.medkits);
            Assert.IsTrue(Directory.Exists(blocked));
        }

        [Test] public void BlenderPrefabsHaveMetreScaleMaterialsAndArticulation()
        {
            foreach(var name in FinalDay.Editor.BlenderModelImporter.Assets)
            {
                var prefab=Resources.Load<GameObject>("FinalDay/Models/"+name);
                Assert.IsNotNull(prefab,name);
                var renderers=prefab.GetComponentsInChildren<Renderer>(true);
                Assert.IsNotEmpty(renderers,name);
                Assert.IsTrue(renderers.All(r=>r.sharedMaterials.All(m=>m!=null&&m.shader.name=="Universal Render Pipeline/Lit")),name);
                Assert.IsEmpty(prefab.GetComponentsInChildren<Collider>(true),"Physics must stay on the gameplay root: "+name);
                var motion=prefab.GetComponent<ActorMotion>();
                if(motion==null) continue;
                Assert.IsNotNull(motion.head,name); Assert.IsNotNull(motion.leftLeg,name); Assert.IsNotNull(motion.rightArm,name);
                var head=prefab.transform.InverseTransformPoint(motion.head.position);
                Assert.That(head.y,Is.InRange(1.4f,1.9f),"FBX up-axis or units are wrong: "+name);
                var leg=motion.leftLeg.position-prefab.transform.position;
                Assert.Less(leg.x,0,name); Assert.That(leg.y,Is.InRange(.6f,.9f),name);
                var bounds=renderers[0].bounds; foreach(var renderer in renderers.Skip(1)) bounds.Encapsulate(renderer.bounds);
                Assert.Less(bounds.size.z,1f,name); Assert.Greater(bounds.min.y,-.08f,name);
            }
        }
    }
}
