using System;
using System.Numerics;

namespace Ehliyet.Core.Geometry
{
    /// <summary>
    /// Yönlü dikdörtgen (OBB), 2D düzlemde. Gün 3'teki çarpışma testi (SAT) bunu kullanır.
    /// Heading: uzun eksenin (+ileri) +x ile yaptığı açı, saat yönü tersine pozitif (rad).
    /// </summary>
    public readonly struct OrientedRect
    {
        public readonly Vector2 Center;
        /// <summary>İleri eksen boyunca yarı uzunluk (m).</summary>
        public readonly float HalfLength;
        /// <summary>Yan eksen boyunca yarı genişlik (m).</summary>
        public readonly float HalfWidth;
        public readonly float Heading;

        public OrientedRect(Vector2 center, float halfLength, float halfWidth, float heading)
        {
            Center = center;
            HalfLength = halfLength;
            HalfWidth = halfWidth;
            Heading = heading;
        }

        public Vector2 Forward => Direction.Forward(Heading);
        public Vector2 Left => Direction.Left(Heading);

        /// <summary>Köşeler saat yönü tersine: ön-sol, arka-sol, arka-sağ, ön-sağ.</summary>
        public Vector2[] GetCorners()
        {
            var corners = new Vector2[4];
            GetCorners(corners);
            return corners;
        }

        /// <summary>Bellek ayırmadan köşeleri verilen diziye yazar (uzunluk ≥ 4).</summary>
        public void GetCorners(Vector2[] output)
        {
            if (output == null || output.Length < 4)
                throw new ArgumentException("output needs at least 4 elements");
            var f = Forward * HalfLength;
            var l = Left * HalfWidth;
            output[0] = Center + f + l;
            output[1] = Center - f + l;
            output[2] = Center - f - l;
            output[3] = Center + f - l;
        }

        /// <summary>Nokta dikdörtgenin içinde ya da kenarında mı?</summary>
        public bool Contains(Vector2 point)
        {
            var d = point - Center;
            return Math.Abs(Vector2.Dot(d, Forward)) <= HalfLength &&
                   Math.Abs(Vector2.Dot(d, Left)) <= HalfWidth;
        }
    }

    public static class Direction
    {
        /// <summary>Yön açısına karşılık gelen birim ileri vektör.</summary>
        public static Vector2 Forward(float heading) =>
            new Vector2((float)Math.Cos(heading), (float)Math.Sin(heading));

        /// <summary>İleri vektörün 90° solu.</summary>
        public static Vector2 Left(float heading) =>
            new Vector2(-(float)Math.Sin(heading), (float)Math.Cos(heading));
    }
}
