using System.Collections.Concurrent;
using LW3_Tick_tac_toe.Backend.Models;

namespace LW3_Tick_tac_toe.Backend.Services;

public sealed class GameService
{
    private readonly ConcurrentDictionary<Guid, TicTacToeGame> _games = new();
    private readonly ScoreBoard _score = new();

    public ScoreDto Score => _score.ToDto();

    public GameDto CreateGame()
    {
        var game = new TicTacToeGame();
        _games[game.Id] = game;
        return game.ToDto();
    }

    public GameDto? GetGame(Guid id) =>
        _games.TryGetValue(id, out var game) ? game.ToDto() : null;

    public GameDto? ResetGame(Guid id) =>
        _games.TryGetValue(id, out var game) ? game.Reset() : null;

    public bool RemoveGame(Guid id) => _games.TryRemove(id, out _);

    public MoveOutcome MakeMove(Guid id, int index)
    {
        if (!_games.TryGetValue(id, out var game))
        {
            return MoveOutcome.Fail(MoveError.GameNotFound);
        }

        var outcome = game.ApplyMove(index);

        if (outcome.FinishedWith is not null)
        {
            _score.Record(outcome.FinishedWith);
        }

        return outcome;
    }

    public ScoreDto ResetScore()
    {
        _score.Reset();
        return _score.ToDto();
    }
}
