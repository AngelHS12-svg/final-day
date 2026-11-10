using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace FinalDay
{
    // All geometry and the color palette are original, generated from code.
    public static class LowPolyFactory
    {
        public static readonly string[] PaletteNames = { "grass", "grassLight", "dirt", "road", "plaster", "trim", "wood", "roof", "metal", "dark", "cream", "medical", "orange", "leaf", "leafLight", "bark", "skin", "jacket", "pants", "zombie", "mutant", "blood", "glass", "tracer", "safe" };
        public static readonly Color[] PaletteColors = {
            new Color(.30f,.39f,.25f), new Color(.40f,.48f,.29f), new Color(.43f,.36f,.25f), new Color(.29f,.31f,.29f),
            new Color(.72f,.68f,.51f), new Color(.33f,.42f,.39f), new Color(.39f,.26f,.16f), new Color(.25f,.31f,.32f),
            new Color(.33f,.40f,.43f), new Color(.11f,.15f,.16f), new Color(.92f,.88f,.72f), new Color(.75f,.19f,.16f),
            new Color(.95f,.56f,.20f), new Color(.20f,.34f,.26f), new Color(.36f,.48f,.28f), new Color(.28f,.22f,.15f),
            new Color(.68f,.48f,.33f), new Color(.23f,.43f,.45f), new Color(.20f,.25f,.29f), new Color(.49f,.59f,.36f),
            new Color(.62f,.69f,.29f), new Color(.42f,.14f,.12f), new Color(.34f,.60f,.60f), new Color(1,.80f,.34f), new Color(.58f,.76f,.38f)
        };
        static readonly Dictionary<string, Material> materials = new Dictionary<string, Material>();
        static Mesh stoneMesh;

        public static void SetPalette(Material[] palette)
        {
            if (palette == null) return;
            for (var i = 0; i < Mathf.Min(palette.Length, PaletteNames.Length); i++)
                if (palette[i] != null) materials[PaletteNames[i]] = palette[i];
        }

        public static Material Material(string name)
        {
            if (materials.TryGetValue(name, out var result) && result != null) return result;
            var index = System.Array.IndexOf(PaletteNames, name);
            result = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            result.name = "FinalDay_" + name;
            result.SetColor("_BaseColor", index >= 0 ? PaletteColors[index] : Color.gray);
            result.SetFloat("_Smoothness", .05f);
            materials[name] = result;
            return result;
        }

        public static GameObject Box(string name, Transform parent, Vector3 position, Vector3 size, string color, bool solid = false)
        {
            return Primitive(PrimitiveType.Cube, name, parent, position, size, color, solid);
        }

        public static GameObject Primitive(PrimitiveType type, string name, Transform parent, Vector3 position, Vector3 size, string color, bool solid = false)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            go.transform.localScale = size;
            go.GetComponent<Renderer>().sharedMaterial = Material(color);
            if (!solid)
            {
                var collider = go.GetComponent<Collider>();
                collider.enabled = false;
                Object.Destroy(collider);
            }
            return go;
        }

        public static GameObject Faceted(string name, Transform parent, Vector3 position, Vector3 scale, string color)
        {
            if (stoneMesh == null) stoneMesh = MakeFacetedSphere();
            var go = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            go.transform.localScale = scale;
            go.GetComponent<MeshFilter>().sharedMesh = stoneMesh;
            go.GetComponent<Renderer>().sharedMaterial = Material(color);
            return go;
        }

        static Mesh MakeFacetedSphere()
        {
            var vertices = new List<Vector3>();
            var indices = new List<int>();
            const int rings = 5, segments = 9;
            for (var ring = 0; ring < rings; ring++)
            for (var segment = 0; segment < segments; segment++)
            {
                var a = Point(ring, segment);
                var b = Point(ring + 1, segment);
                var c = Point(ring + 1, segment + 1);
                var d = Point(ring, segment + 1);
                Add(a, b, c); Add(a, c, d);
            }
            var mesh = new Mesh { name = "FinalDay_FacetedSphere" };
            mesh.SetVertices(vertices); mesh.SetTriangles(indices, 0); mesh.RecalculateNormals(); mesh.RecalculateBounds();
            return mesh;

            Vector3 Point(int ring, int segment)
            {
                var angle = ring * Mathf.PI / rings;
                var spin = segment * Mathf.PI * 2 / segments;
                return new Vector3(Mathf.Sin(angle) * Mathf.Cos(spin), Mathf.Cos(angle), Mathf.Sin(angle) * Mathf.Sin(spin)) * .5f;
            }
            void Add(Vector3 a, Vector3 b, Vector3 c)
            {
                var i = vertices.Count; vertices.Add(a); vertices.Add(b); vertices.Add(c);
                indices.Add(i); indices.Add(i + 2); indices.Add(i + 1);
            }
        }

        public static GameObject Humanoid(Transform parent, bool zombie, bool mutant = false)
        {
            var imported=BlenderArt.Create(zombie?mutant?"FD_Mutant":"FD_Infected":"FD_Survivor",parent,Vector3.zero);
            if(imported!=null) { imported.name="Modelo"; return imported; }
            var model = new GameObject("Modelo");
            model.transform.SetParent(parent, false);
            var skin = zombie ? mutant ? "mutant" : "zombie" : "skin";
            Box("Torso", model.transform, new Vector3(0, 1.1f, 0), new Vector3(.56f, .66f, .32f), zombie ? "wood" : "jacket");
            Box("Cinturón", model.transform, new Vector3(0, .76f, 0), new Vector3(.48f, .16f, .3f), "dark");
            var head = Faceted("Cabeza", model.transform, new Vector3(0, 1.63f, .02f), new Vector3(.40f, .47f, .37f), skin);
            Box("Nariz", head.transform, new Vector3(0, -.02f, .45f), new Vector3(.2f, .2f, .25f), skin);
            Box("Ojo izquierdo", model.transform, new Vector3(-.09f, 1.68f, .18f), new Vector3(.075f, .035f, .025f), zombie ? "orange" : "dark");
            Box("Ojo derecho", model.transform, new Vector3(.09f, 1.68f, .18f), new Vector3(.075f, .035f, .025f), zombie ? "orange" : "dark");
            Box("Boca", model.transform, new Vector3(0, 1.52f, .18f), new Vector3(.13f, .045f, .025f), zombie ? "blood" : "dark");
            var motion = model.AddComponent<ActorMotion>();
            motion.zombie = zombie;
            motion.head = head.transform;
            motion.leftLeg = Limb("Pierna izquierda", new Vector3(-.16f, .72f, 0), .65f, "pants", .21f);
            motion.rightLeg = Limb("Pierna derecha", new Vector3(.16f, .72f, 0), .65f, "pants", .21f);
            motion.leftArm = Limb("Brazo izquierdo", new Vector3(-.4f, 1.35f, 0), .58f, skin, .17f);
            motion.rightArm = Limb("Brazo derecho", new Vector3(.4f, 1.35f, 0), .58f, skin, .17f);
            if (zombie)
            {
                Box("Ropa rota", model.transform, new Vector3(-.15f, 1.25f, .17f), new Vector3(.19f, .23f, .04f), "blood");
                if (mutant)
                    Faceted("Mutación del hombro", model.transform, new Vector3(-.38f, 1.42f, 0), new Vector3(.55f, .6f, .52f), "mutant");
            }
            else
            {
                Box("Mochila", model.transform, new Vector3(0, 1.11f, -.25f), new Vector3(.43f, .5f, .22f), "wood");
                Box("Bolsillo", model.transform, new Vector3(.18f, .95f, .18f), new Vector3(.18f, .2f, .08f), "cream");
            }
            return model;

            Transform Limb(string name, Vector3 position, float length, string color, float width)
            {
                var pivot = new GameObject(name).transform;
                pivot.SetParent(model.transform, false); pivot.localPosition = position;
                Box("Segmento", pivot, new Vector3(0, -length * .5f, 0), new Vector3(width, length, width), color);
                Box("Extremo", pivot, new Vector3(0, -length, .04f), new Vector3(width * 1.1f, .12f, width * 1.3f), name.StartsWith("Pierna") ? "dark" : skin);
                return pivot;
            }
        }

        public static GameObject Medkit(Transform parent, Vector3 position)
        {
            var imported=BlenderArt.Create("FD_Medkit",parent,position);
            if(imported!=null) { imported.AddComponent<BoxCollider>().size=new Vector3(.55f,.50f,.36f); return imported; }
            var root = new GameObject("Botiquín de primeros auxilios");
            root.transform.SetParent(parent, false); root.transform.localPosition = position;
            Box("Estuche", root.transform, Vector3.zero, new Vector3(.5f, .32f, .28f), "cream");
            Box("Tapa", root.transform, new Vector3(0,.15f,0), new Vector3(.52f,.06f,.30f), "medical");
            Box("Cruz vertical", root.transform, new Vector3(0,0,-.146f), new Vector3(.065f,.2f,.025f), "medical");
            Box("Cruz horizontal", root.transform, new Vector3(0,0,-.148f), new Vector3(.2f,.065f,.025f), "medical");
            Box("Asa", root.transform, new Vector3(0,.22f,0), new Vector3(.19f,.08f,.05f), "dark");
            var collider = root.AddComponent<BoxCollider>(); collider.size = new Vector3(.55f,.5f,.34f);
            return root;
        }

        public static GameObject Radio(Transform parent, Vector3 position)
        {
            var imported=BlenderArt.Create("FD_Radio",parent,position);
            if(imported!=null) { imported.AddComponent<BoxCollider>().size=new Vector3(.55f,.40f,.28f); return imported; }
            var root = new GameObject("Radio de emergencia"); root.transform.SetParent(parent, false); root.transform.localPosition = position;
            Box("Carcasa", root.transform, Vector3.zero, new Vector3(.48f,.35f,.2f), "orange");
            Box("Altavoz", root.transform, new Vector3(-.1f,0,-.11f), new Vector3(.2f,.25f,.03f), "dark");
            for(var i=0;i<4;i++) Box("Rejilla", root.transform, new Vector3(-.1f,-.09f+i*.06f,-.13f), new Vector3(.18f,.015f,.01f), "metal");
            Box("Pantalla", root.transform, new Vector3(.13f,.07f,-.12f), new Vector3(.14f,.1f,.025f), "safe");
            Box("Antena", root.transform, new Vector3(.15f,.4f,0), new Vector3(.025f,.5f,.025f), "metal");
            root.AddComponent<BoxCollider>().size = new Vector3(.55f,.4f,.25f);
            return root;
        }

        public static GameObject Pistol(Transform parent, Vector3 position)
        {
            var root = new GameObject("Pistola 9 mm"); root.transform.SetParent(parent, false); root.transform.localPosition = position;
            if(BlenderArt.Create("FD_Pistol",root.transform,Vector3.zero)!=null) return root;
            Box("Corredera", root.transform, new Vector3(0,0,.1f), new Vector3(.08f,.09f,.3f), "metal");
            Box("Empuñadura", root.transform, new Vector3(0,-.1f,0), new Vector3(.07f,.18f,.09f), "dark");
            Box("Mira", root.transform, new Vector3(0,.06f,.2f), new Vector3(.018f,.025f,.025f), "orange");
            Box("Mano", root.transform, new Vector3(0,-.14f,-.03f), new Vector3(.12f,.12f,.14f), "skin");
            Box("Manga", root.transform, new Vector3(.01f,-.21f,-.14f), new Vector3(.14f,.15f,.25f), "jacket");
            return root;
        }

        public static void Tree(Transform parent, Vector3 position, float scale)
        {
            var root = new GameObject("Árbol").transform; root.SetParent(parent, false); root.localPosition = position;
            Primitive(PrimitiveType.Cylinder,"Tronco",root,new Vector3(0,1.7f*scale,0),new Vector3(.35f*scale,1.7f*scale,.35f*scale),"bark");
            Faceted("Copa",root,new Vector3(0,4*scale,0),new Vector3(3.5f,4,3.3f)*scale,"leaf");
            Faceted("Copa clara",root,new Vector3(.65f*scale,4.8f*scale,.3f*scale),new Vector3(2.7f,2.8f,2.6f)*scale,"leafLight");
            var collider=root.gameObject.AddComponent<CapsuleCollider>(); collider.center=new Vector3(0,1.7f*scale,0); collider.radius=.25f*scale; collider.height=3.4f*scale;
        }

        public static void Label(string text, Transform parent, Vector3 position, float size = .13f, Color? color = null)
        {
            var go = new GameObject(text); go.transform.SetParent(parent,false); go.transform.localPosition=position;
            var mesh=go.AddComponent<TextMesh>(); mesh.text=text; mesh.characterSize=size; mesh.fontSize=64;
            mesh.anchor=TextAnchor.MiddleCenter; mesh.color=color??new Color(.95f,.90f,.72f);
            go.AddComponent<WorldLabel>();
        }
    }
}
