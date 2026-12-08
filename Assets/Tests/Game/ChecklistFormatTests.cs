using System.IO;
using System.Text;
using Ehliyet.Core.Exam;
using Ehliyet.Core.Localization;
using Ehliyet.Core.Vehicles;
using Ehliyet.Game.UI;
using NUnit.Framework;

namespace Ehliyet.Game.Tests
{
    public class ChecklistFormatTests
    {
        private static string Format(ObservationLog log, int mark)
        {
            var texts = JsonLocalizer.Load(File.ReadAllText("Assets/Data/Localization/tr.json"), "tr");
            var text = new StringBuilder();
            ChecklistFormat.Append(text, texts, SignalSide.Left,
                new[] { Glance.LeftMirror, Glance.InteriorMirror }, Glance.LeftShoulder, log, mark,
                "check.go_start");
            return text.ToString().Replace('\u00A0', ' ');
        }

        [Test]
        public void NothingDone_ListsEveryItemUnticked()
        {
            Assert.That(Format(new ObservationLog(), 0),
                Is.EqualTo("Sol sinyal · Sol ayna · İç ayna · Sol omuz · Kalk"));
        }

        [Test]
        public void DoneItems_AreTicked_OnlySinceTheMark()
        {
            var log = new ObservationLog();
            log.RecordGlance(Glance.LeftShoulder);
            var mark = log.Mark;
            log.RecordSignal(SignalSide.Left);
            log.RecordGlance(Glance.InteriorMirror);

            Assert.That(Format(log, mark),
                Is.EqualTo("✓ Sol sinyal · Sol ayna · ✓ İç ayna · Sol omuz · Kalk"));
        }
    }
}
