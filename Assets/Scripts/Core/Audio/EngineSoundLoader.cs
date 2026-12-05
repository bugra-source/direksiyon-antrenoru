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
            return def;
        }

        private static void Check(bool ok, string label, string message)
        {
            if (!ok) throw new DataException($"{label}: {message}.");
        }
    }
}
