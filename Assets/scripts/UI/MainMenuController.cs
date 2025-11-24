using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TicTacToe.Core;
using TicTacToe.Utilities;

namespace TicTacToe.UI
{
    public class MainMenuController : MonoBehaviour
    {
        [SerializeField] private Button playButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button quitButton;

        void Start()
        {
            // Ensure GameConfig exists
            if (GameConfig.Instance == null)
            {
                GameObject configObj = new GameObject("GameConfig");
                configObj.AddComponent<GameConfig>();
            }

            playButton.onClick.AddListener(OnPlayClicked);
            settingsButton.onClick.AddListener(OnSettingsClicked);
            
            if (quitButton != null)
            {
                quitButton.onClick.AddListener(OnQuitClicked);
                
                // Platform-specific UI: Hide quit button on WebGL
                #if UNITY_WEBGL
                quitButton.gameObject.SetActive(false);
                #endif
            }
        }

        void OnPlayClicked()
        {
            SceneManager.LoadScene("Game");
        }

        void OnSettingsClicked()
        {
            SceneManager.LoadScene("Settings");
        }

        void OnQuitClicked()
        {
            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
            #else
            Application.Quit();
            #endif
        }
    }
}