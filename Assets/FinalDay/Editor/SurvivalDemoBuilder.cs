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
            Directory.CreateDirectory("Builds/FinalDayDemo");
            Directory.CreateDirectory("Logs");
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                scenes=new[]{ScenePath}, locationPathName="Builds/FinalDayDemo/Final Day.exe",
                target=BuildTarget.StandaloneWindows64, options=BuildOptions.None
            });
            var summary=$"{report.summary.result}; {report.summary.totalErrors} errors; {report.summary.totalWarnings} warnings; {report.summary.totalSize} bytes";
            File.WriteAllText("Logs/FinalDay-DemoBuild.txt",summary);
            if(report.summary.result!=BuildResult.Succeeded) throw new InvalidOperationException("Demo build failed: "+summary);
            if(File.Exists("Docs/ENTREGA-HOY.md")) File.Copy("Docs/ENTREGA-HOY.md","Builds/FinalDayDemo/LEEME.md",true);
            Debug.Log("FINAL_DAY_BUILD: "+Path.GetFullPath("Builds/FinalDayDemo/Final Day.exe")+"; "+summary);
        }
    }
}
