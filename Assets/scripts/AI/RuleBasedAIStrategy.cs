using System.Collections.Generic;
using TicTacToe.Core;
using UnityEngine;

namespace TicTacToe.AI
{
    /// <summary>
    /// Rule-Based AI Strategy Implementation
    /// 
    /// Algorithm Design:
    /// 1. WIN: Check if AI can win in the next move - if yes, take it
    /// 2. BLOCK: Check if opponent can win in next move - if yes, block it
    /// 3. RANDOM: Otherwise, select a random available cell
    /// 
    /// This creates an AI that is challenging but not unbeatable, providing
    /// a good gameplay experience for human players.
    /// </summary>
    public class RuleBasedAIStrategy : IAIStrategy
    {
        private AIDifficulty difficulty;
        private System.Random random;

        public RuleBasedAIStrategy(AIDifficulty difficulty)
        {
            this.difficulty = difficulty;
            this.random = new System.Random();
        }

        public int GetAIMove(CellState[] boardState)
        {
            // Get all empty cells
            List<int> emptyCells = GetEmptyCells(boardState);
            if (emptyCells.Count == 0) return -1;

            // Difficulty-based decision making
            switch (difficulty)
            {
                case AIDifficulty.Hard:
                    return GetHardMove(boardState, emptyCells);
                case AIDifficulty.Medium:
                    return GetMediumMove(boardState, emptyCells);
                case AIDifficulty.Easy:
                default:
                    return GetEasyMove(emptyCells);
            }
        }

        /// <summary>
        /// Hard AI: Always plays optimally (Win → Block → Center → Corner → Random)
        /// </summary>
        private int GetHardMove(CellState[] boardState, List<int> emptyCells)
        {
            // Step 1: Check for winning move
            int winMove = FindWinningMove(boardState, CellState.O);
            if (winMove != -1) return winMove;

            // Step 2: Block opponent's winning move
            int blockMove = FindWinningMove(boardState, CellState.X);
            if (blockMove != -1) return blockMove;

            // Step 3: Take center if available
            if (boardState[4] == CellState.Empty) return 4;

            // Step 4: Take a corner if available
            int[] corners = { 0, 2, 6, 8 };
            List<int> availableCorners = new List<int>();
            foreach (int corner in corners)
            {
                if (boardState[corner] == CellState.Empty)
                    availableCorners.Add(corner);
            }
            if (availableCorners.Count > 0)
                return availableCorners[random.Next(availableCorners.Count)];

            // Step 5: Take any available cell
            return emptyCells[random.Next(emptyCells.Count)];
        }

        /// <summary>
        /// Medium AI: 70% optimal play, 30% random
        /// </summary>
        private int GetMediumMove(CellState[] boardState, List<int> emptyCells)
        {
            if (random.NextDouble() < 0.7)
            {
                return GetHardMove(boardState, emptyCells);
            }
            return GetEasyMove(emptyCells);
        }

        /// <summary>
        /// Easy AI: Completely random moves
        /// </summary>
        private int GetEasyMove(List<int> emptyCells)
        {
            return emptyCells[random.Next(emptyCells.Count)];
        }

        /// <summary>
        /// Finds a winning move for the specified player
        /// </summary>
        private int FindWinningMove(CellState[] boardState, CellState player)
        {
            List<int> emptyCells = GetEmptyCells(boardState);

            foreach (int cell in emptyCells)
            {
                // Simulate placing the piece
                CellState[] testBoard = (CellState[])boardState.Clone();
                testBoard[cell] = player;

                // Check if this move wins
                var (result, winType) = CheckWin(testBoard);
                bool isWin = (player == CellState.X && result == GameResult.XWins) ||
                             (player == CellState.O && result == GameResult.OWins);

                if (isWin) return cell;
            }

            return -1;

            // Local function to evaluate the board in place of missing WinChecker
            (GameResult, WinType) CheckWin(CellState[] board)
            {
                int[][] lines = new int[][]
                {
                    new int[] {0,1,2},
                    new int[] {3,4,5},
                    new int[] {6,7,8},
                    new int[] {0,3,6},
                    new int[] {1,4,7},
                    new int[] {2,5,8},
                    new int[] {0,4,8},
                    new int[] {2,4,6},
                };

                foreach (var line in lines)
                {
                    CellState a = board[line[0]];
                    CellState b = board[line[1]];
                    CellState c = board[line[2]];

                    if (a != CellState.Empty && a == b && b == c)
                    {
                        if (a == CellState.X)
                            return (GameResult.XWins, default(WinType));
                        else
                            return (GameResult.OWins, default(WinType));
                    }
                }

                // No win found
                return (default(GameResult), default(WinType));
            }
        }

        private List<int> GetEmptyCells(CellState[] boardState)
        {
            List<int> empty = new List<int>();
            for (int i = 0; i < boardState.Length; i++)
            {
                if (boardState[i] == CellState.Empty)
                    empty.Add(i);
            }
            return empty;
        }
    }
}
