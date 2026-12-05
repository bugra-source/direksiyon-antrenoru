namespace Ehliyet.Core.Vehicles
{
    /// <summary>
    /// Otomatik aktarma: motor ↔ tork konvertörü ↔ vites kutusu ↔ tekerlek, tek alt adımda.
    /// P'de park pimi tekerleği kilitler; N'de tork iletilmez; D/R'de konvertör torku iletilir.
    /// Otomatikte motor stop etmez (konvertör motoru tekerleğe kilitlemez).
    /// </summary>
    public sealed class AutomaticDriveline
    {
        private readonly Engine _engine;
        private readonly AutomaticGearbox _gearbox;
        private readonly TorqueConverterDefinition _converter;
        private readonly float _mass;
        private readonly float _wheelRadius;

        public Engine Engine => _engine;
        public AutomaticGearbox Gearbox => _gearbox;

        /// <summary>Son adımda konvertörün ilettiği tork (Nm).</summary>
        public float ConverterTorque { get; private set; }

        public AutomaticDriveline(VehicleDefinition def)
        {
            _engine = new Engine(def.Engine);
            _gearbox = new AutomaticGearbox(def.AutomaticGearbox);
            _converter = def.TorqueConverter;
            _mass = def.Body.Mass;
            _wheelRadius = def.Body.WheelRadius;
        }

        /// <param name="externalForce">Aktarma dışı itici kuvvetler (eğim + hava), işaretli (N).</param>
        /// <param name="resist">Tutucu kuvvetler (fren + el freni + yuvarlanma), büyüklük (N).</param>
        /// <param name="gearChanged">D'de otomatik vites değiştiyse true.</param>
        public float Step(float dt, float v, float throttle, float externalForce, float resist, out bool gearChanged)
        {
            gearChanged = false;

            if (_gearbox.IsParked)
            {
                ConverterTorque = 0f;
                _engine.Integrate(throttle, 0f, dt);
                return 0f; // park pimi
            }

            var totalRatio = _gearbox.TotalRatio;
            if (totalRatio == 0f)
            {
                ConverterTorque = 0f;
                _engine.Integrate(throttle, 0f, dt);
                return LongitudinalDynamics.StepVelocity(v, externalForce, resist, _mass, dt);
            }

            var k = totalRatio / _wheelRadius;
            var torque = TorqueConverter.Torque(_converter, _engine.Speed, v * k);
            ConverterTorque = torque;
            _engine.Integrate(throttle, torque, dt);
            var vNew = LongitudinalDynamics.StepVelocity(v, torque * k + externalForce, resist, _mass, dt);
            gearChanged = _gearbox.UpdateAutoShift(vNew);
            return vNew;
        }
    }
}
