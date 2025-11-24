using TicTacToe.Core;

namespace TicTacToe.AI
{
    /// <summary>
    /// Strategy Pattern Interface for AI implementations
    /// </summary>
    public interface IAIStrategy
    {
        /// <summary>
        /// Determines the best move for the AI given the current board state
        /// </summary>
        /// <param name="boardState">Current state of all 9 cells</param>
        /// <returns>Index (0-8) of the cell to play, or -1 if no move available</returns>
        int GetAIMove(CellState[] boardState);
    }
}