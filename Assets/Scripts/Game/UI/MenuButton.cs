using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Ehliyet.Game.UI
{
    /// <summary>Sürüş ekranından ana menüye döner (düğme; istenirse Android geri tuşu).</summary>
    [RequireComponent(typeof(Button))]
    public sealed class MenuButton : MonoBehaviour
    {
        [SerializeField] private string menuScene = "MainMenu";
        [Tooltip("Geri tuşunu da dinler. Sahnede yalnız bir düğmede açık olmalı.")]
        [SerializeField] private bool handleBackKey;

        private void Start() => GetComponent<Button>().onClick.AddListener(Open);

        private void Update()
        {
            if (handleBackKey && BackKey.WasPressed) Open();
        }

        private void Open() => SceneManager.LoadScene(menuScene);
    }
}
