using UnityEngine;

namespace Ehliyet.Game.Settings
{
    /// <summary>Kamera modlarının ayarları. Değerler asset'te değiştirilir.</summary>
    [CreateAssetMenu(menuName = "Ehliyet/Camera Settings", fileName = "CameraSettings")]
    public sealed class CameraSettings : ScriptableObject
    {
        [Header("Üstten (Hoca) görünüm")]
        [Tooltip("Görüş alanının çevresinde bırakılan pay (m).")]
        public float topDownMargin = 0.8f;

        [Tooltip("Ekranın üstünde kontrollere ayrılan oran (0..1).")]
        [Range(0f, 0.4f)] public float topDownTopInset = 0.16f;

        [Tooltip("Ekranın altında kontrollere ayrılan oran (0..1).")]
        [Range(0f, 0.4f)] public float topDownBottomInset = 0.22f;

        [Tooltip("Ortografik kameranın yerden yüksekliği (m).")]
        public float topDownHeight = 30f;
    }
}
