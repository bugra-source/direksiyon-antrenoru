using System;
using System.Collections.Generic;
using Ehliyet.Core.Assist;
using Ehliyet.Core.Data;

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

    /// <summary>Sahnenin kontrol şeması: tam pedallar ya da tek sürgülü sürünme.</summary>
    public enum ControlScheme
    {
        Pedals,
        Creep
    }

    /// <summary>Paralel park (geri geri park) sahne verisi; tüm uzunluklar metre.</summary>
    public sealed class ParallelParkDefinition
    {
        public string Id { get; init; }
        /// <summary>Dil dosyasındaki ad anahtarı.</summary>
        public string NameKey { get; init; }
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
        public ControlScheme ControlScheme { get; init; }
        /// <summary>Yalnız <see cref="ControlScheme.Creep"/> için; diğerinde null.</summary>
        public CreepAssistDefinition CreepAssist { get; init; }
        public IReadOnlyList<BayCorner> ConeAnchors { get; init; } = Array.Empty<BayCorner>();
        public IReadOnlyList<SourcedParam> Params { get; init; } = Array.Empty<SourcedParam>();
    }
}
