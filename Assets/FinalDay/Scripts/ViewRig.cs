using UnityEngine;

namespace FinalDay
{
    public enum ViewMode { FirstPerson, ThirdPerson, Tactical }

    public sealed class ViewRig : MonoBehaviour
    {
        public SurvivorController player;
        public Renderer body;
        public GameObject bodyRoot;
        public Light torch;
        public Camera ViewCamera { get; private set; }
        public ViewMode Mode { get; private set; }
        public float Yaw { get; private set; }
        public bool TorchOn => torch != null && torch.enabled;
        public string ModeLabel => Mode == ViewMode.FirstPerson ? "PRIMERA PERSONA"
            : Mode == ViewMode.ThirdPerson ? "TERCERA PERSONA" : "VISTA TÁCTICA";
        float pitch;

        void Awake()
        {
            ViewCamera = GetComponent<Camera>();
            if (player != null) { player.View = this; Yaw = player.transform.eulerAngles.y; }
            SetMode(ViewMode.FirstPerson);
        }

        public void SetMode(ViewMode mode)
        {
            Mode = mode;
            if (mode == ViewMode.Tactical) Yaw = 0;
            if (body != null) body.enabled = mode != ViewMode.FirstPerson;
            if (bodyRoot != null) bodyRoot.SetActive(mode != ViewMode.FirstPerson);
        }

        void LateUpdate()
        {
            if (player == null) return;
            var input = player.Input;
            if (!player.ControlsBlocked)
            {
                if (input.CycleView) SetMode((ViewMode)(((int)Mode + 1) % 3));
                if (input.RequestedView >= 0) SetMode((ViewMode)input.RequestedView);
                if (input.Flashlight && torch != null) torch.enabled = !torch.enabled;
                // Tactical view keeps a stable north-up orientation and a free pointer.
                if (Mode != ViewMode.Tactical)
                {
                    Yaw += input.Look.x;
                    pitch = Mathf.Clamp(pitch - input.Look.y, -65, 70);
                }
            }
            if (Mode == ViewMode.Tactical) Yaw = 0;
            var rotation = Mode == ViewMode.Tactical ? Quaternion.Euler(62, 0, 0) : Quaternion.Euler(pitch, Yaw, 0);
            var anchor = player.EyePosition;
            var distance = Mode == ViewMode.FirstPerson ? 0 : Mode == ViewMode.ThirdPerson ? 3.4f : 11;
            var desired = anchor - rotation * Vector3.forward * distance;
            if (distance > 0 && Physics.SphereCast(anchor, .18f, (desired - anchor).normalized,
                    out var hit, distance, Physics.DefaultRaycastLayers & ~(1 << 9), QueryTriggerInteraction.Ignore))
                desired = anchor + (desired - anchor).normalized * Mathf.Max(.05f, hit.distance - .08f);
            transform.SetPositionAndRotation(desired, rotation);
            if (torch != null)
            {
                var aim = Mode == ViewMode.Tactical ? player.transform.rotation : rotation;
                torch.transform.SetPositionAndRotation(anchor + aim * new Vector3(.18f, -.15f, .15f), aim);
            }
        }
    }
}
