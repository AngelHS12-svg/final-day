using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace FinalDay.Editor
{
    // Inspection poses for the university report. No scene or gameplay data is saved.
    [InitializeOnLoad]
    public static class ReportCapture
    {
        const string Active = "FinalDay.ReportCapture";
        static int phase;
        static double next;
        static string Folder => Path.GetFullPath("Docs/Reporte/Release");

        static ReportCapture() { EditorApplication.update += Tick; }

        [MenuItem("Tools/Final Day/Generar capturas del reporte")]
        public static void Run()
        {
            if (EditorApplication.isPlaying) { Debug.LogWarning("Sal de Play antes de generar las capturas."); return; }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            phase=0; next=0;
            Directory.CreateDirectory(Folder);
            EditorSceneManager.OpenScene(SurvivalDemoBuilder.ScenePath);
            SessionState.SetBool(Active, true);
            EditorApplication.isPlaying = true;
        }

        public static void Capture(SurvivalSession session, string path, int width=1600, int height=900)
        {
            if (!Application.isBatchMode) { ScreenCapture.CaptureScreenshot(path, 2); return; }
            var camera = session.view.ViewCamera;
            var canvas = UnityEngine.Object.FindFirstObjectByType<SurvivalHud>().GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = camera;
            canvas.planeDistance = .06f;
            var output = new RenderTexture(width, height, 24);
            var previous = RenderTexture.active;
            var texture = new Texture2D(width, height, TextureFormat.RGB24, false);
            try
            {
                camera.targetTexture = output;
                canvas.GetComponent<UnityEngine.UI.CanvasScaler>().SendMessage("Update");
                Canvas.ForceUpdateCanvases();
                camera.Render();
                RenderTexture.active = output;
                texture.ReadPixels(new Rect(0, 0, width, height), 0, 0);
                texture.Apply();
                File.WriteAllBytes(path, texture.EncodeToPNG());
            }
            finally
            {
                camera.targetTexture = null;
                RenderTexture.active = previous;
                UnityEngine.Object.DestroyImmediate(texture);
                UnityEngine.Object.DestroyImmediate(output);
            }
        }

        static void Set(SurvivalSession session, ExpeditionState value)
            => typeof(SurvivalSession).GetProperty("State").SetValue(session, value);

        static void Pose(SurvivalSession session, Vector3 position, ViewMode mode, float yaw=0, float pitch=0)
        {
            var controller=session.player.GetComponent<CharacterController>();
            controller.enabled=false;
            session.player.transform.SetPositionAndRotation(position,Quaternion.Euler(0,yaw,0));
            controller.enabled=true;
            session.view.SetMode(mode);
            typeof(ViewRig).GetProperty("Yaw").SetValue(session.view,yaw);
            typeof(ViewRig).GetField("pitch",BindingFlags.NonPublic|BindingFlags.Instance).SetValue(session.view,pitch);
            session.player.ControlsBlocked=true;
            Physics.SyncTransforms();
        }

        static void Tick()
        {
            if (!SessionState.GetBool(Active,false)) return;
            if (!EditorApplication.isPlaying) { phase=0; next=0; return; }
            var s=SurvivalSession.Instance;
            if(s==null||s.view==null||s.zombies==null||EditorApplication.timeSinceStartup<next) return;
            try
            {
                if(phase%2==1)
                {
                    var names=new[]{"01_menu","02_primera_persona","03_tercera_persona","04_vista_tactica","05_inventario","06_zombi_comun","07_mutante","08_interior_linterna","09_pausa","10_derrota","12_victoria","13_refugio","14_ventana"};
                    Capture(s,Path.Combine(Folder,names[phase/2]+".png"));
                    if(phase==25)
                    {
                        SessionState.SetBool(Active,false);
                        File.WriteAllText(Path.Combine(Folder,"capturas.txt"),"Capturas reales de SurvivalDemo en Play. Se congelaron el tiempo y la IA y se colocaron cámaras y objetos para inspección de interfaz y modelos. No representan una partida completa ni pruebas de rendimiento.");
                        Debug.Log("FINAL_DAY_REPORT_CAPTURES: "+Folder);
                        EditorApplication.isPlaying=false;
                        if(Application.isBatchMode) EditorApplication.delayCall+=()=>EditorApplication.Exit(0);
                    }
                }
                else switch(phase/2)
                {
                    case 0:
                        if(s.progress!=null)
                        {
                            s.progress.Initialize(new RefugeStore(Path.Combine(Path.GetTempPath(),"FinalDayCapture-"+Guid.NewGuid().ToString("N")+".json")));
                            s.progress.CanWrite=false;
                        }
                        break;
                    case 1:
                        s.Begin(); s.enabled=false;
                        s.player.Input.enabled=false;
                        foreach(var z in s.zombies) if(z!=null) z.enabled=false;
                        Time.timeScale=0;
                        Pose(s,new Vector3(0,.3f,-15),ViewMode.FirstPerson);
                        s.Say("",0); break;
                    case 2: Pose(s,new Vector3(0,.3f,-10),ViewMode.ThirdPerson,0,8); break;
                    case 3: Pose(s,new Vector3(-6,.3f,-4),ViewMode.Tactical); break;
                    case 4:
                        s.backpack.TryAdd("house-key","Llave de la casa",1,10,ItemRarity.Uncommon);
                        s.backpack.TryAdd("scrap","Piezas recuperadas",4,10,ItemRarity.Common);
                        s.backpack.TryAdd("radio","Radio de emergencia",1,10,ItemRarity.Rare);
                        Pose(s,new Vector3(0,.3f,-15),ViewMode.FirstPerson);
                        Set(s,ExpeditionState.Inventory); break;
                    case 5:
                        Set(s,ExpeditionState.Playing);
                        Pose(s,new Vector3(-3,.3f,-8.5f),ViewMode.FirstPerson,0,5); break;
                    case 6: Pose(s,new Vector3(10,.3f,6.2f),ViewMode.FirstPerson,0,0); break;
                    case 7:
                        Pose(s,new Vector3(-10,.3f,-.7f),ViewMode.FirstPerson,0,22);
                        s.view.torch.enabled=true; break;
                    case 8:
                        Pose(s,new Vector3(0,.3f,-15),ViewMode.FirstPerson);
                        Set(s,ExpeditionState.Paused); break;
                    case 9: Set(s,ExpeditionState.Playing); s.health.Damage(1000); break;
                    case 10:
                        s.health.Initialize(100);
                        s.backpack.TryAdd("bandage","Vendas",2,10,ItemRarity.Common);
                        Pose(s,s.refuge.position+Vector3.up*.2f,ViewMode.FirstPerson);
                        Set(s,ExpeditionState.Victory); break;
                    case 11:
                        Set(s,ExpeditionState.Playing);
                        Pose(s,new Vector3(-.2f,.3f,-21),ViewMode.ThirdPerson,0,12);
                        break;
                    case 12:
                        Pose(s,new Vector3(.8f,.3f,2.9f),ViewMode.FirstPerson,-90,4);
                        break;
                }
                phase++;
                next=EditorApplication.timeSinceStartup+1.8;
            }
            catch(Exception ex)
            {
                SessionState.SetBool(Active,false); Debug.LogException(ex);
                if(Application.isBatchMode) EditorApplication.Exit(1);
            }
        }
    }
}
