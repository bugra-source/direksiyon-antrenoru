using Ehliyet.Core.Vehicles;
using NUnit.Framework;
using static Ehliyet.Core.Tests.TestVehicles;

namespace Ehliyet.Core.Tests.Vehicles
{
    public class EngineTests
    {
        private const float Dt = 0.005f;

        private static void Run(Engine e, float throttle, float load, float seconds)
        {
            int n = (int)(seconds / Dt);
            for (int i = 0; i < n; i++)
            {
                e.Integrate(throttle, load, Dt);
                e.CheckStall();
            }
        }

        private static Engine Started()
        {
            var e = new Engine(Engine());
            e.Start();
            return e;
        }

        [Test]
        public void Start_SetsIdleAndRunning()
        {
            var e = new Engine(Engine());
            Assert.That(e.Running, Is.False);
            Assert.That(e.Speed, Is.EqualTo(0f));
            e.Start();
            Assert.That(e.Running);
            Assert.That(e.Speed, Is.EqualTo(Rpm(800f)).Within(1e-4f));
        }

        [Test]
        public void NoLoad_SettlesNearIdle()
        {
            var e = Started();
            Run(e, 0f, 0f, 5f);
            Assert.That(e.Running);
            Assert.That(e.Speed, Is.EqualTo(Rpm(800f)).Within(Rpm(30f)));
        }

        [Test]
        public void Throttle_RaisesRpm_ReleaseReturnsToIdle()
        {
            var e = Started();
            Run(e, 0.3f, 0f, 2f);
            Assert.That(e.Speed, Is.GreaterThan(Rpm(2000f)));
            Run(e, 0f, 0f, 10f);
            Assert.That(e.Speed, Is.EqualTo(Rpm(800f)).Within(Rpm(30f)));
            Assert.That(e.Running);
        }

        [Test]
        public void FullThrottle_LimitedByRevLimiter()
        {
            var e = Started();
            var max = 0f;
            for (int i = 0; i < 2000; i++)
            {
                e.Integrate(1f, 0f, Dt);
                if (e.Speed > max) max = e.Speed;
            }
            Assert.That(max, Is.LessThan(Rpm(6000f) + Rpm(50f)));
            Assert.That(e.Speed, Is.GreaterThan(Rpm(5800f)));
        }

        [Test]
        public void NotRunning_NoCombustion_SpinsDownToZero()
        {
            var e = Started();
            e.Stop();
            Assert.That(e.CombustionTorque(1f), Is.EqualTo(0f));
            Assert.That(e.NetTorque(1f), Is.LessThan(0f));
            Run(e, 1f, 0f, 3f);
            Assert.That(e.Speed, Is.EqualTo(0f));
            Assert.That(e.NetTorque(1f), Is.EqualTo(0f), "durağan motorda sürtünme torku yok");
        }

        [Test]
        public void LoadAboveGovernor_Stalls()
        {
            var e = Started();
            var stalled = false;
            for (int i = 0; i < 400 && !stalled; i++)
            {
                e.Integrate(0f, 60f, Dt); // regülatör sınırı 40 Nm
                stalled = e.CheckStall();
            }
            Assert.That(stalled);
            Assert.That(e.Running, Is.False);
            Assert.That(e.Speed, Is.LessThan(Rpm(500f)));
        }

        [Test]
        public void ModerateLoad_GovernorHolds()
        {
            var e = Started();
            Run(e, 0f, 20f, 5f);
            Assert.That(e.Running);
            Assert.That(e.Speed, Is.GreaterThan(Rpm(650f)));
        }

        [Test]
        public void CheckStall_FiresOnlyOnce()
        {
            var e = Started();
            e.SetSpeed(Rpm(400f));
            Assert.That(e.CheckStall(), Is.True);
            Assert.That(e.CheckStall(), Is.False);
        }

        [Test]
        public void SetSpeed_NeverNegative()
        {
            var e = Started();
            e.SetSpeed(-5f);
            Assert.That(e.Speed, Is.EqualTo(0f));
        }

        [Test]
        public void TorqueCurve_InterpolatesAndClamps()
        {
            var curve = new[] { (100f, 10f), (200f, 30f), (300f, 20f) };
            Assert.That(TorqueCurve.Evaluate(curve, 50f), Is.EqualTo(10f));
            Assert.That(TorqueCurve.Evaluate(curve, 150f), Is.EqualTo(20f).Within(1e-5f));
            Assert.That(TorqueCurve.Evaluate(curve, 250f), Is.EqualTo(25f).Within(1e-5f));
            Assert.That(TorqueCurve.Evaluate(curve, 400f), Is.EqualTo(20f));
        }
    }
}
