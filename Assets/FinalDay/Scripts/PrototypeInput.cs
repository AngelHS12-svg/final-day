using UnityEngine;
using UnityEngine.InputSystem;

namespace FinalDay
{
    // Gameplay reads this component rather than a particular keyboard or touch device.
    [DefaultExecutionOrder(-200)]
    public sealed class PrototypeInput : MonoBehaviour
    {
        public Vector2 Move { get; private set; }
        public Vector2 Look { get; private set; }
        public bool Sprint { get; private set; }
        public bool Interact { get; private set; }
        public bool Flashlight { get; private set; }
        public bool Inventory { get; private set; }
        public bool CycleView { get; private set; }
        public int RequestedView { get; private set; } = -1;
        public bool Menu { get; private set; }
        public bool InteractHeld { get; private set; }
        public bool Fire { get; private set; }
        public bool Reload { get; private set; }
        public bool Heal { get; private set; }
        public bool SwitchWeapon { get; private set; }
        public bool Confirm { get; private set; }

        void Update()
        {
            var keyboard = Keyboard.current;
            var mouse = Mouse.current;
            var pad = Gamepad.current;
            var move = Vector2.zero;
            if (keyboard != null)
            {
                move.x = (keyboard.dKey.isPressed ? 1 : 0) - (keyboard.aKey.isPressed ? 1 : 0);
                move.y = (keyboard.wKey.isPressed ? 1 : 0) - (keyboard.sKey.isPressed ? 1 : 0);
            }
            if (pad != null && pad.leftStick.ReadValue().sqrMagnitude > move.sqrMagnitude)
                move = pad.leftStick.ReadValue();
            Move = Vector2.ClampMagnitude(move, 1);
            Look = mouse != null ? mouse.delta.ReadValue() * .11f : Vector2.zero;
            if (pad != null) Look += pad.rightStick.ReadValue() * (110 * Time.unscaledDeltaTime);
            Sprint = (keyboard != null && keyboard.leftShiftKey.isPressed) || (pad != null && pad.leftStickButton.isPressed);
            Interact = (keyboard != null && keyboard.eKey.wasPressedThisFrame) || (pad != null && pad.buttonSouth.wasPressedThisFrame);
            Flashlight = (keyboard != null && keyboard.fKey.wasPressedThisFrame) || (pad != null && pad.buttonWest.wasPressedThisFrame);
            Inventory = (keyboard != null && keyboard.iKey.wasPressedThisFrame) || (pad != null && pad.selectButton.wasPressedThisFrame);
            CycleView = (keyboard != null && keyboard.vKey.wasPressedThisFrame) || (pad != null && pad.rightShoulder.wasPressedThisFrame);
            Menu = (keyboard != null && keyboard.escapeKey.wasPressedThisFrame) || (pad != null && pad.startButton.wasPressedThisFrame);
            RequestedView = keyboard == null ? -1 : keyboard.digit1Key.wasPressedThisFrame ? 0
                : keyboard.digit2Key.wasPressedThisFrame ? 1 : keyboard.digit3Key.wasPressedThisFrame ? 2 : -1;
            InteractHeld = (keyboard != null && keyboard.eKey.isPressed) || (pad != null && pad.buttonSouth.isPressed);
            Fire = (mouse != null && mouse.leftButton.wasPressedThisFrame) || (pad != null && pad.rightTrigger.wasPressedThisFrame);
            Reload = (keyboard != null && keyboard.rKey.wasPressedThisFrame) || (pad != null && pad.buttonNorth.wasPressedThisFrame);
            Heal = (keyboard != null && keyboard.hKey.wasPressedThisFrame) || (pad != null && pad.dpad.up.wasPressedThisFrame);
            SwitchWeapon = (keyboard != null && keyboard.qKey.wasPressedThisFrame) || (pad != null && pad.leftShoulder.wasPressedThisFrame);
            Confirm = keyboard != null && keyboard.enterKey.wasPressedThisFrame;
        }
    }
}
