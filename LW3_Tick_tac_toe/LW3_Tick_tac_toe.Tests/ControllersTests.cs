using System.Text.Json;
using LW3_Tick_tac_toe.Backend.Controllers;
using LW3_Tick_tac_toe.Backend.Models;
using LW3_Tick_tac_toe.Backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace LW3_Tick_tac_toe.Tests;

public class GamesControllerTests
{
    private static GamesController CreateController(out GameService service)
    {
        service = new GameService();
        return new GamesController(service);
    }

    private static string Json(object? value) => JsonSerializer.Serialize(value);

    [Fact]
    public void CreateGame_ReturnsCreatedWithGame()
    {
        var controller = CreateController(out var service);

        var result = controller.CreateGame();

        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        var game = Assert.IsType<GameDto>(created.Value);
        Assert.Equal(Marks.X, game.CurrentPlayer);
        Assert.NotNull(service.GetGame(game.Id));
        Assert.Equal(game.Id, created.RouteValues!["id"]);
    }

    [Fact]
    public void GetGame_ReturnsGame_WhenExists()
    {
        var controller = CreateController(out _);
        var game = controller.CreateGame().Result as CreatedAtActionResult;
        var id = ((GameDto)game!.Value!).Id;

        var result = controller.GetGame(id);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(id, Assert.IsType<GameDto>(ok.Value).Id);
    }

    [Fact]
    public void GetGame_ReturnsNotFound_WhenMissing()
    {
        var controller = CreateController(out _);

        var result = controller.GetGame(Guid.NewGuid());

        var notFound = Assert.IsType<NotFoundObjectResult>(result.Result);
        Assert.Contains("game.notFound", Json(notFound.Value));
    }

    [Fact]
    public void MakeMove_ReturnsUpdatedGame()
    {
        var controller = CreateController(out _);
        var game = (GameDto)((CreatedAtActionResult)controller.CreateGame().Result!).Value!;

        var result = controller.MakeMove(game.Id, new MoveRequest { Index = 4 });

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var updated = Assert.IsType<GameDto>(ok.Value);
        Assert.Equal(Marks.X, updated.Board[4]);
        Assert.Equal(Marks.O, updated.CurrentPlayer);
    }

    [Fact]
    public void MakeMove_ReturnsNotFound_ForUnknownGame()
    {
        var controller = CreateController(out _);

        var result = controller.MakeMove(Guid.NewGuid(), new MoveRequest { Index = 0 });

        var notFound = Assert.IsType<NotFoundObjectResult>(result.Result);
        Assert.Contains("game.notFound", Json(notFound.Value));
    }

    [Theory]
    [InlineData(-1, "cell.outOfRange")]
    [InlineData(9, "cell.outOfRange")]
    public void MakeMove_ReturnsBadRequest_ForInvalidIndex(int index, string error)
    {
        var controller = CreateController(out _);
        var game = (GameDto)((CreatedAtActionResult)controller.CreateGame().Result!).Value!;

        var result = controller.MakeMove(game.Id, new MoveRequest { Index = index });

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Contains(error, Json(badRequest.Value));
    }

    [Fact]
    public void MakeMove_ReturnsBadRequest_ForTakenCell()
    {
        var controller = CreateController(out _);
        var game = (GameDto)((CreatedAtActionResult)controller.CreateGame().Result!).Value!;
        controller.MakeMove(game.Id, new MoveRequest { Index = 0 });

        var result = controller.MakeMove(game.Id, new MoveRequest { Index = 0 });

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Contains("cell.taken", Json(badRequest.Value));
    }

    [Fact]
    public void MakeMove_ReturnsBadRequest_AfterGameFinished()
    {
        var controller = CreateController(out _);
        var game = (GameDto)((CreatedAtActionResult)controller.CreateGame().Result!).Value!;
        foreach (var move in new[] { 0, 3, 1, 4, 2 })
        {
            controller.MakeMove(game.Id, new MoveRequest { Index = move });
        }

        var result = controller.MakeMove(game.Id, new MoveRequest { Index = 5 });

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Contains("game.finished", Json(badRequest.Value));
    }

    [Fact]
    public void NewRound_ResetExistingGame()
    {
        var controller = CreateController(out _);
        var game = (GameDto)((CreatedAtActionResult)controller.CreateGame().Result!).Value!;
        controller.MakeMove(game.Id, new MoveRequest { Index = 0 });

        var result = controller.NewRound(game.Id);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var reset = Assert.IsType<GameDto>(ok.Value);
        Assert.Equal(game.Id, reset.Id);
        Assert.Equal(0, reset.MoveCount);
    }

    [Fact]
    public void NewRound_ReturnsNotFound_ForUnknownGame()
    {
        var controller = CreateController(out _);

        var result = controller.NewRound(Guid.NewGuid());

        Assert.IsType<NotFoundObjectResult>(result.Result);
    }

    [Fact]
    public void DeleteGame_ReturnsNoContent_WhenRemoved()
    {
        var controller = CreateController(out _);
        var game = (GameDto)((CreatedAtActionResult)controller.CreateGame().Result!).Value!;

        var result = controller.DeleteGame(game.Id);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public void DeleteGame_ReturnsNotFound_WhenMissing()
    {
        var controller = CreateController(out _);

        var result = controller.DeleteGame(Guid.NewGuid());

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Contains("game.notFound", Json(notFound.Value));
    }
}

public class ScoreControllerTests
{
    [Fact]
    public void GetScore_ReturnsInitialScore()
    {
        var controller = new ScoreController(new GameService());

        var result = controller.GetScore();

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var score = Assert.IsType<ScoreDto>(ok.Value);
        Assert.Equal(0, score.Rounds);
    }

    [Fact]
    public void ResetScore_ReturnsZeroedScore()
    {
        var service = new GameService();
        var game = service.CreateGame();
        service.MakeMove(game.Id, 0);
        service.MakeMove(game.Id, 3);
        service.MakeMove(game.Id, 1);
        service.MakeMove(game.Id, 4);
        service.MakeMove(game.Id, 2);

        var controller = new ScoreController(service);
        var result = controller.ResetScore();

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var score = Assert.IsType<ScoreDto>(ok.Value);
        Assert.Equal(0, score.Rounds);
        Assert.Equal(0, score.XWins);
    }
}
