using Ehliyet.Core.Exam;
using Ehliyet.Core.Localization;
using Ehliyet.Core.Maneuvers;
using Ehliyet.Core.Vehicles;

namespace Ehliyet.Game.UI
{
    /// <summary>Yokuş ipucunun metni: kalkış sırasındaki adımlar "2/5 · …" biçiminde numaralanır.</summary>
    public static class HillTipFormat
    {
        public static string Format(ILocalizer localizer, HillHint hint, HillStartChecks checks)
        {
            if (hint == HillHint.None) return string.Empty;
            var text = localizer.Get("hill.tip." + Key(hint, checks));
            var step = HillCoach.StepOf(hint);
            return step == 0 ? text : localizer.Format("hill.tip.step", step, HillCoach.StepCount, text);
        }

        private static string Key(HillHint hint, HillStartChecks checks)
        {
            switch (hint)
            {
                case HillHint.PressBrake: return "press_brake";
                case HillHint.WaitOnBrake: return "wait_on_brake";
                case HillHint.ClutchToBite: return "clutch_to_bite";
                case HillHint.ClutchTooFar: return "clutch_too_far";
                case HillHint.AddGas: return "add_gas";
                case HillHint.ReleaseBrake: return "release_brake";
                case HillHint.RollingBack: return "rolling_back";
                case HillHint.Signal:
                    return checks.StartSignal == SignalSide.Left ? "signal_left" : "signal_right";
                case HillHint.Mirrors: return "mirrors";
                case HillHint.Shoulder:
                    return checks.StartShoulder == Glance.LeftShoulder ? "shoulder_left" : "shoulder_right";
                default: return "release_slowly";
            }
        }
    }
}
