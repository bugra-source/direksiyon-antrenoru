using Ehliyet.Core.Countries;
using Ehliyet.Core.Localization;
using Ehliyet.Core.Modes;
using Ehliyet.Game.Modes;
using Ehliyet.Game.Settings;
using Ehliyet.Game.UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Ehliyet.Game.Menu
{
    /// <summary>
    /// Ana menü: mod kartları modes.json'dan, manevra listesi country.json'dan üretilir. Karta dokununca
    /// manevra seçilir; seçim <see cref="ModeSession"/>'a yazılıp sahne açılır.
    /// </summary>
    public sealed class MainMenu : MonoBehaviour
    {
        [Header("Veri")]
        [SerializeField] private TextAsset modesJson;
        [SerializeField] private TextAsset countryJson;
        [SerializeField] private TextAsset localizationJson;
        [SerializeField] private PerformanceSettings performance;

        [Header("Sol taraf")]
        [SerializeField] private Text appTitleText;
        [SerializeField] private Text titleText;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button progressButton;

        [Header("Mod kartları")]
        [SerializeField] private ModeCardView cardTemplate;
        [SerializeField] private Transform cardParent;
        [Tooltip("Kartların ızgarası; hücre boyu alana göre hesaplanır (2 sütun, 2 satır).")]
        [SerializeField] private GridLayoutGroup cardGrid;

        [Header("Manevra seçimi")]
        [SerializeField] private GameObject maneuverPanel;
        [SerializeField] private Text maneuverTitle;
        [SerializeField] private Button maneuverTemplate;
        [SerializeField] private Transform maneuverParent;
        [SerializeField] private Button maneuverBackButton;

        [Header("Çıkış onayı (geri tuşu)")]
        [SerializeField] private GameObject exitPanel;
        [SerializeField] private Text exitText;
        [SerializeField] private Button exitConfirmButton;
        [SerializeField] private Button exitCancelButton;

        private ILocalizer _localizer;
        private DrivingModeCatalog _modes;
        private ManeuverCatalog _maneuvers;
        private DrivingMode _chosen;
        private Vector2 _gridSize;

        private void Start()
        {
            Application.targetFrameRate = performance.targetFrameRate;
            _localizer = JsonLocalizer.Load(localizationJson.text, localizationJson.name);
            _modes = DrivingModeCatalogLoader.Load(modesJson.text, modesJson.name);
            _maneuvers = ManeuverCatalogLoader.Load(countryJson.text, countryJson.name);

            appTitleText.text = _localizer.Get("app.title");
            titleText.text = _localizer.Get("menu.title");
            Soon(settingsButton, "menu.settings");
            Soon(progressButton, "menu.progress");

            cardTemplate.gameObject.SetActive(false);
            foreach (var mode in _modes.Modes)
            {
                var card = Instantiate(cardTemplate, cardParent);
                card.gameObject.SetActive(true);
                card.Bind(mode, _localizer, OpenManeuvers);
            }

            maneuverTemplate.gameObject.SetActive(false);
            maneuverBackButton.GetComponentInChildren<Text>().text = _localizer.Get("menu.cancel");
            maneuverBackButton.onClick.AddListener(() => maneuverPanel.SetActive(false));
            maneuverPanel.SetActive(false);

            exitText.text = _localizer.Get("menu.exit.question");
            exitConfirmButton.GetComponentInChildren<Text>().text = _localizer.Get("menu.exit.confirm");
            exitConfirmButton.onClick.AddListener(Application.Quit);
            exitCancelButton.GetComponentInChildren<Text>().text = _localizer.Get("menu.exit.cancel");
            exitCancelButton.onClick.AddListener(() => exitPanel.SetActive(false));
            exitPanel.SetActive(false);

            // Seçim ilerlemeyi saklamaz: menüye dönünce yeniden seçilir.
            ModeSession.Clear();
        }

        // Hücreler alanı doldurur: farklı ekran oranlarında kartlar sığar.
        private void FitGrid()
        {
            var area = ((RectTransform)cardGrid.transform).rect.size;
            if (area == _gridSize || area.x <= 0f) return;
            _gridSize = area;
            var spacing = cardGrid.spacing;
            cardGrid.cellSize = new Vector2(Mathf.Floor((area.x - spacing.x) * 0.5f),
                Mathf.Floor((area.y - spacing.y) * 0.5f));
        }

        private void Update()
        {
            FitGrid();
            if (BackKey.WasPressed) Back();
        }

        // Geri: açık manevra panelini kapatır; menüde çıkış onayını açar, onay açıksa vazgeçer.
        private void Back()
        {
            if (maneuverPanel.activeSelf) maneuverPanel.SetActive(false);
            else exitPanel.SetActive(!exitPanel.activeSelf);
        }

        private void Soon(Button button, string key)
        {
            button.interactable = false;
            button.GetComponentInChildren<Text>().text =
                _localizer.Get(key) + "  ·  " + _localizer.Get("menu.soon");
        }

        private void OpenManeuvers(DrivingMode mode)
        {
            _chosen = mode;
            maneuverTitle.text = _localizer.Format("menu.choose_maneuver", _localizer.Get(mode.NameKey));
            for (var i = maneuverParent.childCount - 1; i >= 0; i--)
            {
                var child = maneuverParent.GetChild(i).gameObject;
                if (child != maneuverTemplate.gameObject) Destroy(child);
            }
            foreach (var entry in _maneuvers.Maneuvers)
            {
                var button = Instantiate(maneuverTemplate, maneuverParent);
                button.gameObject.SetActive(true);
                button.GetComponentInChildren<Text>().text = _localizer.Get(entry.NameKey);
                var captured = entry;
                button.onClick.AddListener(() => Launch(captured));
            }
            maneuverPanel.SetActive(true);
        }

        private void Launch(ManeuverEntry entry)
        {
            ModeSession.ModeId = _chosen.Id;
            ModeSession.ManeuverId = entry.Id;
            SceneManager.LoadScene(entry.SceneName);
        }
    }
}
