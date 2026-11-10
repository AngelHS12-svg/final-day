using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace FinalDay
{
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
        public string ProgressNotice { get; private set; } = "";
        readonly string extractionId=System.Guid.NewGuid().ToString("N");
        public bool Started { get; private set; }
        public bool Paused { get; private set; }
        public bool InventoryOpen { get; private set; }
        public bool Won { get; private set; }
        public bool Ended => Won || health.IsDead;
        public bool IsRunning => Started && !Paused && !InventoryOpen && !Ended;
        public int Kills { get; set; }
        public float Elapsed { get; private set; }
        public string Prompt { get; private set; }
        public string Notice { get; private set; }
        public float SearchProgress { get; private set; }
        public int LastMenuFrame { get; private set; } = -100;
        public bool HasSupplies => backpack.Count("scrap") >= 4 && backpack.Count("bandage") >= 2 && backpack.Count("radio") >= 1;
        public string Objective => $"PIEZAS  {Mathf.Min(4, backpack.Count("scrap"))}/4    VENDAS  {Mathf.Min(2, backpack.Count("bandage"))}/2\nRADIO  {Mathf.Min(1, backpack.Count("radio"))}/1    →    REGRESA AL REFUGIO";
        WorldInteractable searching;
        float noticeUntil;

        void Awake() { Instance = this; }
        void Start() { player.ControlsBlocked = true; ApplyPause(); }

        public void Begin()
        {
            LastMenuFrame = Time.frameCount;
            Started = true;
            Paused = false;
            Say("Busca una llave sobre la mesa del porche. F enciende la linterna.", 7);
            ApplyPause();
        }

        public void Resume() { LastMenuFrame = Time.frameCount; Paused = false; InventoryOpen = false; ApplyPause(); }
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
                var directory = System.IO.Path.Combine(System.IO.Directory.GetParent(Application.dataPath).FullName, "Capturas");
                System.IO.Directory.CreateDirectory(directory);
                ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(directory, "FinalDay-" + System.DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".png"));
                Say("Captura guardada en la carpeta Capturas.");
            }
            var input = player.Input;
            if (input.Confirm) { if (!Started) Begin(); else if (Ended) Restart(); else if (Paused) Resume(); }
            if (Started && !Ended && input.Menu)
            {
                if (InventoryOpen) InventoryOpen = false;
                else Paused = !Paused;
            }
            if (Started && !Ended && !Paused && input.Inventory) InventoryOpen = !InventoryOpen;
            player.ControlsBlocked = !IsRunning;
            ApplyPause();
            Prompt = string.Empty;
            if (Time.unscaledTime > noticeUntil) Notice = string.Empty;
            if (!IsRunning) { searching = null; SearchProgress = 0; return; }
            Elapsed += Time.deltaTime;
            if (input.Heal) UseMedkit();
            Interact(input);
            var ammo = backpack.Count("ammo");
            if (ammo > 0 && backpack.TryRemove("ammo", ammo)) combat.AddAmmo(ammo);
            if (HasSupplies && Vector3.Distance(player.transform.position, refuge.position) < 2.6f)
            {
                Won = true;
                if(progress!=null) { progress.RecordExtraction(extractionId,backpack,Kills,Elapsed,out var saved); ProgressNotice=saved; }
                DemoAudio.Play("pickup", player.transform.position, .5f);
                ApplyPause();
            }
            if (player.transform.position.y < -5) health.Damage(1000);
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
            Time.timeScale = IsRunning ? 1 : 0;
            var free = !IsRunning || view.Mode == ViewMode.Tactical;
            Cursor.lockState = free ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = free;
        }

        void OnDestroy()
        {
            Time.timeScale = 1;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            if (Instance == this) Instance = null;
        }
    }
}
