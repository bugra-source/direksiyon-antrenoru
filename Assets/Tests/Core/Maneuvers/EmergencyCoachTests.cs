using Ehliyet.Core.Maneuvers;
using NUnit.Framework;

namespace Ehliyet.Core.Tests.Maneuvers
{
    public class EmergencyCoachTests
    {
        private const float Trigger = 8.33f;

        [Test]
        public void Approach_AsksForSpeed_ThenToHoldIt()
        {
            Assert.That(EmergencyCoach.Hint(EmergencyPhase.Approach, 3f, Trigger, false), Is.EqualTo(EmergencyHint.Accelerate));
            Assert.That(EmergencyCoach.Hint(EmergencyPhase.Approach, Trigger, Trigger, false), Is.EqualTo(EmergencyHint.HoldSpeed));
        }

        [Test]
        public void Signal_AsksForTheBrake_UntilItIsPressed()
        {
            Assert.That(EmergencyCoach.Hint(EmergencyPhase.Signaled, 9f, Trigger, false), Is.EqualTo(EmergencyHint.BrakeNow));
            Assert.That(EmergencyCoach.Hint(EmergencyPhase.Signaled, 5f, Trigger, true), Is.EqualTo(EmergencyHint.None));
        }

        [Test]
        public void Stopped_AsksForMissingChecksInOrder_ThenGo()
        {
            var all = new[] { EmergencyCodes.StartSignal, EmergencyCodes.StartMirrors, EmergencyCodes.Shoulder };
            Assert.That(EmergencyCoach.Hint(EmergencyPhase.Stopped, 0f, Trigger, true, all), Is.EqualTo(EmergencyHint.Signal));
            Assert.That(EmergencyCoach.Hint(EmergencyPhase.Stopped, 0f, Trigger, true, new[] { EmergencyCodes.StartMirrors, EmergencyCodes.Shoulder }),
                Is.EqualTo(EmergencyHint.Mirrors));
            Assert.That(EmergencyCoach.Hint(EmergencyPhase.Stopped, 0f, Trigger, true, new[] { EmergencyCodes.Shoulder }),
                Is.EqualTo(EmergencyHint.Shoulder));
            Assert.That(EmergencyCoach.Hint(EmergencyPhase.Stopped, 0f, Trigger, true, new string[0]), Is.EqualTo(EmergencyHint.Go));
        }

        [Test]
        public void EndedAttempt_HasNoHint()
        {
            Assert.That(EmergencyCoach.Hint(EmergencyPhase.Passed, 0f, Trigger, true), Is.EqualTo(EmergencyHint.None));
            Assert.That(EmergencyCoach.Hint(EmergencyPhase.Failed, 0f, Trigger, true), Is.EqualTo(EmergencyHint.None));
        }
    }
}
