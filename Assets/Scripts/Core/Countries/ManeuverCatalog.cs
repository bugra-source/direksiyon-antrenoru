using System.Collections.Generic;
using Ehliyet.Core.Data;

namespace Ehliyet.Core.Countries
{
    /// <summary>Menüdeki bir manevra: kimlik, ad anahtarı ve açılacak sahne.</summary>
    public sealed class ManeuverEntry
    {
        public string Id { get; init; }
        public string NameKey { get; init; }
        public string SceneName { get; init; }
    }

    /// <summary>Ülke paketindeki manevra listesi (country.json), menü sırasıyla.</summary>
    public sealed class ManeuverCatalog
    {
        public ManeuverCatalog(string countryId, IReadOnlyList<ManeuverEntry> maneuvers)
        {
            CountryId = countryId;
            Maneuvers = maneuvers;
        }

        public string CountryId { get; }
        public IReadOnlyList<ManeuverEntry> Maneuvers { get; }

        public ManeuverEntry Find(string id)
        {
            foreach (var entry in Maneuvers)
                if (entry.Id == id)
                    return entry;
            throw new DataException($"country: unknown maneuver '{id}'.");
        }
    }
}
