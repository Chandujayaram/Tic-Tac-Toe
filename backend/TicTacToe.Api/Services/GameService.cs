using TicTacToe.Api.Models;

namespace TicTacToe.Api.Services;

/// <summary>
/// Manages the single active game session's state in memory (board, current player,
/// move history, status, winner, winning cells) and applies moves, undo and reset.
/// Registered as a singleton so state persists across HTTP requests for the process lifetime.
/// </summary>
public class GameService : IGameService
{
    private readonly object _lock = new();
    private readonly IScoreboardService _scoreboardService;
    private GameState? _currentGame;

    public GameService(IScoreboardService scoreboardService)
    {
        _scoreboardService = scoreboardService;
    }

    public GameState CreateGame(GameMode mode)
    {
        lock (_lock)
        {
            _currentGame = new GameState
            {
                Mode = mode,
                Board = new string?[9],
                CurrentPlayer = Player.X,
                Status = GameStatus.InProgress,
                Winner = null,
                WinningCells = new List<int>(),
                MoveHistory = new List<MoveRecord>()
            };
            return Clone(_currentGame);
        }
    }

    public GameState? GetCurrentGame()
    {
        lock (_lock)
        {
            return _currentGame is null ? null : Clone(_currentGame);
        }
    }

    public (GameState? state, string? error) SubmitMove(int row, int col)
    {
        lock (_lock)
        {
            if (_currentGame is null)
            {
                return (null, "No active game. Create a game first.");
            }

            if (_currentGame.Status != GameStatus.InProgress)
            {
                // Game already completed - move is rejected, no state change.
                return (Clone(_currentGame), "Game is already completed. No further moves are allowed.");
            }

            if (row < 0 || row > 2 || col < 0 || col > 2)
            {
                return (Clone(_currentGame), "Move is out of bounds.");
            }

            var index = row * 3 + col;

            if (_currentGame.Board[index] != null)
            {
                // Cell already occupied - invalid move, turn does not change.
                return (Clone(_currentGame), "Cell is already occupied.");
            }

            ApplyMove(_currentGame, row, col);

            // If playing against the computer and the game is still in progress
            // and it is now the computer's (O) turn, let the computer respond immediately.
            if (_currentGame.Mode == GameMode.Computer
                && _currentGame.Status == GameStatus.InProgress
                && _currentGame.CurrentPlayer == Player.O)
            {
                var computerIndex = ComputerPlayer.ChooseMove(_currentGame.Board, "O", "X");
                if (computerIndex != -1)
                {
                    var cRow = computerIndex / 3;
                    var cCol = computerIndex % 3;
                    ApplyMove(_currentGame, cRow, cCol);
                }
            }

            return (Clone(_currentGame), null);
        }
    }

    public (GameState? state, string? error) Undo()
    {
        lock (_lock)
        {
            if (_currentGame is null)
            {
                return (null, "No active game. Create a game first.");
            }

            if (_currentGame.MoveHistory.Count == 0)
            {
                return (Clone(_currentGame), "No moves to undo.");
            }

            var movesToRemove = 1;
            if (_currentGame.Mode == GameMode.Computer && _currentGame.MoveHistory.Count >= 2)
            {
                // Undo both the computer's last move and the player's previous move.
                movesToRemove = 2;
            }

            for (var i = 0; i < movesToRemove && _currentGame.MoveHistory.Count > 0; i++)
            {
                _currentGame.MoveHistory.RemoveAt(_currentGame.MoveHistory.Count - 1);
            }

            RebuildFromHistory(_currentGame);

            return (Clone(_currentGame), null);
        }
    }

    public (GameState? state, string? error) ResetGame()
    {
        lock (_lock)
        {
            if (_currentGame is null)
            {
                return (null, "No active game. Create a game first.");
            }

            var mode = _currentGame.Mode;

            _currentGame = new GameState
            {
                Mode = mode,
                Board = new string?[9],
                CurrentPlayer = Player.X,
                Status = GameStatus.InProgress,
                Winner = null,
                WinningCells = new List<int>(),
                MoveHistory = new List<MoveRecord>()
            };

            return (Clone(_currentGame), null);
        }
    }

    /// <summary>
    /// Places the current player's mark, records the move, checks for a win/draw,
    /// updates the scoreboard on completion, and advances the turn.
    /// </summary>
    private void ApplyMove(GameState game, int row, int col)
    {
        var index = row * 3 + col;
        var mark = game.CurrentPlayer.ToString();
        game.Board[index] = mark;

        game.MoveHistory.Add(new MoveRecord
        {
            MoveNumber = game.MoveHistory.Count + 1,
            Player = game.CurrentPlayer,
            Row = row,
            Col = col,
            CellIndex = index
        });

        var winningLine = WinChecker.GetWinningLine(game.Board, mark);
        if (winningLine != null)
        {
            game.Status = GameStatus.Won;
            game.Winner = game.CurrentPlayer;
            game.WinningCells = winningLine.ToList();

            if (game.CurrentPlayer == Player.X)
            {
                _scoreboardService.RecordXWin();
            }
            else
            {
                _scoreboardService.RecordOWin();
            }
            return;
        }

        if (WinChecker.IsBoardFull(game.Board))
        {
            game.Status = GameStatus.Draw;
            _scoreboardService.RecordDraw();
            return;
        }

        // No win/draw - alternate turns.
        game.CurrentPlayer = game.CurrentPlayer == Player.X ? Player.O : Player.X;
    }

    /// <summary>
    /// Recomputes the board, current player, status, winner and winning cells
    /// from the (already-trimmed) move history. Used after an undo.
    /// </summary>
    private static void RebuildFromHistory(GameState game)
    {
        var board = new string?[9];
        foreach (var move in game.MoveHistory)
        {
            board[move.CellIndex] = move.Player.ToString();
        }

        game.Board = board;
        game.Status = GameStatus.InProgress;
        game.Winner = null;
        game.WinningCells = new List<int>();

        game.CurrentPlayer = game.MoveHistory.Count % 2 == 0 ? Player.X : Player.O;
    }

    private static GameState Clone(GameState source)
    {
        return new GameState
        {
            Id = source.Id,
            Board = (string?[])source.Board.Clone(),
            CurrentPlayer = source.CurrentPlayer,
            Mode = source.Mode,
            Status = source.Status,
            Winner = source.Winner,
            WinningCells = new List<int>(source.WinningCells),
            MoveHistory = source.MoveHistory.Select(m => new MoveRecord
            {
                MoveNumber = m.MoveNumber,
                Player = m.Player,
                Row = m.Row,
                Col = m.Col,
                CellIndex = m.CellIndex
            }).ToList()
        };
    }
}
