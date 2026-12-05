using System;

namespace Ehliyet.Core.Audio
{
    /// <summary>
    /// Motor sesi döngüsünü harmoniklerden üretir (hazır kayıt yok, telif sorunu yok).
    /// Her harmonik döngüye tam sayıda dalga sığdırır; baş ve son eklemsiz birleşir.
    /// </summary>
    public static class EngineLoopSynth
    {
        public static float[] Generate(EngineSoundDefinition def, int sampleRate)
        {
            if (def == null) throw new ArgumentNullException(nameof(def));
            if (sampleRate <= 0) throw new ArgumentOutOfRangeException(nameof(sampleRate));

            var length = (int)Math.Round(def.Duration * sampleRate);
            var firing = def.BaseSpeed / (2.0 * Math.PI) * def.FiringsPerRev; // Hz
            var samples = new float[length];
            var random = new Random(def.Seed);

            foreach (var (multiple, amplitude) in def.Harmonics)
            {
                var cycles = Math.Max(1.0, Math.Round(multiple * firing * def.Duration));
                var phase = random.NextDouble() * 2.0 * Math.PI;
                for (int i = 0; i < length; i++)
                    samples[i] += amplitude * (float)Math.Sin(2.0 * Math.PI * cycles * i / length + phase);
            }

            var peak = 0f;
            for (int i = 0; i < length; i++)
            {
                samples[i] += def.Noise * (float)(random.NextDouble() * 2.0 - 1.0);
                peak = Math.Max(peak, Math.Abs(samples[i]));
            }
            if (peak > 0f)
            {
                var scale = def.Peak / peak;
                for (int i = 0; i < length; i++)
                    samples[i] *= scale;
            }
            return samples;
        }
    }
}
