using System;

namespace Ehliyet.Core.Audio
{
    /// <summary>
    /// Araç durumundan çalınacak perde ve ses düzeyi: perde devre bağlı, debriyaj yük bindirince
    /// hafif çöker ve ses titrer, devir stop eşiğine yaklaşınca perde de dalgalanır, motor durunca
    /// (stop) ses kesilir. Kavrama anı <see cref="BiteStarted"/> ile bildirilir.
    /// </summary>
    public sealed class EngineSoundModel
    {
        private readonly EngineSoundDefinition _def;
        private float _dip;
        private float _level;
        private float _tremoloPhase;
        private float _wobblePhase;
        private bool _engaged;

        public EngineSoundModel(EngineSoundDefinition def)
        {
            _def = def ?? throw new ArgumentNullException(nameof(def));
            Reset();
        }

        public float Pitch { get; private set; }
        public float Volume { get; private set; }
        /// <summary>Son adımda debriyaj kavramaya başladı.</summary>
        public bool BiteStarted { get; private set; }

        public void Reset()
        {
            Pitch = 1f;
            Volume = 0f;
            _dip = 0f;
            _level = 0f;
            _tremoloPhase = 0f;
            _wobblePhase = 0f;
            _engaged = false;
            BiteStarted = false;
        }

        /// <param name="engineSpeed">rad/s.</param>
        /// <param name="vehicleSpeed">m/s, işaretli.</param>
        public void Step(float dt, float engineSpeed, bool running, float clutchEngagement, float vehicleSpeed)
        {
            if (dt <= 0f) return;
            BiteStarted = false;
            if (!running)
            {
                // Perde son değerinde kalır; yalnız ses kesilir.
                _level = MoveTowards(_level, 0f, dt / _def.CutFade);
                Volume = _level;
                _dip = 0f;
                _engaged = false;
                return;
            }

            // Histerezis: eşik çevresinde gidip gelmek vuruşu tekrarlatmaz.
            if (!_engaged && clutchEngagement > _def.BiteThreshold)
            {
                _engaged = true;
                BiteStarted = true;
            }
            else if (_engaged && clutchEngagement < _def.BiteThreshold * 0.5f)
            {
                _engaged = false;
            }

            var load = Clamp01(clutchEngagement / _def.BiteFullEngagement);
            var still = Clamp01(1f - Math.Abs(vehicleSpeed) / _def.BiteFadeSpeed);
            var target = _def.BitePitchDip * load * still;
            _dip += (target - _dip) * (1f - (float)Math.Exp(-dt / _def.BiteResponse));

            var rough = Clamp01((_def.RoughStartSpeed - engineSpeed) / (_def.RoughStartSpeed - _def.RoughFullSpeed));
            _wobblePhase = Advance(_wobblePhase, dt, _def.WobblePeriod);
            var wobble = 1f + _def.WobbleDepth * rough * (float)Math.Sin(_wobblePhase);
            Pitch = Math.Max(_def.MinPitch,
                Math.Min(_def.MaxPitch, engineSpeed / _def.BaseSpeed * (1f - _dip) * wobble));

            var t = Clamp01((engineSpeed - _def.QuietSpeed) / (_def.LoudSpeed - _def.QuietSpeed));
            var volume = _def.QuietVolume + (_def.LoudVolume - _def.QuietVolume) * t;
            _level = MoveTowards(_level, volume, dt / _def.StartFade);

            // Yük (duran araçta kavrama) ve boğulma sesi titretir.
            var strain = Math.Max(load * still, rough);
            _tremoloPhase = Advance(_tremoloPhase, dt, _def.TremoloPeriod);
            var tremolo = _def.TremoloDepth * strain * (0.5f - 0.5f * (float)Math.Cos(_tremoloPhase));
            Volume = _level * (1f - tremolo);
        }

        private static float Advance(float phase, float dt, float period)
        {
            const float turn = (float)(2.0 * Math.PI);
            return (phase + turn * dt / period) % turn;
        }

        private static float Clamp01(float value) => Math.Max(0f, Math.Min(1f, value));

        private static float MoveTowards(float current, float target, float maxDelta) =>
            Math.Abs(target - current) <= maxDelta ? target : current + Math.Sign(target - current) * maxDelta;
    }
}
