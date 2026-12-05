using System.Linq;
using Ehliyet.Core.Common;
using Ehliyet.Core.Vehicles;
using Ehliyet.Core.World;
using Ehliyet.Game.Cameras;
using Ehliyet.Game.Simulation;
using UnityEngine;

namespace Ehliyet.Game.Views
{
    /// <summary>
    /// Sade araç modeli: gövde, üst kabin, dört teker. Ölçüler taşıt verisinden.
    /// Kök = arka dingil ortası; yerel +z ileri. Kaldırım temasında zemine kırmızı çerçeve çizer.
    /// </summary>
    public sealed class CarView : MonoBehaviour
    {
        [SerializeField] private SimulationRunner runner;

        [Header("Şekil prefab'ları")]
        [SerializeField] private Renderer cubePrefab;
        [SerializeField] private Renderer cylinderPrefab;

        [Header("Materyaller")]
        [SerializeField] private Material bodyMaterial;
        [SerializeField] private Material cabinMaterial;
        [SerializeField] private Material windshieldMaterial;
        [SerializeField] private Material wheelMaterial;
        [SerializeField] private Material contactMaterial;

        [Header("Görsel oranlar (yalnız çizim; fiziği etkilemez)")]
        [SerializeField, Range(0.3f, 0.9f)] private float bodyTopFraction = 0.62f;
        [SerializeField, Range(0.2f, 0.7f)] private float cabinLengthFraction = 0.45f;
        [SerializeField, Range(0.6f, 1f)] private float cabinWidthFraction = 0.86f;
        [Tooltip("Yalnız yandan görünümde: teker tam görünsün diye yana taşırma (m). Üstten görünümde kullanılmaz.")]
        [SerializeField] private float wheelOutset = 0.08f;
        [SerializeField] private float contactFrameThickness = 0.12f;

        // İz, sallanan gövdenin de üstünde kalsın (ortografik üstten bakışta yükseklik görünmez).
        private const float TyreMarkClearance = 0.2f;

        private Transform _frontLeft;
        private Transform _frontRight;
        private Transform _shell;
        private GameObject _contactFrame;

        private void Start()
        {
            var body = runner.Vehicle.Body;
            var radius = body.WheelRadius;
            var bodyBottom = radius;
            var bodyTop = body.Height * bodyTopFraction;
            var centerZ = body.Length * 0.5f - body.RearOverhang;

            // Gövde parçaları tekerlerden ayrı: ivmeyle kendi ortası etrafında sallanır.
            _shell = new GameObject("Shell").transform;
            _shell.SetParent(transform, false);
            _shell.localPosition = new Vector3(0f, bodyBottom, centerZ);

            ShapeFactory.Box(cubePrefab, _shell, "Body", bodyMaterial,
                new Vector3(0f, (bodyTop - bodyBottom) * 0.5f, 0f),
                new Vector3(body.Width, bodyTop - bodyBottom, body.Length));

            var cabinLength = body.Length * cabinLengthFraction;
            var cabinCenterZ = centerZ - body.Length * 0.06f;
            ShapeFactory.Box(cubePrefab, _shell, "Cabin", cabinMaterial,
                new Vector3(0f, (bodyTop + body.Height) * 0.5f - bodyBottom, cabinCenterZ - centerZ),
                new Vector3(body.Width * cabinWidthFraction, body.Height - bodyTop, cabinLength));

            // Ön cam şeridi: aracın hangi yöne baktığı üstten belli olsun.
            ShapeFactory.Box(cubePrefab, _shell, "Windshield", windshieldMaterial,
                new Vector3(0f, body.Height + 0.01f - bodyBottom, cabinCenterZ + cabinLength * 0.38f - centerZ),
                new Vector3(body.Width * cabinWidthFraction * 0.95f, 0.02f, cabinLength * 0.2f));

            // Üstten bakışta tekerler Core'daki çarpışma izinin tam yerinde çizilir (VehicleGeometry.Wheels).
            // Yandan bakışta yana konum görünmez; teker gövdenin önünde kalsın diye dışarı alınır.
            var half = runner.Scene.ShowTyreMarks
                ? body.TrackWidth * 0.5f
                : body.Width * 0.5f - body.TyreWidth * 0.5f + wheelOutset;
            _frontLeft = CreateWheel("WheelFrontLeft", new Vector3(-half, radius, body.Wheelbase), body);
            _frontRight = CreateWheel("WheelFrontRight", new Vector3(half, radius, body.Wheelbase), body);
            CreateWheel("WheelRearLeft", new Vector3(-half, radius, 0f), body);
            CreateWheel("WheelRearRight", new Vector3(half, radius, 0f), body);

            _contactFrame = CreateContactFrame(body.Width, body.Length, centerZ);
            CameraLayers.Assign(gameObject, CameraLayers.OwnCarExterior); // kabin kamerası dış gövdeyi görmez
            Apply();
        }

