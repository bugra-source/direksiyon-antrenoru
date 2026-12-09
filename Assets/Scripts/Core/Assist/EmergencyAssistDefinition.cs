namespace Ehliyet.Core.Assist
{
    /// <summary>
    /// "Ani fren" kontrol şemasının ayarları (manevra verisinden): gaz sürgüsü hedef hıza çevrilir,
    /// FREN düğmesi tam fren verir. Hızlar m/s.
    /// </summary>
    public sealed class EmergencyAssistDefinition
    {
        /// <summary>Gaz sürgüsü sonuna kadar itildiğinde hedef hız.</summary>
        public float MaxSpeed { get; init; }
        /// <summary>Sürgünün altında gaz yok sayılan pay (0..1).</summary>
        public float GasDeadZone { get; init; }
        /// <summary>Yardımcının verebileceği en yüksek gaz (0..1).</summary>
        public float ThrottleLimit { get; init; }
        /// <summary>FREN düğmesi basılıyken pedal (0..1).</summary>
        public float BrakePedal { get; init; }
        /// <summary>Hedef hız aracın hızından düşükken yardımcının verebileceği en yüksek yumuşak fren (0..1).</summary>
        public float SoftBrakeLimit { get; init; }
        /// <summary>Dururken sürünmeyi tutan fren (0..1).</summary>
        public float HoldBrake { get; init; }
        /// <summary>1 m/s hız hatası başına pedal.</summary>
        public float SpeedGain { get; init; }
        /// <summary>1 m birikmiş hız hatası başına pedal.</summary>
        public float SpeedIntegralGain { get; init; }
        /// <summary>Bunun altı "duruyor" sayılır.</summary>
        public float StopSpeed { get; init; }
    }
}
