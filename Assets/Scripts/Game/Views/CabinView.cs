using Ehliyet.Game.Cameras;
using Ehliyet.Game.Common;
using Ehliyet.Game.Simulation;
using UnityEngine;

namespace Ehliyet.Game.Views
{
    /// <summary>
    /// Sade kabin: kaput, torpido, direkler, kapılar, arka raf ve direksiyon simidi. Ölçüler gövde ve
    /// göz noktasından; yalnız çizim, çarpışmayla ilgisi yok.
    /// </summary>
    public sealed class CabinView : MonoBehaviour
    {
        [SerializeField] private SimulationRunner runner;

        [Header("Şekil prefab'ı")]
        [SerializeField] private Renderer cubePrefab;

        [Header("Materyaller")]
        [SerializeField] private Material paintMaterial;
        [SerializeField] private Material trimMaterial;
        [SerializeField] private Material trimLightMaterial;
        [SerializeField] private Material wheelMaterial;

        [Header("Direksiyon simidi (yalnız çizim)")]
        [SerializeField] private float steeringRadius = 0.18f;
        [SerializeField] private float steeringThickness = 0.03f;
        [SerializeField] private float steeringTilt = 25f;
        [SerializeField] private int steeringSegments = 20;

        private Transform _steering;

        private void Start()
        {
            if (runner.Vehicle.Cabin == null) return;
            Build();
            CameraLayers.Assign(gameObject, CameraLayers.CabinInterior);
            Apply();
        }

        private void LateUpdate() => Apply();

        private void Apply()
        {
            var frame = BodyFrame.Create(runner.Scene, runner.RenderPose, runner.BodyPitch, runner.Vehicle.Body);
            transform.SetPositionAndRotation(frame.ToWorld(Vector3.zero), frame.Rotation);
            if (_steering == null) return;
            var turns = runner.Car.State.WheelAngle / runner.Vehicle.Steering.MaxWheelAngle *
                        runner.Vehicle.Cabin.SteeringWheelLockTurns;
            // Sağa kırınca sürücüye göre saat yönünde.
            _steering.localRotation = Quaternion.Euler(steeringTilt, 0f, 0f) *
                                      Quaternion.Euler(0f, 0f, -turns * 360f);
        }

        private void Build()
        {
            var body = runner.Vehicle.Body;
            var eye = runner.Vehicle.Cabin.Eye;

            var side = body.Width * 0.5f;
            var cowlZ = eye.Forward + 0.85f;          // ön camın alt kenarı
            var cowlY = eye.Height - 0.22f;           // bel çizgisi
            var noseZ = body.Wheelbase + body.FrontOverhang;
            var roofY = body.Height - 0.05f;
            var frontRoofZ = eye.Forward + 0.55f;
            var rearZ = eye.Forward - 1.35f;          // arka rafın ön kenarı
            var tailZ = -body.RearOverhang;

            // Ön: kaput (burna doğru alçalır) ve torpido.
            Beam("Hood", paintMaterial, new Vector3(0f, cowlY - 0.02f, cowlZ),
                new Vector3(0f, cowlY - 0.2f, noseZ), body.Width - 0.08f, 0.04f);
            Box("Dashboard", trimMaterial, new Vector3(0f, cowlY - 0.13f, cowlZ - 0.15f),
                new Vector3(body.Width - 0.1f, 0.24f, 0.3f));
            Box("Instruments", trimLightMaterial, new Vector3(-eye.Left, cowlY + 0.01f, cowlZ - 0.24f),
                new Vector3(0.34f, 0.05f, 0.1f));
            Box("Floor", trimMaterial, new Vector3(0f, 0.34f, (rearZ + cowlZ) * 0.5f),
                new Vector3(body.Width - 0.1f, 0.04f, cowlZ - rearZ));

            foreach (var s in new[] { -1f, 1f })
            {
                var name = s < 0f ? "Left" : "Right";
                var aTop = new Vector3(s * (side - 0.2f), roofY, frontRoofZ);
                var cTop = new Vector3(s * (side - 0.22f), roofY, rearZ + 0.25f);
                Beam(name + "APillar", trimMaterial, new Vector3(s * (side - 0.07f), cowlY, cowlZ), aTop,
                    0.07f, 0.07f);
                Beam(name + "BPillar", trimMaterial,
                    new Vector3(s * (side - 0.05f), cowlY, eye.Forward - 0.25f),
                    new Vector3(s * (side - 0.2f), roofY, eye.Forward - 0.25f), 0.08f, 0.1f);
                Beam(name + "CPillar", trimMaterial, new Vector3(s * (side - 0.08f), cowlY, rearZ - 0.15f),
                    cTop, 0.09f, 0.16f);
                Beam(name + "Rail", trimMaterial, aTop, cTop, 0.06f, 0.05f);
                Box(name + "Door", trimLightMaterial,
                    new Vector3(s * (side - 0.04f), (0.45f + cowlY) * 0.5f, (rearZ + cowlZ) * 0.5f),
                    new Vector3(0.06f, cowlY - 0.45f, cowlZ - rearZ));
            }

            Beam("FrontHeader", trimMaterial, new Vector3(-(side - 0.2f), roofY, frontRoofZ),
                new Vector3(side - 0.2f, roofY, frontRoofZ), 0.05f, 0.05f);
            Beam("RearHeader", trimMaterial, new Vector3(-(side - 0.22f), roofY, rearZ + 0.25f),
                new Vector3(side - 0.22f, roofY, rearZ + 0.25f), 0.05f, 0.08f);

            // Arka: raf ve bagaj kapağı (iç aynada ve omuz bakışında görünür).
            Box("ParcelShelf", trimMaterial, new Vector3(0f, cowlY - 0.02f, rearZ - 0.15f),
                new Vector3(body.Width - 0.12f, 0.04f, 0.3f));
            Box("Trunk", paintMaterial, new Vector3(0f, cowlY - 0.08f, (rearZ - 0.3f + tailZ) * 0.5f),
                new Vector3(body.Width - 0.08f, 0.04f, rearZ - 0.3f - tailZ));

            BuildSteering(new Vector3(-eye.Left, eye.Height - 0.34f, eye.Forward + 0.46f));
        }

