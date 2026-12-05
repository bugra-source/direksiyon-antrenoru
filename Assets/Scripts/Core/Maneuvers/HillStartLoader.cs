using Ehliyet.Core.Data;

namespace Ehliyet.Core.Maneuvers
{
    public static class HillStartLoader
    {
        private const int ZoneBoundaryCount = 4;

        public static HillStartDefinition Load(string json, string fileLabel = "hill-start")
        {
            var root = ParamReader.ParseRoot(json, fileLabel);
            var r = new ParamReader();

            var road = r.Section(root, "road");
            var attempt = r.Section(root, "attempt");
            var controls = r.Section(root, "controls");

            var scheme = r.ReadString(controls, "scheme", "controls");
            Check(scheme == "hill", fileLabel, $"controls.scheme must be 'hill', not '{scheme}'");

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
                Controls = new HillControlsDefinition
                {
                    Slider = r.ReadArray(controls, "slider", Dimension.Dimensionless, "controls"),
                    Brake = r.ReadArray(controls, "brake", Dimension.Dimensionless, "controls"),
                    Clutch = r.ReadArray(controls, "clutch", Dimension.Dimensionless, "controls"),
                    EngineSpeed = r.ReadArray(controls, "engineSpeed", Dimension.AngularSpeed, "controls"),
                    ThrottleGain = r.Read(controls, "throttleGain", Dimension.Dimensionless, "controls"),
                    ThrottleIntegralGain =
                        r.Read(controls, "throttleIntegralGain", Dimension.Dimensionless, "controls"),
                    ThrottleLimit = r.Read(controls, "throttleLimit", Dimension.Dimensionless, "controls"),
                    Zones = r.ReadArray(controls, "zones", Dimension.Dimensionless, "controls"),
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

            var c = d.Controls;
            var n = c.Slider.Length;
            Check(n >= 2 && c.Brake.Length == n && c.Clutch.Length == n && c.EngineSpeed.Length == n, label,
                "controls arrays must have the same length (>= 2)");
            Check(c.Slider[0] == 0f && c.Slider[n - 1] == 1f && Increasing(c.Slider), label,
                "controls.slider must increase from 0 to 1");
            Check(InUnit(c.Brake) && InUnit(c.Clutch), label, "pedal values must be in [0, 1]");
            Check(c.ThrottleGain > 0f && c.ThrottleIntegralGain >= 0f && c.ThrottleLimit > 0f &&
                  c.ThrottleLimit <= 1f, label, "throttle controller values are out of range");
            Check(c.Zones.Length == ZoneBoundaryCount && InUnit(c.Zones) && Increasing(c.Zones), label,
                "controls.zones must be 4 increasing values in [0, 1]");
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
