using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace FinalDay.Editor
{
    [InitializeOnLoad]
    public static class LocalViewportCapture
    {
        const string Key="FinalDay.Viewports";
        static LocalViewportCapture(){EditorApplication.update+=Tick;}
        public static void Run(){EditorSceneManager.OpenScene(SurvivalDemoBuilder.ScenePath);SessionState.SetBool(Key,true);EditorApplication.isPlaying=true;}
        static void Tick()
        {
            if(!SessionState.GetBool(Key,false)||!EditorApplication.isPlaying)return;
            var s=SurvivalSession.Instance;
            var hud=Object.FindFirstObjectByType<SurvivalHud>();
            if(s==null||hud==null||hud.GetComponent<Canvas>()==null)return;
            SessionState.SetBool(Key,false);
            s.progress.CanWrite=false;
            var folder="Docs/QA/Interfaz-resoluciones";Directory.CreateDirectory(folder);
            foreach(var size in new[]{new Vector2Int(1024,768),new Vector2Int(1920,1080),new Vector2Int(2560,1080)})
                ReportCapture.Capture(s,Path.Combine(folder,size.x+"x"+size.y+".png"),size.x,size.y);
            File.WriteAllText(Path.Combine(folder,"LEEME.md"),"Inspección estática de la interfaz real mediante cámara y RenderTexture en Unity, con resoluciones explícitas. No son capturas de una partida humana ni mediciones de rendimiento. Las pruebas funcionales del Player se conservan por separado.");
            EditorApplication.isPlaying=false;
            if(Application.isBatchMode)EditorApplication.delayCall+=()=>EditorApplication.Exit(0);
        }
    }
}
