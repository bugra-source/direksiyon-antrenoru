using UnityEngine;
using UnityEngine.EventSystems;

namespace Ehliyet.Game.UI
{
    /// <summary>
    /// Tek parmağı izleyen sürgü tabanı. Her sürgü kendi işaretçisini tutar,
    /// böylece direksiyon ve pedallar aynı anda kullanılabilir.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public abstract class PointerSlider : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [Tooltip("Uçlarda bu oranda pay: tam değere ulaşmak için kenara dokunmak gerekmesin.")]
        [SerializeField, Range(0f, 0.3f)] protected float endPadding = 0.1f;

        private int? _pointerId;

        protected bool IsHeld => _pointerId.HasValue;

        public void OnPointerDown(PointerEventData eventData)
        {
            // Son dokunan parmak devralır: "kalktı" olayı kaybolsa bile sürgü takılı kalmaz.
            _pointerId = eventData.pointerId;
            Read(eventData, true);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (_pointerId == eventData.pointerId) Read(eventData, false);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (_pointerId == eventData.pointerId) _pointerId = null;
        }

        protected void Release() => _pointerId = null;

        // Uygulama arka plana geçerse "parmak kalktı" olayı gelmeyebilir.
        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus) Release();
        }

        private void OnDisable() => Release();

        /// <summary>Parmağın sürgü içindeki konumu; her eksende 0..1.</summary>
        protected abstract void OnPointerAt(Vector2 normalized);

        /// <summary>
        /// Kırpılmamış konum; göreli sürgüler ezer. <paramref name="began"/> ilk dokunuşta true.
        /// </summary>
        protected virtual void OnPointer(Vector2 unclamped, bool began) =>
            OnPointerAt(new Vector2(Mathf.Clamp01(unclamped.x), Mathf.Clamp01(unclamped.y)));

        private void Read(PointerEventData eventData, bool began)
        {
            var rectTransform = (RectTransform)transform;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, eventData.position,
                    eventData.pressEventCamera, out var local))
                return;

            var rect = rectTransform.rect;
            var usable = 1f - 2f * endPadding;
            OnPointer(new Vector2(
                ((local.x - rect.xMin) / rect.width - endPadding) / usable,
                ((local.y - rect.yMin) / rect.height - endPadding) / usable), began);
        }
    }
}
