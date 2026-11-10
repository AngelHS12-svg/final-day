using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace FinalDay.Editor
{
    public static class PrototypeSceneBuilder
    {
        public const string ScenePath = "Assets/FinalDay/Scenes/ExplorationPrototype.unity";
        const string MaterialPath = "Assets/FinalDay/Art/PrototypeMaterials";

        [MenuItem("Tools/Final Day/Abrir o crear prototipo de exploración")]
        public static void OpenOrCreate()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if (File.Exists(ScenePath)) { EditorSceneManager.OpenScene(ScenePath); return; }
            CreateScene();
        }

        // Batch entry point. Never replaces an existing authored scene.
        public static void CreateScene()
        {
            if (File.Exists(ScenePath))
            {
                Debug.Log("FINAL_DAY_SCENE_EXISTS: " + ScenePath);
                return;
            }
            Directory.CreateDirectory("Assets/FinalDay/Scenes");
            Directory.CreateDirectory(MaterialPath);
            AssetDatabase.Refresh();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(.14f, .18f, .22f);
            RenderSettings.skybox = null;
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(.035f, .065f, .085f);
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = .018f;

            var ground = Material("Ground", new Color(.14f, .18f, .17f));
            var concrete = Material("Concrete", new Color(.36f, .39f, .35f));
            var wall = Material("Plaster", new Color(.52f, .52f, .43f));
            var wood = Material("Wood", new Color(.27f, .18f, .11f));
            var metal = Material("Metal", new Color(.17f, .23f, .25f));
            var bandage = Material("Bandage", new Color(.88f, .87f, .69f));
            var key = Material("Key", new Color(.95f, .64f, .18f));
            var refugeMaterial = Material("Refuge", new Color(.4f, .65f, .34f));
            var playerMaterial = Material("Survivor", new Color(.28f, .46f, .42f));

            Box("Terreno", new Vector3(0, -.25f, 2), new Vector3(50, .5f, 50), ground);
            Box("Camino", new Vector3(0, .012f, -4), new Vector3(2.7f, .025f, 10), concrete);
            Box("Piso de la casa", new Vector3(0, .05f, 4.5f), new Vector3(10, .1f, 9), concrete);
            Box("Fachada izquierda", new Vector3(-2.95f, 1.6f, 0), new Vector3(4.1f, 3.2f, .25f), wall);
            Box("Fachada derecha", new Vector3(2.95f, 1.6f, 0), new Vector3(4.1f, 3.2f, .25f), wall);
            Box("Dintel", new Vector3(0, 2.98f, 0), new Vector3(1.8f, .44f, .25f), wood);
            Box("Pared oeste", new Vector3(-5, 1.6f, 4.5f), new Vector3(.25f, 3.2f, 9), wall);
            Box("Pared este", new Vector3(5, 1.6f, 4.5f), new Vector3(.25f, 3.2f, 9), wall);
            Box("Pared norte", new Vector3(0, 1.6f, 9), new Vector3(10, 3.2f, .25f), wall);
            Box("División interior", new Vector3(1, 1.6f, 6), new Vector3(5.5f, 3.2f, .2f), wall);
            Box("Mesa exterior", new Vector3(-2.5f, .65f, -1.3f), new Vector3(1.2f, 1.3f, .7f), wood);
            Box("Banco de trabajo", new Vector3(-3.6f, .6f, 3), new Vector3(1.6f, 1.2f, .8f), wood);
            Box("Armario médico", new Vector3(3.6f, .7f, 3.5f), new Vector3(1.1f, 1.4f, .7f), metal);
            Box("Estantería", new Vector3(-3.6f, .8f, 7.8f), new Vector3(1.6f, 1.6f, .6f), wood);

            var hinge = new GameObject("Bisagra de entrada").transform;
            hinge.position = new Vector3(-.9f, .1f, 0);
            var doorObject = Box("Puerta con cerradura", new Vector3(0, 1.4f, 0), new Vector3(1.8f, 2.6f, .16f), wood);
            doorObject.transform.SetParent(hinge, true);
            var door = doorObject.AddComponent<HouseDoor>();
            door.hinge = hinge;
            door.doorCollider = doorObject.GetComponent<BoxCollider>();
            var knob = Box("Manija", new Vector3(.65f, 1.3f, -.15f), new Vector3(.16f, .1f, .12f), key);
            knob.transform.SetParent(doorObject.transform, true);

            Pickup("Llave", new Vector3(-2.5f, 1.38f, -1.3f), new Vector3(.3f, .1f, .16f), key,
                "house-key", "Llave de la casa", 1, 1, ItemRarity.Uncommon);
            Pickup("Piezas", new Vector3(-3.6f, 1.35f, 3), new Vector3(.5f, .3f, .4f), metal,
                "scrap", "Piezas recuperadas", 3, 10, ItemRarity.Common);
            Pickup("Vendas", new Vector3(3.6f, 1.55f, 3.5f), new Vector3(.4f, .3f, .3f), bandage,
                "bandage", "Vendas", 2, 5, ItemRarity.Common);
            Pickup("Radio", new Vector3(-3.6f, 1.8f, 7.8f), new Vector3(.45f, .4f, .25f), metal,
                "radio", "Radio averiada", 1, 1, ItemRarity.Rare);

            var refuge = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            refuge.name = "Punto de regreso al refugio";
            refuge.transform.position = new Vector3(0, .03f, -8);
            refuge.transform.localScale = new Vector3(3, .025f, 3);
            refuge.GetComponent<Renderer>().sharedMaterial = refugeMaterial;
            UnityEngine.Object.DestroyImmediate(refuge.GetComponent<Collider>());
            var marker = new GameObject("Señal del refugio");
            marker.transform.position = new Vector3(-2.5f, 1.6f, -8);
            var sign = marker.AddComponent<TextMesh>();
            sign.text = "REFUGIO\nPUNTO DE REGRESO";
            sign.characterSize = .12f;
            sign.fontSize = 50;
            sign.color = new Color(.78f, .91f, .55f);
            sign.anchor = TextAnchor.MiddleCenter;

            for (var i = 0; i < 12; i++)
            {
                var side = i % 2 == 0 ? -1 : 1;
                Box("Barrera exterior", new Vector3(side * 10, .7f, -7 + i * 1.8f), new Vector3(.4f, 1.4f, 1.2f), wood);
            }
            Light("Luz de luna", LightType.Directional, new Vector3(0, 10, 0), new Color(.58f, .72f, .85f), .65f, 30)
                .transform.rotation = Quaternion.Euler(45, -30, 0);
            Light("Lámpara exterior", LightType.Point, new Vector3(-2.2f, 2.7f, -1.5f), new Color(1, .72f, .35f), 3, 6);
            Light("Luz del refugio", LightType.Point, new Vector3(0, 3, -8), new Color(.6f, 1, .68f), 2, 6);

            var survivor = new GameObject("Superviviente");
            survivor.layer = 2; // Ignore raycasts from this player's interaction and camera.
            survivor.transform.position = new Vector3(0, .15f, -6);
            var controller = survivor.AddComponent<CharacterController>();
            controller.height = 1.8f;
            controller.center = new Vector3(0, .9f, 0);
            controller.radius = .3f;
            controller.stepOffset = .25f;
            survivor.AddComponent<PrototypeInput>();
            var player = survivor.AddComponent<SurvivorController>();
            var backpack = survivor.AddComponent<Backpack>();
            var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.name = "Cuerpo provisional";
            body.layer = 2;
            body.transform.SetParent(survivor.transform, false);
            body.transform.localPosition = new Vector3(0, .9f, 0);
            body.transform.localScale = new Vector3(.55f, .85f, .55f);
            UnityEngine.Object.DestroyImmediate(body.GetComponent<Collider>());
            body.GetComponent<Renderer>().sharedMaterial = playerMaterial;

            var cameraObject = new GameObject("Cámara del jugador");
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = survivor.transform.position + Vector3.up * 1.6f;
            var camera = cameraObject.AddComponent<Camera>();
            camera.nearClipPlane = .05f;
            camera.farClipPlane = 90;
            camera.fieldOfView = 72;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = RenderSettings.fogColor;
            cameraObject.AddComponent<AudioListener>();
            var rig = cameraObject.AddComponent<ViewRig>();
            rig.player = player;
            rig.body = body.GetComponent<Renderer>();
            rig.torch = Light("Linterna", LightType.Spot, camera.transform.position, new Color(1, .94f, .8f), 9, 16);
            rig.torch.spotAngle = 65;
            rig.torch.innerSpotAngle = 32;
            rig.torch.enabled = false;
            var session = new GameObject("Sesión de exploración").AddComponent<ExplorationSession>();
            session.player = player;
            session.backpack = backpack;
            session.view = rig;
            session.refuge = refuge.transform;
            new GameObject("Interfaz del prototipo").AddComponent<PrototypeHud>().session = session;

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log("FINAL_DAY_SCENE_CREATED: " + ScenePath);
        }

        public static void ValidateScene()
        {
            EditorSceneManager.OpenScene(ScenePath);
            var session = UnityEngine.Object.FindFirstObjectByType<ExplorationSession>();
            if (session == null || session.player == null || session.backpack == null || session.view == null || session.refuge == null)
                throw new InvalidOperationException("Prototype has missing references.");
            if (UnityEngine.Object.FindObjectsByType<LootPickup>(FindObjectsSortMode.None).Length != 4)
                throw new InvalidOperationException("Expected four loot objects.");
            Debug.Log("FINAL_DAY_SCENE_VALIDATED");
        }

        static Material Material(string name, Color color)
        {
            var path = MaterialPath + "/" + name + ".mat";
            var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing != null) return existing;
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) throw new InvalidOperationException("URP Lit shader unavailable.");
            var material = new Material(shader) { name = name };
            material.SetColor("_BaseColor", color);
            material.SetFloat("_Smoothness", .12f);
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        static GameObject Box(string name, Vector3 position, Vector3 scale, Material material)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.position = position;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = material;
            return go;
        }

        static void Pickup(string name, Vector3 position, Vector3 scale, Material material,
            string id, string label, int count, int limit, ItemRarity rarity)
        {
            var pickup = Box(name, position, scale, material).AddComponent<LootPickup>();
            pickup.itemId = id;
            pickup.itemLabel = label;
            pickup.quantity = count;
            pickup.stackLimit = limit;
            pickup.rarity = rarity;
        }

        static Light Light(string name, LightType type, Vector3 position, Color color, float intensity, float range)
        {
            var light = new GameObject(name).AddComponent<Light>();
            light.type = type;
            light.transform.position = position;
            light.color = color;
            light.intensity = intensity;
            light.range = range;
            light.shadows = LightShadows.Soft;
            return light;
        }
    }
}
