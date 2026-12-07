using Ehliyet.Core.Vehicles;
using Ehliyet.Core.Exam;
using System.Collections.Generic;
using Ehliyet.Core.Assist;
using Ehliyet.Core.Data;
using Newtonsoft.Json.Linq;

namespace Ehliyet.Core.Maneuvers
{
    public static class ParallelParkLoader
    {
        public static ParallelParkDefinition Load(string json, string fileLabel = "parallel-park")
        {
            var root = ParamReader.ParseRoot(json, fileLabel);
            var r = new ParamReader();

            var bay = r.Section(root, "bay");
            var cone = r.Section(root, "cone");
            var curb = r.Section(root, "curb");
            var road = r.Section(root, "road");
            var start = r.Section(root, "start");
            var scoring = r.Section(root, "scoring");

            var controls = r.Section(root, "controls");
            var scheme = ReadScheme(r.ReadString(controls, "scheme", "controls"), fileLabel);

            var def = new ParallelParkDefinition
            {
                ControlScheme = scheme,
                CreepAssist = scheme == ControlScheme.Creep
                    ? CreepAssistLoader.Read(r, controls, fileLabel)
                    : null,
                Id = r.ReadString(root, "id"),
                NameKey = r.ReadString(root, "nameKey"),
                BayLengthFactor = r.Read(bay, "lengthFactor", Dimension.Dimensionless, "bay"),
                BayExtraWidth = r.Read(bay, "extraWidth", Dimension.Length, "bay"),
                ConeRadius = r.Read(cone, "baseRadius", Dimension.Length, "cone"),
                ConeHeight = r.Read(cone, "height", Dimension.Length, "cone"),
                CurbWidth = r.Read(curb, "width", Dimension.Length, "curb"),
                CurbHeight = r.Read(curb, "height", Dimension.Length, "curb"),
                CurbLength = r.Read(curb, "length", Dimension.Length, "curb"),
                LaneWidth = r.Read(road, "laneWidth", Dimension.Length, "road"),
                StartRearBumperAhead = r.Read(start, "rearBumperAhead", Dimension.Length, "start"),
                StartLateralGap = r.Read(start, "lateralGap", Dimension.Length, "start"),
                ConeAnchors = ReadAnchors(root, fileLabel),
                MinMoveDistance = r.Read(scoring, "minMoveDistance", Dimension.Length, "scoring"),
                StationarySpeed = r.Read(scoring, "stationarySpeed", Dimension.Speed, "scoring"),
                Checks = ReadChecks(r, r.Section(root, "checks")),
                ExitClearance = r.Read(r.Section(root, "exit"), "clearance", Dimension.Length, "exit"),
                ExitForwardDistance = r.Read(r.Section(root, "exit"), "forwardDistance", Dimension.Length, "exit"),
                Params = r.Params,
            };

            Validate(def, fileLabel);
            return def;
        }

        private static readonly string[] Sides = { "left", "right" };
        private static readonly string[] MirrorNames = { "left", "interior", "right" };

        private static ParkChecks ReadChecks(ParamReader r, JObject s)
        {
            const string p = "checks";
            var mirrors = r.ReadChoiceList(s, "exitMirrors", MirrorNames, p);
            var glances = new Glance[mirrors.Length];
            for (var i = 0; i < mirrors.Length; i++)
                glances[i] = mirrors[i] == "left" ? Glance.LeftMirror
                    : mirrors[i] == "right" ? Glance.RightMirror : Glance.InteriorMirror;
            return new ParkChecks
            {
                ApproachSignal = Side(r.ReadChoice(s, "approachSignal", Sides, p)),
                ExitSignal = Side(r.ReadChoice(s, "exitSignal", Sides, p)),
                ExitMirrors = glances,
                ExitShoulder = r.ReadChoice(s, "exitShoulder", Sides, p) == "left"
                    ? Glance.LeftShoulder : Glance.RightShoulder,
            };
        }

        private static SignalSide Side(string name) => name == "left" ? SignalSide.Left : SignalSide.Right;

        private static ControlScheme ReadScheme(string value, string label)
        {
            switch (value)
            {
                case "pedals": return ControlScheme.Pedals;
                case "creep": return ControlScheme.Creep;
                default: throw new DataException($"{label}: unknown control scheme '{value}'.");
            }
        }

        private static IReadOnlyList<BayCorner> ReadAnchors(JObject root, string label)
        {
            if (!(root["coneAnchors"] is JArray arr) || arr.Count == 0)
                throw new DataException($"{label}: coneAnchors must be a non-empty array.");
            var result = new List<BayCorner>(arr.Count);
            foreach (var token in arr)
            {
                BayCorner corner;
                switch (token.Type == JTokenType.String ? (string)token : null)
                {
                    case "rearCurb": corner = BayCorner.RearCurb; break;
                    case "rearRoad": corner = BayCorner.RearRoad; break;
                    case "frontRoad": corner = BayCorner.FrontRoad; break;
                    case "frontCurb": corner = BayCorner.FrontCurb; break;
                    default: throw new DataException($"{label}: unknown cone anchor '{token}'.");
                }
                if (result.Contains(corner))
                    throw new DataException($"{label}: duplicate cone anchor '{token}'.");
                result.Add(corner);
            }
            return result;
        }

        private static void Validate(ParallelParkDefinition d, string label)
        {
            Check(d.BayLengthFactor > 1f, label, "bay.lengthFactor must be > 1");
            Check(d.BayExtraWidth > 0f, label, "bay.extraWidth must be > 0");
            Check(d.ConeRadius > 0f && d.ConeHeight > 0f, label, "cone dimensions must be > 0");
            Check(d.CurbWidth > 0f && d.CurbHeight > 0f && d.CurbLength > 0f, label, "curb dimensions must be > 0");
            Check(d.LaneWidth > 0f, label, "road.laneWidth must be > 0");
            Check(d.MinMoveDistance > 0f && d.StationarySpeed > 0f, label, "scoring values must be > 0");
            Check(d.ExitClearance >= 0f && d.ExitForwardDistance > 0f, label,
                "exit.clearance must be >= 0 and exit.forwardDistance > 0");
            Check(d.StartRearBumperAhead >= 0f && d.StartLateralGap >= 0f, label, "start offsets must be >= 0");
        }

        private static void Check(bool ok, string label, string message)
        {
            if (!ok) throw new DataException($"{label}: {message}.");
        }
    }
}
