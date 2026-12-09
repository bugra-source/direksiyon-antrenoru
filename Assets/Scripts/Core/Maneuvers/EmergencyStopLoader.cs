using Ehliyet.Core.Assist;
using Ehliyet.Core.Data;

namespace Ehliyet.Core.Maneuvers
{
    public static class EmergencyStopLoader
    {
        public static EmergencyStopDefinition Load(string json, string fileLabel = "emergency-stop")
        {
            var root = ParamReader.ParseRoot(json, fileLabel);
            var r = new ParamReader();

            var road = r.Section(root, "road");
            var attempt = r.Section(root, "attempt");
            var checks = r.Section(root, "checks");
            var controls = r.Section(root, "controls");
            var scenery = r.Section(root, "scenery");

            var scheme = r.ReadString(controls, "scheme", "controls");
            Check(scheme == "emergency", fileLabel, $"controls.scheme must be 'emergency', not '{scheme}'");

            var def = new EmergencyStopDefinition
            {
                Id = r.ReadString(root, "id"),
                NameKey = r.ReadString(root, "nameKey"),
                ControlScheme = ControlScheme.Emergency,
                LaneWidth = r.Read(road, "laneWidth", Dimension.Length, "road"),
                RoadLength = r.Read(road, "length", Dimension.Length, "road"),
                SignalDistanceMin = r.Read(attempt, "signalDistanceMin", Dimension.Length, "attempt"),
                SignalDistanceMax = r.Read(attempt, "signalDistanceMax", Dimension.Length, "attempt"),
                StationarySpeed = r.Read(attempt, "stationarySpeed", Dimension.Speed, "attempt"),
                EarlyStartDistance = r.Read(attempt, "earlyStartDistance", Dimension.Length, "attempt"),
                FinishDistance = r.Read(attempt, "finishDistance", Dimension.Length, "attempt"),
                DemoSignalDistance = r.Read(r.Section(root, "demo"), "signalDistance", Dimension.Length, "demo"),
                Checks = new EmergencyStopChecks
                {
                    StartSignal = ObservationChecksReader.Signal(r, checks, "startSignal"),
                    StartMirrors = ObservationChecksReader.Mirrors(r, checks, "startMirrors"),
                    StartShoulder = ObservationChecksReader.Shoulder(r, checks, "startShoulder"),
                },
                Controls = new EmergencyAssistDefinition
                {
                    MaxSpeed = r.Read(controls, "maxSpeed", Dimension.Speed, "controls"),
                    GasDeadZone = r.Read(controls, "gasDeadZone", Dimension.Dimensionless, "controls"),
                    ThrottleLimit = r.Read(controls, "throttleLimit", Dimension.Dimensionless, "controls"),
                    BrakePedal = r.Read(controls, "brakePedal", Dimension.Dimensionless, "controls"),
                    SoftBrakeLimit = r.Read(controls, "softBrakeLimit", Dimension.Dimensionless, "controls"),
                    HoldBrake = r.Read(controls, "holdBrake", Dimension.Dimensionless, "controls"),
                    SpeedGain = r.Read(controls, "speedGain", Dimension.Dimensionless, "controls"),
                    SpeedIntegralGain = r.Read(controls, "speedIntegralGain", Dimension.Dimensionless, "controls"),
                    StopSpeed = r.Read(controls, "stopSpeed", Dimension.Speed, "controls"),
                },
                Scenery = new EmergencySceneryDefinition
                {
                    CurbWidth = r.Read(scenery, "curbWidth", Dimension.Length, "scenery"),
                    CurbHeight = r.Read(scenery, "curbHeight", Dimension.Length, "scenery"),
                    VergeWidth = r.Read(scenery, "vergeWidth", Dimension.Length, "scenery"),
                    PostSpacing = r.Read(scenery, "postSpacing", Dimension.Length, "scenery"),
                    PostHeight = r.Read(scenery, "postHeight", Dimension.Length, "scenery"),
                    DashLength = r.Read(scenery, "dashLength", Dimension.Length, "scenery"),
                },
                Params = r.Params,
            };

            Validate(def, fileLabel);
            return def;
        }

        private static void Validate(EmergencyStopDefinition d, string label)
        {
            Check(d.LaneWidth > 0f && d.RoadLength > 0f, label, "road dimensions must be > 0");
            Check(d.SignalDistanceMin >= 0f && d.SignalDistanceMax >= d.SignalDistanceMin, label,
                "attempt.signalDistanceMin/Max must satisfy 0 <= min <= max");
            Check(d.StationarySpeed > 0f && d.EarlyStartDistance > 0f && d.FinishDistance > d.EarlyStartDistance,
                label, "attempt values must be > 0 and finishDistance > earlyStartDistance");

            Check(d.DemoSignalDistance >= d.SignalDistanceMin && d.DemoSignalDistance <= d.SignalDistanceMax, label,
                "demo.signalDistance must lie inside attempt.signalDistanceMin/Max");

            var sc = d.Scenery;
            // Aralıklar döngü adımıdır: sıfır sonsuz döngü olur.
            Check(sc.CurbWidth > 0f && sc.CurbHeight > 0f && sc.VergeWidth > 0f && sc.PostSpacing > 0f &&
                  sc.PostHeight > 0f && sc.DashLength > 0f, label, "scenery values must be > 0");

            var c = d.Controls;
            Check(c.MaxSpeed > 0f && c.StopSpeed > 0f, label, "controls speeds must be > 0");
            Check(c.GasDeadZone >= 0f && c.GasDeadZone < 1f, label, "controls.gasDeadZone must be in [0, 1)");
            Check(InUnit(c.ThrottleLimit) && InUnit(c.BrakePedal) && InUnit(c.SoftBrakeLimit) && InUnit(c.HoldBrake),
                label, "controls pedal values must be in (0, 1]");
            Check(c.SpeedGain > 0f && c.SpeedIntegralGain >= 0f, label, "controls gains must be positive");
        }

        private static bool InUnit(float v) => v > 0f && v <= 1f;

        private static void Check(bool ok, string label, string message)
        {
            if (!ok) throw new DataException($"{label}: {message}.");
        }
    }
}
