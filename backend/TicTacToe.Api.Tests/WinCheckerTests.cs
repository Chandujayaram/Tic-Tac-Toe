using TicTacToe.Api.Services;
using Xunit;

namespace TicTacToe.Api.Tests;

public class WinCheckerTests
{
    [Fact]
    public void GetWinningLine_DetectsRowWin()
    {
        var board = new string?[] { "X", "X", "X", null, "O", "O", null, null, null };
        var line = WinChecker.GetWinningLine(board, "X");
        Assert.NotNull(line);
        Assert.Equal(new[] { 0, 1, 2 }, line);
    }

    [Fact]
    public void GetWinningLine_DetectsColumnWin()
    {
        var board = new string?[] { "O", "X", null, "O", "X", null, "O", null, null };
        var line = WinChecker.GetWinningLine(board, "O");
        Assert.NotNull(line);
        Assert.Equal(new[] { 0, 3, 6 }, line);
    }

    [Fact]
    public void GetWinningLine_DetectsMainDiagonalWin()
    {
        var board = new string?[] { "X", "O", "O", null, "X", null, null, null, "X" };
        var line = WinChecker.GetWinningLine(board, "X");
        Assert.NotNull(line);
        Assert.Equal(new[] { 0, 4, 8 }, line);
    }

    [Fact]
    public void GetWinningLine_DetectsAntiDiagonalWin()
    {
        var board = new string?[] { null, "O", "X", "O", "X", null, "X", null, null };
        var line = WinChecker.GetWinningLine(board, "X");
        Assert.NotNull(line);
        Assert.Equal(new[] { 2, 4, 6 }, line);
    }

    [Fact]
    public void GetWinningLine_ReturnsNull_WhenNoWin()
    {
        var board = new string?[] { "X", "O", "X", "X", "O", "O", "O", "X", "X" };
        Assert.Null(WinChecker.GetWinningLine(board, "X"));
    }

    [Fact]
    public void IsBoardFull_ReturnsTrue_WhenAllCellsFilled()
    {
        var board = new string?[] { "X", "O", "X", "X", "O", "O", "O", "X", "X" };
        Assert.True(WinChecker.IsBoardFull(board));
    }

    [Fact]
    public void IsBoardFull_ReturnsFalse_WhenCellsEmpty()
    {
        var board = new string?[] { "X", "O", null, "X", "O", "O", "O", "X", "X" };
        Assert.False(WinChecker.IsBoardFull(board));
    }
}
