using System.Collections.Generic;
using Ehliyet.Core.Exam;
using Ehliyet.Core.Maneuvers;
using Ehliyet.Core.Vehicles;
using NUnit.Framework;

namespace Ehliyet.Core.Tests.Maneuvers
{
    public class ObservationCheckTests
    {
        private static readonly ObservationRequirement All = new ObservationRequirement
        {
            Signal = SignalSide.Left,
            SignalCode = "s",
            Mirrors = new[] { Glance.LeftMirror, Glance.InteriorMirror },
            MirrorsCode = "m",
            Shoulder = Glance.LeftShoulder,
            ShoulderCode = "o",
        };

        private static List<string> Missing(ObservationRequirement requirement, ObservationLog log, int mark = 0)
        {
            var missing = new List<string>();
            ObservationCheck.Missing(requirement, log, mark, missing);
            return missing;
        }

        [Test]
        public void NothingDone_ReportsSignalMirrorsAndShoulder()
        {
            Assert.That(Missing(All, new ObservationLog()), Is.EqualTo(new[] { "s", "m", "o" }));
        }

        [Test]
        public void EverythingDone_ReportsNothing()
        {
            var log = new ObservationLog();
            log.RecordSignal(SignalSide.Left);
            log.RecordGlance(Glance.InteriorMirror);
            log.RecordGlance(Glance.LeftShoulder);
            log.RecordGlance(Glance.LeftMirror);

            Assert.That(Missing(All, log), Is.Empty);
        }

        [Test]
        public void BothMirrorsMissing_ReportsOneCode()
        {
            var log = new ObservationLog();
            log.RecordSignal(SignalSide.Left);
            log.RecordGlance(Glance.LeftShoulder);

            Assert.That(Missing(All, log), Is.EqualTo(new[] { "m" }));
        }

        [Test]
        public void SignalSwitchedOffAgain_CountsAsMissing()
        {
            var log = new ObservationLog();
            log.RecordSignal(SignalSide.Left);
            log.RecordSignal(SignalSide.None);

            Assert.That(Missing(All, log), Does.Contain("s"));
        }

        [Test]
        public void SignalOnlyRequirement_IgnoresGlances()
        {
            var requirement = new ObservationRequirement { Signal = SignalSide.Right, SignalCode = "s" };
            var log = new ObservationLog();
            log.RecordSignal(SignalSide.Right);

            Assert.That(Missing(requirement, log), Is.Empty);
        }
    }
}
