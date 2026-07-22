using TicTacToe.Api.Services;
using Xunit;

namespace TicTacToe.Api.Tests;

public class ComputerPlayerTests
{
    [Fact]
    public void ChooseMove_PlaysWinningMove_WhenAvailable()
    {
        // O has two in a row (0,1) and can win at index 2.
        var board = new string?[] { "O", "O", null, "X", "X", null, null, null, null };
        var move = ComputerPlayer.ChooseMove(board, computerMark: "O", opponentMark: "X");
        Assert.Equal(2, move);
    }

    [Fact]
    public void ChooseMove_BlocksOpponentWinningMove_WhenNoWinAvailable()
    {
        // X threatens to win at index 2 (row 0). O has no winning move of its own.
        var board = new string?[] { "X", "X", null, null, "O", null, null, null, null };
        var move = ComputerPlayer.ChooseMove(board, computerMark: "O", opponentMark: "X");
        Assert.Equal(2, move);
    }

    [Fact]
    public void ChooseMove_TakesCenter_WhenNoWinOrBlockNeeded()
    {
        var board = new string?[] { "X", null, null, null, null, null, null, null, null };
        var move = ComputerPlayer.ChooseMove(board, computerMark: "O", opponentMark: "X");
        Assert.Equal(4, move);
    }

    [Fact]
    public void ChooseMove_TakesCorner_WhenCenterUnavailable()
    {
        var board = new string?[] { null, null, null, null, "X", null, null, null, null };
        var move = ComputerPlayer.ChooseMove(board, computerMark: "O", opponentMark: "X");
        Assert.Contains(move, new[] { 0, 2, 6, 8 });
    }

    [Fact]
    public void ChooseMove_TakesAnyAvailableCell_WhenCenterAndCornersUnavailable()
    {
        // Only one empty cell remains (an edge, index 7); it must be chosen
        // regardless of which priority tier ultimately matches it.
        var board = new string?[] { "X", "O", "X", "O", "X", "O", "X", null, "O" };
        var move = ComputerPlayer.ChooseMove(board, computerMark: "O", opponentMark: "X");
        Assert.Equal(7, move);
    }

    [Fact]
    public void ChooseMove_ReturnsMinusOne_WhenBoardFull()
    {
        var board = new string?[] { "X", "O", "X", "X", "O", "O", "O", "X", "X" };
        var move = ComputerPlayer.ChooseMove(board, computerMark: "O", opponentMark: "X");
        Assert.Equal(-1, move);
    }

    [Fact]
    public void ChooseMove_PrioritizesWinOverBlock_WhenBothAvailable()
    {
        // O can win at index 2. X also threatens at index 5. Winning takes priority.
        var board = new string?[] { "O", "O", null, "X", "X", null, null, null, null };
        var move = ComputerPlayer.ChooseMove(board, computerMark: "O", opponentMark: "X");
        Assert.Equal(2, move);
    }
}
