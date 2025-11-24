using TicTacToe.Core;

namespace TicTacToe.GameLogic
{
    /// <summary>
    /// Pure logic class - no Unity dependencies
    /// Manages the state of the 3x3 board
    /// </summary>
    public class BoardState
    {
        private CellState[] cells;
        public const int BOARD_SIZE = 9;

        public BoardState()
        {
            cells = new CellState[BOARD_SIZE];
            Reset();
        }

        public CellState GetCell(int index)
        {
            if (index < 0 || index >= BOARD_SIZE) return CellState.Empty;
            return cells[index];
        }

        public bool SetCell(int index, CellState state)
        {
            if (index < 0 || index >= BOARD_SIZE) return false;
            if (cells[index] != CellState.Empty) return false;

            cells[index] = state;
            return true;
        }

        public bool IsCellEmpty(int index)
        {
            return index >= 0 && index < BOARD_SIZE && cells[index] == CellState.Empty;
        }

        public bool IsBoardFull()
        {
            for (int i = 0; i < BOARD_SIZE; i++)
            {
                if (cells[i] == CellState.Empty) return false;
            }
            return true;
        }

        public CellState[] GetBoardCopy()
        {
            CellState[] copy = new CellState[BOARD_SIZE];
            cells.CopyTo(copy, 0);
            return copy;
        }

        public void Reset()
        {
            for (int i = 0; i < BOARD_SIZE; i++)
            {
                cells[i] = CellState.Empty;
            }
        }
    }
}
