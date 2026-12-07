using System;
using System.Collections.Generic;
using Ehliyet.Core.Exam;
using Ehliyet.Core.Vehicles;

namespace Ehliyet.Core.Maneuvers
{
    /// <summary>Bir anda aranan kontroller ve eksikse yazılacak kural kodları.</summary>
    public sealed class ObservationRequirement
    {
        /// <summary>O anda açık olması gereken sinyal; None ise sinyal aranmaz.</summary>
        public SignalSide Signal { get; init; }
        public string SignalCode { get; init; }

        /// <summary>Hepsine bakılmış olmalı; boşsa ayna aranmaz.</summary>
        public IReadOnlyList<Glance> Mirrors { get; init; } = Array.Empty<Glance>();
        public string MirrorsCode { get; init; }

        public Glance? Shoulder { get; init; }
        public string ShoulderCode { get; init; }
    }

    public static class ObservationCheck
    {
        /// <param name="mark">Bakışlar bu yer iminden beri sayılır; sinyal şu anki durumdur.</param>
        public static void Missing(ObservationRequirement requirement, ObservationLog log, int mark,
            ICollection<string> missing)
        {
            if (requirement.Signal != SignalSide.None && log.Signal != requirement.Signal)
                missing.Add(requirement.SignalCode);

            foreach (var mirror in requirement.Mirrors)
            {
                if (log.GlancedSince(mirror, mark)) continue;
                missing.Add(requirement.MirrorsCode);
                break;
            }

            if (requirement.Shoulder.HasValue && !log.GlancedSince(requirement.Shoulder.Value, mark))
                missing.Add(requirement.ShoulderCode);
        }
    }
}
