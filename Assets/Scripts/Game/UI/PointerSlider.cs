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
            Read(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (_pointerId == eventData.pointerId) Read(eventData);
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

        private void Read(PointerEventData eventData)
        {
            var rectTransform = (RectTransform)transform;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, eventData.position,
                    eventData.pressEventCamera, out var local))
                return;

            var rect = rectTransform.rect;
            OnPointerAt(new Vector2(
                Mathf.InverseLerp(endPadding, 1f - endPadding, (local.x - rect.xMin) / rect.width),
                Mathf.InverseLerp(endPadding, 1f - endPadding, (local.y - rect.yMin) / rect.height)));
        }
    }
}
