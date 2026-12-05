using System.Collections.Generic;
using Ehliyet.Core.Geometry;
using Ehliyet.Core.Maneuvers;
using Ehliyet.Core.World;
using Ehliyet.Game.Common;
using Ehliyet.Game.Maneuvers;
using Ehliyet.Game.Simulation;
using UnityEngine;

namespace Ehliyet.Game.Views
{
    /// <summary>
    /// Park sahnesi: zemin, şerit, alan çizgileri, kaldırım ve dubaları yerleşim verisinden üretir.
    /// Temas edilen duba kırmızıya döner.
    /// </summary>
    public sealed class WorldView : MonoBehaviour
    {
        [SerializeField] private SimulationRunner runner;
        [SerializeField] private ParallelParkScene parkScene;

        [Header("Şekil prefab'ları")]
        [SerializeField] private Renderer cubePrefab;
        [SerializeField] private Renderer cylinderPrefab;

        [Header("Materyaller")]
        [SerializeField] private Material asphaltMaterial;
        [SerializeField] private Material sidewalkMaterial;
        [SerializeField] private Material curbMaterial;
        [SerializeField] private Material lineMaterial;
        [SerializeField] private Material coneMaterial;
        [SerializeField] private Material contactMaterial;

        [Header("Görsel ölçüler (çizim; çarpışmayı etkilemez)")]
        [SerializeField] private float groundMargin = 20f;
        [SerializeField] private float sidewalkWidth = 8f;
        [SerializeField] private float lineWidth = 0.1f;
        [Tooltip("Temas işaretinin çapı, duba çapının katı.")]
        [SerializeField] private float contactMarkerScale = 1.6f;
        [Tooltip("Temas işareti araç tavanından bu kadar yukarıda; üstten bakışta aracın altında kaybolmaz.")]
        [SerializeField] private float contactMarkerClearance = 0.2f;

        private readonly Dictionary<string, Renderer> _cones = new Dictionary<string, Renderer>();
        private readonly Dictionary<string, Renderer> _markers = new Dictionary<string, Renderer>();

        private void Start()
        {
            var layout = parkScene.Layout;
            var def = parkScene.Park;

            BuildGround(layout);

            ShapeFactory.GroundRect(cubePrefab, transform, "Curb", curbMaterial, layout.Curb, def.CurbHeight);

            // Kaldırımın arkasında yaya kaldırımı (yalnız görsel).
            var curbBack = layout.Curb.Center.Y - layout.Curb.HalfWidth;
            ShapeFactory.GroundRect(cubePrefab, transform, "Sidewalk", sidewalkMaterial,
                new OrientedRect(new System.Numerics.Vector2(layout.Curb.Center.X, curbBack - sidewalkWidth * 0.5f),
                    layout.Curb.HalfLength, sidewalkWidth * 0.5f, 0f),
                def.CurbHeight);

            BuildBayLines(layout);

            foreach (var cone in layout.Cones)
            {
                var id = ParallelParkLayout.ConeId(cone.Corner);
                _cones[id] = ShapeFactory.Post(cylinderPrefab, transform, id, coneMaterial, cone.Base,
                    def.ConeHeight);
                _markers[id] = CreateMarker(id + ".marker", cone.Base);
            }
        }

        private Renderer CreateMarker(string markerName, Circle coneBase)
        {
            const float thickness = 0.02f;
            var marker = ShapeFactory.Create(cylinderPrefab, transform, markerName, contactMaterial);
            var height = runner.Vehicle.Body.Height + contactMarkerClearance;
            marker.transform.position = CoreToUnity.Position(coneBase.Center, height);
            var diameter = coneBase.Radius * 2f * contactMarkerScale;
            marker.transform.localScale = new Vector3(diameter, thickness * 0.5f, diameter);
            marker.enabled = false;
            return marker;
        }

        private void BuildGround(ParallelParkLayout layout)
        {
            var min = layout.ViewMin;
            var max = layout.ViewMax;
            var center = (min + max) * 0.5f;
            var halfX = (max.X - min.X) * 0.5f + groundMargin;
            var halfY = (max.Y - min.Y) * 0.5f + groundMargin;
            // Üst yüzü y = 0'da olan ince zemin.
            const float thickness = 0.1f;
            ShapeFactory.GroundRect(cubePrefab, transform, "Ground", asphaltMaterial,
                new OrientedRect(center, halfX, halfY, 0f), thickness, -thickness);
        }

        private void BuildBayLines(ParallelParkLayout layout)
        {
            var halfL = layout.BayLength * 0.5f;
            var width = layout.BayWidth;
            AddLine("BayRoadSide", 0f, 0f, halfL, lineWidth * 0.5f);
            AddLine("BayRear", -halfL, -width * 0.5f, lineWidth * 0.5f, width * 0.5f);
            AddLine("BayFront", halfL, -width * 0.5f, lineWidth * 0.5f, width * 0.5f);
            AddLine("LaneEdge", 0f, parkScene.Park.LaneWidth, layout.Curb.HalfLength, lineWidth * 0.5f);
        }

        private void AddLine(string lineName, float x, float y, float halfX, float halfY)
        {
            const float height = 0.01f;
            ShapeFactory.GroundRect(cubePrefab, transform, lineName, lineMaterial,
                new OrientedRect(new System.Numerics.Vector2(x, y), halfX, halfY, 0f), height);
        }

        private void LateUpdate()
        {
            foreach (var pair in _cones)
            {
                var hit = IsInContact(pair.Key);
                pair.Value.sharedMaterial = hit ? contactMaterial : coneMaterial;
                _markers[pair.Key].enabled = hit;
            }
        }

        private bool IsInContact(string obstacleId)
        {
            IReadOnlyList<Obstacle> contacts = runner.World.CurrentContacts;
            for (int i = 0; i < contacts.Count; i++)
                if (contacts[i].Id == obstacleId)
                    return true;
            return false;
        }
    }
}
