using System.Linq;
using System.Numerics;
using Ehliyet.Core.Common;
using Ehliyet.Core.Maneuvers;
using Ehliyet.Core.Vehicles;
using Ehliyet.Core.World;
using NUnit.Framework;

namespace Ehliyet.Core.Tests.World
{
    /// <summary>Gerçek veriyle (otomatik araç + paralel park yerleşimi) temas senaryoları.</summary>
    public class DrivingWorldTests
    {
        private const float Frame = 1f / 50f;

        private ParallelParkLayout _layout;
        private Car _car;
        private DrivingWorld _world;

        [SetUp]
        public void SetUp()
        {
            var def = TestData.LoadVehicle("b-automatic");
            _layout = ParallelParkLayout.Build(
                ParallelParkLoader.Load(TestData.ReadManeuverJson("parallel-park")), def.Body);
            _car = new Car(def);
            _world = new DrivingWorld(_car, _layout.CreateObstacles());
            _world.Teleport(_layout.StartPose);
        }

        private void StartInGear(GearPosition gear)
        {
            _world.Step(Frame, new DriverInputs { StartEngine = true, Brake = 1f });
            _world.Step(Frame, new DriverInputs { RequestedGear = gear, Brake = 1f });
            Assert.That(_car.State.Gear, Is.EqualTo(gear));
        }

        /// <summary>Koşul sağlanana kadar adım atar; başlayan/biten temasları sayar.</summary>
        private bool Drive(float seconds, DriverInputs inputs, System.Func<bool> until, out int began, out int ended)
        {
            began = 0;
            ended = 0;
            for (int i = 0; i < seconds / Frame; i++)
            {
                _world.Step(Frame, inputs);
                began += _world.ContactsBegan.Count;
                ended += _world.ContactsEnded.Count;
                if (until != null && until()) return true;
            }
            return false;
        }

        [Test]
        public void Obstacles_FourConesAndCurb()
        {
            Assert.That(_world.Obstacles.Count(o => o.Kind == ObstacleKind.Cone), Is.EqualTo(4));
            Assert.That(_world.Obstacles.Count(o => o.Kind == ObstacleKind.Curb), Is.EqualTo(1));
            Assert.That(_world.Obstacles.Select(o => o.Id).Distinct().Count(), Is.EqualTo(5));
            Assert.That(_world.CurrentContacts, Is.Empty);
        }

        [Test]
        public void DriveStraightFromStart_NoContact()
        {
            StartInGear(GearPosition.Drive);
            Drive(10f, new DriverInputs(), null, out var began, out _);
            Assert.That(_car.State.Speed, Is.GreaterThan(0.5f));
            Assert.That(began, Is.EqualTo(0));
        }

        [Test]
        public void ReverseIntoCone_BeginsOnce_ThenEndsAfterPassing()
        {
            // Aracın ekseni alan çizgisinde (y=0): geri giderken ön yol dubasına çarpar.
            _world.Teleport(new VehiclePose(new Vector2(_layout.BayLength / 2f + 3f, 0f), 0f));
            Assert.That(_world.CurrentContacts, Is.Empty);
            StartInGear(GearPosition.Reverse);

            Assert.That(Drive(10f, new DriverInputs(), () => _world.ContactsBegan.Count > 0, out var began, out _));
            Assert.That(began, Is.EqualTo(1));
            Assert.That(_world.ContactsBegan[0].Id, Is.EqualTo(ParallelParkLayout.ConeId(BayCorner.FrontRoad)));
            Assert.That(_world.ContactsBegan[0].Kind, Is.EqualTo(ObstacleKind.Cone));

            Drive(1f, new DriverInputs(), null, out var beganAgain, out var ended);
            Assert.That(beganAgain, Is.EqualTo(0), "temas sürerken yeniden 'başladı' denmez");
            Assert.That(ended, Is.EqualTo(0));

            var passed = Drive(20f, new DriverInputs(),
                () => _world.ContactsEnded.Any(o => o.Id == ParallelParkLayout.ConeId(BayCorner.FrontRoad)),
                out _, out _);
            Assert.That(passed, "dubanın üstünden geçince temas biter");
        }

        [Test]
        public void ReverseIntoCurb_ThenDriveAway()
        {
            // +y'ye bakan araç alanın ortasında geri gelir: arka tekerler kaldırıma değer (dubalar yanlarda kalır).
            _world.Teleport(new VehiclePose(new Vector2(0f, 1.5f), Units.DegToRad(90f)));
            Assert.That(_world.CurrentContacts, Is.Empty);
            StartInGear(GearPosition.Reverse);

            Assert.That(Drive(10f, new DriverInputs(), () => _world.ContactsBegan.Count > 0, out var began, out _));
            Assert.That(began, Is.EqualTo(1));
            Assert.That(_world.ContactsBegan[0].Kind, Is.EqualTo(ObstacleKind.Curb));

            // Dur, D'ye al, uzaklaş
            Drive(3f, new DriverInputs { Brake = 1f }, null, out _, out _);
            _world.Step(Frame, new DriverInputs { Brake = 1f, RequestedGear = GearPosition.Drive });
            Assert.That(_car.State.Gear, Is.EqualTo(GearPosition.Drive));
            var left = Drive(10f, new DriverInputs(), () => _world.ContactsEnded.Count > 0, out _, out var ended);
            Assert.That(left);
            Assert.That(ended, Is.EqualTo(1));
            Assert.That(_world.CurrentContacts, Is.Empty);
        }

        [Test]
        public void Teleport_RecomputesContacts_WithoutBeganEvents()
        {
            _world.Teleport(new VehiclePose(new Vector2(0f, -1.5f), 0f)); // sağ tekerler kaldırımda
            Assert.That(_world.CurrentContacts.Any(o => o.Kind == ObstacleKind.Curb));
            Assert.That(_world.ContactsBegan, Is.Empty);
            _world.Teleport(_layout.StartPose);
            Assert.That(_world.CurrentContacts, Is.Empty);
        }

        // Kaldırım alçak: tampon üstünden geçer, temas yalnız teker kaldırım hizasına gelince.
        [Test]
        public void CurbContact_NeedsAWheel_NotJustTheBumper()
        {
            var edge = _layout.Curb.Center.Y + _layout.Curb.HalfWidth;
            var up = Units.DegToRad(90f);

            // Arka dingil hizadan 0,6 m yukarıda: tampon (0,8) hizayı geçmiş, teker (0,31) geçmemiş.
            _world.Teleport(new VehiclePose(new Vector2(0f, edge + 0.6f), up));
            Assert.That(_car.GetFootprint().Contains(new Vector2(0f, edge - 0.1f)), Is.True);
            Assert.That(_world.CurrentContacts, Is.Empty);

            _world.Teleport(new VehiclePose(new Vector2(0f, edge + 0.3f), up));
            Assert.That(_world.CurrentContacts.Select(o => o.Kind), Is.EqualTo(new[] { ObstacleKind.Curb }));
        }

        [Test]
        public void Contact_DoesNotStopTheCar()
        {
            _world.Teleport(new VehiclePose(new Vector2(_layout.BayLength / 2f + 3f, 0f), 0f));
            StartInGear(GearPosition.Reverse);
            Drive(10f, new DriverInputs(), () => _world.ContactsBegan.Count > 0, out _, out _);
            var x = _car.State.Pose.RearAxle.X;
            Drive(0.5f, new DriverInputs(), null, out _, out _);
            Assert.That(_car.State.Pose.RearAxle.X, Is.LessThan(x), "yalnız tespit: araç ilerlemeye devam eder");
        }
    }
}
