using UnityEngine;
using UnityEngine.EventSystems;

namespace Ehliyet.Game.UI
{
    /// <summary>
    /// Hem basılı tutma (<see cref="IsHeld"/>) hem dokunma (<see cref="TryConsumeTap"/>) bildiren düğme
    /// (omuza bak). Her parmak ayrı izlenir.
    /// </summary>
    public sealed class HoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        private bool _tapped;

        public bool IsHeld { get; private set; }

        public void OnPointerDown(PointerEventData eventData)
        {
            IsHeld = true;
            _tapped = true;
        }

        public void OnPointerUp(PointerEventData eventData) => IsHeld = false;

        /// <summary>Son çağrıdan beri dokunulduysa true (parmağın değdiği anda sayılır).</summary>
        public bool TryConsumeTap()
        {
            var tapped = _tapped;
            _tapped = false;
            return tapped;
        }

        private void OnDisable()
        {
            IsHeld = false;
            _tapped = false;
        }
    }
}
