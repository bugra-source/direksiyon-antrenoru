using Ehliyet.Core.Common;
using UnityEngine;

namespace Ehliyet.Game.Common
{
    /// <summary>Core düzlemi → Unity sahnesi: (x, y) → (x, yükseklik, y).</summary>
    public static class CoreToUnity
    {
        public static Vector3 Position(System.Numerics.Vector2 p, float height = 0f) => new Vector3(p.X, height, p.Y);

        public static Quaternion Yaw(float heading) =>
            Quaternion.Euler(0f, PlaneMapping.HeadingToYawDegrees(heading), 0f);
    }
}
