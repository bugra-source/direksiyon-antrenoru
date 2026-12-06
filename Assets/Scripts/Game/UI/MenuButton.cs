using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Ehliyet.Game.UI
{
    /// <summary>Sürüş ekranından ana menüye döner.</summary>
    [RequireComponent(typeof(Button))]
    public sealed class MenuButton : MonoBehaviour
    {
        [SerializeField] private string menuScene = "MainMenu";

        private void Start() => GetComponent<Button>().onClick.AddListener(() => SceneManager.LoadScene(menuScene));
    }
}
