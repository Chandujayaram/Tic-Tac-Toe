using TicTacToe.Api.Models;

namespace TicTacToe.Api.Services;

/// <summary>
/// Holds the session-level scoreboard in memory. Registered as a singleton so the
/// same scoreboard instance is shared across all requests for the lifetime of the process.
/// </summary>
public class ScoreboardService : IScoreboardService
{
    private readonly object _lock = new();
    private readonly Scoreboard _scoreboard = new();

    public Scoreboard GetScoreboard()
    {
        lock (_lock)
        {
            return new Scoreboard
            {
                XWins = _scoreboard.XWins,
                OWins = _scoreboard.OWins,
                Draws = _scoreboard.Draws
            };
        }
    }

    public void RecordXWin()
    {
        lock (_lock) { _scoreboard.XWins++; }
    }

    public void RecordOWin()
    {
        lock (_lock) { _scoreboard.OWins++; }
    }

    public void RecordDraw()
    {
        lock (_lock) { _scoreboard.Draws++; }
    }

    public void Reset()
    {
        lock (_lock)
        {
            _scoreboard.XWins = 0;
            _scoreboard.OWins = 0;
            _scoreboard.Draws = 0;
        }
    }
}
