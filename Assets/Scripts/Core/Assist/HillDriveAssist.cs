using System;
using Ehliyet.Core.Maneuvers;
using Ehliyet.Core.Vehicles;

namespace Ehliyet.Core.Assist
{
    /// <summary>
    /// Yokuş kalkışı: debriyaj ve gaz ayrı kaydırıcı, fren aç/kapa. Pedal sırası sürücünündür.
    /// Debriyaj kaydırıcısı kavrama bölgesini genişletecek biçimde pedala eşlenir; gaz kaydırıcısı
    /// bir devir ister ve gaz ayağı onu tutar. Motoru çalıştırıp 1. vitesi yardımcı takar.
    /// </summary>
    public sealed class HillDriveAssist : IDriveAssist
    {
        private readonly HillControlsDefinition _def;
        private bool _preparing;
        private bool _startPressed;
        private float _cranked;
        private float _integral;

        public HillDriveAssist(HillControlsDefinition def)
        {
            _def = def ?? throw new ArgumentNullException(nameof(def));
            Reset();
        }

        /// <summary>Motor çalışıp 1. vitese geçilene kadar true; kaydırıcılar henüz etkisiz.</summary>
        public bool IsPreparing => _preparing;

        /// <summary>Marş motoru dönüyor (motor henüz çalışmadı).</summary>
        public bool IsCranking { get; private set; }

        public void Reset()
        {
            _preparing = true;
            _startPressed = false;
            _cranked = 0f;
            _integral = 0f;
            IsCranking = false;
        }

        /// <summary>Kaydırıcı konumunun debriyaj pedalı karşılığı (1 = tam basılı).</summary>
        public float ClutchPedalAt(float slider) => Sample(Clamp01(slider));

        /// <summary>Gaz kaydırıcısının istediği devir (rad/s); boşta 0.</summary>
        public float TargetEngineSpeed(float gas)
        {
            gas = Clamp01(gas);
            if (gas <= _def.GasDeadZone) return 0f;
            var t = (gas - _def.GasDeadZone) / (1f - _def.GasDeadZone);
            return _def.GasMinSpeed + (_def.GasMaxSpeed - _def.GasMinSpeed) * t;
        }

        public DriverInputs Compute(float dt, in AssistCommand command, float steer, in VehicleState state)
        {
            // Düz yol: direksiyon yok.
            if (_preparing)
            {
                var first = GearPosition.Forward(1);
                if (!state.EngineRunning || state.Gear != first)
                    return Prepare(dt, state, first);
                _preparing = false;
                IsCranking = false;
            }

            // Stop ettikten sonra motor kendiliğinden çalışmaz: deneme "Baştan" ile yenilenir.
            return new DriverInputs
            {
                Brake = command.Brake ? _def.BrakePedal : 0f,
                ClutchPedal = ClutchPedalAt(command.Clutch),
                Throttle = Throttle(dt, TargetEngineSpeed(command.Gas), state),
            };
        }

        // Gaz ayağı: hedef devri PI ile tutar. Gaz boştaysa rölantiyi motorun kendi regülatörü tutar.
        private float Throttle(float dt, float targetSpeed, in VehicleState state)
        {
            if (!state.EngineRunning || targetSpeed <= 0f)
            {
                _integral = 0f;
                return 0f;
            }

            var error = targetSpeed - state.EngineSpeed;
            var proportional = _def.ThrottleGain * error;
            var candidate = _integral + _def.ThrottleIntegralGain * error * dt;
            // Gaz sınıra dayanmışken biriktirme (aşım önlenir).
            var output = proportional + candidate;
            if (output >= 0f && output <= _def.ThrottleLimit)
                _integral = candidate;
            return Math.Max(0f, Math.Min(_def.ThrottleLimit, proportional + _integral));
        }

        private DriverInputs Prepare(float dt, in VehicleState state, GearPosition first)
        {
            var inputs = new DriverInputs { Brake = _def.BrakePedal, ClutchPedal = 1f };
            IsCranking = !state.EngineRunning;
            if (!state.EngineRunning)
            {
                _cranked += dt;
                if (_cranked < _def.StarterTime) return inputs;
                // Marş "yükselen kenar"da çalışır: bas-bırak.
                _startPressed = !_startPressed;
                inputs.StartEngine = _startPressed;
            }
            else
            {
                inputs.RequestedGear = first;
            }
            return inputs;
        }

        private float Sample(float slider)
        {
            var x = _def.ClutchSlider;
            var y = _def.ClutchPedal;
            for (int i = 1; i < x.Length; i++)
            {
                if (slider <= x[i])
                {
                    var t = (slider - x[i - 1]) / (x[i] - x[i - 1]);
                    return y[i - 1] + (y[i] - y[i - 1]) * t;
                }
            }
            return y[y.Length - 1];
        }

        private static float Clamp01(float value) => Math.Max(0f, Math.Min(1f, value));
    }
}
