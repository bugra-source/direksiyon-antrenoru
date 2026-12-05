using UnityEngine;

namespace Ehliyet.Game.UI
{
    /// <summary>Kontrolleri çentik ve yuvarlak köşelerin dışında tutar (Screen.safeArea).</summary>
    [RequireComponent(typeof(RectTransform))]
    public sealed class SafeAreaFitter : MonoBehaviour
    {
        private Rect _applied;

        private void Update()
        {
            var area = Screen.safeArea;
            if (area == _applied || Screen.width <= 0 || Screen.height <= 0) return;
            _applied = area;

            var rect = (RectTransform)transform;
            rect.anchorMin = new Vector2(area.xMin / Screen.width, area.yMin / Screen.height);
            rect.anchorMax = new Vector2(area.xMax / Screen.width, area.yMax / Screen.height);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
    }
}
