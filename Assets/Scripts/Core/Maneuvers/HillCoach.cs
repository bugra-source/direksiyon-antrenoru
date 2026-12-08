using System.Collections.Generic;

namespace Ehliyet.Core.Maneuvers
{
    /// <summary>Sürücünün sıradaki adımı.</summary>
    public enum HillHint
    {
        /// <summary>Deneme bitti; ipucu yok.</summary>
        None,
        PressBrake,
        WaitOnBrake,
        ClutchToBite,
        ClutchTooFar,
        AddGas,
        ReleaseBrake,
        RollingBack,
        ReleaseClutchSlowly,
        /// <summary>Kalkmadan önceki kontroller (fren basılıyken, debriyajdan önce).</summary>
        Signal,
        Mirrors,
        Shoulder
    }

    /// <summary>
    /// Yokuş kalkış sırası: sinyal, aynalar, omuz → fren basılıyken debriyajı kavramaya getir → gaz →
    /// freni bırak → debriyajı yavaş bırak. Yalnız yönlendirir; başarı/başarısızlık <see cref="HillStartSession"/>'da.
    /// </summary>
    public static class HillCoach
    {
        /// <param name="pendingChecks">Henüz yapılmamış kalkış kontrolleri
        /// (<see cref="HillStartSession.PendingChecks"/>); yoksa null.</param>
        public static HillHint Hint(HillStartDefinition scene, HillPhase phase, float clutch, float gas, bool brake,
            float speed, IReadOnlyList<string> pendingChecks = null)
        {
            var c = scene.Controls;
            if (phase == HillPhase.Passed || phase == HillPhase.Failed) return HillHint.None;
            if (phase == HillPhase.Waiting) return brake ? HillHint.WaitOnBrake : HillHint.PressBrake;

            var gasOn = gas > c.GasDeadZone;
            var belowBite = clutch < c.BiteZone[0];

            if (brake)
            {
                if (pendingChecks != null && pendingChecks.Count > 0) return CheckHint(pendingChecks[0]);
                if (belowBite) return HillHint.ClutchToBite;
                if (clutch > c.BiteZone[1]) return HillHint.ClutchTooFar;
                return gasOn ? HillHint.ReleaseBrake : HillHint.AddGas;
            }

            if (speed < -scene.StationarySpeed) return HillHint.RollingBack;
            if (!gasOn) return HillHint.AddGas;
            return belowBite ? HillHint.ClutchToBite : HillHint.ReleaseClutchSlowly;
        }

        private static HillHint CheckHint(string code)
        {
            if (code == HillCodes.Signal) return HillHint.Signal;
            return code == HillCodes.StartMirrors ? HillHint.Mirrors : HillHint.Shoulder;
        }
    }
}
