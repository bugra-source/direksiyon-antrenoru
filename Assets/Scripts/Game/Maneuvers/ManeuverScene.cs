using System.Collections.Generic;
using Ehliyet.Core.Assist;
using Ehliyet.Core.Maneuvers;
using Ehliyet.Core.Vehicles;
using Ehliyet.Core.World;
using Ehliyet.Game.Cameras;
using Ehliyet.Game.Common;
using Ehliyet.Game.Settings;
using UnityEngine;

namespace Ehliyet.Game.Maneuvers
{
    /// <summary>
    /// Bir manevra sahnesinin simülasyon döngüsüne verdikleri: veri, yol, engeller, kolay kontrol
    /// yardımcısı, adım kancası, kamera ve aracın 3B yerleşimi. Döngü manevradan habersizdir.
    /// </summary>
    public abstract class ManeuverScene : MonoBehaviour
    {
        [SerializeField] private TextAsset maneuverJson;

        public ManeuverDefinition Definition { get; private set; }
        public VehiclePose StartPose { get; protected set; }
        /// <summary>Üstten bakışta görülmesi gereken alanın sol-alt köşesi (Core düzlemi).</summary>
        public System.Numerics.Vector2 ViewMin { get; protected set; }
        public System.Numerics.Vector2 ViewMax { get; protected set; }

        /// <summary>Kolay şemanın arka planda sürdüğü aktarma tipi.</summary>
        public abstract TransmissionType AssistTransmission { get; }

        public virtual IRoadGrade Road => FlatRoad.Instance;

        /// <summary>Temas çerçevesinin zeminden yüksekliği (kaldırımın üstünde görünsün).</summary>
        public virtual float ContactFrameHeight => 0f;

        /// <summary>Manevra verisini okur; diğer her şeyden önce çağrılır.</summary>
        public ManeuverDefinition Load() => Definition = LoadDefinition(maneuverJson.text, maneuverJson.name);

        protected abstract ManeuverDefinition LoadDefinition(string json, string label);

        /// <summary>Taşıt ölçülerine göre yerleşimi kurar; çarpışma engellerini döndürür.</summary>
        public abstract IReadOnlyList<Obstacle> Build(BodyDefinition body);

        public abstract IDriveAssist CreateAssist();

        public abstract ICameraMode CreateCameraMode(CameraSettings settings);

        /// <summary>Araç başlangıca döndürüldüğünde.</summary>
        public virtual void OnReset()
        {
        }

        /// <summary>Her sabit simülasyon adımından sonra (kural takibi için).</summary>
        public virtual void OnStep(float dt, in VehicleState state, in DriverInputs inputs)
        {
        }

        /// <summary>Core'daki 2B konumun sahnedeki karşılığı; eğimli sahne yükseklik ve yunuslama ekler.</summary>
        public virtual void PlaceVehicle(in VehiclePose pose, out Vector3 position, out Quaternion rotation)
        {
            position = CoreToUnity.Position(pose.RearAxle);
            rotation = CoreToUnity.Yaw(pose.Heading);
        }
    }
}
