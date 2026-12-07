using Ehliyet.Core.Data;
using Newtonsoft.Json.Linq;

namespace Ehliyet.Core.Vehicles
{
    /// <summary>
    /// Taşıt veri dosyasını (ör. b-manual.json) <see cref="VehicleDefinition"/>'a çevirir.
    /// Core dosya okumaz: JSON metni dışarıdan verilir (Game: TextAsset.text, testler: dosya).
    /// </summary>
    public static class VehicleDefinitionLoader
    {
        public static VehicleDefinition Load(string json, string fileLabel = "vehicle")
        {
            var root = ParamReader.ParseRoot(json, fileLabel);
            var r = new ParamReader();

            var id = r.ReadString(root, "id");
            var vehicleClass = r.ReadString(root, "vehicleClass");
            var transmission = ParseTransmission(r.ReadString(root, "transmission"), fileLabel);

            var def = new VehicleDefinition
            {
                Id = id,
                VehicleClass = vehicleClass,
                Transmission = transmission,
                Body = ReadBody(r, r.Section(root, "body")),
                Cabin = r.HasSection(root, "cabin") ? ReadCabin(r, r.Section(root, "cabin")) : null,
                Steering = ReadSteering(r, r.Section(root, "steering")),
                Signal = ReadSignal(r, r.Section(root, "signal")),
                Engine = ReadEngine(r, r.Section(root, "engine")),
                Clutch = transmission == TransmissionType.Manual ? ReadClutch(r, r.Section(root, "clutch")) : null,
                ManualGearbox = transmission == TransmissionType.Manual
                    ? ReadManualGearbox(r, r.Section(root, "gearbox")) : null,
                AutomaticGearbox = transmission == TransmissionType.Automatic
                    ? ReadAutomaticGearbox(r, r.Section(root, "gearbox")) : null,
                TorqueConverter = transmission == TransmissionType.Automatic
                    ? ReadTorqueConverter(r, r.Section(root, "torqueConverter")) : null,
                Tyres = transmission == TransmissionType.Manual ? ReadTyres(r, r.Section(root, "tyres")) : null,
                Brakes = ReadBrakes(r, r.Section(root, "brakes")),
                Resistance = ReadResistance(r, r.Section(root, "resistance")),
                Simulation = ReadSimulation(r, r.Section(root, "simulation")),
                Params = r.Params,
            };

            VehicleDefinitionValidator.Validate(def, fileLabel);
            return def;
        }

        private static TransmissionType ParseTransmission(string text, string fileLabel)
        {
            switch (text)
            {
                case "manual": return TransmissionType.Manual;
                case "automatic": return TransmissionType.Automatic;
                default: throw new DataException($"{fileLabel}: transmission must be manual | automatic.");
            }
        }

        private static BodyDefinition ReadBody(ParamReader r, JObject s)
        {
            const string p = "body";
            return new BodyDefinition
            {
                Wheelbase = r.Read(s, "wheelbase", Dimension.Length, p),
                FrontOverhang = r.Read(s, "frontOverhang", Dimension.Length, p),
                RearOverhang = r.Read(s, "rearOverhang", Dimension.Length, p),
                Width = r.Read(s, "width", Dimension.Length, p),
                Height = r.Read(s, "height", Dimension.Length, p),
                TrackWidth = r.Read(s, "trackWidth", Dimension.Length, p),
                WheelRadius = r.Read(s, "wheelRadius", Dimension.Length, p),
                TyreWidth = r.Read(s, "tyreWidth", Dimension.Length, p),
                Mass = r.Read(s, "mass", Dimension.Mass, p),
            };
        }

        private static CabinDefinition ReadCabin(ParamReader r, JObject s)
        {
            const string p = "cabin";
            return new CabinDefinition
            {
                Eye = new CabinPoint(
                    r.Read(s, "eyeForward", Dimension.Length, p),
                    r.Read(s, "eyeLeft", Dimension.Length, p),
                    r.Read(s, "eyeHeight", Dimension.Length, p)),
                SteeringWheelLockTurns = r.Read(s, "steeringWheelLockTurns", Dimension.Dimensionless, p),
                LeftMirror = ReadMirror(r, r.Section(s, "leftMirror", p), p + ".leftMirror"),
                RightMirror = ReadMirror(r, r.Section(s, "rightMirror", p), p + ".rightMirror"),
                InteriorMirror = ReadMirror(r, r.Section(s, "interiorMirror", p), p + ".interiorMirror"),
            };
        }

        private static MirrorDefinition ReadMirror(ParamReader r, JObject s, string p)
        {
            return new MirrorDefinition
            {
                Position = new CabinPoint(
                    r.Read(s, "forward", Dimension.Length, p),
                    r.Read(s, "left", Dimension.Length, p),
                    r.Read(s, "height", Dimension.Length, p)),
                OutwardAngle = r.Read(s, "outwardAngle", Dimension.Angle, p),
                DownAngle = r.Read(s, "downAngle", Dimension.Angle, p),
                HorizontalFov = r.Read(s, "horizontalFov", Dimension.Angle, p),
            };
        }

        private static SteeringDefinition ReadSteering(ParamReader r, JObject s)
        {
            const string p = "steering";
            return new SteeringDefinition
            {
                MaxWheelAngle = r.Read(s, "maxWheelAngle", Dimension.Angle, p),
                WheelAngleRate = r.Read(s, "wheelAngleRate", Dimension.AngularRate, p),
            };
        }

