using Ehliyet.Game.Maneuvers;
using Ehliyet.Game.Simulation;
using UnityEngine;

namespace Ehliyet.Game.Views
{
    /// <summary>
    /// Yokuş sahnesi: iki şeritli eğimli yol, kaldırım, yan zemin, referans direkleri, mesafe çentikleri,
    /// bitiş direği ve geri kaçırma sınırı. Ölçüler sahne verisi ve kurallardan.
    /// </summary>
    public sealed class HillView : MonoBehaviour
    {
        [SerializeField] private SimulationRunner runner;
        [SerializeField] private HillStartScene scene;
        [SerializeField] private Renderer cubePrefab;

        [Header("Materyaller")]
        [SerializeField] private Material roadMaterial;
        [SerializeField] private Material earthMaterial;
        [SerializeField] private Material tickMaterial;
        [SerializeField] private Material finishMaterial;
        [SerializeField] private Material limitMaterial;

        [Header("Görsel ölçüler (m)")]
        [SerializeField] private float roadThickness = 0.15f;
        [SerializeField] private float earthDepth = 12f;
        [SerializeField] private float tickSpacing = 1f;
        [Tooltip("Çentikler başlangıcın bu kadar ilerisine ve gerisine çizilir.")]
        [SerializeField] private float tickRange = 30f;
        [SerializeField] private float tickHeight = 0.3f;
        [SerializeField] private float postWidth = 0.12f;
        [SerializeField] private float finishPostHeight = 2f;
        [SerializeField] private float limitPostHeight = 1f;

        // Yol çizgisinin kalınlığı ve yolun üstünde kalma payı (titreme olmasın).
        private const float PaintThickness = 0.01f;
        private const float PaintWidth = 0.12f;

        // Düzen (+z = sürücünün solu): sağ zemin, kaldırım, kendi şeridimiz (z = 0), karşı şerit, sol zemin.
        private void Start()
        {
            var hill = scene.Hill;
            var scenery = hill.Scenery;
            var length = hill.RoadLength;
            var halfLane = hill.LaneWidth * 0.5f;
            var curbOuter = -halfLane - scenery.CurbWidth;
            var oncomingEdge = halfLane + hill.LaneWidth;
            var rightEdge = curbOuter - scenery.VergeWidth;
            var leftEdge = oncomingEdge + scenery.VergeWidth;

            Slab("Road", roadMaterial, length, roadThickness, -halfLane, halfLane, 0f);
            Slab("OncomingLane", roadMaterial, length, roadThickness, halfLane, oncomingEdge, 0f);
            Slab("Curb", tickMaterial, length, scenery.CurbHeight, curbOuter, -halfLane, -scenery.CurbHeight);
            // Sağ zemin ince: yandan görünümde yolun kesiti (koyu şerit) görünür kalsın.
            Slab("RightVerge", earthMaterial, length, PaintThickness, rightEdge, curbOuter, 0f);
            Slab("LeftVerge", earthMaterial, length, roadThickness, oncomingEdge, leftEdge, 0f);
            Slab("Earth", earthMaterial, length, earthDepth, rightEdge, leftEdge, roadThickness);

            // Sağ kenar çizgisi ve orta kesik çizgi.
            Slab("EdgeLine", tickMaterial, length, PaintThickness, -halfLane + PaintWidth,
                -halfLane + PaintWidth * 2f, -PaintThickness);
            for (var x = -length * 0.5f; x < length * 0.5f; x += scenery.DashLength * 2f)
                Dash(x, scenery.DashLength, halfLane);

            // Yandan görünümün mesafe çentikleri toprağın kameraya bakan yüzünde.
            for (var x = -tickRange; x <= tickRange; x += tickSpacing)
                Mark("Tick", tickMaterial, x, -roadThickness - tickHeight, tickHeight, postWidth * 0.5f,
                    rightEdge - 0.02f);

            // Soldaki uzun nesneler: yandan kamera sağdan baktığı için aracın arkasında kalır.
            var postZ = oncomingEdge + postWidth * 2f;
            for (var x = -length * 0.5f; x <= length * 0.5f; x += scenery.PostSpacing)
                Mark("RoadPost", tickMaterial, x, 0f, scenery.PostHeight, postWidth, postZ);

            var finishX = scene.StartFrontBumper + hill.FinishDistance;
            Mark("FinishPost", finishMaterial, finishX, 0f, finishPostHeight, postWidth, postZ);
            Mark("FinishFlag", finishMaterial, finishX - postWidth * 3f, finishPostHeight - 0.45f, 0.45f,
                postWidth * 6f, postZ);

            // Aracın arka tamponu bu direği geçerse geri kaçırma sınırı aşılmıştır; sağ aynada görünür.
            var limitX = scene.StartRearBumper - scene.Rules.MaxRollback;
            Mark("RollbackLimit", limitMaterial, limitX, 0f, limitPostHeight, postWidth, -halfLane);
        }

        /// <summary>
        /// Yola paralel levha: <paramref name="zMin"/>..<paramref name="zMax"/> arası, üst yüzü yol yüzeyinin
        /// <paramref name="below"/> kadar altında (negatifse üstünde).
        /// </summary>
        private void Slab(string slabName, Material material, float length, float thickness, float zMin, float zMax,
            float below)
        {
            var box = ShapeFactory.Create(cubePrefab, transform, slabName, material);
            var rotation = Quaternion.Euler(0f, 0f, scene.PitchDegrees);
            box.transform.SetPositionAndRotation(
                rotation * new Vector3(0f, -below - thickness * 0.5f, (zMin + zMax) * 0.5f), rotation);
            box.transform.localScale = new Vector3(length, thickness, zMax - zMin);
        }

        /// <summary>Orta çizginin bir dolu parçası.</summary>
        private void Dash(float start, float length, float z)
        {
            var box = ShapeFactory.Create(cubePrefab, transform, "Dash", tickMaterial);
            var rotation = Quaternion.Euler(0f, 0f, scene.PitchDegrees);
            box.transform.SetPositionAndRotation(
                rotation * new Vector3(start + length * 0.5f, PaintThickness * 0.5f, z), rotation);
            box.transform.localScale = new Vector3(length, PaintThickness, PaintWidth);
        }

        /// <summary>Yol üzerindeki x konumunda, tabanı yüzeyden <paramref name="bottom"/> yukarıda dikey kutu.</summary>
        private void Mark(string markName, Material material, float x, float bottom, float height, float width, float z)
        {
            var box = ShapeFactory.Create(cubePrefab, transform, markName, material);
            box.transform.position = new Vector3(x, scene.HeightAt(x) + bottom + height * 0.5f, z);
            box.transform.localScale = new Vector3(width, height, 0.04f);
        }
    }
}
