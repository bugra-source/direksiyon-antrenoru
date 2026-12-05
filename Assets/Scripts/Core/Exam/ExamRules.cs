using System;
using System.Collections.Generic;
using Ehliyet.Core.Data;

namespace Ehliyet.Core.Exam
{
    /// <summary>Yokuş kalkış kuralları (rules.json).</summary>
    public sealed class HillStartRules
    {
        /// <summary>En düşük eğim (yükselme / yatay yol).</summary>
        public float MinGrade { get; init; }
        /// <summary>Durduktan sonra beklenecek süre (s).</summary>
        public float WaitTime { get; init; }
        /// <summary>İzin verilen en uzun geri kaçırma (m).</summary>
        public float MaxRollback { get; init; }
        public bool HandbrakeForbidden { get; init; }
    }

    /// <summary>
    /// Sınav kuralları: eşikler tek veri dosyasında. Hata kodları ve renk grupları Ek-4 formu
    /// incelenince eklenecek; o zamana kadar tahminle yazılmaz.
    /// </summary>
    public sealed class ExamRules
    {
        public string Id { get; init; }
        public HillStartRules HillStart { get; init; }
        public IReadOnlyList<SourcedParam> Params { get; init; } = Array.Empty<SourcedParam>();
    }
}
