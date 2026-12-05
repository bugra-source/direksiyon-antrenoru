using UnityEngine;

namespace Ehliyet.Game.UI
{
    /// <summary>Dikey hareket sürgüsü: yukarı ileri, aşağı geri; parmak kalkınca ortaya döner (dur).</summary>
    public sealed class MoveSlider : PointerSlider
    {
        [SerializeField] private RectTransform knob;

        private float _value;

        /// <summary>-1 (tam geri) .. +1 (tam ileri); parmak yoksa 0.</summary>
        public float Value => IsHeld ? _value : 0f;

        public void ResetValue()
        {
            Release();
            _value = 0f;
            Draw(0f);
        }

        /// <summary>Düğmeyi verilen komutta çizer (parmak ya da hoca gösterimi).</summary>
        public void Draw(float shown)
        {
            var y = Mathf.Lerp(endPadding, 1f - endPadding, (shown + 1f) * 0.5f);
            knob.anchorMin = new Vector2(knob.anchorMin.x, y);
            knob.anchorMax = new Vector2(knob.anchorMax.x, y);
        }

        protected override void OnPointerAt(Vector2 normalized)
        {
            _value = normalized.y * 2f - 1f;
            Draw(Value);
        }
    }
}
