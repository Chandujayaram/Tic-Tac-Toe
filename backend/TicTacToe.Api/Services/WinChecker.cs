namespace TicTacToe.Api.Services;

/// <summary>
/// Pure, stateless logic for detecting a win or draw on a 3x3 board.
/// Board is represented as a 9-element array, index = row * 3 + col.
/// </summary>
public static class WinChecker
{
    // All 8 possible winning lines: 3 rows, 3 columns, 2 diagonals.
    public static readonly int[][] WinningLines = new[]
    {
        new[] { 0, 1, 2 }, // row 0
        new[] { 3, 4, 5 }, // row 1
        new[] { 6, 7, 8 }, // row 2
        new[] { 0, 3, 6 }, // col 0
        new[] { 1, 4, 7 }, // col 1
        new[] { 2, 5, 8 }, // col 2
        new[] { 0, 4, 8 }, // diagonal
        new[] { 2, 4, 6 }  // anti-diagonal
    };

    /// <summary>
    /// Returns the winning line (3 cell indices) if the given mark has won, otherwise null.
    /// </summary>
    public static int[]? GetWinningLine(string?[] board, string mark)
    {
        foreach (var line in WinningLines)
        {
            if (board[line[0]] == mark && board[line[1]] == mark && board[line[2]] == mark)
            {
                return line;
            }
        }
        return null;
    }

    public static bool IsBoardFull(string?[] board)
    {
        return board.All(cell => cell != null);
    }
}
