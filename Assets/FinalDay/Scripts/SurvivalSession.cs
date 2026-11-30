using System;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace FinalDay
{
    public enum ExpeditionState { Title, Playing, Paused, Inventory, Victory, Defeat }

    [DefaultExecutionOrder(-100)]
    public sealed class SurvivalSession : MonoBehaviour
    {
        public static SurvivalSession Instance { get; private set; }
        public SurvivorController player;
        public Backpack backpack;
        public ViewRig view;
        public Vitality health;
        public PlayerCombat combat;
        public Transform refuge;
        public ZombieBrain[] zombies;
        public RefugeProgress progress;
        public ExtractionZone extractionZone;
        public string ProgressNotice { get; private set; } = "";
        readonly string extractionId=System.Guid.NewGuid().ToString("N");
        public ExpeditionState State { get; private set; } = ExpeditionState.Title;
        public event Action<ExpeditionState> StateChanged;
        public bool Started => State != ExpeditionState.Title;
        public bool Paused => State == ExpeditionState.Paused;
        public bool InventoryOpen => State == ExpeditionState.Inventory;
        public bool Won => State == ExpeditionState.Victory;
        public bool Ended => State == ExpeditionState.Victory || State == ExpeditionState.Defeat;
        public bool IsRunning => State == ExpeditionState.Playing && health != null && !health.IsDead;
        public int Kills { get; private set; }
        public float Elapsed { get; private set; }
        public string Prompt { get; private set; }
        public string Notice { get; private set; }
        public float SearchProgress { get; private set; }
        public int LastMenuFrame { get; private set; } = -100;
        public bool HasSupplies => backpack.Count("scrap") >= 4 && backpack.Count("bandage") >= 2 && backpack.Count("radio") >= 1;
        public string Objective => $"PIEZAS  {Mathf.Min(4, backpack.Count("scrap"))}/4    VENDAS  {Mathf.Min(2, backpack.Count("bandage"))}/2\nRADIO  {Mathf.Min(1, backpack.Count("radio"))}/1    →    REGRESA AL REFUGIO";
        WorldInteractable searching;
        float noticeUntil;
        float nextExtractionAttempt;

        void Awake() { Instance = this; }
        void Start()
        {
            if (health != null) health.Died += OnPlayerDied;
            ApplyPause();
        }

        public void Begin()
        {
            if (State != ExpeditionState.Title) return;
            ChangeState(ExpeditionState.Playing);
            Say("Busca una llave sobre la mesa del porche. F enciende la linterna.", 7);
        }

        public void Pause() { if (IsRunning) ChangeState(ExpeditionState.Paused); }
        public void Resume()
        {
            if (Paused || InventoryOpen) ChangeState(ExpeditionState.Playing);
        }
        public void ToggleInventory()
        {
            if (IsRunning) ChangeState(ExpeditionState.Inventory);
            else if (InventoryOpen) Resume();
        }
        void ChangeState(ExpeditionState next)
        {
            if (State == next) return;
            State = next;
            LastMenuFrame = Time.frameCount;
            searching = null;
            SearchProgress = 0;
            Prompt = string.Empty;
            ApplyPause();
            StateChanged?.Invoke(State);
        }
        void OnPlayerDied() { if (Started && !Ended) ChangeState(ExpeditionState.Defeat); }
        public void RegisterKill() { if (IsRunning && Kills < int.MaxValue) Kills++; }

        public void Quit()
        {
            if (Application.isEditor) { Say("En el editor, detén Play para salir."); return; }
            Application.Quit();
        }
        public void Restart()
        {
            Time.timeScale = 1;
            SceneManager.LoadScene(SceneManager.GetActiveScene().path);
        }

        void Update()
        {
            if (player == null || player.Input == null) return;
            if (Keyboard.current != null && Keyboard.current.f12Key.wasPressedThisFrame)
            {
                try
                {
                    var directory = Path.Combine(Application.persistentDataPath, "Capturas");
                    Directory.CreateDirectory(directory);
                    ScreenCapture.CaptureScreenshot(Path.Combine(directory, "FinalDay-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".png"));
                    Say("Captura guardada en: " + directory);
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                { Say("No se pudo crear la carpeta de capturas."); }
            }
            var input = player.Input;
            if (input.Confirm) { if (!Started) Begin(); else if (Ended) Restart(); else if (Paused) Resume(); }
            if (Started && !Ended && input.Menu)
            {
                if (InventoryOpen || Paused) Resume();
                else Pause();
            }
            if (input.Inventory) ToggleInventory();
            ApplyPause();
            Prompt = string.Empty;
            if (Time.unscaledTime > noticeUntil) Notice = string.Empty;
            if (!IsRunning) { searching = null; SearchProgress = 0; return; }
            Elapsed += Time.deltaTime;
            if (input.Heal) UseMedkit();
            Interact(input);
            var ammo = Mathf.Min(backpack.Count("ammo"), combat.ReserveSpace);
            if (ammo > 0 && backpack.TryRemove("ammo", ammo)) combat.AddAmmo(ammo);
            if (extractionZone != null) extractionZone.TryExtract();
            if (player.transform.position.y < -5) health.Damage(1000);
        }

        public bool TryCompleteExpedition()
        {
            if (!IsRunning || !HasSupplies || extractionZone == null || !extractionZone.ContainsPlayer
                || Time.unscaledTime < nextExtractionAttempt) return false;
            if (progress != null)
            {
                var saved = progress.RecordExtraction(extractionId, backpack, Kills, Elapsed, out var message);
                ProgressNotice = message;
                // Inspection and automated sessions deliberately disable disk writes.
                if (!saved && progress.CanWrite)
                {
                    Say(message, 5);
                    nextExtractionAttempt = Time.unscaledTime + 5;
                    return false;
                }
            }
            ChangeState(ExpeditionState.Victory);
            DemoAudio.Play("pickup", player.transform.position, .5f);
            return true;
        }

        void Interact(PrototypeInput input)
        {
            var camera = view.ViewCamera;
            if (camera == null) return;
            var ray = view.Mode == ViewMode.Tactical && Mouse.current != null
                ? camera.ScreenPointToRay(Mouse.current.position.ReadValue())
                : camera.ViewportPointToRay(new Vector3(.5f, .5f));
            WorldInteractable target = null;
            if (Physics.Raycast(ray, out var hit, 35, Physics.DefaultRaycastLayers & ~(1 << 9), QueryTriggerInteraction.Ignore))
            {
                var candidate = hit.collider.GetComponentInParent<WorldInteractable>();
                if (candidate != null && candidate.isActiveAndEnabled && ExplorationSession.CanReach(player.EyePosition, hit.point, 2.7f)) target = candidate;
            }
            if (target == null || target != searching || !input.InteractHeld) SearchProgress = 0;
            searching = target;
            if (target == null) return;
            Prompt = target.Prompt;
            if (target.HoldDuration > 0)
            {
                if (input.InteractHeld) SearchProgress += Time.deltaTime / target.HoldDuration;
                if (SearchProgress < 1) return;
                SearchProgress = 0;
            }
            else if (!input.Interact) return;
            Say(target.Use(backpack, player.transform));
            DemoAudio.Play("pickup", player.transform.position, .22f);
        }

        public void UseMedkit()
        {
            if (!IsRunning) return;
            if (health.IsDead || health.Current >= health.Maximum) { Say("Tu salud está completa."); return; }
            if (!backpack.TryRemove("medkit", 1)) { Say("No tienes botiquines. Busca cajas médicas."); return; }
            health.Heal(55);
            Say("Botiquín utilizado: +55 de salud.");
            DemoAudio.Play("pickup", player.transform.position);
        }

        public void Say(string text, float seconds = 3.5f) { Notice = text; noticeUntil = Time.unscaledTime + seconds; }
        public void EmitNoise(Vector3 point, float range)
        {
            if (zombies == null) return;
            foreach (var zombie in zombies) if (zombie != null) zombie.Hear(point, range);
        }

        void ApplyPause()
        {
            if (player != null) player.ControlsBlocked = !IsRunning;
            Time.timeScale = IsRunning ? 1 : 0;
            var free = !IsRunning || view == null || view.Mode == ViewMode.Tactical;
            Cursor.lockState = free ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = free;
        }

        void OnDestroy()
        {
            if (health != null) health.Died -= OnPlayerDied;
            Time.timeScale = 1;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            if (Instance == this) Instance = null;
        }
    }
}
