using System;

namespace Ehliyet.Core.Vehicles
{
    /// <summary>Stop anındaki gövde sarsılması (yalnız görsel): sönen titreşim.</summary>
    public sealed class StallShudderModel
    {
        private readonly float _amplitude;
        private readonly float _period;
        private readonly float _decay;
        private float _time = -1f;

        /// <param name="amplitude">İlk salınımın genliği (rad).</param>
        /// <param name="period">Salınım süresi (s).</param>
        /// <param name="decay">Genliğin 1/e'ye inme süresi (s).</param>
        public StallShudderModel(float amplitude, float period, float decay)
        {
            _amplitude = amplitude;
            _period = period;
            _decay = decay;
        }

        public float Offset { get; private set; }

        public void Start()
        {
            _time = 0f;
            Offset = 0f;
        }

        public void Reset()
        {
            _time = -1f;
            Offset = 0f;
        }

        public void Step(float dt)
        {
            if (_time < 0f) return;
            _time += dt;
            // Genlik binde bire inince biter.
            if (_time > _decay * 7f)
            {
                Reset();
                return;
            }
            Offset = _amplitude * (float)(Math.Sin(2.0 * Math.PI * _time / _period) * Math.Exp(-_time / _decay));
        }
    }
}
