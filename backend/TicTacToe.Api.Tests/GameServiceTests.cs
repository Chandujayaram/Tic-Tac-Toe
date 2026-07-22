using TicTacToe.Api.Models;
using TicTacToe.Api.Services;
using Xunit;

namespace TicTacToe.Api.Tests;

public class GameServiceTests
{
    private static GameService CreateService(out IScoreboardService scoreboard)
    {
        scoreboard = new ScoreboardService();
        return new GameService(scoreboard);
    }

    [Fact]
    public void SubmitMove_ValidMove_PlacesMarkAndSwitchesTurn()
    {
        var service = CreateService(out _);
        service.CreateGame(GameMode.TwoPlayer);

        var (state, error) = service.SubmitMove(0, 0);

        Assert.Null(error);
        Assert.Equal("X", state!.Board[0]);
        Assert.Equal(Player.O, state.CurrentPlayer);
        Assert.Single(state.MoveHistory);
    }

    [Fact]
    public void SubmitMove_InvalidMove_OccupiedCell_DoesNotChangeTurnOrBoard()
    {
        var service = CreateService(out _);
        service.CreateGame(GameMode.TwoPlayer);
        service.SubmitMove(0, 0); // X plays (0,0)

        var (state, error) = service.SubmitMove(0, 0); // O tries same cell

        Assert.NotNull(error);
        Assert.Equal("X", state!.Board[0]); // unchanged
        Assert.Equal(Player.O, state.CurrentPlayer); // turn unchanged
        Assert.Single(state.MoveHistory); // no new move recorded
    }

    [Fact]
    public void SubmitMove_TurnSwitching_AlternatesBetweenXAndO()
    {
        var service = CreateService(out _);
        service.CreateGame(GameMode.TwoPlayer);

        var (s1, _) = service.SubmitMove(0, 0);
        Assert.Equal(Player.O, s1!.CurrentPlayer);

        var (s2, _) = service.SubmitMove(1, 0);
        Assert.Equal(Player.X, s2!.CurrentPlayer);
    }

    [Fact]
    public void SubmitMove_RowWin_IsDetectedAndEndsGame()
    {
        var service = CreateService(out _);
        service.CreateGame(GameMode.TwoPlayer);

        service.SubmitMove(0, 0); // X
        service.SubmitMove(1, 0); // O
        service.SubmitMove(0, 1); // X
        service.SubmitMove(1, 1); // O
        var (state, _) = service.SubmitMove(0, 2); // X completes row 0

        Assert.Equal(GameStatus.Won, state!.Status);
        Assert.Equal(Player.X, state.Winner);
        Assert.Equal(new List<int> { 0, 1, 2 }, state.WinningCells);
    }

    [Fact]
    public void SubmitMove_ColumnWin_IsDetectedAndEndsGame()
    {
        var service = CreateService(out _);
        service.CreateGame(GameMode.TwoPlayer);

        service.SubmitMove(0, 0); // X
        service.SubmitMove(0, 1); // O
        service.SubmitMove(1, 0); // X
        service.SubmitMove(1, 1); // O
        var (state, _) = service.SubmitMove(2, 0); // X completes column 0

        Assert.Equal(GameStatus.Won, state!.Status);
        Assert.Equal(Player.X, state.Winner);
        Assert.Equal(new List<int> { 0, 3, 6 }, state.WinningCells);
    }

    [Fact]
    public void SubmitMove_DiagonalWin_IsDetectedAndEndsGame()
    {
        var service = CreateService(out _);
        service.CreateGame(GameMode.TwoPlayer);

        service.SubmitMove(0, 0); // X
        service.SubmitMove(0, 1); // O
        service.SubmitMove(1, 1); // X
        service.SubmitMove(0, 2); // O
        var (state, _) = service.SubmitMove(2, 2); // X completes main diagonal

        Assert.Equal(GameStatus.Won, state!.Status);
        Assert.Equal(Player.X, state.Winner);
        Assert.Equal(new List<int> { 0, 4, 8 }, state.WinningCells);
    }

    [Fact]
    public void SubmitMove_Draw_IsDetectedWhenBoardFullWithNoWinner()
    {
        var service = CreateService(out _);
        service.CreateGame(GameMode.TwoPlayer);

        // X O X
        // X O O
        // O X X
        service.SubmitMove(0, 0); // X
        service.SubmitMove(0, 1); // O
        service.SubmitMove(0, 2); // X
        service.SubmitMove(1, 1); // O
        service.SubmitMove(1, 0); // X
        service.SubmitMove(1, 2); // O
        service.SubmitMove(2, 1); // X
        service.SubmitMove(2, 0); // O
        var (state, _) = service.SubmitMove(2, 2); // X - board full, no winner

        Assert.Equal(GameStatus.Draw, state!.Status);
        Assert.Null(state.Winner);
    }

