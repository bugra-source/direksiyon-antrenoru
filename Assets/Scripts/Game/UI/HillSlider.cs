using UnityEngine;

namespace Ehliyet.Game.UI
{
    /// <summary>
    /// Tek yokuş kaydırıcısı (0..1). Göreli: dokunulan noktaya atlamaz, parmak yukarı sürüklendikçe
    /// artar. Parmak kalkınca en alta (tut) döner.
    /// </summary>
    public sealed class HillSlider : PointerSlider
    {
        [SerializeField] private RectTransform knob;

        private float _value;
        private float _anchor;

        public float Value => IsHeld ? _value : 0f;

        public void ResetValue()
        {
            Release();
            _value = 0f;
            Display(0f);
        }

        /// <summary>Düğmeyi etkin komutta gösterir (parmak ya da klavye).</summary>
        public void Display(float value)
        {
            var y = AnchorFor(value);
            knob.anchorMin = new Vector2(knob.anchorMin.x, y);
            knob.anchorMax = new Vector2(knob.anchorMax.x, y);
        }

        /// <summary>Kaydırıcı değerinin çubuk içindeki yüksekliği (bölge bantlarını yerleştirmek için).</summary>
        public float AnchorFor(float value) => Mathf.Lerp(endPadding, 1f - endPadding, value);

        protected override void OnPointer(Vector2 unclamped, bool began)
        {
            // Parmak başlangıç noktasının altına inerse nokta onunla taşınır: yukarı dönüş hemen etki eder.
            if (began || unclamped.y < _anchor) _anchor = unclamped.y;
            _value = Mathf.Clamp01(unclamped.y - _anchor);
            if (unclamped.y - _anchor > 1f) _anchor = unclamped.y - 1f;
            Display(_value);
        }

        protected override void OnPointerAt(Vector2 normalized)
        {
        }
    }
}
