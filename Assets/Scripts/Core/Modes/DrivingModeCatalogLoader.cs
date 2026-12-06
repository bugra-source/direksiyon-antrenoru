using System.Collections.Generic;
using Ehliyet.Core.Data;
using Newtonsoft.Json.Linq;

namespace Ehliyet.Core.Modes
{
    /// <summary>
    /// modes.json → <see cref="DrivingModeCatalog"/>. Dosya resmî kural ya da sayısal sabit taşımaz,
    /// yalnız ürün ayarları (açık/kapalı) içerir; bu yüzden künyeli (source/status) yaprak yok.
    /// </summary>
    public static class DrivingModeCatalogLoader
    {
        public static DrivingModeCatalog Load(string json, string fileLabel = "modes")
        {
            var root = ParamReader.ParseRoot(json, fileLabel);
            if (!(root["modes"] is JArray array) || array.Count == 0)
                throw new DataException($"{fileLabel}: modes must be a non-empty array.");

            var modes = new List<DrivingMode>();
            var ids = new HashSet<string>();
            var recommended = 0;
            for (var i = 0; i < array.Count; i++)
            {
                var path = $"{fileLabel}.modes[{i}]";
                if (!(array[i] is JObject m))
                    throw new DataException($"{path}: expected object.");

                var mode = new DrivingMode
                {
                    Id = Text(m, "id", path),
                    NameKey = Text(m, "nameKey", path),
                    DescriptionKey = Text(m, "descriptionKey", path),
                    StartView = View(Text(m, "startView", path), path),
                    ViewLocked = Flag(m, "viewLocked", path),
                    ShowCoaching = Flag(m, "showCoaching", path),
                    UseExamWaitTime = Flag(m, "useExamWaitTime", path),
                    AllowSkipWait = Flag(m, "allowSkipWait", path),
                    SkipWaitFromStart = Flag(m, "skipWaitFromStart", path),
                    ShowExamResult = Flag(m, "showExamResult", path),
                    Recommended = Flag(m, "recommended", path),
                    Locked = Flag(m, "locked", path),
                };
                if (!ids.Add(mode.Id))
                    throw new DataException($"{path}.id: '{mode.Id}' is used twice.");
                if (mode.ViewLocked && mode.StartView != StartView.Cabin)
                    throw new DataException($"{path}: viewLocked needs startView 'cabin'.");
                if (mode.SkipWaitFromStart && !mode.AllowSkipWait)
                    throw new DataException($"{path}: skipWaitFromStart needs allowSkipWait.");
                if (mode.Recommended) recommended++;
                modes.Add(mode);
            }
            if (recommended > 1)
                throw new DataException($"{fileLabel}: at most one mode can be recommended.");

            var defaultId = Text(root, "default", fileLabel);
            var catalog = new DrivingModeCatalog(modes, defaultId);
            if (catalog.Default.Locked)
                throw new DataException($"{fileLabel}.default: '{defaultId}' is locked.");
            return catalog;
        }

        private static string Text(JObject o, string name, string path)
        {
            var token = o[name];
            if (token == null || token.Type != JTokenType.String || string.IsNullOrWhiteSpace((string)token))
                throw new DataException($"{path}.{name}: missing text.");
            return (string)token;
        }

        private static bool Flag(JObject o, string name, string path)
        {
            var token = o[name];
            if (token == null || token.Type != JTokenType.Boolean)
                throw new DataException($"{path}.{name}: expected true or false.");
            return (bool)token;
        }

        private static StartView View(string text, string path)
        {
            switch (text)
            {
                case "top": return StartView.TopDown;
                case "cabin": return StartView.Cabin;
                default: throw new DataException($"{path}.startView: must be top | cabin, not '{text}'.");
            }
        }
    }
}
