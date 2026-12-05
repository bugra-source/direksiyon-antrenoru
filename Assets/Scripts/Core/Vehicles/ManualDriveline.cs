using System;

namespace Ehliyet.Core.Vehicles
{
    /// <summary>
    /// Manuel aktarma: motor ↔ debriyaj ↔ vites kutusu ↔ tekerlek, tek alt adımda.
    /// • Boşta ya da debriyaj basılıyken motor ve araç ayrı integre edilir.
    /// • Debriyaj kayarken aralarındaki tork ±kapasite; kayma sıfırdan geçince momentum korunarak kilitlenir.
    /// • Kilitliyken tek eşdeğer kütle (m + J_motor·k²); gereken debriyaj torku kapasiteyi aşarsa kilit çözülür.
    /// k = toplam oran / tekerlek yarıçapı (motor açısal hızı = v · k).
    /// • Debriyajın istediği kuvvet lastik tutunmasını aşarsa patinaj: tekerlek çevre hızı araçtan ayrılır,
    ///   araca yalnız kayma sürtünmesi iletilir; iki hız buluşunca tutunma geri gelir.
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
        /// <summary>Çeker tekerlek eylemsizliğinin çevredeki eşdeğer kütlesi (kg).</summary>
        private readonly float _wheelMass;
        private bool _locked;
        private float _wheelSpeed;
        private float _spinSign;

        public Engine Engine => _engine;
        public ManualGearbox Gearbox => _gearbox;
        public bool ClutchLocked => _locked;
        public float ClutchEngagement { get; private set; }
        /// <summary>Çeker tekerlekler patinajda.</summary>
        public bool WheelSpinning { get; private set; }

        public ManualDriveline(VehicleDefinition def)
        {
            _engine = new Engine(def.Engine);
            _clutch = new Clutch(def.Clutch);
            _gearbox = new ManualGearbox(def.ManualGearbox);
            _mass = def.Body.Mass;
            _wheelRadius = def.Body.WheelRadius;
            _wheelMass = def.Tyres == null ? 0f : def.Tyres.DrivenWheelInertia / (_wheelRadius * _wheelRadius);
        }

        /// <summary>Araç dışarıdan yerleştirildiğinde (ışınlama) debriyaj kilidini bırakır.</summary>
        public void ReleaseLock()
        {
            _locked = false;
            WheelSpinning = false;
        }

        /// <param name="v">Araç hızı (m/s, işaretli).</param>
        /// <param name="externalForce">Aktarma dışı itici kuvvetler (eğim + hava), işaretli (N).</param>
        /// <param name="resist">Tutucu kuvvetler (fren + el freni + yuvarlanma), büyüklük (N).</param>
        /// <param name="stalled">Bu adımda motor stop ettiyse true.</param>
        /// <param name="peakGrip">Lastiğin kaymadan iletebileceği azami kuvvet (N); verilmezse sınırsız.</param>
        /// <param name="slidingGrip">Patinajda iletilen kuvvet (N).</param>
        /// <returns>Yeni hız.</returns>
        public float Step(float dt, float v, float throttle, float clutchPedal, float externalForce, float resist,
            out bool stalled, float peakGrip = float.PositiveInfinity, float slidingGrip = 0f)
        {
            float vNew;
            if (WheelSpinning)
            {
                vNew = Spin(dt, v, throttle, clutchPedal, externalForce, resist, slidingGrip);
            }
            else
            {
                var engineSpeed = _engine.Speed;
                var locked = _locked;
                vNew = Integrate(dt, v, throttle, clutchPedal, externalForce, resist, _mass, out var tyreForce);
                // Fren tekerleği tuttuğu kadar tahrik kuvvetini karşılar.
                if (_wheelMass > 0f && Math.Abs(tyreForce) > peakGrip + resist)
                {
                    // Bu alt adımı patinajla yeniden hesapla.
                    _engine.SetSpeed(engineSpeed);
                    _locked = locked;
                    WheelSpinning = true;
                    _wheelSpeed = v;
                    _spinSign = Math.Sign(tyreForce);
                    vNew = Spin(dt, v, throttle, clutchPedal, externalForce, resist, slidingGrip);
                }
            }
            stalled = _engine.CheckStall();
            return vNew;
        }

        // Araç kayma sürtünmesiyle itilir; motor ve debriyaj ayrı dönen tekerleği sürer.
        private float Spin(float dt, float v, float throttle, float clutchPedal, float externalForce, float resist,
            float slidingGrip)
        {
            if (_gearbox.TotalRatio == 0f || _clutch.Capacity(clutchPedal) <= 0f)
            {
                WheelSpinning = false;
                return Integrate(dt, v, throttle, clutchPedal, externalForce, resist, _mass, out _);
            }

            var slide = slidingGrip * _spinSign;
            var vNew = LongitudinalDynamics.StepVelocity(v, externalForce + slide, resist, _mass, dt);
            _wheelSpeed = Integrate(dt, _wheelSpeed, throttle, clutchPedal, -slide, resist, _wheelMass, out _);

            if (Math.Sign(_wheelSpeed - vNew) != Math.Sign(_spinSign))
            {
                WheelSpinning = false;
                if (_locked) _engine.SetSpeed(vNew * _gearbox.TotalRatio / _wheelRadius);
            }
            return vNew;
        }

        /// <param name="mass">Aktarmanın sürdüğü kütle: araç ya da patinajdaki tekerlek.</param>
        /// <param name="tyreForce">Debriyajın tekerleğe ilettiği kuvvet (N, işaretli).</param>
        private float Integrate(float dt, float v, float throttle, float clutchPedal, float externalForce, float resist,
            float mass, out float tyreForce)
        {
            tyreForce = 0f;
            var totalRatio = _gearbox.TotalRatio;
            ClutchEngagement = _clutch.Engagement(clutchPedal);
            var capacity = totalRatio == 0f ? 0f : _clutch.Capacity(clutchPedal);

            if (capacity <= 0f)
            {
                _locked = false;
                _engine.Integrate(throttle, 0f, dt);
                return LongitudinalDynamics.StepVelocity(v, externalForce, resist, mass, dt);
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
                var effMass = mass + je * k * k;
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
                    tyreForce = required * k;
                    return vLocked;
                }
                _locked = false;
            }

            // Kayan debriyaj
            var slip = _engine.Speed - inputSpeed;
            var clutchTorque = capacity * Math.Sign(slip);
            _engine.Integrate(throttle, clutchTorque, dt);
            tyreForce = clutchTorque * k;
            var vSlip = LongitudinalDynamics.StepVelocity(v, tyreForce + externalForce, resist, mass, dt);

            var slipAfter = _engine.Speed - vSlip * k;
            if (slip != 0f && Math.Sign(slipAfter) != Math.Sign(slip))
            {
                // Kayma sıfırdan geçti: açısal momentum korunarak ortak hızda kilitle.
                var jv = mass / (k * k);
                var common = (je * _engine.Speed + jv * vSlip * k) / (je + jv);
                _engine.SetSpeed(common);
                vSlip = common / k;
                _locked = true;
            }
            return vSlip;
        }
    }
}
