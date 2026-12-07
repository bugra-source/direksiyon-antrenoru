using System.Linq;
using Ehliyet.Core.Common;
using Ehliyet.Core.Data;
using Ehliyet.Core.Vehicles;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace Ehliyet.Core.Tests.Vehicles
{
    public class VehicleDefinitionLoaderTests
    {
        [Test]
        public void Manual_Loads()
        {
            var d = TestData.LoadVehicle("b-manual");
            Assert.That(d.Id, Is.EqualTo("b-manual"));
            Assert.That(d.VehicleClass, Is.EqualTo("B"));
            Assert.That(d.Transmission, Is.EqualTo(TransmissionType.Manual));
            Assert.That(d.Clutch, Is.Not.Null);
            Assert.That(d.ManualGearbox, Is.Not.Null);
            Assert.That(d.AutomaticGearbox, Is.Null);
            Assert.That(d.TorqueConverter, Is.Null);
            Assert.That(d.ManualGearbox.ForwardRatios.Length, Is.EqualTo(5));
        }

        [Test]
        public void Automatic_Loads()
        {
            var d = TestData.LoadVehicle("b-automatic");
            Assert.That(d.Transmission, Is.EqualTo(TransmissionType.Automatic));
            Assert.That(d.Clutch, Is.Null);
            Assert.That(d.ManualGearbox, Is.Null);
            Assert.That(d.AutomaticGearbox, Is.Not.Null);
            Assert.That(d.TorqueConverter, Is.Not.Null);
        }

        [Test]
        public void Values_AreConvertedToSi()
        {
            var d = TestData.LoadVehicle("b-manual");
            Assert.That(d.Steering.MaxWheelAngle, Is.EqualTo(Units.DegToRad(34f)).Within(1e-5f));
            Assert.That(d.Engine.IdleSpeed, Is.EqualTo(Units.RpmToRadPerSec(800f)).Within(1e-3f));
            Assert.That(d.ManualGearbox.DirectionChangeMaxSpeed, Is.EqualTo(Units.KmhToMps(2f)).Within(1e-5f));
            Assert.That(d.Body.Length, Is.EqualTo(4.30f).Within(1e-4f));
        }

        [TestCase("b-manual")]
        [TestCase("b-automatic")]
        public void EveryParam_HasSourceAndStatus(string id)
        {
            var d = TestData.LoadVehicle(id);
            Assert.That(d.Params.Count, Is.GreaterThan(20));
            Assert.That(d.Params.All(p => !string.IsNullOrWhiteSpace(p.Source)));
            // Yollar tekil olmalı (aynı sabit iki kez okunmamalı)
            Assert.That(d.Params.Select(p => p.Path).Distinct().Count(), Is.EqualTo(d.Params.Count));
        }

        [Test]
        public void ManualAndAutomatic_ShareBodyAndEngine()
        {
            var m = TestData.LoadVehicle("b-manual");
            var a = TestData.LoadVehicle("b-automatic");
            Assert.That(a.Body.Wheelbase, Is.EqualTo(m.Body.Wheelbase));
            Assert.That(a.Body.FrontOverhang, Is.EqualTo(m.Body.FrontOverhang));
            Assert.That(a.Body.RearOverhang, Is.EqualTo(m.Body.RearOverhang));
            Assert.That(a.Body.Width, Is.EqualTo(m.Body.Width));
            Assert.That(a.Body.Height, Is.EqualTo(m.Body.Height));
            Assert.That(a.Body.WheelRadius, Is.EqualTo(m.Body.WheelRadius));
            Assert.That(a.Body.Mass, Is.EqualTo(m.Body.Mass));
            Assert.That(a.Steering.MaxWheelAngle, Is.EqualTo(m.Steering.MaxWheelAngle));
            Assert.That(a.Engine.IdleSpeed, Is.EqualTo(m.Engine.IdleSpeed));
        }

        [TestCase("b-manual")]
        [TestCase("b-automatic")]
        public void Cabin_IsReadInSi_AndMarkedAsEstimate(string id)
        {
            var d = TestData.LoadVehicle(id);

            Assert.That(d.Cabin.Eye.Left, Is.EqualTo(0.37f).Within(1e-5f));
            Assert.That(d.Cabin.Eye.Height, Is.InRange(d.Body.WheelRadius, d.Body.Height));
            Assert.That(d.Cabin.LeftMirror.Position.Left, Is.GreaterThan(d.Body.Width / 2f));
            Assert.That(d.Cabin.RightMirror.Position.Left, Is.LessThan(-d.Body.Width / 2f));
            Assert.That(d.Cabin.LeftMirror.HorizontalFov, Is.EqualTo(Units.DegToRad(26f)).Within(1e-5f));
            Assert.That(d.Cabin.SteeringWheelLockTurns, Is.GreaterThan(0f));
            var cabin = d.Params.Where(p => p.Path.StartsWith("cabin.")).ToList();
            Assert.That(cabin.Count, Is.EqualTo(22));
            Assert.That(cabin.All(p => p.Status == ParamStatus.Tahmin));
        }

        [Test]
        public void CabinIsOptional()
        {
            var json = TestData.ReadVehicleJson("b-manual").Replace("\"cabin\"", "\"cabinX\"");

            Assert.That(VehicleDefinitionLoader.Load(json).Cabin, Is.Null);
        }

        [TestCase("leftMirror", "left", -0.98f)]
        [TestCase("rightMirror", "left", 0.98f)]
        [TestCase(null, "eyeHeight", 2f)]
        [TestCase(null, "eyeLeft", 1.5f)]
        [TestCase("interiorMirror", "horizontalFov", 0f)]
        [TestCase("leftMirror", "outwardAngle", 80f)]
        public void CabinWithBadValue_Throws(string mirror, string name, float value)
        {
            var root = JObject.Parse(TestData.ReadVehicleJson("b-manual"));
            var section = mirror == null ? root["cabin"] : root["cabin"][mirror];
            section[name]["value"] = value;

            Assert.Throws<DataException>(() => VehicleDefinitionLoader.Load(root.ToString()));
        }

        [TestCase("b-manual")]
        [TestCase("b-automatic")]
        public void Signal_IsReadInSi_AndMarkedAsEstimate(string id)
        {
            var d = TestData.LoadVehicle(id);

            Assert.That(d.Signal.ArmWheelAngle, Is.EqualTo(Units.DegToRad(8f)).Within(1e-5f));
            Assert.That(d.Signal.CancelWheelAngle, Is.EqualTo(Units.DegToRad(2f)).Within(1e-5f));
            Assert.That(d.Signal.BlinkPeriod, Is.EqualTo(0.75f).Within(1e-5f));
            var signal = d.Params.Where(p => p.Path.StartsWith("signal.")).ToList();
            Assert.That(signal.Count, Is.EqualTo(3));
            Assert.That(signal.All(p => p.Status == ParamStatus.Tahmin));
        }

        [TestCase("cancelWheelAngle", 0f)]
        [TestCase("cancelWheelAngle", 8f)]
        [TestCase("armWheelAngle", 40f)]
        [TestCase("blinkPeriod", 0f)]
        public void BadSignalValue_Throws(string name, float value)
        {
            var root = JObject.Parse(TestData.ReadVehicleJson("b-automatic"));
            root["signal"][name]["value"] = value;

            Assert.Throws<DataException>(() => VehicleDefinitionLoader.Load(root.ToString()));
        }

        [Test]
        public void ManualWithoutClutch_Throws()
        {
            var json = TestData.ReadVehicleJson("b-manual").Replace("\"clutch\"", "\"clutchX\"");
            Assert.Throws<DataException>(() => VehicleDefinitionLoader.Load(json));
        }

        [Test]
        public void UnknownTransmission_Throws()
        {
            var json = TestData.ReadVehicleJson("b-manual")
                .Replace("\"transmission\": \"manual\"", "\"transmission\": \"cvt\"");
            Assert.Throws<DataException>(() => VehicleDefinitionLoader.Load(json));
        }

        [Test]
        public void StallAboveIdle_FailsValidation()
        {
            var json = TestData.ReadVehicleJson("b-manual")
                .Replace("\"stallSpeed\": { \"value\": 500", "\"stallSpeed\": { \"value\": 900");
            Assert.That(json, Does.Contain("\"value\": 900"));
            var e = Assert.Throws<DataException>(() => VehicleDefinitionLoader.Load(json, "x"));
            StringAssert.Contains("stallSpeed", e.Message);
        }

        [Test]
        public void IncreasingGearRatios_FailValidation()
        {
            var json = TestData.ReadVehicleJson("b-manual").Replace("[3.73, 2.05,", "[1.0, 2.05,");
            Assert.Throws<DataException>(() => VehicleDefinitionLoader.Load(json));
        }
    }
}
