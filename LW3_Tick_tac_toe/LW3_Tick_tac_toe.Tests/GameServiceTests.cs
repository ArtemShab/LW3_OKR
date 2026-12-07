using LW3_Tick_tac_toe.Backend.Models;
using LW3_Tick_tac_toe.Backend.Services;

namespace LW3_Tick_tac_toe.Tests;

public class GameServiceTests
{
    private static GameService CreateService() => new();

    [Fact]
    public void CreateGame_StoresNewGameWithEmptyBoard()
    {
        var service = CreateService();

        var game = service.CreateGame();

        Assert.Equal(GameStatus.InProgress, game.Status);
        Assert.Equal(Marks.X, game.CurrentPlayer);
        Assert.All(game.Board, cell => Assert.Null(cell));
        Assert.NotNull(service.GetGame(game.Id));
    }

    [Fact]
    public void GetGame_ReturnsNull_ForUnknownId()
    {
        Assert.Null(CreateService().GetGame(Guid.NewGuid()));
    }

    [Fact]
    public void MakeMove_OnUnknownGame_ReturnsGameNotFound()
    {
        var outcome = CreateService().MakeMove(Guid.NewGuid(), 0);

        Assert.False(outcome.IsSuccess);
        Assert.Equal(MoveError.GameNotFound, outcome.Error);
    }

    [Fact]
    public void MakeMove_UpdatesStoredGame()
    {
        var service = CreateService();
        var game = service.CreateGame();

        var outcome = service.MakeMove(game.Id, 4);

        Assert.True(outcome.IsSuccess);
        Assert.Equal(Marks.X, service.GetGame(game.Id)!.Board[4]);
        Assert.Equal(Marks.O, service.GetGame(game.Id)!.CurrentPlayer);
    }

    [Fact]
    public void FinishedGame_UpdatesScoreExactlyOnce()
    {
        var service = CreateService();
        var game = service.CreateGame();

        service.MakeMove(game.Id, 0);
        service.MakeMove(game.Id, 3);
        service.MakeMove(game.Id, 1);
        service.MakeMove(game.Id, 4);
        service.MakeMove(game.Id, 2);
        service.MakeMove(game.Id, 5); // rejected: game already won

        var score = service.Score;
        Assert.Equal(1, score.XWins);
        Assert.Equal(0, score.OWins);
        Assert.Equal(0, score.Draws);
        Assert.Equal(1, score.Rounds);
    }

    [Fact]
    public void Draw_IsCountedInScore()
    {
        var service = CreateService();
        var game = service.CreateGame();
        int[] moves = [0, 1, 2, 4, 3, 5, 7, 6, 8];

        foreach (var move in moves)
        {
            service.MakeMove(game.Id, move);
        }

        Assert.Equal(1, service.Score.Draws);
        Assert.Equal(1, service.Score.Rounds);
    }

    [Fact]
    public void ResetScore_ClearsCounters()
    {
        var service = CreateService();
        var game = service.CreateGame();
        service.MakeMove(game.Id, 0);
        service.MakeMove(game.Id, 3);
        service.MakeMove(game.Id, 1);
        service.MakeMove(game.Id, 4);
        service.MakeMove(game.Id, 2);

        var score = service.ResetScore();

        Assert.Equal(0, score.XWins);
        Assert.Equal(0, score.OWins);
        Assert.Equal(0, score.Draws);
        Assert.Equal(0, score.Rounds);
    }

    [Fact]
    public void ResetGame_KeepsId_ButClearsBoardAndResult()
    {
        var service = CreateService();
        var game = service.CreateGame();
        service.MakeMove(game.Id, 0);
        service.MakeMove(game.Id, 3);
        service.MakeMove(game.Id, 4);

        var reset = service.ResetGame(game.Id);

        Assert.NotNull(reset);
        Assert.Equal(game.Id, reset.Id);
        Assert.Equal(0, reset.MoveCount);
        Assert.Equal(Marks.X, reset.CurrentPlayer);
        Assert.Equal(GameStatus.InProgress, reset.Status);
        Assert.All(reset.Board, cell => Assert.Null(cell));
    }

    [Fact]
    public void ResetGame_ReturnsNull_ForUnknownId()
    {
        Assert.Null(CreateService().ResetGame(Guid.NewGuid()));
    }

    [Fact]
    public void RemoveGame_DeletesOnlyRequestedGame()
    {
        var service = CreateService();
        var first = service.CreateGame();
        var second = service.CreateGame();

        Assert.True(service.RemoveGame(first.Id));
        Assert.Null(service.GetGame(first.Id));
        Assert.NotNull(service.GetGame(second.Id));
        Assert.False(service.RemoveGame(first.Id));
    }
}
