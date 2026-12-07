using System;
using Ehliyet.Core.Exam;
using Ehliyet.Game.Simulation;
using Ehliyet.Game.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Ehliyet.Game.Cameras
{
    public enum ShoulderSide { Left, Right }

    /// <summary>
    /// "Sol omuz" / "Sağ omuz" düğmeleri: dokununca baş o yana döner, tekrar dokununca öne döner
    /// (<see cref="Settings.CameraSettings.shoulderLookToggle"/> kapalıysa basılı tutulduğu sürece).
    /// Baş dönünce aynalar görüş dışıdır (çizilmez). Başlangıç ve bitiş olayları ileride bakış
    /// kaydına (ayna / omuz kontrolü) bağlanır; sürüş kodu bu sınıfı bilmez.
    /// </summary>
    public sealed class ShoulderLook : MonoBehaviour
    {
        [SerializeField] private SimulationRunner runner;
        [SerializeField] private ViewController view;
        [SerializeField] private CameraRig rig;
        [SerializeField] private HoldButton leftButton;
        [SerializeField] private HoldButton rightButton;
        [Tooltip("Bakılan yanın düğmesi bu renge döner.")]
        [SerializeField] private Color activeColor = Color.white;

        private readonly ShoulderToggle _toggle = new ShoulderToggle();
        private HeadTurn _turn;
        private Graphic _leftGraphic;
        private Graphic _rightGraphic;
        private Color _normalColor;
        private bool _leftHeld;
        private bool _rightHeld;

        /// <summary>Düğmeye basıldığında.</summary>
        public event Action<ShoulderSide> GlanceStarted;

        /// <summary>Düğme bırakıldığında.</summary>
        public event Action<ShoulderSide> GlanceEnded;

        /// <summary>Aynalar görülebilir mi (baş öne yakın).</summary>
        public bool MirrorsVisible => _turn == null || !_turn.IsLookingAway(rig.Settings.mirrorHideAngle);

        private void Start()
        {
            leftButton.GetComponentInChildren<Text>().text = runner.Localizer.Get("view.shoulder_left");
            rightButton.GetComponentInChildren<Text>().text = runner.Localizer.Get("view.shoulder_right");
            _turn = new HeadTurn(rig.Settings.shoulderLookAngle, rig.Settings.shoulderLookSpeed);
            _leftGraphic = leftButton.GetComponent<Graphic>();
            _rightGraphic = rightButton.GetComponent<Graphic>();
            _normalColor = _leftGraphic.color;
            view.Changed += ApplyView;
            ApplyView();
        }

        private void OnDestroy()
        {
            if (view != null) view.Changed -= ApplyView;
        }

        // Üstten bakışa geçince (ya da kabine dönünce) öne bakılır.
        private void ApplyView() => _toggle.Clear();

        // Düğmeler kabinde her zaman; üstten görünümde yalnız bakışın sayıldığı aşamada.
        private void ShowButtons()
        {
            var visible = view.IsCabin || runner.Scene.NeedsGlanceButtons;
            if (leftButton.gameObject.activeSelf == visible) return;
            if (!visible) _toggle.Clear();
            leftButton.gameObject.SetActive(visible);
            rightButton.gameObject.SetActive(visible);
        }

        private void Update()
        {
            var cabin = view.CabinMode;
            if (cabin == null) return;
            ShowButtons();

            bool left, right;
            if (runner.IsReplaying)
            {
                // Gösterimde baş kaydı izler; dokunuşlar tüketilir ve unutulur.
                leftButton.TryConsumeTap();
                rightButton.TryConsumeTap();
                _toggle.Clear();
                left = runner.ReplayGlance == Glance.LeftShoulder;
                right = runner.ReplayGlance == Glance.RightShoulder;
            }
            else if (rig.Settings.shoulderLookToggle)
            {
                if (leftButton.TryConsumeTap()) _toggle.Tap(ShoulderSide.Left);
                if (rightButton.TryConsumeTap()) _toggle.Tap(ShoulderSide.Right);
                left = _toggle.Active == ShoulderSide.Left;
                right = _toggle.Active == ShoulderSide.Right;
            }
            else
            {
                left = leftButton.IsHeld;
                right = rightButton.IsHeld;
            }
            _leftGraphic.color = left ? activeColor : _normalColor;
            _rightGraphic.color = right ? activeColor : _normalColor;
            if (left != _leftHeld) Notify(ShoulderSide.Left, left);
            if (right != _rightHeld) Notify(ShoulderSide.Right, right);
            _leftHeld = left;
            _rightHeld = right;

            _turn.Step(Time.unscaledDeltaTime, left, right);
            cabin.HeadYaw = _turn.Yaw;
        }

        private void Notify(ShoulderSide side, bool started)
        {
            if (started && !runner.IsReplaying)
                runner.Scene.RecordGlance(side == ShoulderSide.Left ? Glance.LeftShoulder : Glance.RightShoulder);
            if (started) GlanceStarted?.Invoke(side);
            else GlanceEnded?.Invoke(side);
        }
    }
}
