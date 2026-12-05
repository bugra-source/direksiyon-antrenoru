using Ehliyet.Core.Data;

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
                Params = r.Params,
            };

            var h = rules.HillStart;
            if (h.MinGrade <= 0f || h.WaitTime <= 0f || h.MaxRollback <= 0f)
                throw new DataException($"{fileLabel}: hillStart values must be > 0.");
            return rules;
        }
    }
}
