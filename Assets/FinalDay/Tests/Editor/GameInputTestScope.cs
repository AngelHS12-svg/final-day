using System;
using UnityEngine.InputSystem;

namespace FinalDay.Tests
{
    // The Test Runner can own editor focus. Keep synthetic devices routed to the game
    // for the duration of these integration tests, then restore the user's settings.
    internal sealed class GameInputTestScope : IDisposable
    {
        readonly InputSettings.EditorInputBehaviorInPlayMode editorBehavior;
        readonly InputSettings.BackgroundBehavior backgroundBehavior;
        public GameInputTestScope()
        {
            editorBehavior=InputSystem.settings.editorInputBehaviorInPlayMode;
            backgroundBehavior=InputSystem.settings.backgroundBehavior;
            InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
        }
        public void Dispose()
        {
            InputSystem.settings.editorInputBehaviorInPlayMode=editorBehavior;
            InputSystem.settings.backgroundBehavior=backgroundBehavior;
        }
    }
}
