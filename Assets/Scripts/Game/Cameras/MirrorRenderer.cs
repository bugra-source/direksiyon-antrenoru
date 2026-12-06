using System.Collections.Generic;
using Ehliyet.Core.Vehicles;
using Ehliyet.Game.Common;
using Ehliyet.Game.Performance;
using Ehliyet.Game.Settings;
using Ehliyet.Game.Simulation;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace Ehliyet.Game.Cameras
{
    /// <summary>
    /// Aynalar: her biri kapalı bir kamera + küçük bir RenderTexture. Kameralar kendi sıklığında elle
    /// çizdirilir; kabin dışında hiç çizilmez. Görüntü ekranda yatay çevrilir (ayna).
    /// </summary>
    [DefaultExecutionOrder(100)] // araç ve kabin yerleştikten sonra
    public sealed class MirrorRenderer : MonoBehaviour
    {
        [SerializeField] private SimulationRunner runner;
        [SerializeField] private ViewController view;
        [SerializeField] private CameraRig rig;
        [SerializeField] private PerformanceSettings performance;
        [Tooltip("Omuza bakılırken aynalar gizlenir; boşsa her zaman görünür.")]
        [SerializeField] private ShoulderLook shoulder;

        [Header("Ekrandaki aynalar (çerçeve nesnesi içinde RawImage)")]
        [SerializeField] private RawImage leftImage;
        [SerializeField] private RawImage rightImage;
        [SerializeField] private RawImage interiorImage;

        private sealed class Mirror
        {
            public string Name;
            public MirrorDefinition Definition;
            public Camera Camera;
            public RenderTexture Texture;
        }

        private readonly List<Mirror> _mirrors = new List<Mirror>();
        private readonly List<GameObject> _frames = new List<GameObject>();
        private readonly List<int> _due = new List<int>();
        private MirrorScheduler _scheduler;

        /// <summary>Başlangıçtan beri çizilen ayna karesi (ölçüm için).</summary>
        public int RenderCount { get; private set; }

        /// <summary>Etkin aynaların adları (ölçüm satırı için).</summary>
        public string ActiveNames { get; private set; } = "-";

        private void Start()
        {
            var cabin = runner.Vehicle.Cabin;
            Add("L", cabin?.LeftMirror, leftImage, performance.leftMirrorEnabled, performance.sideMirrorSize,
                CameraLayers.CabinInterior);
            Add("R", cabin?.RightMirror, rightImage, performance.rightMirrorEnabled, performance.sideMirrorSize,
                CameraLayers.CabinInterior);
            Add("I", cabin?.InteriorMirror, interiorImage, performance.interiorMirrorEnabled,
                performance.interiorMirrorSize, CameraLayers.OwnCarExterior);

            _scheduler = new MirrorScheduler(_mirrors.Count, performance.mirrorRefreshHz,
                performance.maxMirrorRendersPerFrame);
            if (_mirrors.Count > 0) ActiveNames = string.Join("+", _mirrors.ConvertAll(m => m.Name));
        }

        // Kapalı aynanın kamerası ve dokusu hiç oluşturulmaz; çerçevesi gizlenir.
        private void Add(string mirrorName, MirrorDefinition definition, RawImage image, bool enabledInSettings,
            Vector2Int size, int hiddenLayer)
        {
            var frame = image.transform.parent.gameObject;
            frame.SetActive(false);
            if (definition == null || !enabledInSettings) return;

            var texture = new RenderTexture(size.x, size.y, 16) { name = "Mirror" + mirrorName };

            var host = new GameObject("MirrorCamera" + mirrorName);
            host.transform.SetParent(transform, false);
            var mirrorCamera = host.AddComponent<Camera>();
            mirrorCamera.enabled = false;
            mirrorCamera.aspect = (float)size.x / size.y;
            var half = Mathf.Tan(definition.HorizontalFov * 0.5f) / mirrorCamera.aspect;
            mirrorCamera.fieldOfView = 2f * Mathf.Atan(half) * Mathf.Rad2Deg;
            mirrorCamera.nearClipPlane = 0.05f;
            mirrorCamera.farClipPlane = performance.mirrorFarClip;
            mirrorCamera.clearFlags = CameraClearFlags.SolidColor;
            mirrorCamera.backgroundColor = rig.Settings.cabinSkyColor;
            mirrorCamera.cullingMask = ~(1 << hiddenLayer);
            mirrorCamera.allowHDR = false;
            mirrorCamera.allowMSAA = false;

            var data = host.AddComponent<UniversalAdditionalCameraData>();
            data.renderShadows = false;
            data.renderPostProcessing = false;
            data.antialiasing = AntialiasingMode.None;
            data.requiresColorOption = CameraOverrideOption.Off;
            data.requiresDepthOption = CameraOverrideOption.Off;

            image.texture = texture;
            image.uvRect = new Rect(1f, 0f, -1f, 1f);

            _mirrors.Add(new Mirror
            {
                Name = mirrorName, Definition = definition, Camera = mirrorCamera, Texture = texture,
            });
            _frames.Add(frame);
        }

        private void LateUpdate()
        {
            var visible = view.IsCabin && (shoulder == null || shoulder.MirrorsVisible);
            foreach (var frame in _frames)
                if (frame.activeSelf != visible)
                    frame.SetActive(visible);
            if (!visible || _mirrors.Count == 0) return;

            var body = BodyFrame.Create(runner.Scene, runner.RenderPose, runner.BodyPitch, runner.Vehicle.Body);
            _scheduler.Tick(Time.unscaledDeltaTime, _due);
            foreach (var index in _due) Render(_mirrors[index], body);
        }

        private void Render(Mirror mirror, in BodyFrame body)
        {
            var definition = mirror.Definition;
            // Geriye bakar; dışa açı aynanın bulunduğu tarafa doğru.
            var side = Mathf.Approximately(definition.Position.Left, 0f) ? 0f : Mathf.Sign(definition.Position.Left);
            var yaw = 180f + definition.OutwardAngle * Mathf.Rad2Deg * side;
            mirror.Camera.transform.SetPositionAndRotation(
                body.ToWorld(BodyFrame.Local(definition.Position)),
                body.Rotation * Quaternion.Euler(definition.DownAngle * Mathf.Rad2Deg, yaw, 0f));

            var request = new UniversalRenderPipeline.SingleCameraRequest { destination = mirror.Texture };
            if (!RenderPipeline.SupportsRenderRequest(mirror.Camera, request)) return;
            RenderPipeline.SubmitRenderRequest(mirror.Camera, request);
            RenderCount++;
        }

        private void OnDestroy()
        {
            foreach (var mirror in _mirrors)
                if (mirror.Texture != null)
                    mirror.Texture.Release();
        }
    }
}
