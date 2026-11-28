namespace LW3_Tick_tac_toe.Backend.Models;

public enum GameStatus
{
    InProgress,
    Won,
    Draw
}

public enum MoveError
{
    OutOfRange,
    CellTaken,
    GameFinished,
    GameNotFound
}

public static class Marks
{
    public const string X = "X";
    public const string O = "O";
    public const string Draw = "draw";
}

public sealed record MoveOutcome(bool IsSuccess, GameDto? Game, MoveError? Error, string? FinishedWith)
{
    public static MoveOutcome Success(GameDto game, string? finishedWith) => new(true, game, null, finishedWith);

    public static MoveOutcome Fail(MoveError error) => new(false, null, error, null);
}

public sealed class TicTacToeGame
{
    private static readonly int[][] WinningLines =
    [
        [0, 1, 2], [3, 4, 5], [6, 7, 8],
        [0, 3, 6], [1, 4, 7], [2, 5, 8],
        [0, 4, 8], [2, 4, 6]
    ];

    private readonly object _gate = new();
    private readonly string?[] _board = new string?[9];
    private int _moveCount;

    public Guid Id { get; } = Guid.NewGuid();
    public DateTimeOffset CreatedAt { get; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; private set; } = DateTimeOffset.UtcNow;

    public string CurrentPlayer { get; private set; } = Marks.X;
    public GameStatus Status { get; private set; } = GameStatus.InProgress;
    public string? Winner { get; private set; }
    public int[]? WinningLine { get; private set; }

    public GameDto ToDto()
    {
        lock (_gate)
        {
            return Snapshot();
        }
    }

    public MoveOutcome ApplyMove(int index)
    {
        lock (_gate)
        {
            if (index is < 0 or > 8)
            {
                return MoveOutcome.Fail(MoveError.OutOfRange);
            }

            if (Status != GameStatus.InProgress)
            {
                return MoveOutcome.Fail(MoveError.GameFinished);
            }

            if (_board[index] is not null)
            {
                return MoveOutcome.Fail(MoveError.CellTaken);
            }

            _board[index] = CurrentPlayer;
            _moveCount++;
            UpdatedAt = DateTimeOffset.UtcNow;

            string? finishedWith = null;
            var line = FindWinningLine(CurrentPlayer);

            if (line is not null)
            {
                Status = GameStatus.Won;
                Winner = CurrentPlayer;
                WinningLine = line;
                finishedWith = CurrentPlayer;
            }
            else if (_moveCount == _board.Length)
            {
                Status = GameStatus.Draw;
                finishedWith = Marks.Draw;
            }
            else
            {
                CurrentPlayer = CurrentPlayer == Marks.X ? Marks.O : Marks.X;
            }

            return MoveOutcome.Success(Snapshot(), finishedWith);
        }
    }

    public GameDto Reset()
    {
        lock (_gate)
        {
            Array.Clear(_board);
            _moveCount = 0;
            CurrentPlayer = Marks.X;
            Status = GameStatus.InProgress;
            Winner = null;
            WinningLine = null;
            UpdatedAt = DateTimeOffset.UtcNow;
            return Snapshot();
        }
    }

    private int[]? FindWinningLine(string mark)
    {
        foreach (var line in WinningLines)
        {
            if (_board[line[0]] == mark && _board[line[1]] == mark && _board[line[2]] == mark)
            {
                return line;
            }
        }

        return null;
    }

    private GameDto Snapshot() => new(
        Id,
        (string?[])_board.Clone(),
        CurrentPlayer,
        Status,
        Winner,
        WinningLine,
        _moveCount,
        CreatedAt,
        UpdatedAt);
}
