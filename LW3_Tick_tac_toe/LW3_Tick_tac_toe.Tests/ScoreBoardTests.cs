using LW3_Tick_tac_toe.Backend.Models;
using LW3_Tick_tac_toe.Backend.Services;

namespace LW3_Tick_tac_toe.Tests;

public class ScoreBoardTests
{
    [Fact]
    public void NewBoard_IsZeroed()
    {
        var score = new ScoreBoard().ToDto();

        Assert.Equal(0, score.XWins);
        Assert.Equal(0, score.OWins);
        Assert.Equal(0, score.Draws);
        Assert.Equal(0, score.Rounds);
    }

    [Fact]
    public void Record_CountsWinsAndDraws()
    {
        var board = new ScoreBoard();

        board.Record(Marks.X);
        board.Record(Marks.X);
        board.Record(Marks.O);
        board.Record(Marks.Draw);

        var score = board.ToDto();
        Assert.Equal(2, score.XWins);
        Assert.Equal(1, score.OWins);
        Assert.Equal(1, score.Draws);
        Assert.Equal(4, score.Rounds);
    }

    [Fact]
    public void Reset_ClearsAllCounters()
    {
        var board = new ScoreBoard();
        board.Record(Marks.X);
        board.Record(Marks.O);
        board.Record(Marks.Draw);

        board.Reset();

        var score = board.ToDto();
        Assert.Equal(0, score.XWins);
        Assert.Equal(0, score.OWins);
        Assert.Equal(0, score.Draws);
        Assert.Equal(0, score.Rounds);
    }

    [Fact]
    public void Record_UnknownResult_IsCountedAsDraw()
    {
        var board = new ScoreBoard();

        board.Record("something-else");

        Assert.Equal(1, board.ToDto().Draws);
        Assert.Equal(1, board.ToDto().Rounds);
    }
}
