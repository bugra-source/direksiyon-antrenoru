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

        [Header("Araç izleyen üstten görünüm (ani fren)")]
        [Tooltip("Ortografik kameranın dikey yarı boyu (m).")]
        public float followHalfHeight = 9f;

        [Tooltip("Aracın önünde gösterilen pay: yarı genişliğin bu oranı kadar ileri bakar (0..1).")]
        [Range(0f, 0.9f)] public float followLookAhead = 0.45f;

        [Header("Kabin (sürücü gözü)")]
        [Tooltip("Yatay görüş açısı (derece).")]
        [Range(60f, 120f)] public float cabinHorizontalFov = 95f;

        [Tooltip("Bakışın aşağı eğimi (derece).")]
        [Range(0f, 25f)] public float cabinLookDown = 8f;

        public float cabinNearClip = 0.05f;
        public float cabinFarClip = 80f;
        public Color cabinSkyColor = new Color(0.45f, 0.58f, 0.72f, 1f);

        [Header("Aynaya dokunma")]
        [Tooltip("Dokunulan aynanın büyüme oranı.")]
        public float mirrorZoomScale = 1.5f;

        [Tooltip("Aynanın büyük kalma süresi (s).")]
        public float mirrorZoomSeconds = 1f;

        [Header("Omuza bak")]
        [Tooltip("Açıksa dokununca bakar, tekrar dokununca öne döner; kapalıysa basılı tutulduğu sürece bakar.")]
        public bool shoulderLookToggle = true;

        [Tooltip("Düğmeye basılıyken başın dönüş açısı (derece).")]
        [Range(30f, 150f)] public float shoulderLookAngle = 110f;

        [Tooltip("Baş dönüş hızı (derece/sn).")]
        public float shoulderLookSpeed = 400f;

        [Tooltip("Baş bu açıdan fazla dönünce aynalar gizlenir (derece).")]
        public float mirrorHideAngle = 15f;

        [Header("Yandan görünüm (yokuş)")]
        [Tooltip("Görüş alanının sağında ve solunda bırakılan pay (m).")]
        public float sideMargin = 0.6f;

        [Tooltip("Ekranın solunda ve sağında kaydırıcılara ayrılan oran (0..1).")]
        [Range(0f, 0.4f)] public float sideLeftInset = 0.14f;
        [Range(0f, 0.4f)] public float sideRightInset = 0.14f;

        [Tooltip("Başlangıçtaki yol yüzeyinin ekranın altından yüksekliği (0..1).")]
        [Range(0.1f, 0.6f)] public float sideGroundFraction = 0.30f;

        [Tooltip("Dar ekranda en küçük ortografik yarı boy (m).")]
        public float sideMinHalfHeight = 2.4f;

        [Tooltip("Kameranın yoldan yatay uzaklığı (m).")]
        public float sideDistance = 20f;

        [Tooltip("Gövde yunuslaması başına kamera sarsıntısı (m/rad); 0 = sarsıntı yok.")]
        public float sideShakePerRadian = 0.6f;
    }
}
