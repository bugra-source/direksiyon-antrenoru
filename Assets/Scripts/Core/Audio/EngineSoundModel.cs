using System;

namespace Ehliyet.Core.Audio
{
    /// <summary>
    /// Araç durumundan çalınacak perde ve ses düzeyi: perde devre bağlı, debriyaj yük bindirince
    /// hafif çöker, motor durunca (stop) ses kesilir.
    /// </summary>
    public sealed class EngineSoundModel
    {
        private readonly EngineSoundDefinition _def;
        private float _dip;

        public EngineSoundModel(EngineSoundDefinition def)
        {
            _def = def ?? throw new ArgumentNullException(nameof(def));
            Reset();
        }

        public float Pitch { get; private set; }
        public float Volume { get; private set; }

        public void Reset()
        {
            Pitch = 1f;
            Volume = 0f;
            _dip = 0f;
        }

        /// <param name="engineSpeed">rad/s.</param>
        /// <param name="vehicleSpeed">m/s, işaretli.</param>
        public void Step(float dt, float engineSpeed, bool running, float clutchEngagement, float vehicleSpeed)
        {
            if (dt <= 0f) return;
            if (!running)
            {
                // Perde son değerinde kalır; yalnız ses kesilir.
                Volume = MoveTowards(Volume, 0f, dt / _def.CutFade);
                _dip = 0f;
                return;
            }

            var load = Clamp01(clutchEngagement / _def.BiteFullEngagement);
            var still = Clamp01(1f - Math.Abs(vehicleSpeed) / _def.BiteFadeSpeed);
            var target = _def.BitePitchDip * load * still;
            _dip += (target - _dip) * (1f - (float)Math.Exp(-dt / _def.BiteResponse));

            Pitch = Math.Max(_def.MinPitch, Math.Min(_def.MaxPitch, engineSpeed / _def.BaseSpeed * (1f - _dip)));

            var t = Clamp01((engineSpeed - _def.QuietSpeed) / (_def.LoudSpeed - _def.QuietSpeed));
            var volume = _def.QuietVolume + (_def.LoudVolume - _def.QuietVolume) * t;
            Volume = MoveTowards(Volume, volume, dt / _def.StartFade);
        }

        private static float Clamp01(float value) => Math.Max(0f, Math.Min(1f, value));

        private static float MoveTowards(float current, float target, float maxDelta) =>
            Math.Abs(target - current) <= maxDelta ? target : current + Math.Sign(target - current) * maxDelta;
    }
}
