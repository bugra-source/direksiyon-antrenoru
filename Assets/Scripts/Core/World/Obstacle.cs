using Ehliyet.Core.Geometry;

namespace Ehliyet.Core.World
{
    public enum ObstacleKind
    {
        Cone,
        Curb
    }

    /// <summary>Durağan engel: daire (duba) ya da yönlü dikdörtgen (kaldırım).</summary>
    public sealed class Obstacle
    {
        public string Id { get; }
        public ObstacleKind Kind { get; }
        /// <summary>Daire şeklindeyse dolu.</summary>
        public Circle? Circle { get; }
        /// <summary>Dikdörtgen şeklindeyse dolu.</summary>
        public OrientedRect? Rect { get; }

        public Obstacle(string id, ObstacleKind kind, Circle circle)
        {
            Id = id;
            Kind = kind;
            Circle = circle;
        }

        public Obstacle(string id, ObstacleKind kind, OrientedRect rect)
        {
            Id = id;
            Kind = kind;
            Rect = rect;
        }

        public bool Overlaps(in OrientedRect footprint)
        {
            if (Circle.HasValue) return Collision.Overlaps(Circle.Value, footprint);
            return Collision.Overlaps(Rect.Value, footprint);
        }
    }
}
