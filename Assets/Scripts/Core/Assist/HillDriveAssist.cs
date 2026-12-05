using System;
using Ehliyet.Core.Maneuvers;
using Ehliyet.Core.Vehicles;

namespace Ehliyet.Core.Assist
{
    /// <summary>Yokuş kaydırıcısının bölgeleri, alttan üste.</summary>
    public enum HillZone
    {
        Hold,
        Prepare,
        Bite,
        Move,
        Release
    }

    /// <summary>
    /// Yokuş kalkışı için tek kaydırıcı (0 alt .. 1 üst): manuel araçta fren, debriyaj ve gazı
    /// birlikte sürer. Gaz, kaydırıcının istediği devri tutar. Pedal sırası eşlemeye gömülüdür; sürücünün işi debriyajı bırakma hızıdır
    /// (hızlı çıkarsa motor stop eder). Motoru çalıştırıp 1. vitesi kendisi takar.
    /// </summary>
    public sealed class HillDriveAssist : IDriveAssist
    {
        private readonly HillControlsDefinition _def;
        private bool _preparing;
        private bool _startPressed;
        private float _integral;

        public HillDriveAssist(HillControlsDefinition def)
        {
            _def = def ?? throw new ArgumentNullException(nameof(def));
            Reset();
        }

        /// <summary>Motor çalışıp 1. vitese geçilene kadar true; kaydırıcı henüz etkisiz.</summary>
        public bool IsPreparing => _preparing;

        public void Reset()
        {
            _preparing = true;
            _startPressed = false;
            _integral = 0f;
        }

        public HillZone ZoneAt(float slider)
        {
            var zone = 0;
            while (zone < _def.Zones.Length && slider >= _def.Zones[zone])
                zone++;
            return (HillZone)zone;
        }

        public DriverInputs Compute(float dt, float command, float steer, in VehicleState state)
        {
            // Düz yol: direksiyon yok.
            if (_preparing)
            {
                var first = GearPosition.Forward(1);
                if (!state.EngineRunning || state.Gear != first)
                    return Prepare(state, first);
                _preparing = false;
            }

            // Stop ettikten sonra motor kendiliğinden çalışmaz: deneme "Baştan" ile yenilenir.
            var s = Math.Max(0f, Math.Min(1f, command));
            return new DriverInputs
            {
                Brake = Sample(_def.Brake, s),
                ClutchPedal = Sample(_def.Clutch, s),
                Throttle = Throttle(dt, Sample(_def.EngineSpeed, s), state),
            };
        }

        // Gaz ayağı: hedef devri PI ile tutar. Rölantiyi motorun kendi regülatörü tutar.
        private float Throttle(float dt, float targetSpeed, in VehicleState state)
        {
            if (!state.EngineRunning)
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

        private DriverInputs Prepare(in VehicleState state, GearPosition first)
        {
            var inputs = new DriverInputs { Brake = _def.Brake[0], ClutchPedal = 1f };
            if (!state.EngineRunning)
            {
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

        private float Sample(float[] values, float slider)
        {
            var x = _def.Slider;
            for (int i = 1; i < x.Length; i++)
            {
                if (slider <= x[i])
                {
                    var t = (slider - x[i - 1]) / (x[i] - x[i - 1]);
                    return values[i - 1] + (values[i] - values[i - 1]) * t;
                }
            }
            return values[values.Length - 1];
        }
    }
}
