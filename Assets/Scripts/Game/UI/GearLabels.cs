using Ehliyet.Core.Localization;
using Ehliyet.Core.Vehicles;

namespace Ehliyet.Game.UI
{
    /// <summary>Vites konumunun ekrandaki adı (dil dosyasından).</summary>
    public static class GearLabels
    {
        public static string Get(ILocalizer localizer, GearPosition gear)
        {
            switch (gear.Kind)
            {
                case GearKind.Park: return localizer.Get("gear.park");
                case GearKind.Reverse: return localizer.Get("gear.reverse");
                case GearKind.Drive: return localizer.Get("gear.drive");
                case GearKind.Forward: return localizer.Format("gear.forward", gear.Index);
                default: return localizer.Get("gear.neutral");
            }
        }
    }
}
