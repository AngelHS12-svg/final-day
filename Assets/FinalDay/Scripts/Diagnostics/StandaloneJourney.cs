using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.Profiling;

namespace FinalDay
{
    // Opt-in compiled-player integration test. It supplies ordinary input events,
    // walks the live map and uses an isolated refuge file; it is not a beta user.
    public sealed class StandaloneJourney : MonoBehaviour
    {
        [Serializable] public sealed class Check
        {
            public string name;
            public bool passed;
            public float seconds;
            public float health;
            public int kills;
            public string position;
        }
        [Serializable] public sealed class Report
        {
            public string version, startedUtc, finishedUtc, system, gpu, profile, result, failure;
            public int exitCode;
            public int cycles, width, height, ramMb, sampledFrames;
            public string cpu;
            public double gameplaySeconds, averageFps, p95Milliseconds, p99Milliseconds, peakUnityMb;
            public List<Check> checks = new List<Check>();
            public List<string> errors = new List<string>();
        }

        SurvivalSession session;
        Keyboard keyboard;
        Mouse mouse;
        InputSettings.BackgroundBehavior previousBackground;
        Report report;
        string directory, profile;
        float started;
        bool hasPreviousBackground;
        bool endurance, wasRunning, screenshots;
        float warmUntil;
        double sampledSeconds;
        long peakMemory;
        readonly List<float> frameTimes = new List<float>();
        readonly NavMeshPath path = new NavMeshPath();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Install()
        {
            if (!Array.Exists(Environment.GetCommandLineArgs(), a => a == "--qa-journey")) return;
            var host = new GameObject("Diagnóstico de recorrido · solo --qa-journey");
            DontDestroyOnLoad(host);
            host.AddComponent<StandaloneJourney>();
        }

        IEnumerator Start()
        {
            Exception initializationFailure = null;
            try { InitializeRun(); }
            catch (Exception ex) { initializationFailure = ex; }
            if (initializationFailure != null)
            {
                Debug.LogError("FINAL_DAY_JOURNEY_SETUP: " + initializationFailure);
                Finish(false, "No se pudo inicializar el diagnóstico: " + initializationFailure.Message);
                yield break;
            }
            var work = new Stack<IEnumerator>();
            work.Push(Suite());
            // Flatten nested coroutines so failures produce an explicit report
            // and a nonzero process exit instead of leaving the player open.
            while (work.Count > 0)
            {
                object instruction = null;
                bool more = false;
                Exception failure = null;
                try
                {
                    more = work.Peek().MoveNext();
                    if (more) instruction = work.Peek().Current;
                }
                catch (Exception ex) { failure = ex; }
                if (failure != null) { Finish(false, failure.Message); yield break; }
                if (!more) { work.Pop(); continue; }
                if (instruction is IEnumerator nested) work.Push(nested);
                else yield return instruction;
                if (Time.realtimeSinceStartup - started > (endurance ? 900 : 300)) { Finish(false, "Tiempo límite del diagnóstico."); yield break; }
            }
            Finish(report.errors.Count == 0, report.errors.Count == 0 ? "" : "El Player registró errores; revisar la evidencia.");
        }

