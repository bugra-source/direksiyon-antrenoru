using System;

namespace Ehliyet.Core.Vehicles
{
    /// <summary>
    /// Manuel aktarma: motor ↔ debriyaj ↔ vites kutusu ↔ tekerlek, tek alt adımda.
    /// • Boşta ya da debriyaj basılıyken motor ve araç ayrı integre edilir.
    /// • Debriyaj kayarken aralarındaki tork ±kapasite; kayma sıfırdan geçince momentum korunarak kilitlenir.
    /// • Kilitliyken tek eşdeğer kütle (m + J_motor·k²); gereken debriyaj torku kapasiteyi aşarsa kilit çözülür.
    /// k = toplam oran / tekerlek yarıçapı (motor açısal hızı = v · k).
    /// </summary>
    public sealed class ManualDriveline
    {
        /// <summary>Bu kaymanın altında (rad/s) kilitlenme denenir; sayısal tolerans, ayar değeri değil.</summary>
        private const float LockSlipTolerance = 1e-3f;

        private readonly Engine _engine;
        private readonly Clutch _clutch;
        private readonly ManualGearbox _gearbox;
        private readonly float _mass;
        private readonly float _wheelRadius;
        private bool _locked;

        public Engine Engine => _engine;
        public ManualGearbox Gearbox => _gearbox;
        public bool ClutchLocked => _locked;
        public float ClutchEngagement { get; private set; }

        public ManualDriveline(VehicleDefinition def)
        {
            _engine = new Engine(def.Engine);
            _clutch = new Clutch(def.Clutch);
            _gearbox = new ManualGearbox(def.ManualGearbox);
            _mass = def.Body.Mass;
            _wheelRadius = def.Body.WheelRadius;
        }

        /// <summary>Araç dışarıdan yerleştirildiğinde (ışınlama) debriyaj kilidini bırakır.</summary>
        public void ReleaseLock() => _locked = false;

        /// <param name="v">Araç hızı (m/s, işaretli).</param>
        /// <param name="externalForce">Aktarma dışı itici kuvvetler (eğim + hava), işaretli (N).</param>
        /// <param name="resist">Tutucu kuvvetler (fren + el freni + yuvarlanma), büyüklük (N).</param>
        /// <param name="stalled">Bu adımda motor stop ettiyse true.</param>
        /// <returns>Yeni hız.</returns>
        public float Step(float dt, float v, float throttle, float clutchPedal, float externalForce, float resist,
            out bool stalled)
        {
            var vNew = Integrate(dt, v, throttle, clutchPedal, externalForce, resist);
            stalled = _engine.CheckStall();
            return vNew;
        }

        private float Integrate(float dt, float v, float throttle, float clutchPedal, float externalForce, float resist)
        {
            var totalRatio = _gearbox.TotalRatio;
            ClutchEngagement = _clutch.Engagement(clutchPedal);
            var capacity = totalRatio == 0f ? 0f : _clutch.Capacity(clutchPedal);

            if (capacity <= 0f)
            {
                _locked = false;
                _engine.Integrate(throttle, 0f, dt);
                return LongitudinalDynamics.StepVelocity(v, externalForce, resist, _mass, dt);
            }

            var k = totalRatio / _wheelRadius;
            var inputSpeed = v * k;
            var je = _engine.Definition.Inertia;

            if (!_locked && Math.Abs(_engine.Speed - inputSpeed) < LockSlipTolerance)
                _locked = true;

            if (_locked)
            {
                var combustion = _engine.CombustionTorque(throttle);
                var frictionMag = _engine.FrictionMagnitudeAt(inputSpeed);
                var effMass = _mass + je * k * k;
                var drive = combustion * k + externalForce;
                var res = resist + frictionMag * Math.Abs(k);
                var vLocked = LongitudinalDynamics.StepVelocity(v, drive, res, effMass, dt);

                // Kilidi sürdürmek için debriyajın iletmesi gereken tork: T_c = T_yanma − T_sürtünme − J·α
                var engineAccel = (vLocked - v) / dt * k;
                var frictionSigned = inputSpeed > 0f ? frictionMag : (inputSpeed < 0f ? -frictionMag : 0f);
                var required = combustion - frictionSigned - je * engineAccel;
                if (Math.Abs(required) <= capacity)
                {
                    _engine.SetSpeed(vLocked * k);
                    return vLocked;
                }
                _locked = false;
            }

            // Kayan debriyaj
            var slip = _engine.Speed - inputSpeed;
            var clutchTorque = capacity * Math.Sign(slip);
            _engine.Integrate(throttle, clutchTorque, dt);
            var vSlip = LongitudinalDynamics.StepVelocity(v, clutchTorque * k + externalForce, resist, _mass, dt);

            var slipAfter = _engine.Speed - vSlip * k;
            if (slip != 0f && Math.Sign(slipAfter) != Math.Sign(slip))
            {
                // Kayma sıfırdan geçti: açısal momentum korunarak ortak hızda kilitle.
                var jv = _mass / (k * k);
                var common = (je * _engine.Speed + jv * vSlip * k) / (je + jv);
                _engine.SetSpeed(common);
                vSlip = common / k;
                _locked = true;
            }
            return vSlip;
        }
    }
}
