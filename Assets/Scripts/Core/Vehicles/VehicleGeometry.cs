using System.Numerics;
using Ehliyet.Core.Geometry;

namespace Ehliyet.Core.Vehicles
{
    /// <summary>Aracın düzlemdeki konumu: arka dingil ortası + yön.</summary>
    public readonly struct VehiclePose
    {
        public readonly Vector2 RearAxle;
        public readonly float Heading;

        public VehiclePose(Vector2 rearAxle, float heading)
        {
            RearAxle = rearAxle;
            Heading = heading;
        }

        public Vector2 Forward => Direction.Forward(Heading);
    }

    /// <summary>Gövde ölçülerinden araç üzerindeki noktaları ve dikdörtgeni hesaplar.</summary>
    public static class VehicleGeometry
    {
        public static Vector2 FrontAxleCenter(BodyDefinition body, VehiclePose pose) =>
            pose.RearAxle + pose.Forward * body.Wheelbase;

        public static Vector2 FrontBumperCenter(BodyDefinition body, VehiclePose pose) =>
            pose.RearAxle + pose.Forward * (body.Wheelbase + body.FrontOverhang);

        public static Vector2 RearBumperCenter(BodyDefinition body, VehiclePose pose) =>
            pose.RearAxle - pose.Forward * body.RearOverhang;

        /// <summary>
        /// Dört tekerin üstten izi (arka sol, arka sağ, ön sol, ön sağ): boy teker çapı, en lastik genişliği.
        /// Ön tekerler direksiyon açısıyla döner (açı &gt; 0 sağa).
        /// </summary>
        public static void Wheels(BodyDefinition body, VehiclePose pose, float wheelAngle, OrientedRect[] output)
        {
            var side = Direction.Left(pose.Heading) * (body.TrackWidth * 0.5f);
            var front = FrontAxleCenter(body, pose);
            var halfWidth = body.TyreWidth * 0.5f;
            var steered = pose.Heading - wheelAngle;
            output[0] = new OrientedRect(pose.RearAxle + side, body.WheelRadius, halfWidth, pose.Heading);
            output[1] = new OrientedRect(pose.RearAxle - side, body.WheelRadius, halfWidth, pose.Heading);
            output[2] = new OrientedRect(front + side, body.WheelRadius, halfWidth, steered);
            output[3] = new OrientedRect(front - side, body.WheelRadius, halfWidth, steered);
        }

        /// <summary>Gövde dikdörtgeni (aynalar hariç); merkez arka dingilden (boy/2 − arka çıkıntı) ileride.</summary>
        public static OrientedRect Footprint(BodyDefinition body, VehiclePose pose)
        {
            var centerOffset = body.Length * 0.5f - body.RearOverhang;
            return new OrientedRect(pose.RearAxle + pose.Forward * centerOffset,
                body.Length * 0.5f, body.Width * 0.5f, pose.Heading);
        }
    }
}
