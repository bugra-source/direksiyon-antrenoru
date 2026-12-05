using Ehliyet.Game.Cameras;
using UnityEngine;
using UnityEngine.UI;

namespace Ehliyet.Game.UI
{
    /// <summary>Bir arayüz öğesinin kabin görünümündeki yeri; üstten görünümde sahnedeki yeri geçerli.</summary>
    [RequireComponent(typeof(RectTransform))]
    public sealed class ViewDependentRect : MonoBehaviour
    {
        [SerializeField] private ViewController view;
        [SerializeField] private Vector2 cabinAnchorMin;
        [SerializeField] private Vector2 cabinAnchorMax;
        [SerializeField] private Vector2 cabinOffsetMin;
        [SerializeField] private Vector2 cabinOffsetMax;
        [SerializeField] private TextAnchor cabinAlignment = TextAnchor.UpperCenter;

        private RectTransform _rect;
        private Text _text;
        private Vector2 _anchorMin, _anchorMax, _offsetMin, _offsetMax;
        private TextAnchor _alignment;

        private void Awake()
        {
            _rect = (RectTransform)transform;
            _text = GetComponent<Text>();
            _anchorMin = _rect.anchorMin;
            _anchorMax = _rect.anchorMax;
            _offsetMin = _rect.offsetMin;
            _offsetMax = _rect.offsetMax;
            if (_text != null) _alignment = _text.alignment;
            view.Changed += Apply;
        }

        private void OnDestroy()
        {
            if (view != null) view.Changed -= Apply;
        }

        private void Apply()
        {
            var cabin = view.IsCabin;
            _rect.anchorMin = cabin ? cabinAnchorMin : _anchorMin;
            _rect.anchorMax = cabin ? cabinAnchorMax : _anchorMax;
            _rect.offsetMin = cabin ? cabinOffsetMin : _offsetMin;
            _rect.offsetMax = cabin ? cabinOffsetMax : _offsetMax;
            if (_text != null) _text.alignment = cabin ? cabinAlignment : _alignment;
        }
    }
}
