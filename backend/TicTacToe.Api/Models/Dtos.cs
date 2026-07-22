namespace TicTacToe.Api.Models;

public class CreateGameRequest
{
    /// <summary>"TwoPlayer" or "Computer"</summary>
    public string Mode { get; set; } = "TwoPlayer";
}

public class MoveRequest
{
    public int Row { get; set; }
    public int Col { get; set; }
}

public class MoveRecordDto
{
    public int MoveNumber { get; set; }
    public string Player { get; set; } = string.Empty;
    public int Row { get; set; }
    public int Col { get; set; }
}

public class GameStateDto
{
    public string Id { get; set; } = string.Empty;
    public string?[] Board { get; set; } = new string?[9];
    public string CurrentPlayer { get; set; } = string.Empty;
    public string Mode { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? Winner { get; set; }
    public List<int> WinningCells { get; set; } = new();
    public List<MoveRecordDto> MoveHistory { get; set; } = new();
    public string? Error { get; set; }

    public static GameStateDto FromGameState(GameState state, string? error = null)
    {
        return new GameStateDto
        {
            Id = state.Id,
            Board = state.Board,
            CurrentPlayer = state.CurrentPlayer.ToString(),
            Mode = state.Mode.ToString(),
            Status = state.Status.ToString(),
            Winner = state.Winner?.ToString(),
            WinningCells = state.WinningCells,
            MoveHistory = state.MoveHistory.Select(m => new MoveRecordDto
            {
                MoveNumber = m.MoveNumber,
                Player = m.Player.ToString(),
                Row = m.Row,
                Col = m.Col
            }).ToList(),
            Error = error
        };
    }
}

public class ScoreboardDto
{
    public int XWins { get; set; }
    public int OWins { get; set; }
    public int Draws { get; set; }

    public static ScoreboardDto FromScoreboard(Scoreboard scoreboard)
    {
        return new ScoreboardDto
        {
            XWins = scoreboard.XWins,
            OWins = scoreboard.OWins,
            Draws = scoreboard.Draws
        };
    }
}