        void InitializeRun()
        {
            started = Time.realtimeSinceStartup;
            report = new Report { version = Application.version, startedUtc = DateTime.UtcNow.ToString("O"),
                system = SystemInfo.operatingSystem, gpu = SystemInfo.graphicsDeviceName,
                cpu = SystemInfo.processorType, ramMb = SystemInfo.systemMemorySize, width = Screen.width, height = Screen.height };
            endurance = Array.Exists(Environment.GetCommandLineArgs(), a => a == "--qa-endurance");
            screenshots = Array.Exists(Environment.GetCommandLineArgs(), a => a == "--qa-screenshots");
            Application.logMessageReceived += OnLog;
            directory = Path.Combine(Application.persistentDataPath, "Diagnosticos", "Recorrido-" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss") + "-" + Guid.NewGuid().ToString("N").Substring(0, 6));
            profile = Path.Combine(directory, "refuge-test.json");
            report.profile = profile;
            Directory.CreateDirectory(directory);
            Application.runInBackground = true;
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = 60;
            AudioListener.volume = 0;
            previousBackground = InputSystem.settings.backgroundBehavior;
            hasPreviousBackground = true;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            keyboard = InputSystem.AddDevice<Keyboard>();
            mouse = InputSystem.AddDevice<Mouse>();
        }

        IEnumerator Suite()
        {
            do
            {
                profile = Path.Combine(directory, "refuge-cycle-" + (report.cycles + 1) + ".json");
                report.profile = profile;
                yield return Journey();
                report.cycles++;
                if (!endurance || sampledSeconds >= 300) break;
                if (report.cycles >= 10) throw new InvalidOperationException("No se completaron 300 segundos de juego medidos.");
                yield return Press(Key.Enter);
            } while (true);
            if (endurance) CheckThat(sampledSeconds >= 300 && frameTimes.Count / sampledSeconds >= 30,
                "Estabilidad local: al menos 300 segundos de juego y 30 FPS medios bajo límite de 60 FPS");
        }

        void Update()
        {
            if (report == null || session == null || !session.IsRunning) { wasRunning = false; return; }
            if (!wasRunning) { wasRunning = true; warmUntil = Time.realtimeSinceStartup + .5f; }
            if (Time.realtimeSinceStartup < warmUntil || frameTimes.Count >= 1000000) return;
            var duration = Time.unscaledDeltaTime;
            if (duration <= 0 || float.IsNaN(duration) || float.IsInfinity(duration)) return;
            frameTimes.Add(duration); sampledSeconds += duration;
            if (frameTimes.Count % 60 == 0) peakMemory = Math.Max(peakMemory, Profiler.GetTotalAllocatedMemoryLong());
        }

        void OnLog(string message, string trace, LogType type)
        {
            if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert)
                report.errors.Add(message + "\n" + trace);
        }
        void CheckThat(bool condition, string name)
        {
            report.checks.Add(new Check { name = name, passed = condition, seconds = Time.realtimeSinceStartup - started,
                health = session != null ? session.health.Current : 0, kills = session != null ? session.Kills : 0,
                position = session != null ? session.player.transform.position.ToString() : "" });
            Debug.Log("FINAL_DAY_JOURNEY_CHECK: " + name + " = " + condition);
            if (!condition) throw new InvalidOperationException(name);
        }

