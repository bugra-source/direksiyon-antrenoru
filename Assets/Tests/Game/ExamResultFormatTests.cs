using Ehliyet.Core.Data;
using Ehliyet.Core.Exam;
using Ehliyet.Game.UI;
using NUnit.Framework;

namespace Ehliyet.Game.Tests
{
    public class ExamResultFormatTests
    {
        private static ErrorDefinition Error(ErrorColor color, ParamStatus status = ParamStatus.Dogrulandi) =>
            new ErrorDefinition { Code = "x", Color = color, TextKey = "k", Status = status };

        [TestCase(ErrorColor.Blue, ExamResultFormat.Blue)]
        [TestCase(ErrorColor.Yellow, ExamResultFormat.Yellow)]
        [TestCase(ErrorColor.Red, ExamResultFormat.Red)]
        public void VerifiedError_UsesItsOwnColor(ErrorColor color, string expected)
        {
            Assert.That(ExamResultFormat.ColorOf(Error(color)), Is.EqualTo(expected));
        }

        [Test]
        public void UnknownColor_IsShownAsCoachWarning()
        {
            Assert.That(ExamResultFormat.ColorOf(Error(ErrorColor.Unknown, ParamStatus.Dogrulanamadi)),
                Is.EqualTo(ExamResultFormat.Coach));
        }

        [Test]
        public void ColorWithUnverifiedStatus_IsShownAsCoachWarning()
        {
            Assert.That(ExamResultFormat.ColorOf(Error(ErrorColor.Red, ParamStatus.Dogrulanamadi)),
                Is.EqualTo(ExamResultFormat.Coach));
        }

        [Test]
        public void Line_WrapsTextInColorTag()
        {
            var line = ExamResultFormat.Line(Error(ErrorColor.Red), "Dubaya değdin.");

            Assert.That(line, Is.EqualTo("<color=" + ExamResultFormat.Red + ">● Dubaya değdin.</color>"));
        }
    }
}
