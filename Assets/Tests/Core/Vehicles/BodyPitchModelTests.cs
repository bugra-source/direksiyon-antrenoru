using System;
using Ehliyet.Core.Vehicles;
using NUnit.Framework;

namespace Ehliyet.Core.Tests.Vehicles
{
    public class BodyPitchModelTests
    {
        private const float Dt = 0.02f;
        private const float Gain = 0.02f;
        private const float Max = 0.1f;

        private static BodyPitchModel Model() => new BodyPitchModel(Gain, 2f, 0.25f, Max);

        private static float Run(BodyPitchModel model, float seconds, float acceleration)
        {
            var peak = 0f;
            var steps = (int)Math.Round(seconds / Dt);
            for (int i = 0; i < steps; i++)
            {
                model.Step(Dt, acceleration);
                if (Math.Abs(model.Pitch) > Math.Abs(peak)) peak = model.Pitch;
            }
            return peak;
        }

        [Test]
        public void ConstantAcceleration_SettlesAtGainTimesAcceleration()
        {
            var model = Model();
            Run(model, 5f, 2f);

            Assert.That(model.Pitch, Is.EqualTo(Gain * 2f).Within(1e-3f));
        }

        [Test]
        public void SuddenAcceleration_Overshoots_ThenDiesOut()
        {
            var model = Model();
            var peak = Run(model, 1f, 3f);
            Assert.That(peak, Is.GreaterThan(Gain * 3f * 1.2f));

            Run(model, 5f, 0f);
            Assert.That(model.Pitch, Is.EqualTo(0f).Within(1e-3f));
        }

        [Test]
        public void Pitch_NeverExceedsTheLimit_AndResetClears()
        {
            var model = Model();
            var peak = Run(model, 1f, -50f);
            Assert.That(peak, Is.EqualTo(-Max).Within(1e-4f));

            model.Reset();
            Assert.That(model.Pitch, Is.EqualTo(0f));
        }
    }
}
