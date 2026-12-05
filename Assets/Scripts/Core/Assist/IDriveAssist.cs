using Ehliyet.Core.Vehicles;

namespace Ehliyet.Core.Assist
{
    /// <summary>
    /// Kolay kontrol şeması: tek bir sürgü komutunu aracın gerçek girdilerine çevirir.
    /// Araç fiziği değişmez.
    /// </summary>
    public interface IDriveAssist
    {
        /// <summary>Araç yeniden yerleştirildiğinde birikmiş durumu siler.</summary>
        void Reset();

        /// <param name="command">Sürgü komutu; aralığı yardımcıya göre.</param>
        DriverInputs Compute(float dt, float command, float steer, in VehicleState state);
    }
}
