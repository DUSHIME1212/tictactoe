using TicTacToe.Core;

namespace TicTacToe.GameLogic
{
    /// <summary>
    /// Pure logic class - manages turn switching
    /// </summary>
    public class TurnManager
    {
        private CellState currentPlayer;

        public TurnManager()
        {
            Reset();
        }

        public CellState CurrentPlayer => currentPlayer;

        public void SwitchTurn()
        {
            currentPlayer = currentPlayer == CellState.X ? CellState.O : CellState.X;
            GameEvents.TurnChanged(currentPlayer);
        }

        public void Reset()
        {
            currentPlayer = CellState.X; // X always starts
            GameEvents.TurnChanged(currentPlayer);
        }
    }
}