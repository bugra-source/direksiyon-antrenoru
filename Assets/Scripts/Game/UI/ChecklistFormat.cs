using System.Collections.Generic;
using System.Text;
using Ehliyet.Core.Exam;
using Ehliyet.Core.Localization;
using Ehliyet.Core.Vehicles;

namespace Ehliyet.Game.UI
{
    /// <summary>
    /// Kalkıştan önceki kontrol listesi: "✓ Sol sinyal · Sol ayna · İç ayna · Sol omuz · Kalk".
    /// Yapılanlar işaretli; hangi kontrollerin istendiği manevra verisinden. Park çıkışı ve yokuş ortak.
    /// </summary>
    public static class ChecklistFormat
    {
        /// <param name="mark">Bakışlar bu yer iminden beri sayılır; sinyal şu anki durumdur.</param>
        /// <param name="goKey">Son maddenin ("İleri çık", "Kalk") metin anahtarı.</param>
        public static void Append(StringBuilder text, ILocalizer localizer, SignalSide signal,
            IReadOnlyList<Glance> mirrors, Glance shoulder, ObservationLog log, int mark, string goKey)
        {
            Item(text, localizer, signal == SignalSide.Left ? "check.signal_left" : "check.signal_right",
                log.Signal == signal);
            foreach (var mirror in mirrors)
            {
                Separate(text);
                Item(text, localizer, MirrorKey(mirror), log.GlancedSince(mirror, mark));
            }
            Separate(text);
            Item(text, localizer, shoulder == Glance.LeftShoulder ? "check.shoulder_left" : "check.shoulder_right",
                log.GlancedSince(shoulder, mark));
            Separate(text);
            Item(text, localizer, goKey, false);
        }

        private static string MirrorKey(Glance mirror) =>
            mirror == Glance.LeftMirror ? "check.mirror_left"
            : mirror == Glance.RightMirror ? "check.mirror_right" : "check.mirror_interior";

        private static void Separate(StringBuilder text) => text.Append(" · ");

        // Satır, madde adının ortasından bölünmesin (bölünmez boşluk).
        private static void Item(StringBuilder text, ILocalizer localizer, string key, bool done)
        {
            if (done) text.Append("✓\u00A0");
            text.Append(localizer.Get(key).Replace(' ', '\u00A0'));
        }
    }
}
