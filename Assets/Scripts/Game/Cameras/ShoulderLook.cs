using System;
using Ehliyet.Game.Simulation;
using Ehliyet.Game.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Ehliyet.Game.Cameras
{
    public enum ShoulderSide { Left, Right }

    /// <summary>
    /// "Sol omuz" / "Sağ omuz" düğmeleri: basılı tutulunca baş o yana döner, bırakılınca öne döner.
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

        private HeadTurn _turn;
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
            view.Changed += ApplyView;
            ApplyView();
        }

        private void OnDestroy()
        {
            if (view != null) view.Changed -= ApplyView;
        }

        // Düğmeler yalnız kabin görünümünde; üstten bakışa geçince baş öne döner.
        private void ApplyView()
        {
            leftButton.gameObject.SetActive(view.IsCabin);
            rightButton.gameObject.SetActive(view.IsCabin);
        }

        private void Update()
        {
            var cabin = view.CabinMode;
            if (cabin == null) return;

            var left = leftButton.IsHeld;
            var right = rightButton.IsHeld;
            if (left != _leftHeld) Notify(ShoulderSide.Left, left);
            if (right != _rightHeld) Notify(ShoulderSide.Right, right);
            _leftHeld = left;
            _rightHeld = right;

            _turn.Step(Time.unscaledDeltaTime, left, right);
            cabin.HeadYaw = _turn.Yaw;
        }

        private void Notify(ShoulderSide side, bool started)
        {
            if (started) GlanceStarted?.Invoke(side);
            else GlanceEnded?.Invoke(side);
        }
    }
}
