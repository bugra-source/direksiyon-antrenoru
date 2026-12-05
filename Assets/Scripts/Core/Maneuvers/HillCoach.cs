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
        ReleaseClutchSlowly
    }

    /// <summary>
    /// Yokuş kalkış sırası: fren basılıyken debriyajı kavramaya getir → gaz → freni bırak →
    /// debriyajı yavaş bırak. Yalnız yönlendirir; başarı/başarısızlık <see cref="HillStartSession"/>'da.
    /// </summary>
    public static class HillCoach
    {
        public static HillHint Hint(HillStartDefinition scene, HillPhase phase, float clutch, float gas, bool brake,
            float speed)
        {
            var c = scene.Controls;
            if (phase == HillPhase.Passed || phase == HillPhase.Failed) return HillHint.None;
            if (phase == HillPhase.Waiting) return brake ? HillHint.WaitOnBrake : HillHint.PressBrake;

            var gasOn = gas > c.GasDeadZone;
            var belowBite = clutch < c.BiteZone[0];

            if (brake)
            {
                if (belowBite) return HillHint.ClutchToBite;
                if (clutch > c.BiteZone[1]) return HillHint.ClutchTooFar;
                return gasOn ? HillHint.ReleaseBrake : HillHint.AddGas;
            }

            if (speed < -scene.StationarySpeed) return HillHint.RollingBack;
            if (!gasOn) return HillHint.AddGas;
            return belowBite ? HillHint.ClutchToBite : HillHint.ReleaseClutchSlowly;
        }
    }
}
