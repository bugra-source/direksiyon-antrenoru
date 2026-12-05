using System;
using System.Collections.Generic;
using System.Globalization;
using Ehliyet.Core.Data;
using Newtonsoft.Json.Linq;

namespace Ehliyet.Core.Localization
{
    /// <summary>
    /// Düz JSON sözlüğü: { "culture": "tr-TR", "strings": { "key": "metin" } }.
    /// Eksik anahtar "[key]" döner (ekranda hemen fark edilir, çökmez).
    /// </summary>
    public sealed class JsonLocalizer : ILocalizer
    {
        private readonly Dictionary<string, string> _strings;
        private readonly CultureInfo _culture;

        private JsonLocalizer(Dictionary<string, string> strings, CultureInfo culture)
        {
            _strings = strings;
            _culture = culture;
        }

        public IReadOnlyCollection<string> Keys => _strings.Keys;

        public static JsonLocalizer Load(string json, string fileLabel = "localization")
        {
            var root = ParamReader.ParseRoot(json, fileLabel);
            if (!(root["culture"] is JValue cultureToken) || cultureToken.Type != JTokenType.String)
                throw new DataException($"{fileLabel}: missing culture.");
            if (!(root["strings"] is JObject strings))
                throw new DataException($"{fileLabel}: missing strings object.");

            CultureInfo culture;
            try
            {
                culture = CultureInfo.GetCultureInfo((string)cultureToken);
            }
            catch (CultureNotFoundException e)
            {
                throw new DataException($"{fileLabel}: unknown culture '{(string)cultureToken}'.", e);
            }

            var map = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var property in strings.Properties())
            {
                if (property.Value.Type != JTokenType.String)
                    throw new DataException($"{fileLabel}: value of '{property.Name}' must be a string.");
                map[property.Name] = (string)property.Value;
            }
            return new JsonLocalizer(map, culture);
        }

        public string Get(string key) =>
            key != null && _strings.TryGetValue(key, out var text) ? text : $"[{key}]";

        public string Format(string key, params object[] args) =>
            _strings.TryGetValue(key, out var text) ? string.Format(_culture, text, args) : $"[{key}]";
    }
}
