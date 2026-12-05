using System;
using System.Collections.Generic;
using Ehliyet.Core.Assist;

namespace Ehliyet.Core.Maneuvers
{
    /// <summary>Alan köşesi: arka/ön (yol yönüne göre) ve kaldırım/yol tarafı.</summary>
    public enum BayCorner
    {
        RearCurb,
        RearRoad,
        FrontRoad,
        FrontCurb
    }

    /// <summary>Paralel park (geri geri park) sahne verisi; tüm uzunluklar metre.</summary>
    public sealed class ParallelParkDefinition : ManeuverDefinition
    {
        /// <summary>Alan boyu = araç boyu × bu katsayı.</summary>
        public float BayLengthFactor { get; init; }
        /// <summary>Alan eni = araç eni + bu pay.</summary>
        public float BayExtraWidth { get; init; }
        public float ConeRadius { get; init; }
        public float ConeHeight { get; init; }
        public float CurbWidth { get; init; }
        public float CurbHeight { get; init; }
        public float CurbLength { get; init; }
        public float LaneWidth { get; init; }
        /// <summary>Başlangıçta arka tamponun alan ön ucundan ileriliği.</summary>
        public float StartRearBumperAhead { get; init; }
        /// <summary>Başlangıçta aracın yanı ile alan çizgisi arasındaki boşluk.</summary>
        public float StartLateralGap { get; init; }
        /// <summary>Yalnız <see cref="ControlScheme.Creep"/> için; diğerinde null.</summary>
        public CreepAssistDefinition CreepAssist { get; init; }
        /// <summary>Bundan kısa hareket hamle sayılmaz.</summary>
        public float MinMoveDistance { get; init; }
        /// <summary>Bunun altındaki hız "duruyor" sayılır (m/s).</summary>
        public float StationarySpeed { get; init; }
        public IReadOnlyList<BayCorner> ConeAnchors { get; init; } = Array.Empty<BayCorner>();
    }
}
