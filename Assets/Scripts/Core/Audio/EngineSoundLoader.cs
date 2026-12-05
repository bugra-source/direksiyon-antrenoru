using Ehliyet.Core.Data;

namespace Ehliyet.Core.Audio
{
    public static class EngineSoundLoader
    {
        public static EngineSoundDefinition Load(string json, string fileLabel = "engine-sound")
        {
            var root = ParamReader.ParseRoot(json, fileLabel);
            var r = new ParamReader();
            var loop = r.Section(root, "loop");
            var play = r.Section(root, "play");
            var bite = r.Section(root, "bite");
            var rough = r.Section(root, "load");
            var starter = r.Section(root, "starter");
            var biteHit = r.Section(root, "biteHit");
            var stall = r.Section(root, "stall");

            float Number(Newtonsoft.Json.Linq.JObject section, string name, string path) =>
                r.Read(section, name, Dimension.Dimensionless, path);

            var def = new EngineSoundDefinition
            {
                BaseSpeed = r.Read(loop, "baseSpeed", Dimension.AngularSpeed, "loop"),
                FiringsPerRev = Number(loop, "firingsPerRev", "loop"),
                Duration = r.Read(loop, "duration", Dimension.Time, "loop"),
                Harmonics = r.ReadTable(loop, "harmonics", Dimension.Dimensionless, Dimension.Dimensionless, "loop"),
                Noise = Number(loop, "noise", "loop"),
                Peak = Number(loop, "peak", "loop"),
                Seed = (int)Number(loop, "seed", "loop"),
                MinPitch = Number(play, "minPitch", "play"),
                MaxPitch = Number(play, "maxPitch", "play"),
                QuietSpeed = r.Read(play, "quietSpeed", Dimension.AngularSpeed, "play"),
                LoudSpeed = r.Read(play, "loudSpeed", Dimension.AngularSpeed, "play"),
                QuietVolume = Number(play, "quietVolume", "play"),
                LoudVolume = Number(play, "loudVolume", "play"),
                StartFade = r.Read(play, "startFade", Dimension.Time, "play"),
                CutFade = r.Read(play, "cutFade", Dimension.Time, "play"),
                BitePitchDip = Number(bite, "pitchDip", "bite"),
                BiteFullEngagement = Number(bite, "fullEngagement", "bite"),
                BiteFadeSpeed = r.Read(bite, "fadeSpeed", Dimension.Speed, "bite"),
                BiteResponse = r.Read(bite, "response", Dimension.Time, "bite"),
                TremoloPeriod = r.Read(rough, "tremoloPeriod", Dimension.Time, "load"),
                TremoloDepth = Number(rough, "tremoloDepth", "load"),
                RoughStartSpeed = r.Read(rough, "roughStartSpeed", Dimension.AngularSpeed, "load"),
                RoughFullSpeed = r.Read(rough, "roughFullSpeed", Dimension.AngularSpeed, "load"),
                WobblePeriod = r.Read(rough, "wobblePeriod", Dimension.Time, "load"),
                WobbleDepth = Number(rough, "wobbleDepth", "load"),
                Starter = new EventSoundDefinition
                {
                    TonePeriod = r.Read(starter, "tonePeriod", Dimension.Time, "starter"),
                    PulsePeriod = r.Read(starter, "pulsePeriod", Dimension.Time, "starter"),
                    Level = Number(starter, "level", "starter"),
                },
                BiteThreshold = Number(biteHit, "threshold", "biteHit"),
                BiteHit = new EventSoundDefinition
                {
                    TonePeriod = r.Read(biteHit, "tonePeriod", Dimension.Time, "biteHit"),
                    Decay = r.Read(biteHit, "decay", Dimension.Time, "biteHit"),
                    Duration = r.Read(biteHit, "duration", Dimension.Time, "biteHit"),
                    Level = Number(biteHit, "level", "biteHit"),
                },
                Stall = new EventSoundDefinition
                {
                    TonePeriod = r.Read(stall, "tonePeriod", Dimension.Time, "stall"),
                    PulsePeriod = r.Read(stall, "pulsePeriod", Dimension.Time, "stall"),
                    Decay = r.Read(stall, "decay", Dimension.Time, "stall"),
                    Duration = r.Read(stall, "duration", Dimension.Time, "stall"),
                    Level = Number(stall, "level", "stall"),
                },
                Params = r.Params,
            };

            Check(def.BaseSpeed > 0f && def.FiringsPerRev > 0f && def.Duration > 0f, fileLabel,
                "loop speed, firings and duration must be > 0");
            Check(def.Harmonics.Length > 0 && def.Noise >= 0f && def.Peak > 0f && def.Peak <= 1f, fileLabel,
                "loop harmonics, noise or peak out of range");
            Check(def.MinPitch > 0f && def.MaxPitch > def.MinPitch && def.MaxPitch <= 3f, fileLabel,
                "pitch range must be within (0, 3]");
            Check(def.LoudSpeed > def.QuietSpeed && def.QuietVolume >= 0f && def.LoudVolume <= 1f &&
                  def.LoudVolume >= def.QuietVolume, fileLabel, "volume values out of range");
            Check(def.StartFade > 0f && def.CutFade > 0f && def.BiteResponse > 0f && def.BiteFullEngagement > 0f &&
                  def.BiteFadeSpeed > 0f && def.BitePitchDip >= 0f && def.BitePitchDip < 1f, fileLabel,
                "fade or bite values out of range");
            Check(def.TremoloPeriod > 0f && def.WobblePeriod > 0f && def.RoughStartSpeed > def.RoughFullSpeed &&
                  def.TremoloDepth >= 0f && def.TremoloDepth < 1f && def.WobbleDepth >= 0f && def.WobbleDepth < 1f &&
                  def.BiteThreshold > 0f && def.BiteThreshold < 1f, fileLabel, "load values out of range");
            Check(def.Starter.TonePeriod > 0f && def.Starter.PulsePeriod > 0f && Level(def.Starter) &&
                  def.BiteHit.TonePeriod > 0f && def.BiteHit.Decay > 0f && def.BiteHit.Duration > 0f &&
                  Level(def.BiteHit) && def.Stall.TonePeriod > 0f && def.Stall.PulsePeriod > 0f &&
                  def.Stall.Decay > 0f && def.Stall.Duration > 0f && Level(def.Stall), fileLabel,
                "event sound values out of range");
            return def;
        }

        private static bool Level(EventSoundDefinition d) => d.Level > 0f && d.Level <= 1f;

        private static void Check(bool ok, string label, string message)
        {
            if (!ok) throw new DataException($"{label}: {message}.");
        }
    }
}
