namespace Ehliyet.Core.Vehicles
{
    /// <summary>
    /// Basit tork konvertörü (akışkan kavrama, tork çoğaltma yok):
    /// T = K · ω_motor · (ω_motor − ω_türbin). Rölantide duran araca küçük tork verir (sürünme),
    /// motoru hiçbir zaman tekerleğe kilitlemez (stop yok).
    /// </summary>
    public static class TorqueConverter
    {
        public static float Torque(TorqueConverterDefinition def, float engineSpeed, float turbineSpeed) =>
            def.CapacityFactor * engineSpeed * (engineSpeed - turbineSpeed);
    }
}
