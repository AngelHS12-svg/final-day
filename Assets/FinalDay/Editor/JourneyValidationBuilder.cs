using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace FinalDay.Editor
{
    public static class JourneyValidationBuilder
    {
        public const string DirectoryPath = "Builds/FinalDayValidation";

        [MenuItem("Tools/Final Day/Crear build de validación de recorrido")]
        public static void Build()
        {
            Directory.CreateDirectory(DirectoryPath);
            Directory.CreateDirectory("Logs");
            var previous = PlayerSettings.bundleVersion;
            try
            {
                PlayerSettings.bundleVersion = "1.0.0-qa.1";
                var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                    scenes = new[] { SurvivalDemoBuilder.ScenePath },
                    locationPathName = DirectoryPath + "/Final Day.exe",
                    target = BuildTarget.StandaloneWindows64, options = BuildOptions.None
                });
                var summary = $"{report.summary.result}; errors={report.summary.totalErrors}; warnings={report.summary.totalWarnings}";
                File.WriteAllText("Logs/FinalDay-Journey-Build.txt", summary);
                using (var details = new StreamWriter("Logs/FinalDay-Journey-Build-messages.txt"))
                    foreach (var step in report.steps)
                        foreach (var message in step.messages)
                            if (message.type == LogType.Warning || message.type == LogType.Error)
                                details.WriteLine(step.name + ": " + message.content);
                if (report.summary.result != BuildResult.Succeeded) throw new InvalidOperationException(summary);
                Debug.Log("FINAL_DAY_JOURNEY_BUILD: " + summary);
            }
            finally { PlayerSettings.bundleVersion = previous; }
        }
    }
}
