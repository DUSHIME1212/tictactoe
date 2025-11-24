namespace TicTacToe.Core
{
    public enum CellState
    {
        Empty,
        X,
        O
    }

    public enum GameMode
    {
        HumanVsHuman,
        HumanVsAI
    }

    public enum GameResult
    {
        None,
        XWins,
        OWins,
        Draw
    }

    public enum WinType
    {
        None,
        Row0,
        Row1,
        Row2,
        Col0,
        Col1,
        Col2,
        DiagonalMain,
        DiagonalAnti
    }

    public enum AIDifficulty
    {
        Easy,
        Medium,
        Hard
    }
}