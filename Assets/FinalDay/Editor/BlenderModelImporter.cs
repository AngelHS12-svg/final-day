using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace FinalDay.Editor
{
    public sealed class BlenderModelImportSettings : AssetPostprocessor
    {
        void OnPreprocessModel()
        {
            if(!assetPath.StartsWith("Assets/FinalDay/Art/BlenderModels/",StringComparison.Ordinal)) return;
            var importer=(ModelImporter)assetImporter;
            importer.globalScale=1;
            importer.bakeAxisConversion=true;
            importer.importAnimation=false;
            importer.importCameras=false;
            importer.importLights=false;
            importer.addCollider=false;
            importer.isReadable=false;
            importer.preserveHierarchy=true;
        }
    }

    public static class BlenderModelImporter
    {
        public static readonly string[] Assets={"FD_Survivor","FD_Infected","FD_Mutant","FD_Medkit","FD_Radio","FD_SupplyCrate","FD_AmmoBox","FD_Workbench","FD_Pistol"};

        [MenuItem("Tools/Final Day/Importar modelos de Blender")]
        public static void Rebuild()
        {
            Directory.CreateDirectory("Assets/FinalDay/Resources/FinalDay/Models");
            AssetDatabase.Refresh();
            var report=new System.Text.StringBuilder();
            foreach(var asset in Assets)
            {
                var source=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/FinalDay/Art/BlenderModels/"+asset+".fbx");
                if(source==null) throw new InvalidOperationException("Missing Blender export: "+asset);
                var root=(GameObject)PrefabUtility.InstantiatePrefab(source);
                try
                {
                    root.name=asset;
                    var character=asset=="FD_Survivor"||asset=="FD_Infected"||asset=="FD_Mutant";
                    if(character||asset=="FD_Pistol"||asset=="FD_Medkit") root.transform.localRotation=Quaternion.Euler(0,180,0);
                    foreach(var renderer in root.GetComponentsInChildren<Renderer>(true))
                    {
                        renderer.sharedMaterials=renderer.sharedMaterials.Select(material=>
                        {
                            var key=material.name.Replace("FD_","").Split('.')[0];
                            var result=AssetDatabase.LoadAssetAtPath<Material>("Assets/FinalDay/Art/SurvivalPalette/"+key+".mat");
                            if(result==null) throw new InvalidOperationException("Missing URP palette material: "+key);
                            return result;
                        }).ToArray();
                    }
                    if(character)
                    {
                        var motion=root.AddComponent<ActorMotion>();
                        motion.zombie=asset!="FD_Survivor";
                        var parts=root.GetComponentsInChildren<Transform>(true);
                        Transform Part(string name)=>parts.First(t=>t.name==name||t.name.StartsWith(name+".",StringComparison.Ordinal));
                        // FBX handedness conversion reverses the physical left/right side after facing +Z.
                        motion.leftLeg=Part("Leg_R"); motion.rightLeg=Part("Leg_L");
                        motion.leftArm=Part("Arm_R"); motion.rightArm=Part("Arm_L"); motion.head=Part("Head");
                    }
                    var bounds=new Bounds(); var first=true;
                    foreach(var renderer in root.GetComponentsInChildren<Renderer>(true))
                    { if(first){bounds=renderer.bounds;first=false;}else bounds.Encapsulate(renderer.bounds); }
                    report.AppendLine($"{asset}: size={bounds.size:F3}; center={bounds.center:F3}; renderers={root.GetComponentsInChildren<Renderer>().Length}");
                    if(root.GetComponent<ActorMotion>()!=null)
                        foreach(var part in root.GetComponentsInChildren<Transform>())
                            report.AppendLine($"  {part.name}: p={part.position:F3}; r={part.eulerAngles:F1}; localR={part.localEulerAngles:F1}");
                    PrefabUtility.SaveAsPrefabAsset(root,"Assets/FinalDay/Resources/FinalDay/Models/"+asset+".prefab");
                }
                finally { UnityEngine.Object.DestroyImmediate(root); }
            }
            AssetDatabase.SaveAssets();
            Directory.CreateDirectory("Logs");
            File.WriteAllText("Logs/FinalDay-BlenderImport.txt",report.ToString());
            Debug.Log("FINAL_DAY_BLENDER_IMPORT\n"+report);
        }
    }
}