        private void BuildSteering(Vector3 position)
        {
            _steering = new GameObject("SteeringWheel").transform;
            _steering.SetParent(transform, false);
            _steering.localPosition = position;

            var previous = new Vector3(steeringRadius, 0f, 0f);
            for (var i = 1; i <= steeringSegments; i++)
            {
                var angle = i * Mathf.PI * 2f / steeringSegments;
                var next = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * steeringRadius;
                Beam(_steering, "Rim" + i, wheelMaterial, previous, next, steeringThickness, steeringThickness);
                previous = next;
            }
            Beam(_steering, "SpokeLeft", wheelMaterial, Vector3.zero, new Vector3(-steeringRadius, 0f, 0f), 0.04f, 0.02f);
            Beam(_steering, "SpokeRight", wheelMaterial, Vector3.zero, new Vector3(steeringRadius, 0f, 0f), 0.04f, 0.02f);
            Beam(_steering, "SpokeDown", wheelMaterial, Vector3.zero, new Vector3(0f, -steeringRadius, 0f), 0.04f, 0.02f);
            // Üst ortadaki işaret: simidin ne kadar döndüğü okunsun.
            ShapeFactory.Box(cubePrefab, _steering, "TopMark", trimLightMaterial,
                new Vector3(0f, steeringRadius, -steeringThickness * 0.5f),
                new Vector3(0.03f, steeringThickness * 1.2f, 0.01f));
        }

        private void Box(string partName, Material material, Vector3 center, Vector3 size) =>
            ShapeFactory.Box(cubePrefab, transform, partName, material, center, size);

        private void Beam(string partName, Material material, Vector3 from, Vector3 to, float width, float thickness) =>
            Beam(transform, partName, material, from, to, width, thickness);

        // İki nokta arasında çubuk: boyu yönü boyunca, eni yana, kalınlığı dik.
        private void Beam(Transform parent, string partName, Material material, Vector3 from, Vector3 to,
            float width, float thickness)
        {
            var direction = to - from;
            var up = Mathf.Abs(Vector3.Dot(direction.normalized, Vector3.up)) > 0.99f ? Vector3.forward : Vector3.up;
            var box = ShapeFactory.Box(cubePrefab, parent, partName, material, (from + to) * 0.5f,
                new Vector3(width, thickness, direction.magnitude));
            box.transform.localRotation = Quaternion.LookRotation(direction, up);
        }
    }
}
