namespace Ehliyet.Core.Maneuvers
{
    /// <summary>Tek yokuş kaydırıcısının düğüm noktaları (diziler aynı uzunlukta).</summary>
    public sealed class HillControlsDefinition
    {
        public float[] Slider { get; init; }
        public float[] Brake { get; init; }
        public float[] Clutch { get; init; }
        /// <summary>Gazın tutmaya çalıştığı motor devri (rad/s).</summary>
        public float[] EngineSpeed { get; init; }
        public float ThrottleGain { get; init; }
        public float ThrottleIntegralGain { get; init; }
        public float ThrottleLimit { get; init; }
        /// <summary>Bölge sınırları (artan): tut | hazırlan | kavrama | kalk | bırak.</summary>
        public float[] Zones { get; init; }
    }

    /// <summary>Yokuş kalkış sahne verisi; uzunluklar metre, hız m/s.</summary>
    public sealed class HillStartDefinition : ManeuverDefinition
    {
        /// <summary>Yükselme / yatay yol (%7 → 0,07).</summary>
        public float Grade { get; init; }
        public float LaneWidth { get; init; }
        public float RoadLength { get; init; }
        public float FinishDistance { get; init; }
        public float EarlyStartDistance { get; init; }
        public float StationarySpeed { get; init; }
        public HillControlsDefinition Controls { get; init; }
    }
}
