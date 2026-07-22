namespace TicTacToe.Api.Services;

/// <summary>
/// Pure, stateless logic that selects the computer's next move according to the
/// required priority order:
///   1. Play a winning move if available.
///   2. Block the opponent's winning move.
///   3. Take the center.
///   4. Take a corner.
///   5. Take any available cell.
/// </summary>
public static class ComputerPlayer
{
    private const int Center = 4;
    private static readonly int[] Corners = { 0, 2, 6, 8 };

    /// <summary>
    /// Chooses the cell index (0-8) the computer should play.
    /// </summary>
    /// <param name="board">Current board state.</param>
    /// <param name="computerMark">The mark the computer plays ("X" or "O").</param>
    /// <param name="opponentMark">The mark of the human opponent.</param>
    /// <returns>Cell index to play, or -1 if no empty cell is available.</returns>
    public static int ChooseMove(string?[] board, string computerMark, string opponentMark)
    {
        var emptyCells = Enumerable.Range(0, board.Length).Where(i => board[i] == null).ToList();
        if (emptyCells.Count == 0)
        {
            return -1;
        }

        // 1. Winning move.
        var winningMove = FindLineCompletingMove(board, emptyCells, computerMark);
        if (winningMove != -1)
        {
            return winningMove;
        }

        // 2. Block opponent's winning move.
        var blockingMove = FindLineCompletingMove(board, emptyCells, opponentMark);
        if (blockingMove != -1)
        {
            return blockingMove;
        }

        // 3. Center.
        if (emptyCells.Contains(Center))
        {
            return Center;
        }

        // 4. Corner.
        var availableCorner = Corners.FirstOrDefault(c => emptyCells.Contains(c), -1);
        if (availableCorner != -1)
        {
            return availableCorner;
        }

        // 5. Any available cell.
        return emptyCells[0];
    }

    private static int FindLineCompletingMove(string?[] board, List<int> emptyCells, string mark)
    {
        foreach (var line in WinChecker.WinningLines)
        {
            var cellsInLine = line.Select(i => board[i]).ToList();
            var markCount = cellsInLine.Count(c => c == mark);
            var emptyCount = cellsInLine.Count(c => c == null);

            if (markCount == 2 && emptyCount == 1)
            {
                var emptyIndex = line.First(i => board[i] == null);
                if (emptyCells.Contains(emptyIndex))
                {
                    return emptyIndex;
                }
            }
        }
        return -1;
    }
}
