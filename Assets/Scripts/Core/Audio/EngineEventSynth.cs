using System;

namespace Ehliyet.Core.Audio
{
    /// <summary>
    /// Tek seferlik motor sesleri (marş, kavrama vuruşu, stop sarsılması): hepsi açılışta üretilir,
    /// hazır kayıt yoktur. Aynı ayarlarla her zaman aynı örnekleri verir.
    /// </summary>
    public static class EngineEventSynth
    {
        /// <summary>Uçlarda tıkırtıyı önleyen yumuşatma (s); ayar değil, sayısal gereklilik.</summary>
        private const double EdgeFade = 0.01;

        /// <summary>Marş motoru: vızıltı, sıkıştırma vuruşlarıyla dalgalanır.</summary>
        /// <param name="duration">Marşın süresi (s).</param>
        public static float[] Starter(EngineSoundDefinition def, int sampleRate, float duration)
        {
            var d = Check(def, sampleRate).Starter;
            return Build(duration, sampleRate, def.Seed, d.Level, (t, noise) =>
                (0.6 * Wave(t, d.TonePeriod) + 0.3 * Wave(t, d.TonePeriod / 2.7) + 0.15 * noise) *
                (0.55 + 0.45 * Wave(t, d.PulsePeriod)));
        }

        /// <summary>Debriyaj kavrarken duyulan boğuk vuruş.</summary>
        public static float[] Bite(EngineSoundDefinition def, int sampleRate)
        {
            var d = Check(def, sampleRate).BiteHit;
            return Build(d.Duration, sampleRate, def.Seed, d.Level, (t, noise) =>
                (Wave(t, d.TonePeriod) + 0.25 * noise) * Math.Exp(-t / d.Decay));
        }

        /// <summary>Stop: motor birkaç kez sarsılıp susar.</summary>
        public static float[] Stall(EngineSoundDefinition def, int sampleRate)
        {
            var d = Check(def, sampleRate).Stall;
            return Build(d.Duration, sampleRate, def.Seed, d.Level, (t, noise) =>
                (Wave(t, d.TonePeriod) + 0.4 * noise) * Math.Exp(-t / d.Decay) *
                (0.5 + 0.5 * Math.Cos(2.0 * Math.PI * t / d.PulsePeriod)));
        }

        private static EngineSoundDefinition Check(EngineSoundDefinition def, int sampleRate)
        {
            if (def == null) throw new ArgumentNullException(nameof(def));
            if (sampleRate <= 0) throw new ArgumentOutOfRangeException(nameof(sampleRate));
            return def;
        }

        private static double Wave(double t, double period) => Math.Sin(2.0 * Math.PI * t / period);

        private static float[] Build(float duration, int sampleRate, int seed, float level,
            Func<double, double, double> shape)
        {
            var length = Math.Max(1, (int)Math.Round(duration * sampleRate));
            var samples = new float[length];
            var random = new Random(seed);
            var peak = 0f;
            var end = (length - 1) / (double)sampleRate;
            for (int i = 0; i < length; i++)
            {
                var t = i / (double)sampleRate;
                var fade = Math.Min(1.0, Math.Min(t, end - t) / EdgeFade);
                samples[i] = (float)(shape(t, random.NextDouble() * 2.0 - 1.0) * fade);
                peak = Math.Max(peak, Math.Abs(samples[i]));
            }
            if (peak > 0f)
                for (int i = 0; i < length; i++)
                    samples[i] *= level / peak;
            return samples;
        }
    }
}
