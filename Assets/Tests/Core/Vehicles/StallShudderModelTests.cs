using System;
using Ehliyet.Core.Vehicles;
using NUnit.Framework;

namespace Ehliyet.Core.Tests.Vehicles
{
    public class StallShudderModelTests
    {
        private const float Dt = 0.02f;

        [Test]
        public void IsStill_UntilStarted_ThenShakes_AndDiesOut()
        {
            var model = new StallShudderModel(0.05f, 0.12f, 0.15f);
            model.Step(Dt);
            Assert.That(model.Offset, Is.EqualTo(0f));

            model.Start();
            float high = 0f, low = 0f;
            for (int i = 0; i < 15; i++)
            {
                model.Step(Dt);
                high = Math.Max(high, model.Offset);
                low = Math.Min(low, model.Offset);
            }
            Assert.That(high, Is.InRange(0.02f, 0.05f));
            Assert.That(low, Is.LessThan(-0.01f));

            for (int i = 0; i < 100; i++)
                model.Step(Dt);
            Assert.That(model.Offset, Is.EqualTo(0f));
        }
    }
}
