using System;

namespace TicTacToe.Core
{
    /// <summary>
    /// Observer pattern implementation for game state changes
    /// </summary>
    public static class GameEvents
    {
        public static event Action<int, CellState> OnCellChanged;
        public static event Action<CellState> OnTurnChanged;
        public static event Action<GameResult, WinType> OnGameEnded;
        public static event Action OnGameReset;

        public static void CellChanged(int index, CellState state)
        {
            OnCellChanged?.Invoke(index, state);
        }

        public static void TurnChanged(CellState currentPlayer)
        {
            OnTurnChanged?.Invoke(currentPlayer);
        }

        public static void GameEnded(GameResult result, WinType winType)
        {
            OnGameEnded?.Invoke(result, winType);
        }

        public static void GameReset()
        {
            OnGameReset?.Invoke();
        }
    }
}