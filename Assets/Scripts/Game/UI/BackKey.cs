using UnityEngine.InputSystem;

namespace Ehliyet.Game.UI
{
    /// <summary>Android geri tuşu Input System'de klavyenin Escape tuşu olarak okunur.</summary>
    public static class BackKey
    {
        public static bool WasPressed =>
            Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
    }
}
