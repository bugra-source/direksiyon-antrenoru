using System.Numerics;

namespace Ehliyet.Core.Geometry
{
    /// <summary>2D daire; duba gibi yuvarlak engellerin tabanı.</summary>
    public readonly struct Circle
    {
        public readonly Vector2 Center;
        public readonly float Radius;

        public Circle(Vector2 center, float radius)
        {
            Center = center;
            Radius = radius;
        }
    }
}
