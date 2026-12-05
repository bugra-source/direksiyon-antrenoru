using System.Numerics;
using Ehliyet.Core.Geometry;

namespace Ehliyet.Core.Vehicles
{
    /// <summary>
    /// Yol eğimi kaynağı. Eğim = yükselme / yatay yol (ör. %7 → 0,07), aracın yönü boyunca;
    /// pozitif = araç ileri giderken yokuş yukarı. Sahne (Game) kendi eğim haritasını verir.
    /// </summary>
    public interface IRoadGrade
    {
        float GradeAt(Vector2 position, float heading);
    }

    public sealed class FlatRoad : IRoadGrade
    {
        public static readonly FlatRoad Instance = new FlatRoad();
        public float GradeAt(Vector2 position, float heading) => 0f;
    }

    /// <summary>Her yerde aynı eğim; yokuş yukarı yön verilir (birim vektör olmalı).</summary>
    public sealed class ConstantGradeRoad : IRoadGrade
    {
        private readonly Vector2 _uphill;
        private readonly float _grade;

        public ConstantGradeRoad(Vector2 uphillDirection, float grade)
        {
            _uphill = Vector2.Normalize(uphillDirection);
            _grade = grade;
        }

        public float GradeAt(Vector2 position, float heading) =>
            _grade * Vector2.Dot(Direction.Forward(heading), _uphill);
    }
}
