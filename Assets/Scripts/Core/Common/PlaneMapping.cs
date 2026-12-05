namespace Ehliyet.Core.Common
{
    /// <summary>
    /// Core düzlemi → Unity sahnesi eşlemesi. Core (x, y) → Unity (x, ·, y).
    /// Core yönü ψ: +x'ten saat yönü tersine (rad). Unity yaw: +z ileri, yukarıdan saat yönünde (derece).
    /// </summary>
    public static class PlaneMapping
    {
        /// <summary>ψ = 0 (Core +x) → yaw 90°; ψ = 90° (Core +y) → yaw 0°.</summary>
        public static float HeadingToYawDegrees(float heading) => 90f - Units.RadToDeg(heading);
    }
}
