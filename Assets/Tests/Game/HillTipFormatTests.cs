using System;
using System.IO;
using Ehliyet.Core.Exam;
using Ehliyet.Core.Localization;
using Ehliyet.Core.Maneuvers;
using Ehliyet.Core.Vehicles;
using Ehliyet.Game.UI;
using NUnit.Framework;

namespace Ehliyet.Game.Tests
{
    public class HillTipFormatTests
    {
        private static readonly HillStartChecks Left = new HillStartChecks
        {
            StartSignal = SignalSide.Left,
            StartMirrors = new[] { Glance.LeftMirror },
            StartShoulder = Glance.LeftShoulder,
        };

        private static ILocalizer Texts() =>
            JsonLocalizer.Load(File.ReadAllText("Assets/Data/Localization/tr.json"), "tr");

        [Test]
        public void EveryHint_HasATextInTheLanguageFile()
        {
            var texts = Texts();
            var right = new HillStartChecks
            {
                StartSignal = SignalSide.Right,
                StartMirrors = new[] { Glance.RightMirror },
                StartShoulder = Glance.RightShoulder,
            };

            foreach (HillHint hint in Enum.GetValues(typeof(HillHint)))
            foreach (var checks in new[] { Left, right })
            {
                var text = HillTipFormat.Format(texts, hint, checks);
                if (hint == HillHint.None) Assert.That(text, Is.Empty);
                else Assert.That(text, Is.Not.Empty.And.Not.Contains("["), hint.ToString());
            }
        }

        [Test]
        public void SequenceSteps_AreNumbered_ChecksAndWarningsAreNot()
        {
            var texts = Texts();

            Assert.That(HillTipFormat.Format(texts, HillHint.AddGas, Left), Does.StartWith("3/5 · "));
            Assert.That(HillTipFormat.Format(texts, HillHint.Signal, Left), Does.Not.Contain("/5"));
            Assert.That(HillTipFormat.Format(texts, HillHint.RollingBack, Left), Does.Not.Contain("/5"));
        }
    }
}
