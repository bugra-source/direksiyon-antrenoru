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

    /// <summary>Geri geri park kriterleri (rules.json). Alan ölçüsü manevra verisindedir.</summary>
    public sealed class ParallelParkRules
    {
        /// <summary>Kaldırımla araç arasındaki azami mesafe (m).</summary>
        public float MaxCurbDistance { get; init; }
        /// <summary>Alana girdikten sonra izin verilen hamle sayısı.</summary>
        public int MaxMovesInside { get; init; }
        /// <summary>Geri giriş denemesi hakkı (ilk deneme dahil).</summary>
        public int MaxEntryAttempts { get; init; }
        public bool ContactForbidden { get; init; }
        /// <summary>Geri giderken tampon kaldırım hizasını geçmemeli.</summary>
        public bool BumperOverCurbForbidden { get; init; }
        public bool ReverseEntryRequired { get; init; }
        public bool MustBeFullyInside { get; init; }
    }

    /// <summary>Ani fren kriterleri (rules.json). Sahne ayarları manevra verisindedir.</summary>
    public sealed class EmergencyStopRules
    {
        /// <summary>Ani frenin başladığı hız (m/s); "DUR!" bu hıza ulaşıldıktan sonra verilir.</summary>
        public float TriggerSpeed { get; init; }
        /// <summary>Frene basılan yerden durulması gereken en uzun mesafe (m).</summary>
        public float MaxStopDistance { get; init; }
    }

    /// <summary>Sınavı bitiren hata sayıları.</summary>
    public sealed class ExamLimits
    {
        public int Red { get; init; }
        public int Yellow { get; init; }
        public int Blue { get; init; }
    }

    public enum ErrorColor
    {
        /// <summary>Renk grubu resmî formdan okunamadı.</summary>
        Unknown,
        Blue,
        Yellow,
        Red
    }

    public sealed class ErrorDefinition
    {
        public string Code { get; init; }
        public ErrorColor Color { get; init; }
        /// <summary>Dil dosyasındaki açıklama anahtarı.</summary>
        public string TextKey { get; init; }
        public ParamStatus Status { get; init; }

        /// <summary>
        /// Yalnız rengi resmî metinde görülen kod sınav hatası sayılır; diğerleri hoca uyarısıdır.
        /// </summary>
        public bool IsExamError => Color != ErrorColor.Unknown &&
                                   (Status == ParamStatus.Dogrulandi || Status == ParamStatus.EskiMetin);
    }

    /// <summary>
    /// Sınav kuralları: eşikler ve hata kodları tek veri dosyasında. Renk grupları Ek-4 formundan;
    /// formda karşılığı olmayan kodlar "bilinmiyor" kalır, tahminle yazılmaz.
    /// </summary>
    public sealed class ExamRules
    {
        public string Id { get; init; }
        public HillStartRules HillStart { get; init; }
        public ParallelParkRules ParallelPark { get; init; }
        public EmergencyStopRules EmergencyStop { get; init; }
        public ExamLimits Limits { get; init; }
        public IReadOnlyList<ErrorDefinition> Errors { get; init; } = Array.Empty<ErrorDefinition>();

        public ErrorDefinition FindError(string code)
        {
            foreach (var error in Errors)
                if (error.Code == code)
                    return error;
            throw new DataException($"{Id}: unknown error code '{code}'.");
        }
        public IReadOnlyList<SourcedParam> Params { get; init; } = Array.Empty<SourcedParam>();
    }
}
