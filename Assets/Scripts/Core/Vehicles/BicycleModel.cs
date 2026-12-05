using System;
using System.Numerics;
using Ehliyet.Core.Geometry;

namespace Ehliyet.Core.Vehicles
{
    /// <summary>
    /// Kinematik bisiklet (tek iz, Ackermann) modeli; referans arka dingil ortası.
    /// ψ̇ = −v · tanδ / L  (δ &gt; 0 sağa; ψ saat yönü tersine pozitif).
    /// Yanal kayma yok: park ve düşük hız manevraları için yeterli.
    /// Adım içinde hız ve açı sabit kabul edilip yay tam integre edilir (Euler sapması yok).
    /// </summary>
    public static class BicycleModel
    {
        /// <summary>|ψ̇·dt| bunun altındaysa düz çizgi formülü kullanılır (sayısal kararlılık).</summary>
        private const float StraightEpsilon = 1e-7f;

        public static float YawRate(float speed, float wheelAngle, float wheelbase) =>
            -speed * (float)Math.Tan(wheelAngle) / wheelbase;

        /// <summary>Arka dingil dönüş yarıçapı (m); düz tekerde sonsuz.</summary>
        public static float RearAxleTurnRadius(float wheelAngle, float wheelbase) =>
            wheelbase / Math.Abs((float)Math.Tan(wheelAngle));

        public static VehiclePose Integrate(VehiclePose pose, float speed, float wheelAngle, float wheelbase, float dt)
        {
            if (speed == 0f || dt <= 0f)
                return pose;

            var yawRate = YawRate(speed, wheelAngle, wheelbase);
            var dPsi = yawRate * dt;
            var psi = pose.Heading;

            if (Math.Abs(dPsi) < StraightEpsilon)
            {
                var midHeading = psi + dPsi * 0.5f;
                return new VehiclePose(pose.RearAxle + Direction.Forward(midHeading) * (speed * dt), psi + dPsi);
            }

            // Tam yay: konum, dönme merkezi etrafında dPsi kadar döner.
            var newPsi = psi + dPsi;
            var k = speed / yawRate;
            var delta = new Vector2(
                k * ((float)Math.Sin(newPsi) - (float)Math.Sin(psi)),
                k * ((float)Math.Cos(psi) - (float)Math.Cos(newPsi)));
            return new VehiclePose(pose.RearAxle + delta, WrapAngle(newPsi));
        }

        /// <summary>Açıyı (−π, π] aralığına getirir.</summary>
        public static float WrapAngle(float a)
        {
            const float twoPi = (float)(2.0 * Math.PI);
            a %= twoPi;
            if (a > Math.PI) a -= twoPi;
            else if (a <= -Math.PI) a += twoPi;
            return a;
        }
    }
}
