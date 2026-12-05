namespace Ehliyet.Core.Assist
{
    /// <summary>"Sürünme" kontrol şemasının ayarları (manevra verisinden). Hızlar m/s.</summary>
    public sealed class CreepAssistDefinition
    {
        /// <summary>Sürgü sonuna kadar itildiğinde hedef hız.</summary>
        public float MaxSpeed { get; init; }
        /// <summary>Sürgünün orta bölgesi: |komut| bunun altındaysa "dur" (0..1).</summary>
        public float DeadZone { get; init; }
        /// <summary>Yardımcının verebileceği en yüksek gaz (0..1).</summary>
        public float ThrottleLimit { get; init; }
        /// <summary>Hareket halinde "dur" komutundaki fren (0..1).</summary>
        public float StopBrake { get; init; }
        /// <summary>Dururken aracı tutan fren (0..1).</summary>
        public float HoldBrake { get; init; }
        /// <summary>1 m/s hız hatası başına pedal.</summary>
        public float SpeedGain { get; init; }
        /// <summary>1 m birikmiş hız hatası başına pedal (sürünme torkunu dengeler).</summary>
        public float SpeedIntegralGain { get; init; }
        /// <summary>Bunun altı "duruyor" sayılır; yön değişimi ancak o zaman.</summary>
        public float StopSpeed { get; init; }
    }
}
