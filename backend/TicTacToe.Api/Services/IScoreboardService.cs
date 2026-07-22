using TicTacToe.Api.Models;

namespace TicTacToe.Api.Services;

public interface IScoreboardService
{
    Scoreboard GetScoreboard();
    void RecordXWin();
    void RecordOWin();
    void RecordDraw();
    void Reset();
}
