using System;

namespace Ehliyet.Core.Vehicles
{
    /// <summary>
    /// Basit motor: tork = max(gaz × tam gaz eğrisi, rölanti regülatörü) − iç sürtünme.
    /// Regülatör rölantiyi tutar (P denetleyici, sınırlı tork); kesici devirde yakıt kesilir.
    /// Yük (debriyaj / konvertör torku) dışarıdan verilir; kilitli debriyajda devri aktarma organı yazar.
    /// </summary>
    public sealed class Engine
    {
        private readonly EngineDefinition _def;

        /// <summary>Krank açısal hızı (rad/s), ≥ 0.</summary>
        public float Speed { get; private set; }
        public bool Running { get; private set; }

        public EngineDefinition Definition => _def;

        public Engine(EngineDefinition def)
        {
            _def = def;
        }

        /// <summary>Motoru çalıştırır (marş anında rölantiye çıkar). Koşulları çağıran denetler.</summary>
        public void Start()
        {
            Running = true;
            Speed = Math.Max(Speed, _def.IdleSpeed);
        }

        /// <summary>Kontak kapatma; devir sürtünmeyle düşer.</summary>
        public void Stop() => Running = false;

        /// <summary>Kilitli debriyajda aktarma organı devri doğrudan yazar.</summary>
        public void SetSpeed(float speed) => Speed = Math.Max(0f, speed);

        /// <summary>Yanma torku (sürtünme hariç): sürücü gazı ile regülatörün büyüğü, kesicide sıfır.</summary>
        public float CombustionTorque(float throttle)
        {
            if (!Running || Speed >= _def.MaxSpeed)
                return 0f;
            var full = TorqueCurve.Evaluate(_def.TorqueCurve, Speed);
            var driver = Clamp01(throttle) * full;
            var governor = Math.Min(_def.IdleGovernorGain * (_def.IdleSpeed - Speed), _def.IdleGovernorMaxTorque);
            governor = Math.Min(Math.Max(governor, 0f), full);
            return Math.Max(driver, governor);
        }

        /// <summary>İç sürtünme torku (≥ 0); motor dönmüyorsa sıfır.</summary>
        public float FrictionTorque() =>
            Speed > 0f ? _def.FrictionTorque + _def.FrictionPerSpeed * Speed : 0f;

        /// <summary>Verilen devirdeki iç sürtünme büyüklüğü; kilitli aktarmada tutucu kuvvet olarak kullanılır.</summary>
        public float FrictionMagnitudeAt(float speed) => _def.FrictionTorque + _def.FrictionPerSpeed * Math.Abs(speed);

        /// <summary>Krank milindeki net tork (yük hariç).</summary>
        public float NetTorque(float throttle) => CombustionTorque(throttle) - FrictionTorque();

        /// <summary>Motor serbestken (debriyaj kayıyor / boşta) devri integre eder.</summary>
        public void Integrate(float throttle, float loadTorque, float dt)
        {
            var accel = (NetTorque(throttle) - loadTorque) / _def.Inertia;
            Speed = Math.Max(0f, Speed + accel * dt);
        }

        /// <summary>Çalışırken devir stop eşiğinin altına indiyse motoru durdurur.</summary>
        /// <returns>Bu çağrıda stop olduysa true.</returns>
        public bool CheckStall()
        {
            if (Running && Speed < _def.StallSpeed)
            {
                Running = false;
                return true;
            }
            return false;
        }

        private static float Clamp01(float v) => v < 0f ? 0f : (v > 1f ? 1f : v);
    }
}
