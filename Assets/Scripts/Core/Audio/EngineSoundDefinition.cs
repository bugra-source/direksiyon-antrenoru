using System;
using System.Collections.Generic;
using Ehliyet.Core.Data;

namespace Ehliyet.Core.Audio
{
    /// <summary>Motor sesi ayarları (SI: s, rad/s, m/s).</summary>
    public sealed class EngineSoundDefinition
    {
        public float BaseSpeed { get; init; }
        public float FiringsPerRev { get; init; }
        public float Duration { get; init; }
        /// <summary>(ateşleme frekansının katı, genlik).</summary>
        public (float multiple, float amplitude)[] Harmonics { get; init; }
        public float Noise { get; init; }
        public float Peak { get; init; }
        public int Seed { get; init; }

        public float MinPitch { get; init; }
        public float MaxPitch { get; init; }
        public float QuietSpeed { get; init; }
        public float LoudSpeed { get; init; }
        public float QuietVolume { get; init; }
        public float LoudVolume { get; init; }
        public float StartFade { get; init; }
        public float CutFade { get; init; }

        public float BitePitchDip { get; init; }
        public float BiteFullEngagement { get; init; }
        public float BiteFadeSpeed { get; init; }
        public float BiteResponse { get; init; }

        public IReadOnlyList<SourcedParam> Params { get; init; } = Array.Empty<SourcedParam>();
    }
}
