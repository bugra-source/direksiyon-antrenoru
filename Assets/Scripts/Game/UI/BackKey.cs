using UnityEngine.InputSystem;

namespace Ehliyet.Game.UI
{
    /// <summary>
    /// Android geri tuşu Input System'de klavyenin Escape tuşu olarak okunur. Eylem bütün klavyeleri
    /// dinler: Android'de birden çok klavye aygıtı vardır ve <c>Keyboard.current</c> yoklaması
    /// açılıştan sonraki ilk basışı kaçırır (telefonda görüldü).
    /// </summary>
    public static class BackKey
    {
        private static InputAction _action;

        public static bool WasPressed
        {
            get
            {
                if (_action == null)
                    _action = new InputAction("Back", InputActionType.Button, "<Keyboard>/escape");
                if (!_action.enabled) _action.Enable();
                return _action.WasPressedThisFrame();
            }
        }
    }
}
