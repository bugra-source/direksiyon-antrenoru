using System;
using Ehliyet.Core.Vehicles;

namespace Ehliyet.Core.Assist
{
    /// <summary>
    /// Ani fren: gaz sürgüsü hedef hızı verir (otomatik araçta gaz/yumuşak fren PI denetleyicisi),
    /// FREN düğmesi basılıyken tam fren, gaz yok. Direksiyon yok; araç düz gider. Sürgü bırakılınca
    /// (hedef 0) araç yumuşakça durur ve tutulur. Marş ve D vitesi yardımcıdan. Araç fiziği değişmez.
    /// </summary>
    public sealed class EmergencyDriveAssist : IDriveAssist
    {
        private readonly EmergencyAssistDefinition _def;
        private float _integral;
        private bool _startPressed;

        public EmergencyDriveAssist(EmergencyAssistDefinition def)
        {
            _def = def ?? throw new ArgumentNullException(nameof(def));
        }

        /// <summary>Son adımda FREN düğmesi basılıydı (yumuşak ve tutma frenleri sayılmaz).</summary>
        public bool BrakeApplied { get; private set; }

        /// <summary>
        /// Deneme başarısız bitti: sürgü ve FREN yok sayılır, araç frenle durdurulup tutulur.
        /// <see cref="Reset"/> kaldırır.
        /// </summary>
        public bool Halted { get; set; }

        /// <summary>Sürgü konumunun hedef hızı (m/s).</summary>
        public float TargetSpeed(float gas)
        {
            gas = Math.Max(0f, Math.Min(1f, gas));
            if (gas <= _def.GasDeadZone) return 0f;
            return _def.MaxSpeed * (gas - _def.GasDeadZone) / (1f - _def.GasDeadZone);
        }

        public void Reset()
        {
            _integral = 0f;
            _startPressed = false;
            BrakeApplied = false;
            Halted = false;
        }

        public DriverInputs Compute(float dt, in AssistCommand command, float steer, in VehicleState state)
        {
            var inputs = new DriverInputs { Steer = steer };
            BrakeApplied = false;
            if (!state.EngineRunning)
                return Start(inputs, state);
            _startPressed = false;

            if (state.Gear != GearPosition.Drive)
            {
                inputs.Brake = _def.HoldBrake;
                inputs.RequestedGear = GearPosition.Drive;
                return inputs;
            }

            if (Halted)
            {
                _integral = 0f;
                inputs.Brake = _def.BrakePedal;
                return inputs;
            }

            if (command.Brake)
            {
                BrakeApplied = true;
                _integral = 0f;
                inputs.Brake = _def.BrakePedal;
                return inputs;
            }

            var target = TargetSpeed(command.Gas);
            if (target <= 0f)
            {
                _integral = 0f;
                inputs.Brake = Math.Abs(state.Speed) > _def.StopSpeed ? _def.SoftBrakeLimit : _def.HoldBrake;
                return inputs;
            }

            ControlSpeed(ref inputs, dt, target - state.Speed);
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

        // PI denetleyici: artı çıkış gaz, eksi çıkış yumuşak fren.
        private void ControlSpeed(ref DriverInputs inputs, float dt, float error)
        {
            var proportional = _def.SpeedGain * error;
            var candidate = _integral + _def.SpeedIntegralGain * error * dt;

            // Pedal sınıra dayanmışken biriktirme (aşım önlenir).
            var output = proportional + candidate;
            if (output <= _def.ThrottleLimit && output >= -_def.SoftBrakeLimit)
                _integral = candidate;
            output = proportional + _integral;

            if (output >= 0f)
                inputs.Throttle = Math.Min(output, _def.ThrottleLimit);
            else
                inputs.Brake = Math.Min(-output, _def.SoftBrakeLimit);
        }
    }
}