        void Queue(Key[] keys = null, Vector2 look = default, bool fire = false)
        {
            keyboard.MakeCurrent(); mouse.MakeCurrent();
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys ?? Array.Empty<Key>()));
            var state = new MouseState { position = new Vector2(Screen.width / 2f, Screen.height / 2f), delta = look };
            if (fire) state = state.WithButton(MouseButton.Left);
            InputSystem.QueueStateEvent(mouse, state);
        }
        IEnumerator Press(Key key)
        {
            Queue(new[] { key }); yield return null;
            Queue(); yield return null; yield return null;
        }
        IEnumerator Idle(float seconds)
        {
            var until = Time.realtimeSinceStartup + seconds;
            while (Time.realtimeSinceStartup < until) { Queue(); yield return null; }
        }

        IEnumerator AttachSession()
        {
            yield return null; yield return null;
            session = SurvivalSession.Instance;
            CheckThat(session != null && session.State == ExpeditionState.Title, "Escena y menú inicial disponibles");
            session.progress.Initialize(new RefugeStore(profile));
            CheckThat(session.progress.CanWrite, "Perfil de diagnóstico permite escritura aislada");
        }

        IEnumerator Journey()
        {
            yield return AttachSession();
            CaptureFrame("01-inicio");
            CheckThat(session.progress.Data.expeditions == 0, "El perfil aislado comienza vacío");
            yield return Press(Key.Enter);
            CheckThat(session.IsRunning, "Enter inicia la expedición en el Player");
            yield return Press(Key.I);
            CheckThat(session.InventoryOpen && Time.timeScale == 0, "I abre inventario y detiene el juego");
            CaptureFrame("02-inventario");
            yield return Press(Key.I);
            yield return Press(Key.Escape);
            CheckThat(session.Paused, "Esc pausa la expedición");
            yield return Press(Key.Escape);
            CheckThat(session.IsRunning, "Esc reanuda la expedición");
            yield return Press(Key.Digit2);
            CheckThat(session.view.Mode == ViewMode.ThirdPerson, "Segunda cámara disponible en el Player");
            yield return Press(Key.Digit3);
            CheckThat(session.view.Mode == ViewMode.Tactical, "Cámara táctica disponible en el Player");
            yield return Press(Key.Digit1);
            yield return Press(Key.F);
            CheckThat(session.view.TorchOn, "Linterna disponible en el Player");

            var key = FindPickup("house-key");
            yield return Walk(new Vector3(-9.5f, 0, -4.5f));
            yield return Use(key);
            CheckThat(session.backpack.Count("house-key") == 1, "Llave recogida mediante E y alcance real");
            var door = FindKeyDoor();
            yield return Walk(new Vector3(-7, 0, -4));
            yield return Use(door);
            CheckThat(door.IsOpen, "Puerta de la casa abierta con la llave");
            yield return Idle(.8f); // NavMesh carving must settle after the hinge moves.
            yield return Walk(new Vector3(-7, 0, .5f));
            var supplies = FindSupply("bandage");
            yield return Walk(new Vector3(-5, 0, 1));
            yield return Use(supplies);
            CheckThat(session.backpack.Count("bandage") >= 2, "Armario registrado manteniendo E");
            yield return Walk(new Vector3(-10, 0, .5f));
            var medkit = FindPickup("medkit", new Vector3(-10, 1, 1));
            yield return Use(medkit);
            yield return Walk(new Vector3(-10, 0, 5.1f));
            yield return Use(FindSupply("scrap", new Vector3(-10, .4f, 6.3f)));
            CheckThat(session.backpack.Count("scrap") >= 4, "Piezas recuperadas desde el contenedor de la casa");
            yield return Walk(new Vector3(-4.3f, 0, 5));
            yield return Use(FindPickup("radio"));
            CheckThat(session.HasSupplies, "Misión completada con botín del escenario sin inyectarlo");
            yield return Walk(new Vector3(0, 0, -18));
            var until = Time.realtimeSinceStartup + 3;
            while (!session.Won && Time.realtimeSinceStartup < until) { Queue(); yield return null; }
            CheckThat(session.Won, "Trigger real completa la expedición caminada");
            CaptureFrame("03-victoria");
            CheckThat(session.Kills > 0, "Combate con enemigos activos durante el recorrido");
            var bank = session.progress.Data.Copy();
            CheckThat(bank.expeditions == 1 && bank.scrap >= 4 && bank.bandages >= 2 && bank.radios == 1,
                "La extracción acredita suministros y estadísticas en disco");
            CheckThat(new RefugeStore(profile).TryLoad(out var saved, out _) && saved.expeditions == 1,
                "El archivo guardado se puede leer tras la victoria");

            yield return Press(Key.Enter);
            yield return AttachSession();
            CheckThat(session.progress.Data.expeditions == 1 && session.progress.Data.scrap == bank.scrap,
                "Reinicio de escena conserva el almacén de la salida anterior");
            yield return Press(Key.Enter);
            yield return Walk(new Vector3(2, 0, -18.7f), false);
            var bench = FindStation(true);
            yield return Use(bench);
            CheckThat(session.progress.Data.scrap == bank.scrap - 2 && session.progress.Data.bandages == bank.bandages - 2
                && session.progress.Data.medkits == bank.medkits + 1, "Fabricación mediante estación conserva el costo");
            yield return Walk(new Vector3(-2, 0, -21), false);
            var carried = session.backpack.Count("medkit");
            yield return Use(FindStation(false));
            CheckThat(session.backpack.Count("medkit") == carried + 1 && session.progress.Data.medkits == bank.medkits,
                "Retirada mediante estación conserva botiquines entre almacén y mochila");

            var beforeDeath = session.progress.Data.Copy();
            var victim = session.zombies[0];
            yield return Walk(victim.transform.position, false, true);
            until = Time.realtimeSinceStartup + 35;
            while (!session.Ended && Time.realtimeSinceStartup < until) { Queue(); yield return null; }
            CheckThat(session.State == ExpeditionState.Defeat, "Un enemigo activo puede provocar derrota real");
            CheckThat(new RefugeStore(profile).TryLoad(out saved, out _) && saved.expeditions == beforeDeath.expeditions
                && saved.scrap == beforeDeath.scrap, "La derrota no modifica el almacén ya guardado");
        }

        void CaptureFrame(string name)
        {
            if (screenshots && report.cycles == 0) ScreenCapture.CaptureScreenshot(Path.Combine(directory, name + ".png"));
        }

        IEnumerator Walk(Vector3 destination, bool defend = true, bool allowDefeat = false)
        {
            var deadline = Time.realtimeSinceStartup + 40;
            while (FlatDistance(session.player.transform.position, destination) > .32f)
            {
                if (session.Won) yield break;
                if (allowDefeat && session.State == ExpeditionState.Defeat) yield break;
                if (!session.IsRunning) throw new InvalidOperationException("Recorrido interrumpido: " + session.State);
                if (Time.realtimeSinceStartup > deadline) throw new InvalidOperationException("No pudo caminar hasta " + destination + "; posición " + session.player.transform.position);
                if (defend) yield return Defend();
                var start = session.player.transform.position;
                if (!NavMesh.SamplePosition(destination, out var target, 1.1f, NavMesh.AllAreas)
                    || !NavMesh.CalculatePath(start, target.position, NavMesh.AllAreas, path)
                    || path.status != NavMeshPathStatus.PathComplete) throw new InvalidOperationException("Ruta de navegación incompleta: " + destination);
                var corner = destination;
                foreach (var point in path.corners) if (FlatDistance(start, point) > .28f) { corner = point; break; }
                var offset = corner - start;
                var yaw = Mathf.Atan2(offset.x, offset.z) * Mathf.Rad2Deg;
                var delta = Mathf.DeltaAngle(session.view.Yaw, yaw);
                Queue(new[] { Key.W }, new Vector2(delta / .11f, 0)); yield return null;
                Queue(new[] { Key.W }); yield return null;
            }
            Queue(); yield return null; yield return null;
        }

        IEnumerator Aim(Vector3 point)
        {
            var offset = point - session.player.EyePosition;
            var yaw = Mathf.Atan2(offset.x, offset.z) * Mathf.Rad2Deg;
            var desiredPitch = -Mathf.Atan2(offset.y, new Vector2(offset.x, offset.z).magnitude) * Mathf.Rad2Deg;
            // Derive the current pitch from the real camera, without setting ViewRig fields.
            var pitch = Mathf.DeltaAngle(0, session.view.ViewCamera.transform.eulerAngles.x);
            Queue(look: new Vector2(Mathf.DeltaAngle(session.view.Yaw, yaw) / .11f, (pitch - desiredPitch) / .11f));
            yield return null;
            Queue(); yield return null; yield return null;
        }

        IEnumerator Use(WorldInteractable target)
        {
            if (target == null) throw new InvalidOperationException("Falta una interacción del recorrido.");
            var collider = target.GetComponentInChildren<Collider>();
            yield return Aim(collider.bounds.center);
            var until = Time.realtimeSinceStartup + target.HoldDuration + .25f;
            while (Time.realtimeSinceStartup < until)
            {
                if (!session.IsRunning) throw new InvalidOperationException("La partida se detuvo durante " + target.name);
                Queue(new[] { Key.E }); yield return null;
            }
            Queue(); yield return null; yield return null;
            Debug.Log("FINAL_DAY_JOURNEY_USE: " + target.name + "; " + session.Notice);
        }

        IEnumerator Defend()
        {
            var until = Time.realtimeSinceStartup + 35;
            while (true)
            {
                ZombieBrain nearest = null;
                var distance = 7.5f;
                foreach (var zombie in session.zombies)
                {
                    if (zombie == null || zombie.Health == null || zombie.Health.IsDead) continue;
                    var d = Vector3.Distance(zombie.transform.position, session.player.transform.position);
                    if (d >= distance) continue;
                    var offset = zombie.transform.position + Vector3.up * 1.1f - session.player.EyePosition;
                    if (!Physics.Raycast(session.player.EyePosition, offset.normalized, out var hit, 9,
                        Physics.DefaultRaycastLayers & ~(1 << 9), QueryTriggerInteraction.Ignore)
                        || hit.collider.GetComponentInParent<ZombieBrain>() != zombie) continue;
                    nearest = zombie; distance = d;
                }
                if (nearest == null) yield break;
                if (!session.IsRunning || Time.realtimeSinceStartup > until) throw new InvalidOperationException("Combate automático interrumpido.");
                if (session.health.Current <= 55 && session.backpack.Count("medkit") > 0) yield return Press(Key.H);
                if (session.combat.Magazine == 0)
                {
                    if (session.combat.Reserve == 0) throw new InvalidOperationException("Se agotó la munición durante el recorrido.");
                    yield return Press(Key.R);
                    yield return Idle(1.5f);
                }
                yield return Aim(nearest.transform.position + Vector3.up * 1.1f);
                Queue(fire: true); yield return null;
                yield return Idle(.26f);
            }
        }

        static float FlatDistance(Vector3 a, Vector3 b) => Vector2.Distance(new Vector2(a.x, a.z), new Vector2(b.x, b.z));
        LootPickup FindPickup(string id, Vector3? near = null)
        {
            LootPickup best = null; var distance = float.MaxValue;
            foreach (var item in FindObjectsByType<LootPickup>(FindObjectsSortMode.None))
            {
                if (item.itemId != id) continue;
                var d = near.HasValue ? Vector3.Distance(item.transform.position, near.Value) : 0;
                if (d < distance) { best = item; distance = d; }
            }
            return best;
        }
        SupplyContainer FindSupply(string id, Vector3? near = null)
        {
            SupplyContainer best = null; var distance = float.MaxValue;
            foreach (var item in FindObjectsByType<SupplyContainer>(FindObjectsSortMode.None))
            {
                if (item.itemId != id) continue;
                var d = near.HasValue ? Vector3.Distance(item.transform.position, near.Value) : 0;
                if (d < distance) { best = item; distance = d; }
            }
            return best;
        }
        HouseDoor FindKeyDoor()
        {
            foreach (var door in FindObjectsByType<HouseDoor>(FindObjectsSortMode.None)) if (door.requiresKey) return door;
            return null;
        }
        RefugeStation FindStation(bool workbench)
        {
            foreach (var station in FindObjectsByType<RefugeStation>(FindObjectsSortMode.None)) if (station.workbench == workbench) return station;
            return null;
        }

        void Finish(bool success, string failure)
        {
            // Persisting diagnostics can fail for the same I/O reasons being
            // investigated. Never leave the direct CMD launcher waiting for us.
            var exitCode = 1;
            try
            {
                if (report == null) report = new Report();
                frameTimes.Sort();
                report.sampledFrames = frameTimes.Count; report.gameplaySeconds = sampledSeconds;
                report.averageFps = sampledSeconds > 0 ? frameTimes.Count / sampledSeconds : 0;
                report.p95Milliseconds = Percentile(.95f) * 1000; report.p99Milliseconds = Percentile(.99f) * 1000;
                report.peakUnityMb = peakMemory / (1024d * 1024);
                report.finishedUtc = DateTime.UtcNow.ToString("O"); report.result = success ? "Passed" : "Failed";
                report.failure = failure; report.exitCode = success ? 0 : 1;
                var output = Path.Combine(directory, "resultado.json");
                File.WriteAllText(output, JsonUtility.ToJson(report, true));
                Debug.Log("FINAL_DAY_STANDALONE_QA: " + report.result + "; " + output);
                exitCode = report.exitCode;
            }
            catch (Exception ex)
            {
                if (report != null) { report.result = "Failed"; report.exitCode = 1; }
                Debug.LogError("FINAL_DAY_STANDALONE_QA: Failed; no se pudo escribir el informe. " + ex);
            }
            finally { Application.Quit(exitCode); }
        }
        float Percentile(float p) => frameTimes.Count == 0 ? 0 : frameTimes[Mathf.Clamp(Mathf.CeilToInt(frameTimes.Count * p) - 1, 0, frameTimes.Count - 1)];
        void OnDestroy()
        {
            Application.logMessageReceived -= OnLog;
            if (keyboard != null && keyboard.added) InputSystem.RemoveDevice(keyboard);
            if (mouse != null && mouse.added) InputSystem.RemoveDevice(mouse);
            if (hasPreviousBackground) InputSystem.settings.backgroundBehavior = previousBackground;
        }
    }
}
