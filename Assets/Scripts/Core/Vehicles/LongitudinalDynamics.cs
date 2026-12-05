using System;
using Ehliyet.Core.Common;

namespace Ehliyet.Core.Vehicles
{
    /// <summary>
    /// Boyuna (ileri-geri) kuvvetler ve sürtünmeli hız adımı.
    /// İki tür kuvvet var:
    ///  • itici (drive): işaretli; motor, eğim, hava direnci;
    ///  • tutucu (resist): büyüklük (≥ 0), harekete karşı koyar ve durağan aracı bu büyüklüğe kadar tutar
    ///    (fren, el freni, yuvarlanma, motor sürtünmesi). Böylece duran araç titremez.
    /// </summary>
    public static class LongitudinalDynamics
    {
        /// <summary>Eğim kuvveti (N), işaretli: yokuş yukarı bakarken geri çeker.</summary>
        public static float GradeForce(float mass, float grade) =>
            -mass * PhysicalConstants.Gravity * grade / (float)Math.Sqrt(1f + grade * grade);

        /// <summary>Yuvarlanma direnci büyüklüğü (N).</summary>
        public static float RollingResistance(float mass, float coefficient, float grade) =>
            coefficient * mass * PhysicalConstants.Gravity / (float)Math.Sqrt(1f + grade * grade);

        /// <summary>Hava direnci (N), işaretli.</summary>
        public static float AeroForce(float aeroDrag, float speed) => -aeroDrag * speed * Math.Abs(speed);

        /// <summary>Fren + el freni tutucu kuvveti (N).</summary>
        public static float BrakeForce(BrakesDefinition brakes, float brakePedal, bool handbrake) =>
            Math.Max(0f, Math.Min(1f, brakePedal)) * brakes.MaxForce + (handbrake ? brakes.HandbrakeForce : 0f);

        /// <summary>
        /// Bir alt adımda yeni hız. Araç duruyorsa ve itiş tutucudan küçükse durur kalır;
        /// hareket ederken sıfırdan geçiyorsa ve itiş tutucuyu yenemiyorsa sıfırda durur.
        /// </summary>
        public static float StepVelocity(float v, float drive, float resist, float mass, float dt)
        {
            if (v == 0f)
            {
                if (Math.Abs(drive) <= resist) return 0f;
                var net = drive - Math.Sign(drive) * resist;
                return net / mass * dt;
            }

            var sign = Math.Sign(v);
            var vNew = v + (drive - sign * resist) / mass * dt;
            if (Math.Sign(vNew) != sign && Math.Abs(drive) <= resist)
                return 0f;
            return vNew;
        }
    }
}
