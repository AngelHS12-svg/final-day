using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;
using UnityEngine.Profiling;

namespace FinalDay
{
    // Opt-in release instrumentation: launch with --benchmark.
    // It observes gameplay and does not supply input, loot or invulnerability.
    public sealed class RuntimePerformanceRecorder : MonoBehaviour
    {
        readonly List<float> frames = new List<float>(24000);
        SurvivalSession session;
        float startedAt, resumeAt;
        long peakMemory;
        bool active;
        const int MaxFrames = 120000;
        static readonly CultureInfo Numbers = CultureInfo.InvariantCulture;

        void Awake()
        {
            active = Array.Exists(Environment.GetCommandLineArgs(), a => a == "--benchmark");
            if (!active) { enabled = false; return; }
            session = GetComponent<SurvivalSession>();
            session.StateChanged += OnStateChanged;
            startedAt = Time.realtimeSinceStartup;
        }
        void OnStateChanged(ExpeditionState state) { resumeAt = Time.realtimeSinceStartup + .5f; }
        void Update()
        {
            if (!session.IsRunning || Time.realtimeSinceStartup < resumeAt || frames.Count >= MaxFrames) return;
            var duration = Time.unscaledDeltaTime;
            if (duration > 0 && !float.IsNaN(duration) && !float.IsInfinity(duration)) frames.Add(duration);
            if (frames.Count % 60 == 0) peakMemory = Math.Max(peakMemory, Profiler.GetTotalAllocatedMemoryLong());
        }
        void OnApplicationQuit() { WriteReport(); }
        void WriteReport()
        {
            if (!active) return;
            try
            {
                var directory = Path.Combine(Application.persistentDataPath, "Diagnosticos");
                Directory.CreateDirectory(directory);
                var path = Path.Combine(directory, "Rendimiento-" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss") + ".csv");
                double total = 0;
                foreach (var frame in frames) total += frame;
                frames.Sort();
                using (var writer = new StreamWriter(path))
                {
                    writer.WriteLine("metrica,valor");
                    Row(writer, "version", Application.version);
                    Row(writer, "sistema", SystemInfo.operatingSystem);
                    Row(writer, "cpu", SystemInfo.processorType);
                    Row(writer, "gpu", SystemInfo.graphicsDeviceName);
                    Row(writer, "ram_equipo_mb", SystemInfo.systemMemorySize);
                    Row(writer, "resolucion", Screen.width + "x" + Screen.height);
                    Row(writer, "ventana_observacion_segundos", Time.realtimeSinceStartup - startedAt);
                    Row(writer, "cuadros_jugando", frames.Count);
                    Row(writer, "tiempo_jugando_segundos", total);
                    Row(writer, "fps_promedio", total > 0 ? frames.Count / total : 0);
                    Row(writer, "tiempo_cuadro_p95_ms", Percentile(.95f) * 1000);
                    Row(writer, "tiempo_cuadro_p99_ms", Percentile(.99f) * 1000);
                    Row(writer, "pico_memoria_unity_mb", peakMemory / (1024d * 1024));
                    Row(writer, "alcance", "Solo cuadros jugando; excluye menus y primeros 0.5 s tras cada transicion. No demuestra por si solo una ruta completa.");
                }
                Debug.Log("FINAL_DAY_PERFORMANCE: " + path);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            { Debug.LogWarning("Final Day diagnostics: " + ex.Message); }
        }
        float Percentile(float quantile) => frames.Count == 0 ? 0 : frames[Mathf.Clamp(Mathf.CeilToInt(frames.Count * quantile) - 1, 0, frames.Count - 1)];
        static void Row(StreamWriter writer, string key, object value)
        {
            var text = Convert.ToString(value, Numbers).Replace("\"", "\"\"");
            writer.WriteLine(key + ",\"" + text + "\"");
        }
        void OnDestroy() { if (session != null) session.StateChanged -= OnStateChanged; }
    }
}
