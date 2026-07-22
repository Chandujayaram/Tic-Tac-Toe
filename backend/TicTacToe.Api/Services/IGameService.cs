using TicTacToe.Api.Models;

namespace TicTacToe.Api.Services;

public interface IGameService
{
    GameState CreateGame(GameMode mode);
    GameState? GetCurrentGame();
    (GameState? state, string? error) SubmitMove(int row, int col);
    (GameState? state, string? error) Undo();
    (GameState? state, string? error) ResetGame();
}
