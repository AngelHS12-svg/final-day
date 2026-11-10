using UnityEngine;

namespace FinalDay
{
    [RequireComponent(typeof(CharacterController), typeof(PrototypeInput))]
    public sealed class SurvivorController : MonoBehaviour
    {
        public float walkSpeed = 3.2f;
        public float sprintSpeed = 5.3f;
        public bool ControlsBlocked { get; set; }
        public Vector3 EyePosition => transform.position + Vector3.up * 1.6f;
        public PrototypeInput Input { get; private set; }
        public ViewRig View { get; set; }
        CharacterController controller;
        float verticalSpeed;

        void Awake()
        {
            controller = GetComponent<CharacterController>();
            // Keep valid movement on short frames, including headless simulations.
            controller.minMoveDistance = 0;
            Input = GetComponent<PrototypeInput>();
        }

        void Update()
        {
            if (View == null) return;
            var move = ControlsBlocked ? Vector2.zero : Input.Move;
            var direction = Quaternion.Euler(0, View.Yaw, 0) * new Vector3(move.x, 0, move.y);
            if (!ControlsBlocked && (View.Mode != ViewMode.Tactical || direction.sqrMagnitude > .01f))
            {
                var targetYaw = View.Mode == ViewMode.Tactical
                    ? Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg : View.Yaw;
                transform.rotation = Quaternion.Euler(0, targetYaw, 0);
            }
            if (controller.isGrounded && verticalSpeed < 0) verticalSpeed = -2;
            verticalSpeed = Mathf.Max(verticalSpeed - 20 * Time.deltaTime, -35);
            var velocity = direction * (Input.Sprint ? sprintSpeed : walkSpeed);
            velocity.y = verticalSpeed;
            controller.Move(velocity * Time.deltaTime);
        }
    }
}
