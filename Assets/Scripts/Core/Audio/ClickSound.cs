using System;
using Ehliyet.Core.Data;

namespace Ehliyet.Core.Audio
{
    /// <summary>Kısa "tık" sesi (sinyal rölesi): hızla sönen bir ton. Hazır kayıt kullanılmaz.</summary>
    public sealed class ClickSoundDefinition
    {
        public int SampleRate { get; init; }
        /// <summary>Ton (Hz).</summary>
        public float Frequency { get; init; }
        public float Duration { get; init; }
        /// <summary>Genliğin 1/e'ye indiği süre (s).</summary>
        public float Decay { get; init; }
        public float Peak { get; init; }
    }

    public static class ClickSound
    {
        public static ClickSoundDefinition Load(string json, string fileLabel = "signal-sound")
        {
            var root = ParamReader.ParseRoot(json, fileLabel);
            var r = new ParamReader();
            var s = r.Section(root, "click");
            var def = new ClickSoundDefinition
            {
                SampleRate = (int)r.Read(s, "sampleRate", Dimension.Dimensionless, "click"),
                Frequency = r.Read(s, "frequency", Dimension.Dimensionless, "click"),
                Duration = r.Read(s, "duration", Dimension.Time, "click"),
                Decay = r.Read(s, "decay", Dimension.Time, "click"),
                Peak = r.Read(s, "peak", Dimension.Dimensionless, "click"),
            };
            if (def.SampleRate <= 0 || def.Frequency <= 0f || def.Frequency * 2f >= def.SampleRate ||
                def.Duration <= 0f || def.Decay <= 0f || def.Peak <= 0f || def.Peak > 1f)
                throw new DataException($"{fileLabel}: click values out of range.");
            return def;
        }

        public static float[] Render(ClickSoundDefinition d)
        {
            var samples = new float[Math.Max(1, (int)Math.Round(d.Duration * d.SampleRate))];
            for (var i = 0; i < samples.Length; i++)
            {
                var t = (float)i / d.SampleRate;
                samples[i] = d.Peak * (float)(Math.Exp(-t / d.Decay) * Math.Sin(2.0 * Math.PI * d.Frequency * t));
            }
            return samples;
        }
    }
}
