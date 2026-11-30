using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace FinalDay.Editor
{
    public static class SurvivalDemoBuilder
    {
        public const string ScenePath = "Assets/FinalDay/Scenes/SurvivalDemo.unity";
        public const string ReleaseVersion = "1.0.0-rc.2";
        public const string BuildDirectory = "Builds/FinalDayRelease";

        [MenuItem("Tools/Final Day/Validar y crear entrega Windows")]
        public static void ValidateAndBuild()
        {
            SessionState.SetBool("FinalDay.BuildAfterTests",true);
            PrototypeValidation.Run();
        }

        [MenuItem("Tools/Final Day/Abrir demo jugable")]
        public static void OpenDemo()
        {
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) EditorSceneManager.OpenScene(ScenePath);
        }

        [MenuItem("Tools/Final Day/Crear ejecutable para entrega (Windows)")]
        public static void BuildWindows()
        {
            PlayerSettings.productName = "Final Day";
            PlayerSettings.bundleVersion = ReleaseVersion;
            var icon = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/FinalDay/Art/Branding/FinalDay-Icon.png");
            if (icon != null)
            {
                var sizes = PlayerSettings.GetIconSizes(UnityEditor.Build.NamedBuildTarget.Standalone, IconKind.Any);
                var icons = new Texture2D[sizes.Length];
                for (var i = 0; i < icons.Length; i++) icons[i] = icon;
                PlayerSettings.SetIcons(UnityEditor.Build.NamedBuildTarget.Standalone, icons, IconKind.Any);
                PlayerSettings.SetIcons(UnityEditor.Build.NamedBuildTarget.Unknown, new[] { icon }, IconKind.Any);
            }
            Directory.CreateDirectory(BuildDirectory);
            Directory.CreateDirectory("Logs");
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                scenes=new[]{ScenePath}, locationPathName=BuildDirectory+"/Final Day.exe",
                target=BuildTarget.StandaloneWindows64, options=BuildOptions.None
            });
            var summary=$"{report.summary.result}; {report.summary.totalErrors} errors; {report.summary.totalWarnings} warnings; {report.summary.totalSize} bytes";
            File.WriteAllText("Logs/FinalDay-DemoBuild.txt",summary);
            if(report.summary.result!=BuildResult.Succeeded) throw new InvalidOperationException("Demo build failed: "+summary);
            if(File.Exists("Docs/MANUAL-WINDOWS.md")) File.Copy("Docs/MANUAL-WINDOWS.md",BuildDirectory+"/LEEME.md",true);
            if(File.Exists("Tools/Test-WindowsJourney.ps1")) File.Copy("Tools/Test-WindowsJourney.ps1",BuildDirectory+"/Probar-Recorrido.ps1",true);
            if(File.Exists("Tools/Get-WindowsPayload.ps1")) File.Copy("Tools/Get-WindowsPayload.ps1",BuildDirectory+"/Get-WindowsPayload.ps1",true);
            if(File.Exists("Tools/Probar-Recorrido.cmd")) File.Copy("Tools/Probar-Recorrido.cmd",BuildDirectory+"/Probar-Recorrido.cmd",true);
            if(Directory.Exists("Docs/Licencias"))
            {
                var notices = Path.Combine(BuildDirectory,"Licencias");
                Directory.CreateDirectory(notices);
                foreach(var file in Directory.GetFiles("Docs/Licencias")) File.Copy(file,Path.Combine(notices,Path.GetFileName(file)),true);
            }
            Debug.Log("FINAL_DAY_BUILD: "+Path.GetFullPath(BuildDirectory+"/Final Day.exe")+"; "+summary);
        }
    }
}
