using System.Collections.Generic;
using Ehliyet.Core.Data;
using Newtonsoft.Json.Linq;

namespace Ehliyet.Core.Countries
{
    /// <summary>country.json → <see cref="ManeuverCatalog"/>. Şimdilik yalnız kimlik ve manevra listesi.</summary>
    public static class ManeuverCatalogLoader
    {
        public static ManeuverCatalog Load(string json, string fileLabel = "country")
        {
            var root = ParamReader.ParseRoot(json, fileLabel);
            if (!(root["maneuvers"] is JArray array) || array.Count == 0)
                throw new DataException($"{fileLabel}: maneuvers must be a non-empty array.");

            var entries = new List<ManeuverEntry>();
            var ids = new HashSet<string>();
            for (var i = 0; i < array.Count; i++)
            {
                var path = $"{fileLabel}.maneuvers[{i}]";
                if (!(array[i] is JObject m))
                    throw new DataException($"{path}: expected object.");
                var entry = new ManeuverEntry
                {
                    Id = Text(m, "id", path),
                    NameKey = Text(m, "nameKey", path),
                    SceneName = Text(m, "scene", path),
                };
                if (!ids.Add(entry.Id))
                    throw new DataException($"{path}.id: '{entry.Id}' is used twice.");
                entries.Add(entry);
            }
            return new ManeuverCatalog(Text(root, "id", fileLabel), entries);
        }

        private static string Text(JObject o, string name, string path)
        {
            var token = o[name];
            if (token == null || token.Type != JTokenType.String || string.IsNullOrWhiteSpace((string)token))
                throw new DataException($"{path}.{name}: missing text.");
            return (string)token;
        }
    }
}
