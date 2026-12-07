using System;
using System.Collections.Generic;
using Ehliyet.Core.Data;
using Ehliyet.Core.Exam;
using Ehliyet.Core.Vehicles;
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
        /// <summary>Yokuş: debriyaj kaydırıcısı, 0 pedal basılı .. 1 bırakılmış.</summary>
        public float Clutch { get; init; }
        /// <summary>Yokuş: gaz kaydırıcısı 0..1.</summary>
        public float Gas { get; init; }
        /// <summary>Yokuş: fren düğmesi basılı.</summary>
        public bool Brake { get; init; }
        /// <summary>Parçanın ilk bu kadar adımında değerler önceki parçadan buraya doğrusal geçer.</summary>
        public int RampSteps { get; init; }
        public int Steps { get; init; }
        /// <summary>Gösterimde bu parça sürerken yazılan metnin anahtarı; yoksa null.</summary>
        public string TextKey { get; init; }

        // Tek seferlik olaylar: parçanın ilk adımında bir kez uygulanır (InputPlayback.IsSegmentStart).
        /// <summary>Sinyal kolu bu konuma getirilir (None = kapat); yoksa dokunulmaz.</summary>
        public SignalSide? Signal { get; init; }
        /// <summary>Kontrol bakışı; parça sürdükçe görselde de o yöne bakılır.</summary>
        public Glance? Glance { get; init; }
        /// <summary>Park: "Bitirdim".</summary>
        public bool Finish { get; init; }
    }

    /// <summary>
    /// Kolay şemalardaki sürücü komutlarının (park: direksiyon + hareket; yokuş: debriyaj + gaz + fren)
    /// ve gösterimdeki sinyal, bakış, "bitirdim" olaylarının sabit adımlı kaydı. Core belirlenimci
    /// olduğundan aynı taşıt, yerleşim ve adımla oynatmak aynı yolu verir.
    /// </summary>
    public sealed class InputRecording
    {
        private const string FinishAction = "finish";
        // JSON adları; sıra enum değerleriyle aynı.
        private static readonly string[] SignalNames = { "off", "left", "right" };
        private static readonly string[] GlanceNames =
            { "left_mirror", "interior_mirror", "right_mirror", "left_shoulder", "right_shoulder" };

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
                if (s.Clutch != 0f) item["clutch"] = s.Clutch;
                if (s.Gas != 0f) item["gas"] = s.Gas;
                if (s.Brake) item["brake"] = true;
                if (s.RampSteps != 0) item["rampSteps"] = s.RampSteps;
                if (s.TextKey != null) item["textKey"] = s.TextKey;
                if (s.Signal != null) item["signal"] = SignalNames[(int)s.Signal.Value];
                if (s.Glance != null) item["glance"] = GlanceNames[(int)s.Glance.Value];
                if (s.Finish) item["action"] = FinishAction;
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
                var label = $"{fileLabel}: segment {segments.Count}";
                var action = token.Value<string>("action");
                if (action != null && action != FinishAction)
                    throw new DataException($"{label}: unknown action '{action}'.");
                var signal = IndexOf(SignalNames, token.Value<string>("signal"), label);
                var glance = IndexOf(GlanceNames, token.Value<string>("glance"), label);
                var segment = new InputSegment
                {
                    // Şemaya ait olmayan alanlar yazılmaz; yoksa 0.
                    Steer = token.Value<float?>("steer") ?? 0f,
                    Move = token.Value<float?>("move") ?? 0f,
                    Clutch = token.Value<float?>("clutch") ?? 0f,
                    Gas = token.Value<float?>("gas") ?? 0f,
                    Brake = token.Value<bool?>("brake") ?? false,
                    RampSteps = token.Value<int?>("rampSteps") ?? 0,
                    Steps = token.Value<int?>("steps") ?? 0,
                    TextKey = token.Value<string>("textKey"),
                    Signal = signal == null ? (SignalSide?)null : (SignalSide)signal.Value,
                    Glance = glance == null ? (Glance?)null : (Glance)glance.Value,
                    Finish = action != null,
                };
                if (segment.Steps <= 0 || segment.RampSteps < 0 || segment.RampSteps > segment.Steps ||
                    !InRange(segment.Steer) || !InRange(segment.Move) ||
                    !InRange(segment.Clutch) || !InRange(segment.Gas))
                    throw new DataException($"{fileLabel}: invalid segment {segments.Count}.");
                segments.Add(segment);
            }
            return new InputRecording { VehicleId = vehicle, Step = step, Segments = segments };
        }

        private static bool InRange(float value) => value >= -1f && value <= 1f;

        private static int? IndexOf(string[] names, string name, string label)
        {
            if (name == null) return null;
            var index = Array.IndexOf(names, name);
            if (index < 0) throw new DataException($"{label}: unknown value '{name}'.");
            return index;
        }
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
        private InputSegment _previous = new InputSegment();

        public InputPlayback(InputRecording recording)
        {
            _recording = recording ?? throw new ArgumentNullException(nameof(recording));
        }

        /// <summary>Son verilen adım bir parçanın ilk adımı: tek seferlik olayları şimdi uygulanır.</summary>
        public bool IsSegmentStart { get; private set; }

        /// <summary>Sıradaki adımın komutu (geçişteyse ara değer); kayıt bittiyse false.</summary>
        public bool TryNext(out InputSegment current)
        {
            while (_segment < _recording.Segments.Count)
            {
                current = _recording.Segments[_segment];
                if (_used < current.Steps)
                {
                    IsSegmentStart = _used == 0;
                    _used++;
                    if (_used < current.RampSteps) current = Blend(_previous, current, (float)_used / current.RampSteps);
                    return true;
                }
                _previous = current;
                _segment++;
                _used = 0;
            }
            current = null;
            IsSegmentStart = false;
            return false;
        }

        private static InputSegment Blend(InputSegment from, InputSegment to, float t) => new InputSegment
        {
            Steer = from.Steer + (to.Steer - from.Steer) * t,
            Move = from.Move + (to.Move - from.Move) * t,
            Clutch = from.Clutch + (to.Clutch - from.Clutch) * t,
            Gas = from.Gas + (to.Gas - from.Gas) * t,
            Brake = to.Brake,
            Steps = 1,
            TextKey = to.TextKey,
            Signal = to.Signal,
            Glance = to.Glance,
            Finish = to.Finish,
        };
    }
}
