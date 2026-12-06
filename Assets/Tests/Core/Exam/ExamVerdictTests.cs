using System.IO;
using Ehliyet.Core.Exam;
using NUnit.Framework;

namespace Ehliyet.Core.Tests.Exam
{
    public class ExamVerdictTests
    {
        private static ErrorLedger Ledger(params string[] codes)
        {
            var ledger = new ErrorLedger(ExamRulesLoader.Load(File.ReadAllText("Assets/Data/Countries/TR/rules.json")));
            foreach (var code in codes) ledger.Record(code);
            return ledger;
        }

        [Test]
        public void CompletedWithoutErrors_Passes()
        {
            var verdict = ExamVerdict.Evaluate(true, Ledger());

            Assert.That(verdict.Passed, Is.True);
            Assert.That(verdict.Reason, Is.EqualTo(VerdictReason.None));
        }

        [Test]
        public void CompletedButRedError_Fails_WithLimitExceeded()
        {
            var verdict = ExamVerdict.Evaluate(true, Ledger("park.contact_cone"));

            Assert.That(verdict.Passed, Is.False);
            Assert.That(verdict.Reason, Is.EqualTo(VerdictReason.LimitExceeded));
        }

        [Test]
        public void NotCompleted_WithoutErrors_Fails_WithNotCompleted()
        {
            var verdict = ExamVerdict.Evaluate(false, Ledger());

            Assert.That(verdict.Passed, Is.False);
            Assert.That(verdict.Reason, Is.EqualTo(VerdictReason.NotCompleted));
        }

        [Test]
        public void OneYellow_BelowLimit_StillPasses_WhenCompleted()
        {
            var verdict = ExamVerdict.Evaluate(true, Ledger("hill.rollback"));

            Assert.That(verdict.Passed, Is.True);
        }

        [Test]
        public void OneYellow_NotCompleted_ReportsNotCompleted_NotLimit()
        {
            var verdict = ExamVerdict.Evaluate(false, Ledger("hill.stalled"));

            Assert.That(verdict.Passed, Is.False);
            Assert.That(verdict.Reason, Is.EqualTo(VerdictReason.NotCompleted));
        }

        [Test]
        public void TwoYellows_ExceedLimit_EvenWhenNotCompleted()
        {
            var verdict = ExamVerdict.Evaluate(false, Ledger("hill.rollback", "hill.rollback"));

            Assert.That(verdict.Reason, Is.EqualTo(VerdictReason.LimitExceeded));
        }

        [Test]
        public void CoachWarnings_DoNotAffectTheVerdict()
        {
            var codes = new string[10];
            for (var i = 0; i < codes.Length; i++) codes[i] = "park.outside_bay";

            var verdict = ExamVerdict.Evaluate(true, Ledger(codes));

            Assert.That(verdict.Passed, Is.True);
        }
    }
}
