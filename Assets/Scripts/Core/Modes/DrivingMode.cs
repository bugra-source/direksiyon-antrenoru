namespace Ehliyet.Core.Modes
{
    /// <summary>Sürüş ekranının açıldığı görünüm.</summary>
    public enum StartView { TopDown, Cabin }

    /// <summary>
    /// Bir sürüş modunun (Hoca, Pratik, Sınav, Sınav Günü) ayarları. Değerler modes.json'dan;
    /// kodda mod adı ya da mod kimliği bilinmez, yalnız bu ayarlar okunur.
    /// </summary>
    public sealed class DrivingMode
    {
        public string Id { get; init; }
        public string NameKey { get; init; }
        public string DescriptionKey { get; init; }
        public StartView StartView { get; init; }
        /// <summary>Kabindeyken üstten bakış kapalı (sınav).</summary>
        public bool ViewLocked { get; init; }
        /// <summary>"Hoca göstersin" ve yokuştaki sıradaki-adım ipuçları.</summary>
        public bool ShowCoaching { get; init; }
        /// <summary>Yokuş beklemesi alıştırma süresi yerine sınav kuralındaki süre.</summary>
        public bool UseExamWaitTime { get; init; }
        public bool AllowSkipWait { get; init; }
        /// <summary>Bekleme ilk denemede de atlanabilir (yoksa yalnız tekrar denemelerde).</summary>
        public bool SkipWaitFromStart { get; init; }
        /// <summary>Deneme bitince GEÇTİ / KALDI paneli.</summary>
        public bool ShowExamResult { get; init; }
        /// <summary>Menüde vurgulanan kart.</summary>
        public bool Recommended { get; init; }
        /// <summary>Henüz kullanılamaz ("Yakında").</summary>
        public bool Locked { get; init; }
    }
}
