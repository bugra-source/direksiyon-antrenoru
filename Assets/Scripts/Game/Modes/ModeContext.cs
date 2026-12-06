using Ehliyet.Core.Modes;
using UnityEngine;

namespace Ehliyet.Game.Modes
{
    /// <summary>
    /// Sahnedeki geçerli sürüş modu. Seçim <see cref="ModeSession"/>'dan, yoksa modes.json'daki
    /// varsayılan. Her sahnede bir tane bulunur ve diğer parçalardan önce uyanır.
    /// </summary>
    [DefaultExecutionOrder(-200)]
    public sealed class ModeContext : MonoBehaviour
    {
        [SerializeField] private TextAsset modesJson;

        private static ModeContext _instance;

        public static ModeContext Instance => _instance != null
            ? _instance
            : throw new System.InvalidOperationException("Sahnede ModeContext yok.");

        public DrivingModeCatalog Catalog { get; private set; }
        public DrivingMode Mode { get; private set; }

        private void Awake()
        {
            _instance = this;
            Catalog = DrivingModeCatalogLoader.Load(modesJson.text, modesJson.name);
            Mode = ModeSession.ModeId == null ? Catalog.Default : Catalog.Find(ModeSession.ModeId);
            Debug.Log("Sürüş modu: " + Mode.Id + (ModeSession.ModeId == null ? " (varsayılan)" : ""));
        }

        private void OnDestroy()
        {
            if (_instance == this) _instance = null;
        }
    }
}
