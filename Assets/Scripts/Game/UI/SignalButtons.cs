using Ehliyet.Core.Audio;
using Ehliyet.Core.Vehicles;
using Ehliyet.Game.Simulation;
using UnityEngine;
using UnityEngine.UI;

namespace Ehliyet.Game.UI
{
    /// <summary>
    /// Sol ve sağ sinyal düğmeleri: dokununca aç/kapa, açıkken yanıp söner ve tık sesi çıkar.
    /// Kendiliğinden kapanma Core'da (<see cref="TurnSignal"/>); burası yalnız gösterir.
    /// </summary>
    public sealed class SignalButtons : MonoBehaviour
    {
        [SerializeField] private SimulationRunner runner;
        [SerializeField] private TapButton leftButton;
        [SerializeField] private TapButton rightButton;
        [Tooltip("Tık sesinin ayarı (signal-sound.json).")]
        [SerializeField] private TextAsset soundJson;
        [SerializeField] private Color offColor = new Color(0.12f, 0.16f, 0.27f, 0.95f);
        [SerializeField] private Color litColor = new Color(0.98f, 0.75f, 0.14f, 1f);
        [SerializeField] private Color offTextColor = Color.white;
        [SerializeField] private Color litTextColor = new Color(0.08f, 0.1f, 0.18f, 1f);

        private AudioSource _audio;
        private AudioClip _click;
        private Image _leftImage;
        private Image _rightImage;
        private Text _leftText;
        private Text _rightText;
        private bool _wasLit;

        private void Start()
        {
            _leftImage = leftButton.GetComponent<Image>();
            _rightImage = rightButton.GetComponent<Image>();
            _leftText = leftButton.GetComponentInChildren<Text>();
            _rightText = rightButton.GetComponentInChildren<Text>();
            _leftText.text = runner.Localizer.Get("control.signal_left");
            _rightText.text = runner.Localizer.Get("control.signal_right");

            var sound = ClickSound.Load(soundJson.text, soundJson.name);
            var samples = ClickSound.Render(sound);
            _click = AudioClip.Create("signal-click", samples.Length, 1, sound.SampleRate, false);
            _click.SetData(samples, 0);
            _audio = gameObject.AddComponent<AudioSource>();
            _audio.playOnAwake = false;
        }

        private void Update()
        {
            // Dokunuş her zaman tüketilir; gösterim sırasında sürücü girdisi sayılmaz.
            var left = leftButton.TryConsume();
            var right = rightButton.TryConsume();
            if (runner.IsReplaying) return;
            if (left) runner.Scene.ToggleSignal(SignalSide.Left);
            if (right) runner.Scene.ToggleSignal(SignalSide.Right);
        }

        private void LateUpdate()
        {
            var signal = runner.Scene.Signal;
            var lit = signal.Lit;
            Paint(_leftImage, _leftText, lit && signal.Side == SignalSide.Left);
            Paint(_rightImage, _rightText, lit && signal.Side == SignalSide.Right);

            // Röle her yanışta ve sönüşte tıklar.
            if (lit != _wasLit && signal.Side != SignalSide.None) _audio.PlayOneShot(_click);
            _wasLit = lit;
        }

        private void Paint(Image image, Text label, bool lit)
        {
            image.color = lit ? litColor : offColor;
            label.color = lit ? litTextColor : offTextColor;
        }
    }
}
