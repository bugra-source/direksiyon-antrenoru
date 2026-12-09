using System.Collections.Generic;

namespace Ehliyet.Core.Maneuvers
{
    /// <summary>Sürücünün sıradaki adımı (Hoca modu ipucu).</summary>
    public enum EmergencyHint
    {
        /// <summary>İpucu yok (deneme bitti ya da fren sürüyor).</summary>
        None,
        Accelerate,
        HoldSpeed,
        BrakeNow,
        /// <summary>Duruştan sonraki kalkış kontrolleri.</summary>
        Signal,
        Mirrors,
        Shoulder,
        /// <summary>Kontroller tamam, kalkılabilir.</summary>
        Go
    }

    /// <summary>
    /// Ani fren sırası: tetik hızına çık ve hızı koru → "DUR!" gelince sert fren → durunca sinyal, aynalar,
    /// omuz → kalk. Yalnız yönlendirir; başarı/başarısızlık <see cref="EmergencyStopSession"/>'da.
    /// </summary>
    public static class EmergencyCoach
    {
        /// <param name="pendingChecks">Henüz yapılmamış kalkış kontrolleri
        /// (<see cref="EmergencyStopSession.PendingChecks"/>); yoksa null.</param>
        public static EmergencyHint Hint(EmergencyPhase phase, float speed, float triggerSpeed, bool hasBraked,
            IReadOnlyList<string> pendingChecks = null)
        {
            switch (phase)
            {
                case EmergencyPhase.Approach:
                    return speed < triggerSpeed ? EmergencyHint.Accelerate : EmergencyHint.HoldSpeed;
                case EmergencyPhase.Signaled:
                    return hasBraked ? EmergencyHint.None : EmergencyHint.BrakeNow;
                case EmergencyPhase.Stopped:
                    return pendingChecks != null && pendingChecks.Count > 0
                        ? CheckHint(pendingChecks[0])
                        : EmergencyHint.Go;
                default:
                    return EmergencyHint.None;
            }
        }

        private static EmergencyHint CheckHint(string code)
        {
            if (code == EmergencyCodes.StartSignal) return EmergencyHint.Signal;
            return code == EmergencyCodes.StartMirrors ? EmergencyHint.Mirrors : EmergencyHint.Shoulder;
        }
    }
}
