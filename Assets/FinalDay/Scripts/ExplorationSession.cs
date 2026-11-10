using UnityEngine;
using UnityEngine.InputSystem;

namespace FinalDay
{
    [DefaultExecutionOrder(-100)]
    public sealed class ExplorationSession : MonoBehaviour
    {
        public SurvivorController player;
        public Backpack backpack;
        public ViewRig view;
        public Transform refuge;
        public bool InventoryOpen { get; private set; }
        public bool Paused { get; private set; }
        public bool Complete { get; private set; }
        public string Prompt { get; private set; }
        public string Notice { get; private set; } = "Busca una llave junto a la entrada. V cambia de cámara.";
        public string Objective => Complete ? "EXPEDICIÓN COMPLETADA"
            : $"Recupera piezas ({Mathf.Min(backpack.Count("scrap"), 3)}/3) y vendas ({Mathf.Min(backpack.Count("bandage"), 2)}/2). Regresa al círculo del refugio.";
        float noticeUntil = 10;
        WorldInteractable target;

        void Start() { UpdateCursor(); }

        void Update()
        {
            var input = player.Input;
            if (input.Menu) { Paused = !Paused; InventoryOpen = false; }
            if (input.Inventory && !Paused) InventoryOpen = !InventoryOpen;
            player.ControlsBlocked = Paused || InventoryOpen;
            UpdateCursor();
            Prompt = string.Empty;
            target = null;
            if (Time.time > noticeUntil) Notice = string.Empty;
            if (player.ControlsBlocked) return;

            var camera = view.ViewCamera;
            Ray ray = view.Mode == ViewMode.Tactical && Mouse.current != null
                ? camera.ScreenPointToRay(Mouse.current.position.ReadValue())
                : camera.ViewportPointToRay(new Vector3(.5f, .5f));
            if (Physics.Raycast(ray, out var hit, 30, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                var candidate = hit.collider.GetComponentInParent<WorldInteractable>();
                if (candidate != null && CanReach(player.EyePosition, hit.point, 2.5f))
                {
                    target = candidate;
                    Prompt = candidate.Prompt;
                }
            }
            if (input.Interact && target != null)
            {
                Notice = target.Use(backpack, player.transform);
                noticeUntil = Time.time + 4;
                Prompt = string.Empty;
            }
            if (!Complete && backpack.Count("scrap") >= 3 && backpack.Count("bandage") >= 2
                && Vector3.Distance(player.transform.position, refuge.position) < 2)
            {
                Complete = true;
                Notice = "Suministros recuperados. Puedes seguir explorando y probando las cámaras.";
                noticeUntil = Time.time + 12;
            }
        }

        public static bool CanReach(Vector3 eye, Vector3 point, float range)
        {
            var direction = point - eye;
            return direction.sqrMagnitude <= range * range
                && !Physics.Raycast(eye, direction.normalized, Mathf.Max(0, direction.magnitude - .06f),
                    Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        }

        void UpdateCursor()
        {
            var free = Paused || InventoryOpen || view.Mode == ViewMode.Tactical;
            Cursor.lockState = free ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = free;
        }

        void OnDisable()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            if (player != null) player.ControlsBlocked = false;
        }
    }
}
