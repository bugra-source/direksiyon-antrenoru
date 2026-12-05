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

        [Tooltip("Ortografik kameranın yerden yüksekliği (m).")]
        public float topDownHeight = 30f;
    }
}
