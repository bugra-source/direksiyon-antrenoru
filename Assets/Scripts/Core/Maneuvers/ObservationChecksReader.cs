using Ehliyet.Core.Data;
using Ehliyet.Core.Exam;
using Ehliyet.Core.Vehicles;
using Newtonsoft.Json.Linq;

namespace Ehliyet.Core.Maneuvers
{
    /// <summary>Manevra verisindeki <c>checks</c> bölümünün ortak okuyucusu: sinyal yönü, aynalar, omuz.</summary>
    internal static class ObservationChecksReader
    {
        private const string Path = "checks";
        private static readonly string[] Sides = { "left", "right" };
        private static readonly string[] MirrorNames = { "left", "interior", "right" };

        public static SignalSide Signal(ParamReader r, JObject checks, string name) =>
            r.ReadChoice(checks, name, Sides, Path) == "left" ? SignalSide.Left : SignalSide.Right;

        public static Glance[] Mirrors(ParamReader r, JObject checks, string name)
        {
            var mirrors = r.ReadChoiceList(checks, name, MirrorNames, Path);
            var glances = new Glance[mirrors.Length];
            for (var i = 0; i < mirrors.Length; i++)
                glances[i] = mirrors[i] == "left" ? Glance.LeftMirror
                    : mirrors[i] == "right" ? Glance.RightMirror : Glance.InteriorMirror;
            return glances;
        }

        public static Glance Shoulder(ParamReader r, JObject checks, string name) =>
            r.ReadChoice(checks, name, Sides, Path) == "left" ? Glance.LeftShoulder : Glance.RightShoulder;
    }
}
