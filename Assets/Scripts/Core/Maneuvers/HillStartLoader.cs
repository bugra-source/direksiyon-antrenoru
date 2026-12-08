using Ehliyet.Core.Data;

namespace Ehliyet.Core.Maneuvers
{
    public static class HillStartLoader
    {
        public static HillStartDefinition Load(string json, string fileLabel = "hill-start")
        {
            var root = ParamReader.ParseRoot(json, fileLabel);
            var r = new ParamReader();

            var road = r.Section(root, "road");
            var attempt = r.Section(root, "attempt");
            var controls = r.Section(root, "controls");

            var scheme = r.ReadString(controls, "scheme", "controls");
            Check(scheme == "hill", fileLabel, $"controls.scheme must be 'hill', not '{scheme}'");

            var checks = r.Section(root, "checks");
            var scenery = r.Section(root, "scenery");

            var def = new HillStartDefinition
            {
                Id = r.ReadString(root, "id"),
                NameKey = r.ReadString(root, "nameKey"),
                ControlScheme = ControlScheme.Hill,
                Grade = r.Read(road, "grade", Dimension.Dimensionless, "road"),
                LaneWidth = r.Read(road, "laneWidth", Dimension.Length, "road"),
                RoadLength = r.Read(road, "length", Dimension.Length, "road"),
                FinishDistance = r.Read(attempt, "finishDistance", Dimension.Length, "attempt"),
                EarlyStartDistance = r.Read(attempt, "earlyStartDistance", Dimension.Length, "attempt"),
                StationarySpeed = r.Read(attempt, "stationarySpeed", Dimension.Speed, "attempt"),
                PracticeWaitTime = r.Read(attempt, "practiceWaitTime", Dimension.Time, "attempt"),
                Controls = new HillControlsDefinition
                {
                    ClutchSlider = r.ReadArray(controls, "clutchSlider", Dimension.Dimensionless, "controls"),
                    ClutchPedal = r.ReadArray(controls, "clutchPedal", Dimension.Dimensionless, "controls"),
                    BiteZone = r.ReadArray(controls, "biteZone", Dimension.Dimensionless, "controls"),
                    HoldPoint = r.Read(controls, "holdPoint", Dimension.Dimensionless, "controls"),
                    EngagedClutch = r.Read(controls, "engagedClutch", Dimension.Dimensionless, "controls"),
                    BrakePedal = r.Read(controls, "brakePedal", Dimension.Dimensionless, "controls"),
                    GasDeadZone = r.Read(controls, "gasDeadZone", Dimension.Dimensionless, "controls"),
                    GasMinSpeed = r.Read(controls, "gasMinSpeed", Dimension.AngularSpeed, "controls"),
                    GasMaxSpeed = r.Read(controls, "gasMaxSpeed", Dimension.AngularSpeed, "controls"),
                    LaunchSpeed = r.Read(controls, "launchSpeed", Dimension.AngularSpeed, "controls"),
                    ThrottleGain = r.Read(controls, "throttleGain", Dimension.Dimensionless, "controls"),
                    ThrottleIntegralGain =
                        r.Read(controls, "throttleIntegralGain", Dimension.Dimensionless, "controls"),
                    ThrottleLimit = r.Read(controls, "throttleLimit", Dimension.Dimensionless, "controls"),
                    StarterTime = r.Read(controls, "starterTime", Dimension.Time, "controls"),
                },
                Checks = new HillStartChecks
                {
                    StartSignal = ObservationChecksReader.Signal(r, checks, "startSignal"),
                    StartMirrors = ObservationChecksReader.Mirrors(r, checks, "startMirrors"),
                    StartShoulder = ObservationChecksReader.Shoulder(r, checks, "startShoulder"),
                },
                Scenery = new HillSceneryDefinition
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

        private static void Validate(HillStartDefinition d, string label)
        {
            Check(d.Grade > 0f, label, "road.grade must be > 0");
            Check(d.LaneWidth > 0f && d.RoadLength > 0f, label, "road dimensions must be > 0");
            Check(d.FinishDistance > 0f && d.EarlyStartDistance > 0f && d.StationarySpeed > 0f, label,
                "attempt values must be > 0");
            Check(d.PracticeWaitTime > 0f, label, "attempt.practiceWaitTime must be > 0");
            var s = d.Scenery;
            // Aralıklar döngü adımıdır: sıfır sonsuz döngü olur.
            Check(s.CurbWidth > 0f && s.CurbHeight > 0f && s.VergeWidth > 0f && s.PostSpacing > 0f &&
                  s.PostHeight > 0f && s.DashLength > 0f, label, "scenery values must be > 0");

            var c = d.Controls;
            var n = c.ClutchSlider.Length;
            Check(n >= 2 && c.ClutchPedal.Length == n, label,
                "controls.clutchSlider and clutchPedal must have the same length (>= 2)");
            Check(c.ClutchSlider[0] == 0f && c.ClutchSlider[n - 1] == 1f && Increasing(c.ClutchSlider), label,
                "controls.clutchSlider must increase from 0 to 1");
            Check(InUnit(c.ClutchPedal) && c.BrakePedal > 0f && c.BrakePedal <= 1f, label,
                "pedal values must be in [0, 1]");
            Check(c.BiteZone.Length == 2 && InUnit(c.BiteZone) && Increasing(c.BiteZone), label,
                "controls.biteZone must be 2 increasing values in [0, 1]");
            Check(c.HoldPoint > c.BiteZone[0] && c.HoldPoint < c.BiteZone[1], label,
                "controls.holdPoint must lie inside biteZone");
            Check(c.EngagedClutch > 0f && c.EngagedClutch < 1f, label, "controls.engagedClutch out of range");
            Check(c.GasDeadZone >= 0f && c.GasDeadZone < 1f && c.GasMinSpeed > 0f &&
                  c.GasMaxSpeed > c.GasMinSpeed && c.LaunchSpeed >= c.GasMinSpeed &&
                  c.LaunchSpeed <= c.GasMaxSpeed, label, "gas values are out of range");
            Check(c.ThrottleGain > 0f && c.ThrottleIntegralGain >= 0f && c.ThrottleLimit > 0f &&
                  c.ThrottleLimit <= 1f, label, "throttle controller values are out of range");
            Check(c.StarterTime >= 0f, label, "starterTime must be >= 0");
        }

        private static bool Increasing(float[] values)
        {
            for (int i = 1; i < values.Length; i++)
                if (values[i] <= values[i - 1])
                    return false;
            return true;
        }

        private static bool InUnit(float[] values)
        {
            foreach (var v in values)
                if (v < 0f || v > 1f)
                    return false;
            return true;
        }

        private static void Check(bool ok, string label, string message)
        {
            if (!ok) throw new DataException($"{label}: {message}.");
        }
    }
}
