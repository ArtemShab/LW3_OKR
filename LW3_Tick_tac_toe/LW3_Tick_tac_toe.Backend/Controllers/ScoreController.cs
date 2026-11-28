using LW3_Tick_tac_toe.Backend.Models;
using LW3_Tick_tac_toe.Backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace LW3_Tick_tac_toe.Backend.Controllers;

[ApiController]
[Route("api/score")]
public sealed class ScoreController : ControllerBase
{
    private readonly GameService _games;

    public ScoreController(GameService games)
    {
        _games = games;
    }

    [HttpGet]
    [ProducesResponseType<ScoreDto>(StatusCodes.Status200OK)]
    public ActionResult<ScoreDto> GetScore() => Ok(_games.Score);

    [HttpPost("reset")]
    [ProducesResponseType<ScoreDto>(StatusCodes.Status200OK)]
    public ActionResult<ScoreDto> ResetScore() => Ok(_games.ResetScore());
}
