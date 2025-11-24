using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TicTacToe.Core;
using TMPro;

namespace TicTacToe.UI
{
    public class SettingsController : MonoBehaviour
    {
        [Header("UI Controls")]
        [SerializeField] private TMP_Dropdown gameModeDropdown;
        [SerializeField] private Slider difficultySlider;
        [SerializeField] private TMP_Text difficultyLabel;
        [SerializeField] private Toggle soundToggle;
        [SerializeField] private Button backButton;

        [Header("Platform Specific")]
        [SerializeField] private GameObject mobileOnlyPanel;

        void Start()
        {
            InitializeControls();
            LoadSettings();
            SetupListeners();
            ApplyPlatformSpecificUI();
        }

        void InitializeControls()
        {
            // Setup dropdown options
            gameModeDropdown.ClearOptions();
            gameModeDropdown.AddOptions(new System.Collections.Generic.List<string>
            {
                "Human vs Human",
                "Human vs AI"
            });

            // Setup slider
            difficultySlider.minValue = 0;
            difficultySlider.maxValue = 2;
            difficultySlider.wholeNumbers = true;
        }

        void LoadSettings()
        {
            if (GameConfig.Instance != null)
            {
                gameModeDropdown.value = (int)GameConfig.Instance.GameMode;
                difficultySlider.value = (int)GameConfig.Instance.AIDifficulty;
                soundToggle.isOn = GameConfig.Instance.SoundEnabled;
                UpdateDifficultyLabel((int)difficultySlider.value);
            }
        }

        void SetupListeners()
        {
            gameModeDropdown.onValueChanged.AddListener(OnGameModeChanged);
            difficultySlider.onValueChanged.AddListener(OnDifficultyChanged);
            soundToggle.onValueChanged.AddListener(OnSoundToggled);
            backButton.onClick.AddListener(OnBackClicked);
        }

        void ApplyPlatformSpecificUI()
        {
            #if UNITY_ANDROID || UNITY_IOS
            // Show mobile-specific UI
            if (mobileOnlyPanel != null)
                mobileOnlyPanel.SetActive(true);
            #else
            // Hide mobile UI on other platforms
            if (mobileOnlyPanel != null)
                mobileOnlyPanel.SetActive(false);
            #endif
        }

        void OnGameModeChanged(int value)
        {
            if (GameConfig.Instance != null)
            {
                GameConfig.Instance.GameMode = (GameMode)value;
            }
        }

        void OnDifficultyChanged(float value)
        {
            int difficulty = (int)value;
            UpdateDifficultyLabel(difficulty);
            
            if (GameConfig.Instance != null)
            {
                GameConfig.Instance.AIDifficulty = (AIDifficulty)difficulty;
            }
        }

        void UpdateDifficultyLabel(int value)
        {
            string[] labels = { "Easy", "Medium", "Hard" };
            if (difficultyLabel != null)
            {
                difficultyLabel.text = $"AI Difficulty: {labels[value]}";
            }
        }

        void OnSoundToggled(bool value)
        {
            if (GameConfig.Instance != null)
            {
                GameConfig.Instance.SoundEnabled = value;
            }
        }

        void OnBackClicked()
        {
            SceneManager.LoadScene("MainMenu");
        }
    }
}
