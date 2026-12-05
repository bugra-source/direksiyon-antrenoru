using System;

namespace Ehliyet.Core.Vehicles
{
    /// <summary>
    /// Gövdenin yunuslaması (yalnız görsel geri bildirim): boyuna ivmeyle uyarılan yay-sönümleyici.
    /// Ani debriyaj bırakışındaki sarsıntı ve fren dalışı buradan görünür. Sürüş fiziğini etkilemez.
    /// </summary>
    public sealed class BodyPitchModel
    {
        private readonly float _gain;
        private readonly float _omega;
        private readonly float _damping;
        private readonly float _maxPitch;
        private float _rate;

        /// <param name="gain">Sabit 1 m/s² ivmedeki yunuslama (rad).</param>
        /// <param name="frequency">Süspansiyonun doğal frekansı (Hz).</param>
        /// <param name="dampingRatio">Sönüm oranı (1 = salınımsız).</param>
        /// <param name="maxPitch">Yunuslama sınırı (rad).</param>
        public BodyPitchModel(float gain, float frequency, float dampingRatio, float maxPitch)
        {
            _gain = gain;
            _omega = 2f * (float)Math.PI * frequency;
            _damping = dampingRatio;
            _maxPitch = maxPitch;
        }

        /// <summary>Burun yukarı pozitif (rad).</summary>
        public float Pitch { get; private set; }

        public void Reset()
        {
            Pitch = 0f;
            _rate = 0f;
        }

        /// <param name="acceleration">Aracın boyuna ivmesi (m/s², ileri pozitif).</param>
        public void Step(float dt, float acceleration)
        {
            var target = Clamp(_gain * acceleration);
            // Yarı kapalı Euler: sabit adımda kararlı.
            _rate += (_omega * _omega * (target - Pitch) - 2f * _damping * _omega * _rate) * dt;
            Pitch = Clamp(Pitch + _rate * dt);
        }

        private float Clamp(float value) => Math.Max(-_maxPitch, Math.Min(_maxPitch, value));
    }
}
