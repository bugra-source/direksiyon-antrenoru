using Ehliyet.Core.Exam;
using Ehliyet.Core.Vehicles;
using NUnit.Framework;

namespace Ehliyet.Core.Tests.Exam
{
    public class ObservationLogTests
    {
        [Test]
        public void GlanceBeforeTheMark_DoesNotCount()
        {
            var log = new ObservationLog();
            log.RecordGlance(Glance.LeftMirror);
            var mark = log.Mark;

            Assert.That(log.GlancedSince(Glance.LeftMirror, mark), Is.False);
            Assert.That(log.GlancedSince(Glance.LeftMirror, 0), Is.True);
        }

        [Test]
        public void GlanceAfterTheMark_CountsEvenAtTheSameTime()
        {
            var log = new ObservationLog();
            var mark = log.Mark;

            log.RecordGlance(Glance.InteriorMirror);

            Assert.That(log.GlancedSince(Glance.InteriorMirror, mark), Is.True);
            Assert.That(log.GlancedSince(Glance.RightMirror, mark), Is.False);
        }

        [Test]
        public void Entries_KeepTheSimulationTime()
        {
            var log = new ObservationLog();
            log.Advance(1.5f);
            log.RecordGlance(Glance.LeftShoulder);
            log.Advance(0.5f);

            Assert.That(log.Entries[0].Time, Is.EqualTo(1.5f).Within(1e-5f));
            Assert.That(log.Time, Is.EqualTo(2f).Within(1e-5f));
        }

        [Test]
        public void Signal_RecordsOnlyChanges()
        {
            var log = new ObservationLog();

            log.RecordSignal(SignalSide.None);
            log.RecordSignal(SignalSide.Right);
            log.RecordSignal(SignalSide.Right);
            log.RecordSignal(SignalSide.None);

            Assert.That(log.Entries.Count, Is.EqualTo(2));
            Assert.That(log.Signal, Is.EqualTo(SignalSide.None));
        }

        [Test]
        public void Clear_ForgetsEverything()
        {
            var log = new ObservationLog();
            log.Advance(3f);
            log.RecordGlance(Glance.LeftMirror);
            log.RecordSignal(SignalSide.Left);

            log.Clear();

            Assert.That(log.Entries, Is.Empty);
            Assert.That(log.Time, Is.Zero);
            Assert.That(log.Signal, Is.EqualTo(SignalSide.None));
        }
    }
}
