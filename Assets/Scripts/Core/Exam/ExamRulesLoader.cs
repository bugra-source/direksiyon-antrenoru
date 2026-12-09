using System.Collections.Generic;
using System.Linq;
using Ehliyet.Core.Data;
using Newtonsoft.Json.Linq;

namespace Ehliyet.Core.Exam
{
    public static class ExamRulesLoader
    {
        public static ExamRules Load(string json, string fileLabel = "rules")
        {
            var root = ParamReader.ParseRoot(json, fileLabel);
            var r = new ParamReader();
            const string path = "hillStart";
            var hill = r.Section(root, path);
            const string limitsPath = "limits";
            var limits = r.Section(root, limitsPath);
            const string parkPath = "parallelPark";
            var park = r.Section(root, parkPath);
            const string emergencyPath = "emergencyStop";
            var emergency = r.Section(root, emergencyPath);
            var errorParams = new List<SourcedParam>();
            var errors = ReadErrors(root, fileLabel, errorParams);

            var rules = new ExamRules
            {
                Id = r.ReadString(root, "id"),
                HillStart = new HillStartRules
                {
                    MinGrade = r.Read(hill, "minGrade", Dimension.Dimensionless, path),
                    WaitTime = r.Read(hill, "waitTime", Dimension.Time, path),
                    MaxRollback = r.Read(hill, "maxRollback", Dimension.Length, path),
                    HandbrakeForbidden = r.ReadBool(hill, "handbrakeForbidden", path),
                },
                ParallelPark = new ParallelParkRules
                {
                    MaxCurbDistance = r.Read(park, "maxCurbDistance", Dimension.Length, parkPath),
                    MaxMovesInside = (int)r.Read(park, "maxMovesInside", Dimension.Dimensionless, parkPath),
                    MaxEntryAttempts = (int)r.Read(park, "maxEntryAttempts", Dimension.Dimensionless, parkPath),
                    ContactForbidden = r.ReadBool(park, "contactForbidden", parkPath),
                    BumperOverCurbForbidden = r.ReadBool(park, "bumperOverCurbForbidden", parkPath),
                    ReverseEntryRequired = r.ReadBool(park, "reverseEntryRequired", parkPath),
                    MustBeFullyInside = r.ReadBool(park, "mustBeFullyInside", parkPath),
                },
                EmergencyStop = new EmergencyStopRules
                {
                    TriggerSpeed = r.Read(emergency, "triggerSpeed", Dimension.Speed, emergencyPath),
                    MaxStopDistance = r.Read(emergency, "maxStopDistance", Dimension.Length, emergencyPath),
                },
                Limits = new ExamLimits
                {
                    Red = (int)r.Read(limits, "red", Dimension.Dimensionless, limitsPath),
                    Yellow = (int)r.Read(limits, "yellow", Dimension.Dimensionless, limitsPath),
                    Blue = (int)r.Read(limits, "blue", Dimension.Dimensionless, limitsPath),
                },
                Errors = errors,
                Params = r.Params.Concat(errorParams).ToList(),
            };

            if (rules.Limits.Red < 1 || rules.Limits.Yellow < 1 || rules.Limits.Blue < 1)
                throw new DataException($"{fileLabel}: limits must be >= 1.");
            var p = rules.ParallelPark;
            if (p.MaxCurbDistance <= 0f || p.MaxMovesInside < 0 || p.MaxEntryAttempts < 1)
                throw new DataException($"{fileLabel}: parallelPark values are out of range.");

            var e = rules.EmergencyStop;
            if (e.TriggerSpeed <= 0f || e.MaxStopDistance <= 0f)
                throw new DataException($"{fileLabel}: emergencyStop values must be > 0.");

            var h = rules.HillStart;
            if (h.MinGrade <= 0f || h.WaitTime <= 0f || h.MaxRollback <= 0f)
                throw new DataException($"{fileLabel}: hillStart values must be > 0.");
            return rules;
        }

        // Hata kodu girdisi: { "code", "color", "textKey", "source", "status" }.
        private static List<ErrorDefinition> ReadErrors(JObject root, string label, List<SourcedParam> records)
        {
            if (!(root["errors"] is JArray array) || array.Count == 0)
                throw new DataException($"{label}: errors must be a non-empty array.");

            var reader = new ParamReader();
            var result = new List<ErrorDefinition>(array.Count);
            for (int i = 0; i < array.Count; i++)
            {
                var path = $"errors[{i}]";
                if (!(array[i] is JObject item))
                    throw new DataException($"{path}: expected object.");
                var code = reader.ReadString(item, "code", path);
                if (result.Exists(e => e.Code == code))
                    throw new DataException($"{path}: duplicate code '{code}'.");
                var source = reader.ReadString(item, "source", path);
                if (string.IsNullOrWhiteSpace(source))
                    throw new DataException($"{path}.source: missing.");
                if (!ParamStatusParser.TryParse(reader.ReadString(item, "status", path), out var status))
                    throw new DataException($"{path}.status: invalid.");

                result.Add(new ErrorDefinition
                {
                    Code = code,
                    Color = ParseColor(reader.ReadString(item, "color", path), path),
                    TextKey = reader.ReadString(item, "textKey", path),
                    Status = status,
                });
                records.Add(new SourcedParam(path + "." + code, "color", source, status));
            }
            return result;
        }

        private static ErrorColor ParseColor(string value, string path)
        {
            switch (value)
            {
                case "bilinmiyor": return ErrorColor.Unknown;
                case "mavi": return ErrorColor.Blue;
                case "sari": return ErrorColor.Yellow;
                case "kirmizi": return ErrorColor.Red;
                default: throw new DataException($"{path}.color: must be bilinmiyor | mavi | sari | kirmizi.");
            }
        }
    }
}