        private Transform CreateWheel(string wheelName, Vector3 position, BodyDefinition vehicle)
        {
            var radius = vehicle.WheelRadius;
            var pivot = new GameObject(wheelName).transform;
            pivot.SetParent(transform, false);
            pivot.localPosition = position;
            var wheel = ShapeFactory.Create(cylinderPrefab, pivot, "Tyre", wheelMaterial);
            wheel.transform.localRotation = Quaternion.Euler(0f, 0f, 90f); // silindir ekseni yana
            wheel.transform.localScale = new Vector3(radius * 2f, vehicle.TyreWidth * 0.5f, radius * 2f);

            // Teker gövdenin altında kalır; üstten görünsün diye aynı ölçüde iz gövdenin üstüne çizilir.
            if (runner.Scene.ShowTyreMarks)
                ShapeFactory.Box(cubePrefab, pivot, "TyreMark", wheelMaterial,
                    new Vector3(0f, vehicle.Height + TyreMarkClearance - radius, 0f),
                    new Vector3(vehicle.TyreWidth, 0.02f, radius * 2f));
            return pivot;
        }

        private GameObject CreateContactFrame(float width, float length, float centerZ)
        {
            var frame = new GameObject("ContactFrame");
            frame.transform.SetParent(transform, false);
            var t = contactFrameThickness;
            var y = runner.Scene.ContactFrameHeight + t; // kaldırımın üstünde kalsın
            ShapeFactory.Box(cubePrefab, frame.transform, "Left", contactMaterial,
                new Vector3(-width * 0.5f - t, y, centerZ), new Vector3(t, t, length + 4f * t));
            ShapeFactory.Box(cubePrefab, frame.transform, "Right", contactMaterial,
                new Vector3(width * 0.5f + t, y, centerZ), new Vector3(t, t, length + 4f * t));
            ShapeFactory.Box(cubePrefab, frame.transform, "Front", contactMaterial,
                new Vector3(0f, y, centerZ + length * 0.5f + t), new Vector3(width + 3f * t, t, t));
            ShapeFactory.Box(cubePrefab, frame.transform, "Rear", contactMaterial,
                new Vector3(0f, y, centerZ - length * 0.5f - t), new Vector3(width + 3f * t, t, t));
            frame.SetActive(false);
            return frame;
        }

        private void LateUpdate() => Apply();

        private void Apply()
        {
            runner.Scene.PlaceVehicle(runner.RenderPose, out var position, out var rotation);
            transform.SetPositionAndRotation(position, rotation);

            // Teker açısı: δ > 0 sağa = Unity'de pozitif yaw.
            var steer = Quaternion.Euler(0f, Units.RadToDeg(runner.Car.State.WheelAngle), 0f);
            _frontLeft.localRotation = steer;
            _frontRight.localRotation = steer;

            // Burun yukarı = yerel x ekseninde negatif dönüş.
            _shell.localRotation = Quaternion.Euler(-Units.RadToDeg(runner.BodyPitch), 0f, 0f);

            var curbContact = runner.World.CurrentContacts.Any(o => o.Kind == ObstacleKind.Curb);
            if (_contactFrame.activeSelf != curbContact)
                _contactFrame.SetActive(curbContact);
        }
    }
}
