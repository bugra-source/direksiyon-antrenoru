using UnityEngine;

namespace Ehliyet.Game.UI
{
    /// <summary>Yatay direksiyon sürgüsü. Bırakınca ortalamaz; düğme ortak direksiyon değerini gösterir.</summary>
    public sealed class SteerSlider : PointerSlider
    {
        [SerializeField] private RectTransform knob;

        [Tooltip("Ortaya bu kadar yakın dokunuş tam ortaya sayılır.")]
        [SerializeField, Range(0f, 0.2f)] private float centerSnap = 0.06f;

        private float? _pending;

        /// <summary>Son çağrıdan beri parmakla yeni değer verildiyse onu döner (-1 sol .. +1 sağ).</summary>
        public bool TryConsume(out float steer)
        {
            steer = _pending ?? 0f;
            var has = _pending.HasValue;
            _pending = null;
            return has;
        }

        public void Display(float steer)
        {
            var x = Mathf.Lerp(endPadding, 1f - endPadding, (steer + 1f) * 0.5f);
            knob.anchorMin = new Vector2(x, knob.anchorMin.y);
            knob.anchorMax = new Vector2(x, knob.anchorMax.y);
        }

        protected override void OnPointerAt(Vector2 normalized)
        {
            var steer = normalized.x * 2f - 1f;
            _pending = Mathf.Abs(steer) < centerSnap ? 0f : steer;
        }
    }
}
