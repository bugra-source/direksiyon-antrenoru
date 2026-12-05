using System.Collections.Generic;
using System.Numerics;
using Ehliyet.Core.Geometry;
using Ehliyet.Core.Vehicles;
using Ehliyet.Core.World;

namespace Ehliyet.Core.Maneuvers
{
    public readonly struct ConePlacement
    {
        public readonly BayCorner Corner;
        public readonly Circle Base;

        public ConePlacement(BayCorner corner, Circle baseCircle)
        {
            Corner = corner;
            Base = baseCircle;
        }
    }

    /// <summary>
    /// Park alanının düzlemdeki yerleşimi. Yol +x boyunca; sağdan akan trafikte kaldırım −y tarafında.
    /// Alan x'te ortalı, yol tarafı kenarı y = 0, kaldırım tarafı y = −genişlik.
    /// Araç başlangıçta alanın ön ucunun ilerisinde, şeritte, +x'e bakar.
    /// </summary>
    public sealed class ParallelParkLayout
    {
        public OrientedRect Bay { get; private set; }
        public IReadOnlyList<ConePlacement> Cones { get; private set; }
        public OrientedRect Curb { get; private set; }
        public VehiclePose StartPose { get; private set; }
        /// <summary>Kameranın görmesi gereken alanın sol-alt köşesi.</summary>
        public Vector2 ViewMin { get; private set; }
        public Vector2 ViewMax { get; private set; }

        public float BayLength => Bay.HalfLength * 2f;
        public float BayWidth => Bay.HalfWidth * 2f;

        public const string CurbId = "curb";
        public static string ConeId(BayCorner corner) => "cone." + corner;

        /// <summary>Çarpışma dünyası için engel listesi: dubalar, sonra kaldırım.</summary>
        public IReadOnlyList<Obstacle> CreateObstacles()
        {
            var list = new List<Obstacle>(Cones.Count + 1);
            foreach (var cone in Cones)
                list.Add(new Obstacle(ConeId(cone.Corner), ObstacleKind.Cone, cone.Base));
            list.Add(new Obstacle(CurbId, ObstacleKind.Curb, Curb));
            return list;
        }

        public static ParallelParkLayout Build(ParallelParkDefinition def, BodyDefinition body)
        {
            var length = body.Length * def.BayLengthFactor;
            var width = body.Width + def.BayExtraWidth;
            var halfL = length * 0.5f;
            var bay = new OrientedRect(new Vector2(0f, -width * 0.5f), halfL, width * 0.5f, 0f);

            var cones = new List<ConePlacement>(def.ConeAnchors.Count);
            foreach (var corner in def.ConeAnchors)
                cones.Add(new ConePlacement(corner, new Circle(ConeCenter(corner, halfL, width, def.ConeRadius),
                    def.ConeRadius)));

            // Kaldırımın yol tarafı kenarı alanın kaldırım tarafı kenarıyla çakışır.
            var curb = new OrientedRect(new Vector2(0f, -width - def.CurbWidth * 0.5f),
                def.CurbLength * 0.5f, def.CurbWidth * 0.5f, 0f);

            var start = new VehiclePose(
                new Vector2(halfL + def.StartRearBumperAhead + body.RearOverhang,
                    def.StartLateralGap + body.Width * 0.5f),
                0f);

            var startCorners = VehicleGeometry.Footprint(body, start).GetCorners();
            var min = new Vector2(-halfL - def.ConeRadius, -width - def.CurbWidth);
            var max = new Vector2(halfL + def.ConeRadius, def.LaneWidth);
            foreach (var c in startCorners)
            {
                min = Vector2.Min(min, c);
                max = Vector2.Max(max, c);
            }

            return new ParallelParkLayout
            {
                Bay = bay,
                Cones = cones,
                Curb = curb,
                StartPose = start,
                ViewMin = min,
                ViewMax = max,
            };
        }

        /// <summary>
        /// Duba merkezi alan köşesinde; kaldırım tarafındakiler yarıçap kadar yola doğru çekilir ki
        /// kaldırımın üstüne değil asfalta dursun.
        /// </summary>
        private static Vector2 ConeCenter(BayCorner corner, float halfLength, float width, float radius)
        {
            switch (corner)
            {
                case BayCorner.RearCurb: return new Vector2(-halfLength, -width + radius);
                case BayCorner.RearRoad: return new Vector2(-halfLength, 0f);
                case BayCorner.FrontRoad: return new Vector2(halfLength, 0f);
                default: return new Vector2(halfLength, -width + radius);
            }
        }
    }
}
