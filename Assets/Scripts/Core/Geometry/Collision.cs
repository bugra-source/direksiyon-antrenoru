using System;
using System.Numerics;

namespace Ehliyet.Core.Geometry
{
    /// <summary>
    /// Kendi çarpışma sorgumuz (Unity fiziği kullanılmaz). Yalnız tespit: teğet de temas sayılır.
    /// </summary>
    public static class Collision
    {
        /// <summary>İki yönlü dikdörtgen: ayırıcı eksen testi (her iki dikdörtgenin ileri ve yan eksenleri).</summary>
        public static bool Overlaps(in OrientedRect a, in OrientedRect b)
        {
            var delta = b.Center - a.Center;
            return !(IsSeparatingAxis(a.Forward, delta, a, b) ||
                     IsSeparatingAxis(a.Left, delta, a, b) ||
                     IsSeparatingAxis(b.Forward, delta, a, b) ||
                     IsSeparatingAxis(b.Left, delta, a, b));
        }

        /// <summary>Daire ↔ yönlü dikdörtgen: merkez dikdörtgenin yerel ekseninde en yakın noktaya kenetlenir.</summary>
        public static bool Overlaps(in Circle circle, in OrientedRect rect)
        {
            var d = circle.Center - rect.Center;
            var along = Vector2.Dot(d, rect.Forward);
            var side = Vector2.Dot(d, rect.Left);
            var dx = along - Clamp(along, -rect.HalfLength, rect.HalfLength);
            var dy = side - Clamp(side, -rect.HalfWidth, rect.HalfWidth);
            return dx * dx + dy * dy <= circle.Radius * circle.Radius;
        }

        private static bool IsSeparatingAxis(Vector2 axis, Vector2 centerDelta, in OrientedRect a, in OrientedRect b) =>
            Math.Abs(Vector2.Dot(centerDelta, axis)) > ProjectionRadius(a, axis) + ProjectionRadius(b, axis);

        private static float ProjectionRadius(in OrientedRect r, Vector2 axis) =>
            r.HalfLength * Math.Abs(Vector2.Dot(r.Forward, axis)) +
            r.HalfWidth * Math.Abs(Vector2.Dot(r.Left, axis));

        private static float Clamp(float v, float min, float max) => v < min ? min : (v > max ? max : v);
    }
}
