using UnityEngine;

namespace Ehliyet.Game.Modes
{
    /// <summary>
    /// Ana menüde seçilen mod ve manevra (sahneler arasında taşınır). Menüden geçilmeden açılan
    /// sahnede (editör) boş kalır; <see cref="ModeContext"/> o zaman varsayılan modu kullanır.
    /// </summary>
    public static class ModeSession
    {
        public static string ModeId { get; set; }
        public static string ManeuverId { get; set; }

        public static void Clear()
        {
            ModeId = null;
            ManeuverId = null;
        }

        // Editörde Domain Reload kapalıysa önceki oyundan kalan seçim sıfırlansın.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetOnStart() => Clear();
    }
}
