namespace TicTacToe.Api.Models;

/// <summary>
/// The two possible marks placed on the board / players in the game.
/// </summary>
public enum Player
{
    X,
    O
}

/// <summary>
/// The mode a game session is played in.
/// </summary>
public enum GameMode
{
    TwoPlayer,
    Computer
}

/// <summary>
/// The current status of a game session.
/// </summary>
public enum GameStatus
{
    InProgress,
    Won,
    Draw
}

/// <summary>
/// A single recorded move in the move history.
/// </summary>
public class MoveRecord
{
    public int MoveNumber { get; set; }
    public Player Player { get; set; }
    public int Row { get; set; }
    public int Col { get; set; }
    public int CellIndex { get; set; }
}

/// <summary>
/// Full state of a single Tic Tac Toe game session, held in memory.
/// </summary>
public class GameState
{
    public string Id { get; set; } = Guid.NewGuid().ToString();

    // 9 cells, index = row * 3 + col. null = empty, otherwise "X" or "O".
    public string?[] Board { get; set; } = new string?[9];

    public Player CurrentPlayer { get; set; } = Player.X;

    public GameMode Mode { get; set; } = GameMode.TwoPlayer;

    public GameStatus Status { get; set; } = GameStatus.InProgress;

    public Player? Winner { get; set; }

    public List<int> WinningCells { get; set; } = new();

    public List<MoveRecord> MoveHistory { get; set; } = new();
}

/// <summary>
/// Session-level scoreboard, persists across game resets until explicitly reset.
/// </summary>
public class Scoreboard
{
    public int XWins { get; set; }
    public int OWins { get; set; }
    public int Draws { get; set; }
}
