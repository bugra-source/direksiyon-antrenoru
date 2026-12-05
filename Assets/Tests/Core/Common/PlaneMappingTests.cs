using Ehliyet.Core.Common;
using NUnit.Framework;

namespace Ehliyet.Core.Tests.Common
{
    public class PlaneMappingTests
    {
        [TestCase(0f, 90f)]     // Core +x → Unity +x (yaw 90)
        [TestCase(90f, 0f)]     // Core +y → Unity +z (yaw 0)
        [TestCase(-90f, 180f)]  // Core -y → Unity -z
        [TestCase(180f, -90f)]
        public void HeadingToYaw(float headingDeg, float yawDeg)
        {
            Assert.That(PlaneMapping.HeadingToYawDegrees(Units.DegToRad(headingDeg)), Is.EqualTo(yawDeg).Within(1e-3f));
        }
    }
}
