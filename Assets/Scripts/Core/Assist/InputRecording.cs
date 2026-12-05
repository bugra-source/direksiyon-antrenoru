using System;
using System.Collections.Generic;
using Ehliyet.Core.Data;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Ehliyet.Core.Assist
{
    /// <summary>Aynı komutun art arda sürdüğü adımlar.</summary>
    public sealed class InputSegment
    {
        /// <summary>−1 (tam sol) .. +1 (tam sağ).</summary>
        public float Steer { get; init; }
        /// <summary>−1 (geri) .. 0 (dur) .. +1 (ileri).</summary>
        public float Move { get; init; }
        public int Steps { get; init; }
        /// <summary>Gösterimde bu parça sürerken yazılan metnin anahtarı; yoksa null.</summary>
        public string TextKey { get; init; }
    }

    /// <summary>
    /// Kolay şemadaki sürücü komutlarının (direksiyon + hareket) sabit adımlı kaydı. Core belirlenimci
    /// olduğundan aynı taşıt, yerleşim ve adımla oynatmak aynı yolu verir.
    /// </summary>
    public sealed class InputRecording
    {
        public string VehicleId { get; init; }
        /// <summary>Kaydın sabit adımı (s).</summary>
        public float Step { get; init; }
        public IReadOnlyList<InputSegment> Segments { get; init; } = Array.Empty<InputSegment>();

        public int TotalSteps
        {
            get
            {
                var total = 0;
                foreach (var s in Segments) total += s.Steps;
                return total;
            }
        }

        public string ToJson()
        {
            var segments = new JArray();
            foreach (var s in Segments)
            {
                var item = new JObject { ["steer"] = s.Steer, ["move"] = s.Move, ["steps"] = s.Steps };
                if (s.TextKey != null) item["textKey"] = s.TextKey;
                segments.Add(item);
            }
            return new JObject { ["vehicle"] = VehicleId, ["step"] = Step, ["segments"] = segments }
                .ToString(Formatting.Indented);
        }

        public static InputRecording FromJson(string json, string fileLabel = "recording")
        {
            var root = ParamReader.ParseRoot(json, fileLabel);
            if (!(root["segments"] is JArray array) || array.Count == 0)
                throw new DataException($"{fileLabel}: segments must be a non-empty array.");
            var vehicle = root.Value<string>("vehicle");
            var step = root.Value<float?>("step") ?? 0f;
            if (string.IsNullOrEmpty(vehicle) || step <= 0f)
                throw new DataException($"{fileLabel}: vehicle and a positive step are required.");

            var segments = new List<InputSegment>(array.Count);
            foreach (var token in array)
            {
                var segment = new InputSegment
                {
                    Steer = token.Value<float?>("steer") ?? float.NaN,
                    Move = token.Value<float?>("move") ?? float.NaN,
                    Steps = token.Value<int?>("steps") ?? 0,
                    TextKey = token.Value<string>("textKey"),
                };
                if (segment.Steps <= 0 || !InRange(segment.Steer) || !InRange(segment.Move))
                    throw new DataException($"{fileLabel}: invalid segment {segments.Count}.");
                segments.Add(segment);
            }
            return new InputRecording { VehicleId = vehicle, Step = step, Segments = segments };
        }

        private static bool InRange(float value) => value >= -1f && value <= 1f;
    }

    /// <summary>Her simülasyon adımının komutunu toplar; aynı komutlar tek parçada birleşir.</summary>
    public sealed class InputRecorder
    {
        private readonly List<InputSegment> _segments = new List<InputSegment>();

        /// <summary>Kayıtta hiç hareket komutu var mı.</summary>
        public bool HasMovement { get; private set; }

        public void Clear()
        {
            _segments.Clear();
            HasMovement = false;
        }

        public void Add(float steer, float move)
        {
            HasMovement |= move != 0f;
            var last = _segments.Count - 1;
            if (last >= 0 && _segments[last].Steer == steer && _segments[last].Move == move)
            {
                var s = _segments[last];
                _segments[last] = new InputSegment { Steer = steer, Move = move, Steps = s.Steps + 1 };
                return;
            }
            _segments.Add(new InputSegment { Steer = steer, Move = move, Steps = 1 });
        }

        public InputRecording Build(string vehicleId, float step) =>
            new InputRecording { VehicleId = vehicleId, Step = step, Segments = _segments.ToArray() };
    }

    /// <summary>Kaydı adım adım geri verir.</summary>
    public sealed class InputPlayback
    {
        private readonly InputRecording _recording;
        private int _segment;
        private int _used;

        public InputPlayback(InputRecording recording)
        {
            _recording = recording ?? throw new ArgumentNullException(nameof(recording));
        }

        /// <summary>Sıradaki adımın parçası; kayıt bittiyse false.</summary>
        public bool TryNext(out InputSegment current)
        {
            while (_segment < _recording.Segments.Count)
            {
                current = _recording.Segments[_segment];
                if (_used < current.Steps)
                {
                    _used++;
                    return true;
                }
                _segment++;
                _used = 0;
            }
            current = null;
            return false;
        }
    }
}
