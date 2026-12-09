using Ehliyet.Game.Maneuvers;
using Ehliyet.Game.Simulation;
using UnityEngine;

namespace Ehliyet.Game.Views
{
    /// <summary>
    /// Ani fren sahnesi: uzun düz yol, iki şerit, kaldırım, yan zemin, yol kenarı direkleri ve mesafe
    /// çentikleri (hız ve fren mesafesi okunsun). Ölçüler sahne verisinden.
    /// </summary>
    public sealed class EmergencyView : MonoBehaviour
    {
        [SerializeField] private SimulationRunner runner;
        [SerializeField] private EmergencyStopScene scene;
        [SerializeField] private Renderer cubePrefab;

        [Header("Materyaller")]
        [SerializeField] private Material roadMaterial;
        [SerializeField] private Material earthMaterial;
        [SerializeField] private Material tickMaterial;

        [Header("Görsel ölçüler (m)")]
        [SerializeField] private float roadThickness = 0.15f;
        [SerializeField] private float earthDepth = 12f;
        [Tooltip("Yolun başlangıçtan önce çizilen kısmı.")]
        [SerializeField] private float roadBehind = 30f;
        [Tooltip("Yol kenarındaki mesafe çentiklerinin arası (fren mesafesi okunsun).")]
        [SerializeField] private float tickSpacing = 5f;
        [SerializeField] private float tickHeight = 0.3f;
        [SerializeField] private float postWidth = 0.12f;

        // Yol çizgisinin kalınlığı ve yolun üstünde kalma payı (titreme olmasın).
        private const float PaintThickness = 0.01f;
        private const float PaintWidth = 0.12f;

        // Düzen (+z = sürücünün solu): sağ zemin, kaldırım, kendi şeridimiz (z = 0), karşı şerit, sol zemin.
        private void Start()
        {
            var def = scene.Emergency;
            var scenery = def.Scenery;
            var start = -roadBehind;
            var length = def.RoadLength - start;
            var centerX = start + length * 0.5f;
            var halfLane = def.LaneWidth * 0.5f;
            var curbOuter = -halfLane - scenery.CurbWidth;
            var oncomingEdge = halfLane + def.LaneWidth;
            var rightEdge = curbOuter - scenery.VergeWidth;
            var leftEdge = oncomingEdge + scenery.VergeWidth;

            Slab("Road", roadMaterial, centerX, length, roadThickness, -halfLane, halfLane, 0f);
            Slab("OncomingLane", roadMaterial, centerX, length, roadThickness, halfLane, oncomingEdge, 0f);
            Slab("Curb", tickMaterial, centerX, length, scenery.CurbHeight, curbOuter, -halfLane,
                -scenery.CurbHeight);
            Slab("RightVerge", earthMaterial, centerX, length, PaintThickness, rightEdge, curbOuter, 0f);
            Slab("LeftVerge", earthMaterial, centerX, length, roadThickness, oncomingEdge, leftEdge, 0f);
            Slab("Earth", earthMaterial, centerX, length, earthDepth, rightEdge, leftEdge, roadThickness);

            // Sağ kenar çizgisi ve orta kesik çizgi.
            Slab("EdgeLine", tickMaterial, centerX, length, PaintThickness, -halfLane + PaintWidth,
                -halfLane + PaintWidth * 2f, -PaintThickness);
            for (var x = start; x < def.RoadLength; x += scenery.DashLength * 2f)
                Dash(x, scenery.DashLength, halfLane);

            // Karşı şeridin ötesinde direkler: kabinde hız hissi, üstten bakışta mesafe.
            var postZ = oncomingEdge + postWidth * 2f;
            for (var x = Mathf.Ceil(start / scenery.PostSpacing) * scenery.PostSpacing; x <= def.RoadLength;
                 x += scenery.PostSpacing)
                Mark("RoadPost", tickMaterial, x, scenery.PostHeight, postWidth, postZ);

            // Sağ kenarda, kaldırımın dışında alçak mesafe çentikleri.
            for (var x = Mathf.Ceil(start / tickSpacing) * tickSpacing; x <= def.RoadLength; x += tickSpacing)
                Mark("Tick", tickMaterial, x, tickHeight, postWidth * 0.5f, curbOuter - 0.1f);

            // Yolun sonu: ulaşılırsa durulamamıştır.
            Mark("EndPost", tickMaterial, def.RoadLength, 2.5f, postWidth * 2f, 0f);
        }

        /// <summary>
        /// Yola paralel levha: <paramref name="zMin"/>..<paramref name="zMax"/> arası, üst yüzü yol yüzeyinin
        /// <paramref name="below"/> kadar altında (negatifse üstünde).
        /// </summary>
        private void Slab(string slabName, Material material, float centerX, float length, float thickness,
            float zMin, float zMax, float below)
        {
            var box = ShapeFactory.Create(cubePrefab, transform, slabName, material);
            box.transform.position = new Vector3(centerX, -below - thickness * 0.5f, (zMin + zMax) * 0.5f);
            box.transform.localScale = new Vector3(length, thickness, zMax - zMin);
        }

        /// <summary>Orta çizginin bir dolu parçası.</summary>
        private void Dash(float start, float length, float z)
        {
            var box = ShapeFactory.Create(cubePrefab, transform, "Dash", tickMaterial);
            box.transform.position = new Vector3(start + length * 0.5f, PaintThickness * 0.5f, z);
            box.transform.localScale = new Vector3(length, PaintThickness, PaintWidth);
        }

        /// <summary>Yol üzerindeki x konumunda dikey kutu.</summary>
        private void Mark(string markName, Material material, float x, float height, float width, float z)
        {
            var box = ShapeFactory.Create(cubePrefab, transform, markName, material);
            box.transform.position = new Vector3(x, height * 0.5f, z);
            box.transform.localScale = new Vector3(width, height, width);
        }
    }
}
