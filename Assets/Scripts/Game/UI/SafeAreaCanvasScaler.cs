using UnityEngine;
using UnityEngine.UI;

namespace Ehliyet.Game.UI
{
    /// <summary>
    /// Tuvali, güvenli alan her ekranda en az <see cref="designSize"/> mantıksal birim olacak şekilde
    /// ölçekler: sahnedeki yerleşim 16:9'da ve çentikli ekranda taşmaz. Güvenli alana yerleştirme
    /// <see cref="SafeAreaFitter"/>'ın işi.
    /// </summary>
    [RequireComponent(typeof(CanvasScaler))]
    public sealed class SafeAreaCanvasScaler : MonoBehaviour
    {
        [Tooltip("Yerleşimin çizildiği boyut (mantıksal birim).")]
        [SerializeField] private Vector2 designSize = new Vector2(844f, 390f);

        private CanvasScaler _scaler;
        private Vector2 _applied;

        /// <summary>Tasarım boyutunun güvenli alana tümüyle sığdığı en büyük ölçek.</summary>
        public static float ScaleFor(Vector2 safeSize, Vector2 designSize) =>
            Mathf.Min(safeSize.x / designSize.x, safeSize.y / designSize.y);

        private void OnEnable()
        {
            _scaler = GetComponent<CanvasScaler>();
            _scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            _applied = Vector2.zero;
            Apply();
        }

        private void Update() => Apply();

        private void Apply()
        {
            var size = Screen.safeArea.size;
            if (size == _applied || size.x <= 0f || size.y <= 0f) return;
            _applied = size;
            _scaler.scaleFactor = ScaleFor(size, designSize);
        }
    }
}
