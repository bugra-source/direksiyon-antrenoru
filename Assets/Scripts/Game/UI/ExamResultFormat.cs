using Ehliyet.Core.Exam;

namespace Ehliyet.Game.UI
{
    /// <summary>Sonuç panelindeki hata satırlarının renkli yazımı (uGUI zengin metin).</summary>
    public static class ExamResultFormat
    {
        public const string Blue = "#4A8DFF";
        public const string Yellow = "#F5B914";
        public const string Red = "#F0554A";
        public const string Coach = "#9AA7C0";

        public static string ColorOf(ErrorDefinition error)
        {
            if (!error.IsExamError) return Coach;
            switch (error.Color)
            {
                case ErrorColor.Blue: return Blue;
                case ErrorColor.Yellow: return Yellow;
                default: return Red;
            }
        }

        /// <summary>"● Metin" satırı, hatanın renginde.</summary>
        public static string Line(ErrorDefinition error, string text) =>
            "<color=" + ColorOf(error) + ">● " + text + "</color>";
    }
}
