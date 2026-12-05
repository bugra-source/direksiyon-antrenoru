using System.IO;
using Ehliyet.Core.Data;
using Ehliyet.Core.Exam;
using NUnit.Framework;

namespace Ehliyet.Core.Tests.Exam
{
    public class ErrorLedgerTests
    {
        private static string Json() => File.ReadAllText("Assets/Data/Countries/TR/rules.json");

        /// <summary>Test için bir koda renk ve durum verir; gerçek veride renkler bilinmiyor.</summary>
        private static ExamRules WithColor(string code, string color, string status = "dogrulandi")
        {
            var json = Json();
            var start = json.IndexOf("\"code\": \"" + code + "\"", System.StringComparison.Ordinal);
            var end = json.IndexOf('}', start);
            var entry = json.Substring(start, end - start);
            var changed = entry.Replace("\"bilinmiyor\"", "\"" + color + "\"")
                .Replace("\"status\": \"dogrulanamadi\"", "\"status\": \"" + status + "\"");
            return ExamRulesLoader.Load(json.Replace(entry, changed));
        }

        [Test]
        public void Limits_ComeFromData_AndAreVerified()
        {
            var rules = ExamRulesLoader.Load(Json());

            Assert.That(rules.Limits.Red, Is.EqualTo(1));
            Assert.That(rules.Limits.Yellow, Is.EqualTo(2));
            Assert.That(rules.Limits.Blue, Is.EqualTo(5));
            foreach (var p in rules.Params)
                if (p.Path.StartsWith("limits."))
                    Assert.That(p.Status, Is.EqualTo(ParamStatus.Dogrulandi));
        }

        [Test]
        public void UnverifiedCodes_AreCoachWarnings_AndNeverEndTheExam()
        {
            var ledger = new ErrorLedger(ExamRulesLoader.Load(Json()));
            for (int i = 0; i < 10; i++)
                ledger.Record("park.contact_curb");

            Assert.That(ledger.CoachWarnings, Is.EqualTo(10));
            Assert.That(ledger.Red + ledger.Yellow + ledger.Blue, Is.EqualTo(0));
            Assert.That(ledger.IsExamOver, Is.False);
        }

        [Test]
        public void TheSameYellowTwice_EndsTheExam()
        {
            var ledger = new ErrorLedger(WithColor("hill.stalled", "sari"));

            ledger.Record("hill.stalled");
            Assert.That(ledger.Yellow, Is.EqualTo(1));
            Assert.That(ledger.IsExamOver, Is.False);

            ledger.Record("hill.stalled");
            Assert.That(ledger.IsExamOver, Is.True);
        }

        [Test]
        public void OneRed_Ends_AndFiveBlue_Ends()
        {
            var red = new ErrorLedger(WithColor("hill.rollback", "kirmizi"));
            red.Record("hill.rollback");
            Assert.That(red.IsExamOver, Is.True);

            var blue = new ErrorLedger(WithColor("hill.rollback", "mavi"));
            for (int i = 0; i < 4; i++)
                blue.Record("hill.rollback");
            Assert.That(blue.IsExamOver, Is.False);
            blue.Record("hill.rollback");
            Assert.That(blue.IsExamOver, Is.True);
        }

        [Test]
        public void AColorWithUnverifiedStatus_IsStillOnlyACoachWarning()
        {
            var ledger = new ErrorLedger(WithColor("hill.rollback", "kirmizi", "dogrulanamadi"));
            ledger.Record("hill.rollback");

            Assert.That(ledger.Red, Is.EqualTo(0));
            Assert.That(ledger.CoachWarnings, Is.EqualTo(1));
        }

        [Test]
        public void Reset_Clears_AndUnknownCodeThrows()
        {
            var ledger = new ErrorLedger(ExamRulesLoader.Load(Json()));
            ledger.Record("hill.stalled");
            ledger.Reset();

            Assert.That(ledger.Entries, Is.Empty);
            Assert.That(ledger.CoachWarnings, Is.EqualTo(0));
            Assert.Throws<DataException>(() => ledger.Record("yok"));
        }
    }
}
