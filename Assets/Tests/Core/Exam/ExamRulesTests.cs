using System.IO;
using System.Linq;
using Ehliyet.Core.Data;
using Ehliyet.Core.Exam;
using Ehliyet.Core.Maneuvers;
using NUnit.Framework;

namespace Ehliyet.Core.Tests.Exam
{
    public class ExamRulesTests
    {
        private static string Json() => File.ReadAllText("Assets/Data/Countries/TR/rules.json");

        [Test]
        public void HillRules_AreReadInSi()
        {
            var hill = ExamRulesLoader.Load(Json()).HillStart;

            Assert.That(hill.MinGrade, Is.EqualTo(0.07f).Within(1e-5f));
            Assert.That(hill.WaitTime, Is.EqualTo(30f));
            Assert.That(hill.MaxRollback, Is.EqualTo(0.5f).Within(1e-5f));
            Assert.That(hill.HandbrakeForbidden, Is.True);
        }

        // Güncel Ek-4'te yalnız geri kaydırma görülüyor; eğim, süre ve el freni eski metinden.
        [Test]
        public void EveryRule_HasSource_AndOnlyRollbackIsInTheCurrentForm()
        {
            var rules = ExamRulesLoader.Load(Json());

            var hill = rules.Params.Where(p => p.Path.StartsWith("hillStart.")).ToList();
            Assert.That(hill.Count, Is.EqualTo(4));
            foreach (var p in hill)
                Assert.That(p.Status, Is.EqualTo(p.Path == "hillStart.maxRollback"
                    ? ParamStatus.Dogrulandi
                    : ParamStatus.EskiMetin), p.Path);
            Assert.That(rules.Params.All(p => p.Source.Length > 0), Is.True);
        }

        [Test]
        public void NonBooleanFlag_IsRejected()
        {
            var json = Json().Replace("\"value\": true", "\"value\": 1");

            Assert.Throws<DataException>(() => ExamRulesLoader.Load(json));
        }

        [Test]
        public void HillScene_IsAtLeastAsSteepAsTheRule()
        {
            var rules = ExamRulesLoader.Load(Json());
            var scene = HillStartLoader.Load(TestData.ReadManeuverJson("hill-start"));

            Assert.That(scene.Grade, Is.GreaterThanOrEqualTo(rules.HillStart.MinGrade - 1e-5f));
            Assert.That(scene.ControlScheme, Is.EqualTo(ControlScheme.Hill));
        }

        [Test]
        public void HillScene_RejectsMismatchedArrays()
        {
            var json = TestData.ReadManeuverJson("hill-start")
                .Replace("[1.00, 0.70, 0.56, 0.45, 0.00]", "[1.00, 0.00]");

            Assert.Throws<DataException>(() => HillStartLoader.Load(json));
        }
    }
}
