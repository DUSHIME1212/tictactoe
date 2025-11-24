using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TicTacToe.Core;
using TicTacToe.GameLogic;
using TicTacToe.AI;
using TMPro;
using System.Collections;

namespace TicTacToe.UI
{
    public class GameController : MonoBehaviour
    {
        // Singleton instance
        private static GameController instance;
        
        [Header("UI References")]
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private CellController[] cells;
        [SerializeField] private GameObject[] strikethroughs;
        [SerializeField] private Button reloadButton;
        [SerializeField] private Button mainMenuButton;

        private GameManager gameManager;
        private bool waitingForAI = false;

        void Awake()
        {
            // Singleton enforcement
            if (instance != null && instance != this)
            {
                Debug.LogWarning($"[GameController] Destroying duplicate instance on {gameObject.name}");
                Destroy(gameObject);
                return;
            }
            
            instance = this;
        }

        void Start()
        {
            // Only initialize if this is the valid instance
            if (instance != this)
                return;
                
            InitializeGame();
            SubscribeToEvents();
            SetupUI();
        }

        void OnDestroy()
        {
            // Clear singleton reference
            if (instance == this)
            {
                instance = null;
            }
            
            // Unsubscribe from events
            GameEvents.OnCellChanged -= OnCellChanged;
            GameEvents.OnTurnChanged -= OnTurnChanged;
            GameEvents.OnGameEnded -= OnGameEnded;
            GameEvents.OnGameReset -= OnGameReset;
        }

        void InitializeGame()
        {
            GameMode mode = GameConfig.Instance != null ? 
                GameConfig.Instance.GameMode : GameMode.HumanVsHuman;
            
            IAIStrategy aiStrategy = null;
            if (mode == GameMode.HumanVsAI)
            {
                AIDifficulty difficulty = GameConfig.Instance != null ? 
                    GameConfig.Instance.AIDifficulty : AIDifficulty.Medium;
                aiStrategy = new RuleBasedAIStrategy(difficulty);
            }

            gameManager = new GameManager(mode, aiStrategy);

            // Validate cells array
            if (cells == null || cells.Length != 9)
            {
                Debug.LogError("[GameController] Cells array must have exactly 9 CellController elements!");
                return;
            }

            // Initialize cells
            for (int i = 0; i < cells.Length; i++)
            {
                if (cells[i] == null)
                {
                    Debug.LogError($"[GameController] Cell at index {i} is null!");
                    continue;
                }
                cells[i].Initialize(i, OnCellClicked);
            }

            UpdateTurnDisplay(CellState.X);
        }

        void SetupUI()
        {
            Debug.Log($"[GameController] Setting up UI for instance: {this.GetInstanceID()}");
            
            // Setup reload button
            if (reloadButton != null)
            {
                reloadButton.onClick.RemoveAllListeners();
                reloadButton.onClick.AddListener(OnReloadClicked);
            }
            else
            {
                Debug.LogError("[GameController] Reload button is not assigned!");
            }
            
            // Setup main menu button
            if (mainMenuButton != null)
            {
                mainMenuButton.onClick.RemoveAllListeners();
                mainMenuButton.onClick.AddListener(OnMainMenuClicked);
            }

            // Initialize strikethroughs
            if (strikethroughs != null && strikethroughs.Length == 8)
            {
                foreach (GameObject st in strikethroughs)
                {
                    if (st != null) st.SetActive(false);
                }
            }
            else
            {
                Debug.LogWarning("[GameController] Strikethroughs array should have 8 elements assigned!");
            }
        }

        void SubscribeToEvents()
        {
            GameEvents.OnCellChanged += OnCellChanged;
            GameEvents.OnTurnChanged += OnTurnChanged;
            GameEvents.OnGameEnded += OnGameEnded;
            GameEvents.OnGameReset += OnGameReset;
        }

        void OnCellClicked(int index)
        {
            if (waitingForAI) return;

            if (gameManager.MakeMove(index))
            {
                if (GameConfig.Instance != null && 
                    GameConfig.Instance.GameMode == GameMode.HumanVsAI && 
                    !gameManager.IsGameEnded())
                {
                    StartCoroutine(ExecuteAIMoveWithDelay());
                }
            }
        }

        IEnumerator ExecuteAIMoveWithDelay()
        {
            waitingForAI = true;
            yield return new WaitForSeconds(0.5f);
            gameManager.ExecuteAIMove();
            waitingForAI = false;
        }

        void OnCellChanged(int index, CellState state)
        {
            if (index >= 0 && index < cells.Length && cells[index] != null)
            {
                cells[index].SetSymbol(state);
            }
        }

        void OnTurnChanged(CellState currentPlayer)
        {
            UpdateTurnDisplay(currentPlayer);
        }

        void OnGameEnded(GameResult result, WinType winType)
        {
            if (titleText == null) return;

            switch (result)
            {
                case GameResult.XWins:
                    titleText.text = "Player X Wins!";
                    break;
                case GameResult.OWins:
                    titleText.text = "Player O Wins!";
                    break;
                case GameResult.Draw:
                    titleText.text = "It's a Draw!";
                    break;
            }

            if (winType != WinType.None)
            {
                ShowStrikethrough(winType);
            }
        }

        void OnGameReset()
        {
            foreach (CellController cell in cells)
            {
                if (cell != null) cell.Reset();
            }

            if (strikethroughs != null)
            {
                foreach (GameObject st in strikethroughs)
                {
                    if (st != null) st.SetActive(false);
                }
            }

            UpdateTurnDisplay(CellState.X);
            waitingForAI = false;
        }

        void UpdateTurnDisplay(CellState player)
        {
            if (titleText != null)
            {
                titleText.text = $"Player {player}'s Turn";
            }
        }

        void ShowStrikethrough(WinType winType)
        {
            int index = (int)winType - 1;
            if (strikethroughs != null && index >= 0 && index < strikethroughs.Length && strikethroughs[index] != null)
            {
                strikethroughs[index].SetActive(true);
            }
        }

        void OnReloadClicked()
        {
            Debug.Log("[GameController] Reload button clicked");
            gameManager?.ResetGame();
        }

        void OnMainMenuClicked()
        {
            Debug.Log("[GameController] Main menu button clicked");
            SceneManager.LoadScene("MainMenu");
        }
    }
}