using System;

namespace Ehliyet.Core.Vehicles
{
    /// <summary>
    /// Direksiyon girdisini (−1..1, +1 = tam sağ) teker açısına çevirir;
    /// açı, hedefe <see cref="SteeringDefinition.WheelAngleRate"/> hızıyla yaklaşır.
    /// </summary>
    public sealed class SteeringActuator
    {
        private readonly SteeringDefinition _def;

        /// <summary>Ön teker açısı (rad), &gt; 0 sağa.</summary>
        public float WheelAngle { get; private set; }

        public SteeringActuator(SteeringDefinition def)
        {
            _def = def;
        }

        public void Reset(float wheelAngle = 0f) =>
            WheelAngle = Clamp(wheelAngle, -_def.MaxWheelAngle, _def.MaxWheelAngle);

        public void Step(float steerInput, float dt)
        {
            var target = Clamp(steerInput, -1f, 1f) * _def.MaxWheelAngle;
            var maxDelta = _def.WheelAngleRate * dt;
            var diff = target - WheelAngle;
            WheelAngle += Clamp(diff, -maxDelta, maxDelta);
        }

        private static float Clamp(float v, float min, float max) => Math.Max(min, Math.Min(max, v));
    }
}
