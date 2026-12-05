using UnityEngine;

namespace Ehliyet.Game.Settings
{
    /// <summary>Performans ayarları (CLAUDE.md "Performans ve kalibrasyon"). Değerler asset'te değiştirilir.</summary>
    [CreateAssetMenu(menuName = "Ehliyet/Performance Settings", fileName = "PerformanceSettings")]
    public sealed class PerformanceSettings : ScriptableObject
    {
        [Tooltip("Application.targetFrameRate")]
        public int targetFrameRate = 30;

        [Tooltip("Core simülasyon adımı (s); 0,02 = 50 Hz.")]
        public float fixedStep = 0.02f;

        [Tooltip("Tek karede işlenecek en uzun süre (s); takılmadan sonra 'sarmalı' önler.")]
        public float maxFrameDelta = 0.1f;

        [Header("Telefon ölçümü (geliştirici; yayında kapalı)")]
        [Tooltip("Açıksa hoca gösterimi arka arkaya oynar, logcat'e PERF satırları yazılır, ekran kapanmaz.")]
        public bool perfLoop;
        [Tooltip("PERF satırları arası süre (s).")]
        public float perfReportSeconds = 10f;
        [Tooltip("İki gösterim arasında bekleme (s).")]
        public float perfLoopPause = 2f;
    }
}
