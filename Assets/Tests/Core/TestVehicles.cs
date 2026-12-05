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
            TrackWidth = 1.6f,
            WheelRadius = 0.3f,
            Mass = 1000f,
        };
    }
}
