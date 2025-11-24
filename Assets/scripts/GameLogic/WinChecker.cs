using TicTacToe.Core;

namespace TicTacToe.GameLogic
{
    /// <summary>
    /// Pure logic class - checks for winning conditions
    /// </summary>
    public class WinChecker
    {
        private static readonly int[][] WinPatterns = new int[][]
        {
            new int[] { 0, 1, 2 }, // Row 0
            new int[] { 3, 4, 5 }, // Row 1
            new int[] { 6, 7, 8 }, // Row 2
            new int[] { 0, 3, 6 }, // Col 0
            new int[] { 1, 4, 7 }, // Col 1
            new int[] { 2, 5, 8 }, // Col 2
            new int[] { 0, 4, 8 }, // Diagonal Main
            new int[] { 2, 4, 6 }  // Diagonal Anti
        };

        private static readonly WinType[] WinTypes = new WinType[]
        {
            WinType.Row0, WinType.Row1, WinType.Row2,
            WinType.Col0, WinType.Col1, WinType.Col2,
            WinType.DiagonalMain, WinType.DiagonalAnti
        };

        public static (GameResult result, WinType winType) CheckWin(CellState[] board)
        {
            // Check all win patterns
            for (int i = 0; i < WinPatterns.Length; i++)
            {
                int[] pattern = WinPatterns[i];
                CellState first = board[pattern[0]];

                if (first == CellState.Empty) continue;

                if (board[pattern[1]] == first && board[pattern[2]] == first)
                {
                    GameResult result = first == CellState.X ? GameResult.XWins : GameResult.OWins;
                    return (result, WinTypes[i]);
                }
            }

            return (GameResult.None, WinType.None);
        }

        /// <summary>
        /// Get the cell indices for a specific win type
        /// </summary>
        public static int[] GetWinPatternIndices(WinType winType)
        {
            int index = (int)winType - 1; // Adjust for None = 0
            if (index >= 0 && index < WinPatterns.Length)
            {
                return WinPatterns[index];
            }
            return new int[0];
        }
    }
}