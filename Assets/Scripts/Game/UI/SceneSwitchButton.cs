using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Ehliyet.Game.UI
{
    /// <summary>Geçici sahne geçişi (menü gelene kadar).</summary>
    [RequireComponent(typeof(Button))]
    public sealed class SceneSwitchButton : MonoBehaviour
    {
        [SerializeField] private string sceneName;

        private void Start() => GetComponent<Button>().onClick.AddListener(() => SceneManager.LoadScene(sceneName));
    }
}
