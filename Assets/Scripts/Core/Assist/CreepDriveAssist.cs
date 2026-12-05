using System;
using Ehliyet.Core.Vehicles;

namespace Ehliyet.Core.Assist
{
    /// <summary>
    /// Tek sürgülü kolay kontrol: "hareket" komutunu (-1 tam geri .. 0 dur .. +1 tam ileri)
    /// otomatik vitesli aracın gaz, fren, vites ve marş girdilerine çevirir.
    /// Araç fiziği değişmez; yardımcı yalnız sürücünün ayaklarını taklit eder.
    /// Yön değişiminde araç önce tam durur, sonra D/R seçilir.
    /// </summary>
    public sealed class CreepDriveAssist : IDriveAssist
    {
        private readonly CreepAssistDefinition _def;
        private float _integral;
        private int _direction;
        private bool _startPressed;

        public CreepDriveAssist(CreepAssistDefinition def)
        {
            _def = def ?? throw new ArgumentNullException(nameof(def));
        }

        /// <summary>Araç yeniden yerleştirildiğinde birikmiş durumu siler.</summary>
        public void Reset()
        {
            _integral = 0f;
            _direction = 0;
            _startPressed = false;
        }

        /// <summary>Bir simülasyon adımının sürücü girdisi.</summary>
        public DriverInputs Compute(float dt, in AssistCommand command, float steer, in VehicleState state)
        {
            var move = command.Move;
            var inputs = new DriverInputs { Steer = steer };
            if (!state.EngineRunning)
                return Start(inputs, state);
            _startPressed = false;

            var amount = Math.Min(Math.Abs(move), 1f);
            var direction = amount > _def.DeadZone ? Math.Sign(move) : 0;
            if (direction != _direction)
            {
                _direction = direction;
                _integral = 0f;
            }

            var speed = Math.Abs(state.Speed);
            if (direction == 0)
                return Brake(inputs, speed);

            var gear = direction > 0 ? GearPosition.Drive : GearPosition.Reverse;
            if (state.Gear != gear)
            {
                if (speed <= _def.StopSpeed)
                    inputs.RequestedGear = gear;
                return Brake(inputs, speed);
            }

            var target = _def.MaxSpeed * (amount - _def.DeadZone) / (1f - _def.DeadZone);
            ControlSpeed(ref inputs, dt, target - state.Speed * direction);
            return inputs;
        }

        // Otomatikte marş P ya da N'de basar; düğme "yükselen kenar"da çalıştığı için bas-bırak yapılır.
        private DriverInputs Start(DriverInputs inputs, in VehicleState state)
        {
            inputs.Brake = _def.HoldBrake;
            if (state.Gear.Kind != GearKind.Park && state.Gear.Kind != GearKind.Neutral)
            {
                inputs.RequestedGear = GearPosition.Neutral;
                return inputs;
            }
            _startPressed = !_startPressed;
            inputs.StartEngine = _startPressed;
            return inputs;
        }

        private DriverInputs Brake(DriverInputs inputs, float speed)
        {
            inputs.Brake = speed > _def.StopSpeed ? _def.StopBrake : _def.HoldBrake;
            return inputs;
        }

        // PI denetleyici: artı çıkış gaz, eksi çıkış fren.
        private void ControlSpeed(ref DriverInputs inputs, float dt, float error)
        {
            var proportional = _def.SpeedGain * error;
            var candidate = _integral + _def.SpeedIntegralGain * error * dt;

            // Pedal sınıra dayanmışken biriktirme (aşım önlenir).
            var output = proportional + candidate;
            if (output <= _def.ThrottleLimit && output >= -_def.HoldBrake)
                _integral = candidate;
            output = proportional + _integral;

            if (output >= 0f)
                inputs.Throttle = Math.Min(output, _def.ThrottleLimit);
            else
                inputs.Brake = Math.Min(-output, 1f);
        }
    }
}
