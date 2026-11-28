using LW3_Tick_tac_toe.Backend.Models;
using LW3_Tick_tac_toe.Backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace LW3_Tick_tac_toe.Backend.Controllers;

[ApiController]
[Route("api/games")]
public sealed class GamesController : ControllerBase
{
    private readonly GameService _games;

    public GamesController(GameService games)
    {
        _games = games;
    }

    [HttpPost]
    [ProducesResponseType<GameDto>(StatusCodes.Status201Created)]
    public ActionResult<GameDto> CreateGame()
    {
        var game = _games.CreateGame();
        return CreatedAtAction(nameof(GetGame), new { id = game.Id }, game);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType<GameDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<GameDto> GetGame(Guid id)
    {
        var game = _games.GetGame(id);
        return game is null ? NotFound(Error("game.notFound")) : Ok(game);
    }

    [HttpPost("{id:guid}/moves")]
    [ProducesResponseType<GameDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<GameDto> MakeMove(Guid id, MoveRequest request)
    {
        var outcome = _games.MakeMove(id, request.Index);

        if (!outcome.IsSuccess)
        {
            return outcome.Error switch
            {
                MoveError.GameNotFound => NotFound(Error("game.notFound")),
                _ => BadRequest(Error(Describe(outcome.Error!.Value)))
            };
        }

        return Ok(outcome.Game);
    }

    [HttpPost("{id:guid}/new-round")]
    [ProducesResponseType<GameDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<GameDto> NewRound(Guid id)
    {
        var game = _games.ResetGame(id);
        return game is null ? NotFound(Error("game.notFound")) : Ok(game);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult DeleteGame(Guid id) =>
        _games.RemoveGame(id) ? NoContent() : NotFound(Error("game.notFound"));

    private static object Error(string code) => new { error = code };

    private static string Describe(MoveError error) => error switch
    {
        MoveError.OutOfRange => "cell.outOfRange",
        MoveError.CellTaken => "cell.taken",
        MoveError.GameFinished => "game.finished",
        _ => "game.error"
    };
}
