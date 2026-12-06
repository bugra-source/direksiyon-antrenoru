namespace Ehliyet.Core.Exam
{
    public enum VerdictReason
    {
        None,
        /// <summary>Hata sınırı aşıldı (1 kırmızı / 2 sarı / 5 mavi; sınırlar rules.json'da).</summary>
        LimitExceeded,
        /// <summary>Manevra tamamlanmadı (park: alana yerleşilmedi, yokuş: kalkış olmadı).</summary>
        NotCompleted,
    }

    /// <summary>
    /// Sınav modunda bir denemenin sonucu: manevra tamamlandı ve hata sınırı aşılmadı ise GEÇTİ.
    /// "Tamamlandı" yorumu uygulamaya ait (resmî metin ayrıca tanımlamıyor). Rengi doğrulanmamış
    /// kodlar (hoca uyarıları) sonucu etkilemez.
    /// </summary>
    public readonly struct ExamVerdict
    {
        private ExamVerdict(bool passed, VerdictReason reason)
        {
            Passed = passed;
            Reason = reason;
        }

        public bool Passed { get; }
        public VerdictReason Reason { get; }

        public static ExamVerdict Evaluate(bool completed, ErrorLedger ledger)
        {
            // Sınır aşıldıysa hata listesi zaten nedeni açıklar; tamamlanmamış olması ikincil.
            if (ledger.IsExamOver) return new ExamVerdict(false, VerdictReason.LimitExceeded);
            if (!completed) return new ExamVerdict(false, VerdictReason.NotCompleted);
            return new ExamVerdict(true, VerdictReason.None);
        }
    }
}
