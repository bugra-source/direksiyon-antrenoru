using Ehliyet.Game.Maneuvers;
using Ehliyet.Game.Simulation;
using UnityEngine;

namespace Ehliyet.Game.Views
{
    /// <summary>
    /// Yokuş sahnesi: eğimli yol ve altındaki zemin, mesafe çentikleri, bitiş direği ve
    /// geri kaçırma sınırı. Ölçüler sahne verisi ve kurallardan.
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
        [SerializeField] private float tickHeight = 0.3f;
        [SerializeField] private float postWidth = 0.12f;
        [SerializeField] private float finishPostHeight = 2.2f;
        [SerializeField] private float limitPostHeight = 1f;

        private void Start()
        {
            var hill = scene.Hill;
            var halfLane = hill.LaneWidth * 0.5f;
            var halfRoad = hill.RoadLength * 0.5f;

            Slab("Road", roadMaterial, hill.RoadLength, roadThickness, hill.LaneWidth, 0f);
            Slab("Earth", earthMaterial, hill.RoadLength, earthDepth, hill.LaneWidth, roadThickness);

            for (var x = -halfRoad; x <= halfRoad; x += tickSpacing)
                Mark("Tick", tickMaterial, x, -roadThickness - tickHeight, tickHeight, postWidth * 0.5f,
                    -halfLane - 0.02f);

            var finishX = scene.StartFrontBumper + hill.FinishDistance;
            Mark("FinishPost", finishMaterial, finishX, 0f, finishPostHeight, postWidth, halfLane);
            Mark("FinishFlag", finishMaterial, finishX - postWidth * 3f, finishPostHeight - 0.45f, 0.45f,
                postWidth * 6f, halfLane);

            // Aracın arka tamponu bu direği geçerse geri kaçırma sınırı aşılmıştır.
            var limitX = scene.StartRearBumper - scene.Rules.MaxRollback;
            Mark("RollbackLimit", limitMaterial, limitX, 0f, limitPostHeight, postWidth, -halfLane);
        }

        /// <summary>Yola paralel, üst yüzü yol yüzeyinin <paramref name="below"/> kadar altında levha.</summary>
        private void Slab(string slabName, Material material, float length, float thickness, float width, float below)
        {
            var box = ShapeFactory.Create(cubePrefab, transform, slabName, material);
            var rotation = Quaternion.Euler(0f, 0f, scene.PitchDegrees);
            box.transform.SetPositionAndRotation(rotation * new Vector3(0f, -below - thickness * 0.5f, 0f),
                rotation);
            box.transform.localScale = new Vector3(length, thickness, width);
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
