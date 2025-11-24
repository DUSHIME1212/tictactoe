using TicTacToe.Core;
using TicTacToe.AI;

namespace TicTacToe.GameLogic
{
    /// <summary>
    /// Core game manager - coordinates all game logic
    /// No direct Unity dependencies
    /// </summary>
    public class GameManager
    {
        private BoardState boardState;
        private TurnManager turnManager;
        private IAIStrategy aiStrategy;
        private GameMode gameMode;
        private bool gameEnded;

        public GameManager(GameMode mode, IAIStrategy aiStrategy = null)
        {
            this.boardState = new BoardState();
            this.turnManager = new TurnManager();
            this.gameMode = mode;
            this.aiStrategy = aiStrategy;
            this.gameEnded = false;
        }

        public bool MakeMove(int cellIndex)
        {
            if (gameEnded) return false;
            if (!boardState.IsCellEmpty(cellIndex)) return false;

            // Place the move
            CellState currentPlayer = turnManager.CurrentPlayer;
            boardState.SetCell(cellIndex, currentPlayer);
            GameEvents.CellChanged(cellIndex, currentPlayer);

            // Check for win or draw
            if (CheckEndConditions()) return true;

            // Switch turns
            turnManager.SwitchTurn();

            // If AI mode and it's O's turn, trigger AI move
            if (gameMode == GameMode.HumanVsAI && turnManager.CurrentPlayer == CellState.O)
            {
                return true; // AI will move in next frame
            }

            return true;
        }

        public void ExecuteAIMove()
        {
            if (gameEnded) return;
            if (gameMode != GameMode.HumanVsAI) return;
            if (turnManager.CurrentPlayer != CellState.O) return;
            if (aiStrategy == null) return;

            int aiMove = aiStrategy.GetAIMove(boardState.GetBoardCopy());
            if (aiMove >= 0 && aiMove < BoardState.BOARD_SIZE)
            {
                boardState.SetCell(aiMove, CellState.O);
                GameEvents.CellChanged(aiMove, CellState.O);

                if (!CheckEndConditions())
                {
                    turnManager.SwitchTurn();
                }
            }
        }

        private bool CheckEndConditions()
        {
            CellState[] board = boardState.GetBoardCopy();
            (GameResult result, WinType winType) = WinChecker.CheckWin(board);

            if (result != GameResult.None)
            {
                gameEnded = true;
                GameEvents.GameEnded(result, winType);
                return true;
            }

            if (boardState.IsBoardFull())
            {
                gameEnded = true;
                GameEvents.GameEnded(GameResult.Draw, WinType.None);
                return true;
            }

            return false;
        }

        public void ResetGame()
        {
            boardState.Reset();
            turnManager.Reset();
            gameEnded = false;
            GameEvents.GameReset();
        }

        public bool IsGameEnded() => gameEnded;
        public CellState GetCurrentPlayer() => turnManager.CurrentPlayer;
    }
}
