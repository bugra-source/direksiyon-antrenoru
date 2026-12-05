using System.IO;
using Ehliyet.Core.Vehicles;

namespace Ehliyet.Core.Tests
{
    /// <summary>Gerçek veri dosyalarını okur. Edit Mode testlerinde çalışma dizini proje köküdür.</summary>
    public static class TestData
    {
        public const string VehiclesDir = "Assets/Data/Countries/TR/vehicles";

        public static string ReadVehicleJson(string id) => File.ReadAllText(Path.Combine(VehiclesDir, id + ".json"));

        public static VehicleDefinition LoadVehicle(string id) =>
            VehicleDefinitionLoader.Load(ReadVehicleJson(id), id + ".json");

        public static string ReadManeuverJson(string id) =>
            File.ReadAllText(Path.Combine("Assets/Data/Countries/TR/maneuvers", id + ".json"));
    }
}
