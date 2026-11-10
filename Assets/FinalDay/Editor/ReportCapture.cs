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
        static string Folder => Path.GetFullPath("Docs/Reporte/Evidencias");

        static ReportCapture() { EditorApplication.update += Tick; }

        [MenuItem("Tools/Final Day/Generar capturas del reporte")]
        static void Run()
        {
            if (EditorApplication.isPlaying) { Debug.LogWarning("Sal de Play antes de generar las capturas."); return; }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            phase=0; next=0;
            Directory.CreateDirectory(Folder);
            EditorSceneManager.OpenScene(SurvivalDemoBuilder.ScenePath);
            SessionState.SetBool(Active, true);
            EditorApplication.isPlaying = true;
        }

        static void Set(SurvivalSession session, string property, bool value)
            => typeof(SurvivalSession).GetProperty(property).SetValue(session, value);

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
                    var names=new[]{"01_menu","02_primera_persona","03_tercera_persona","04_vista_tactica","05_inventario","06_zombi_comun","07_mutante","08_interior_linterna","09_pausa","10_derrota","12_victoria"};
                    ScreenCapture.CaptureScreenshot(Path.Combine(Folder,names[phase/2]+".png"),2);
                    if(phase==21)
                    {
                        SessionState.SetBool(Active,false);
                        File.WriteAllText(Path.Combine(Folder,"capturas.txt"),"Capturas reales de SurvivalDemo en Play. Se congelaron el tiempo y la IA y se colocaron cámaras y objetos para inspección de interfaz y modelos. No representan una partida completa ni pruebas de rendimiento.");
                        Debug.Log("FINAL_DAY_REPORT_CAPTURES: "+Folder);
                    }
                }
                else switch(phase/2)
                {
                    case 0: if(s.progress!=null) s.progress.CanWrite=false; break;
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
                        Set(s,"InventoryOpen",true); break;
                    case 5:
                        Set(s,"InventoryOpen",false);
                        Pose(s,new Vector3(-3,.3f,-8.5f),ViewMode.FirstPerson,0,5); break;
                    case 6: Pose(s,new Vector3(10,.3f,6.2f),ViewMode.FirstPerson,0,0); break;
                    case 7:
                        Pose(s,new Vector3(-10,.3f,-.7f),ViewMode.FirstPerson,0,22);
                        s.view.torch.enabled=true; break;
                    case 8:
                        Pose(s,new Vector3(0,.3f,-15),ViewMode.FirstPerson);
                        Set(s,"Paused",true); break;
                    case 9: Set(s,"Paused",false); s.health.Damage(1000); break;
                    case 10:
                        s.health.Initialize(100);
                        s.backpack.TryAdd("bandage","Vendas",2,10,ItemRarity.Common);
                        Pose(s,s.refuge.position+Vector3.up*.2f,ViewMode.FirstPerson);
                        s.enabled=true; break;
                }
                phase++;
                next=EditorApplication.timeSinceStartup+1.8;
            }
            catch(Exception ex) { SessionState.SetBool(Active,false); Debug.LogException(ex); }
        }
    }
}
