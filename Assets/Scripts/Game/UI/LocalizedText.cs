using Ehliyet.Game.Simulation;
using UnityEngine;
using UnityEngine.UI;

namespace Ehliyet.Game.UI
{
    /// <summary>Sabit bir etiketi dil dosyasındaki anahtarından doldurur.</summary>
    [RequireComponent(typeof(Text))]
    public sealed class LocalizedText : MonoBehaviour
    {
        [SerializeField] private SimulationRunner runner;
        [SerializeField] private string key;

        private void Start() => GetComponent<Text>().text = runner.Localizer.Get(key);
    }
}