        private static SignalDefinition ReadSignal(ParamReader r, JObject s)
        {
            const string p = "signal";
            return new SignalDefinition
            {
                ArmWheelAngle = r.Read(s, "armWheelAngle", Dimension.Angle, p),
                CancelWheelAngle = r.Read(s, "cancelWheelAngle", Dimension.Angle, p),
                BlinkPeriod = r.Read(s, "blinkPeriod", Dimension.Time, p),
            };
        }

        private static EngineDefinition ReadEngine(ParamReader r, JObject s)
        {
            const string p = "engine";
            return new EngineDefinition
            {
                IdleSpeed = r.Read(s, "idleSpeed", Dimension.AngularSpeed, p),
                StallSpeed = r.Read(s, "stallSpeed", Dimension.AngularSpeed, p),
                MaxSpeed = r.Read(s, "maxSpeed", Dimension.AngularSpeed, p),
                TorqueCurve = r.ReadTable(s, "torqueCurve", Dimension.AngularSpeed, Dimension.Torque, p),
                Inertia = r.Read(s, "inertia", Dimension.Inertia, p),
                FrictionTorque = r.Read(s, "frictionTorque", Dimension.Torque, p),
                FrictionPerSpeed = r.Read(s, "frictionPerSpeed", Dimension.TorquePerAngularSpeed, p),
                IdleGovernorGain = r.Read(s, "idleGovernorGain", Dimension.TorquePerAngularSpeed, p),
                IdleGovernorMaxTorque = r.Read(s, "idleGovernorMaxTorque", Dimension.Torque, p),
            };
        }

        private static ClutchDefinition ReadClutch(ParamReader r, JObject s)
        {
            const string p = "clutch";
            return new ClutchDefinition
            {
                EngagementStartPedal = r.Read(s, "engagementStartPedal", Dimension.Dimensionless, p),
                FullEngagementPedal = r.Read(s, "fullEngagementPedal", Dimension.Dimensionless, p),
                MaxTorque = r.Read(s, "maxTorque", Dimension.Torque, p),
            };
        }

        private static ManualGearboxDefinition ReadManualGearbox(ParamReader r, JObject s)
        {
            const string p = "gearbox";
            return new ManualGearboxDefinition
            {
                ForwardRatios = r.ReadArray(s, "forwardRatios", Dimension.Dimensionless, p),
                ReverseRatio = r.Read(s, "reverseRatio", Dimension.Dimensionless, p),
                FinalDrive = r.Read(s, "finalDrive", Dimension.Dimensionless, p),
                ShiftMinClutchPedal = r.Read(s, "shiftMinClutchPedal", Dimension.Dimensionless, p),
                DirectionChangeMaxSpeed = r.Read(s, "directionChangeMaxSpeed", Dimension.Speed, p),
            };
        }

        private static AutomaticGearboxDefinition ReadAutomaticGearbox(ParamReader r, JObject s)
        {
            const string p = "gearbox";
            return new AutomaticGearboxDefinition
            {
                ForwardRatios = r.ReadArray(s, "forwardRatios", Dimension.Dimensionless, p),
                ReverseRatio = r.Read(s, "reverseRatio", Dimension.Dimensionless, p),
                FinalDrive = r.Read(s, "finalDrive", Dimension.Dimensionless, p),
                UpshiftSpeeds = r.ReadArray(s, "upshiftSpeeds", Dimension.Speed, p),
                DownshiftSpeeds = r.ReadArray(s, "downshiftSpeeds", Dimension.Speed, p),
                DirectionChangeMaxSpeed = r.Read(s, "directionChangeMaxSpeed", Dimension.Speed, p),
            };
        }

        private static TorqueConverterDefinition ReadTorqueConverter(ParamReader r, JObject s)
        {
            return new TorqueConverterDefinition
            {
                CapacityFactor = r.Read(s, "capacityFactor", Dimension.TorquePerAngularSpeedSquared, "torqueConverter"),
            };
        }

        private static TyreDefinition ReadTyres(ParamReader r, JObject s)
        {
            const string p = "tyres";
            return new TyreDefinition
            {
                PeakFriction = r.Read(s, "peakFriction", Dimension.Dimensionless, p),
                SlidingFriction = r.Read(s, "slidingFriction", Dimension.Dimensionless, p),
                DrivenAxleLoadShare = r.Read(s, "drivenAxleLoadShare", Dimension.Dimensionless, p),
                DrivenWheelInertia = r.Read(s, "drivenWheelInertia", Dimension.Inertia, p),
            };
        }

        private static BrakesDefinition ReadBrakes(ParamReader r, JObject s)
        {
            const string p = "brakes";
            return new BrakesDefinition
            {
                MaxForce = r.Read(s, "maxForce", Dimension.Force, p),
                HandbrakeForce = r.Read(s, "handbrakeForce", Dimension.Force, p),
            };
        }

        private static ResistanceDefinition ReadResistance(ParamReader r, JObject s)
        {
            const string p = "resistance";
            return new ResistanceDefinition
            {
                RollingCoefficient = r.Read(s, "rollingCoefficient", Dimension.Dimensionless, p),
                AeroDrag = r.Read(s, "aeroDrag", Dimension.AeroDrag, p),
            };
        }

        private static SimulationDefinition ReadSimulation(ParamReader r, JObject s)
        {
            return new SimulationDefinition
            {
                MaxSubstep = r.Read(s, "maxSubstep", Dimension.Time, "simulation"),
            };
        }
    }
}
