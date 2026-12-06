using UnityEngine;
using UnityEngine.EventSystems;

namespace Ehliyet.Game.UI
{
    /// <summary>Basılı tutulduğu sürece açık olan düğme (omuza bak). Her parmak ayrı izlenir.</summary>
    public sealed class HoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        public bool IsHeld { get; private set; }

        public void OnPointerDown(PointerEventData eventData) => IsHeld = true;

        public void OnPointerUp(PointerEventData eventData) => IsHeld = false;

        private void OnDisable() => IsHeld = false;
    }
}
