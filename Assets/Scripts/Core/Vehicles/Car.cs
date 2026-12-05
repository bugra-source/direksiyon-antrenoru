using System;
using Ehliyet.Core.Common;
using Ehliyet.Core.Geometry;

namespace Ehliyet.Core.Vehicles
{
    /// <summary>
    /// B sınıfı otomobil (manuel ya da otomatik). Her Step: girdiler (marş, vites) → alt adımlar
    /// [direksiyon → aktarma + boyuna dinamik → bisiklet modeli] → durum + olaylar.
    /// </summary>
    public sealed class Car : IVehicle
    {
        private readonly VehicleDefinition _def;
        private readonly IRoadGrade _road;
        private readonly SteeringActuator _steering;
        private readonly ManualDriveline _manual;
        private readonly AutomaticDriveline _automatic;
        private readonly Engine _engine;

        private VehiclePose _pose;
        private float _speed;
        private float _signedDistance;
        private float _grade;
        private VehicleEvents _events;
        private bool _prevStartEngine;
        private bool _prevStopEngine;
        private GearPosition? _lastRejectedGear;

        public VehicleDefinition Definition => _def;
        public VehicleState State { get; private set; }

        public Car(VehicleDefinition def, IRoadGrade road = null)
        {
            _def = def ?? throw new ArgumentNullException(nameof(def));
            _road = road ?? FlatRoad.Instance;
            _steering = new SteeringActuator(def.Steering);
            if (def.Transmission == TransmissionType.Manual)
            {
                _manual = new ManualDriveline(def);
                _engine = _manual.Engine;
            }
            else
            {
                _automatic = new AutomaticDriveline(def);
                _engine = _automatic.Engine;
            }
            Teleport(new VehiclePose(System.Numerics.Vector2.Zero, 0f));
        }

        public GearPosition Gear => _manual != null ? _manual.Gearbox.Gear : _automatic.Gearbox.Gear;

        public void Teleport(VehiclePose pose)
        {
            _pose = pose;
            _speed = 0f;
            _signedDistance = 0f;
            _manual?.ReleaseLock();
            _grade = _road.GradeAt(pose.RearAxle, pose.Heading);
            _events = VehicleEvents.None;
            PublishState();
        }

        public OrientedRect GetFootprint() => VehicleGeometry.Footprint(_def.Body, _pose);

        public void GetWheelFootprints(OrientedRect[] output) =>
            VehicleGeometry.Wheels(_def.Body, _pose, _steering.WheelAngle, output);

        public void Step(float dt, in DriverInputs inputs)
        {
            _events = VehicleEvents.None;
            if (dt <= 0f)
            {
                PublishState();
                return;
            }

            HandleIgnition(inputs);
            HandleGearRequest(inputs);

            int n = Math.Max(1, (int)Math.Ceiling(dt / _def.Simulation.MaxSubstep));
            var h = dt / n;
            for (int i = 0; i < n; i++)
                Substep(h, inputs);

            PublishState();
        }

        private void Substep(float h, in DriverInputs inputs)
        {
            _steering.Step(inputs.Steer, h);

            var body = _def.Body;
            _grade = _road.GradeAt(_pose.RearAxle, _pose.Heading);
            var external = LongitudinalDynamics.GradeForce(body.Mass, _grade) +
                           LongitudinalDynamics.AeroForce(_def.Resistance.AeroDrag, _speed);
            var resist = LongitudinalDynamics.BrakeForce(_def.Brakes, inputs.Brake, inputs.Handbrake) +
                         LongitudinalDynamics.RollingResistance(body.Mass, _def.Resistance.RollingCoefficient, _grade);

            var throttle = Clamp01(inputs.Throttle);
            float vNew;
            if (_manual != null)
            {
                var peak = float.PositiveInfinity;
                var sliding = 0f;
                var tyres = _def.Tyres;
                if (tyres != null)
                {
                    var load = body.Mass * PhysicalConstants.Gravity * tyres.DrivenAxleLoadShare /
                               (float)Math.Sqrt(1f + _grade * _grade);
                    peak = tyres.PeakFriction * load;
                    sliding = tyres.SlidingFriction * load;
                }

                var wasSpinning = _manual.WheelSpinning;
                vNew = _manual.Step(h, _speed, throttle, inputs.ClutchPedal, external, resist, out var stalled,
                    peak, sliding);
                if (stalled) _events |= VehicleEvents.Stalled;
                if (_manual.WheelSpinning && !wasSpinning) _events |= VehicleEvents.WheelSpinStarted;
            }
            else
            {
                vNew = _automatic.Step(h, _speed, throttle, external, resist, out var gearChanged);
                if (gearChanged) _events |= VehicleEvents.GearChanged;
            }

            var vAvg = 0.5f * (_speed + vNew);
            _pose = BicycleModel.Integrate(_pose, vAvg, _steering.WheelAngle, body.Wheelbase, h);
            _signedDistance += vAvg * h;
            _speed = vNew;
        }

        private void HandleIgnition(in DriverInputs inputs)
        {
            if (inputs.StartEngine && !_prevStartEngine && !_engine.Running)
            {
                if (CanStart(inputs))
                {
                    _engine.Start();
                    _events |= VehicleEvents.EngineStarted;
                }
                else
                {
                    _events |= VehicleEvents.EngineStartRejected;
                }
            }
            if (inputs.StopEngine && !_prevStopEngine && _engine.Running)
            {
                _engine.Stop();
                _events |= VehicleEvents.EngineStopped;
            }
            _prevStartEngine = inputs.StartEngine;
            _prevStopEngine = inputs.StopEngine;
        }

        /// <summary>Manuel: boşta ya da debriyaj basılı. Otomatik: P ya da N.</summary>
        private bool CanStart(in DriverInputs inputs)
        {
            if (_manual != null)
                return Gear.Kind == GearKind.Neutral || inputs.ClutchPedal >= _def.ManualGearbox.ShiftMinClutchPedal;
            return Gear.Kind == GearKind.Park || Gear.Kind == GearKind.Neutral;
        }

        private void HandleGearRequest(in DriverInputs inputs)
        {
            if (!inputs.RequestedGear.HasValue)
            {
                _lastRejectedGear = null;
                return;
            }
            var requested = inputs.RequestedGear.Value;
            if (requested == Gear)
            {
                _lastRejectedGear = null;
                return;
            }

            var result = _manual != null
                ? _manual.Gearbox.RequestShift(requested, inputs.ClutchPedal, _speed)
                : _automatic.Gearbox.RequestShift(requested, _speed);

            if (result == ShiftResult.Changed)
            {
                _events |= VehicleEvents.GearChanged;
                _lastRejectedGear = null;
            }
            else if (result == ShiftResult.Rejected && _lastRejectedGear != requested)
            {
                // Aynı istek her karede tekrarlansa da olay yalnız ilk reddedilişte.
                _events |= VehicleEvents.GearRejected;
                _lastRejectedGear = requested;
            }
        }

        private void PublishState()
        {
            State = new VehicleState(
                _pose,
                _speed,
                _steering.WheelAngle,
                _engine.Speed,
                _engine.Running,
                Gear,
                _automatic != null ? _automatic.Gearbox.DriveGearIndex : 0,
                _manual != null ? _manual.ClutchEngagement : 0f,
                _signedDistance,
                _grade,
                _events,
                _manual != null && _manual.WheelSpinning);
        }

        private static float Clamp01(float v) => v < 0f ? 0f : (v > 1f ? 1f : v);
    }
}
