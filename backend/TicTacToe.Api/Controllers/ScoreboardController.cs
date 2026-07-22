using Microsoft.AspNetCore.Mvc;
using TicTacToe.Api.Models;
using TicTacToe.Api.Services;

namespace TicTacToe.Api.Controllers;

[ApiController]
[Route("api/scoreboard")]
public class ScoreboardController : ControllerBase
{
    private readonly IScoreboardService _scoreboardService;

    public ScoreboardController(IScoreboardService scoreboardService)
    {
        _scoreboardService = scoreboardService;
    }

    /// <summary>Get the current session scoreboard (X wins, O wins, draws).</summary>
    [HttpGet]
    public ActionResult<ScoreboardDto> GetScoreboard()
    {
        var scoreboard = _scoreboardService.GetScoreboard();
        return Ok(ScoreboardDto.FromScoreboard(scoreboard));
    }

    /// <summary>Reset the scoreboard to zero.</summary>
    [HttpPost("reset")]
    public ActionResult<ScoreboardDto> ResetScoreboard()
    {
        _scoreboardService.Reset();
        var scoreboard = _scoreboardService.GetScoreboard();
        return Ok(ScoreboardDto.FromScoreboard(scoreboard));
    }
}
