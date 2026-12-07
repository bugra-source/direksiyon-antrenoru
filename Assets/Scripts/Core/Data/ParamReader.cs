using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Ehliyet.Core.Data
{
    /// <summary>
    /// Künyeli parametre okuyucu. Her yaprak sabit şu biçimdedir:
    /// <code>{ "value": 2.6, "unit": "m", "source": "…", "status": "tahmin" }</code>
    /// Tablo: <code>{ "value": [[1000, 110], …], "unit": ["rpm", "Nm"], … }</code>
    /// Değerler SI'ye çevrilir; okunan her sabitin künyesi <see cref="Params"/>'a eklenir.
    /// DTO yansıması kullanılmaz (IL2CPP kırpmasına dayanıklı).
    /// </summary>
    public sealed class ParamReader
    {
        private readonly List<SourcedParam> _params = new List<SourcedParam>();

        public IReadOnlyList<SourcedParam> Params => _params;

        public static JObject ParseRoot(string json, string fileLabel)
        {
            if (string.IsNullOrWhiteSpace(json))
                throw new DataException($"{fileLabel}: empty JSON.");
            try
            {
                return JObject.Parse(json);
            }
            catch (JsonReaderException e)
            {
                throw new DataException($"{fileLabel}: invalid JSON ({e.Message}).", e);
            }
        }

        public JObject Section(JObject parent, string name, string parentPath = null)
        {
            var path = Join(parentPath, name);
            if (!(parent[name] is JObject obj))
                throw new DataException($"{path}: missing section.");
            return obj;
        }

        public bool HasSection(JObject parent, string name) => parent[name] is JObject;

        /// <summary>Künyesiz düz metin alanı (ör. kimlik, şanzıman tipi).</summary>
        public string ReadString(JObject parent, string name, string parentPath = null)
        {
            var path = Join(parentPath, name);
            var token = parent[name];
            if (token == null || token.Type != JTokenType.String)
                throw new DataException($"{path}: missing string.");
            return (string)token;
        }

        public float Read(JObject parent, string name, Dimension dimension, string parentPath = null)
        {
            var path = Join(parentPath, name);
            var leaf = Leaf(parent, name, path);
            var unit = UnitString(leaf, path);
            var value = Number(leaf["value"], path + ".value");
            var si = UnitTable.ToSi(value, unit, dimension, path);
            Record(leaf, path, unit);
            return si;
        }

        /// <summary>Künyeli evet/hayır değeri (birim "bool").</summary>
        public bool ReadBool(JObject parent, string name, string parentPath = null)
        {
            var path = Join(parentPath, name);
            var leaf = Leaf(parent, name, path);
            var unit = UnitString(leaf, path);
            var token = leaf["value"];
            if (unit != "bool" || token == null || token.Type != JTokenType.Boolean)
                throw new DataException($"{path}: expected boolean value with unit 'bool'.");
            Record(leaf, path, unit);
            return (bool)token;
        }

        /// <summary>Künyeli seçim: verilen metinlerden biri (ör. yön "left" | "right").</summary>
        public string ReadChoice(JObject parent, string name, string[] allowed, string parentPath = null)
        {
            var path = Join(parentPath, name);
            var leaf = Leaf(parent, name, path);
            var unit = UnitString(leaf, path);
            var value = Choice(leaf["value"], allowed, path + ".value");
            Record(leaf, path, unit);
            return value;
        }

        /// <summary>Künyeli seçim listesi: boş olamaz, tekrar edemez.</summary>
        public string[] ReadChoiceList(JObject parent, string name, string[] allowed, string parentPath = null)
        {
            var path = Join(parentPath, name);
            var leaf = Leaf(parent, name, path);
            var unit = UnitString(leaf, path);
            if (!(leaf["value"] is JArray arr) || arr.Count == 0)
                throw new DataException($"{path}.value: expected non-empty array.");
            var result = new string[arr.Count];
            for (int i = 0; i < arr.Count; i++)
            {
                result[i] = Choice(arr[i], allowed, $"{path}.value[{i}]");
                if (System.Array.IndexOf(result, result[i]) != i)
                    throw new DataException($"{path}.value[{i}]: '{result[i]}' is listed twice.");
            }
            Record(leaf, path, unit);
            return result;
        }

        private static string Choice(JToken token, string[] allowed, string path)
        {
            if (token == null || token.Type != JTokenType.String ||
                System.Array.IndexOf(allowed, (string)token) < 0)
                throw new DataException($"{path}: must be one of {string.Join(" | ", allowed)}.");
            return (string)token;
        }

        public float[] ReadArray(JObject parent, string name, Dimension dimension, string parentPath = null)
        {
            var path = Join(parentPath, name);
            var leaf = Leaf(parent, name, path);
            var unit = UnitString(leaf, path);
            if (!(leaf["value"] is JArray arr) || arr.Count == 0)
                throw new DataException($"{path}.value: expected non-empty array.");
            var result = new float[arr.Count];
            for (int i = 0; i < arr.Count; i++)
                result[i] = UnitTable.ToSi(Number(arr[i], $"{path}.value[{i}]"), unit, dimension, path);
            Record(leaf, path, unit);
            return result;
        }

        /// <summary>İki sütunlu tablo; her sütunun birimi ayrı.</summary>
        public (float x, float y)[] ReadTable(JObject parent, string name, Dimension xDim, Dimension yDim,
            string parentPath = null)
        {
            var path = Join(parentPath, name);
            var leaf = Leaf(parent, name, path);
            if (!(leaf["unit"] is JArray units) || units.Count != 2 ||
                units[0].Type != JTokenType.String || units[1].Type != JTokenType.String)
                throw new DataException($"{path}.unit: expected [xUnit, yUnit].");
            var xUnit = (string)units[0];
            var yUnit = (string)units[1];
            if (!(leaf["value"] is JArray rows) || rows.Count == 0)
                throw new DataException($"{path}.value: expected non-empty array of [x, y].");
            var result = new (float, float)[rows.Count];
            for (int i = 0; i < rows.Count; i++)
            {
                var rowPath = $"{path}.value[{i}]";
                if (!(rows[i] is JArray row) || row.Count != 2)
                    throw new DataException($"{rowPath}: expected [x, y].");
                result[i] = (UnitTable.ToSi(Number(row[0], rowPath), xUnit, xDim, path),
                             UnitTable.ToSi(Number(row[1], rowPath), yUnit, yDim, path));
            }
            Record(leaf, path, xUnit + "," + yUnit);
            return result;
        }

        private static JObject Leaf(JObject parent, string name, string path)
        {
            if (!(parent[name] is JObject leaf))
                throw new DataException($"{path}: missing parameter.");
            return leaf;
        }

        private static string UnitString(JObject leaf, string path)
        {
            var token = leaf["unit"];
            if (token == null || token.Type != JTokenType.String)
                throw new DataException($"{path}.unit: missing.");
            return (string)token;
        }

        private static float Number(JToken token, string path)
        {
            if (token == null || (token.Type != JTokenType.Float && token.Type != JTokenType.Integer))
                throw new DataException($"{path}: expected number.");
            return (float)token;
        }

        private void Record(JObject leaf, string path, string unit)
        {
            var sourceToken = leaf["source"];
            if (sourceToken == null || sourceToken.Type != JTokenType.String ||
                string.IsNullOrWhiteSpace((string)sourceToken))
                throw new DataException($"{path}.source: missing.");
            var statusToken = leaf["status"];
            if (statusToken == null || statusToken.Type != JTokenType.String ||
                !ParamStatusParser.TryParse((string)statusToken, out var status))
                throw new DataException($"{path}.status: must be dogrulandi | eski_metin | dogrulanamadi | tahmin.");
            _params.Add(new SourcedParam(path, unit, (string)sourceToken, status));
        }

        private static string Join(string parentPath, string name) =>
            string.IsNullOrEmpty(parentPath) ? name : parentPath + "." + name;
    }
}
