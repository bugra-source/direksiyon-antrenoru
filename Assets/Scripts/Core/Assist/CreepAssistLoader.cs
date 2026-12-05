using Ehliyet.Core.Data;
using Newtonsoft.Json.Linq;

namespace Ehliyet.Core.Assist
{
    /// <summary>Manevra verisindeki "controls" bölümünden sürünme ayarlarını okur.</summary>
    public static class CreepAssistLoader
    {
        public static CreepAssistDefinition Read(ParamReader r, JObject controls, string label)
        {
            const string path = "controls";
            var def = new CreepAssistDefinition
            {
                MaxSpeed = r.Read(controls, "maxSpeed", Dimension.Speed, path),
                DeadZone = r.Read(controls, "deadZone", Dimension.Dimensionless, path),
                ThrottleLimit = r.Read(controls, "throttleLimit", Dimension.Dimensionless, path),
                StopBrake = r.Read(controls, "stopBrake", Dimension.Dimensionless, path),
                HoldBrake = r.Read(controls, "holdBrake", Dimension.Dimensionless, path),
                SpeedGain = r.Read(controls, "speedGain", Dimension.Dimensionless, path),
                SpeedIntegralGain = r.Read(controls, "speedIntegralGain", Dimension.Dimensionless, path),
                StopSpeed = r.Read(controls, "stopSpeed", Dimension.Speed, path),
            };

            Check(def.MaxSpeed > 0f && def.StopSpeed > 0f, label, "speeds must be > 0");
            Check(def.DeadZone >= 0f && def.DeadZone < 1f, label, "deadZone must be in [0, 1)");
            Check(InUnit(def.ThrottleLimit) && InUnit(def.StopBrake) && InUnit(def.HoldBrake), label,
                "pedal values must be in (0, 1]");
            Check(def.SpeedGain > 0f && def.SpeedIntegralGain >= 0f, label, "gains must be positive");
            return def;
        }

        private static bool InUnit(float v) => v > 0f && v <= 1f;

        private static void Check(bool ok, string label, string message)
        {
            if (!ok) throw new DataException($"{label}: controls: {message}.");
        }
    }
}
