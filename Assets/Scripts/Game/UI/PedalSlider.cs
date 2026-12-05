using UnityEngine;

namespace Ehliyet.Game.UI
{
    /// <summary>Dikey pedal sürgüsü: yukarı = daha çok basılı. Bırakınca verilen hızla sıfıra döner.</summary>
    public sealed class PedalSlider : PointerSlider
    {
        [SerializeField] private RectTransform fill;

        /// <summary>0 bırakılmış .. 1 tam basılı.</summary>
        public float Value { get; private set; }

        public void Tick(float deltaTime, float releaseRate)
        {
            if (!IsHeld) Value = Mathf.MoveTowards(Value, 0f, releaseRate * deltaTime);
            Draw();
        }

        public void ResetValue()
        {
            Release();
            Value = 0f;
            Draw();
        }

        protected override void OnPointerAt(Vector2 normalized)
        {
            Value = normalized.y;
            Draw();
        }

        private void Draw() => fill.anchorMax = new Vector2(fill.anchorMax.x, Value);
    }
}
