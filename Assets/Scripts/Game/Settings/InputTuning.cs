using UnityEngine;

namespace Ehliyet.Game.Settings
{
    /// <summary>Girdi hissi ayarları (klavye ve geçici dokunma kontrolleri). Hızlar "birim/saniye".</summary>
    [CreateAssetMenu(menuName = "Ehliyet/Input Tuning", fileName = "InputTuning")]
    public sealed class InputTuning : ScriptableObject
    {
        [Header("Direksiyon (klavye)")]
        [Tooltip("-1..1 aralığında saniyede değişim.")]
        public float steerRate = 1.2f;

        [Header("Gaz / fren (klavye)")]
        public float pedalRiseRate = 1.5f;
        public float pedalFallRate = 3f;
        [Tooltip("Klavyede gaz tuşunun verdiği en yüksek gaz (0..1).")]
        [Range(0f, 1f)] public float keyboardThrottleLimit = 0.35f;

        [Header("Yokuş (klavye)")]
        [Tooltip("Debriyaj kaydırıcısının saniyede değişimi.")]
        public float keyboardHillRate = 0.3f;
        [Tooltip("W tuşunun verdiği gaz kaydırıcısı değeri.")]
        [Range(0f, 1f)] public float keyboardHillGas = 0.35f;

        [Header("Ani fren (klavye)")]
        [Tooltip("W tuşunun verdiği gaz kaydırıcısı değeri (hedef hız sürgü oranından).")]
        [Range(0f, 1f)] public float keyboardEmergencyGas = 0.75f;

        [Header("Debriyaj")]
        [Tooltip("Basma hızı.")]
        public float clutchPressRate = 5f;
        [Tooltip("Bırakma hızı; yavaş olmalı ki kalkışta stop etmesin.")]
        public float clutchReleaseRate = 0.3f;
    }
}
