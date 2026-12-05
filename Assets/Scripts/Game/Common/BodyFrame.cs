using Ehliyet.Core.Common;
using Ehliyet.Core.Vehicles;
using Ehliyet.Game.Maneuvers;
using UnityEngine;

namespace Ehliyet.Game.Common
{
    /// <summary>
    /// Sallanan gövdenin dünyadaki yerleşimi. Araç yerel eksenleri: x = sağ, y = yukarı,
    /// z = ileri, köken arka dingil ortası. Yunuslama gövde ortası etrafında (CarView ile aynı).
    /// </summary>
    public readonly struct BodyFrame
    {
        private readonly Vector3 _pivotWorld;
        private readonly Vector3 _pivotLocal;
        public readonly Quaternion Rotation;

        private BodyFrame(Vector3 pivotWorld, Vector3 pivotLocal, Quaternion rotation)
        {
            _pivotWorld = pivotWorld;
            _pivotLocal = pivotLocal;
            Rotation = rotation;
        }

        public static BodyFrame Create(ManeuverScene scene, in VehiclePose pose, float pitch, BodyDefinition body)
        {
            scene.PlaceVehicle(pose, out var position, out var rotation);
            var pivot = new Vector3(0f, body.WheelRadius, body.Length * 0.5f - body.RearOverhang);
            // Burun yukarı = yerel x ekseninde negatif dönüş.
            return new BodyFrame(position + rotation * pivot, pivot,
                rotation * Quaternion.Euler(-Units.RadToDeg(pitch), 0f, 0f));
        }

        public Vector3 ToWorld(Vector3 local) => _pivotWorld + Rotation * (local - _pivotLocal);

        /// <summary>Kabin verisindeki noktayı (sol pozitif) araç yerel eksenine çevirir.</summary>
        public static Vector3 Local(in CabinPoint point) => new Vector3(-point.Left, point.Height, point.Forward);
    }
}
