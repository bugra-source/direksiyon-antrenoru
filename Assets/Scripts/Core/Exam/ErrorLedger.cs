using System;
using System.Collections.Generic;

namespace Ehliyet.Core.Exam
{
    /// <summary>
    /// Bir denemedeki hataların sayımı. Puan yok, adet var: rengi doğrulanmış kodlar kendi renginde
    /// sayılır ve sınırlar rules.json'dandır; diğerleri hoca uyarısıdır ve sınavı bitirmez.
    /// </summary>
    public sealed class ErrorLedger
    {
        private readonly ExamRules _rules;
        private readonly List<ErrorDefinition> _entries = new List<ErrorDefinition>();

        public ErrorLedger(ExamRules rules)
        {
            _rules = rules ?? throw new ArgumentNullException(nameof(rules));
        }

        /// <summary>Oluş sırasıyla tüm kayıtlar (tekrarlar dahil).</summary>
        public IReadOnlyList<ErrorDefinition> Entries => _entries;
        public int Blue { get; private set; }
        public int Yellow { get; private set; }
        public int Red { get; private set; }
        public int CoachWarnings { get; private set; }

        /// <summary>Renklerden biri sınıra ulaştı (aynı sarının iki kez yapılması da sayılır).</summary>
        public bool IsExamOver => Blue >= _rules.Limits.Blue || Yellow >= _rules.Limits.Yellow ||
                                  Red >= _rules.Limits.Red;

        public void Record(string code)
        {
            var error = _rules.FindError(code);
            _entries.Add(error);
            if (!error.IsExamError)
            {
                CoachWarnings++;
                return;
            }
            switch (error.Color)
            {
                case ErrorColor.Blue: Blue++; break;
                case ErrorColor.Yellow: Yellow++; break;
                case ErrorColor.Red: Red++; break;
            }
        }

        public void Reset()
        {
            _entries.Clear();
            Blue = 0;
            Yellow = 0;
            Red = 0;
            CoachWarnings = 0;
        }
    }
}
