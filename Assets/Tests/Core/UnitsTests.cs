using Ehliyet.Core.Common;
using NUnit.Framework;

namespace Ehliyet.Core.Tests
{
    public class UnitsTests
    {
        [Test]
        public void DegToRad_180_IsPi()
        {
            Assert.That(Units.DegToRad(180f), Is.EqualTo(Units.Pi).Within(1e-6f));
        }

        [Test]
        public void RadToDeg_RoundTrip()
        {
            Assert.That(Units.RadToDeg(Units.DegToRad(33f)), Is.EqualTo(33f).Within(1e-4f));
        }

        [Test]
        public void Rpm_60_IsOneRevolutionPerSecond()
        {
            Assert.That(Units.RpmToRadPerSec(60f), Is.EqualTo(2f * Units.Pi).Within(1e-5f));
            Assert.That(Units.RadPerSecToRpm(Units.RpmToRadPerSec(800f)), Is.EqualTo(800f).Within(1e-3f));
        }

        [Test]
        public void Kmh_36_Is10Mps()
        {
            Assert.That(Units.KmhToMps(36f), Is.EqualTo(10f).Within(1e-5f));
            Assert.That(Units.MpsToKmh(10f), Is.EqualTo(36f).Within(1e-4f));
        }

        [Test]
        public void MToCm_HalfMetre_Is50Cm()
        {
            Assert.That(Units.MToCm(0.5f), Is.EqualTo(50f).Within(1e-4f));
        }
    }
}
