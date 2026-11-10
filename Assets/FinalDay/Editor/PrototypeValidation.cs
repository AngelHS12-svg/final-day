using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.TestTools.TestRunner.Api;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FinalDay.Editor
{
    // Runs the project's tests in the current editor, without opening another Unity instance.
    [InitializeOnLoad]
    public static class PrototypeValidation
    {
        const string ActiveKey = "FinalDay.ValidationActive";
        static readonly Results callbacks = new Results();

        static PrototypeValidation()
        {
            TestRunnerApi.RegisterTestCallback(callbacks);
        }

        [MenuItem("Tools/Final Day/Validar prototipo")]
        public static void Run()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || SessionState.GetBool(ActiveKey, false)) return;
            Directory.CreateDirectory("Logs");
            for (var i = 0; i < SceneManager.sceneCount; i++)
            {
                if (!SceneManager.GetSceneAt(i).isDirty) continue;
                File.WriteAllText("Logs/FinalDay-ValidationSummary.txt", "BLOCKED: Save modified scenes before validation.");
                Debug.LogWarning("Final Day: guarda las escenas modificadas antes de ejecutar las pruebas.");
                return;
            }
            PrototypeSceneBuilder.ValidateScene();
            SessionState.SetBool(ActiveKey, true);
            File.WriteAllText("Logs/FinalDay-ValidationSummary.txt", "RUNNING");
            var api = ScriptableObject.CreateInstance<TestRunnerApi>();
            api.Execute(new ExecutionSettings(new Filter { testMode = TestMode.EditMode,
                assemblyNames = new[] { "FinalDay.Tests" } }));
        }

        sealed class Results : ICallbacks
        {
            public void RunStarted(ITestAdaptor testsToRun) { }
            public void TestStarted(ITestAdaptor test) { }
            public void TestFinished(ITestResultAdaptor result) { }
            public void RunFinished(ITestResultAdaptor result)
            {
                if (!SessionState.GetBool(ActiveKey, false)) return;
                TestRunnerApi.SaveResultToFile(result, "Logs/FinalDay-EditMode.xml");
                var summary = $"{result.ResultState}: passed={result.PassCount}; failed={result.FailCount}; skipped={result.SkipCount}";
                File.WriteAllText("Logs/FinalDay-ValidationSummary.txt", summary);
                SessionState.SetBool(ActiveKey, false);
                Debug.Log("FINAL_DAY_TESTS: " + summary);
                var build=SessionState.GetBool("FinalDay.BuildAfterTests",false);
                SessionState.SetBool("FinalDay.BuildAfterTests",false);
                if(build && result.FailCount==0 && result.PassCount>0)
                    EditorApplication.delayCall+=SurvivalDemoBuilder.BuildWindows;
            }
        }
    }
}
