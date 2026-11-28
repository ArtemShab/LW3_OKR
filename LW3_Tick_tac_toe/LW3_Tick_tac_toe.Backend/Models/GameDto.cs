namespace LW3_Tick_tac_toe.Backend.Models;

public sealed record GameDto(
    Guid Id,
    string?[] Board,
    string CurrentPlayer,
    GameStatus Status,
    string? Winner,
    int[]? WinningLine,
    int MoveCount,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);

public sealed class MoveRequest
{
    public int Index { get; set; }
}

public sealed record ScoreDto(int XWins, int OWins, int Draws, int Rounds);
