using Ehliyet.Core.Vehicles;

namespace Ehliyet.Core.Assist
{
    /// <summary>
    /// Kolay kontrol şeması: sürgü ve düğme komutlarını aracın gerçek girdilerine çevirir.
    /// Araç fiziği değişmez.
    /// </summary>
    public interface IDriveAssist
    {
        /// <summary>Araç yeniden yerleştirildiğinde birikmiş durumu siler.</summary>
        void Reset();

        DriverInputs Compute(float dt, in AssistCommand command, float steer, in VehicleState state);
    }
}
