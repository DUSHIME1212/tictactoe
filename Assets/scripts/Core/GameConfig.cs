using UnityEngine;

namespace TicTacToe.Core
{
    /// <summary>
    /// Singleton configuration that persists across scenes
    /// </summary>
    public class GameConfig : MonoBehaviour
    {
        public static GameConfig Instance { get; private set; }

        public GameMode GameMode { get; set; } = GameMode.HumanVsHuman;
        public AIDifficulty AIDifficulty { get; set; } = AIDifficulty.Medium;
        public bool SoundEnabled { get; set; } = true;

        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }
}