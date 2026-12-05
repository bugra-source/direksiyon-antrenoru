using System;

namespace Ehliyet.Core.Vehicles
{
    /// <summary>
    /// Debriyaj: pedal (0 bırakılmış .. 1 tam basılı) → kavrama oranı (0 ayrık .. 1 tam kavramış).
    /// Kavrama, pedal <see cref="ClutchDefinition.EngagementStartPedal"/>'dan
    /// <see cref="ClutchDefinition.FullEngagementPedal"/>'a inerken yumuşak (smoothstep) artar.
    /// İletilebilecek azami tork = kavrama × <see cref="ClutchDefinition.MaxTorque"/>.
    /// </summary>
    public sealed class Clutch
    {
        private readonly ClutchDefinition _def;

        public Clutch(ClutchDefinition def)
        {
            _def = def;
        }

        public float Engagement(float pedal)
        {
            pedal = Math.Max(0f, Math.Min(1f, pedal));
            if (pedal >= _def.EngagementStartPedal) return 0f;
            if (pedal <= _def.FullEngagementPedal) return 1f;
            var t = (_def.EngagementStartPedal - pedal) / (_def.EngagementStartPedal - _def.FullEngagementPedal);
            return t * t * (3f - 2f * t);
        }

        public float Capacity(float pedal) => Engagement(pedal) * _def.MaxTorque;
    }
}
