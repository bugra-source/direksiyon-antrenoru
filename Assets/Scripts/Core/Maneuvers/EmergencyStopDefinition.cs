using Ehliyet.Core.Assist;
using Ehliyet.Core.Exam;
using Ehliyet.Core.Vehicles;
using System.Collections.Generic;

namespace Ehliyet.Core.Maneuvers
{
    /// <summary>Duruştan sonra kalkışta aranan sinyal yönü ve bakışlar (Ek-4 m. 19; an yorumdur).</summary>
    public sealed class EmergencyStopChecks
    {
        public SignalSide StartSignal { get; init; }
        public IReadOnlyList<Glance> StartMirrors { get; init; }
        public Glance StartShoulder { get; init; }
    }

    /// <summary>Düz yolun çevresi (yalnız çizim; m).</summary>
    public sealed class EmergencySceneryDefinition
    {
        public float CurbWidth { get; init; }
        public float CurbHeight { get; init; }
        public float VergeWidth { get; init; }
        public float PostSpacing { get; init; }
        public float PostHeight { get; init; }
        public float DashLength { get; init; }
    }

    /// <summary>Ani fren sahne verisi; uzunluklar metre, hız m/s. Kriterler (hız, mesafe sınırı) rules.json'dadır.</summary>
    public sealed class EmergencyStopDefinition : ManeuverDefinition
    {
        public float LaneWidth { get; init; }
        /// <summary>Düz yolun boyu; frene basılmadan buraya varılırsa durulamamış sayılır.</summary>
        public float RoadLength { get; init; }
        /// <summary>"DUR!" için tetik hızında alınacak en kısa yol.</summary>
        public float SignalDistanceMin { get; init; }
        /// <summary>"DUR!" için tetik hızında alınacak en uzun yol.</summary>
        public float SignalDistanceMax { get; init; }
        public float StationarySpeed { get; init; }
        /// <summary>Durduktan sonra bu kadar ilerlemek kalkış anıdır; kontroller o an değerlendirilir.</summary>
        public float EarlyStartDistance { get; init; }
        /// <summary>Kalkış bu kadar ilerleyince tamamlanır.</summary>
        public float FinishDistance { get; init; }
        /// <summary>Hoca gösteriminde "DUR!"un geldiği yol (m); kayıtla aynı olmalı ki gösterim belirlenimci olsun.</summary>
        public float DemoSignalDistance { get; init; }
        public EmergencyStopChecks Checks { get; init; }
        public EmergencyAssistDefinition Controls { get; init; }
        public EmergencySceneryDefinition Scenery { get; init; }
    }
}