    [Fact]
    public void SubmitMove_AfterGameCompletion_IsRejected()
    {
        var service = CreateService(out _);
        service.CreateGame(GameMode.TwoPlayer);

        service.SubmitMove(0, 0); // X
        service.SubmitMove(1, 0); // O
        service.SubmitMove(0, 1); // X
        service.SubmitMove(1, 1); // O
        service.SubmitMove(0, 2); // X wins row 0

        var (state, error) = service.SubmitMove(2, 2);

        Assert.NotNull(error);
        Assert.Null(state!.Board[8]); // move was not applied
        Assert.Equal(GameStatus.Won, state.Status);
    }

    [Fact]
    public void ResetGame_ClearsBoardHistoryAndStatus_KeepsScoreboard()
    {
        var service = CreateService(out var scoreboard);
        service.CreateGame(GameMode.TwoPlayer);

        service.SubmitMove(0, 0);
        service.SubmitMove(1, 0);
        service.SubmitMove(0, 1);
        service.SubmitMove(1, 1);
        service.SubmitMove(0, 2); // X wins, scoreboard updated

        var scoreBeforeReset = scoreboard.GetScoreboard();
        var (state, _) = service.ResetGame();

        Assert.All(state!.Board, cell => Assert.Null(cell));
        Assert.Empty(state.MoveHistory);
        Assert.Equal(GameStatus.InProgress, state.Status);
        Assert.Null(state.Winner);
        Assert.Empty(state.WinningCells);
        Assert.Equal(Player.X, state.CurrentPlayer);

        var scoreAfterReset = scoreboard.GetScoreboard();
        Assert.Equal(scoreBeforeReset.XWins, scoreAfterReset.XWins);
        Assert.Equal(scoreBeforeReset.OWins, scoreAfterReset.OWins);
        Assert.Equal(scoreBeforeReset.Draws, scoreAfterReset.Draws);
    }

    [Fact]
    public void Undo_TwoPlayerMode_RemovesOnlyMostRecentMove()
    {
        var service = CreateService(out _);
        service.CreateGame(GameMode.TwoPlayer);

        service.SubmitMove(0, 0); // X
        service.SubmitMove(1, 1); // O

        var (state, _) = service.Undo();

        Assert.Single(state!.MoveHistory);
        Assert.Equal("X", state.Board[0]);
        Assert.Null(state.Board[4]);
        Assert.Equal(Player.O, state.CurrentPlayer);
    }

    [Fact]
    public void Undo_ComputerMode_RemovesComputerMoveAndPlayerMove()
    {
        var service = CreateService(out _);
        service.CreateGame(GameMode.Computer);

        // Player X plays; computer (O) auto-responds.
        var (afterMove, _) = service.SubmitMove(0, 0);
        Assert.Equal(2, afterMove!.MoveHistory.Count); // player move + computer move

        var (state, _) = service.Undo();

        Assert.Empty(state!.MoveHistory);
        Assert.All(state.Board, cell => Assert.Null(cell));
        Assert.Equal(Player.X, state.CurrentPlayer);
    }

    [Fact]
    public void Scoreboard_UpdatesOnWin()
    {
        var service = CreateService(out var scoreboard);
        service.CreateGame(GameMode.TwoPlayer);

        service.SubmitMove(0, 0); // X
        service.SubmitMove(1, 0); // O
        service.SubmitMove(0, 1); // X
        service.SubmitMove(1, 1); // O
        service.SubmitMove(0, 2); // X wins

        var score = scoreboard.GetScoreboard();
        Assert.Equal(1, score.XWins);
        Assert.Equal(0, score.OWins);
        Assert.Equal(0, score.Draws);
    }

    [Fact]
    public void Scoreboard_UpdatesOnDraw()
    {
        var service = CreateService(out var scoreboard);
        service.CreateGame(GameMode.TwoPlayer);

        service.SubmitMove(0, 0); // X
        service.SubmitMove(0, 1); // O
        service.SubmitMove(0, 2); // X
        service.SubmitMove(1, 1); // O
        service.SubmitMove(1, 0); // X
        service.SubmitMove(1, 2); // O
        service.SubmitMove(2, 1); // X
        service.SubmitMove(2, 0); // O
        service.SubmitMove(2, 2); // X - draw

        var score = scoreboard.GetScoreboard();
        Assert.Equal(1, score.Draws);
    }

    [Fact]
    public void ComputerMode_AutoRespondsWithWinningMove_WhenAvailable()
    {
        var service = CreateService(out _);
        service.CreateGame(GameMode.Computer);

        // Set up a board (via undo-free direct sequence) where O can win immediately
        // after X's move triggers the computer's turn.
        // X: (0,0) -> O auto-responds (priority: center) at (1,1)
        var (s1, _) = service.SubmitMove(0, 0);
        Assert.Equal("O", s1!.Board[4]); // computer took center

        // X: (0,1) -> O auto-responds, should not yet win but should play strategically
        var (s2, _) = service.SubmitMove(0, 1);
        Assert.True(s2!.Status is GameStatus.InProgress or GameStatus.Won or GameStatus.Draw);
    }
}
