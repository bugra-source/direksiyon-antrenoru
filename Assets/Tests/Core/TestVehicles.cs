using Ehliyet.Core.Common;
using Ehliyet.Core.Vehicles;

namespace Ehliyet.Core.Tests
{
    /// <summary>
    /// Bileşen testleri için koddaki küçük tanımlar: gerçek veri ayarlansa da bu testler kırılmaz.
    /// Sayılar yuvarlak seçildi ki beklenen değerler elle hesaplanabilsin.
    /// </summary>
    public static class TestVehicles
    {
        public static BodyDefinition Body() => new BodyDefinition
        {
            Wheelbase = 2.5f,
            FrontOverhang = 1.0f,
            RearOverhang = 0.5f,
            Width = 2.0f,
            Height = 1.5f,
            TrackWidth = 1.6f,
            WheelRadius = 0.3f,
            TyreWidth = 0.2f,
            Mass = 1000f,
        };

        public static float Rpm(float rpm) => Units.RpmToRadPerSec(rpm);

        /// <summary>Rölanti 800, stop 500, kesici 6000 dev/dk; düz 100 Nm eğri.</summary>
        public static EngineDefinition Engine() => new EngineDefinition
        {
            IdleSpeed = Rpm(800f),
            StallSpeed = Rpm(500f),
            MaxSpeed = Rpm(6000f),
            TorqueCurve = new[] { (0f, 100f), (Rpm(7000f), 100f) },
            Inertia = 0.2f,
            FrictionTorque = 5f,
            FrictionPerSpeed = 0.02f,      // Nm·s/rad → 800 dev/dk'da ~1,7 Nm ek
            IdleGovernorGain = 5f,         // Nm·s/rad → rölanti sapması ~13 dev/dk
            IdleGovernorMaxTorque = 40f,
        };
    }
}
