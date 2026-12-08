using System.Collections.Generic;
using Ehliyet.Core.Exam;
using Ehliyet.Core.Vehicles;

namespace Ehliyet.Core.Maneuvers
{
    /// <summary>Kalkmadan önce aranan sinyal yönü ve bakışlar (Ek-4 18b, 18c, 18ç).</summary>
    public sealed class HillStartChecks
    {
        public SignalSide StartSignal { get; init; }
        public IReadOnlyList<Glance> StartMirrors { get; init; }
        public Glance StartShoulder { get; init; }
    }

    /// <summary>Yokuşun kabinden görünen çevresi (yalnız çizim; m).</summary>
    public sealed class HillSceneryDefinition
    {
        public float CurbWidth { get; init; }
        public float CurbHeight { get; init; }
        public float VergeWidth { get; init; }
        public float PostSpacing { get; init; }
        public float PostHeight { get; init; }
        public float DashLength { get; init; }
    }

    /// <summary>Yokuş kontrolleri: debriyaj ve gaz kaydırıcısı, fren düğmesi.</summary>
    public sealed class HillControlsDefinition
    {
        /// <summary>Debriyaj kaydırıcısının düğümleri (0 alt .. 1 üst).</summary>
        public float[] ClutchSlider { get; init; }
        /// <summary>Aynı düğümlerde debriyaj pedalı (1 = tam basılı).</summary>
        public float[] ClutchPedal { get; init; }
        /// <summary>Kaydırıcıda kavrama bölgesi: [başı, sonu].</summary>
        public float[] BiteZone { get; init; }
        /// <summary>Kaydırıcıda aracın yokuşta tutunduğu konum (işaret çizgisi).</summary>
        public float HoldPoint { get; init; }
        /// <summary>Bu kavrama oranından itibaren "kavradı" sayılır (gösterge).</summary>
        public float EngagedClutch { get; init; }
        /// <summary>Fren düğmesi basılıyken pedal.</summary>
        public float BrakePedal { get; init; }
        public float GasDeadZone { get; init; }
        /// <summary>Gaz kaydırıcısının ucundaki devirler (rad/s).</summary>
        public float GasMinSpeed { get; init; }
        public float GasMaxSpeed { get; init; }
        /// <summary>Devir çubuğundaki kalkış devri çentiği (rad/s).</summary>
        public float LaunchSpeed { get; init; }
        public float ThrottleGain { get; init; }
        public float ThrottleIntegralGain { get; init; }
        public float ThrottleLimit { get; init; }
        /// <summary>Motor çalışmadan önceki marş süresi (s).</summary>
        public float StarterTime { get; init; }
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
        /// <summary>Alıştırmada istenen bekleme (s); sınav kuralındaki süre rules.json'da ayrıdır.</summary>
        public float PracticeWaitTime { get; init; }
        public HillControlsDefinition Controls { get; init; }
        public HillStartChecks Checks { get; init; }
        public HillSceneryDefinition Scenery { get; init; }
    }
}
