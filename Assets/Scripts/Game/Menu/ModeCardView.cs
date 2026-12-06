using System;
using Ehliyet.Core.Localization;
using Ehliyet.Core.Modes;
using UnityEngine;
using UnityEngine.UI;

namespace Ehliyet.Game.Menu
{
    /// <summary>Ana menüdeki bir mod kartı: ad, açıklama, "Önerilen" ve "Yakında" işaretleri.</summary>
    public sealed class ModeCardView : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private Text nameText;
        [SerializeField] private Text descriptionText;
        [SerializeField] private Text badgeText;
        [SerializeField] private Image background;
        [SerializeField] private Outline outline;
        [SerializeField] private CanvasGroup group;
        [SerializeField] private Color normalColor = new Color(0.12f, 0.16f, 0.27f, 1f);
        [SerializeField] private Color recommendedColor = new Color(0.98f, 0.75f, 0.14f, 1f);

        public void Bind(DrivingMode mode, ILocalizer localizer, Action<DrivingMode> onChosen)
        {
            nameText.text = localizer.Get(mode.NameKey);
            descriptionText.text = localizer.Get(mode.DescriptionKey);
            background.color = normalColor;
            outline.enabled = mode.Recommended;
            outline.effectColor = recommendedColor;

            badgeText.text = mode.Locked ? localizer.Get("menu.soon")
                : mode.Recommended ? localizer.Get("menu.recommended") : string.Empty;
            badgeText.color = recommendedColor;

            button.interactable = !mode.Locked;
            group.alpha = mode.Locked ? 0.5f : 1f;
            button.onClick.AddListener(() => onChosen(mode));
        }
    }
}
