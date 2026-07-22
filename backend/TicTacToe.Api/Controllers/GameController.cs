using Microsoft.AspNetCore.Mvc;
using TicTacToe.Api.Models;
using TicTacToe.Api.Services;

namespace TicTacToe.Api.Controllers;

[ApiController]
[Route("api/game")]
public class GameController : ControllerBase
{
    private readonly IGameService _gameService;

    public GameController(IGameService gameService)
    {
        _gameService = gameService;
    }

    /// <summary>Create a new game session. Body: { "mode": "TwoPlayer" | "Computer" }</summary>
    [HttpPost]
    public ActionResult<GameStateDto> CreateGame([FromBody] CreateGameRequest request)
    {
        if (!Enum.TryParse<GameMode>(request.Mode, ignoreCase: true, out var mode))
        {
            return BadRequest(new { error = "Mode must be 'TwoPlayer' or 'Computer'." });
        }

        var game = _gameService.CreateGame(mode);
        return Ok(GameStateDto.FromGameState(game));
    }

    /// <summary>Get the current active game.</summary>
    [HttpGet]
    public ActionResult<GameStateDto> GetCurrentGame()
    {
        var game = _gameService.GetCurrentGame();
        if (game is null)
        {
            return NotFound(new { error = "No active game. Create a game first." });
        }
        return Ok(GameStateDto.FromGameState(game));
    }

    /// <summary>Submit a move. Body: { "row": 0-2, "col": 0-2 }</summary>
    [HttpPost("move")]
    public ActionResult<GameStateDto> SubmitMove([FromBody] MoveRequest request)
    {
        var (state, error) = _gameService.SubmitMove(request.Row, request.Col);

        if (state is null)
        {
            return NotFound(new { error });
        }

        // Invalid moves (occupied cell, out of bounds, game already completed) are
        // returned with the unchanged state plus an explanatory error message,
        // rather than an HTTP error, so the frontend can display it inline.
        return Ok(GameStateDto.FromGameState(state, error));
    }

    /// <summary>Undo the last move (or last two moves in Computer mode).</summary>
    [HttpPost("undo")]
    public ActionResult<GameStateDto> Undo()
    {
        var (state, error) = _gameService.Undo();

        if (state is null)
        {
            return NotFound(new { error });
        }

        return Ok(GameStateDto.FromGameState(state, error));
    }

    /// <summary>Reset the current game (board, history, status) while keeping the scoreboard.</summary>
    [HttpPost("reset")]
    public ActionResult<GameStateDto> ResetGame()
    {
        var (state, error) = _gameService.ResetGame();

        if (state is null)
        {
            return NotFound(new { error });
        }

        return Ok(GameStateDto.FromGameState(state));
    }
}
