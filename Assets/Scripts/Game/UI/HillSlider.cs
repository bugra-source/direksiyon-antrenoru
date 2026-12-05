using UnityEngine;

namespace Ehliyet.Game.UI
{
    /// <summary>
    /// Yokuş kaydırıcısı (0..1), göreli: dokunulan noktaya atlamaz.
    /// <c>holdsValue</c> açıksa (debriyaj) parmak kalkınca yerinde kalır ve sonraki sürükleme oradan sürer;
    /// kapalıysa (gaz) sıfıra döner.
    /// </summary>
    public sealed class HillSlider : PointerSlider
    {
        [SerializeField] private RectTransform knob;
        [SerializeField] private bool holdsValue;

        private float _value;
        private float _anchor;
        private bool _changed;

        public float Value => holdsValue || IsHeld ? _value : 0f;

        /// <summary>Son çağrıdan beri parmakla değiştiyse yeni değeri verir.</summary>
        public bool TryConsume(out float value)
        {
            value = _value;
            var changed = _changed;
            _changed = false;
            return changed;
        }

        public void ResetValue()
        {
            Release();
            _value = 0f;
            _changed = false;
            Display(0f);
        }

        /// <summary>Düğmeyi etkin komutta gösterir (parmak ya da klavye).</summary>
        public void Display(float value)
        {
            if (!IsHeld) _value = value;
            var y = AnchorFor(value);
            knob.anchorMin = new Vector2(knob.anchorMin.x, y);
            knob.anchorMax = new Vector2(knob.anchorMax.x, y);
        }

        /// <summary>Değerin çubuk içindeki yüksekliği (işaretleri yerleştirmek için).</summary>
        public float AnchorFor(float value) => Mathf.Lerp(endPadding, 1f - endPadding, value);

        protected override void OnPointer(Vector2 unclamped, bool began)
        {
            if (began) _anchor = unclamped.y - (holdsValue ? _value : 0f);
            var value = unclamped.y - _anchor;
            // Uca dayanınca başlangıç noktası parmakla taşınır: geri dönüş hemen etki eder.
            if (value < 0f) _anchor = unclamped.y;
            else if (value > 1f) _anchor = unclamped.y - 1f;
            _value = Mathf.Clamp01(value);
            _changed = true;
            Display(_value);
        }

        protected override void OnPointerAt(Vector2 normalized)
        {
        }
    }
}
