using UnityEngine;
using UnityEngine.EventSystems;

namespace Ehliyet.Game.UI
{
    /// <summary>
    /// Parmak değdiği anda sayılan düğme (fren aç/kapa): uGUI Button gibi parmağın kalkmasını beklemez.
    /// </summary>
    public sealed class TapButton : MonoBehaviour, IPointerDownHandler
    {
        private bool _tapped;

        public void OnPointerDown(PointerEventData eventData) => _tapped = true;

        /// <summary>Son çağrıdan beri dokunulduysa true.</summary>
        public bool TryConsume()
        {
            var tapped = _tapped;
            _tapped = false;
            return tapped;
        }

        private void OnDisable() => _tapped = false;
    }
}
